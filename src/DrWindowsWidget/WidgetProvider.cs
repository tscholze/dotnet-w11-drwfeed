using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Windows.Widgets;
using Microsoft.Windows.Widgets.Providers;

namespace DrWindowsWidget;

public sealed partial class WidgetProvider : IWidgetProvider
{
    /// <summary>Muss mit den beiden CLSIDs in Package.appxmanifest übereinstimmen.</summary>
    public static readonly Guid ClassId = new("7B0F4C52-6E0B-4C1C-9D5E-2A8D3F1E94B7");

    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan MaxAgeOnOpen = TimeSpan.FromMinutes(5);

    private readonly ConcurrentDictionary<string, WidgetSize> _widgets = new();
    private readonly ManualResetEventSlim _lastWidgetRemoved = new();
    private readonly FeedClient _feed;
    private readonly Timer _timer;

    public WidgetProvider(FeedClient feed)
    {
        _feed = feed;

        // Nach einem Neustart kennt das Widgetboard die angehefteten Widgets noch, dieser Prozess nicht.
        foreach (var info in WidgetManager.GetDefault().GetWidgetInfos() ?? [])
        {
            _widgets[info.WidgetContext.Id] = info.WidgetContext.Size;
        }

        _timer = new Timer(_ => Update([.. _widgets.Keys], TimeSpan.Zero), null, RefreshInterval, RefreshInterval);
    }

    public void WaitUntilUnused()
    {
        _lastWidgetRemoved.Wait();
        _timer.Dispose();
    }

    public void CreateWidget(WidgetContext context) => Show(context);

    public void Activate(WidgetContext context) => Show(context);

    public void OnWidgetContextChanged(WidgetContextChangedArgs args) => Show(args.WidgetContext);

    public void Deactivate(string widgetId)
    {
        // Der Timer hält auch gerade nicht sichtbare Widgets aktuell.
    }

    public void DeleteWidget(string widgetId, string customState)
    {
        _widgets.TryRemove(widgetId, out _);
        if (_widgets.IsEmpty)
        {
            _lastWidgetRemoved.Set();
        }
    }

    public void OnActionInvoked(WidgetActionInvokedArgs args)
    {
        if (args.Verb == "refresh")
        {
            Update([args.WidgetContext.Id], TimeSpan.Zero);
        }
    }

    private void Show(WidgetContext context)
    {
        _widgets[context.Id] = context.Size;
        Update([context.Id], MaxAgeOnOpen);
    }

    /// <summary>Läuft im Hintergrund, damit die COM-Aufrufe des Widgetboards sofort zurückkehren.</summary>
    private void Update(string[] widgetIds, TimeSpan maxAge) => _ = Task.Run(async () =>
    {
        try
        {
            var feed = await _feed.GetAsync(maxAge);
            foreach (var id in widgetIds)
            {
                if (_widgets.TryGetValue(id, out var size))
                {
                    WidgetManager.GetDefault().UpdateWidget(new WidgetUpdateRequestOptions(id)
                    {
                        Template = Card.Template,
                        Data = Card.BuildData(feed, LayoutFor(size), DateTimeOffset.Now),
                    });
                }
            }
        }
        catch (Exception e)
        {
            // Etwa wenn das Widget währenddessen entfernt wurde. Der Provider muss weiterlaufen.
            Trace.TraceError(e.ToString());
        }
    });

    private static CardLayout LayoutFor(WidgetSize size) => size switch
    {
        WidgetSize.Small => CardLayout.Small,
        WidgetSize.Large => CardLayout.Large,
        _ => CardLayout.Medium,
    };
}
