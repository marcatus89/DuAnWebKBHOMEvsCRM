using System;
using System.Timers;

namespace DoAnTotNghiep.Services
{
    public class ToastService : IDisposable
    {
        public event Action<string, ToastLevel>? OnShow;
        public event Action? OnHide;

        // Sử dụng System.Timers.Timer, không phải System.Threading.Timer
        private System.Timers.Timer? _countdownTimer;

        public void ShowToast(string message, ToastLevel level)
        {
            OnShow?.Invoke(message, level);
            StartCountdown();
        }

        private void StartCountdown()
        {
            if (_countdownTimer == null)
            {
                _countdownTimer = new System.Timers.Timer(5000); // 5 giây
                _countdownTimer.Elapsed += HideToast;
                _countdownTimer.AutoReset = false;
            }

            if (_countdownTimer.Enabled)
            {
                _countdownTimer.Stop();
            }

            _countdownTimer.Start();
        }

        private void HideToast(object? sender, ElapsedEventArgs e)
        {
            OnHide?.Invoke();
        }

        public void Dispose()
        {
            if (_countdownTimer != null)
            {
                _countdownTimer.Dispose();
                _countdownTimer = null;
            }
        }
    }

    public enum ToastLevel
    {
        Info,
        Success,
        Warning,
        Error
    }
}
