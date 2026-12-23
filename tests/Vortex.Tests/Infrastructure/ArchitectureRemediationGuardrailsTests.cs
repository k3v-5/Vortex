using System;
using System.Linq;
using System.Reflection;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public sealed class ArchitectureRemediationGuardrailsTests
{
    [Fact]
    public void VortexDbContext_ShouldHaveZeroDuplicatePhysicalTableMappings()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Guardrails_{Guid.NewGuid():N}")
            .Options;

        using var db = new VortexDbContext(options);
        var duplicates = db.Model.GetEntityTypes()
            .Where(et => !et.IsOwned() && et.BaseType == null)
            .Select(et => (Schema: et.GetSchema() ?? "public", Table: et.GetTableName()))
            .Where(x => !string.IsNullOrWhiteSpace(x.Table))
            .GroupBy(x => (x.Schema, Table: x.Table!))
            .Where(g => g.Count() > 1)
            .Select(g => $"{g.Key.Schema}.{g.Key.Table} ({g.Count()})")
            .ToList();

        duplicates.Should().BeEmpty("cada entidad raíz debe mapear a una única tabla canónica");
    }

    [Fact]
    public void DomainAndInfrastructure_ShouldHaveZeroCompanySpecializedPolicyTypes()
    {
        var assemblies = new[] { typeof(StrictProfileAccountingPolicy).Assembly, typeof(AssignmentOrderService).Assembly };
        var offending = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t.Name.Contains("CompanySpecialized", StringComparison.Ordinal))
            .Select(t => t.FullName)
            .ToList();

        offending.Should().BeEmpty("el bloque S-1 erradicó la nomenclatura acoplada CompanySpecialized");
    }

    [Fact]
    public void OperationalServices_ShouldHaveZeroEnsureSeededAsyncMethods()
    {
        var infraAssembly = typeof(AssignmentOrderService).Assembly;
        var offending = infraAssembly
            .GetTypes()
            .Where(t => string.Equals(t.Namespace, "Vortex.Infrastructure.Services", StringComparison.Ordinal))
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Select(m => $"{t.Name}.{m.Name}"))
            .Where(name => name.EndsWith(".EnsureSeededAsync", StringComparison.Ordinal))
            .ToList();

        offending.Should().BeEmpty("el bloque S-2 movió todo auto-sembrado fuera de los servicios operativos");
    }

    [Theory]
    [InlineData("Fleet", "GpsPositions")]
    [InlineData("Treasury", "JournalEntries")]
    [InlineData("Workshop", "WorkOrders")]
    [InlineData("Payroll", "Employees")]
    public void SqlProcedureExecutor_BuildTableQuery_ShouldProjectExplicitColumnsWithoutSelectStar(string schema, string table)
    {
        var executor = new SqlProcedureExecutor(new DatabaseOptions
        {
            Provider = "PostgreSQL",
            ConnectionString = "Host=localhost;Database=vortex_db;Username=vortex_user;Password=test;"
        });

        var (sql, _) = executor.BuildTableQuery(schema, table, new { CompanyId = 1 });

        sql.Should().NotContain("SELECT *");
        sql.Should().Contain("\"Id\"");
    }
}
