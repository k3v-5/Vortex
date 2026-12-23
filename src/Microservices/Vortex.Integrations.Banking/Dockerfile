FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/Microservices/Vortex.Integrations.Banking/Vortex.Integrations.Banking.csproj ./
RUN dotnet restore Vortex.Integrations.Banking.csproj
COPY src/Microservices/Vortex.Integrations.Banking/ ./
RUN dotnet publish Vortex.Integrations.Banking.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
USER app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_EnableDiagnostics=0
ENTRYPOINT ["dotnet", "Vortex.Integrations.Banking.dll"]
