namespace FiveDaysOfHaze.Gameplay
{
    public readonly struct FireConditionChanged
    {
        public readonly float Containment;
        public readonly bool ApiTertangani;

        public FireConditionChanged(float containment, bool apiTertangani)
        {
            Containment = containment;
            ApiTertangani = apiTertangani;
        }
    }
}
