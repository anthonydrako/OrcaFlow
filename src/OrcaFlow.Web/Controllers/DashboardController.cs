using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrcaFlow.Application.Features.Dashboard.Queries;

namespace OrcaFlow.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IMediator _mediator;
    public DashboardController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index()
    {
        var vm = await _mediator.Send(new GetDashboardQuery());
        return View(vm);
    }
}
