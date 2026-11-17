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
        public readonly string ChoiceId;

        public CallResolved(string callId, string choiceId)
        {
            CallId = callId;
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
}
