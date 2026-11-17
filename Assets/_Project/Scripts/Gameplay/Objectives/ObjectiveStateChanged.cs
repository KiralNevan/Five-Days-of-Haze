namespace FiveDaysOfHaze.Gameplay
{
    public readonly struct ObjectiveStateChanged
    {
        public readonly string ObjectiveId;
        public readonly string Title;
        public readonly ObjectiveState State;
        public readonly int Progress;
        public readonly int Target;
        public readonly long ProgressAmount;
        public readonly long TargetAmount;
        public readonly bool Optional;
        public readonly bool Hidden;

        public ObjectiveStateChanged(
            string objectiveId,
            string title,
            ObjectiveState state,
            int progress,
            int target,
            long progressAmount,
            long targetAmount,
            bool optional,
            bool hidden)
        {
            ObjectiveId = objectiveId;
            Title = title;
            State = state;
            Progress = progress;
            Target = target;
            ProgressAmount = progressAmount;
            TargetAmount = targetAmount;
            Optional = optional;
            Hidden = hidden;
        }
    }
}
