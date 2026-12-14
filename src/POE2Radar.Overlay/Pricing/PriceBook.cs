using System.Text.Json;

namespace POE2Radar.Overlay.Pricing;

/// <summary>
/// An item's cached value in Exalted Orbs and its listing count or trade volume.
/// </summary>
public readonly record struct PriceResult(string Name, double Exalted, int Quantity, string Category)
{
    public bool LowConfidence(int minQty) => Quantity < minQty;
}

/// <summary>Read-only item prices from a local price_cache.json snapshot.</summary>
public sealed class PriceBook
{
    private static readonly JsonSerializerOptions CacheJson = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly Dictionary<string, PriceResult> _byArt = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, PriceResult> _byName = new(StringComparer.OrdinalIgnoreCase);

    public double ExPerDivine { get; } = 1;
    public double ExPerChaos { get; } = 1;
    public bool IsLoaded => ItemCount > 0;
    public int ItemCount => _byArt.Count + _byName.Count;
    public string League { get; } = "";
    public DateTime? SnapshotUtc { get; }
    public string Status { get; }

    public PriceBook(string cachePath)
    {
        try
        {
            using var input = File.OpenRead(cachePath);
            var cache = JsonSerializer.Deserialize<CacheDto>(input, CacheJson);
            if (cache == null)
            {
                Status = "The local price cache is empty";
                return;
            }

            LoadIndex(_byArt, cache.ByArt);
            LoadIndex(_byName, cache.ByName);
            League = cache.League ?? "";
            SnapshotUtc = cache.FetchedUtc == DateTime.MinValue ? null : cache.FetchedUtc;
            if (double.IsFinite(cache.ExPerDivine) && cache.ExPerDivine > 0)
                ExPerDivine = cache.ExPerDivine;
            if (double.IsFinite(cache.ExPerChaos) && cache.ExPerChaos > 0)
                ExPerChaos = cache.ExPerChaos;
            Status = IsLoaded ? "Using the saved price cache" : "The local price cache has no usable prices";
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            Status = "No local price cache found";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Status = "The local price cache is invalid or unreadable";
        }
    }

    /// <summary>Look up a unique by its 2D-art basename (e.g. "Earthbound").</summary>
    public PriceResult? TryByArt(string? artBasename)
        => !string.IsNullOrWhiteSpace(artBasename) && _byArt.TryGetValue(artBasename.Trim(), out var item)
            ? item : null;

    /// <summary>Look up a priced item by display name.</summary>
    public PriceResult? TryByName(string? name)
        => !string.IsNullOrWhiteSpace(name) && _byName.TryGetValue(name.Trim(), out var item)
            ? item : null;

    /// <summary>Convert an Exalted value to a short display string in the largest sensible unit.</summary>
    public string Format(double ex)
    {
        if (ExPerDivine > 1 && ex >= ExPerDivine) return $"{ex / ExPerDivine:0.##} div";
        return $"{ex:0.##} ex";
    }

    private static void LoadIndex(Dictionary<string, PriceResult> index, Dictionary<string, PriceResult?>? entries)
    {
        if (entries == null) return;
        foreach (var (key, value) in entries)
        {
            if (value is { } item && !string.IsNullOrWhiteSpace(item.Name) && !string.IsNullOrWhiteSpace(item.Category)
                && double.IsFinite(item.Exalted) && item.Exalted > 0)
                index[key] = item;
        }
    }

    private sealed class CacheDto
    {
        public string? League { get; set; }
        public DateTime FetchedUtc { get; set; }
        public double ExPerDivine { get; set; }
        public double ExPerChaos { get; set; }
        public Dictionary<string, PriceResult?>? ByArt { get; set; }
        public Dictionary<string, PriceResult?>? ByName { get; set; }
    }
}
