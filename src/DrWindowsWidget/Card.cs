using System.Globalization;
using System.Text.Json.Nodes;

namespace DrWindowsWidget;

/// <summary>Was in eine Widgetgröße passt: optionaler Aufmacher mit großem Bild, darunter eine Liste.</summary>
public sealed record CardLayout(bool Hero, int ListCount, bool Footer)
{
    public static readonly CardLayout Small = new(Hero: false, ListCount: 1, Footer: false);
    public static readonly CardLayout Medium = new(Hero: false, ListCount: 3, Footer: true);
    public static readonly CardLayout Large = new(Hero: true, ListCount: 2, Footer: true);
}

public static class Card
{
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");
    private static readonly string BackgroundLight = ReadImage("background-light.jpg");
    private static readonly string BackgroundDark = ReadImage("background-dark.jpg");

    public static string Template { get; } = ReadTemplate();

    /// <summary>Baut die Daten, die das Widgetboard in <see cref="Template"/> einsetzt.</summary>
    public static string BuildData(FeedSnapshot? feed, CardLayout layout, DateTimeOffset now)
    {
        var articles = feed?.Articles ?? [];
        var hero = articles.Take(layout.Hero ? 1 : 0);
        var list = articles.Skip(layout.Hero ? 1 : 0).Take(layout.ListCount);

        return new JsonObject
        {
            ["backgroundLight"] = BackgroundLight,
            ["backgroundDark"] = BackgroundDark,
            ["isEmpty"] = articles.Count == 0,
            ["hero"] = new JsonArray([.. hero.Select(a => ToJson(a, a.ImageUrl, now))]),
            ["articles"] = new JsonArray([.. list.Select(a => ToJson(a, a.ThumbnailUrl, now))]),
            ["showFooter"] = layout.Footer && feed is not null,
            ["updated"] = feed is null ? "" : $"{(feed.IsOffline ? "⚠ Offline · " : "")}Stand: {FormatDate(feed.FetchedAt, now)}",
        }.ToJsonString();
    }

    public static string FormatDate(DateTimeOffset value, DateTimeOffset now)
    {
        var local = value.ToOffset(TimeZoneInfo.Local.GetUtcOffset(value));
        var today = now.ToOffset(TimeZoneInfo.Local.GetUtcOffset(now)).Date;
        return (today - local.Date).Days switch
        {
            0 => local.ToString("'Heute,' HH:mm", German),
            1 => local.ToString("'Gestern,' HH:mm", German),
            _ => local.ToString("d. MMMM", German),
        };
    }

    private static JsonNode ToJson(Article article, string? image, DateTimeOffset now)
    {
        // Das Datum steht vorn, weil lange Rubriken am Zeilenende abgeschnitten werden.
        var date = article.Published == default ? null : FormatDate(article.Published, now);
        return new JsonObject
        {
            ["title"] = article.Title,
            ["link"] = article.Link,
            ["meta"] = string.Join(" · ", new[] { date, article.Category }.Where(s => !string.IsNullOrEmpty(s))),
            ["hasImage"] = image is not null,
            ["image"] = image ?? "",
        };
    }

    private static string ReadTemplate()
    {
        using var reader = new StreamReader(Open("news.json"));
        return reader.ReadToEnd();
    }

    private static string ReadImage(string name)
    {
        using var stream = Open(name);
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return "data:image/jpeg;base64," + Convert.ToBase64String(bytes);
    }

    private static Stream Open(string name) => typeof(Card).Assembly.GetManifestResourceStream(name)!;
}
