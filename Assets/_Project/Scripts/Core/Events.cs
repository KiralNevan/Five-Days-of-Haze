namespace FiveDaysOfHaze.Core
{
    public readonly struct HourChanged
    {
        public readonly int Day;
        public readonly int Hour;

        public HourChanged(int day, int hour)
        {
            Day = day;
            Hour = hour;
        }
    }

    public readonly struct DayStarted
    {
        public readonly int Day;

        public DayStarted(int day)
        {
            Day = day;
        }
    }

    public readonly struct DayEnded
    {
        public readonly int Day;

        public DayEnded(int day)
        {
            Day = day;
        }
    }

    public readonly struct ClockResumed
    {
        public readonly int Day;

        public ClockResumed(int day)
        {
            Day = day;
        }
    }

    public readonly struct ShiftEnded
    {
        public readonly int Day;
        public readonly int Minutes;

        public ShiftEnded(int day, int minutes)
        {
            Day = day;
            Minutes = minutes;
        }
    }

    public readonly struct DocumentStamped
    {
        public readonly string DocumentId;
        public readonly bool Approved;
        public readonly string Reason;

        public DocumentStamped(string documentId, bool approved, string reason = null)
        {
            DocumentId = documentId;
            Approved = approved;
            Reason = reason;
        }
    }

    public readonly struct DocumentOpened
    {
        public readonly string DocumentId;

        public DocumentOpened(string documentId)
        {
            DocumentId = documentId;
        }
    }

    public readonly struct DailyReportSubmitted
    {
        public readonly int Day;
        public readonly int Deviation;

        public DailyReportSubmitted(int day, int deviation)
        {
            Day = day;
            Deviation = deviation;
        }
    }

    public readonly struct MeetingStarted
    {
        public readonly string MeetingId;

        public MeetingStarted(string meetingId)
        {
            MeetingId = meetingId;
        }
    }

    public readonly struct MeetingResolved
    {
        public readonly string MeetingId;
        public readonly string ChoiceId;
        public readonly string RuleId;
        public readonly bool Applied;

        public MeetingResolved(string meetingId, string choiceId, string ruleId, bool applied)
        {
            MeetingId = meetingId;
            ChoiceId = choiceId;
            RuleId = ruleId;
            Applied = applied;
        }
    }

    public readonly struct CallResolved
    {
        public readonly string CallId;
        public readonly string ObjectiveId;
        public readonly string ChoiceId;

        public CallResolved(string callId, string choiceId)
            : this(callId, callId, choiceId)
        {
        }

        public CallResolved(string callId, string objectiveId, string choiceId)
        {
            CallId = callId;
            ObjectiveId = objectiveId;
            ChoiceId = choiceId;
        }
    }

    public readonly struct TabOpened
    {
        public readonly string TabId;

        public TabOpened(string tabId)
        {
            TabId = tabId;
        }
    }

    public readonly struct ItemInspected
    {
        public readonly string ItemId;

        public ItemInspected(string itemId)
        {
            ItemId = itemId;
        }
    }

    public readonly struct FlagChanged
    {
        public readonly string FlagId;
        public readonly bool Value;

        public FlagChanged(string flagId, bool value)
        {
            FlagId = flagId;
            Value = value;
        }
    }

    public readonly struct InstantBusted
    {
        public readonly int Day;
        public readonly float Suspicion;

        public InstantBusted(int day, float suspicion)
        {
            Day = day;
            Suspicion = suspicion;
        }
    }

    public readonly struct PlayerArrested
    {
        public readonly string Reason;

        public PlayerArrested(string reason)
        {
            Reason = reason;
        }
    }

    public readonly struct InspectorScheduled
    {
        public readonly int TriggerDay;
        public readonly int ArrivalDay;

        public InspectorScheduled(int triggerDay, int arrivalDay)
        {
            TriggerDay = triggerDay;
            ArrivalDay = arrivalDay;
        }
    }

    public readonly struct InspectorArrived
    {
        public readonly int Day;
        public readonly string DefinitionId;

        public InspectorArrived(int day, string definitionId)
        {
            Day = day;
            DefinitionId = definitionId;
        }
    }

    public readonly struct InspectorQuestionAsked
    {
        public readonly string QuestionId;
        public readonly int Index;
        public readonly int Total;

        public InspectorQuestionAsked(string questionId, int index, int total)
        {
            QuestionId = questionId;
            Index = index;
            Total = total;
        }
    }

    public readonly struct InspectorAnswerEvaluated
    {
        public readonly string QuestionId;
        public readonly string AnswerId;
        public readonly float SuspicionDelta;
        public readonly bool ArrestsPlayer;
        public readonly float NewSuspicion;

        public InspectorAnswerEvaluated(
            string questionId,
            string answerId,
            float suspicionDelta,
            bool arrestsPlayer,
            float newSuspicion)
        {
            QuestionId = questionId;
            AnswerId = answerId;
            SuspicionDelta = suspicionDelta;
            ArrestsPlayer = arrestsPlayer;
            NewSuspicion = newSuspicion;
        }
    }

    public readonly struct InvestigationFinished
    {
        public readonly int Day;
        public readonly int QuestionsAnswered;

        public InvestigationFinished(int day, int questionsAnswered)
        {
            Day = day;
            QuestionsAnswered = questionsAnswered;
        }
    }

    public readonly struct CallMissed
    {
        public readonly string CallId;
        public readonly string RuleId;

        public CallMissed(string callId, string ruleId)
        {
            CallId = callId;
            RuleId = ruleId;
        }
    }

    public readonly struct DocumentDelivered
    {
        public readonly string DocumentId;

        public DocumentDelivered(string documentId)
        {
            DocumentId = documentId;
        }
    }
}
