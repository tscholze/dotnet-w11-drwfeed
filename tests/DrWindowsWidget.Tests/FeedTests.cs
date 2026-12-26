using System.Net;
using System.Text.Json.Nodes;
using DrWindowsWidget;
using Xunit;

public class FeedTests
{
    private const string Xml = """
        <?xml version="1.0" encoding="UTF-8"?><rss version="2.0"><channel><title>Dr. Windows</title>
        <item><title>Eins &#8211; &amp;amp; mehr</title><link>https://www.drwindows.de/news/eins</link>
          <category><![CDATA[Editorial]]></category><category>Zweite</category>
          <pubDate>Sat, 26 Dec 2026 08:30:55 +0000</pubDate>
          <description><![CDATA[<div><img src="https://x.de/a.png" srcset="https://x.de/a.png 720w, https://x.de/a-300.png 300w, https://x.de/a-100.png 100w" /></div><p>Text</p>]]></description></item>
        <item><title>Zwei</title><link>https://www.drwindows.de/news/zwei</link><description>ohne Bild</description></item>
        <item><title>Boese</title><link>javascript:alert(1)</link></item>
        <item><title>Drei</title><link>https://www.drwindows.de/news/drei</link></item>
        </channel></rss>
        """;

    [Fact]
    public void Parses_titles_dates_and_images_and_skips_unsafe_links()
    {
        var articles = FeedParser.Parse("\r\n" + Xml);

        Assert.Equal(["Eins – & mehr", "Zwei", "Drei"], articles.Select(a => a.Title));
        Assert.Equal(new DateTimeOffset(2026, 12, 26, 8, 30, 55, TimeSpan.Zero), articles[0].Published);
        Assert.Equal("Editorial", articles[0].Category);
        Assert.Equal("https://x.de/a.png", articles[0].ImageUrl);
        Assert.Equal("https://x.de/a-300.png", articles[0].ThumbnailUrl);
        Assert.Null(articles[1].ImageUrl);
    }

    [Fact]
    public void Large_layout_does_not_repeat_the_hero_in_the_list()
    {
        var now = DateTimeOffset.Now;
        var data = JsonNode.Parse(Card.BuildData(new(FeedParser.Parse(Xml), now), CardLayout.Large, now))!;

        var hero = Assert.Single(data["hero"]!.AsArray())!;
        Assert.Equal("Eins – & mehr", (string?)hero["title"]);
        Assert.EndsWith(" · Editorial", (string?)hero["meta"]);
        Assert.Equal(["Zwei", "Drei"], data["articles"]!.AsArray().Select(a => (string?)a!["title"]));
        Assert.False((bool)data["isEmpty"]!);
    }

    [Fact]
    public void Missing_feed_yields_the_empty_state()
    {
        var data = JsonNode.Parse(Card.BuildData(null, CardLayout.Medium, DateTimeOffset.Now))!;

        Assert.True((bool)data["isEmpty"]!);
        Assert.False((bool)data["showFooter"]!);
        Assert.Empty(data["articles"]!.AsArray());
    }

    [Fact]
    public void Footer_tells_when_the_last_refresh_failed()
    {
        var now = DateTimeOffset.Now;
        var feed = new FeedSnapshot(FeedParser.Parse(Xml), now);
        string Updated(FeedSnapshot f) => (string)JsonNode.Parse(Card.BuildData(f, CardLayout.Medium, now))!["updated"]!;

        Assert.StartsWith("Stand: ", Updated(feed));
        Assert.StartsWith("⚠ Offline · Stand: ", Updated(feed with { IsOffline = true }));
    }

    [Fact]
    public void Dates_are_relative_to_the_local_day()
    {
        var now = new DateTimeOffset(new DateTime(2026, 12, 26, 9, 0, 0, DateTimeKind.Local));

        Assert.Equal("Heute, 08:00", Card.FormatDate(now.AddHours(-1), now));
        Assert.Equal("Gestern, 23:00", Card.FormatDate(now.AddHours(-10), now));
        Assert.Equal("24. Dezember", Card.FormatDate(now.AddDays(-2), now));
    }

    [Fact]
    public async Task Failed_download_keeps_the_last_feed_even_after_a_restart()
    {
        var cache = Path.GetTempFileName();
        File.Delete(cache);
        try
        {
            var handler = new StubHandler();
            using var http = new HttpClient(handler);
            Assert.Null(await new FeedClient(http, cache).GetAsync(TimeSpan.Zero));

            handler.Body = Xml;
            var client = new FeedClient(http, cache);
            var online = (await client.GetAsync(TimeSpan.Zero))!;
            Assert.Equal(3, online.Articles.Count);
            Assert.False(online.IsOffline);

            handler.Body = null;
            foreach (var offlineClient in new[] { client, new FeedClient(http, cache) })
            {
                var offline = (await offlineClient.GetAsync(TimeSpan.Zero))!;
                Assert.Equal(3, offline.Articles.Count);
                Assert.True(offline.IsOffline);
            }

            // Nach einem Fehlschlag wird sofort wieder geladen, auch wenn der letzte Stand noch jung ist.
            handler.Body = Xml;
            Assert.False((await client.GetAsync(TimeSpan.FromHours(1)))!.IsOffline);
        }
        finally
        {
            File.Delete(cache);
        }
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        public string? Body { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            Task.FromResult(Body is null
                ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(Body) });
    }
}
