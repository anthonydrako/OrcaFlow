# ── Build Stage ──────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore (cache layer)
COPY ["src/OrcaFlow.Domain/OrcaFlow.Domain.csproj", "src/OrcaFlow.Domain/"]
COPY ["src/OrcaFlow.Application/OrcaFlow.Application.csproj", "src/OrcaFlow.Application/"]
COPY ["src/OrcaFlow.Infrastructure/OrcaFlow.Infrastructure.csproj", "src/OrcaFlow.Infrastructure/"]
COPY ["src/OrcaFlow.Web/OrcaFlow.Web.csproj", "src/OrcaFlow.Web/"]
RUN dotnet restore "src/OrcaFlow.Web/OrcaFlow.Web.csproj"

# Copy everything and publish
COPY . .
WORKDIR "/src/src/OrcaFlow.Web"
RUN dotnet publish "OrcaFlow.Web.csproj" -c Release -o /app/publish --no-restore

# ── Runtime Stage ─────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Security: run as non-root
RUN addgroup --system --gid 1001 appgroup && \
    adduser --system --uid 1001 --gid 1001 appuser

COPY --from=build /app/publish .
RUN mkdir -p /app/logs && chown -R appuser:appgroup /app

USER appuser
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "OrcaFlow.Web.dll"]
