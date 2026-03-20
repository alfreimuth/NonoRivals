using System;

namespace NonoRivals.UI.Services
{
    public class UIStateService
    {
        public event Action? OnChange;

        public bool SuspensionModalDismissed { get; private set; }

        public DateTimeOffset? SuspensionEndsAtUtc { get; private set; }

        public string SuspensionReason { get; private set; } = "Cheating or other account issues";

        public bool IsSuspended
        {
            get
            {
                return SuspensionEndsAtUtc.HasValue && SuspensionEndsAtUtc.Value > DateTimeOffset.UtcNow;
            }
        }

        public TimeSpan RemainingSuspension
        {
            get
            {
                if (!SuspensionEndsAtUtc.HasValue)
                {
                    return TimeSpan.Zero;
                }

                TimeSpan remaining = SuspensionEndsAtUtc.Value - DateTimeOffset.UtcNow;

                if (remaining < TimeSpan.Zero)
                {
                    return TimeSpan.Zero;
                }

                return remaining;
            }
        }

        public void SuspendForTesting(int durationSeconds, string reason)
        {
            if (durationSeconds < 1)
            {
                durationSeconds = 1;
            }

            SuspensionEndsAtUtc = DateTimeOffset.UtcNow.AddSeconds(durationSeconds);
            SuspensionReason = string.IsNullOrWhiteSpace(reason)
                ? "Cheating or other account issues"
                : reason;

            SuspensionModalDismissed = false;
            NotifyStateChanged();
        }

        public void Unsuspend()
        {
            SuspensionEndsAtUtc = null;
            SuspensionReason = "Cheating or other account issues";
            SuspensionModalDismissed = false;
            NotifyStateChanged();
        }

        public void DismissSuspensionModal()
        {
            SuspensionModalDismissed = true;
            NotifyStateChanged();
        }

        public void ResetSuspensionModal()
        {
            SuspensionModalDismissed = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged()
        {
            OnChange?.Invoke();
        }
    }
}