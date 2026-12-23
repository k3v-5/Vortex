using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0180ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static PayrollCompensationService CreateService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<PayrollCompensationService>.Instance);

    [Fact]
    public async Task AbcNominaReciboUSA_GeneratesUsaReceiptsAndFiltersByPeriodAndCriteria()
    {
        using var db = CreateDb("D0180_USA");
        db.Companies.Add(new Company(1, "Vortex USA Logistics", "VortexUSA", "VUS200101AA1"));
        db.Companies.Add(new Company(2, "Vortex MX Logistics", "VortexMX", "VMX200101AA2"));
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Missing FechaFin and period id
        var invalid = await svc.GenerateUsaReceiptsLegacyAsync(new GenerateUsaReceiptsLegacyRequest(
            null, "USA-01", Array.Empty<PayrollReceiptGenerationWorkerInput>(), 0, 1, "test.user"));
        invalid.IsSuccess.Should().BeFalse();
        invalid.ErrorCode.Should().Be("INVALID_PERIOD");

        // Generate USA receipts with auto-created period
        var workers = new[]
        {
            new PayrollReceiptGenerationWorkerInput(101, "USA-W20", "JOHN DOE", "DOE101010AAA", "11223344551",
                new DateTime(2023, 1, 1), "PLANTA", "DIURNA", 1, 10, 1, 1, 500m, 500m, 7, 7, 1000m, 100m, 0m)
        };
        var genResult = await svc.GenerateUsaReceiptsLegacyAsync(new GenerateUsaReceiptsLegacyRequest(
            new DateTime(2026, 5, 15), "USA-W20", workers, 0, 1, "usa.admin"));
        genResult.IsSuccess.Should().BeTrue();
        genResult.Value.Should().HaveCount(1);
        genResult.Value![0].Trabajador.Should().Be("JOHN DOE");

        // Filter USA receipts by date and criteria
        var listResult = await svc.ListUsaReceiptsLegacyAsync(1, new DateTime(2026, 5, 15), "USA-W20", "JOHN DOE", "DOE101010AAA", 10);
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value.Should().HaveCount(1);

        // Multi-tenant check
        var foreignList = await svc.ListUsaReceiptsLegacyAsync(2, new DateTime(2026, 5, 15));
        foreignList.IsSuccess.Should().BeTrue();
        foreignList.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcNominaSalarioMinimo_ManagesZoneA_B_C_AndEnforcesValidation()
    {
        using var db = CreateDb("D0180_MIN_WAGE");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Validation: ZonaA <= 0
        var invalid = await svc.SaveMinimumWageZoneLegacyAsync(new SavePayrollMinimumWageZoneLegacyRequest(
            0, new DateTime(2026, 1, 1), 0m, 248.93m, 374.89m, 1, "admin"));
        invalid.IsSuccess.Should().BeFalse();
        invalid.ErrorCode.Should().Be("INVALID_MIN_WAGE");

        // Insert
        var saved = await svc.SaveMinimumWageZoneLegacyAsync(new SavePayrollMinimumWageZoneLegacyRequest(
            0, new DateTime(2026, 1, 1), 248.93m, 248.93m, 374.89m, 1, "admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se ha guardado el registro.");
        saved.Value.ZonaA.Should().Be(248.93m);

        // List
        var list = await svc.ListMinimumWageZonesLegacyAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        // Get by Id
        var getRes = await svc.GetMinimumWageZoneByIdLegacyAsync(1, saved.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.ZonaC.Should().Be(374.89m);

        // Delete
        var delRes = await svc.DeleteMinimumWageZoneLegacyAsync(1, saved.Value.Id, "admin");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se ha eliminado el registro.");

        var afterDel = await svc.ListMinimumWageZonesLegacyAsync(1);
        afterDel.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcNominaSBCIMSSCANACAR_ManagesFactorsAndResolvesActiveUma()
    {
        using var db = CreateDb("D0180_CANACAR");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        db.StatutoryReferenceValues.Add(new StatutoryReferenceValue
        {
            CompanyId = 1, ReferenceTypeCode = "UMA", FiscalYear = 2026, DailyAmount = 108.57m, IsActive = true
        });
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Invalid input
        var invalid = await svc.SaveCanacarImssFactorLegacyAsync(new SavePayrollCanacarImssFactorLegacyRequest(
            0, "", 0m, 0m, DateTime.UtcNow, true, 1, "admin"));
        invalid.IsSuccess.Should().BeFalse();
        invalid.ErrorCode.Should().Be("INVALID_CANACAR");

        // Save factor - should resolve UMA and compute SbcCalculado = 4.5 * 108.57 = 488.57m
        var saved = await svc.SaveCanacarImssFactorLegacyAsync(new SavePayrollCanacarImssFactorLegacyRequest(
            0, "FORANEO", 4.5m, 0m, new DateTime(2026, 1, 1), true, 1, "admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Uma.Should().Be(108.57m);
        saved.Value.SbcCalculado.Should().Be(488.57m);

        var list = await svc.ListCanacarImssFactorsLegacyAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
        list.Value![0].CategoriaConductor.Should().Be("FORANEO");
    }

    [Fact]
    public async Task AbcNominaTablaAntiguedad_EnforcesStartDateAndCalculatesIntegrationFactor()
    {
        using var db = CreateDb("D0180_SENIORITY");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Missing FechaInicio
        var invalid = await svc.SaveSeniorityTableRowLegacyAsync(new SavePayrollSeniorityTableRowLegacyRequest(
            0, 1, 12, 25m, 15, null, null, 1, "admin"));
        invalid.IsSuccess.Should().BeFalse();
        invalid.ErrorCode.Should().Be("INVALID_START_DATE");
        invalid.Error.Should().Be("No se pudo guardar el registro, Favor de colocar la fecha de inicio del Registro");

        // Valid save: 1 + (15 + 12 * 0.25) / 365 = 1 + 18 / 365 = 1.049315
        var saved = await svc.SaveSeniorityTableRowLegacyAsync(new SavePayrollSeniorityTableRowLegacyRequest(
            0, 1, 12, 25m, 15, new DateTime(2026, 1, 1), null, 1, "admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.IntegrationFactor.Should().Be(1.049315m);
        saved.Value.Message.Should().Be("Se ha guardado el registro.");

        // List & Select
        var list = await svc.ListSeniorityTableLegacyAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        var getRes = await svc.GetSeniorityTableRowByIdLegacyAsync(1, saved.Value.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.DiasVacaciones.Should().Be(12);

        // Delete
        var delRes = await svc.DeleteSeniorityTableRowLegacyAsync(1, saved.Value.Id, "admin");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se ha eliminado el registro.");
    }

    [Fact]
    public async Task AbcNominaTablaImssPatronAndTrabajador_EnforcesRoleSeparationAndAudit()
    {
        using var db = CreateDb("D0180_IMSS_TABLES");
        db.Companies.Add(new Company(1, "Vortex Logistics", "Vortex", "VLO200101AAA"));
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        // Invalid role
        var invalid = await svc.SaveImssFeeScheduleLegacyAsync("UNKNOWN", new SavePayrollImssFeeScheduleLegacyRequest(
            0, new DateTime(2026, 1, 1), 1m, 1m, 1m, 1m, 1m, 1m, 1m, 1m, 1, "admin"));
        invalid.IsSuccess.Should().BeFalse();
        invalid.ErrorCode.Should().Be("INVALID_IMSS_SCHEDULE");

        // Save Patron
        var patronRes = await svc.SaveImssFeeScheduleLegacyAsync("patron", new SavePayrollImssFeeScheduleLegacyRequest(
            0, new DateTime(2026, 1, 1), 1.05m, 20.40m, 1.10m, 0.70m, 1.75m, 3.15m, 1.00m, 2.00m, 1, "admin"));
        patronRes.IsSuccess.Should().BeTrue();
        patronRes.Value!.ContributorRole.Should().Be("PATRON");
        patronRes.Value.Message.Should().Be("Se ha guardado el registro.");

        // Save Trabajador
        var trabajadorRes = await svc.SaveImssFeeScheduleLegacyAsync("trabajador", new SavePayrollImssFeeScheduleLegacyRequest(
            0, new DateTime(2026, 1, 1), 0.375m, 0m, 0.40m, 0.25m, 0.625m, 1.125m, 0m, 0m, 1, "admin"));
        trabajadorRes.IsSuccess.Should().BeTrue();
        trabajadorRes.Value!.ContributorRole.Should().Be("TRABAJADOR");

        // Verify separation in lists
        var patronList = await svc.ListImssFeeSchedulesLegacyAsync(1, "patron");
        patronList.IsSuccess.Should().BeTrue();
        patronList.Value.Should().HaveCount(1);
        patronList.Value![0].ContributorRole.Should().Be("PATRON");

        var trabajadorList = await svc.ListImssFeeSchedulesLegacyAsync(1, "trabajador");
        trabajadorList.IsSuccess.Should().BeTrue();
        trabajadorList.Value.Should().HaveCount(1);
        trabajadorList.Value![0].ContributorRole.Should().Be("TRABAJADOR");

        // Delete Patron
        var del = await svc.DeleteImssFeeScheduleLegacyAsync(1, "patron", patronRes.Value.Id, "admin");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("Se ha eliminado el registro.");

        var patronAfter = await svc.ListImssFeeSchedulesLegacyAsync(1, "patron");
        patronAfter.Value.Should().BeEmpty();
    }
}
