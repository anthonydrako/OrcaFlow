using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrcaFlow.Application.Features.Clients.Commands;
using OrcaFlow.Application.Features.Clients.Queries;
using OrcaFlow.Application.Features.Products.Commands;
using OrcaFlow.Application.Features.Products.Queries;
using OrcaFlow.Web.ViewModels;

namespace OrcaFlow.Web.Controllers;

[Authorize]
public class ClientsController : Controller
{
    private readonly IMediator _mediator;
    public ClientsController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index()
    {
        var clients = await _mediator.Send(new GetAllClientsQuery(false));
        return View(clients);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var client = await _mediator.Send(new GetClientByIdQuery(id));
        return View(client);
    }

    public IActionResult Create() => View(new ClientViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClientViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var client = await _mediator.Send(new CreateClientCommand(
            vm.Name!, vm.Email!, vm.CompanyName, vm.Phone, vm.Document, vm.Notes));
        TempData["Success"] = $"Cliente {client.Name} criado com sucesso!";
        return RedirectToAction(nameof(Details), new { id = client.Id });
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var client = await _mediator.Send(new GetClientByIdQuery(id));
        var vm = new ClientViewModel
        {
            Id = client.Id, Name = client.Name, Email = client.Email,
            CompanyName = client.CompanyName, Phone = client.Phone,
            Document = client.Document, Notes = client.Notes
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, ClientViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var client = await _mediator.Send(new UpdateClientCommand(
            id, vm.Name!, vm.Email!, vm.CompanyName, vm.Phone, vm.Document, vm.Notes));
        TempData["Success"] = "Cliente atualizado com sucesso!";
        return RedirectToAction(nameof(Details), new { id = client.Id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteClientCommand(id));
        TempData["Success"] = "Cliente removido.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Search(string term)
    {
        var clients = await _mediator.Send(new SearchClientsQuery(term));
        return Json(clients);
    }
}

public class ProductsController : Controller
{
    private readonly IMediator _mediator;
    public ProductsController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index()
    {
        var products = await _mediator.Send(new GetAllProductsQuery(false));
        return View(products);
    }

    public IActionResult Create() => View(new ProductViewModel { Unit = "un" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        await _mediator.Send(new CreateProductCommand(
            vm.Name!, vm.UnitPrice, vm.Description, vm.SKU, vm.Unit!, vm.Category));
        TempData["Success"] = "Produto criado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var product = await _mediator.Send(new GetAllProductsQuery(false));
        var p = product.FirstOrDefault(x => x.Id == id);
        if (p is null) return NotFound();
        return View(new ProductViewModel
        {
            Id = p.Id, Name = p.Name, Description = p.Description,
            SKU = p.SKU, UnitPrice = p.UnitPrice, Unit = p.Unit, Category = p.Category
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, ProductViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        await _mediator.Send(new UpdateProductCommand(
            id, vm.Name!, vm.UnitPrice, vm.Description, vm.SKU, vm.Unit!, vm.Category));
        TempData["Success"] = "Produto atualizado!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteProductCommand(id));
        TempData["Success"] = "Produto removido.";
        return RedirectToAction(nameof(Index));
    }
}
