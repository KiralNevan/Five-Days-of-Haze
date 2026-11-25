using System.Collections;
using FiveDaysOfHaze.Interaction;
using UnityEngine;

namespace FiveDaysOfHaze.Player
{
    public sealed class OfficeRoomRuntime : MonoBehaviour
    {
        private BoxCollider deskSolidBlocker;
        private ChairSeatInteractable aryaDeskChair;

        public ChairSeatInteractable AryaDeskChair => aryaDeskChair;

        public static OfficeRoomRuntime Ensure(
            Transform playerTransform,
            Vector3 deskSeatPosition,
            Quaternion deskSeatRotation,
            float deskSeatPitch,
            float deskSeatEyeHeight)
        {
            var existing = FindFirstObjectByType<OfficeRoomRuntime>();
            if (existing != null)
            {
                return existing;
            }

            var host = new GameObject("Office_RoomRuntime");
            var runtime = host.AddComponent<OfficeRoomRuntime>();
            runtime.Setup(deskSeatPosition, deskSeatRotation, deskSeatPitch, deskSeatEyeHeight);
            return runtime;
        }

        public void SetDeskBlockerEnabled(bool enabled)
        {
            if (deskSolidBlocker != null)
            {
                deskSolidBlocker.enabled = enabled;
            }
        }

        private void Setup(
            Vector3 deskSeatPosition,
            Quaternion deskSeatRotation,
            float deskSeatPitch,
            float deskSeatEyeHeight)
        {
            // 1. Spawn Arya's open-source executive desk chair (cloning Poly Haven CC0 modern_arm_chair_01) BEFORE rebuilding lounge colliders
            aryaDeskChair = BuildAryaDeskChair(deskSeatPosition, deskSeatRotation, deskSeatPitch, deskSeatEyeHeight);

            // 2. Fix all rotated Env_* furniture colliders with accurate unrotated world-space proxies
            RebuildEnvironmentFurnitureColliders();

            // 3. Build solid full-height blocker for Arya's main desk so standing player can never clip into it
            BuildMainDeskBlocker();

            // 4. Make Lounge Armchair & Chesterfield Sofa sittable
            ConfigureLoungeSeats();

            // 5. Fill Env_CoffeeMug with dark black coffee liquid and enable floating drink interaction
            ConfigureCoffeeMug();

            // 6. Wait 1 frame so dynamically spawned Assistant_Desk also gets a solid collider
            StartCoroutine(EnsureDynamicFurnitureColliders());
        }

        private IEnumerator EnsureDynamicFurnitureColliders()
        {
            yield return null;
            yield return null;

            var assistantDesk = GameObject.Find("Assistant_Desk");
            if (assistantDesk != null && assistantDesk.transform.Find("Collider_Proxy") == null)
            {
                if (TryComputeRendererBounds(assistantDesk, out var bounds))
                {
                    bounds.Encapsulate(new Vector3(bounds.center.x, 0f, bounds.center.z));
                    CreateWorldColliderProxy(assistantDesk.transform, "Collider_Proxy", bounds, false);
                }
            }
        }

        private ChairSeatInteractable BuildAryaDeskChair(
            Vector3 seatPosition,
            Quaternion seatRotation,
            float seatPitch,
            float seatEyeHeight)
        {
            var template = GameObject.Find("Env_LoungeArmchair");
            GameObject chairObj;

            var forward = seatRotation * Vector3.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f)
            {
                forward = Vector3.forward;
            }
            forward.Normalize();

            var right = Vector3.Cross(Vector3.up, forward).normalized;
            var chairPos = new Vector3(seatPosition.x, 0f, seatPosition.z) - forward * 0.08f;

            if (template != null)
            {
                chairObj = Instantiate(template);
                chairObj.name = "Env_AryaDeskChair";

                // Remove any existing colliders on cloned template so we fit clean fresh ones
                var oldCols = chairObj.GetComponentsInChildren<Collider>(true);
                for (var i = 0; i < oldCols.Length; i++)
                {
                    DestroyImmediate(oldCols[i]);
                }

                // Orient chair to face the same direction as Arya (toward the monitor).
                // Poly Haven modern_arm_chair_01 faces local +Z; match seatRotation directly.
                chairObj.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
                chairObj.transform.position = chairPos;

                if (TryComputeRendererBounds(chairObj, out var b))
                {
                    var currentHeight = Mathf.Max(0.1f, b.size.y);
                    var scaleFactor = 0.92f / currentHeight;
                    chairObj.transform.localScale *= scaleFactor;
                    if (TryComputeRendererBounds(chairObj, out var sb))
                    {
                        var snap = new Vector3(chairPos.x - sb.center.x, -sb.min.y, chairPos.z - sb.center.z);
                        chairObj.transform.position += snap;
                    }
                }
            }
            else
            {
                chairObj = BuildFallbackDeskChair(chairPos, Quaternion.LookRotation(forward, Vector3.up));
            }

            if (!TryComputeRendererBounds(chairObj, out var finalBounds))
            {
                finalBounds = new Bounds(chairPos + Vector3.up * 0.45f, new Vector3(0.65f, 0.90f, 0.65f));
            }

            var solidBounds = new Bounds(
                new Vector3(finalBounds.center.x, finalBounds.size.y * 0.5f, finalBounds.center.z),
                new Vector3(finalBounds.size.x * 0.92f, finalBounds.size.y, finalBounds.size.z * 0.92f));
            var solidCol = CreateWorldColliderProxy(chairObj.transform, "Collider_Proxy", solidBounds, false);

            var aimBounds = new Bounds(
                new Vector3(finalBounds.center.x, Mathf.Max(0.45f, finalBounds.center.y), finalBounds.center.z),
                new Vector3(Mathf.Max(0.76f, finalBounds.size.x * 1.12f), Mathf.Max(0.96f, finalBounds.size.y * 1.06f), Mathf.Max(0.76f, finalBounds.size.z * 1.12f)));
            var aimCol = CreateWorldColliderProxy(chairObj.transform, "Seat_AimTrigger", aimBounds, true);

            // Safe stand-up exit behind/beside the desk chair so player never spawns inside the desk
            var exitPos = new Vector3(seatPosition.x, 0f, seatPosition.z) - forward * 0.72f + right * 0.15f;

            var seat = chairObj.AddComponent<ChairSeatInteractable>();
            seat.Configure(
                "DUDUK",
                seatPosition,
                seatRotation,
                seatPitch,
                seatEyeHeight,
                exitPos,
                true,
                solidCol,
                aimCol);
            seat.SetOccupied(true);
            return seat;
        }

        private void RebuildEnvironmentFurnitureColliders()
        {
            var allTransforms = FindObjectsByType<Transform>(FindObjectsSortMode.None);
            for (var i = 0; i < allTransforms.Length; i++)
            {
                var tr = allTransforms[i];
                if (tr == null || !tr.name.StartsWith("Env_"))
                {
                    continue;
                }

                if (tr.name == "Env_AryaDeskChair" ||
                    tr.name == "Env_CoffeeMug" ||
                    tr.name == "Env_CeilingFan" ||
                    tr.name.Contains("Frame") ||
                    tr.name.Contains("Books") ||
                    tr.name.Contains("Light") ||
                    tr.name.Contains("Clock") ||
                    tr.name.Contains("Notepad") ||
                    tr.name.Contains("Binder"))
                {
                    continue;
                }

                // Disable rotated root BoxColliders and replace with accurate world-space unrotated proxy
                var rootBoxes = tr.GetComponents<BoxCollider>();
                var hadCollider = rootBoxes.Length > 0;
                for (var c = 0; c < rootBoxes.Length; c++)
                {
                    rootBoxes[c].enabled = false;
                }

                if (!hadCollider &&
                    tr.name != "Env_Sofa" &&
                    tr.name != "Env_CoffeeTable" &&
                    tr.name != "Env_LoungeArmchair" &&
                    tr.name != "Env_DrawerCabinet" &&
                    tr.name != "Env_StandingFan" &&
                    tr.name != "Env_PottedPlant")
                {
                    continue;
                }

                if (tr.Find("Collider_Proxy") != null)
                {
                    continue;
                }

                if (!TryComputeRendererBounds(tr.gameObject, out var bounds))
                {
                    continue;
                }

                // Keep actual furniture height (never inflate low coffee table above mug sitting on top of it)
                var min = new Vector3(bounds.min.x, 0f, bounds.min.z);
                var max = new Vector3(bounds.max.x, Mathf.Max(0.38f, bounds.max.y), bounds.max.z);
                var fitted = new Bounds((min + max) * 0.5f, max - min);
                CreateWorldColliderProxy(tr, "Collider_Proxy", fitted, false);
            }
        }

        private void BuildMainDeskBlocker()
        {
            var deskTop = GameObject.Find("Desk_Top");
            if (deskTop == null)
            {
                return;
            }

            if (!TryComputeRendererBounds(deskTop, out var bounds))
            {
                return;
            }

            // Include desk legs if present
            string[] legNames = { "Desk_Leg_FL", "Desk_Leg_FR", "Desk_Leg_BL", "Desk_Leg_BR", "Desk_Panel" };
            for (var i = 0; i < legNames.Length; i++)
            {
                var part = GameObject.Find(legNames[i]);
                if (part != null && TryComputeRendererBounds(part, out var partBounds))
                {
                    bounds.Encapsulate(partBounds);
                }
            }

            var min = new Vector3(bounds.min.x - 0.03f, 0f, bounds.min.z - 0.03f);
            var max = new Vector3(bounds.max.x + 0.03f, Mathf.Max(1.05f, bounds.max.y + 0.15f), bounds.max.z + 0.03f);
            var deskBounds = new Bounds((min + max) * 0.5f, max - min);

            deskSolidBlocker = CreateWorldColliderProxy(transform, "Desk_SolidBlocker", deskBounds, false);
            // Starts disabled because Arya starts seated at the desk
            deskSolidBlocker.enabled = false;
        }

        private void ConfigureLoungeSeats()
        {
            var coffeeTable = GameObject.Find("Env_CoffeeTable");
            var lookTarget = coffeeTable != null && TryComputeRendererBounds(coffeeTable, out var tableBounds)
                ? tableBounds.center
                : new Vector3(3.15f, 0.42f, -1.90f);

            var armchair = GameObject.Find("Env_LoungeArmchair");
            if (armchair != null && armchair.GetComponent<ChairSeatInteractable>() == null && TryComputeRendererBounds(armchair, out var armBounds))
            {
                var dir = lookTarget - armBounds.center;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.001f)
                {
                    dir = armchair.transform.forward;
                    dir.y = 0f;
                }
                dir.Normalize();

                var seatPos = new Vector3(armBounds.center.x, 0f, armBounds.center.z) + dir * 0.06f;
                var side = Vector3.Cross(Vector3.up, dir).normalized;
                var exitPos = seatPos + dir * 0.72f - side * 0.42f;
                exitPos.y = 0f;

                var solidCol = armchair.transform.Find("Collider_Proxy")?.GetComponent<Collider>();
                var aimBounds = new Bounds(armBounds.center, new Vector3(armBounds.size.x * 1.08f, armBounds.size.y * 1.06f, armBounds.size.z * 1.08f));
                var aimCol = CreateWorldColliderProxy(armchair.transform, "Seat_AimTrigger", aimBounds, true);

                var seat = armchair.AddComponent<ChairSeatInteractable>();
                seat.Configure(
                    "DUDUK DI KURSI",
                    seatPos,
                    Quaternion.LookRotation(dir, Vector3.up),
                    8f,
                    1.22f,
                    exitPos,
                    false,
                    solidCol,
                    aimCol);
            }

            var sofa = GameObject.Find("Env_Sofa");
            if (sofa != null && sofa.GetComponent<ChairSeatInteractable>() == null && TryComputeRendererBounds(sofa, out var sofaBounds))
            {
                var dir = lookTarget - sofaBounds.center;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.001f)
                {
                    dir = Vector3.left;
                }
                dir.Normalize();

                var seatPos = new Vector3(sofaBounds.center.x, 0f, sofaBounds.center.z) + dir * 0.10f;
                var side = Vector3.Cross(Vector3.up, dir).normalized;
                // Exit cleanly to the open side near the front of the sofa (away from the coffee table)
                var exitPos = seatPos + dir * 0.65f + side * 0.95f;
                exitPos.y = 0f;

                var solidCol = sofa.transform.Find("Collider_Proxy")?.GetComponent<Collider>();
                var aimBounds = new Bounds(sofaBounds.center, new Vector3(sofaBounds.size.x * 1.05f, sofaBounds.size.y * 1.08f, sofaBounds.size.z * 1.05f));
                var aimCol = CreateWorldColliderProxy(sofa.transform, "Seat_AimTrigger", aimBounds, true);

                var seat = sofa.AddComponent<ChairSeatInteractable>();
                seat.Configure(
                    "DUDUK DI SOFA",
                    seatPos,
                    Quaternion.LookRotation(dir, Vector3.up),
                    10f,
                    1.18f,
                    exitPos,
                    false,
                    solidCol,
                    aimCol);
            }
        }

        private void ConfigureCoffeeMug()
        {
            var mug = GameObject.Find("Env_CoffeeMug");
            if (mug == null)
            {
                return;
            }

            var interactable = mug.GetComponent<CoffeeMugInteractable>();
            if (interactable == null)
            {
                interactable = mug.AddComponent<CoffeeMugInteractable>();
            }

            interactable.Initialize();
        }

        private static GameObject BuildFallbackDeskChair(Vector3 position, Quaternion rotation)
        {
            var root = new GameObject("Env_AryaDeskChair");
            root.transform.position = position;
            root.transform.rotation = rotation;

            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var leather = new Material(shader) { color = new Color(0.14f, 0.11f, 0.09f, 1f) };
            var metal = new Material(shader) { color = new Color(0.18f, 0.18f, 0.20f, 1f) };

            CreateChairPart(root.transform, "Seat", PrimitiveType.Cube, new Vector3(0f, 0.46f, 0f), new Vector3(0.54f, 0.08f, 0.52f), leather);
            CreateChairPart(root.transform, "Back", PrimitiveType.Cube, new Vector3(0f, 0.76f, -0.23f), new Vector3(0.52f, 0.52f, 0.07f), leather);
            CreateChairPart(root.transform, "Post", PrimitiveType.Cylinder, new Vector3(0f, 0.23f, 0f), new Vector3(0.06f, 0.22f, 0.06f), metal);
            CreateChairPart(root.transform, "BaseA", PrimitiveType.Cube, new Vector3(0f, 0.04f, 0f), new Vector3(0.56f, 0.04f, 0.06f), metal);
            CreateChairPart(root.transform, "BaseB", PrimitiveType.Cube, new Vector3(0f, 0.04f, 0f), new Vector3(0.06f, 0.04f, 0.56f), metal);

            return root;
        }

        private static void CreateChairPart(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            var col = go.GetComponent<Collider>();
            if (col != null)
            {
                DestroyImmediate(col);
            }

            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static BoxCollider CreateWorldColliderProxy(Transform parent, string name, Bounds worldBounds, bool isTrigger)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, true);
            go.transform.position = worldBounds.center;
            go.transform.rotation = Quaternion.identity;
            var lossy = parent.lossyScale;
            go.transform.localScale = new Vector3(
                1f / Mathf.Max(0.0001f, Mathf.Abs(lossy.x)),
                1f / Mathf.Max(0.0001f, Mathf.Abs(lossy.y)),
                1f / Mathf.Max(0.0001f, Mathf.Abs(lossy.z)));

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = isTrigger;
            col.size = worldBounds.size;
            return col;
        }

        private static bool TryComputeRendererBounds(GameObject go, out Bounds bounds)
        {
            var renderers = go.GetComponentsInChildren<Renderer>(true);
            var any = false;
            bounds = new Bounds(go.transform.position, Vector3.zero);
            for (var i = 0; i < renderers.Length; i++)
            {
                if (!renderers[i].enabled)
                {
                    continue;
                }

                if (!any)
                {
                    bounds = renderers[i].bounds;
                    any = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }

            return any;
        }
    }
}
