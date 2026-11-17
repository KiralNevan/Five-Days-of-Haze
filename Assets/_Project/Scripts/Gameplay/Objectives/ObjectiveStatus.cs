namespace FiveDaysOfHaze.Gameplay
{
    public sealed class ObjectiveStatus
    {
        public ObjectiveStatus(ObjectiveDefinition definition)
        {
            Definition = definition;
            State = ObjectiveState.Active;
            Target = definition != null ? definition.TargetCount : 1;
        }

        public ObjectiveDefinition Definition { get; }

        public ObjectiveState State { get; internal set; }

        public int Progress { get; internal set; }

        public int Target { get; }

        public long ProgressAmount { get; internal set; }

        public bool IsOptional => Definition != null && Definition.Optional;

        public bool IsHidden => Definition != null && Definition.Hidden;

        public string Id => Definition != null ? Definition.Id : string.Empty;

        public string Title => Definition != null ? Definition.Title : string.Empty;
    }
}
