using ClosedXML.Excel;
using EyeCamp.Application.Modules.Students.Import;
using EyeCamp.Application.Modules.Students.Import.Contracts;

namespace EyeCamp.Infrastructure.Students;

internal sealed class ClosedXmlRosterWorkbook : IRosterWorkbook
{
    public RosterReadResult ReadRows(Stream stream, int maxRows)
    {
        try
        {
            using var workbook = new XLWorkbook(stream);
            var sheet = workbook.Worksheets.FirstOrDefault();
            if (sheet is null)
                return Invalid("missing_columns", ["Full Name", "Class"]);
            var headers = sheet
                .Row(1)
                .CellsUsed()
                .ToDictionary(
                    cell => cell.GetString().Trim(),
                    cell => cell.Address.ColumnNumber,
                    StringComparer.OrdinalIgnoreCase
                );
            var required = new[] { "Full Name", "Class" };
            var missing = required.Where(name => !headers.ContainsKey(name)).ToArray();
            if (missing.Length != 0)
                return Invalid("missing_columns", missing);
            var last = sheet.LastRowUsed()?.RowNumber() ?? 1;
            var rows = new List<RosterRow>();
            for (var rowNumber = 2; rowNumber <= last; rowNumber++)
            {
                var row = sheet.Row(rowNumber);
                if (
                    row.CellsUsed()
                        .All(cell => string.IsNullOrWhiteSpace(cell.GetFormattedString()))
                )
                    continue;
                if (rows.Count == maxRows)
                    return new(false, null, [], true, []);
                string? Get(string column) =>
                    headers.TryGetValue(column, out var index)
                        ? row.Cell(index).GetFormattedString()
                        : null;
                rows.Add(
                    new(
                        rowNumber,
                        Get("Student ID"),
                        Get("Full Name"),
                        Get("Class"),
                        Get("Section"),
                        Get("Roll Number")
                    )
                );
            }
            return new(true, null, [], false, rows);
        }
        catch
        {
            return Invalid("unreadable_file", []);
        }
    }

    public byte[] CreateTemplate()
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Students");
        var headers = new[] { "Student ID", "Full Name", "Class", "Section", "Roll Number" };
        for (var index = 0; index < headers.Length; index++)
        {
            sheet.Cell(1, index + 1).Value = headers[index];
            sheet.Column(index + 1).Style.NumberFormat.Format = "@";
        }
        workbook.Worksheets.Add("Instructions").Cell(1, 1).Value =
            "Fill one student per row. Full Name and Class are required.";
        using var output = new MemoryStream();
        workbook.SaveAs(output);
        return output.ToArray();
    }

    private static RosterReadResult Invalid(string code, IReadOnlyCollection<string> missing) =>
        new(false, code, missing, false, []);
}
