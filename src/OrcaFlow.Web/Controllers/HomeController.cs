using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OrcaFlow.Web.Controllers;

public class HomeController : Controller
{
    [AllowAnonymous]
    public IActionResult Error(string? message = null)
    {
        ViewBag.Message = message ?? "Ocorreu um erro inesperado.";
        return View();
    }
}
