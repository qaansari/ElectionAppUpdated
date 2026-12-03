using ElectionApp.Helpers.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Text;
using System.Text.Json;

namespace ElectionApp.Helpers.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMemoryCache _cache;
        private readonly ILogger<TranslationService> _logger;
        private readonly TimeSpan _cacheDuration;
        private readonly string? _myMemoryEmail;

        public TranslationService(
            IHttpClientFactory httpClientFactory,
            IMemoryCache cache,
            IConfiguration configuration,
            ILogger<TranslationService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _cache = cache;
            _logger = logger;

            var minutes = configuration.GetValue<int>("Translation:CacheMinutes", 1440);
            _cacheDuration = TimeSpan.FromMinutes(minutes);
            _myMemoryEmail = configuration["Translation:MyMemoryEmail"];
        }
        public async Task<TranslationResult> TranslateAsync(
             string text,
             string sourceLang = "en",
             string targetLang = "ur",
             CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new TranslationResult(false, string.Empty, "None", "Input text is empty.");

            var trimmed = text.Trim();

            // Skip purely numeric strings (e.g. constituency numbers)
            if (trimmed.All(char.IsDigit))
                return new TranslationResult(true, trimmed, "Bypass");

            var cacheKey = $"tr:{sourceLang}:{targetLang}:{trimmed.ToLowerInvariant()}";
            if (_cache.TryGetValue(cacheKey, out string? cached) && !string.IsNullOrWhiteSpace(cached))
            {
                return new TranslationResult(true, cached, "Cache");
            }

            // 1. Primary: Google Unofficial endpoint
            var googleResult = await TryGoogleUnofficialAsync(trimmed, sourceLang, targetLang, ct);
            if (!string.IsNullOrWhiteSpace(googleResult))
            {
                _cache.Set(cacheKey, googleResult, new MemoryCacheEntryOptions
                {
                    SlidingExpiration = _cacheDuration
                });
                return new TranslationResult(true, googleResult, "Google");
            }

            // 2. Fallback: MyMemory API
            var myMemoryResult = await TryMyMemoryAsync(trimmed, sourceLang, targetLang, ct);
            if (!string.IsNullOrWhiteSpace(myMemoryResult))
            {
                _cache.Set(cacheKey, myMemoryResult, new MemoryCacheEntryOptions
                {
                    SlidingExpiration = _cacheDuration
                });
                return new TranslationResult(true, myMemoryResult, "MyMemory");
            }

            return new TranslationResult(
                false,
                string.Empty,
                "None",
                "Translation service is temporarily unavailable. Please enter Urdu text manually.");
        }

        private async Task<string?> TryGoogleUnofficialAsync(
            string text,
            string sourceLang,
            string targetLang,
            CancellationToken ct)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("TranslationClient");
                var url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl={Uri.EscapeDataString(sourceLang)}&tl={Uri.EscapeDataString(targetLang)}&dt=t&q={Uri.EscapeDataString(text)}";

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.UserAgent.ParseAdd("Mozilla/5.0");

                using var response = await client.SendAsync(request, ct);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Google unofficial translate returned {StatusCode}", response.StatusCode);
                    return null;
                }

                await using var stream = await response.Content.ReadAsStreamAsync(ct);
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

                // Response shape: [ [ ["translated chunk", "source chunk", ...], ... ], ... ]
                if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
                    return null;

                var sentences = doc.RootElement[0];
                if (sentences.ValueKind != JsonValueKind.Array)
                    return null;

                var sb = new StringBuilder();
                foreach (var chunk in sentences.EnumerateArray())
                {
                    if (chunk.ValueKind == JsonValueKind.Array && chunk.GetArrayLength() > 0)
                    {
                        var part = chunk[0].GetString();
                        if (!string.IsNullOrEmpty(part))
                            sb.Append(part);
                    }
                }

                var translated = sb.ToString().Trim();
                return string.IsNullOrWhiteSpace(translated) ? null : translated;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Google unofficial translation failed; falling back to MyMemory.");
                return null;
            }
        }

        private async Task<string?> TryMyMemoryAsync(
            string text,
            string sourceLang,
            string targetLang,
            CancellationToken ct)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("TranslationClient");
                var url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair={Uri.EscapeDataString(sourceLang)}|{Uri.EscapeDataString(targetLang)}";

                if (!string.IsNullOrWhiteSpace(_myMemoryEmail))
                {
                    url += $"&de={Uri.EscapeDataString(_myMemoryEmail)}";
                }

                using var response = await client.GetAsync(url, ct);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("MyMemory returned {StatusCode}", response.StatusCode);
                    return null;
                }

                await using var stream = await response.Content.ReadAsStreamAsync(ct);
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

                if (doc.RootElement.TryGetProperty("responseStatus", out var statusProp) &&
                    statusProp.ValueKind == JsonValueKind.Number &&
                    statusProp.GetInt32() != 200)
                {
                    return null;
                }

                if (doc.RootElement.TryGetProperty("responseData", out var dataProp) &&
                    dataProp.TryGetProperty("translatedText", out var textProp))
                {
                    var translated = textProp.GetString()?.Trim();
                    return string.IsNullOrWhiteSpace(translated) ? null : translated;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "MyMemory translation failed.");
                return null;
            }
        }
    }
}
