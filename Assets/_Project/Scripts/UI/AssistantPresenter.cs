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
            Walking,
            Placing,
            Returning,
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

        private FirstPersonController _player;
        private AssistantSystem _assistant;
        private GameObject _root;
        private Transform _model;
        private Transform _focus;
        private Transform _leftArm;
        private Transform _rightArm;
        private Transform _leftLeg;
        private Transform _rightLeg;
        private Transform _paper;
        private Material _paperMaterial;
        private Vector3 _sitPoint;
        private Quaternion _sitRotation;
        private Vector3 _deliveryStandPoint;
        private Quaternion _deliveryRotation;
        private Vector3 _dropPoint;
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

        public static AssistantPresenter Attach(Transform parent, FirstPersonController player, AssistantSystem assistant)
        {
            var host = new GameObject("AssistantPresenter").AddComponent<AssistantPresenter>();
            host.transform.SetParent(parent, false);
            host._player = player;
            host._assistant = assistant;
            host.Build();
            return host;
        }

        public void Interact()
        {
            TalkRequested?.Invoke();
        }

        public void BeginTalk()
        {
            CancelDelivery();
            _talking = true;
            _state = State.Talking;
            _seated = false;
        }

        public void EndTalk()
        {
            if (!_talking)
            {
                return;
            }

            _talking = false;
            _state = State.Returning;
            _seated = false;
        }

        public void ResetForDay()
        {
            CancelDelivery();
            _talking = false;
            _state = State.Seated;
            _seated = true;
            _seatBlend = 1f;
            _placeTimer = 0f;
            if (_root != null)
            {
                _root.transform.position = _sitPoint;
                _root.transform.rotation = _sitRotation;
            }

            if (_model != null)
            {
                _model.localPosition = new Vector3(0f, -0.38f, 0f);
            }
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
                    if (!deliveryBlocked && _assistant != null && _assistant.TryBeginDelivery(out var document))
                    {
                        _delivering = document;
                        _state = State.Walking;
                        _seated = false;
                        CreatePaper();
                    }

                    break;

                case State.Walking:
                    if (deliveryBlocked)
                    {
                        UpdatePose(delta, false);
                        return;
                    }

                    if (MoveTowards(_deliveryStandPoint, 1.35f, delta))
                    {
                        _state = State.Placing;
                        _placeTimer = 0f;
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
                    if (MoveTowards(_sitPoint, 1.45f, delta))
                    {
                        _state = State.Seated;
                        _seated = true;
                    }

                    break;
            }

            UpdatePose(delta, _state == State.Walking);
        }

        private void Build()
        {
            var seat = _player != null ? _player.transform.position : new Vector3(0f, 0f, 1.75f);
            var right = _player != null ? _player.transform.right : new Vector3(-1f, 0f, 0f);
            var forward = _player != null ? _player.transform.forward : new Vector3(0f, 0f, -1f);

            var deskPoint = seat + right * -3.4f + forward * 0.85f;
            deskPoint.y = 0f;
            _sitPoint = deskPoint + right * -0.55f;
            _sitPoint.y = 0f;

            var sitDirection = seat - _sitPoint;
            sitDirection.y = 0f;
            _sitRotation = sitDirection.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(sitDirection.normalized, Vector3.up)
                : Quaternion.LookRotation(right, Vector3.up);

            _dropPoint = seat + right * -1.02f + forward * 0.92f;
            _dropPoint.y = 0.84f;
            _deliveryStandPoint = _dropPoint + right * -0.55f + forward * 0.55f;
            _deliveryStandPoint.y = 0f;

            var deliveryDirection = _dropPoint - _deliveryStandPoint;
            deliveryDirection.y = 0f;
            _deliveryRotation = deliveryDirection.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(deliveryDirection.normalized, Vector3.up)
                : Quaternion.LookRotation(forward, Vector3.up);

            _paperMaterial = CreateMaterial(PaperColor, 0.02f);
            BuildDesk(deskPoint);

            _root = new GameObject("Assistant_NPC");
            _root.transform.SetParent(transform, false);
            _root.transform.position = _sitPoint;
            _root.transform.rotation = _sitRotation;

            var collider = _root.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0f, 0.95f, 0f);
            collider.height = 1.9f;
            collider.radius = 0.30f;

            _model = new GameObject("AssistantModel").transform;
            _model.SetParent(_root.transform, false);
            _model.localPosition = new Vector3(0f, -0.38f, 0f);

            BuildBody();
            BuildNameTag();
            BuildFocus();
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
            tag.SetParent(_model, false);
            tag.localPosition = new Vector3(0f, 1.98f, 0.02f);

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
            focus.SetParent(_model, false);
            focus.localPosition = new Vector3(0f, 1.58f, 0.10f);
            _focus = focus;
        }

        private void CreatePaper()
        {
            if (_paper != null)
            {
                Destroy(_paper.gameObject);
            }

            var paper = Part(
                PrimitiveType.Cube,
                _model,
                new Vector3(0.28f, 0.98f, 0.22f),
                new Vector3(0.20f, 0.02f, 0.28f),
                _paperMaterial,
                false);
            paper.name = "Assistant_DeliveredPaper";
            paper.transform.localRotation = Quaternion.Euler(0f, 12f, 0f);
            _paper = paper.transform;
        }

        private void CompletePlacement()
        {
            if (_delivering != null && _assistant != null)
            {
                _assistant.CompleteDelivery(_delivering);
            }

            _delivering = null;
            PlacePaper();
            _state = State.Returning;
            _seated = false;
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
            if (_paper != null)
            {
                Destroy(_paper.gameObject);
                _paper = null;
            }
        }

        private void UpdatePose(float delta, bool walking)
        {
            if (_model == null)
            {
                return;
            }

            _seatBlend = Mathf.MoveTowards(_seatBlend, _seated ? 1f : 0f, delta * 4f);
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

            var step = Mathf.Min(speed * delta, direction.magnitude);
            _root.transform.position = position + direction.normalized * step;
            _root.transform.rotation = Quaternion.Slerp(
                _root.transform.rotation,
                Quaternion.LookRotation(direction.normalized, Vector3.up),
                Mathf.Clamp01(delta * 8f));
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
