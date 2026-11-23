using System;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;

namespace FiveDaysOfHaze.Gameplay
{
    /// <summary>
    /// Evaluates narrative consequences across daily reports, resident aid refusals, briefcase exposure, and seal revocation.
    /// </summary>
    public sealed class ConsequenceSystem
    {
        public const string SealRevokedFlagId = "SealRevoked_D2";
        public const string SealFalloutAppliedFlagId = "consequence.segel.applied";
        public const string BriefcaseAcceptedFlagId = "KoperDiterima";
        public const string BriefcaseHiddenFlagId = "KoperDisembunyikan";
        public const string HospitalIgnoredFlagId = "RSDiabaikan";
        public const string ReportFalsifiedFlagId = "LaporanDimanipulasi";

        public const string RuleReportHonest = "report.honest";
        public const string RuleReportMinorDeviation = "report.deviation.minor";
        public const string RuleReportMajorDeviation = "report.deviation.major";
        public const string RuleBriefcaseExposed = "consequence.koper.exposed";
        public const string RuleSealFallout = "consequence.segel.fallout";

        private readonly EventBus _bus;
        private readonly MeterSystem _meters;
        private readonly GameState _state;

        public ConsequenceSystem(EventBus bus, MeterSystem meters, GameState state)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _meters = meters ?? throw new ArgumentNullException(nameof(meters));
            _state = state ?? throw new ArgumentNullException(nameof(state));

            _bus.Subscribe<DailyReportSubmitted>(OnDailyReportSubmitted);
            _bus.Subscribe<FlagChanged>(OnFlagChanged);
            _bus.Subscribe<DayEnded>(OnDayEnded);
        }

        public bool HideBriefcase()
        {
            return _state.SetFlag(BriefcaseHiddenFlagId, true);
        }

        private void OnDailyReportSubmitted(DailyReportSubmitted evt)
        {
            if (evt.Deviation <= 0)
            {
                _meters.Apply(RuleReportHonest);
                return;
            }

            if (evt.Deviation <= 3)
            {
                _meters.Apply(RuleReportMinorDeviation);
                return;
            }

            _meters.Apply(RuleReportMajorDeviation);
            _state.SetFlag(ReportFalsifiedFlagId, true);
        }

        private void OnFlagChanged(FlagChanged evt)
        {
            if (evt.Value && string.Equals(evt.FlagId, HospitalIgnoredFlagId, StringComparison.Ordinal))
            {
                _state.SetFlag(FireCondition.ResidentsIgnoredFlagId, true);
            }
        }

        private void OnDayEnded(DayEnded evt)
        {
            if (_meters.IsBusted)
            {
                return;
            }

            if (evt.Day >= 2 && _state.HasFlag(BriefcaseAcceptedFlagId) && !_state.HasFlag(BriefcaseHiddenFlagId))
            {
                _meters.Apply(RuleBriefcaseExposed);
            }

            if (evt.Day >= 3 && _state.HasFlag(SealRevokedFlagId) && !_state.HasFlag(SealFalloutAppliedFlagId))
            {
                _meters.Apply(RuleSealFallout);
                _state.SetFlag(SealFalloutAppliedFlagId, true);
            }
        }
    }
}
