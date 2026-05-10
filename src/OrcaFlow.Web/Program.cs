using AspNetCoreRateLimit;
using OrcaFlow.Application;
using OrcaFlow.Infrastructure;
using OrcaFlow.Web.Extensions;
using OrcaFlow.Web.Middleware;
using Serilog;
using Serilog.Events;

// ── Structured Logging ────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/orcaflow-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("Starting OrcaFlow...");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    // ── Core Services ─────────────────────────────────────────────────────────
    OrcaFlow.Application.DependencyInjection.AddApplication(builder.Services);
    OrcaFlow.Infrastructure.DependencyInjection.AddInfrastructure(builder.Services, builder.Configuration);

    // ── MVC ───────────────────────────────────────────────────────────────────
    builder.Services.AddControllersWithViews(opts =>
    {
        opts.Filters.Add<OrcaFlow.Web.Filters.GlobalExceptionFilter>();
    })
    .AddRazorRuntimeCompilation();

    // ── Antiforgery / CSRF ────────────────────────────────────────────────────
    builder.Services.AddAntiforgery(opts =>
    {
        opts.HeaderName = "X-CSRF-TOKEN";
        opts.Cookie.HttpOnly = true;
        opts.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.Always;
        opts.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict;
    });

    // ── Rate Limiting ─────────────────────────────────────────────────────────
    builder.Services.AddMemoryCache();
    builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
    builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
    builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
    builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
    builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
    builder.Services.AddInMemoryRateLimiting();

    // ── HSTS & HTTPS ──────────────────────────────────────────────────────────
    builder.Services.AddHsts(opts =>
    {
        opts.MaxAge = TimeSpan.FromDays(365);
        opts.IncludeSubDomains = true;
        opts.Preload = true;
    });
    builder.Services.AddHttpsRedirection(opts => opts.HttpsPort = 443);

    // ── Swagger ───────────────────────────────────────────────────────────────
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new()
        {
            Title = "OrcaFlow API",
            Version = "v1",
            Description = "Sistema de Orçamentos Inteligente — API REST"
        });
    });

    // ── Current User Service ──────────────────────────────────────────────────
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<OrcaFlow.Application.Common.Interfaces.ICurrentUserService,
        OrcaFlow.Web.Services.CurrentUserService>();

    var app = builder.Build();

    // ── Middleware Pipeline ───────────────────────────────────────────────────
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }
    else
    {
        app.UseSwagger();
        app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "OrcaFlow API v1"));
    }

    app.UseHttpsRedirection();
    app.UseIpRateLimiting();
    app.UseStaticFiles();
    app.UseRouting();

    // ── Security Headers Middleware ───────────────────────────────────────────
    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseSerilogRequestLogging();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Dashboard}/{action=Index}/{id?}");

    // ── Migrate & Seed ────────────────────────────────────────────────────────
    await app.MigrateAndSeedAsync();

    Log.Information("OrcaFlow started successfully.");
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "OrcaFlow terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}