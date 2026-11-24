using FiveDaysOfHaze.Gameplay;
using UnityEngine;

namespace FiveDaysOfHaze.Environment
{
    [DisallowMultipleComponent]
    public sealed class WindowAtmosphere : MonoBehaviour
    {
        private static readonly Color ClearSkyColor = new Color(0.52f, 0.68f, 0.78f, 1f);
        private static readonly Color HazeSkyColor = new Color(0.56f, 0.49f, 0.39f, 1f);

        [SerializeField] private Transform glass;
        [SerializeField] private Light windowLight;

        private GameSession _session;
        private Renderer _glassRenderer;
        private MaterialPropertyBlock _properties;
        private MaterialPropertyBlock _originalProperties;
        private Vector3 _glassPosition;
        private Color _originalFogColor;
        private float _originalFogDensity;
        private bool _originalFog;
        private Color _originalAmbient;
        private Color _originalLightColor;
        private float _originalLightIntensity;
        private bool _initialized;

        public static WindowAtmosphere Attach(Transform parent, GameSession session)
        {
            if (parent == null)
            {
                Debug.LogError("WindowAtmosphere requires a host Transform.");
                return null;
            }

            var atmosphere = parent.GetComponent<WindowAtmosphere>();
            if (atmosphere == null)
            {
                atmosphere = parent.gameObject.AddComponent<WindowAtmosphere>();
            }

            atmosphere.Initialize(session);
            return atmosphere;
        }

        public void Initialize(GameSession session)
        {
            if (session == null)
            {
                Debug.LogError("WindowAtmosphere requires an active GameSession.", this);
                return;
            }

            _session = session;
            if (glass == null)
            {
                var glassObject = GameObject.Find("Window_Glass");
                glass = glassObject != null ? glassObject.transform : null;
            }

            if (glass == null)
            {
                Debug.LogError("WindowAtmosphere could not find Window_Glass in the Office scene.", this);
                return;
            }

            _glassRenderer = glass.GetComponent<Renderer>();
            _glassPosition = glass.localPosition;
            _properties = new MaterialPropertyBlock();
            _originalProperties = new MaterialPropertyBlock();
            if (_glassRenderer != null)
            {
                _glassRenderer.GetPropertyBlock(_originalProperties);
            }

            if (windowLight == null)
            {
                var lightObject = GameObject.Find("Sun_Window");
                windowLight = lightObject != null ? lightObject.GetComponent<Light>() : null;
            }

            if (_glassRenderer == null)
            {
                Debug.LogWarning("Window_Glass has no Renderer; atmosphere will affect lighting and fog only.", glass);
            }

            _originalFog = RenderSettings.fog;
            _originalFogColor = RenderSettings.fogColor;
            _originalFogDensity = RenderSettings.fogDensity;
            _originalAmbient = RenderSettings.ambientLight;
            if (windowLight != null)
            {
                _originalLightColor = windowLight.color;
                _originalLightIntensity = windowLight.intensity;
            }

            _initialized = true;
            ApplyAtmosphere(0f);
        }

        public static float CalculateSeverity(int hotspotCount, float containment, bool handled)
        {
            var daySeverity = Mathf.InverseLerp(12f, 41f, hotspotCount);
            var severity = Mathf.Clamp01(daySeverity * 0.55f + (1f - Mathf.Clamp01(containment / 100f)) * 0.45f);
            return handled ? severity * 0.35f : severity;
        }

        private void Update()
        {
            if (!_initialized || _session == null)
            {
                return;
            }

            var config = _session.Objectives != null ? _session.Objectives.Config : null;
            var hotspotCount = config != null ? config.HotspotCount : 12;
            var severity = CalculateSeverity(hotspotCount, _session.Fire.Containment, _session.Fire.ApiTertangani);
            ApplyAtmosphere(severity);
        }

        private void OnDestroy()
        {
            if (!_initialized)
            {
                return;
            }

            RenderSettings.fog = _originalFog;
            RenderSettings.fogColor = _originalFogColor;
            RenderSettings.fogDensity = _originalFogDensity;
            RenderSettings.ambientLight = _originalAmbient;
            if (windowLight != null)
            {
                windowLight.color = _originalLightColor;
                windowLight.intensity = _originalLightIntensity;
            }

            if (glass != null)
            {
                glass.localPosition = _glassPosition;
            }

            if (_glassRenderer != null)
            {
                _glassRenderer.SetPropertyBlock(_originalProperties);
            }
        }

        private void ApplyAtmosphere(float severity)
        {
            var blend = Mathf.Clamp01(severity);
            RenderSettings.fog = true;
            RenderSettings.fogColor = Color.Lerp(ClearSkyColor, HazeSkyColor, blend);
            RenderSettings.fogDensity = Mathf.Lerp(0.004f, 0.045f, blend);
            RenderSettings.ambientLight = Color.Lerp(ClearSkyColor, HazeSkyColor, blend * 0.8f);

            if (windowLight != null)
            {
                windowLight.color = Color.Lerp(Color.white, HazeSkyColor, blend * 0.6f);
                windowLight.intensity = Mathf.Lerp(_originalLightIntensity, _originalLightIntensity * 0.55f, blend);
            }

            if (_glassRenderer != null)
            {
                var tint = Color.Lerp(Color.white, HazeSkyColor, blend * 0.22f);
                _glassRenderer.GetPropertyBlock(_properties);
                _properties.SetColor("_BaseColor", tint);
                _properties.SetColor("_Color", tint);
                _glassRenderer.SetPropertyBlock(_properties);
            }

            if (glass != null)
            {
                var amplitude = Mathf.Lerp(0f, 0.008f, blend);
                var frequency = Mathf.Lerp(2f, 8f, blend);
                glass.localPosition = _glassPosition + Vector3.up * (Mathf.Sin(Time.unscaledTime * frequency) * amplitude);
            }
        }
    }
}
