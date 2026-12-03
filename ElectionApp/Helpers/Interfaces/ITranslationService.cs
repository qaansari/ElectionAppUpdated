namespace ElectionApp.Helpers.Interfaces
{
    public sealed record TranslationResult(
        bool Success,
        string TranslatedText,
        string Provider,
        string? ErrorMessage = null);
    public interface ITranslationService
    {
        Task<TranslationResult> TranslateAsync(string text,string sourceLang = "en",string targetLang = "ur",CancellationToken ct = default);
    }
}
