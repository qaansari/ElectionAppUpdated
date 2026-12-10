using ElectionApp.Helpers.Interfaces;
using ElectionApp.Models;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.UserModel;
using System.Text;

namespace ElectionApp.Helpers.Services
{
    public class ImportService : IImportService
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<ImportService> _logger;

        public ImportService(AppDbContext db, ILogger<ImportService> logger)
        {
            _dbContext = db;
            _logger = logger;
        }

        public Task<(int Imported, int Skipped, List<string> Errors)> ImportConstituenciesCsvAsync(Stream csvStream, int userId)
            => ImportConstituenciesAsync(csvStream, "import.csv", userId);

        public async Task<(int Imported, int Skipped, List<string> Errors)> ImportConstituenciesAsync(
            Stream fileStream,
            string fileName,
            int userId)
        {
            try
            {
                var ext = Path.GetExtension(fileName).ToLowerInvariant();
                List<(int LineNo, string[] Cols)> rows;

                switch (ext)
                {
                    case ".csv":
                        rows = await ReadCsvRowsAsync(fileStream);
                        break;
                    case ".xlsx":
                    case ".xls":
                        rows = await ReadExcelRowsAsync(fileStream);
                        break;
                    default:
                        return (0, 0, new List<string> { $"Unsupported file format '{ext}'. Please upload a .csv, .xlsx, or .xls file." });
                }

                return await ProcessRowsAsync(rows, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred in ImportConstituenciesAsync for file {fileName}", fileName);
                return (0, 0, new List<string> { "Error occurred while importing constituencies." });
            }
        }

        private async Task<List<(int LineNo, string[] Cols)>> ReadCsvRowsAsync(Stream csvStream)
        {
            var rows = new List<(int LineNo, string[] Cols)>();
            try
            {
                using var reader = new StreamReader(csvStream, Encoding.UTF8, leaveOpen: true);

                await reader.ReadLineAsync(); // Skip header: CountryIso,CityName,ConstituencyNo,Title,UrduTitle
                int lineNo = 1;

                while (!reader.EndOfStream)
                {
                    lineNo++;
                    var line = await reader.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    rows.Add((lineNo, line.Split(',')));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in ReadCsvRowsAsync");
                throw;
            }

            return rows;
        }

        private async Task<List<(int LineNo, string[] Cols)>> ReadExcelRowsAsync(Stream excelStream)
        {
            var rows = new List<(int LineNo, string[] Cols)>();
            try
            {
                // Buffer into MemoryStream because Blazor's BrowserFileStream does not support sync reads
                using var ms = new MemoryStream();
                await excelStream.CopyToAsync(ms);
                ms.Position = 0;

                // WorkbookFactory auto-detects both .xlsx (XSSF) and .xls (HSSF)
                using IWorkbook workbook = WorkbookFactory.Create(ms);
                var sheet = workbook.GetSheetAt(0);
                var formatter = new DataFormatter();

                // Start at row 1 (skip header row 0)
                for (int r = 1; r <= sheet.LastRowNum; r++)
                {
                    var row = sheet.GetRow(r);
                    if (row == null) continue;

                    var cols = new string[5];
                    bool isEmptyRow = true;

                    for (int c = 0; c < 5; c++)
                    {
                        var value = formatter.FormatCellValue(row.GetCell(c))?.Trim() ?? "";
                        cols[c] = value;
                        if (!string.IsNullOrEmpty(value)) isEmptyRow = false;
                    }

                    if (!isEmptyRow)
                    {
                        rows.Add((r + 1, cols));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in ReadExcelRowsAsync");
                throw;
            }

            return rows;
        }

        private async Task<(int Imported, int Skipped, List<string> Errors)> ProcessRowsAsync(
            List<(int LineNo, string[] Cols)> rows,
            int userId)
        {
            try
            {
                int imported = 0, skipped = 0;
                var errors = new List<string>();

                var countries = await _dbContext.Countries
                    .Where(c => !c.IsDeleted)
                    .ToDictionaryAsync(c => c.IsoCode.ToUpper(), c => c.CountryID);

                var cities = await _dbContext.Cities
                    .Where(c => !c.IsDeleted)
                    .ToListAsync();

                var existing = await _dbContext.Constituencies
                    .Where(c => !c.IsDeleted)
                    .Select(c => new { c.ConstituencyNo, c.Title })
                    .ToListAsync();

                var toInsert = new List<Constituency>();

                foreach (var (lineNo, cols) in rows)
                {
                    if (cols.Length < 5)
                    {
                        errors.Add($"Row {lineNo}: expected 5 columns (CountryIso, CityName, ConstituencyNo, Title, UrduTitle).");
                        skipped++;
                        continue;
                    }

                    var iso = cols[0].Trim().ToUpperInvariant();
                    var cityName = cols[1].Trim();

                    if (!int.TryParse(cols[2].Trim(), out int constNo) || constNo <= 0)
                    {
                        errors.Add($"Row {lineNo}: invalid ConstituencyNo '{cols[2]}'.");
                        skipped++;
                        continue;
                    }

                    var title = cols[3].Trim();
                    var urduTitle = cols[4].Trim();

                    if (!countries.TryGetValue(iso, out int countryId))
                    {
                        errors.Add($"Row {lineNo}: unknown CountryIso '{iso}'.");
                        skipped++;
                        continue;
                    }

                    var city = cities.FirstOrDefault(c =>
                        c.CountryID == countryId &&
                        c.Name.Equals(cityName, StringComparison.OrdinalIgnoreCase));

                    if (city == null)
                    {
                        errors.Add($"Row {lineNo}: city '{cityName}' not found under '{iso}'.");
                        skipped++;
                        continue;
                    }

                    if (existing.Any(e =>
                        e.ConstituencyNo == constNo &&
                        e.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
                    {
                        skipped++;
                        continue;
                    }

                    toInsert.Add(new Constituency
                    {
                        CityID = city.CityID,
                        ConstituencyNo = constNo,
                        Title = title,
                        UrduTitle = urduTitle,
                        CreatedByUserID = userId,
                        CreatedDateTime = DateTime.UtcNow,
                        IsDeleted = false
                    });
                    imported++;
                }

                if (toInsert.Any())
                {
                    await _dbContext.Constituencies.AddRangeAsync(toInsert);
                    await _dbContext.SaveChangesAsync();
                }

                return (imported, skipped, errors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in ProcessRowsAsync");
                throw;
            }
        }
    }
}