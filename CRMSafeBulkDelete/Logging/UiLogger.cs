using System;
using System.Windows.Forms; 


namespace CRMSafeBulkDelete.Logging
{
    public class UiLogger : ILogger
    {
        private readonly TextBox _logTextBox;
        private readonly Label _statusLabel;



        public UiLogger(TextBox logTextBox, Label statusLabel)
        {
            _logTextBox = logTextBox;
            _statusLabel = statusLabel;
        }

        public void Info(string message)
        {
            AppendLog($"[INFO] {message}");
        }

        public void Warning(string message)
        {
            AppendLog($"[⚠️] {message}");
        }

        public void Error(string message)
        {
            AppendLog($"[❌] {message}");
        }

        public void Success(string message)
        {
            AppendLog($"[✅] {message}");
        }

        private void AppendLog(string message)
        {
            try
            {
                _logTextBox.BeginInvoke(new Action(() => {
                    _logTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
                    _logTextBox.ScrollToCaret();
                }));
            }
            catch { }
        }

        public void SetStatus(string message)
        {
            try
            {
                if (_statusLabel.InvokeRequired)
                {
                    _statusLabel.Invoke(new Action(() => {
                        _statusLabel.Text = message;
                    }));
                }
                else
                {
                    _statusLabel.Text = message;
                }
            }
            catch { }
        }
    }
}