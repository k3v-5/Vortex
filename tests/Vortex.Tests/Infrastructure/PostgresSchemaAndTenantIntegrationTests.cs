using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Npgsql;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.Validators;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Application.Features.SystemAdministration.Validators;
using Vortex.Application.Features.Workshop.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public sealed class PostgresWave1DatabaseFixture : IAsyncLifetime
{
    public string AdminConnectionString { get; }
    public string TestDatabaseName { get; }
    public string TestConnectionString { get; }
    public bool PostgresAvailable { get; private set; }

    public PostgresWave1DatabaseFixture()
    {
        var configured = Environment.GetEnvironmentVariable("VORTEX_TEST_PG_CONNECTION")
            ?? "Host=127.0.0.1;Port=5432;Database=vortex_db;Username=vortex_user;";

        var builder = new NpgsqlConnectionStringBuilder(configured);
        TestDatabaseName = $"vortex_it_{Guid.NewGuid():N}"[..24];
        AdminConnectionString = new NpgsqlConnectionStringBuilder(configured) { Database = "postgres" }.ConnectionString;
        builder.Database = TestDatabaseName;
        TestConnectionString = builder.ConnectionString;
    }

    public async Task InitializeAsync()
    {
        try
        {
            await using var conn = new NpgsqlConnection(AdminConnectionString);
            await conn.OpenAsync();
            await using var createCmd = new NpgsqlCommand($"CREATE DATABASE \"{TestDatabaseName}\"", conn);
            await createCmd.ExecuteNonQueryAsync();
            PostgresAvailable = true;

            await using var db = CreateDbContext(1);
            await db.Database.EnsureCreatedAsync();

            var viewsSqlPath = Path.Combine(LocateRepoRoot(), "scripts", "sql", "007_operational_browser_views.sql");
            if (File.Exists(viewsSqlPath))
            {
                var viewsSql = await File.ReadAllTextAsync(viewsSqlPath);
                await using var testConn = new NpgsqlConnection(TestConnectionString);
                await testConn.OpenAsync();
                await using var viewsCmd = new NpgsqlCommand(viewsSql, testConn);
                await viewsCmd.ExecuteNonQueryAsync();
            }
        }
        catch (Exception ex) when (ex is NpgsqlException or System.Net.Sockets.SocketException or TimeoutException)
        {
            PostgresAvailable = false;
        }
    }

    public async Task DisposeAsync()
    {
        if (!PostgresAvailable) return;

        NpgsqlConnection.ClearAllPools();
        await using var conn = new NpgsqlConnection(AdminConnectionString);
        await conn.OpenAsync();
        await using var termCmd = new NpgsqlCommand(
            $"SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = '{TestDatabaseName}' AND pid <> pg_backend_pid();", conn);
        await termCmd.ExecuteNonQueryAsync();
        await using var dropCmd = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{TestDatabaseName}\"", conn);
        await dropCmd.ExecuteNonQueryAsync();
    }

    public VortexDbContext CreateDbContext(int companyId, string user = "IT_TEST")
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns(user);

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseNpgsql(TestConnectionString)
            .Options;

        return new VortexDbContext(options, tenantMock.Object);
    }

    private static string LocateRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Vortex.sln")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("No se encontró Vortex.sln");
    }
}

/// <summary>
/// Pruebas de integración reales contra PostgreSQL 17 (shared fixture ephemeral database).
/// </summary>
public sealed class PostgresSchemaAndTenantIntegrationTests : IClassFixture<PostgresWave1DatabaseFixture>
{
    private readonly PostgresWave1DatabaseFixture _fixture;

    private static readonly string[] RetiredLookupTables =
    [
        "TripTrackingLookupItems", "YardDockLookupItems", "PodControlLookupItems",
        "DistributionLookupItems", "AssetTrackingLookupItems", "OperationalCashLookupItems",
        "RoutePlanningLookupItems", "IntermodalLookupItems", "TelecomLookupItems",
        "FleetTeamLookupItems", "SavingsLookupItems", "ProcurementLookupItems",
        "TripLogisticsLookupItems", "ImssLookupItems", "ExpenseVoucherLookupItems",
        "BillingLookupItems", "PayrollRunLookupItems", "TreasuryLookupItems"
    ];

    private static readonly string[] SampleRenamedPascalTables =
    [
        "TireModelCatalogs",
        "ForeignTrailerExtendedMovements"
    ];

    public PostgresSchemaAndTenantIntegrationTests(PostgresWave1DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Schema_ShouldHaveZeroLegacyPrefixes_RenamedTables_AndRetiredLookupTablesAbsent()
    {
        if (!_fixture.PostgresAvailable) return;

        await using var conn = new NpgsqlConnection(_fixture.TestConnectionString);
        await conn.OpenAsync();

        var tables = new List<(string Schema, string Name)>();
        await using (var cmd = new NpgsqlCommand(
            "SELECT table_schema, table_name FROM information_schema.tables WHERE table_type = 'BASE TABLE' AND table_schema NOT IN ('pg_catalog','information_schema')", conn))
        await using (var reader = await cmd.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
                tables.Add((reader.GetString(0), reader.GetString(1)));
        }

        tables.Count.Should().BeGreaterThanOrEqualTo(2200);
        tables.Where(t => t.Name.StartsWith("e_", StringComparison.OrdinalIgnoreCase)).Should().BeEmpty();

        var tableNames = tables.Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var renamed in SampleRenamedPascalTables)
            tableNames.Should().Contain(renamed, $"la tabla renombrada {renamed} debe existir en PG17");

        foreach (var retired in RetiredLookupTables)
            tableNames.Should().NotContain(retired, $"la tabla muerta {retired} debió retirarse en Ola 1");
    }

    [Fact]
    public async Task AreaTrabajo_QueryFilter_ShouldIsolateByIdEmpresaInPostgres()
    {
        if (!_fixture.PostgresAvailable) return;

        await using (var seed = _fixture.CreateDbContext(0))
        {
            seed.Set<AreaTrabajo>().AddRange(
                new AreaTrabajo(0, "Ops Co1", "Desc 1", 1, "ACTIVO", false, 1, "IT"),
                new AreaTrabajo(0, "Ops Co2", "Desc 2", 1, "ACTIVO", false, 2, "IT"));
            await seed.SaveChangesAsync();
        }

        await using var tenant1 = _fixture.CreateDbContext(1);
        var rows = await tenant1.Set<AreaTrabajo>().AsNoTracking().ToListAsync();
        rows.Should().Contain(r => r.Nombre == "Ops Co1" && r.IdEmpresa == 1);
        rows.Should().OnlyContain(r => r.IdEmpresa == 1);
    }

    [Fact]
    public async Task DynamicBrowserService_ShouldEnforceTenantIsolation_AgainstPostgres()
    {
        if (!_fixture.PostgresAvailable) return;

        await using (var seed = _fixture.CreateDbContext(0))
        {
            if (!await seed.Companies.AnyAsync(c => c.Id == 1))
                seed.Companies.Add(new Company(1, "Vortex Norte SA", "Vortex Norte", "VNO010101AA1", "VN01"));
            if (!await seed.Companies.AnyAsync(c => c.Id == 2))
                seed.Companies.Add(new Company(2, "Vortex Sur SA", "Vortex Sur", "VSU010101BB2", "VS02"));
            seed.TenantBusinessRules.AddRange(
                new TenantBusinessRule(1, "IT.Rule.A", "VALUE_CO1", true, "IT"),
                new TenantBusinessRule(2, "IT.Rule.B", "VALUE_CO2", true, "IT"));
            await seed.SaveChangesAsync();
        }

        var executor = new SqlProcedureExecutor(new DatabaseOptions
        {
            Provider = "PostgreSQL",
            ConnectionString = _fixture.TestConnectionString
        });
        var browserSvc = new DynamicBrowserService(executor);

        var res = await browserSvc.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "Master.TenantBusinessRuleBrowser",
            CompanyId = 1,
            PageIndex = 1,
            PageSize = 20,
            Filters = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
            {
                ["CompanyId"] = "2",
                ["idEmpresa"] = "2"
            }
        });

        res.IsSuccess.Should().BeTrue(res.Error);
        res.Value.Items.Should().NotBeEmpty();
        res.Value.Items.Should().OnlyContain(r => Convert.ToInt32(r["CompanyId"]) == 1);
    }

    [Fact]
    public async Task WorkOrderService_ShouldRejectOdometerRegression_InPostgres()
    {
        if (!_fixture.PostgresAvailable) return;

        var services = new ServiceCollection();
        services.AddTransient<DefaultWorkshopApprovalPolicy>();
        services.AddTransient<StrictProfileWorkshopApprovalPolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var policyProvider = new TenantPolicyProvider(sp);

        await using var db = _fixture.CreateDbContext(1);
        var svc = new WorkOrderService(db, policyProvider, NullLogger<WorkOrderService>.Instance);

        var first = await svc.CreateAsync(new CreateWorkOrderRequest
        {
            CompanyId = 1, Folio = "OT-PG-01", OrderType = "PREVENTIVO",
            UnitId = 901, UnitEconomicNumber = "T-901", WorkshopId = 1, WorkshopName = "Taller Norte", Mileage = 150000
        }, "IT_USER");
        first.IsSuccess.Should().BeTrue(first.Error);

        var regressed = await svc.CreateAsync(new CreateWorkOrderRequest
        {
            CompanyId = 1, Folio = "OT-PG-02", OrderType = "CORRECTIVO",
            UnitId = 901, UnitEconomicNumber = "T-901", WorkshopId = 1, WorkshopName = "Taller Norte", Mileage = 140000
        }, "IT_USER");
        regressed.IsFailure.Should().BeTrue();
        regressed.ErrorCode.Should().Be("WO_ODOMETER_CHECK");
    }

    [Fact]
    public void Wave1NewValidators_ShouldRejectInvalidInputs()
    {
        new RecordRfidScanValidator().Validate(new RecordRfidScanDto(0, "", -200m, null)).IsValid.Should().BeFalse();
        new RecordRfidScanValidator().Validate(new RecordRfidScanDto(1, "Caseta Norte", -65m, "T-10")).IsValid.Should().BeTrue();

        new SaveTireEntryConditionLegacyValidator().Validate(new SaveTireEntryConditionLegacyDto(-1, "", null)).IsValid.Should().BeFalse();
        new SaveTireEntryConditionLegacyValidator().Validate(new SaveTireEntryConditionLegacyDto(0, "BUENA", "admin")).IsValid.Should().BeTrue();

        new UnlockAccountRequestValidator().Validate(new UnlockAccountRequest(0, 0, "")).IsValid.Should().BeFalse();
        new UnlockAccountRequestValidator().Validate(new UnlockAccountRequest(5, 1, "Ticket #102")).IsValid.Should().BeTrue();

        new CreateTechnicalDocumentationCommandValidator()
            .Validate(new CreateTechnicalDocumentationCommand(0, 0, "", "", "", "", "", "", "")).IsValid.Should().BeFalse();
        new RecordPageVisitCommandValidator()
            .Validate(new RecordPageVisitCommand(1, "", "", "", "", "", -5)).IsValid.Should().BeFalse();
        new UpdateConfigurationParameterCommandValidator()
            .Validate(new UpdateConfigurationParameterCommand(1, "", "val")).IsValid.Should().BeFalse();
        new CreateStatusColorCommandValidator()
            .Validate(new CreateStatusColorCommand(1, "CAT", "ACT", "Activo", "not-hex", "#FFFFFF", "ok", 1)).IsValid.Should().BeFalse();
        new CreateStatusColorCommandValidator()
            .Validate(new CreateStatusColorCommand(1, "CAT", "ACT", "Activo", "#0F766E", "#FFFFFF", "ok", 1)).IsValid.Should().BeTrue();
    }
}
