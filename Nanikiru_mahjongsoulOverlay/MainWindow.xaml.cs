using Nanikiru_mahjongsoulOverlay.Scripts.MatchLog;
using System.Diagnostics;
using System.Windows;

namespace Nanikiru_mahjongsoulOverlay;

public partial class MainWindow : Window
{
    private MatchLogDownloader _downloader;

    public MainWindow()
    {
        InitializeComponent();

        _downloader = new MatchLogDownloader();
        _downloader.PaipuDetected += OnPaipuDetected;

        Loaded += (s, e) => _downloader.Start(this);
        Closed += (s, e) => _downloader.Stop();
    }

    private void OnPaipuDetected(string url)
    {
        var window = new MortalReviewWindow(url);
        window.ReportReady += reportUrl => Debug.WriteLine($"리포트 준비 완료: {reportUrl}");
        window.Show();
    }
}
