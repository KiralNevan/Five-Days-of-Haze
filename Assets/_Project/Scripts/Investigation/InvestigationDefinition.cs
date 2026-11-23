using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace FiveDaysOfHaze.Investigation
{
    [Serializable]
    public sealed class InvestigationAnswer
    {
        [SerializeField] private string id;
        [SerializeField] private string text;
        [SerializeField] private float suspicionDelta;
        [SerializeField] private bool arrestsPlayer;
        [SerializeField, TextArea(2, 6)] private string reactionText;

        public string Id => id;

        public string Text => text;

        public float SuspicionDelta => suspicionDelta;

        public bool ArrestsPlayer => arrestsPlayer;

        public string ReactionText => reactionText;

        public void Configure(string answerId, string answerText, float delta, bool arrests, string reaction)
        {
            id = answerId;
            text = answerText;
            suspicionDelta = delta;
            arrestsPlayer = arrests;
            reactionText = reaction;
        }
    }

    [Serializable]
    public sealed class InvestigationQuestion
    {
        [SerializeField] private string id;
        [SerializeField, TextArea(2, 6)] private string text;
        [SerializeField] private InvestigationAnswer[] answers = Array.Empty<InvestigationAnswer>();

        public string Id => id;

        public string Text => text;

        public InvestigationAnswer[] Answers => answers;

        public InvestigationAnswer FindAnswer(string answerId)
        {
            if (answers == null || string.IsNullOrEmpty(answerId))
            {
                return null;
            }

            for (var i = 0; i < answers.Length; i++)
            {
                if (answers[i] != null && string.Equals(answers[i].Id, answerId, StringComparison.Ordinal))
                {
                    return answers[i];
                }
            }

            return null;
        }

        public void Configure(string questionId, string questionText, InvestigationAnswer[] questionAnswers)
        {
            id = questionId;
            text = questionText;
            answers = questionAnswers ?? Array.Empty<InvestigationAnswer>();
        }
    }

    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Investigation", fileName = "SO_Investigation")]
    public sealed class InvestigationDefinition : ScriptableObject
    {
        [FormerlySerializedAs("definitionId")]
        [SerializeField] private string eventId;
        [SerializeField] private string inspectorName = "Inspektur";
        [SerializeField] private string inspectorRole = "Inspektorat Kepolisian";
        [SerializeField, TextArea(2, 6)] private string openingText;
        [SerializeField] private float suspicionThreshold = 70f;
        [SerializeField] private int firstTriggerDay = 1;
        [SerializeField] private int lastTriggerDay = 4;
        [SerializeField] private int arrivalHour = 9;
        [SerializeField] private bool immediateTrigger;
        [SerializeField] private InvestigationQuestion[] questions = Array.Empty<InvestigationQuestion>();

        public string DefinitionId => string.IsNullOrEmpty(eventId) ? name : eventId;

        public string InspectorName => inspectorName;

        public string InspectorRole => inspectorRole;

        public string OpeningText => openingText;

        public float SuspicionThreshold => suspicionThreshold;

        public int FirstTriggerDay => firstTriggerDay;

        public int LastTriggerDay => lastTriggerDay;

        public int ArrivalHour => arrivalHour;

        public bool ImmediateTrigger => immediateTrigger;

        public InvestigationQuestion[] Questions => questions;

        public InvestigationQuestion FindQuestion(string questionId)
        {
            if (questions == null || string.IsNullOrEmpty(questionId))
            {
                return null;
            }

            for (var i = 0; i < questions.Length; i++)
            {
                if (questions[i] != null && string.Equals(questions[i].Id, questionId, StringComparison.Ordinal))
                {
                    return questions[i];
                }
            }

            return null;
        }

        public void Configure(
            string id,
            string inspector,
            string role,
            string opening,
            InvestigationQuestion[] questionList,
            float threshold = 70f,
            int firstDay = 1,
            int lastDay = 4,
            int hour = 9,
            bool immediate = false)
        {
            eventId = id;
            inspectorName = inspector;
            inspectorRole = role;
            openingText = opening;
            questions = questionList ?? Array.Empty<InvestigationQuestion>();
            suspicionThreshold = threshold;
            firstTriggerDay = firstDay;
            lastTriggerDay = lastDay;
            arrivalHour = hour;
            immediateTrigger = immediate;
        }
    }
}
