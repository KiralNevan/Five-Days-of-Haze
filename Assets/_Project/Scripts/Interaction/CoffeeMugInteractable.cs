using System.Collections;
using UnityEngine;

namespace FiveDaysOfHaze.Interaction
{
    public sealed class CoffeeMugInteractable : MonoBehaviour
    {
        private const int MaxSips = 3;

        private Vector3 restPosition;
        private Quaternion restRotation;
        private Transform coffeeLiquid;
        private Vector3 liquidFullScale;
        private float liquidFullLocalY;
        private float liquidEmptyLocalY;
        private int sipsRemaining = MaxSips;
        private bool animating;

        public bool IsAnimating => animating;

        public string InteractionLabel
        {
            get
            {
                if (animating)
                {
                    return null;
                }

                return sipsRemaining > 0 ? "MINUM KOPI" : "ISI ULANG KOPI";
            }
        }

        public void Initialize()
        {
            restPosition = transform.position;
            restRotation = transform.rotation;

            var bounds = ComputeRendererBounds();
            EnsureAimCollider(bounds);
            EnsureCoffeeLiquid(bounds);
            UpdateLiquidLevel();
        }

        public void Interact(Transform cameraPivot)
        {
            if (animating)
            {
                return;
            }

            if (sipsRemaining <= 0)
            {
                sipsRemaining = MaxSips;
                UpdateLiquidLevel();
                return;
            }

            StartCoroutine(DrinkRoutine(cameraPivot));
        }

        private IEnumerator DrinkRoutine(Transform cameraPivot)
        {
            animating = true;
            restPosition = transform.position;
            restRotation = transform.rotation;

            if (cameraPivot == null)
            {
                sipsRemaining = Mathf.Max(0, sipsRemaining - 1);
                UpdateLiquidLevel();
                animating = false;
                yield break;
            }

            // Phase 1: Float mug smoothly from coffee table up toward mouth
            const float liftDuration = 0.42f;
            var elapsed = 0f;
            while (elapsed < liftDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / liftDuration));
                GetDrinkPose(cameraPivot, 0f, out var targetPos, out var targetRot);
                transform.position = Vector3.Lerp(restPosition, targetPos, t);
                transform.rotation = Quaternion.Slerp(restRotation, targetRot, t);
                yield return null;
            }

            // Phase 2: Tilt mug to sip coffee
            const float sipDuration = 0.62f;
            elapsed = 0f;
            var sipped = false;
            while (elapsed < sipDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                var u = Mathf.Clamp01(elapsed / sipDuration);
                var tilt = Mathf.Sin(u * Mathf.PI);
                GetDrinkPose(cameraPivot, tilt, out var targetPos, out var targetRot);
                transform.position = targetPos;
                transform.rotation = targetRot;

                if (!sipped && u >= 0.55f)
                {
                    sipped = true;
                    sipsRemaining = Mathf.Max(0, sipsRemaining - 1);
                    UpdateLiquidLevel();
                }

                yield return null;
            }

            // Phase 3: Float mug smoothly back down to its resting spot on the table
            const float returnDuration = 0.44f;
            var returnStartPos = transform.position;
            var returnStartRot = transform.rotation;
            elapsed = 0f;
            while (elapsed < returnDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / returnDuration));
                transform.position = Vector3.Lerp(returnStartPos, restPosition, t);
                transform.rotation = Quaternion.Slerp(returnStartRot, restRotation, t);
                yield return null;
            }

            transform.position = restPosition;
            transform.rotation = restRotation;
            animating = false;
        }

        private static void GetDrinkPose(Transform cameraPivot, float tiltAmount, out Vector3 position, out Quaternion rotation)
        {
            var forward = cameraPivot.forward;
            var right = cameraPivot.right;
            var up = cameraPivot.up;

            position = cameraPivot.position
                       + forward * Mathf.Lerp(0.32f, 0.24f, tiltAmount)
                       - up * Mathf.Lerp(0.14f, 0.08f, tiltAmount)
                       + right * Mathf.Lerp(0.06f, 0.02f, tiltAmount);

            var baseRot = Quaternion.LookRotation(forward, Vector3.up);
            var sipTilt = Quaternion.AngleAxis(-42f * tiltAmount, right);
            rotation = sipTilt * baseRot;
        }

        private void EnsureAimCollider(Bounds worldBounds)
        {
            var existing = transform.Find("Mug_AimCollider");
            if (existing != null)
            {
                return;
            }

            var proxy = new GameObject("Mug_AimCollider");
            proxy.transform.SetParent(transform, true);
            proxy.transform.position = worldBounds.center;
            proxy.transform.rotation = Quaternion.identity;
            proxy.transform.localScale = CompensateScale(transform.lossyScale);

            var col = proxy.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(
                Mathf.Max(0.24f, worldBounds.size.x * 1.55f),
                Mathf.Max(0.22f, worldBounds.size.y * 1.65f),
                Mathf.Max(0.24f, worldBounds.size.z * 1.55f));
        }

        private void EnsureCoffeeLiquid(Bounds worldBounds)
        {
            var existing = transform.Find("Coffee_Liquid");
            if (existing != null)
            {
                Destroy(existing.gameObject);
            }

            var liquid = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            liquid.name = "Coffee_Liquid";
            var primitiveCol = liquid.GetComponent<Collider>();
            if (primitiveCol != null)
            {
                Destroy(primitiveCol);
            }

            // Compute true circular bowl center & inner rim diameter from top-rim mesh vertices (excludes handle & tapered bottom bleed!)
            ComputeCupInterior(worldBounds, out var rimCenterWorld, out var innerDiameter);

            // Paper-thin flat liquid meniscus disc so it NEVER pokes through the curved tapered outer cup walls
            const float discHalfHeight = 0.0015f;
            var fullSurfaceY = worldBounds.max.y - worldBounds.size.y * 0.14f;
            var emptySurfaceY = worldBounds.min.y + worldBounds.size.y * 0.34f;

            liquid.transform.SetParent(transform, true);
            liquid.transform.position = new Vector3(rimCenterWorld.x, fullSurfaceY, rimCenterWorld.z);
            liquid.transform.rotation = Quaternion.identity;
            var compScale = CompensateScale(transform.lossyScale);
            liquidFullScale = new Vector3(
                innerDiameter * compScale.x,
                discHalfHeight * compScale.y,
                innerDiameter * compScale.z);
            liquid.transform.localScale = liquidFullScale;

            var renderer = liquid.GetComponent<Renderer>();
            if (renderer != null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                var mat = new Material(shader);
                mat.name = "BlackCoffee_LiquidMat";
                var coffeeColor = new Color(0.055f, 0.024f, 0.010f, 1f);
                mat.color = coffeeColor;
                if (mat.HasProperty("_BaseColor"))
                {
                    mat.SetColor("_BaseColor", coffeeColor);
                }

                if (mat.HasProperty("_Smoothness"))
                {
                    mat.SetFloat("_Smoothness", 0.88f);
                }

                if (mat.HasProperty("_Glossiness"))
                {
                    mat.SetFloat("_Glossiness", 0.88f);
                }

                if (mat.HasProperty("_Metallic"))
                {
                    mat.SetFloat("_Metallic", 0.04f);
                }

                renderer.sharedMaterial = mat;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            coffeeLiquid = liquid.transform;
            liquidFullLocalY = coffeeLiquid.localPosition.y;
            liquidEmptyLocalY = transform.InverseTransformPoint(new Vector3(rimCenterWorld.x, emptySurfaceY, rimCenterWorld.z)).y;
        }

        private void ComputeCupInterior(Bounds worldBounds, out Vector3 rimCenterWorld, out float innerDiameter)
        {
            var bodyDiameter = Mathf.Min(worldBounds.size.x, worldBounds.size.z);
            rimCenterWorld = worldBounds.center;
            innerDiameter = Mathf.Clamp(bodyDiameter * 0.78f, 0.05f, 0.22f);

            var filters = GetComponentsInChildren<MeshFilter>(true);
            var sumX = 0f;
            var sumZ = 0f;
            var count = 0;
            var rimCutoffY = worldBounds.max.y - worldBounds.size.y * 0.12f;

            // Pass 1: find true center of the top circular rim (handle sits lower, so top rim is pure circle)
            for (var f = 0; f < filters.Length; f++)
            {
                var mf = filters[f];
                if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable || mf.name == "Coffee_Liquid")
                {
                    continue;
                }

                var verts = mf.sharedMesh.vertices;
                var l2w = mf.transform.localToWorldMatrix;
                for (var v = 0; v < verts.Length; v++)
                {
                    var wp = l2w.MultiplyPoint3x4(verts[v]);
                    if (wp.y >= rimCutoffY)
                    {
                        sumX += wp.x;
                        sumZ += wp.z;
                        count++;
                    }
                }
            }

            if (count < 8)
            {
                return;
            }

            var cx = sumX / count;
            var cz = sumZ / count;
            rimCenterWorld = new Vector3(cx, worldBounds.max.y, cz);

            // Pass 2: measure minimum radial wall distance around the top rim so liquid fits strictly inside ceramic wall
            var sumR = 0f;
            var minR = float.MaxValue;
            for (var f = 0; f < filters.Length; f++)
            {
                var mf = filters[f];
                if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable || mf.name == "Coffee_Liquid")
                {
                    continue;
                }

                var verts = mf.sharedMesh.vertices;
                var l2w = mf.transform.localToWorldMatrix;
                for (var v = 0; v < verts.Length; v++)
                {
                    var wp = l2w.MultiplyPoint3x4(verts[v]);
                    if (wp.y >= rimCutoffY)
                    {
                        var r = Mathf.Sqrt((wp.x - cx) * (wp.x - cx) + (wp.z - cz) * (wp.z - cz));
                        if (r > 0.01f)
                        {
                            sumR += r;
                            if (r < minR)
                            {
                                minR = r;
                            }
                        }
                    }
                }
            }

            var avgR = sumR / count;
            var safeInnerRadius = minR < avgR * 0.98f ? Mathf.Lerp(minR, avgR, 0.25f) : avgR * 0.86f;
            innerDiameter = Mathf.Clamp(safeInnerRadius * 2f * 0.95f, 0.04f, bodyDiameter * 0.90f);
        }

        private void UpdateLiquidLevel()
        {
            if (coffeeLiquid == null)
            {
                return;
            }

            coffeeLiquid.gameObject.SetActive(sipsRemaining > 0);
            if (sipsRemaining <= 0)
            {
                return;
            }

            var fraction = sipsRemaining / (float)MaxSips;
            var lp = coffeeLiquid.localPosition;
            lp.y = Mathf.Lerp(liquidEmptyLocalY, liquidFullLocalY, fraction);
            coffeeLiquid.localPosition = lp;

            // Taper liquid disc radius slightly as coffee level drops into narrower lower cup bowl
            var radiusScale = Mathf.Lerp(0.76f, 1.0f, fraction);
            coffeeLiquid.localScale = new Vector3(
                liquidFullScale.x * radiusScale,
                liquidFullScale.y,
                liquidFullScale.z * radiusScale);
        }

        private Bounds ComputeRendererBounds()
        {
            var renderers = GetComponentsInChildren<Renderer>(true);
            var initialized = false;
            var bounds = new Bounds(transform.position, Vector3.one * 0.1f);
            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].name == "Coffee_Liquid")
                {
                    continue;
                }

                if (!initialized)
                {
                    bounds = renderers[i].bounds;
                    initialized = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }

            return bounds;
        }

        private static Vector3 CompensateScale(Vector3 lossy)
        {
            return new Vector3(
                1f / Mathf.Max(0.0001f, Mathf.Abs(lossy.x)),
                1f / Mathf.Max(0.0001f, Mathf.Abs(lossy.y)),
                1f / Mathf.Max(0.0001f, Mathf.Abs(lossy.z)));
        }
    }
}
