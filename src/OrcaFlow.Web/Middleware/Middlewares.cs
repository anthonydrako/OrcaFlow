using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OrcaFlow.Application.Exceptions;
using OrcaFlow.Domain.Exceptions;

namespace OrcaFlow.Web.Middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["X-XSS-Protection"] = "1; mode=block";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";
            headers["Content-Security-Policy"] =
                "default-src 'self'; " +
                "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://cdnjs.cloudflare.com; " +
                "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://fonts.googleapis.com; " +
                "font-src 'self' https://fonts.gstatic.com https://cdn.jsdelivr.net; " +
                "img-src 'self' data:;";

            await _next(context);
        }
    }
}

namespace OrcaFlow.Web.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;
        private readonly IWebHostEnvironment _env;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger, IWebHostEnvironment env)
        { _logger = logger; _env = env; }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "Unhandled exception: {Message}", context.Exception.Message);

            if (context.Exception is ValidationException valEx)
            {
                context.Result = new BadRequestObjectResult(new { errors = valEx.Errors });
                context.ExceptionHandled = true;
                return;
            }

            if (context.Exception is DomainException domEx)
            {
                if (context.HttpContext.Request.Headers["Accept"].ToString().Contains("application/json"))
                {
                    context.Result = new BadRequestObjectResult(new { error = domEx.Message });
                }
                else
                {
                    context.Result = new RedirectToActionResult("Error", "Home",
                        new { message = domEx.Message });
                }
                context.ExceptionHandled = true;
                return;
            }

            if (context.Exception is NotFoundException nfEx)
            {
                context.Result = new NotFoundObjectResult(new { error = nfEx.Message });
                context.ExceptionHandled = true;
            }
        }
    }
}
