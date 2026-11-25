using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class AssistantAnimationClipTests
    {
        private const string ClipsFolder = "Assets/_Project/Art/Characters/Assistant/Animation/Clips/";

        [TestCase("StandingIdle", true)]
        [TestCase("SittingIdle", true)]
        [TestCase("SittingTalking", true)]
        [TestCase("Walk", true)]
        [TestCase("StandUp", false)]
        [TestCase("SitDown", false)]
        public void AssistantClip_HasExpectedLoopSetting(string clipName, bool expectedLoop)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ClipsFolder + clipName + ".anim");

            Assert.IsNotNull(clip, clipName + " clip is missing.");
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            Assert.AreEqual(expectedLoop, settings.loopTime, clipName + " has the wrong loop setting.");
        }
    }
}
