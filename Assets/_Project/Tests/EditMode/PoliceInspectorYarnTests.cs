using System;
using System.IO;
using FiveDaysOfHaze.Investigation;
using NUnit.Framework;
using UnityEditor;
using Yarn.Unity;

namespace FiveDaysOfHaze.Tests
{
    public sealed class PoliceInspectorYarnTests
    {
        private const string ProjectPath = "Assets/_Project/Data/Dialogue/PoliceInspector.yarnproject";
        private const string SourcePath = "Assets/_Project/Data/Dialogue/PoliceInspector.yarn";
        private const string DefinitionPath = "Assets/_Project/Data/Investigations/PoliceInspector.asset";

        private static YarnProject LoadProject()
        {
            return AssetDatabase.LoadAssetAtPath<YarnProject>(ProjectPath);
        }

        private static InvestigationDefinition LoadDefinition()
        {
            return AssetDatabase.LoadAssetAtPath<InvestigationDefinition>(DefinitionPath);
        }

        private static string NodeName(string questionId)
        {
            return "Question_" + questionId.Replace('.', '_');
        }

        [Test]
        public void PoliceInspectorYarn_Compiles()
        {
            var project = LoadProject();
            Assert.IsNotNull(project, "The police inspector Yarn project is missing.");
            Assert.IsNotNull(project.Program, "The police inspector Yarn project failed to compile.");
        }

        [Test]
        public void PoliceInspectorYarn_ContainsEveryQuestionNode()
        {
            var project = LoadProject();
            var definition = LoadDefinition();
            Assert.IsNotNull(project);
            Assert.IsNotNull(project.Program);
            Assert.IsNotNull(definition);

            var nodes = project.NodeNames;
            foreach (var question in definition.Questions)
            {
                CollectionAssert.Contains(nodes, NodeName(question.Id), "Missing Yarn node for " + question.Id);
            }
        }

        [Test]
        public void PoliceInspectorYarn_ContainsIntroAndClosingNodes()
        {
            var project = LoadProject();
            Assert.IsNotNull(project);
            Assert.IsNotNull(project.Program);

            var nodes = project.NodeNames;
            CollectionAssert.Contains(nodes, "Intro", "Missing the inspector introduction node.");
            CollectionAssert.Contains(nodes, "Closing", "Missing the inspector closing node.");
        }

        [Test]
        public void PoliceInspectorYarn_TagsEveryQuestionLine()
        {
            var definition = LoadDefinition();
            Assert.IsNotNull(definition);

            var source = File.ReadAllText(SourcePath);
            var count = 0;
            var index = 0;
            while ((index = source.IndexOf("#question", index, StringComparison.Ordinal)) >= 0)
            {
                count++;
                index += "#question".Length;
            }

            Assert.AreEqual(definition.Questions.Length, count, "Every question node needs one #question line.");
        }

        [Test]
        public void PoliceInspectorYarn_ContainsEveryAnswerId()
        {
            var definition = LoadDefinition();
            Assert.IsNotNull(definition);

            var source = File.ReadAllText(SourcePath);
            foreach (var question in definition.Questions)
            {
                foreach (var answer in question.Answers)
                {
                    StringAssert.Contains("#answer:" + answer.Id, source, "Missing answer metadata for " + answer.Id);
                }
            }
        }
    }
}
