using System.Xml.Linq;

namespace RoSS;

public static class FeedReader
{
    public static async Task<FeedReadResult> TryFetchItemsAsync(HttpClient httpClient, FeedSubscription feed, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await httpClient.GetAsync(feed.Url, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var doc = XDocument.Load(stream);
            return FeedReadResult.FromItems(ParseItems(doc));
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return FeedReadResult.FromError(ex.Message);
        }
    }

    public static string GetStableId(FeedItem item)
    {
        if (!string.IsNullOrWhiteSpace(item.Id))
        {
            return item.Id;
        }

        if (!string.IsNullOrWhiteSpace(item.Link))
        {
            return item.Link;
        }

        return item.Title;
    }

    private static List<FeedItem> ParseItems(XDocument doc)
    {
        var rootName = doc.Root?.Name.LocalName;
        return rootName switch
        {
            "rss" => ParseRss(doc),
            "feed" => ParseAtom(doc),
            _ => []
        };
    }

    private static List<FeedItem> ParseRss(XDocument doc)
    {
        var items = new List<FeedItem>();
        var channel = doc.Root?.Element("channel");
        if (channel is null)
        {
            return items;
        }

        foreach (var item in channel.Elements("item"))
        {
            var title = item.Element("title")?.Value?.Trim() ?? "(untitled)";
            var link = item.Element("link")?.Value?.Trim() ?? string.Empty;
            var id = item.Element("guid")?.Value?.Trim() ?? string.Empty;
            var publishedRaw = item.Element("pubDate")?.Value?.Trim();

            items.Add(new FeedItem(
                id,
                title,
                link,
                DateTimeOffset.TryParse(publishedRaw, out var published) ? published : null));
        }

        return items;
    }

    private static List<FeedItem> ParseAtom(XDocument doc)
    {
        var items = new List<FeedItem>();
        XNamespace atom = "http://www.w3.org/2005/Atom";

        foreach (var entry in doc.Root?.Elements(atom + "entry") ?? [])
        {
            var title = entry.Element(atom + "title")?.Value?.Trim() ?? "(untitled)";
            var link = entry.Elements(atom + "link")
                .Select(element => element.Attribute("href")?.Value?.Trim())
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;
            var id = entry.Element(atom + "id")?.Value?.Trim() ?? string.Empty;
            var publishedRaw = entry.Element(atom + "updated")?.Value?.Trim()
                               ?? entry.Element(atom + "published")?.Value?.Trim();

            items.Add(new FeedItem(
                id,
                title,
                link,
                DateTimeOffset.TryParse(publishedRaw, out var published) ? published : null));
        }

        return items;
    }
}
