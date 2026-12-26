using System.Diagnostics;
using DrWindowsWidget;
using Windows.Storage;

// Das Widgetboard startet die Exe mit diesem Argument (siehe Package.appxmanifest).
if (!args.Contains("-RegisterProcessAsComServer"))
{
    Process.Start(new ProcessStartInfo("https://www.drwindows.de/news") { UseShellExecute = true });
    return;
}

using var http = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(20),
    MaxResponseContentBufferSize = 10 * 1024 * 1024,
};
http.DefaultRequestHeaders.UserAgent.ParseAdd("DrWindowsWidget/1.0");

var cacheFile = Path.Combine(ApplicationData.Current.LocalFolder.Path, "feed.xml");
var provider = new WidgetProvider(new FeedClient(http, cacheFile));

var cookie = ComServer.Register(WidgetProvider.ClassId, provider);
provider.WaitUntilUnused();
ComServer.Revoke(cookie);
