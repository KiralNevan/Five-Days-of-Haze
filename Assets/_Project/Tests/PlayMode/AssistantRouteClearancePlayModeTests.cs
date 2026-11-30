using System.Collections;
using System.Reflection;
using FiveDaysOfHaze.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FiveDaysOfHaze.Tests.PlayMode
{
    public sealed class AssistantRouteClearancePlayModeTests
    {
        private const string SceneName = "Office";
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        [UnityTest]
        public IEnumerator OfficeScene_AssistantRoutes_AreClear()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            var presenter = Object.FindFirstObjectByType<AssistantPresenter>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            Assert.IsNotNull(presenter, "Bu Ratna is missing from the Office scene.");

            var assistant = GameObject.Find("Assistant_Station/Assistant_NPC");
            var chair = GameObject.Find("Assistant_Station/Assistant_Chair");
            var printer = GameObject.Find("Env_Printer");
            Assert.IsNotNull(assistant, "Bu Ratna is missing from the Office scene.");
            Assert.IsNotNull(printer, "Env_Printer is missing from the Office scene.");

            Physics.SyncTransforms();

            var printerCollider = printer.GetComponentInChildren<Collider>();
            Assert.IsNotNull(printerCollider, "Env_Printer has no collider.");

            var printerPoint = GetField<Vector3>(presenter, "_printerPoint");
            Assert.IsFalse(
                printerCollider.bounds.Contains(new Vector3(printerPoint.x, printerCollider.bounds.center.y, printerPoint.z)),
                "Bu Ratna's printer stand point is inside the printer collider.");

            var routes = new[]
            {
                ("printer", GetField<Vector3[]>(presenter, "_printerRoute")),
                ("delivery", GetField<Vector3[]>(presenter, "_deliveryRoute")),
                ("return", GetField<Vector3[]>(presenter, "_returnRoute")),
                ("briefing", BuildReturnRoute(presenter, assistant.transform.position))
            };

            for (var routeIndex = 0; routeIndex < routes.Length; routeIndex++)
            {
                var routeName = routes[routeIndex].Item1;
                var points = routes[routeIndex].Item2;
                Assert.IsNotNull(points, routeName + " route is missing.");
                Assert.GreaterOrEqual(points.Length, 2, routeName + " route needs at least two points.");

                for (var i = 0; i < points.Length - 1; i++)
                {
                    var from = points[i];
                    var to = points[i + 1];
                    var steps = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(from, to) / 0.1f));
                    for (var step = 0; step <= steps; step++)
                    {
                        var point = Vector3.Lerp(from, to, (float)step / steps);
                        var hits = Physics.OverlapCapsule(
                            point + Vector3.up * 0.4f,
                            point + Vector3.up * 1.4f,
                            0.3f,
                            ~0,
                            QueryTriggerInteraction.Ignore);

                        for (var hitIndex = 0; hitIndex < hits.Length; hitIndex++)
                        {
                            var hit = hits[hitIndex];
                            if (assistant != null && hit.transform.IsChildOf(assistant.transform))
                            {
                                continue;
                            }

                            if (chair != null && hit.transform.IsChildOf(chair.transform))
                            {
                                continue;
                            }

                            var owner = hit.transform.parent != null ? hit.transform.parent.name : "?";
                            Assert.Fail(
                                "{0} route segment {1} hits {2} under {3} at {4} bounds {5}.",
                                routeName,
                                i,
                                hit.name,
                                owner,
                                point,
                                hit.bounds);
                        }
                    }
                }
            }
        }

        [UnityTest]
        public IEnumerator OfficeScene_AssistantCollider_OpensDialogue()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;

            var office = Object.FindFirstObjectByType<OfficeSession>();
            var view = Object.FindFirstObjectByType<AssistantView>();
            Assert.IsNotNull(office, "OfficeSession is missing from the Office scene.");
            Assert.IsNotNull(view, "AssistantView is missing from the Office scene.");

            office.CloseAssistantDialog();
            yield return null;

            var assistant = GameObject.Find("Assistant_Station/Assistant_NPC");
            Assert.IsNotNull(assistant, "Bu Ratna is missing from the Office scene.");

            var proxy = assistant.GetComponent<AssistantInteractionProxy>();
            Assert.IsNotNull(proxy, "AssistantInteractionProxy is missing from Bu Ratna.");
            Assert.AreEqual("BICARA BU RATNA", proxy.InteractionLabel);

            proxy.Interact();
            yield return null;

            Assert.IsTrue(view.IsVisible, "Interacting with Bu Ratna should open her dialogue.");
        }

        private static Vector3[] BuildReturnRoute(AssistantPresenter presenter, Vector3 from)
        {
            var method = presenter.GetType().GetMethod("BuildReturnRouteFrom", Private);
            Assert.IsNotNull(method, "BuildReturnRouteFrom was not found.");
            return (Vector3[])method.Invoke(presenter, new object[] { from });
        }

        private static T GetField<T>(object target, string name)
        {
            var field = target.GetType().GetField(name, Private);
            Assert.IsNotNull(field, name + " field was not found.");
            return (T)field.GetValue(target);
        }
    }
}
