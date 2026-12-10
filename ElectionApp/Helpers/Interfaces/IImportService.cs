namespace ElectionApp.Helpers.Interfaces
{
    public interface IImportService
    {
        Task<(int Imported, int Skipped, List<string> Errors)> ImportConstituenciesCsvAsync(Stream csvStream, int userId);
        Task<(int Imported, int Skipped, List<string> Errors)> ImportConstituenciesAsync(Stream fileStream, string fileName, int userId);
    }
}
