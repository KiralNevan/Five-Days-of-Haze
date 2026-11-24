using FiveDaysOfHaze.Player;
using UnityEngine;

namespace FiveDaysOfHaze.UI
{
    public sealed class InspectorPresenter : MonoBehaviour
    {
        private const int PortraitLayer = 31;

        private static readonly Color SuitColor = new Color(0.105f, 0.145f, 0.205f, 1f);
        private static readonly Color ShirtColor = new Color(0.760f, 0.790f, 0.820f, 1f);
        private static readonly Color SkinColor = new Color(0.760f, 0.610f, 0.470f, 1f);
        private static readonly Color HatColor = new Color(0.060f, 0.085f, 0.125f, 1f);
        private static readonly Color BadgeColor = new Color(0.840f, 0.630f, 0.260f, 1f);
        private static readonly Color PortraitBackground = new Color(0.045f, 0.058f, 0.078f, 1f);

        private FirstPersonController _player;
        private Transform _standPoint;
        private GameObject _root;
        private GameObject _modelPrefab;
        private Transform _focusTarget;
        private RenderTexture _portraitTexture;
        private Camera _portraitCamera;
        private Camera _mainCamera;
        private int _mainCameraMask;
        private bool _worldHiddenByPortrait;
        private Material _suit;
        private Material _shirt;
        private Material _skin;
        private Material _hat;
        private Material _badge;

        public Texture PortraitTexture => _portraitTexture;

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

        public void Show(string inspectorName)
        {
            if (_root == null)
            {
                return;
            }

            Position();
            _root.SetActive(true);
            if (_portraitCamera != null)
            {
                _portraitCamera.enabled = true;
            }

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

            _player?.FocusOn(_focusTarget != null ? _focusTarget : _root.transform, 0.45f);
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.SetActive(false);
            }

            if (_portraitCamera != null)
            {
                _portraitCamera.enabled = false;
            }

            if (_worldHiddenByPortrait && _mainCamera != null)
            {
                _mainCamera.cullingMask = _mainCameraMask;
                _worldHiddenByPortrait = false;
            }
        }

        private void Position()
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
            _root.transform.position = position;

            if (_player == null)
            {
                return;
            }

            Vector3 look = _player.transform.position;
            look.y = position.y;
            if ((look - position).sqrMagnitude > 0.0001f)
            {
                _root.transform.rotation = Quaternion.LookRotation(look - position, Vector3.up);
            }
        }

        private void Build()
        {
            _root = new GameObject("Inspector_NPC");
            _root.transform.SetParent(transform, false);

            if (_modelPrefab != null)
            {
                var model = Instantiate(_modelPrefab, _root.transform, false);
                model.name = "InspectorModel";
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

            BuildPortraitRig();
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

        private void BuildPortraitRig()
        {
            _portraitTexture = new RenderTexture(512, 768, 16, RenderTextureFormat.ARGB32);
            _portraitTexture.name = "InspectorPortrait";
            _portraitTexture.Create();

            var cameraObject = new GameObject("InspectorPortraitCamera");
            cameraObject.transform.SetParent(_root.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, _modelPrefab != null ? 1.55f : 1.72f, 1.75f);
            cameraObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            _portraitCamera = cameraObject.AddComponent<Camera>();
            _portraitCamera.clearFlags = CameraClearFlags.SolidColor;
            _portraitCamera.backgroundColor = new Color(PortraitBackground.r, PortraitBackground.g, PortraitBackground.b, 0f);
            _portraitCamera.cullingMask = 1 << PortraitLayer;
            _portraitCamera.targetTexture = _portraitTexture;
            _portraitCamera.depth = -10f;
            _portraitCamera.fieldOfView = 34f;
            _portraitCamera.nearClipPlane = 0.05f;
            _portraitCamera.farClipPlane = 3f;
            _portraitCamera.allowHDR = false;
            _portraitCamera.allowMSAA = true;
            _portraitCamera.enabled = false;

            var lightObject = new GameObject("InspectorPortraitLight");
            lightObject.transform.SetParent(_root.transform, false);
            lightObject.transform.localPosition = new Vector3(0f, _modelPrefab != null ? 1.72f : 1.90f, 0.80f);
            var portraitLight = lightObject.AddComponent<Light>();
            portraitLight.type = LightType.Point;
            portraitLight.range = 2.5f;
            portraitLight.intensity = 1.4f;
            portraitLight.color = new Color(1f, 0.94f, 0.84f, 1f);
            portraitLight.cullingMask = 1 << PortraitLayer;
            portraitLight.shadows = LightShadows.None;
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
    }
}
