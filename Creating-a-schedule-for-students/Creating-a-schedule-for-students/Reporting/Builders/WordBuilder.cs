
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace Creating_a_schedule_for_students.Reporting.Builders;

public sealed class WordBuilder
{
    private readonly string _path;
    private readonly List<OpenXmlElement> _elements = new();

    public WordBuilder(string path) => _path = path;

    private static W.RunProperties CreateFontProperties(bool bold = false, string? size = null)
    {
        var properties = new W.RunProperties(
            new W.RunFonts
            {
                Ascii = "Times New Roman",
                HighAnsi = "Times New Roman",
                EastAsia = "Times New Roman",
                ComplexScript = "Times New Roman"
            });

        if (bold) properties.Append(new W.Bold());
        if (size != null) properties.Append(new W.FontSize { Val = size });

        return properties;
    }

    public WordBuilder AddHeading(string text)
    {
        var paragraph = new W.Paragraph();
        var run = new W.Run(
            CreateFontProperties(true, "30"),
            new W.Text(text));

        paragraph.Append(run);
        _elements.Add(paragraph);

        return this;
    }

    public WordBuilder AddText(string text)
    {
        var paragraph = new W.Paragraph();
        var run = new W.Run(
            CreateFontProperties(),
            new W.Text(text ?? string.Empty));

        paragraph.Append(run);
        _elements.Add(paragraph);

        return this;
    }

    public WordBuilder AddTable(
        IEnumerable<string> headers,
        IEnumerable<IEnumerable<string>> rows,
        IReadOnlyList<double> columnWidthsCm)
    {
        var headerList = headers.ToList();

        if (!headerList.Any())
            throw new ArgumentException("У таблицы должен быть хотя бы один столбец.", nameof(headers));

        if (columnWidthsCm.Count != headerList.Count || columnWidthsCm.Any(x => x <= 0))
            throw new ArgumentException("Количество ширин должно совпадать с количеством колонок.", nameof(columnWidthsCm));

        var table = new W.Table();

        table.AppendChild(new W.TableProperties(
            new W.TableBorders(
                new W.TopBorder { Val = BorderValues.Single, Size = 8 },
                new W.BottomBorder { Val = BorderValues.Single, Size = 8 },
                new W.LeftBorder { Val = BorderValues.Single, Size = 8 },
                new W.RightBorder { Val = BorderValues.Single, Size = 8 },
                new W.InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
                new W.InsideVerticalBorder { Val = BorderValues.Single, Size = 6 })));

        var grid = new W.TableGrid();

        foreach (var width in columnWidthsCm)
            grid.Append(new W.GridColumn { Width = (width * 567).ToString("0") });

        table.Append(grid);

        W.TableRow MakeRow(IEnumerable<string> values, bool bold)
        {
            var row = new W.TableRow();
            var columnIndex = 0;

            foreach (var value in values)
            {
                var run = new W.Run(
                    CreateFontProperties(bold),
                    new W.Text(value ?? string.Empty)
                    {
                        Space = SpaceProcessingModeValues.Preserve
                    });

                var cell = new W.TableCell(new W.Paragraph(run));

                cell.Append(new W.TableCellProperties(
                    new W.TableCellWidth
                    {
                        Type = W.TableWidthUnitValues.Dxa,
                        Width = (columnWidthsCm[columnIndex++] * 567).ToString("0")
                    }));

                row.Append(cell);
            }

            return row;
        }

        var firstHeader = headerList.First();
        var headerCells = new[] { firstHeader }
            .Concat(headerList.Skip(1))
            .ToList();

        table.Append(MakeRow(headerCells, true));

        foreach (var row in rows.Select(x => x.ToList()))
        {
            if (row.Count != headerList.Count)
                throw new ArgumentException("Количество значений строки не совпадает с количеством колонок.");

            table.Append(MakeRow(row, false));
        }

        _elements.Add(table);

        return this;
    }

    public void Save()
    {
        using var document = WordprocessingDocument.Create(_path, WordprocessingDocumentType.Document);

        var mainPart = document.AddMainDocumentPart();
        mainPart.Document = new W.Document(new W.Body());

        var stylesPart = mainPart.AddNewPart<StyleDefinitionsPart>();
        stylesPart.Styles = new W.Styles(
            new W.DocDefaults(
                new W.RunPropertiesDefault(
                    CreateFontProperties())));

        stylesPart.Styles.Save();

        foreach (var element in _elements)
            mainPart.Document.Body!.Append(element.CloneNode(true));

        mainPart.Document.Save();
    }
}
