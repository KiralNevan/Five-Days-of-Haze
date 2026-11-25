using System;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Interaction;
using FiveDaysOfHaze.Player;
using UnityEngine;

namespace FiveDaysOfHaze.UI
{
    public sealed class AssistantPresenter : MonoBehaviour, IAssistantInteractable
    {
        private enum State
        {
            Seated,
            StandingUp,
            WalkingToPrinter,
            PickingUp,
            Walking,
            WalkingToPlayer,
            Placing,
            Returning,
            SittingDown,
            Talking
        }

        private static readonly Color BlouseColor = new Color(0.180f, 0.420f, 0.390f, 1f);
        private static readonly Color SkirtColor = new Color(0.110f, 0.150f, 0.210f, 1f);
        private static readonly Color SkinColor = new Color(0.780f, 0.610f, 0.470f, 1f);
        private static readonly Color HairColor = new Color(0.085f, 0.065f, 0.055f, 1f);
        private static readonly Color WoodColor = new Color(0.360f, 0.230f, 0.140f, 1f);
        private static readonly Color DeskColor = new Color(0.520f, 0.350f, 0.220f, 1f);
        private static readonly Color PaperColor = new Color(0.940f, 0.920f, 0.810f, 1f);
        private static readonly Color TagColor = new Color(0.060f, 0.080f, 0.100f, 1f);
        private static readonly Color PortraitBackground = new Color(0.045f, 0.058f, 0.078f, 0f);
        private const int PortraitLayer = 30;
        private const float BriefingSideOffset = 2.05f;

        private FirstPersonController _player;
        private AssistantSystem _assistant;
        private AssistantDefinition _definition;
        private GameObject _sceneStation;
        private GameObject _root;
        private Transform _model;
        private Transform _focus;
        private Transform _tagRoot;
        private Transform _leftArm;
        private Transform _rightArm;
        private Transform _leftLeg;
        private Transform _rightLeg;
        private Transform _paper;
        private Material _paperMaterial;
        private Animator _animator;
        private bool _usingModel;
        private string _animationState;
        private float _transitionTimer;
        private RenderTexture _portraitTexture;
        private Camera _portraitCamera;
        private Light _portraitLight;
        private Transform _headBone;
        private Camera _mainCamera;
        private int _mainCameraMask;
        private bool _worldHiddenByPortrait;
        private Vector3 _sitPoint;
        private Quaternion _sitRotation;
        private Vector3 _deliveryStandPoint;
        private Quaternion _deliveryRotation;
        private Vector3 _dropPoint;
        private Vector3 _printerPoint;
        private Quaternion _printerLookRotation;
        private bool _hasPrinter;
        private Vector3[] _printerRoute;
        private Vector3[] _deliveryRoute;
        private Vector3[] _returnRoute;
        private Vector3 _stationExit;
        private Vector3 _frontRight;
        private Vector3 _frontAisle;
        private Vector3 _leftAisle;
        private int _routeIndex;
        private State _state = State.Seated;
        private DocumentDefinition _delivering;
        private bool _seated = true;
        private bool _talking;
        private float _seatBlend = 1f;
        private float _walkCycle;
        private float _placeTimer;

        public event Action TalkRequested;

        public string InteractionLabel => "BICARA BU RATNA";

        public Transform FocusTarget => _focus;

        public Texture PortraitTexture => _portraitTexture;

        public void SetNameTagVisible(bool visible)
        {
            if (_tagRoot != null)
            {
                _tagRoot.gameObject.SetActive(visible);
            }
        }

        public static AssistantPresenter Attach(
            Transform parent,
            FirstPersonController player,
            AssistantSystem assistant,
            AssistantDefinition definition = null,
            GameObject sceneStation = null)
        {
            var host = new GameObject("AssistantPresenter").AddComponent<AssistantPresenter>();
            host.transform.SetParent(parent, false);
            host._player = player;
            host._assistant = assistant;
            host._definition = definition;
            host._sceneStation = sceneStation;
            host.Build();
            return host;
        }

        public void Interact()
        {
            TalkRequested?.Invoke();
        }

        public void PrepareMorningBriefing()
        {
            if (_root == null || _player == null)
            {
                return;
            }

            var seat = _player.transform.position;
            var point = seat + _player.transform.right * BriefingSideOffset + _player.transform.forward * 0.15f;
            point.y = 0f;
            _root.transform.position = point;

            var look = seat - point;
            look.y = 0f;
            if (look.sqrMagnitude > 0.0001f)
            {
                _root.transform.rotation = Quaternion.LookRotation(look.normalized, Vector3.up);
            }

            _seated = false;
            _state = State.Talking;
            _seatBlend = 0f;
            _routeIndex = 0;
            UpdatePose(1f, false);
        }

        public void BeginTalk()
        {
            if (_talking)
            {
                return;
            }

            CancelDelivery();
            _talking = true;
            _state = State.Talking;
            if (_animator != null)
            {
                _animator.speed = 1f;
            }

            PlayAnimation(_seated ? "SittingTalking" : "StandingIdle");
        }

        public void EndTalk()
        {
            if (!_talking)
            {
                return;
            }

            _talking = false;
            if (_animator != null)
            {
                _animator.speed = 1f;
            }

            SetPortraitActive(false);
            if (_seated)
            {
                _state = State.Seated;
                PlayAnimation("SittingIdle");
            }
            else
            {
                _returnRoute = BuildReturnRouteFrom(_root.transform.position);
                _state = State.Returning;
                _routeIndex = 0;
                PlayAnimation("Walk");
            }
        }

        public void ResetForDay()
        {
            CancelDelivery();
            _talking = false;
            _state = State.Seated;
            _seated = true;
            _seatBlend = 1f;
            _placeTimer = 0f;
            _transitionTimer = 0f;
            _routeIndex = 0;
            if (_animator != null)
            {
                _animator.speed = 1f;
            }

            if (_root != null)
            {
                _root.transform.position = _sitPoint;
                _root.transform.rotation = _sitRotation;
            }

            if (_model != null && !_usingModel)
            {
                _model.localPosition = new Vector3(0f, -0.38f, 0f);
            }

            _animationState = null;
            PlayAnimation("SittingIdle", 0f);
            UpdatePose(1f, false);
        }

        public void Tick(bool deliveryBlocked)
        {
            if (_root == null)
            {
                return;
            }

            var delta = Mathf.Min(Time.deltaTime, 0.1f);
            if (_talking)
            {
                FacePlayer(delta);
                UpdatePose(delta, false);
                return;
            }

            switch (_state)
            {
                case State.Seated:
                    _root.transform.rotation = Quaternion.Slerp(_root.transform.rotation, _sitRotation, Mathf.Clamp01(delta * 6f));
                    _seated = true;
                    PlayAnimation("SittingIdle");
                    if (!deliveryBlocked && _assistant != null && _assistant.TryBeginDelivery(out var document))
                    {
                        _delivering = document;
                        _state = State.StandingUp;
                        _seated = false;
                        _transitionTimer = 2.2f;
                        if (_animator != null)
                        {
                            _animator.speed = 2.2f;
                        }

                        PlayAnimation("StandUp", 0.1f);
                    }

                    break;

                case State.StandingUp:
                    _transitionTimer -= delta;
                    if (_transitionTimer <= 0f)
                    {
                        if (_animator != null)
                        {
                            _animator.speed = 1f;
                        }

                        _state = _hasPrinter ? State.WalkingToPrinter : State.Walking;
                        _routeIndex = 0;
                        PlayAnimation("Walk");
                    }

                    break;

                case State.WalkingToPrinter:
                    if (deliveryBlocked)
                    {
                        PlayAnimation("StandingIdle");
                        UpdatePose(delta, false);
                        return;
                    }

                    PlayAnimation("Walk");
                    if (FollowRoute(_printerRoute, 1.25f, delta))
                    {
                        _state = State.PickingUp;
                        _placeTimer = 0f;
                        _routeIndex = 0;
                        PlayAnimation("StandingIdle");
                    }

                    break;

                case State.PickingUp:
                    _root.transform.rotation = Quaternion.Slerp(
                        _root.transform.rotation,
                        _printerLookRotation,
                        Mathf.Clamp01(delta * 8f));
                    _placeTimer += delta;
                    if (_placeTimer >= 0.8f)
                    {
                        CreatePaper();
                        _state = State.WalkingToPlayer;
                        _routeIndex = 0;
                        PlayAnimation("Walk");
                    }

                    break;

                case State.Walking:
                    if (deliveryBlocked)
                    {
                        PlayAnimation("StandingIdle");
                        UpdatePose(delta, false);
                        return;
                    }

                    PlayAnimation("Walk");
                    if (MoveTowards(_deliveryStandPoint, 1.35f, delta))
                    {
                        _state = State.Placing;
                        _placeTimer = 0f;
                        PlayAnimation("StandingIdle");
                    }

                    break;

                case State.WalkingToPlayer:
                    if (deliveryBlocked)
                    {
                        PlayAnimation("StandingIdle");
                        UpdatePose(delta, false);
                        return;
                    }

                    PlayAnimation("Walk");
                    if (FollowRoute(_deliveryRoute, 1.25f, delta))
                    {
                        _state = State.Placing;
                        _placeTimer = 0f;
                        _routeIndex = 0;
                        PlayAnimation("StandingIdle");
                    }

                    break;

                case State.Placing:
                    _root.transform.rotation = Quaternion.Slerp(_root.transform.rotation, _deliveryRotation, Mathf.Clamp01(delta * 8f));
                    _placeTimer += delta;
                    if (_placeTimer >= 0.55f)
                    {
                        CompletePlacement();
                    }

                    break;

                case State.Returning:
                    PlayAnimation("Walk");
                    if (FollowRoute(_returnRoute, 1.45f, delta))
                    {
                        _state = State.SittingDown;
                        _seated = true;
                        _transitionTimer = 2.2f;
                        _routeIndex = 0;
                        if (_animator != null)
                        {
                            _animator.speed = 2.2f;
                        }

                        PlayAnimation("SitDown", 0.1f);
                    }

                    break;

                case State.SittingDown:
                    _transitionTimer -= delta;
                    if (_transitionTimer <= 0f)
                    {
                        if (_animator != null)
                        {
                            _animator.speed = 1f;
                        }

                        _state = State.Seated;
                        PlayAnimation("SittingIdle");
                    }

                    break;
            }

            UpdatePose(delta,
                _state == State.Walking ||
                _state == State.WalkingToPrinter ||
                _state == State.WalkingToPlayer);
        }

        private void Build()
        {
            var seat = _player != null ? _player.transform.position : new Vector3(0f, 0f, 1.75f);
            var right = _player != null ? _player.transform.right : new Vector3(-1f, 0f, 0f);
            var forward = _player != null ? _player.transform.forward : new Vector3(0f, 0f, -1f);

            var deskPoint = seat + right * -3.4f + forward * 0.85f;
            deskPoint.y = 0f;
            var sceneNpc = _sceneStation != null ? _sceneStation.transform.Find("Assistant_NPC") : null;
            if (sceneNpc != null)
            {
                _sitPoint = sceneNpc.position;
                _sitRotation = sceneNpc.rotation;
            }
            else
            {
                _sitPoint = deskPoint + right * -0.55f;
                _sitPoint.y = 0f;
                var sitDirection = seat - _sitPoint;
                sitDirection.y = 0f;
                _sitRotation = sitDirection.sqrMagnitude > 0.0001f
                    ? Quaternion.LookRotation(sitDirection.normalized, Vector3.up)
                    : Quaternion.LookRotation(right, Vector3.up);
            }

            _dropPoint = seat + right * -1.02f + forward * 0.92f;
            _dropPoint.y = 0.84f;
            _deliveryStandPoint = _dropPoint + right * -0.68f + forward * 0.55f;
            _deliveryStandPoint.y = 0f;

            var deliveryDirection = _dropPoint - _deliveryStandPoint;
            deliveryDirection.y = 0f;
            _deliveryRotation = deliveryDirection.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(deliveryDirection.normalized, Vector3.up)
                : Quaternion.LookRotation(forward, Vector3.up);

            _stationExit = _sitPoint + forward * 0.8f + right * 0.07f;
            _stationExit.y = 0f;
            _frontAisle = _deliveryStandPoint + forward * 0.78f;
            _frontAisle.y = 0f;
            _frontRight = new Vector3(_stationExit.x, 0f, _frontAisle.z);
            _leftAisle = new Vector3(seat.x + right.x * BriefingSideOffset, 0f, _frontAisle.z);

            var printer = GameObject.Find("Env_Printer");
            if (printer != null)
            {
                var printerCollider = printer.GetComponentInChildren<Collider>();
                if (printerCollider != null)
                {
                    var towardRoom = new Vector3(-printer.transform.position.x, 0f, -printer.transform.position.z);
                    if (towardRoom.sqrMagnitude < 0.0001f)
                    {
                        towardRoom = -printer.transform.forward;
                    }

                    towardRoom.Normalize();
                    var edge = printerCollider.bounds.ClosestPoint(printer.transform.position + towardRoom * 3f);
                    _printerPoint = new Vector3(edge.x, 0f, edge.z) + towardRoom * 0.45f;
                }
                else
                {
                    _printerPoint = printer.transform.position + printer.transform.forward * 1.5f;
                    _printerPoint.y = 0f;
                }

                var printerDirection = printer.transform.position - _printerPoint;
                printerDirection.y = 0f;
                _printerLookRotation = printerDirection.sqrMagnitude > 0.0001f
                    ? Quaternion.LookRotation(printerDirection.normalized, Vector3.up)
                    : printer.transform.rotation;
                _hasPrinter = true;
            }

            _printerRoute = new[] { _stationExit, _frontRight, _frontAisle, _printerPoint };
            _deliveryRoute = new[] { _frontAisle, _deliveryStandPoint };
            _returnRoute = new[] { _frontAisle, _frontRight, _sitPoint };

            _paperMaterial = CreateMaterial(PaperColor, 0.02f);
            if (sceneNpc != null)
            {
                _root = sceneNpc.gameObject;
                _model = _root.transform.Find("AssistantModel");
                _usingModel = _model != null;
                if (_model != null)
                {
                    _animator = _model.GetComponent<Animator>();
                    if (_animator == null)
                    {
                        _animator = _model.gameObject.AddComponent<Animator>();
                    }

                    _animator.applyRootMotion = false;
                    _animationState = null;
                    PlayAnimation("SittingIdle", 0f);
                }
            }
            else
            {
                BuildDesk(deskPoint);
                _root = new GameObject("Assistant_NPC");
                _root.transform.SetParent(transform, false);
                _root.transform.position = _sitPoint;
                _root.transform.rotation = _sitRotation;

                var prefab = _definition != null ? _definition.ModelPrefab : null;
                if (prefab != null)
                {
                    var instance = Instantiate(prefab, _root.transform, false);
                    instance.name = "AssistantModel";
                    instance.transform.localPosition = Vector3.zero;
                    instance.transform.localRotation = Quaternion.identity;
                    _model = instance.transform;
                    _usingModel = true;
                    _animator = instance.GetComponent<Animator>();
                    if (_animator == null)
                    {
                        _animator = instance.AddComponent<Animator>();
                    }

                    _animator.applyRootMotion = false;
                    _animationState = null;
                    PlayAnimation("SittingIdle", 0f);
                }
                else
                {
                    _model = new GameObject("AssistantModel").transform;
                    _model.SetParent(_root.transform, false);
                    _model.localPosition = new Vector3(0f, -0.38f, 0f);
                    BuildBody();
                }
            }

            if (_root.GetComponent<Collider>() == null)
            {
                var collider = _root.AddComponent<CapsuleCollider>();
                collider.center = new Vector3(0f, 0.95f, 0f);
                collider.height = 1.9f;
                collider.radius = 0.30f;
            }

            var interactionProxy = _root.GetComponent<AssistantInteractionProxy>();
            if (interactionProxy == null)
            {
                interactionProxy = _root.AddComponent<AssistantInteractionProxy>();
            }

            interactionProxy.Bind(this);

            if (_root.transform.Find("Assistant_FillLight") == null)
            {
                var fillObject = new GameObject("Assistant_FillLight");
                fillObject.transform.SetParent(_root.transform, false);
                fillObject.transform.localPosition = new Vector3(0f, 1.45f, 0.75f);
                var fillLight = fillObject.AddComponent<Light>();
                fillLight.type = LightType.Point;
                fillLight.range = 2.8f;
                fillLight.intensity = 1.0f;
                fillLight.color = new Color(1f, 0.88f, 0.72f, 1f);
                fillLight.shadows = LightShadows.None;
            }

            if (_model != null)
            {
                foreach (var child in _model.GetComponentsInChildren<Transform>(true))
                {
                    child.gameObject.layer = PortraitLayer;
                }

                _headBone = FindBone("Head");
            }

            BuildPortraitRig();
            BuildNameTag();
            BuildFocus();
            UpdatePose(1f, false);
        }

        private void BuildDesk(Vector3 deskPoint)
        {
            var desk = new GameObject("Assistant_Desk");
            desk.transform.SetParent(transform, false);
            desk.transform.position = deskPoint;

            var wood = CreateMaterial(DeskColor, 0.18f);
            var legs = CreateMaterial(WoodColor, 0.10f);
            Part(PrimitiveType.Cube, desk.transform, new Vector3(0f, 0.75f, 0f), new Vector3(0.80f, 0.06f, 1.40f), wood, true);
            Part(PrimitiveType.Cube, desk.transform, new Vector3(-0.30f, 0.36f, -0.60f), new Vector3(0.08f, 0.72f, 0.08f), legs, true);
            Part(PrimitiveType.Cube, desk.transform, new Vector3(0.30f, 0.36f, -0.60f), new Vector3(0.08f, 0.72f, 0.08f), legs, true);
            Part(PrimitiveType.Cube, desk.transform, new Vector3(-0.30f, 0.36f, 0.60f), new Vector3(0.08f, 0.72f, 0.08f), legs, true);
            Part(PrimitiveType.Cube, desk.transform, new Vector3(0.30f, 0.36f, 0.60f), new Vector3(0.08f, 0.72f, 0.08f), legs, true);

            Part(PrimitiveType.Cube, desk.transform, new Vector3(-0.08f, 0.795f, 0.42f), new Vector3(0.34f, 0.025f, 0.44f), _paperMaterial, false);
            Part(PrimitiveType.Cube, desk.transform, new Vector3(-0.06f, 0.815f, 0.41f), new Vector3(0.30f, 0.025f, 0.40f), _paperMaterial, false);

            var brass = CreateMaterial(new Color(0.55f, 0.38f, 0.18f, 1f), 0.45f);
            var shadeMaterial = CreateMaterial(new Color(0.95f, 0.84f, 0.62f, 1f), 0.12f);
            Part(PrimitiveType.Cylinder, desk.transform, new Vector3(-0.22f, 0.80f, -0.42f), new Vector3(0.10f, 0.035f, 0.10f), brass, false);
            Part(PrimitiveType.Cylinder, desk.transform, new Vector3(-0.22f, 0.94f, -0.42f), new Vector3(0.020f, 0.16f, 0.020f), brass, false);
            Part(PrimitiveType.Cylinder, desk.transform, new Vector3(-0.22f, 1.10f, -0.42f), new Vector3(0.15f, 0.10f, 0.15f), shadeMaterial, false);

            var lightObject = new GameObject("Assistant_DeskLight");
            lightObject.transform.SetParent(desk.transform, false);
            lightObject.transform.localPosition = new Vector3(-0.22f, 1.08f, -0.28f);
            var lampLight = lightObject.AddComponent<Light>();
            lampLight.type = LightType.Point;
            lampLight.range = 4.0f;
            lampLight.intensity = 2.8f;
            lampLight.color = new Color(1f, 0.86f, 0.66f, 1f);
            lampLight.shadows = LightShadows.None;

            var chair = new GameObject("Assistant_Chair");
            chair.transform.SetParent(transform, false);
            chair.transform.position = _sitPoint;
            var fabric = CreateMaterial(new Color(0.110f, 0.130f, 0.170f, 1f), 0.08f);
            Part(PrimitiveType.Cube, chair.transform, new Vector3(0f, 0.46f, 0f), new Vector3(0.50f, 0.08f, 0.50f), fabric, true);
            Part(PrimitiveType.Cube, chair.transform, new Vector3(0.27f, 0.78f, 0f), new Vector3(0.08f, 0.62f, 0.50f), fabric, true);
            Part(PrimitiveType.Cube, chair.transform, new Vector3(-0.20f, 0.22f, -0.20f), new Vector3(0.06f, 0.44f, 0.06f), legs, true);
            Part(PrimitiveType.Cube, chair.transform, new Vector3(0.20f, 0.22f, -0.20f), new Vector3(0.06f, 0.44f, 0.06f), legs, true);
            Part(PrimitiveType.Cube, chair.transform, new Vector3(-0.20f, 0.22f, 0.20f), new Vector3(0.06f, 0.44f, 0.06f), legs, true);
            Part(PrimitiveType.Cube, chair.transform, new Vector3(0.20f, 0.22f, 0.20f), new Vector3(0.06f, 0.44f, 0.06f), legs, true);
        }

        private void BuildBody()
        {
            var blouse = CreateMaterial(BlouseColor, 0.10f);
            var skirt = CreateMaterial(SkirtColor, 0.08f);
            var skin = CreateMaterial(SkinColor, 0.06f);
            var hair = CreateMaterial(HairColor, 0.12f);

            Part(PrimitiveType.Capsule, _model, new Vector3(0f, 1.10f, 0f), new Vector3(0.34f, 0.30f, 0.24f), blouse, false);
            Part(PrimitiveType.Cylinder, _model, new Vector3(0f, 0.80f, 0f), new Vector3(0.30f, 0.18f, 0.22f), skirt, false);
            Part(PrimitiveType.Cylinder, _model, new Vector3(0f, 1.43f, 0f), new Vector3(0.09f, 0.06f, 0.09f), skin, false);
            Part(PrimitiveType.Sphere, _model, new Vector3(0f, 1.58f, 0f), new Vector3(0.26f, 0.28f, 0.25f), skin, false);
            Part(PrimitiveType.Sphere, _model, new Vector3(0f, 1.66f, -0.05f), new Vector3(0.28f, 0.22f, 0.26f), hair, false);
            Part(PrimitiveType.Sphere, _model, new Vector3(0f, 1.74f, -0.18f), new Vector3(0.15f, 0.14f, 0.15f), hair, false);
            Part(PrimitiveType.Sphere, _model, new Vector3(-0.08f, 1.59f, 0.235f), new Vector3(0.025f, 0.03f, 0.02f), hair, false);
            Part(PrimitiveType.Sphere, _model, new Vector3(0.08f, 1.59f, 0.235f), new Vector3(0.025f, 0.03f, 0.02f), hair, false);

            _leftArm = BuildLimb("Arm_L", blouse, new Vector3(-0.27f, 1.30f, 0f), new Vector3(0.075f, 0.26f, 0.075f), new Vector3(0f, -0.26f, 0f));
            _rightArm = BuildLimb("Arm_R", blouse, new Vector3(0.27f, 1.30f, 0f), new Vector3(0.075f, 0.26f, 0.075f), new Vector3(0f, -0.26f, 0f));
            _leftLeg = BuildLimb("Leg_L", skirt, new Vector3(-0.11f, 0.78f, 0f), new Vector3(0.085f, 0.34f, 0.085f), new Vector3(0f, -0.34f, 0f));
            _rightLeg = BuildLimb("Leg_R", skirt, new Vector3(0.11f, 0.78f, 0f), new Vector3(0.085f, 0.34f, 0.085f), new Vector3(0f, -0.34f, 0f));

            Part(PrimitiveType.Cube, _model, new Vector3(0f, 1.20f, 0.215f), new Vector3(0.18f, 0.11f, 0.02f), _paperMaterial, false);
        }

        private Transform BuildLimb(string name, Material material, Vector3 pivot, Vector3 scale, Vector3 childPosition)
        {
            var limb = new GameObject(name).transform;
            limb.SetParent(_model, false);
            limb.localPosition = pivot;
            Part(PrimitiveType.Cylinder, limb, childPosition, scale, material, false);
            return limb;
        }

        private void BuildNameTag()
        {
            var tag = new GameObject("Assistant_NameTag").transform;
            tag.SetParent(_root.transform, false);
            tag.localPosition = new Vector3(0f, 1.95f, 0.02f);
            _tagRoot = tag;

            var tagMaterial = CreateMaterial(TagColor, 0.12f);
            Part(PrimitiveType.Cube, tag, Vector3.zero, new Vector3(0.58f, 0.13f, 0.02f), tagMaterial, false);

            var textObject = new GameObject("Name");
            textObject.transform.SetParent(tag, false);
            textObject.transform.localPosition = new Vector3(0f, 0f, 0.015f);
            textObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var text = textObject.AddComponent<TextMesh>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = "BU RATNA";
            text.fontSize = 64;
            text.fontStyle = FontStyle.Bold;
            text.characterSize = 0.014f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = new Color(0.960f, 0.930f, 0.840f, 1f);
            var renderer = textObject.GetComponent<MeshRenderer>();
            if (renderer != null && text.font != null)
            {
                renderer.sharedMaterial = text.font.material;
            }
        }

        private void BuildFocus()
        {
            var focus = new GameObject("Assistant_Focus").transform;
            focus.SetParent(_root.transform, false);
            focus.localPosition = new Vector3(0f, 1.60f, 0.10f);
            _focus = focus;
        }

        private void CreatePaper()
        {
            if (_paper != null)
            {
                Destroy(_paper.gameObject);
            }

            Transform parent = _model;
            var localPosition = new Vector3(0.28f, 0.98f, 0.22f);
            var localRotation = Quaternion.Euler(0f, 12f, 0f);
            if (_usingModel)
            {
                var hand = FindBone("RightHand");
                if (hand != null)
                {
                    parent = hand;
                    localPosition = new Vector3(0f, 0.02f, 0.12f);
                    localRotation = Quaternion.Euler(90f, 0f, 0f);
                }
            }

            var paper = Part(
                PrimitiveType.Cube,
                parent,
                localPosition,
                new Vector3(0.20f, 0.02f, 0.28f),
                _paperMaterial,
                false);
            paper.name = "Assistant_DeliveredPaper";
            paper.transform.localRotation = localRotation;
            _paper = paper.transform;
        }

        private Transform FindBone(string suffix)
        {
            if (_model == null)
            {
                return null;
            }

            var transforms = _model.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                if (transforms[i].name.EndsWith(suffix, StringComparison.Ordinal))
                {
                    return transforms[i];
                }
            }

            return null;
        }

        private void CompletePlacement()
        {
            if (_delivering != null && _assistant != null)
            {
                _assistant.CompleteDelivery(_delivering);
            }

            _delivering = null;
            PlacePaper();
            _returnRoute = BuildReturnRouteFrom(_root.transform.position);
            _state = State.Returning;
            _seated = false;
            _routeIndex = 0;
            PlayAnimation("Walk");
        }

        private void PlacePaper()
        {
            if (_paper == null)
            {
                return;
            }

            _paper.SetParent(transform, true);
            _paper.position = _dropPoint;
            _paper.rotation = Quaternion.Euler(0f, _deliveryRotation.eulerAngles.y + 12f, 0f);
            Destroy(_paper.gameObject, 4f);
            _paper = null;
        }

        private void CancelDelivery()
        {
            _delivering = null;
            _routeIndex = 0;
            if (_paper != null)
            {
                Destroy(_paper.gameObject);
                _paper = null;
            }
        }

        private void UpdatePose(float delta, bool walking)
        {
            _seatBlend = Mathf.MoveTowards(_seatBlend, _seated ? 1f : 0f, delta * 4f);

            if (_tagRoot != null)
            {
                _tagRoot.localPosition = new Vector3(0f, Mathf.Lerp(1.95f, 1.55f, _seatBlend), 0.02f);
            }

            if (_focus != null)
            {
                _focus.localPosition = new Vector3(0f, Mathf.Lerp(1.60f, 1.35f, _seatBlend), 0.10f);
            }

            if (_usingModel)
            {
                if (_model != null)
                {
                    _model.localPosition = Vector3.zero;
                }

                return;
            }

            if (_model == null)
            {
                return;
            }

            _model.localPosition = new Vector3(0f, Mathf.Lerp(0f, -0.38f, _seatBlend), 0f);

            if (walking)
            {
                _walkCycle += delta * 7f;
            }

            var swing = walking ? Mathf.Sin(_walkCycle) * 22f : 0f;
            var leftLeg = _seated ? -82f : swing;
            var rightLeg = _seated ? -82f : -swing;
            var leftArm = _seated ? 12f : (walking ? -swing * 0.7f : 0f);
            var rightArm = _seated ? -12f : (walking ? swing * 0.7f : 0f);

            if (_leftLeg != null)
            {
                _leftLeg.localRotation = Quaternion.Euler(leftLeg, 0f, 0f);
            }

            if (_rightLeg != null)
            {
                _rightLeg.localRotation = Quaternion.Euler(rightLeg, 0f, 0f);
            }

            if (_leftArm != null)
            {
                _leftArm.localRotation = Quaternion.Euler(leftArm, 0f, 0f);
            }

            if (_rightArm != null)
            {
                _rightArm.localRotation = Quaternion.Euler(rightArm, 0f, 0f);
            }
        }

        private void PlayAnimation(string stateName, float fade = 0.2f)
        {
            if (!_usingModel || _animator == null || _animator.runtimeAnimatorController == null)
            {
                return;
            }

            if (_animationState == stateName)
            {
                return;
            }

            _animationState = stateName;
            _animator.CrossFadeInFixedTime(stateName, fade);
        }

        private void BuildPortraitRig()
        {
            _portraitTexture = new RenderTexture(512, 768, 16, RenderTextureFormat.ARGB32);
            _portraitTexture.name = "AssistantPortrait";
            _portraitTexture.Create();

            var cameraObject = new GameObject("AssistantPortraitCamera");
            cameraObject.transform.SetParent(_root.transform, false);
            _portraitCamera = cameraObject.AddComponent<Camera>();
            _portraitCamera.clearFlags = CameraClearFlags.SolidColor;
            _portraitCamera.backgroundColor = PortraitBackground;
            _portraitCamera.cullingMask = 1 << PortraitLayer;
            _portraitCamera.targetTexture = _portraitTexture;
            _portraitCamera.depth = -10f;
            _portraitCamera.fieldOfView = 34f;
            _portraitCamera.nearClipPlane = 0.05f;
            _portraitCamera.farClipPlane = 3f;
            _portraitCamera.allowHDR = false;
            _portraitCamera.allowMSAA = true;
            _portraitCamera.enabled = false;

            var lightObject = new GameObject("AssistantPortraitLight");
            lightObject.transform.SetParent(_root.transform, false);
            _portraitLight = lightObject.AddComponent<Light>();
            _portraitLight.type = LightType.Point;
            _portraitLight.range = 2.5f;
            _portraitLight.intensity = 0.45f;
            _portraitLight.color = new Color(1f, 0.94f, 0.84f, 1f);
            _portraitLight.cullingMask = 1 << PortraitLayer;
            _portraitLight.shadows = LightShadows.None;
            _portraitLight.enabled = false;
        }

        private void SetPortraitActive(bool active)
        {
            if (_portraitCamera != null)
            {
                _portraitCamera.enabled = active;
            }

            if (_portraitLight != null)
            {
                _portraitLight.enabled = active;
            }

            if (_tagRoot != null)
            {
                _tagRoot.gameObject.SetActive(!active);
            }

            if (active)
            {
                if (!_worldHiddenByPortrait)
                {
                    _mainCamera = Camera.main;
                    if (_mainCamera != null)
                    {
                        _mainCameraMask = _mainCamera.cullingMask;
                        _mainCamera.cullingMask = _mainCameraMask & ~(1 << PortraitLayer);
                        _worldHiddenByPortrait = true;
                    }
                }

                UpdatePortraitRig();
            }
            else if (_worldHiddenByPortrait)
            {
                if (_mainCamera != null)
                {
                    _mainCamera.cullingMask = _mainCameraMask;
                }

                _worldHiddenByPortrait = false;
            }
        }

        private void LateUpdate()
        {
            if (_portraitCamera != null && _portraitCamera.enabled)
            {
                UpdatePortraitRig();
            }
        }

        private void UpdatePortraitRig()
        {
            if (_root == null || _portraitCamera == null)
            {
                return;
            }

            var head = _headBone != null
                ? _headBone.position
                : _root.transform.position + Vector3.up * (_seated ? 1.30f : 1.65f);
            var forward = _root.transform.forward;
            var distance = _seated ? 1.8f : 2.0f;
            _portraitCamera.transform.position = head + forward * distance + Vector3.up * 0.02f;
            _portraitCamera.transform.LookAt(head + Vector3.up * 0.02f, Vector3.up);

            if (_portraitLight != null)
            {
                _portraitLight.transform.position = head + forward * 0.55f + Vector3.up * 0.28f;
            }
        }

        private void OnDestroy()
        {
            if (_worldHiddenByPortrait && _mainCamera != null)
            {
                _mainCamera.cullingMask = _mainCameraMask;
            }

            if (_portraitCamera != null)
            {
                _portraitCamera.targetTexture = null;
            }

            if (_portraitTexture != null)
            {
                _portraitTexture.Release();
                Destroy(_portraitTexture);
            }
        }

        private void FacePlayer(float delta)
        {
            if (_player == null || _root == null)
            {
                return;
            }

            var direction = _player.transform.position - _root.transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
            {
                _root.transform.rotation = Quaternion.Slerp(
                    _root.transform.rotation,
                    Quaternion.LookRotation(direction.normalized, Vector3.up),
                    Mathf.Clamp01(delta * 8f));
            }
        }

        private Vector3[] BuildReturnRouteFrom(Vector3 from)
        {
            if (Vector3.Distance(from, _sitPoint) < 1.2f)
            {
                return new[] { _sitPoint };
            }

            if (from.z > _frontAisle.z + 0.4f)
            {
                return from.x < 0f
                    ? new[] { _leftAisle, _frontAisle, _frontRight, _sitPoint }
                    : new[] { _frontAisle, _frontRight, _sitPoint };
            }

            return from.x < _frontAisle.x
                ? new[] { _frontAisle, _frontRight, _sitPoint }
                : new[] { _frontRight, _sitPoint };
        }

        private bool FollowRoute(Vector3[] route, float speed, float delta)
        {
            if (route == null || route.Length == 0)
            {
                return true;
            }

            var index = Mathf.Min(_routeIndex, route.Length - 1);
            if (!MoveTowards(route[index], speed, delta))
            {
                return false;
            }

            _routeIndex++;
            return _routeIndex >= route.Length;
        }

        private bool MoveTowards(Vector3 target, float speed, float delta)
        {
            var position = _root.transform.position;
            var direction = target - position;
            direction.y = 0f;
            if (direction.sqrMagnitude <= 0.0025f)
            {
                _root.transform.position = new Vector3(target.x, 0f, target.z);
                return true;
            }

            var look = Quaternion.LookRotation(direction.normalized, Vector3.up);
            if (Quaternion.Angle(_root.transform.rotation, look) > 75f)
            {
                _root.transform.rotation = Quaternion.RotateTowards(_root.transform.rotation, look, 540f * delta);
                return false;
            }

            var step = Mathf.Min(speed * delta, direction.magnitude);
            _root.transform.position = position + direction.normalized * step;
            _root.transform.rotation = Quaternion.Slerp(_root.transform.rotation, look, Mathf.Clamp01(delta * 8f));
            return false;
        }

        private static GameObject Part(
            PrimitiveType type,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Material material,
            bool keepCollider)
        {
            var part = GameObject.CreatePrimitive(type);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;

            if (!keepCollider)
            {
                var collider = part.GetComponent<Collider>();
                if (collider != null)
                {
                    Destroy(collider);
                }
            }

            var renderer = part.GetComponent<Renderer>();
            if (renderer != null && material != null)
            {
                renderer.sharedMaterial = material;
            }

            return part;
        }

        private static Material CreateMaterial(Color color, float smoothness)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            return material;
        }
    }
}
