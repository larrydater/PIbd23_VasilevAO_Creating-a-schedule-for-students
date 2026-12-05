using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Globalization;

namespace Creating_a_schedule_for_students.Reporting.Builders;

public sealed class ExcelBuilder
{
    private readonly string _path;
    private readonly List<(string[] Headers, List<string[]> Rows, string[]? Totals)> _tables = new();
    private string _title = string.Empty;
    private string _subtitle = string.Empty;

    public ExcelBuilder(string path) => _path = path;
    public ExcelBuilder AddHeading(string text) { _title = text; return this; }
    public ExcelBuilder AddText(string text) { _subtitle = text; return this; }

    public ExcelBuilder AddTable(IEnumerable<string> headers, IEnumerable<IEnumerable<string>> rows, IEnumerable<string> totals)
    {
        var headerArray = headers.ToArray();
        if (headerArray.Length == 0) throw new ArgumentException("Таблица должна содержать колонки.");
        var rowArray = rows.Select(x => x.ToArray()).ToList();
        if (rowArray.Any(x => x.Length != headerArray.Length))
            throw new ArgumentException("Количество значений в строках должно совпадать с количеством колонок.");
        var totalArray = totals.ToArray();
        if (totalArray.Length != headerArray.Length)
            throw new ArgumentException("Строка Итого должна содержать столько же значений, сколько колонок.");
        _tables.Add((headerArray, rowArray, totalArray));
        return this;
    }

    public void Save()
    {
        using var document = SpreadsheetDocument.Create(_path, SpreadsheetDocumentType.Workbook);
        var workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();
        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        var sheetData = new SheetData();
        worksheetPart.Worksheet = new Worksheet(new Columns(new Column { Min = 1, Max = 6, Width = 22, CustomWidth = true }),sheetData);
        workbookPart.Workbook.Append(new Sheets(new Sheet { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Отчет" }));
        var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = CreateStyles();
        stylesPart.Stylesheet.Save();
        var rowIndex = 1U;
        if (!string.IsNullOrWhiteSpace(_title)) sheetData.Append(TextRow(rowIndex++, new[] { _title }, 1));
        if (!string.IsNullOrWhiteSpace(_subtitle)) sheetData.Append(TextRow(rowIndex++, new[] { _subtitle }, 0));
        foreach (var table in _tables)
        {
            sheetData.Append(TextRow(rowIndex++, table.Headers, 2));
            foreach (var row in table.Rows)sheetData.Append(TextRow(rowIndex++, row, 4));
            sheetData.Append(TextRow(rowIndex++, table.Totals!, 3));
            rowIndex++;
        }
        worksheetPart.Worksheet.Save();
        workbookPart.Workbook.Save();
    }


    private static Row TextRow(uint index, IEnumerable<string> values, uint style)
    {
        var row = new Row { RowIndex = index };
        uint column = 1;

        foreach (var value in values)
        {
            var text = value ?? string.Empty;
            var cell = new Cell
            {
                CellReference = GetColumnName(column++) + index,
                StyleIndex = style
            };

            if (double.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
            {
                cell.DataType = CellValues.Number;
                cell.CellValue = new CellValue(number.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                cell.DataType = CellValues.InlineString;
                cell.InlineString = new InlineString(new Text(text));
            }
            row.Append(cell);
        }
        return row;
    }


    private static string GetColumnName(uint column)
    {
        var name = string.Empty;
        while (column > 0) { var rem = (int)((column - 1) % 26); name = (char)('A' + rem) + name; column = (column - 1) / 26; }
        return name;
    }


    private static Stylesheet CreateStyles()
    {
        var fonts = new Fonts(
            new DocumentFormat.OpenXml.Spreadsheet.Font(new FontSize { Val = 11 }, new FontName { Val = "TimesNewRoman" }),
            new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "TimesNewRoman" }),
            new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "TimesNewRoman" }),
            new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "TimesNewRoman" }));

        var fills = new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 }));

        var borders = new Borders(
            new Border(),
            new Border(
                new LeftBorder { Style = BorderStyleValues.Thin },
                new RightBorder { Style = BorderStyleValues.Thin },
                new TopBorder { Style = BorderStyleValues.Thin },
                new BottomBorder { Style = BorderStyleValues.Thin }));

        Alignment Center() => new Alignment
        {
            Horizontal = HorizontalAlignmentValues.Center,
            Vertical = VerticalAlignmentValues.Center,
            WrapText = true
        };

        var formats = new CellFormats(
        new CellFormat { ApplyAlignment = true, Alignment = Center() },
        new CellFormat { FontId = 1, ApplyFont = true, ApplyAlignment = true, Alignment = Center() },
        new CellFormat { FontId = 2, BorderId = 1, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true, Alignment = Center() },
        new CellFormat { FontId = 3, BorderId = 1, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true, Alignment = Center() },
        new CellFormat { BorderId = 1, ApplyBorder = true, ApplyAlignment = true, Alignment = Center() });
        return new Stylesheet(
            fonts,
            fills,
            borders,
            new CellStyleFormats(new CellFormat()),
            formats,
            new CellStyles(new CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 }));
    }

}
