using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrcaFlow.Application.Features.Clients.Queries;
using OrcaFlow.Application.Features.Products.Queries;
using OrcaFlow.Application.Features.Quotes.Commands;
using OrcaFlow.Application.Features.Quotes.Queries;
using OrcaFlow.Application.Common.Interfaces;
using OrcaFlow.Domain.Enums;
using OrcaFlow.Web.ViewModels;
// Fixed controller - complete implementation

namespace OrcaFlow.Web.Controllers;

[Authorize]
public class QuotesController : Controller
{
    private readonly IMediator _mediator;
    private readonly IPdfService _pdfService;

    public QuotesController(IMediator mediator, IPdfService pdfService)
    { _mediator = mediator; _pdfService = pdfService; }

    public async Task<IActionResult> Index(QuoteStatus? status = null)
    {
        var quotes = await _mediator.Send(new GetAllQuotesQuery(status));
        ViewBag.CurrentStatus = status;
        return View(quotes);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var quote = await _mediator.Send(new GetQuoteByIdQuery(id));
        return View(quote);
    }

    public async Task<IActionResult> Create()
    {
        var clients = await _mediator.Send(new GetAllClientsQuery());
        ViewBag.Clients = clients;
        return View(new CreateQuoteViewModel { ValidUntil = DateTime.Today.AddDays(30) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateQuoteViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Clients = await _mediator.Send(new GetAllClientsQuery());
            return View(vm);
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var quote = await _mediator.Send(new CreateQuoteCommand(
            vm.ClientId, vm.ValidUntil, vm.Notes, vm.TermsAndConditions, userId));

        TempData["Success"] = $"Orçamento {quote.Number} criado com sucesso!";
        return RedirectToAction(nameof(Details), new { id = quote.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(AddItemViewModel vm)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Details), new { id = vm.QuoteId });

        await _mediator.Send(new AddQuoteItemCommand(
            vm.QuoteId,
            vm.ProductId == Guid.Empty ? null : vm.ProductId,
            vm.ProductName!,
            vm.UnitPrice,
            vm.Quantity,
            vm.Unit!,
            vm.DiscountPercent,
            vm.Description));

        return RedirectToAction(nameof(Details), new { id = vm.QuoteId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(Guid quoteId, Guid itemId)
    {
        await _mediator.Send(new RemoveQuoteItemCommand(quoteId, itemId));
        return RedirectToAction(nameof(Details), new { id = quoteId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(Guid id)
    {
        var quote = await _mediator.Send(new SendQuoteCommand(id));
        TempData["Success"] = $"Orçamento {quote.Number} enviado!";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Win(Guid id, string? reason)
    {
        var quote = await _mediator.Send(new CloseQuoteCommand(id, true, reason));
        TempData["Success"] = $"🎉 Orçamento {quote.Number} marcado como GANHO!";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Lose(Guid id, string? reason)
    {
        var quote = await _mediator.Send(new CloseQuoteCommand(id, false, reason));
        TempData["Warning"] = $"Orçamento {quote.Number} marcado como perdido.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyDiscount(Guid id, decimal discountPercent, decimal discountAmount)
    {
        await _mediator.Send(new ApplyDiscountCommand(id, discountPercent, discountAmount));
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> ExportPdf(Guid id)
    {
        var quote = await _mediator.Send(new GetQuoteByIdQuery(id));
        var pdf = await _pdfService.GenerateQuotePdfAsync(quote);
        return File(pdf, "application/pdf", $"orcamento-{quote.Number}.pdf");
    }

    // Public view for client
    [AllowAnonymous]
    public async Task<IActionResult> View(string token)
    {
        var quote = await _mediator.Send(new GetQuoteByTokenQuery(token));
        return View("PublicView", quote);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteQuoteCommand(id));
        TempData["Success"] = "Orçamento excluído.";
        return RedirectToAction(nameof(Index));
    }

    // API endpoint for product search (AJAX)
    [HttpGet]
    public async Task<IActionResult> SearchProducts(string term)
    {
        var products = await _mediator.Send(new GetAllProductsQuery());
        var filtered = products
            .Where(p => p.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(p => new { p.Id, p.Name, p.UnitPrice, p.Unit, p.Category })
            .Take(10);
        return Json(filtered);
    }
}
