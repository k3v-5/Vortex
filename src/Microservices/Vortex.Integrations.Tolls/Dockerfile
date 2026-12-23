FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/Microservices/Vortex.Integrations.Tolls/Vortex.Integrations.Tolls.csproj ./
RUN dotnet restore Vortex.Integrations.Tolls.csproj
COPY src/Microservices/Vortex.Integrations.Tolls/ ./
RUN dotnet publish Vortex.Integrations.Tolls.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
USER app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_EnableDiagnostics=0
ENTRYPOINT ["dotnet", "Vortex.Integrations.Tolls.dll"]
