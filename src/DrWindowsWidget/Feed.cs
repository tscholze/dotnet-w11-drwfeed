using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace DrWindowsWidget;

public sealed record Article(string Title, string Link, DateTimeOffset Published, string? Category, string? ImageUrl, string? ThumbnailUrl);

/// <param name="IsOffline">Der letzte Abruf ist fehlgeschlagen, die Artikel stammen von einem früheren.</param>
public sealed record FeedSnapshot(IReadOnlyList<Article> Articles, DateTimeOffset FetchedAt, bool IsOffline = false);

public static partial class FeedParser
{
    private const int MinThumbnailWidth = 200;

    public static IReadOnlyList<Article> Parse(string xml)
    {
        var articles = new List<Article>();
        // Vor der XML-Deklaration darf nichts stehen, WordPress-Plugins liefern dort aber gern Leerzeilen.
        foreach (var item in XDocument.Parse(xml.TrimStart('\uFEFF', ' ', '\r', '\n', '\t')).Descendants("item"))
        {
            var title = WebUtility.HtmlDecode(item.Element("title")?.Value ?? "").Trim();
            var link = item.Element("link")?.Value.Trim();
            if (title.Length == 0 || !IsWebUrl(link))
            {
                continue;
            }

            DateTimeOffset.TryParse(item.Element("pubDate")?.Value, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal, out var published);
            var (image, thumbnail) = FindImages(item.Element("description")?.Value ?? "");
            articles.Add(new Article(title, link!, published, item.Element("category")?.Value.Trim(), image, thumbnail));
        }

        return articles;
    }

    private static (string? Image, string? Thumbnail) FindImages(string html)
    {
        var tag = ImageTag().Match(html).Value;
        var image = WebUtility.HtmlDecode(Source().Match(tag).Groups[1].Value);
        if (!IsWebUrl(image))
        {
            return (null, null);
        }

        // Kleinste srcset-Variante, die für die Vorschau noch scharf genug ist.
        var thumbnail = SourceSetEntry().Matches(WebUtility.HtmlDecode(SourceSet().Match(tag).Groups[1].Value))
            .Select(m => (Url: m.Groups[1].Value, Width: int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)))
            .Where(c => c.Width >= MinThumbnailWidth && IsWebUrl(c.Url))
            .OrderBy(c => c.Width)
            .Select(c => c.Url)
            .FirstOrDefault();

        return (image, thumbnail ?? image);
    }

    private static bool IsWebUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http";

    [GeneratedRegex("<img\\b[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex ImageTag();

    [GeneratedRegex("\\ssrc=\"([^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex Source();

    [GeneratedRegex("\\ssrcset=\"([^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex SourceSet();

    [GeneratedRegex(@"(https?://\S+)\s+(\d{1,5})w")]
    private static partial Regex SourceSetEntry();
}

/// <summary>Lädt den Feed und hält den letzten gültigen Stand im Speicher und auf der Platte.</summary>
public sealed class FeedClient(HttpClient http, string cacheFile)
{
    public const string FeedUrl = "https://www.drwindows.de/news/feed";

    private readonly SemaphoreSlim _gate = new(1, 1);
    private FeedSnapshot? _current;

    /// <summary>
    /// Liefert den Feed, höchstens <paramref name="maxAge"/> alt. Schlägt der Abruf fehl, kommt der letzte
    /// bekannte Stand zurück, oder null, wenn es noch keinen gibt.
    /// </summary>
    public async Task<FeedSnapshot?> GetAsync(TimeSpan maxAge)
    {
        await _gate.WaitAsync();
        try
        {
            _current ??= ReadCache();
            if (_current is { IsOffline: false } && DateTimeOffset.Now - _current.FetchedAt < maxAge)
            {
                return _current;
            }

            try
            {
                var xml = await http.GetStringAsync(FeedUrl);
                var articles = FeedParser.Parse(xml);
                if (articles.Count > 0)
                {
                    _current = new FeedSnapshot(articles, DateTimeOffset.Now);
                    WriteCache(xml);
                    return _current;
                }
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException or System.Xml.XmlException)
            {
                // Offline oder defekte Antwort: der letzte Stand bleibt stehen.
            }

            return _current = _current is null ? null : _current with { IsOffline = true };
        }
        finally
        {
            _gate.Release();
        }
    }

    private FeedSnapshot? ReadCache()
    {
        try
        {
            return File.Exists(cacheFile)
                ? new FeedSnapshot(FeedParser.Parse(File.ReadAllText(cacheFile)), File.GetLastWriteTime(cacheFile))
                : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Xml.XmlException)
        {
            return null;
        }
    }

    private void WriteCache(string xml)
    {
        try
        {
            File.WriteAllText(cacheFile, xml);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Der Cache ist nur für den nächsten Start da.
        }
    }
}
