using System.Text.Json.Nodes;
using AdaptiveCards.Templating;
using DrWindowsWidget;
using Xunit;

/// <summary>Setzt die Daten wie das Widgetboard in die Vorlage ein und prüft die fertige Karte.</summary>
public class TemplateTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Now;

    private static readonly FeedSnapshot Feed = new(
        [.. Enumerable.Range(1, 6).Select(i => new Article(
            $"Artikel {i}", $"https://www.drwindows.de/news/{i}", Now, "Windows", $"https://x.de/{i}.png", $"https://x.de/{i}-300.png"))],
        Now);

    public static TheoryData<string, int, bool> Layouts => new()
    {
        { "small", 1, false },
        { "medium", 3, true },
        { "large", 3, true },
    };

    [Theory]
    [MemberData(nameof(Layouts))]
    public void Every_size_links_its_articles(string size, int articleCount, bool hasRefresh)
    {
        var card = Expand(Feed, size, "light");

        Assert.Equal(
            Enumerable.Range(1, articleCount).Select(i => $"https://www.drwindows.de/news/{i}"),
            Actions(card, "Action.OpenUrl").Select(a => (string?)a["url"]));
        Assert.Equal(hasRefresh ? ["refresh"] : [], Actions(card, "Action.Execute").Select(a => (string?)a["verb"]));
    }

    [Fact]
    public void Missing_feed_offers_a_retry_and_no_articles()
    {
        var card = Expand(null, "medium", "light");

        Assert.Empty(Actions(card, "Action.OpenUrl"));
        Assert.Equal("refresh", (string?)Assert.Single(Actions(card, "Action.Execute"))["verb"]);
    }

    [Fact]
    public void Background_follows_the_theme()
    {
        string Background(string theme) => (string)Expand(Feed, "medium", theme)["backgroundImage"]!["url"]!;

        Assert.StartsWith("data:image/jpeg;base64,", Background("light"));
        Assert.StartsWith("data:image/jpeg;base64,", Background("dark"));
        Assert.NotEqual(Background("light"), Background("dark"));
    }

    private static JsonNode Expand(FeedSnapshot? feed, string size, string theme)
    {
        var layout = size switch { "small" => CardLayout.Small, "large" => CardLayout.Large, _ => CardLayout.Medium };
        var json = new AdaptiveCardTemplate(Card.Template).Expand(new EvaluationContext
        {
            Root = Card.BuildData(feed, layout, Now),
            Host = new { hostTheme = theme, widgetSize = size },
        });

        // Nicht aufgelöste Platzhalter lässt die Bibliothek unverändert stehen.
        Assert.DoesNotContain("${", json);
        return JsonNode.Parse(json)!;
    }

    private static IEnumerable<JsonObject> Actions(JsonNode? node, string type) => node switch
    {
        JsonObject o => ((string?)(o["type"] as JsonValue) == type ? [o] : Enumerable.Empty<JsonObject>())
            .Concat(o.SelectMany(p => Actions(p.Value, type))),
        JsonArray a => a.SelectMany(n => Actions(n, type)),
        _ => [],
    };
}
