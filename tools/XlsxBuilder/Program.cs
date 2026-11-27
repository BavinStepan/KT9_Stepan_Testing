using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

var csvPath = args.Length > 0 ? args[0] : "test-cases.csv";
var xlsxPath = args.Length > 1 ? args[1] : "test-cases.xlsx";

var lines = File.ReadAllLines(csvPath).Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
var rows = lines.Select(ParseLine).ToList();
var columnCount = rows.Max(row => row.Length);

using var package = SpreadsheetDocument.Create(xlsxPath, SpreadsheetDocumentType.Workbook);
var workbookPart = package.AddWorkbookPart();
workbookPart.Workbook = new Workbook();

var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
var sheetData = new SheetData();
worksheetPart.Worksheet = new Worksheet(
    new SheetViews(new SheetView(new Pane { VerticalSplit = 1, TopLeftCell = "A2", ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen }) { WorkbookViewId = 0 }),
    new Columns(BuildColumns(columnCount)),
    sheetData,
    new AutoFilter { Reference = $"A1:{ColumnName(columnCount)}1" });

var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
stylesPart.Stylesheet = BuildStylesheet();
stylesPart.Stylesheet.Save();

for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
{
    var row = new Row { RowIndex = (uint)(rowIndex + 1) };
    var styleIndex = rowIndex == 0 ? 1u : 2u;

    for (var columnIndex = 0; columnIndex < rows[rowIndex].Length; columnIndex++)
    {
        row.Append(new Cell
        {
            CellReference = ColumnName(columnIndex + 1) + (rowIndex + 1),
            DataType = CellValues.InlineString,
            StyleIndex = styleIndex,
            InlineString = new InlineString(new Text(rows[rowIndex][columnIndex]) { Space = SpaceProcessingModeValues.Preserve })
        });
    }

    sheetData.Append(row);
}

workbookPart.Workbook.AppendChild(new Sheets(new Sheet
{
    Id = workbookPart.GetIdOfPart(worksheetPart),
    SheetId = 1,
    Name = "Тест-кейсы"
}));

workbookPart.Workbook.Save();
Console.WriteLine("saved: " + Path.GetFullPath(xlsxPath));

static string[] ParseLine(string line)
{
    var cells = new List<string>();
    var current = new System.Text.StringBuilder();
    var insideQuotes = false;

    foreach (var symbol in line)
    {
        if (symbol == '"')
        {
            insideQuotes = !insideQuotes;
            continue;
        }

        if (symbol == ';' && !insideQuotes)
        {
            cells.Add(current.ToString().Trim());
            current.Clear();
            continue;
        }

        current.Append(symbol);
    }

    cells.Add(current.ToString().Trim());
    return cells.ToArray();
}

static Columns BuildColumns(int count)
{
    var widths = new[] { 9, 10, 42, 13, 34, 60, 45, 50, 20 };
    var columns = new Columns();

    for (var index = 0; index < count; index++)
    {
        columns.Append(new Column
        {
            Min = (uint)(index + 1),
            Max = (uint)(index + 1),
            Width = index < widths.Length ? widths[index] : 20,
            CustomWidth = true
        });
    }

    return columns;
}

static string ColumnName(int index)
{
    var name = string.Empty;
    while (index > 0)
    {
        var remainder = (index - 1) % 26;
        name = (char)('A' + remainder) + name;
        index = (index - 1) / 26;
    }
    return name;
}

static Stylesheet BuildStylesheet() => new(
    new Fonts(
        new Font(new FontSize { Val = 10 }, new FontName { Val = "Calibri" }),
        new Font(new Bold(), new FontSize { Val = 10 }, new FontName { Val = "Calibri" }, new Color { Rgb = "1F3864" }))
    { Count = 2 },
    new Fills(
        new Fill(new PatternFill { PatternType = PatternValues.None }),
        new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
        new Fill(new PatternFill(new ForegroundColor { Rgb = "DBE5F1" }) { PatternType = PatternValues.Solid }))
    { Count = 3 },
    new Borders(
        new Border(new LeftBorder(), new RightBorder(), new TopBorder(), new BottomBorder(), new DiagonalBorder()),
        new Border(
            new LeftBorder(new Color { Rgb = "B6C7D6" }) { Style = BorderStyleValues.Thin },
            new RightBorder(new Color { Rgb = "B6C7D6" }) { Style = BorderStyleValues.Thin },
            new TopBorder(new Color { Rgb = "B6C7D6" }) { Style = BorderStyleValues.Thin },
            new BottomBorder(new Color { Rgb = "B6C7D6" }) { Style = BorderStyleValues.Thin },
            new DiagonalBorder()))
    { Count = 2 },
    new CellFormats(
        new CellFormat { FontId = 0, FillId = 0, BorderId = 0 },
        new CellFormat { FontId = 1, FillId = 2, BorderId = 1, ApplyFont = true, ApplyFill = true, ApplyBorder = true, ApplyAlignment = true, Alignment = new Alignment { Vertical = VerticalAlignmentValues.Center, WrapText = true } },
        new CellFormat { FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true, ApplyAlignment = true, Alignment = new Alignment { Vertical = VerticalAlignmentValues.Top, WrapText = true } })
    { Count = 3 });
