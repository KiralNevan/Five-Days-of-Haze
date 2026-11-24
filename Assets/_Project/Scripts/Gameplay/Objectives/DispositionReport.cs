using System;
using System.Collections.Generic;
using System.Text;

namespace FiveDaysOfHaze.Gameplay
{
    public readonly struct DispositionEntry
    {
        public DispositionEntry(
            string id,
            string title,
            int scheduledMinute,
            string timeText,
            ObjectiveState state,
            string progressText,
            bool isOptional,
            int order)
        {
            Id = id ?? string.Empty;
            Title = title ?? string.Empty;
            ScheduledMinute = scheduledMinute;
            TimeText = timeText ?? string.Empty;
            State = state;
            ProgressText = progressText ?? string.Empty;
            IsOptional = isOptional;
            Order = order;
        }

        public string Id { get; }

        public string Title { get; }

        public int ScheduledMinute { get; }

        public string TimeText { get; }

        public ObjectiveState State { get; }

        public string ProgressText { get; }

        public bool IsOptional { get; }

        public int Order { get; }
    }

    public static class DispositionReport
    {
        private readonly struct IndexedStatus
        {
            public IndexedStatus(ObjectiveStatus status, int index)
            {
                Status = status;
                Index = index;
            }

            public ObjectiveStatus Status { get; }

            public int Index { get; }
        }

        public static IReadOnlyList<ObjectiveStatus> FilterActiveVisible(IReadOnlyList<ObjectiveStatus> objectives)
        {
            if (objectives == null || objectives.Count == 0)
            {
                return Array.Empty<ObjectiveStatus>();
            }

            var indexed = new List<IndexedStatus>(objectives.Count);
            for (var i = 0; i < objectives.Count; i++)
            {
                var status = objectives[i];
                if (status == null || status.Definition == null)
                {
                    continue;
                }

                if (status.IsHidden || status.State != ObjectiveState.Active)
                {
                    continue;
                }

                indexed.Add(new IndexedStatus(status, i));
            }

            indexed.Sort(CompareStatuses);

            var result = new List<ObjectiveStatus>(indexed.Count);
            for (var i = 0; i < indexed.Count; i++)
            {
                result.Add(indexed[i].Status);
            }

            return result;
        }

        public static IReadOnlyList<DispositionEntry> BuildEntries(
            IReadOnlyList<ObjectiveStatus> objectives,
            long currentDamkarAllocated = 0L)
        {
            var filtered = FilterActiveVisible(objectives);
            if (filtered.Count == 0)
            {
                return Array.Empty<DispositionEntry>();
            }

            var entries = new List<DispositionEntry>(filtered.Count);
            for (var i = 0; i < filtered.Count; i++)
            {
                var status = filtered[i];
                var definition = status.Definition;
                entries.Add(new DispositionEntry(
                    status.Id,
                    status.Title,
                    definition.ScheduledMinute,
                    FormatTime(definition.ScheduledMinute),
                    status.State,
                    FormatProgress(status, currentDamkarAllocated),
                    status.IsOptional,
                    definition.Order));
            }

            return entries;
        }

        public static string FormatTime(int minuteOfDay)
        {
            if (minuteOfDay <= 0)
            {
                return string.Empty;
            }

            var hour = Math.Min(23, Math.Max(0, minuteOfDay / 60));
            var minute = Math.Min(59, Math.Max(0, minuteOfDay % 60));
            return hour.ToString("00") + ":" + minute.ToString("00");
        }

        public static string FormatProgress(ObjectiveStatus status, long currentDamkarAllocated = 0L)
        {
            if (status == null || status.Definition == null)
            {
                return string.Empty;
            }

            var definition = status.Definition;
            switch (definition.Kind)
            {
                case ObjectiveKind.DocumentCount:
                {
                    var target = Math.Max(1, status.Target);
                    var progress = Math.Max(0, Math.Min(status.Progress, target));
                    return progress + "/" + target;
                }
                case ObjectiveKind.BudgetMin:
                {
                    var targetAmount = Math.Max(0L, definition.TargetAmount);
                    var allocated = status.State == ObjectiveState.Completed
                        ? targetAmount
                        : currentDamkarAllocated > 0L
                            ? currentDamkarAllocated
                            : Math.Max(0L, status.ProgressAmount);
                    return "Rp " + FormatMillions(allocated) + " / " + FormatMillions(targetAmount);
                }
                default:
                {
                    var target = Math.Max(1, status.Target);
                    var progress = status.State == ObjectiveState.Completed
                        ? target
                        : Math.Max(0, Math.Min(status.Progress, target));
                    return progress + "/" + target;
                }
            }
        }

        public static string FormatEntryLine(DispositionEntry entry)
        {
            var marker = entry.State == ObjectiveState.Completed
                ? "[x]"
                : entry.State == ObjectiveState.Failed ? "[!]" : "[ ]";

            var sb = new StringBuilder();
            sb.Append(marker);
            sb.Append(' ');
            if (!string.IsNullOrEmpty(entry.TimeText))
            {
                sb.Append(entry.TimeText);
                sb.Append("  ");
            }

            sb.Append(entry.Title);

            if (!string.IsNullOrEmpty(entry.ProgressText))
            {
                sb.Append(" (");
                sb.Append(entry.ProgressText);
                sb.Append(')');
            }

            if (entry.IsOptional)
            {
                sb.Append(" \u2022 sekunder");
            }

            return sb.ToString();
        }

        public static void CountVisible(
            IReadOnlyList<ObjectiveStatus> objectives,
            out int completed,
            out int total,
            out int active,
            out int failed)
        {
            completed = 0;
            total = 0;
            active = 0;
            failed = 0;

            if (objectives == null)
            {
                return;
            }

            for (var i = 0; i < objectives.Count; i++)
            {
                var status = objectives[i];
                if (status == null || status.IsHidden)
                {
                    continue;
                }

                total++;
                switch (status.State)
                {
                    case ObjectiveState.Completed:
                        completed++;
                        break;
                    case ObjectiveState.Failed:
                        failed++;
                        break;
                    default:
                        active++;
                        break;
                }
            }
        }

        public static string FormatBody(
            IReadOnlyList<ObjectiveStatus> objectives,
            int day,
            int hotspotCount = 0,
            string airQuality = null,
            long currentDamkarAllocated = 0L)
        {
            CountVisible(objectives, out var completed, out var total, out _, out _);
            var entries = BuildEntries(objectives, currentDamkarAllocated);

            var sb = new StringBuilder();
            sb.Append("[DISPOSISI HARI INI]\n\n");
            sb.Append("Kegiatan selesai: ");
            sb.Append(completed);
            sb.Append('/');
            sb.Append(total);

            if (entries.Count > 0)
            {
                for (var i = 0; i < entries.Count; i++)
                {
                    sb.Append('\n');
                    sb.Append(FormatEntryLine(entries[i]));
                }
            }
            else if (total > 0)
            {
                sb.Append("\nSemua disposisi hari ini sudah selesai atau ditutup.");
            }
            else
            {
                sb.Append("\nBelum ada disposisi aktif untuk hari ini.");
            }

            if (hotspotCount > 0)
            {
                sb.Append("\n\n[i] ");
                sb.Append(hotspotCount);
                sb.Append(" titik panas \u2022 PM2.5 ");
                sb.Append(string.IsNullOrEmpty(airQuality) ? "-" : airQuality);
            }

            return sb.ToString();
        }

        public static string FormatSummary(IReadOnlyList<ObjectiveStatus> objectives, int day)
        {
            CountVisible(objectives, out var completed, out var total, out var active, out _);
            return "Hari " + Math.Max(1, day) +
                   "  \u2022  " + active + " disposisi aktif  \u2022  " +
                   completed + "/" + total + " selesai  \u2022  sinkron otomatis dengan agenda.";
        }

        private static string FormatMillions(long amount)
        {
            return (amount / 1_000_000L) + "jt";
        }

        private static int CompareStatuses(IndexedStatus left, IndexedStatus right)
        {
            var leftOrder = left.Status.Definition.Order > 0 ? left.Status.Definition.Order : int.MaxValue;
            var rightOrder = right.Status.Definition.Order > 0 ? right.Status.Definition.Order : int.MaxValue;
            var orderCmp = leftOrder.CompareTo(rightOrder);
            if (orderCmp != 0)
            {
                return orderCmp;
            }

            var leftMinute = left.Status.Definition.ScheduledMinute > 0 ? left.Status.Definition.ScheduledMinute : int.MaxValue;
            var rightMinute = right.Status.Definition.ScheduledMinute > 0 ? right.Status.Definition.ScheduledMinute : int.MaxValue;
            var minuteCmp = leftMinute.CompareTo(rightMinute);
            if (minuteCmp != 0)
            {
                return minuteCmp;
            }

            return left.Index.CompareTo(right.Index);
        }
    }
}
