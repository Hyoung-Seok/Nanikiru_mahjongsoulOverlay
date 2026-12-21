using Microsoft.Web.WebView2.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Nanikiru_mahjongsoulOverlay
{
    public partial class MortalReviewWindow : Window
    {
        public event Action<string>? ReportReady;

        public MortalReviewWindow(string url)
        {
            InitializeComponent();

            Loaded += async (s, e) => await OpenReviewPage(url);
        }

        private async Task OpenReviewPage(string url)
        {
            await WebView.EnsureCoreWebView2Async();
            // Webview가 완료될 때 까지 기다린 후에 이벤트를 등록
            WebView.NavigationCompleted += OnNavigationCompleted;

            var reviewUrl = "https://mjai.ekyu.moe/?url=" + Uri.EscapeDataString(url);
            // WebView.Source <- 해당 URL을 설정하여 페이지를 로드
            WebView.Source = new Uri(reviewUrl);
        }

        private void OnNavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            var current = WebView.Source.ToString();
            Debug.WriteLine($"페이지 이동 : {current}");

            if(current.Contains("/report/"))
            {
                ReportReady?.Invoke(current);
            }
        }
    }
}
