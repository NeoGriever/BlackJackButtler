using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Numerics;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Dalamud.Bindings.ImGui;

namespace BlackJackButtler.Windows;

internal sealed class NewsTicker
{
    private const string Url = "https://raw.githubusercontent.com/NeoGriever/BlackJackButtler/refs/heads/main/newsticker.json";
    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(15),
        MaxResponseContentBufferSize = 512 * 1024
    };

    private sealed record News(string Text, DateTimeOffset Start, DateTimeOffset? End, Vector4? Color)
    {
        public bool Active(DateTimeOffset now) => Start <= now && (End == null || now < End);
    }

    private CancellationTokenSource? lifetime;
    private Task<News[]>? request;
    private long nextFetch;
    private News[] feed = [];
    private readonly List<News> active = [];
    private DateTimeOffset checkAt;
    private readonly List<News> strip = [];
    private float offset;

    internal void Update(bool enabled)
    {
        if (!enabled)
        {
            if (lifetime != null) Stop();
            return;
        }
        lifetime ??= new CancellationTokenSource();
        if (request is { IsCompletedSuccessfully: true })
        {
            feed = request.Result;
            request = null;
            checkAt = default;
            if (feed.Length == 0) strip.Clear();
        }
        if (request != null || Environment.TickCount64 < nextFetch) return;
        nextFetch = Environment.TickCount64 + 30 * 60 * 1000;
        request = Fetch(lifetime.Token);
    }

    internal void Stop()
    {
        lifetime?.Cancel();
        lifetime?.Dispose();
        lifetime = null;
        request = null;
        nextFetch = 0;
        feed = [];
        active.Clear();
        strip.Clear();
    }

    private static async Task<News[]> Fetch(CancellationToken token)
    {
        try
        {
            using var response = await Client.GetAsync(Url, token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode) return [];
            var data = await response.Content.ReadAsByteArrayAsync(token).ConfigureAwait(false);
            return Parse(data);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
        {
            return [];
        }
    }

    private static bool Timestamp(string? value, out DateTimeOffset time) =>
        DateTimeOffset.TryParseExact(value, ["yyyy-MM-dd'T'HH:mm:ssK", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK"],
            CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out time);

    private static News[] Parse(byte[] data)
    {
        using var json = JsonDocument.Parse(data);
        var root = json.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("news", out var items)
            || items.ValueKind != JsonValueKind.Array) return [];

        var result = new List<News>();
        foreach (var item in items.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) return [];
            string? Field(string key) => item.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString() : null;
            var text = Field("message")?.Trim();
            if (string.IsNullOrEmpty(text) || !Timestamp(Field("start"), out var start)) return [];
            DateTimeOffset? end = null;
            if (item.TryGetProperty("end", out var endValue))
            {
                if (endValue.ValueKind != JsonValueKind.String) return [];
                if (endValue.GetString() is { Length: > 0 } until)
                {
                    if (!Timestamp(until, out var parsed) || parsed <= start) return [];
                    end = parsed;
                }
            }
            Vector4? color = null;
            if (Field("color") is { Length: 7 } hex && hex[0] == '#'
                && uint.TryParse(hex.AsSpan(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var rgb))
                color = new Vector4(rgb >> 16, (rgb >> 8) & 255, rgb & 255, 255) / 255f;
            result.Add(new News(text.ReplaceLineEndings(" ").Replace('\t', ' ').Replace('\0', ' '), start, end, color));
        }
        return result.ToArray();
    }

    private void SelectActive(DateTimeOffset now)
    {
        active.Clear();
        checkAt = DateTimeOffset.MaxValue;
        foreach (var item in feed)
        {
            if (item.Active(now))
            {
                active.Add(item);
                if (item.End is { } end && end < checkAt) checkAt = end;
            }
            else if (item.Start > now && item.Start < checkAt) checkAt = item.Start;
        }
    }

    internal void Draw(Vector2 left, float available, uint normal)
    {
        if (available < 250 || feed.Length == 0) return;
        var now = DateTimeOffset.UtcNow;
        if (now >= checkAt) SelectActive(now);
        if (active.Count == 0) { strip.Clear(); return; }

        const string separator = "+++ ";
        float space = ImGui.CalcTextSize(" ").X;
        float separatorWidth = ImGui.CalcTextSize(separator).X;
        float right = left.X + available - space;
        left.X += space;
        float height = ImGui.GetTextLineHeight();
        var draw = ImGui.GetWindowDrawList();
        draw.PushClipRect(left, new Vector2(right, left.Y + height), true);

        // Only append beyond the right edge. Keep already visible entries on refresh.
        if (strip.Count == 0) offset = right - left.X;
        offset -= 3f * height * Math.Min(ImGui.GetIO().DeltaTime, .1f);
        float x = left.X + offset;
        int consumed = 0;
        for (int i = 0; x < right; i++)
        {
            if (i == strip.Count)
            {
                int index = Random.Shared.Next(active.Count);
                if (active.Count > 1 && i > 0 && active[index].Text == strip[i - 1].Text)
                    index = (index + Random.Shared.Next(1, active.Count)) % active.Count;
                strip.Add(active[index]);
            }
            var item = strip[i];
            float width = separatorWidth + ImGui.CalcTextSize(item.Text).X + space;
            if (x + width <= left.X)
            {
                offset += width;
                consumed++;
            }
            else if (item.Active(now))
            {
                draw.AddText(new Vector2(x, left.Y), normal, separator);
                draw.AddText(new Vector2(x + separatorWidth, left.Y),
                    item.Color is { } color ? ImGui.GetColorU32(color) : normal, item.Text);
            }
            x += width;
        }
        if (consumed > 0) strip.RemoveRange(0, consumed);
        draw.PopClipRect();
    }
}
