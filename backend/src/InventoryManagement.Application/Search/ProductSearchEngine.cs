namespace InventoryManagement.Application.Search;

/// <summary>
/// In-memory search using only BCL types. Supports fuzzy matching and weighted multi-field scoring.
/// </summary>
public sealed class ProductSearchEngine<T> where T : class, ISearchable
{
    private readonly Dictionary<string, double> _fieldWeights;

    public ProductSearchEngine(Dictionary<string, double>? fieldWeights = null)
    {
        _fieldWeights = fieldWeights ?? new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = 3.0,
            ["description"] = 1.5,
            ["sku"] = 2.5
        };
    }

    public IReadOnlyList<SearchResult<T>> Search(
        IEnumerable<T> source,
        string query,
        double minimumScore = 0.35,
        int maxResults = 50)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Array.Empty<SearchResult<T>>();
        }

        var normalizedQuery = Normalize(query);
        var results = new List<SearchResult<T>>();

        foreach (var item in source)
        {
            var score = ScoreItem(item, normalizedQuery);
            if (score >= minimumScore)
            {
                results.Add(new SearchResult<T>(item, score));
            }
        }

        results.Sort((a, b) => b.Score.CompareTo(a.Score));

        if (results.Count > maxResults)
        {
            return results.GetRange(0, maxResults);
        }

        return results;
    }

    private double ScoreItem(T item, string normalizedQuery)
    {
        var fields = item.GetSearchableFields();
        double totalWeight = 0;
        double weightedScore = 0;

        foreach (var (fieldName, fieldValue) in fields)
        {
            if (string.IsNullOrWhiteSpace(fieldValue))
            {
                continue;
            }

            var weight = _fieldWeights.TryGetValue(fieldName, out var w) ? w : 1.0;
            var fieldScore = ComputeFieldScore(Normalize(fieldValue), normalizedQuery);
            weightedScore += fieldScore * weight;
            totalWeight += weight;
        }

        return totalWeight > 0 ? weightedScore / totalWeight : 0;
    }

    private static double ComputeFieldScore(string fieldValue, string query)
    {
        if (fieldValue.Contains(query, StringComparison.Ordinal))
        {
            return 1.0;
        }

        if (fieldValue.StartsWith(query, StringComparison.Ordinal))
        {
            return 0.9;
        }

        var tokens = fieldValue.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var bestTokenScore = 0.0;
        foreach (var token in tokens)
        {
            if (token.StartsWith(query, StringComparison.Ordinal))
            {
                return 0.75;
            }

            if (token.Contains(query, StringComparison.Ordinal))
            {
                bestTokenScore = Math.Max(bestTokenScore, 0.8);
                continue;
            }

            var tokenDistance = LevenshteinDistance(token, query);
            var tokenMax = Math.Max(token.Length, query.Length);
            if (tokenMax > 0)
            {
                var tokenSimilarity = 1.0 - (tokenDistance / (double)tokenMax);
                if (tokenSimilarity >= 0.65)
                {
                    bestTokenScore = Math.Max(bestTokenScore, tokenSimilarity * 0.9);
                }
            }
        }

        if (bestTokenScore > 0)
        {
            return bestTokenScore;
        }

        var distance = LevenshteinDistance(fieldValue, query);
        var maxLen = Math.Max(fieldValue.Length, query.Length);
        if (maxLen == 0)
        {
            return 0;
        }

        var similarity = 1.0 - (distance / (double)maxLen);
        return similarity >= 0.6 ? similarity * 0.85 : 0;
    }

    private static int LevenshteinDistance(string source, string target)
    {
        if (source.Length == 0)
        {
            return target.Length;
        }

        if (target.Length == 0)
        {
            return source.Length;
        }

        var previous = new int[target.Length + 1];
        var current = new int[target.Length + 1];

        for (var j = 0; j <= target.Length; j++)
        {
            previous[j] = j;
        }

        for (var i = 1; i <= source.Length; i++)
        {
            current[0] = i;

            for (var j = 1; j <= target.Length; j++)
            {
                var cost = source[i - 1] == target[j - 1] ? 0 : 1;
                current[j] = Math.Min(
                    Math.Min(current[j - 1] + 1, previous[j] + 1),
                    previous[j - 1] + cost);
            }

            (previous, current) = (current, previous);
        }

        return previous[target.Length];
    }

    private static string Normalize(string value) =>
        value.Trim().ToLowerInvariant();
}
