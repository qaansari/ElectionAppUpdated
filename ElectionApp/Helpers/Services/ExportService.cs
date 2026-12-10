using ElectionApp.ViewModels;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Text;

namespace ElectionApp.Helpers.Services
{
    public class ExportService
    {
        public byte[] ExportConstituenciesExcel(IEnumerable<DashboardConstituencyVM> rows, bool asXls = false)
        {
            IWorkbook workbook = asXls ? new HSSFWorkbook() : new XSSFWorkbook();
            var sheet = workbook.CreateSheet("ElectionResults");

            string[] headers =
            {
        "Country", "Province", "City", "Assembly", "Constituency No",
        "Constituency", "Constituency (Urdu)", "Total PS", "ResultPS",
        "Leading Or Winner", "Party", "Votes", "Last Updated"
    };

            var headerStyle = workbook.CreateCellStyle();
            var headerFont = workbook.CreateFont();
            headerFont.IsBold = true;
            headerStyle.SetFont(headerFont);

            var headerRow = sheet.CreateRow(0);
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = headerRow.CreateCell(i);
                cell.SetCellValue(headers[i]);
                cell.CellStyle = headerStyle;
            }

            int rowIndex = 1;
            foreach (var item in rows)
            {
                var top = item.Candidates?
                    .OrderByDescending(c => c.IsWinner)
                    .ThenByDescending(c => c.IsLeading)
                    .ThenByDescending(c => c.NoOfVotes)
                    .FirstOrDefault();

                var updated = item.Candidates?.Max(c => c.UpdatedDateTime)?.ToString("yyyy-MM-dd HH:mm") ?? "";
                var row = sheet.CreateRow(rowIndex++);

                row.CreateCell(0).SetCellValue(item.Constituency?.CountryName ?? "");
                row.CreateCell(1).SetCellValue(item.Constituency?.ProvinceStateName ?? "");
                row.CreateCell(2).SetCellValue(item.Constituency?.CityName ?? "");
                row.CreateCell(3).SetCellValue(item.AssemblyType?.ShortTitle ?? "");
                row.CreateCell(4).SetCellValue(item.Constituency?.ConstituencyNo ?? 0);
                row.CreateCell(5).SetCellValue(item.Constituency?.Title ?? "");
                row.CreateCell(6).SetCellValue(item.Constituency?.UrduTitle ?? "");
                row.CreateCell(7).SetCellValue(item.TotalPollingStations);
                row.CreateCell(8).SetCellValue(item.ResultPollingStations);
                row.CreateCell(9).SetCellValue(top?.Name ?? "");
                row.CreateCell(10).SetCellValue(top?.PartyEnglishName ?? "");
                row.CreateCell(11).SetCellValue(top?.NoOfVotes ?? 0);
                row.CreateCell(12).SetCellValue(updated);
            }

            using var ms = new MemoryStream();
            workbook.Write(ms, leaveOpen: true);
            return ms.ToArray();
        }
        public byte[] ExportConstituenciesCsv(IEnumerable<DashboardConstituencyVM> rows)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Country,Province,City,Assembly,ConstituencyNo,Constituency,ConstituencyUrdu,TotalPS,ResultPS,LeadingOrWinner,Party,Votes,LastUpdated");

            foreach (var item in rows)
            {
                var top = item.Candidates?
                    .OrderByDescending(c => c.IsWinner)
                    .ThenByDescending(c => c.IsLeading)
                    .ThenByDescending(c => c.NoOfVotes)
                    .FirstOrDefault();

                var updated = item.Candidates?.Max(c => c.UpdatedDateTime)?.ToString("yyyy-MM-dd HH:mm") ?? "";

                sb.AppendLine(string.Join(",",
                    Escape(item.Constituency?.CountryName),
                    Escape(item.Constituency?.ProvinceStateName),
                    Escape(item.Constituency?.CityName),
                    Escape(item.AssemblyType?.ShortTitle),
                    item.Constituency?.ConstituencyNo ?? 0,
                    Escape(item.Constituency?.Title),
                    Escape(item.Constituency?.UrduTitle),
                    item.TotalPollingStations,
                    item.ResultPollingStations,
                    Escape(top?.Name),
                    Escape(top?.PartyEnglishName),
                    top?.NoOfVotes ?? 0,
                    Escape(updated)));
            }

            // UTF-8 BOM ensures Excel renders Urdu characters correctly
            var preamble = Encoding.UTF8.GetPreamble();
            var content = Encoding.UTF8.GetBytes(sb.ToString());
            return preamble.Concat(content).ToArray();
        }

        private static string Escape(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "\"\"";
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
    }
}