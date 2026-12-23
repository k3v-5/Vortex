using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Infrastructure;

/// <summary>
/// Red de seguridad objetiva para refactorizaciones y descomposición modular (F0-3):
/// 1. Garantiza que la lista de endpoints registrados no cambie al dividir Program.cs.
/// 2. Garantiza que el esquema DDL generado por EF Core no cambie al dividir VortexDbContext.cs.
/// </summary>
[Collection("ApiIntegrationTests")]
public sealed class ArchitectureSnapshotsTests
{
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly string SnapshotsDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Snapshots");

    public ArchitectureSnapshotsTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void RoutesSnapshot_MustMatchRegisteredEndpointsExactly()
    {
        var endpointSources = _factory.Services.GetServices<EndpointDataSource>();
        var endpoints = endpointSources
            .SelectMany(s => s.Endpoints)
            .OfType<RouteEndpoint>()
            .ToList();

        endpoints.Should().NotBeEmpty("la API de Vortex debe registrar endpoints de negocio");

        var routeSignatures = endpoints.Select(e =>
        {
            var rawPattern = "/" + (e.RoutePattern.RawText ?? string.Empty).TrimStart('/');
            var httpMethodMetadata = e.Metadata.GetMetadata<IHttpMethodMetadata>();
            var methods = httpMethodMetadata?.HttpMethods != null && httpMethodMetadata.HttpMethods.Count > 0
                ? string.Join(",", httpMethodMetadata.HttpMethods.OrderBy(m => m))
                : "ANY";

            var isAnon = e.Metadata.GetMetadata<IAllowAnonymous>() != null ? "ANON" : "AUTH";
            return $"{methods,-7} {rawPattern} [{isAnon}]";
        })
        .Distinct()
        .OrderBy(s => s)
        .ToList();

        var snapshotFile = Path.Combine(SnapshotsDir, "routes.snapshot.txt");
        var resolvedDir = Path.GetDirectoryName(snapshotFile)!;
        if (!Directory.Exists(resolvedDir))
        {
            Directory.CreateDirectory(resolvedDir);
        }

        // Si el archivo no existe (primera ejecución) o se solicitó actualización explícita, generarlo
        if (!File.Exists(snapshotFile) || Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "true")
        {
            File.WriteAllLines(snapshotFile, routeSignatures);
        }

        var expectedSignatures = File.ReadAllLines(snapshotFile)
            .Where(l => !string.IsNullOrWhiteSpace(l) && !l.StartsWith("#"))
            .ToList();


        routeSignatures.Should().BeEquivalentTo(expectedSignatures, options => options.WithStrictOrdering(),
            "la descomposición modular de Program.cs no debe alterar, omitir ni agregar endpoints de forma silenciosa");
    }

    [Fact]
    public void EfSchemaSnapshot_MustMatchDatabaseModelDdlExactly()
    {
        var optionsBuilder = new DbContextOptionsBuilder<VortexDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Database=vortex_dummy", npgsql =>
        {
            npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "master");
        });
        using var dbContext = new VortexDbContext(optionsBuilder.Options);

        var ddlScript = dbContext.Database.GenerateCreateScript();
        ddlScript.Should().NotBeNullOrWhiteSpace("el modelo EF Core debe generar DDL válido");

        var snapshotFile = Path.Combine(SnapshotsDir, "ef_schema.snapshot.sql");
        var resolvedDir = Path.GetDirectoryName(snapshotFile)!;
        if (!Directory.Exists(resolvedDir))
        {
            Directory.CreateDirectory(resolvedDir);
        }

        // Si el archivo no existe (primera ejecución) o se solicitó actualización explícita, generarlo
        if (!File.Exists(snapshotFile) || Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "true")
        {
            File.WriteAllText(snapshotFile, ddlScript);
        }

        var expectedDdl = File.ReadAllText(snapshotFile);
        ddlScript.Should().Be(expectedDdl,
            "la descomposición modular de VortexDbContext.cs y OnModelCreating no debe alterar tablas, columnas, FKs ni índices");
    }
}
