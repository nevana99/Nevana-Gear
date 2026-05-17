using ClosedXML.Excel;
using NevanaGear.Application.DTOs.Reports;
using NevanaGear.Application.Interfaces;

namespace NevanaGear.Infrastructure.Exports;

public sealed class ExcelReportExporter : IReportExporter
{
    private const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public ReportExportFile ExportInventory(IReadOnlyList<InventoryReportRow> rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Inventario");

        sheet.Cell(1, 1).Value = "ID";
        sheet.Cell(1, 2).Value = "Nome";
        sheet.Cell(1, 3).Value = "Marca";
        sheet.Cell(1, 4).Value = "Numero de serie";
        sheet.Cell(1, 5).Value = "Status";
        sheet.Cell(1, 6).Value = "Endereco";
        sheet.Cell(1, 7).Value = "Ultimo responsavel";

        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var line = i + 2;
            sheet.Cell(line, 1).Value = row.Id;
            sheet.Cell(line, 2).Value = row.Name;
            sheet.Cell(line, 3).Value = row.Brand;
            sheet.Cell(line, 4).Value = row.SerialNumber;
            sheet.Cell(line, 5).Value = row.Status.ToString();
            sheet.Cell(line, 6).Value = row.StorageLocationCode;
            sheet.Cell(line, 7).Value = row.LastBorrowedByCollaboratorName;
        }

        Format(sheet);
        return ToFile(workbook, $"nevana-gear-inventario-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }

    public ReportExportFile ExportMovements(IReadOnlyList<MovementReportRow> rows, DateTime startDate, DateTime endDate)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Movimentacoes");

        sheet.Cell(1, 1).Value = "ID";
        sheet.Cell(1, 2).Value = "Ferramenta";
        sheet.Cell(1, 3).Value = "Colaborador";
        sheet.Cell(1, 4).Value = "Tipo";
        sheet.Cell(1, 5).Value = "Data/hora";
        sheet.Cell(1, 6).Value = "Observacoes";

        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var line = i + 2;
            sheet.Cell(line, 1).Value = row.Id;
            sheet.Cell(line, 2).Value = row.ToolName;
            sheet.Cell(line, 3).Value = row.CollaboratorName;
            sheet.Cell(line, 4).Value = row.Type.ToString();
            sheet.Cell(line, 5).Value = row.OccurredAt;
            sheet.Cell(line, 6).Value = row.Notes;
        }

        Format(sheet);
        return ToFile(workbook, $"nevana-gear-movimentacoes-{startDate:yyyyMMdd}-{endDate:yyyyMMdd}.xlsx");
    }

    private static void Format(IXLWorksheet sheet)
    {
        var header = sheet.Row(1);
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#0F172A");
        header.Style.Font.FontColor = XLColor.White;
        sheet.Columns().AdjustToContents();
    }

    private static ReportExportFile ToFile(XLWorkbook workbook, string fileName)
    {
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return new ReportExportFile(fileName, ContentType, stream.ToArray());
    }
}
