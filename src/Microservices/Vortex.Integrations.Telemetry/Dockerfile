FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/Microservices/Vortex.Integrations.Telemetry/Vortex.Integrations.Telemetry.csproj ./
RUN dotnet restore Vortex.Integrations.Telemetry.csproj
COPY src/Microservices/Vortex.Integrations.Telemetry/ ./
RUN dotnet publish Vortex.Integrations.Telemetry.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
USER app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_EnableDiagnostics=0
ENTRYPOINT ["dotnet", "Vortex.Integrations.Telemetry.dll"]
