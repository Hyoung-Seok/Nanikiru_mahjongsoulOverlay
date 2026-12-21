using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Threading;

namespace Nanikiru_mahjongsoulOverlay.Scripts.MatchLog
{
    internal class MatchLogDownloader
    {
        public event Action<string>? PaipuDetected;

        private DispatcherTimer? _timer;
        private bool _isRunning;
        private string _lastText = "";

        public void Start(Window window)
        {
            if (_isRunning)
                return;

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(500);
            _timer.Tick += OnTick;
            _timer.Start();
            _isRunning = true;
        }

        public void Stop()
        {
            if (!_isRunning || _timer == null)
                return;

            _timer.Stop();
            _timer.Tick -= OnTick;
            _isRunning = false;
        }

        private void OnTick(object? sender, EventArgs e)
        {
            string text = "";

            try
            {
                text = Clipboard.GetText();
                if (string.IsNullOrEmpty(text) || text == _lastText)
                    return;

                _lastText = text;
            }
            catch (COMException ex)
            {
                Debug.WriteLine($"Error accessing clipboard: {ex.Message}");
                return;
            }

            if(TryGetMahjongSoulUrl(text, out var url))
                PaipuDetected?.Invoke(url);
        }

        public static bool TryGetMahjongSoulUrl(string text, out string url)
        {
            var match = Regex.Match(text, @"https://\S+?[?&]paipu=[^&#\s]+");

            if(match.Success)
            {
                url = match.Value;
                return true;
            }

            url = "";
            return false;
        }

        public static bool TryParsePaipuId(string text, out string paipuId)
        {
            // ?paipu= 또는 &paipu=를 찾은 다음, &, #, 공백 문자가 나오기 전까지의 문자열을 id라는 이름으로 추출해라."
            var match = Regex.Match(text, @"[?&]paipu=(?<id>[^&#\s]+)");

            if(match.Success)
            {
                paipuId = match.Groups["id"].Value;
                return true;
            }

            paipuId = "";
            return false;
        }
    }
}
