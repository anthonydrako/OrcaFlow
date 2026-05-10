using OrcaFlow.Application.Common.Interfaces;
using OrcaFlow.Application.DTOs;
using OrcaFlow.Domain.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OrcaFlow.Infrastructure.Services;

public class PdfService : IPdfService
{
    public Task<byte[]> GenerateQuotePdfAsync(QuoteDto quote, CancellationToken ct = default)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                page.Header().Element(ComposeHeader(quote));
                page.Content().Element(ComposeContent(quote));
                page.Footer().Element(ComposeFooter(quote));
            });
        });

        var bytes = pdf.GeneratePdf();
        return Task.FromResult(bytes);
    }

    private static Action<IContainer> ComposeHeader(QuoteDto q) => container =>
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text("OrcaFlow").FontSize(24).Bold().FontColor("#1E3A5F");
                col.Item().Text("Sistema de Orçamentos Inteligente").FontSize(10).FontColor("#666666");
            });

            row.ConstantItem(200).Column(col =>
            {
                col.Item().AlignRight().Text($"ORÇAMENTO #{q.Number}").FontSize(16).Bold().FontColor("#2E86DE");
                col.Item().AlignRight().Text($"Data: {q.CreatedAt:dd/MM/yyyy}").FontSize(9);
                col.Item().AlignRight().Text($"Válido até: {q.ValidUntil:dd/MM/yyyy}").FontSize(9).FontColor("#E74C3C");
                col.Item().AlignRight().Padding(2)
                    .Background(GetStatusColor(q.Status))
                    .Text($"  {q.StatusLabel.ToUpper()}  ").FontSize(9).Bold().FontColor(Colors.White);
            });
        });

        container.PaddingTop(10).LineHorizontal(2).LineColor("#1E3A5F");
    };

    private static Action<IContainer> ComposeContent(QuoteDto q) => container =>
    {
        container.PaddingTop(20).Column(col =>
        {
            // Client info
            col.Item().Background("#F8F9FA").Padding(12).Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("CLIENTE").FontSize(8).Bold().FontColor("#666666");
                    c.Item().Text(q.ClientName).Bold().FontSize(12);
                    if (!string.IsNullOrEmpty(q.ClientCompany))
                        c.Item().Text(q.ClientCompany).FontColor("#444444");
                    c.Item().Text(q.ClientEmail).FontColor("#2E86DE");
                });
            });

            col.Item().PaddingTop(20);

            // Items table
            col.Item().Text("ITENS DO ORÇAMENTO").FontSize(9).Bold().FontColor("#1E3A5F");
            col.Item().PaddingTop(5).Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(4);
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(1.5f);
                });

                // Header
                table.Header(header =>
                {
                    header.Cell().Background("#1E3A5F").Padding(6).Text("PRODUTO/SERVIÇO").FontColor(Colors.White).Bold().FontSize(9);
                    header.Cell().Background("#1E3A5F").Padding(6).AlignCenter().Text("QTD").FontColor(Colors.White).Bold().FontSize(9);
                    header.Cell().Background("#1E3A5F").Padding(6).AlignRight().Text("UNIT.").FontColor(Colors.White).Bold().FontSize(9);
                    header.Cell().Background("#1E3A5F").Padding(6).AlignCenter().Text("DESC.").FontColor(Colors.White).Bold().FontSize(9);
                    header.Cell().Background("#1E3A5F").Padding(6).AlignRight().Text("TOTAL").FontColor(Colors.White).Bold().FontSize(9);
                });

                var i = 0;
                foreach (var item in q.Items)
                {
                    var bg = i % 2 == 0 ? (string)Colors.White : "#F5F8FA";
                    table.Cell().Background(bg).Padding(6).Column(c =>
                    {
                        c.Item().Text(item.ProductName).Bold().FontSize(9);
                        if (!string.IsNullOrEmpty(item.Description))
                            c.Item().Text(item.Description).FontSize(8).FontColor("#777777");
                    });
                    table.Cell().Background(bg).Padding(6).AlignCenter().Text($"{item.Quantity:G} {item.Unit}").FontSize(9);
                    table.Cell().Background(bg).Padding(6).AlignRight().Text(item.UnitPrice.ToString("C2")).FontSize(9);
                    table.Cell().Background(bg).Padding(6).AlignCenter().Text(item.DiscountPercent > 0 ? $"{item.DiscountPercent}%" : "-").FontSize(9);
                    table.Cell().Background(bg).Padding(6).AlignRight().Text(item.TotalPrice.ToString("C2")).Bold().FontSize(9);
                    i++;
                }
            });

            // Totals
            col.Item().PaddingTop(10).AlignRight().Column(totals =>
            {
                totals.Item().Row(row =>
                {
                    row.ConstantItem(140).Text("Subtotal:").AlignRight().FontSize(10);
                    row.ConstantItem(100).Text(q.Subtotal.ToString("C2")).AlignRight().FontSize(10);
                });
                if (q.TotalDiscount > 0)
                {
                    totals.Item().Row(row =>
                    {
                        row.ConstantItem(140).Text("Desconto:").AlignRight().FontSize(10).FontColor("#E74C3C");
                        row.ConstantItem(100).Text($"- {q.TotalDiscount:C2}").AlignRight().FontSize(10).FontColor("#E74C3C");
                    });
                }
                totals.Item().PaddingTop(5).Row(row =>
                {
                    row.ConstantItem(140).Text("TOTAL:").AlignRight().FontSize(14).Bold().FontColor("#1E3A5F");
                    row.ConstantItem(100).Text(q.Total.ToString("C2")).AlignRight().FontSize(14).Bold().FontColor("#1E3A5F");
                });
            });

            // Notes
            if (!string.IsNullOrEmpty(q.Notes))
            {
                col.Item().PaddingTop(20).Column(c =>
                {
                    c.Item().Text("OBSERVAÇÕES").FontSize(9).Bold().FontColor("#1E3A5F");
                    c.Item().PaddingTop(4).Background("#FFF9E6").Padding(10).Text(q.Notes).FontSize(9);
                });
            }

            if (!string.IsNullOrEmpty(q.TermsAndConditions))
            {
                col.Item().PaddingTop(15).Column(c =>
                {
                    c.Item().Text("TERMOS E CONDIÇÕES").FontSize(9).Bold().FontColor("#1E3A5F");
                    c.Item().PaddingTop(4).Text(q.TermsAndConditions).FontSize(8).FontColor("#666666");
                });
            }
        });
    };

    private static Action<IContainer> ComposeFooter(QuoteDto q) => container =>
    {
        container.Row(row =>
        {
            row.RelativeItem().Text($"OrcaFlow — Orçamento #{q.Number}").FontSize(8).FontColor("#999999");
            row.RelativeItem().AlignRight().Text(x =>
            {
                x.Span("Página ").FontSize(8).FontColor("#999999");
                x.CurrentPageNumber().FontSize(8).FontColor("#999999");
                x.Span(" de ").FontSize(8).FontColor("#999999");
                x.TotalPages().FontSize(8).FontColor("#999999");
            });
        });
    };

    private static string GetStatusColor(QuoteStatus status) => status switch
    {
        QuoteStatus.Won => "#27AE60",
        QuoteStatus.Lost => "#E74C3C",
        QuoteStatus.Sent => "#2E86DE",
        QuoteStatus.Viewed => "#8E44AD",
        QuoteStatus.Expired => "#F39C12",
        _ => "#95A5A6"
    };
}