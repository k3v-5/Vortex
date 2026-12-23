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
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0179ParityTests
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
    public async Task AbcNominaReciboPtuAndEditarPtu_CalculatesPoolAndCapManagesAbsenceTypesAndEditsLines()
    {
        using var db = CreateDb("D0179_PTU");
        db.Companies.Add(new Company(1, "Vortex Logistics S.A.", "Vortex", "VLO200101AAA"));
        db.DriverAbsenceTypeCatalogItems.Add(new DriverAbsenceTypeCatalogItem
        {
            CompanyId = 1, Code = "VAC", Name = "Vacaciones", DiscountMode = "CON_GOCE", PaidDayPercentage = 100, Status = "ACTIVO"
        });
        db.DriverAbsenceTypeCatalogItems.Add(new DriverAbsenceTypeCatalogItem
        {
            CompanyId = 2, Code = "FAL", Name = "Falta", DiscountMode = "SIN_GOCE", PaidDayPercentage = 0, Status = "ACTIVO"
        });
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        var missing = await svc.GetPtuInformationLegacyAsync(1, 300);
        missing.IsSuccess.Should().BeFalse();
        missing.ErrorCode.Should().Be("NOT_FOUND");

        var summary = await svc.UpsertPtuInformationLegacyAsync(new SavePayrollPtuPeriodSummaryLegacyRequest(
            300, 2025, 1_000_000m, 10m, 500_000m, 1_000m, "Reparto anual PTU", 1, "ptu.admin"));
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.MontoParticipacion.Should().Be(100_000m);
        summary.Value.FactorIngresos.Should().Be(0.1m);
        summary.Value.FactorDias.Should().Be(50m);

        var generated = await svc.GeneratePtuReceiptsLegacyAsync(new GeneratePayrollPtuReceiptsLegacyRequest(
            300, "NOM-PTU", new[]
            {
                new PayrollPtuWorkerInputRequest(
                    501, "Maria Lopez", "LOPM890101AA1", "11223344551", "PLANTA", "NOM-PTU",
                    1, 2, 1, 300m, 200_000m, 28_000m, 0m, 1_500m, 0m, 650m, 650m)
            }, 1, "ptu.admin"));
        generated.IsSuccess.Should().BeTrue();
        generated.Value.Should().ContainSingle(r =>
            r.ReceiptKind == "PTU" && r.TotalPercepciones == 28_000m && r.TotalDeducciones == 1_500m && r.Neto == 26_500m);

        int receiptId = generated.Value![0].Id;

        var absTypes = await svc.ListAbsenceTypesLegacyAsync(1);
        absTypes.IsSuccess.Should().BeTrue();
        absTypes.Value.Should().ContainSingle(a => a.Codigo == "VAC" && a.ConGoceSueldo);

        var header = await svc.GetReceiptEditorHeaderLegacyAsync(1, receiptId, "PTU");
        header.IsSuccess.Should().BeTrue();
        header.Value!.ReceiptKind.Should().Be("PTU");
        header.Value.VerObligacionesPatronales.Should().BeFalse();

        var opLines = await svc.ListReceiptConceptLinesLegacyAsync(1, receiptId, "OP");
        opLines.Value.Should().BeEmpty();

        var inc = await svc.SaveReceiptDayEntryLegacyAsync("INCIDENCIA", new SaveReceiptDayEntryLegacyRequest(
            1, receiptId, 501, 300, new DateTime(2026, 5, 10), "VAC", "Vacaciones PTU", 8, null, "ptu.admin"));
        inc.IsSuccess.Should().BeTrue();

        var hdrEntity = await db.PayrollReceiptLegacyHeaderRecords.FirstAsync(r => r.Id == receiptId);
        hdrEntity.IsAutorizado = true;
        await db.SaveChangesAsync();

        var blocked = await svc.GeneratePtuReceiptsLegacyAsync(new GeneratePayrollPtuReceiptsLegacyRequest(
            300, "NOM-PTU", new[]
            {
                new PayrollPtuWorkerInputRequest(
                    501, "Maria Lopez", "LOPM890101AA1", "11223344551", "PLANTA", "NOM-PTU",
                    1, 2, 1, 300m, 200_000m, 28_000m, 0m, 1_500m, 0m, 650m, 650m)
            }, 1, "ptu.admin"));
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("PERIOD_AUTHORIZED");
    }

    [Fact]
    public async Task AbcNominaReciboExtraordinario_RegeneratesWorkersAndAdjustsDrafts()
    {
        using var db = CreateDb("D0179_Extra");
        var svc = CreateService(db);

        var badPeriod = await svc.RegenerateExtraordinaryReceiptsLegacyAsync(new RegenerateExtraordinaryReceiptsLegacyRequest(
            0, null, null, 0m, 0m, 1, "extra.user"));
        badPeriod.IsSuccess.Should().BeFalse();
        badPeriod.ErrorCode.Should().Be("INVALID_PERIOD");

        var initial = await svc.RegenerateExtraordinaryReceiptsLegacyAsync(new RegenerateExtraordinaryReceiptsLegacyRequest(
            310, "EXT-01", new[]
            {
                new PayrollReceiptGenerationWorkerInput(601, "EXT-01", "Luis Perez", "PELL900505BB1", "55667788991",
                    new DateTime(2022, 4, 1), "PLANTA", "DIURNA", 2, 1, 1, 1, 500m, 500m, 7, 7, 5000m, 500m, 0m)
            }, 0m, 0m, 1, "extra.user"));
        initial.IsSuccess.Should().BeTrue();
        initial.Value.Should().ContainSingle(r => r.ReceiptKind == "EXTRAORDINARIO" && r.Neto == 4500m);

        var adjusted = await svc.RegenerateExtraordinaryReceiptsLegacyAsync(new RegenerateExtraordinaryReceiptsLegacyRequest(
            310, "EXT-01", null, 750m, 100m, 1, "extra.user"));
        adjusted.IsSuccess.Should().BeTrue();
        adjusted.Value.Should().ContainSingle(r =>
            r.TotalPercepciones == 5750m && r.TotalDeducciones == 600m && r.Neto == 5150m);
    }

    [Fact]
    public async Task AbcNominaReciboOpeBitacora_ListsBasesIntegratesLogbooksAndSupportsBonosDiaLayout()
    {
        using var db = CreateDb("D0179_OpeBitacora");
        db.OperatingBases.Add(new OperatingBase { CompanyId = 1, Code = "MTY", Name = "Base Monterrey", Status = "ACTIVO", Order = 1 });
        db.OperatingBases.Add(new OperatingBase { CompanyId = 1, Code = "OLD", Name = "Base Inactiva", Status = "INACTIVO", Order = 2 });
        db.OperatingBases.Add(new OperatingBase { CompanyId = 2, Code = "GDL", Name = "Base Guadalajara", Status = "ACTIVO", Order = 1 });
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        var bases = await svc.ListOperatingBasesLegacyAsync(1);
        bases.IsSuccess.Should().BeTrue();
        bases.Value.Should().ContainSingle(b => b.Code == "MTY");

        var saved = await svc.SaveOperativeLogbookSourceLegacyAsync(new SavePayrollOperativeLogbookSourceRequest(
            320, "BIT-01", 701, "Pedro Ruiz", "RUIP850303CC1", "12345678901", "OPERADOR", 4, 3, bases.Value![0].Id,
            "LOG-1001", 5, 1420m, 2500m, 1800m, 700m, 400m, 1, "ops.user"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.IsIntegrated.Should().BeFalse();

        var integrated = await svc.IntegrateOperativeLogbooksLegacyAsync(new IntegrateOperativePayrollLegacyRequest(
            320, "BIT-01", 1, "ops.user"));
        integrated.IsSuccess.Should().BeTrue();
        integrated.Value!.StatusCode.Should().Be(1);
        integrated.Value.FatalError.Should().BeFalse();
        integrated.Value.Receipts.Should().ContainSingle(r =>
            r.ReceiptKind == "OPE_BITACORA" && r.TotalPercepciones == 5000m && r.TotalDeducciones == 400m && r.Neto == 4600m);

        var afterSources = await svc.ListOperativeLogbookSourcesLegacyAsync(1, 320, "BIT-01");
        afterSources.Value.Should().ContainSingle(s => s.Id == saved.Value.Id && s.IsIntegrated);

        var bonosUpload = await svc.UploadAdminPeriodLayoutLegacyAsync("bonosdia", new UploadAdminPeriodLayoutLegacyRequest(
            1, 320, new DateTime(2026, 3, 1), new DateTime(2026, 3, 7), "bonos.xlsx", "ops.user",
            new[]
            {
                new PayrollPeriodLayoutRowInput("Pedro Ruiz", 1, "BONO", "BONOS_DIA", 150m, "D1"),
                new PayrollPeriodLayoutRowInput("Pedro Ruiz", 1, "BONO", "BONOS_DIA", 150m, "D2")
            }));
        bonosUpload.IsSuccess.Should().BeTrue();
        bonosUpload.Value!.Message.Should().Be("Se registraron 2 Bonos");
    }

    [Fact]
    public async Task AbcNominaReciboOpeLiq_SavesLiquidationsAndIntegratesReceiptsWithCompanyIsolation()
    {
        using var db = CreateDb("D0179_OpeLiq");
        var svc = CreateService(db);

        var empty = await svc.IntegrateOperativeLiquidationsLegacyAsync(new IntegrateOperativePayrollLegacyRequest(
            330, "LIQ-01", 1, "liq.user"));
        empty.IsSuccess.Should().BeTrue();
        empty.Value!.StatusCode.Should().Be(-1);

        var saved = await svc.SaveOperativeLiquidationSourceLegacyAsync(new SavePayrollOperativeLiquidationSourceRequest(
            330, "LIQ-01", 801, "Jorge Mendez", "MENJ870707DD1", "22334455661", "OPERADOR", 5, 4, 2,
            "LIQ-9001", 28000m, 4200m, 800m, 1000m, 300m, 1, "liq.user"));
        saved.IsSuccess.Should().BeTrue();

        var integrated = await svc.IntegrateOperativeLiquidationsLegacyAsync(new IntegrateOperativePayrollLegacyRequest(
            330, "LIQ-01", 1, "liq.user"));
        integrated.IsSuccess.Should().BeTrue();
        integrated.Value!.StatusCode.Should().Be(1);
        integrated.Value.GeneratedCount.Should().Be(1);
        integrated.Value.Receipts.Should().ContainSingle(r =>
            r.ReceiptKind == "OPE_LIQ" && r.TotalPercepciones == 5000m && r.TotalDeducciones == 1300m && r.Neto == 3700m);

        var company2 = await svc.ListOperativeLiquidationSourcesLegacyAsync(2, 330, "LIQ-01");
        company2.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcNominaReciboPensionAlimenticia_EnforcesAuthorizedPeriodCalculatesRetentionsAndValidatesTenant()
    {
        using var db = CreateDb("D0179_Pension");
        var period = new PayrollCompanyPeriodLegacyRecord
        {
            Id = 340, CompanyId = 1, IdNominaTipoPeriodo = 1, TipoPeriodoNombre = "Semanal",
            Ejercicio = 2026, Mes = 4, Periodo = "2026-S14",
            FechaInicio = new DateTime(2026, 4, 1), FechaFin = new DateTime(2026, 4, 7), FechaPago = new DateTime(2026, 4, 8),
            HasAuthorizedOrPaidReceipts = false
        };
        db.PayrollCompanyPeriodLegacyRecords.Add(period);
        db.EmployeeCourtOrderedAlimonyRecords.Add(new EmployeeCourtOrderedAlimonyRecord
        {
            CompanyId = 1, EmployeeId = 902, EmployeeNumber = "EMP-902", EmployeeFullName = "Raul Soto",
            CourtOrderNumber = "EXP-123/2026", FixedDiscountAmount = 2250m, ApplyToOrdinaries = true, Status = "ACTIVO"
        });
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        var blocked = await svc.GenerateAlimonyReceiptsLegacyAsync(new GenerateAlimonyReceiptsLegacyRequest(
            340, "PEN-01", new[]
            {
                new PayrollAlimonyWorkerInputRequest(901, "Roberto Diaz", "DIAR860101EE1", "33445566771", "PLANTA", "PEN-01",
                    1, 1, 1, 10_000m, 30m, 0m, 400m, 400m)
            }, 1, "pension.user"));
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("PERIOD_NOT_AUTHORIZED");
        blocked.Error.Should().Be("No se pueden generar los recibos ya que el periodo no está autorizados, favor de autorizarlos para proceder");

        period.HasAuthorizedOrPaidReceipts = true;
        await db.SaveChangesAsync();

        var generatedPct = await svc.GenerateAlimonyReceiptsLegacyAsync(new GenerateAlimonyReceiptsLegacyRequest(
            340, "PEN-01", new[]
            {
                new PayrollAlimonyWorkerInputRequest(901, "Roberto Diaz", "DIAR860101EE1", "33445566771", "PLANTA", "PEN-01",
                    1, 1, 1, 10_000m, 30m, 0m, 400m, 400m)
            }, 1, "pension.user"));
        generatedPct.IsSuccess.Should().BeTrue();
        generatedPct.Value.Should().ContainSingle(r =>
            r.ReceiptKind == "PENSION_ALIMENTICIA" && r.TotalPercepciones == 10_000m && r.TotalDeducciones == 3_000m && r.Neto == 7_000m);

        var generatedDb = await svc.GenerateAlimonyReceiptsLegacyAsync(new GenerateAlimonyReceiptsLegacyRequest(
            340, "PEN-02", null, 1, "pension.user"));
        generatedDb.IsSuccess.Should().BeTrue();
        generatedDb.Value.Should().ContainSingle(r => r.IdTrabajador == 902 && r.TotalDeducciones == 2250m);

        var invalidTenant = await svc.GetPtuInformationLegacyAsync(0, 340);
        invalidTenant.IsSuccess.Should().BeFalse();
        invalidTenant.ErrorCode.Should().Be("INVALID_COMPANY");
    }
}