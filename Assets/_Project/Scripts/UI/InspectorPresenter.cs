using System;
using FiveDaysOfHaze.Player;
using UnityEngine;

namespace FiveDaysOfHaze.UI
{
    public sealed class InspectorPresenter : MonoBehaviour
    {
        private const int PortraitLayer = 31;
        private const float WalkSpeed = 1.25f;

        private static readonly Color SuitColor = new Color(0.105f, 0.145f, 0.205f, 1f);
        private static readonly Color ShirtColor = new Color(0.760f, 0.790f, 0.820f, 1f);
        private static readonly Color SkinColor = new Color(0.760f, 0.610f, 0.470f, 1f);
        private static readonly Color HatColor = new Color(0.060f, 0.085f, 0.125f, 1f);
        private static readonly Color BadgeColor = new Color(0.840f, 0.630f, 0.260f, 1f);

        private FirstPersonController _player;
        private Transform _standPoint;
        private GameObject _root;
        private GameObject _modelPrefab;
        private Transform _focusTarget;
        private Transform _standFocus;
        private Animator _animator;
        private Vector3 _entryPoint;
        private bool _hasEntry;
        private Vector3[] _entryRoute;
        private Vector3[] _leaveRoute;
        private int _routeIndex;
        private bool _entering;
        private bool _leaving;
        private Action _onArrived;
        private Action _onLeft;
        private Material _suit;
        private Material _shirt;
        private Material _skin;
        private Material _hat;
        private Material _badge;

        public static InspectorPresenter Attach(
            Transform parent,
            FirstPersonController player,
            Transform standPoint,
            GameObject modelPrefab = null)
        {
            var host = new GameObject("InspectorPresenter").AddComponent<InspectorPresenter>();
            host.transform.SetParent(parent, false);
            host._player = player;
            host._standPoint = standPoint;
            host._modelPrefab = modelPrefab;
            host.Build();
            return host;
        }

        public void Show(string inspectorName, Action onArrived = null)
        {
            if (_root == null)
            {
                return;
            }

            _onArrived = onArrived;
            _onLeft = null;
            _leaving = false;
            _routeIndex = 0;

            if (_hasEntry && _entryRoute != null && _entryRoute.Length > 0)
            {
                _root.transform.position = _entryPoint;
                var direction = _entryRoute[0] - _entryPoint;
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.0001f)
                {
                    _root.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                }

                _entering = true;
                _root.SetActive(true);
                PlayAnimation("Walk");
                _player?.FocusOn(_focusTarget != null ? _focusTarget : _root.transform, 0.45f);
                return;
            }

            _entering = false;
            _root.SetActive(true);
            PositionAtStand();
            PlayAnimation("Talking");
            FocusOnStand();
            CompleteArrival();
        }

        public void Leave(Action onLeft = null)
        {
            if (_root == null || !_root.activeSelf)
            {
                onLeft?.Invoke();
                return;
            }

            if (!_hasEntry || _leaveRoute == null || _leaveRoute.Length == 0)
            {
                Hide();
                onLeft?.Invoke();
                return;
            }

            _entering = false;
            _leaving = true;
            _routeIndex = 0;
            _onLeft = onLeft;
            PlayAnimation("Walk");
        }

        public void Hide()
        {
            _entering = false;
            _leaving = false;
            _onArrived = null;
            _onLeft = null;
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        private void Update()
        {
            if (!_entering && !_leaving)
            {
                return;
            }

            var delta = Mathf.Min(Time.deltaTime, 0.1f);
            var route = _entering ? _entryRoute : _leaveRoute;
            if (route == null || route.Length == 0)
            {
                FinishRoute();
                return;
            }

            var index = Mathf.Min(_routeIndex, route.Length - 1);
            if (!MoveTowards(route[index], delta))
            {
                return;
            }

            _routeIndex++;
            if (_routeIndex < route.Length)
            {
                return;
            }

            FinishRoute();
        }

        private void FinishRoute()
        {
            if (_leaving)
            {
                _leaving = false;
                var onLeft = _onLeft;
                _onLeft = null;
                Hide();
                onLeft?.Invoke();
                return;
            }

            _entering = false;
            PositionAtStand();
            PlayAnimation("Talking");
            FocusOnStand();
            CompleteArrival();
        }

        private void CompleteArrival()
        {
            var onArrived = _onArrived;
            _onArrived = null;
            onArrived?.Invoke();
        }

        private void PositionAtStand()
        {
            if (_root == null)
            {
                return;
            }

            _root.transform.position = ResolveStandPosition();
            FacePlayer();
        }

        private void FacePlayer()
        {
            if (_player == null || _root == null)
            {
                return;
            }

            var look = _player.transform.position - _root.transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.0001f)
            {
                _root.transform.rotation = Quaternion.LookRotation(look.normalized, Vector3.up);
            }
        }

        private void FocusOnStand()
        {
            if (_player == null)
            {
                return;
            }

            _player.FocusOn(_standFocus != null ? _standFocus : _root.transform, 0.45f);
        }

        private bool MoveTowards(Vector3 target, float delta)
        {
            if (_root == null)
            {
                return true;
            }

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

            var step = Mathf.Min(WalkSpeed * delta, direction.magnitude);
            _root.transform.position = position + direction.normalized * step;
            _root.transform.rotation = Quaternion.Slerp(_root.transform.rotation, look, Mathf.Clamp01(delta * 8f));
            return false;
        }

        private void PlayAnimation(string stateName)
        {
            if (_animator == null || _animator.runtimeAnimatorController == null)
            {
                return;
            }

            _animator.CrossFadeInFixedTime(stateName, 0.15f);
        }

        private Vector3 ResolveStandPosition()
        {
            Vector3 position;
            if (_standPoint != null)
            {
                position = _standPoint.position;
            }
            else if (_player != null)
            {
                position = _player.transform.position
                    + _player.transform.right * -1.45f
                    + _player.transform.forward * 0.45f;
            }
            else
            {
                position = new Vector3(1.45f, 0f, 1.3f);
            }

            position.y = 0f;
            return position;
        }

        private void Build()
        {
            _root = new GameObject("Inspector_NPC");
            _root.transform.SetParent(transform, false);

            if (_modelPrefab != null)
            {
                var model = Instantiate(_modelPrefab, _root.transform, false);
                model.name = "InspectorModel";
                _animator = model.GetComponentInChildren<Animator>();
                foreach (var child in model.GetComponentsInChildren<Transform>(true))
                {
                    child.gameObject.layer = PortraitLayer;
                }
            }
            else
            {
                BuildPrimitiveBody();
            }

            var focus = new GameObject("Inspector_Focus");
            focus.transform.SetParent(_root.transform, false);
            focus.transform.localPosition = new Vector3(0f, _modelPrefab != null ? 1.62f : 1.78f, 0f);
            _focusTarget = focus.transform;

            var standPosition = ResolveStandPosition();
            var standFocusObject = new GameObject("Inspector_StandFocus");
            if (_standPoint != null)
            {
                standFocusObject.transform.SetParent(_standPoint, false);
                standFocusObject.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            }
            else
            {
                standFocusObject.transform.SetParent(transform, false);
                standFocusObject.transform.position = standPosition + Vector3.up * 1.5f;
            }

            _standFocus = standFocusObject.transform;

            var entry = GameObject.Find("Inspector_EntryPoint");
            if (entry != null)
            {
                _entryPoint = entry.transform.position;
                _entryPoint.y = 0f;
                _hasEntry = true;
                _entryRoute = new[]
                {
                    new Vector3(-1.4f, 0f, -2.8f),
                    new Vector3(0.5f, 0f, -1.6f),
                    standPosition
                };
                _leaveRoute = new[] { _entryRoute[1], _entryRoute[0], _entryPoint };
            }

            _root.SetActive(false);
        }

        private void BuildPrimitiveBody()
        {
            _suit = CreateMaterial(SuitColor, 0.18f);
            _shirt = CreateMaterial(ShirtColor, 0.12f);
            _skin = CreateMaterial(SkinColor, 0.08f);
            _hat = CreateMaterial(HatColor, 0.22f);
            _badge = CreateMaterial(BadgeColor, 0.55f);

            Part(PrimitiveType.Capsule, _root.transform, new Vector3(0f, 0.95f, 0f), new Vector3(0.52f, 0.95f, 0.42f), _suit);
            Part(PrimitiveType.Cube, _root.transform, new Vector3(0f, 1.18f, 0.19f), new Vector3(0.22f, 0.34f, 0.03f), _shirt);
            Part(PrimitiveType.Cylinder, _root.transform, new Vector3(0f, 1.58f, 0f), new Vector3(0.18f, 0.08f, 0.18f), _skin);
            Part(PrimitiveType.Sphere, _root.transform, new Vector3(0f, 1.78f, 0f), new Vector3(0.34f, 0.34f, 0.34f), _skin);

            Part(PrimitiveType.Cylinder, _root.transform, new Vector3(-0.42f, 1.10f, 0f), new Vector3(0.14f, 0.38f, 0.14f), _suit)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
            Part(PrimitiveType.Cylinder, _root.transform, new Vector3(0.42f, 1.10f, 0f), new Vector3(0.14f, 0.38f, 0.14f), _suit)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -8f);

            Part(PrimitiveType.Cylinder, _root.transform, new Vector3(-0.16f, 0.42f, 0f), new Vector3(0.18f, 0.42f, 0.18f), _suit);
            Part(PrimitiveType.Cylinder, _root.transform, new Vector3(0.16f, 0.42f, 0f), new Vector3(0.18f, 0.42f, 0.18f), _suit);
            Part(PrimitiveType.Cube, _root.transform, new Vector3(-0.16f, 0.05f, 0.08f), new Vector3(0.22f, 0.10f, 0.34f), _hat);
            Part(PrimitiveType.Cube, _root.transform, new Vector3(0.16f, 0.05f, 0.08f), new Vector3(0.22f, 0.10f, 0.34f), _hat);

            Part(PrimitiveType.Cylinder, _root.transform, new Vector3(0f, 1.98f, 0f), new Vector3(0.40f, 0.035f, 0.40f), _hat);
            Part(PrimitiveType.Cube, _root.transform, new Vector3(0f, 2.06f, 0f), new Vector3(0.36f, 0.12f, 0.36f), _hat);
            Part(PrimitiveType.Cube, _root.transform, new Vector3(0f, 1.55f, 0.20f), new Vector3(0.12f, 0.12f, 0.03f), _badge);
        }

        private static GameObject Part(
            PrimitiveType type,
            Transform parent,
            Vector3 localPosition,
            Vector3 localScale,
            Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            part.layer = PortraitLayer;

            var collider = part.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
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
