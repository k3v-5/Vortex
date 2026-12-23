# ==============================================================================
# Vortex ERP - Backend API Dockerfile (.NET 8 Multi-Stage)
# ==============================================================================

# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for optimal Docker layer caching
COPY Vortex.sln ./
COPY src/Vortex.Common/Vortex.Common.csproj src/Vortex.Common/
COPY src/Vortex.Domain/Vortex.Domain.csproj src/Vortex.Domain/
COPY src/Vortex.Application/Vortex.Application.csproj src/Vortex.Application/
COPY src/Vortex.PacEmulator/Vortex.PacEmulator.csproj src/Vortex.PacEmulator/
COPY src/Vortex.Infrastructure/Vortex.Infrastructure.csproj src/Vortex.Infrastructure/
COPY src/Vortex.Api/Vortex.Api.csproj src/Vortex.Api/

# Restore NuGet dependencies
RUN dotnet restore src/Vortex.Api/Vortex.Api.csproj

# Copy source code and scripts
COPY src/ src/
COPY scripts/ scripts/

# Build and Publish in Release mode (-m:1 memory constraint)
WORKDIR /src/src/Vortex.Api
RUN dotnet publish Vortex.Api.csproj \
    -c Release \
    -o /app/publish \
    -m:1 \
    --no-restore

# Stage 2: Production Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Non-root app user for Zero-Trust compliance
USER app

# Copy published application, SQL migrations, SP mapping catalog and migration catalog
COPY --from=build /app/publish .
COPY --from=build /src/scripts/sql/ ./scripts/sql/
COPY --from=build /src/scripts/migration_catalog.json ./scripts/
COPY --from=build /src/src/Vortex.Infrastructure/Data/SpCatalog/sp_mappings.json ./SpCatalog/sp_mappings.json

# Port and environment defaults
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_EnableDiagnostics=0

ENTRYPOINT ["dotnet", "Vortex.Api.dll"]
