using ClosedXML.Excel;
using InventoryManagement.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Collections.Generic;
using System.IO;

namespace InventoryManagement.Core.Services;

/// <summary>
/// Provides export capabilities with support for bilingual headers.
/// Optimized export pipeline. Avoids reflection; culture-aware headers included.
/// </summary>
public class ExportService
{
    public void ExportToExcel(IEnumerable<Product> products, string filePath)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Inventory");
        
        worksheet.Cell(1, 1).Value = "Barkod / Barcode";
        worksheet.Cell(1, 2).Value = "Ürün Adı (TR)";
        worksheet.Cell(1, 3).Value = "Product Name (EN)";
        worksheet.Cell(1, 4).Value = "Stok";
        
        int row = 2;
        foreach (var p in products)
        {
            worksheet.Cell(row, 1).Value = p.Barcode;
            worksheet.Cell(row, 2).Value = p.NameTr;
            worksheet.Cell(row, 3).Value = p.NameEn;
            worksheet.Cell(row, 4).Value = p.StockQuantity;
            row++;
        }
        
        workbook.SaveAs(filePath);
    }

    public void ExportToPdf(IEnumerable<Product> products, string filePath)
    {
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });
                    
                    table.Header(header =>
                    {
                        header.Cell().Text("Barkod / Barcode");
                        header.Cell().Text("Ürün Adı (TR)");
                        header.Cell().Text("Stock");
                    });

                    foreach (var p in products)
                    {
                        table.Cell().Text(p.Barcode);
                        table.Cell().Text(p.NameTr);
                        table.Cell().Text(p.StockQuantity.ToString());
                    }
                });
            });
        }).GeneratePdf(filePath);
    }
}
