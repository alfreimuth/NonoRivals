using System;

namespace NonoRivals.UI.Services
{
    public class UIStateService
    {
        private static bool _suspensionModalDismissed;
        private static DateTimeOffset? _suspensionEndsAtUtc;
        private static string _suspensionReason = "Cheating or other account issues";

        public event Action? OnChange;

        public bool SuspensionModalDismissed
        {
            get
            {
                return _suspensionModalDismissed;
            }
        }

        public DateTimeOffset? SuspensionEndsAtUtc
        {
            get
            {
                return _suspensionEndsAtUtc;
            }
        }

        public string SuspensionReason
        {
            get
            {
                return _suspensionReason;
            }
        }

        public bool IsSuspended
        {
            get
            {
                return _suspensionEndsAtUtc.HasValue && _suspensionEndsAtUtc.Value > DateTimeOffset.UtcNow;
            }
        }

        public TimeSpan RemainingSuspension
        {
            get
            {
                if (!_suspensionEndsAtUtc.HasValue)
                {
                    return TimeSpan.Zero;
                }

                TimeSpan remaining = _suspensionEndsAtUtc.Value - DateTimeOffset.UtcNow;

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

            _suspensionEndsAtUtc = DateTimeOffset.UtcNow.AddSeconds(durationSeconds);
            _suspensionReason = string.IsNullOrWhiteSpace(reason)
                ? "Cheating or other account issues"
                : reason;

            _suspensionModalDismissed = false;
            NotifyStateChanged();
        }

        public void Unsuspend()
        {
            _suspensionEndsAtUtc = null;
            _suspensionReason = "Cheating or other account issues";
            _suspensionModalDismissed = false;
            NotifyStateChanged();
        }

        public void DismissSuspensionModal()
        {
            _suspensionModalDismissed = true;
            NotifyStateChanged();
        }

        public void ResetSuspensionModal()
        {
            _suspensionModalDismissed = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged()
        {
            OnChange?.Invoke();
        }
    }
}