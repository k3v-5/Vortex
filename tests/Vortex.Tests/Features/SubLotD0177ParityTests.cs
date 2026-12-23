using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.PayrollExecution.DTOs;
using Vortex.Application.Features.PayrollExecution.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0177ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static PayrollCompensationService CreateCompensationService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<PayrollCompensationService>.Instance);

    private static PayrollService CreatePayrollService(VortexDbContext db, int companyId)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId);
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IPayrollEnginePolicy>(It.IsAny<int>()))
            .Returns(new DefaultPayrollEnginePolicy());
        return new PayrollService(
            db, pp.Object, tc,
            new CreatePayrollEnginePeriodRequestValidator(),
            new AuthorizePayrollEnginePeriodRequestValidator(),
            new CalculatePayrollEngineReceiptRequestValidator(),
            new CreatePayrollEnginePerceptionRequestValidator(),
            new CreatePayrollEngineDeductionRequestValidator(),
            new PayrollEngineGrossNetSimulationRequestValidator());
    }

    private static PayrollExecutionService CreateExecutionService(VortexDbContext db) =>
        new(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            new CreatePayrollPeriodValidator(),
            new CalculatePayrollReceiptValidator(),
            new CreateEmployeeLoanValidator());

    [Fact]
    public async Task AbcNominaPercepcionGlobal_ValidatesSat038ZeroCap_CalculatesTopByUmaSmgPorcentaje_AndHandlesCrud()
    {
        using var db = CreateDb("D0177_PercepcionGlobal");
        db.StatutoryReferenceValues.AddRange(
            new StatutoryReferenceValue { CompanyId = 1, FiscalYear = 2026, ReferenceTypeCode = "UMA", ReferenceName = "UMA 2026", DailyAmount = 115.00m, EffectiveDateUtc = new DateTime(2026, 1, 1), IsActive = true },
            new StatutoryReferenceValue { CompanyId = 1, FiscalYear = 2026, ReferenceTypeCode = "SMG", ReferenceName = "SMG 2026", DailyAmount = 290.00m, EffectiveDateUtc = new DateTime(2026, 1, 1), IsActive = true });
        await db.SaveChangesAsync();

        var svc = CreateCompensationService(db);

        var umaTop = await svc.CalculatePerceptionTopLegacyAsync(1, 2m, "UMA");
        umaTop.IsSuccess.Should().BeTrue();
        umaTop.Value!.Resultado.Should().Be(230.00m);

        var smgTop = await svc.CalculatePerceptionTopLegacyAsync(1, 3m, "SMG");
        smgTop.IsSuccess.Should().BeTrue();
        smgTop.Value!.Resultado.Should().Be(870.00m);

        var pctTop = await svc.CalculatePerceptionTopLegacyAsync(1, 15m, "PORCENTAJE");
        pctTop.IsSuccess.Should().BeTrue();
        pctTop.Value!.Resultado.Should().Be(15m);

        var next1 = await svc.GetNextGlobalDeductionCodeLegacyAsync(1, 2);
        next1.Value.Should().Be("P-001");

        var invalidSat038 = await svc.SaveGlobalPerceptionLegacyAsync(new SavePayrollGlobalPerceptionLegacyRequest(
            0, 1, "tester", "P-001", "Vales de despensa", "5101-01", 10, true, "038", 38, "ACTIVO", false, false, null,
            500m, "PESOS", 0m, "UMA", true, false, false, false, 0m, false, false, false));
        invalidSat038.IsSuccess.Should().BeFalse();
        invalidSat038.ErrorCode.Should().Be("SAT_038_ZERO_CAP_EXEMPT_REQUIRED");

        var validSat038 = await svc.SaveGlobalPerceptionLegacyAsync(new SavePayrollGlobalPerceptionLegacyRequest(
            0, 1, "tester", "P-001", "Vales de despensa", "5101-01", 10, true, "038", 38, "ACTIVO", true, false, "SAT 038 OK",
            0m, "UMA", 0m, "UMA", true, true, false, true, 750m, false, true, false));
        validSat038.IsSuccess.Should().BeTrue();
        validSat038.Value!.Message.Should().Be("Se ha guardado el registro.");
        validSat038.Value.ImporteFijo.Should().Be(750m);
        validSat038.Value.PrevisionSocial.Should().BeTrue();
        validSat038.Value.NoIntegraISN.Should().BeTrue();

        var next2 = await svc.GetNextGlobalDeductionCodeLegacyAsync(1, 2);
        next2.Value.Should().Be("P-002");

        var defaultSaved = await svc.SaveGlobalPerceptionLegacyAsync(new SavePayrollGlobalPerceptionLegacyRequest(
            0, 1, "tester", "P-002", "Sueldo base", "5101-02", 11, true, "001", 1, "ACTIVO", false, true, null,
            0m, "PESOS", 0m, "PESOS", false, false, true, false, 0m, false, false, true));
        defaultSaved.IsSuccess.Should().BeTrue();

        var delDefault = await svc.DeleteGlobalPerceptionLegacyAsync(1, defaultSaved.Value!.Id, "tester");
        delDefault.IsSuccess.Should().BeFalse();
        delDefault.ErrorCode.Should().Be("DEFAULT_CONCEPT_LOCKED");

        var delEditable = await svc.DeleteGlobalPerceptionLegacyAsync(1, validSat038.Value.Id, "tester");
        delEditable.IsSuccess.Should().BeTrue();
        delEditable.Value.Should().Be("Se ha eliminado el registro.");
    }

    [Fact]
    public async Task AbcNominaPeriodicidad_Crud_AndDateRangeValidation()
    {
        using var db = CreateDb("D0177_Periodicidad");
        var svc = CreateCompensationService(db);

        var badDates = await svc.SavePeriodicityLegacyAsync(new SavePayrollPeriodicityLegacyRequest(
            0, 1, "tester", "02", "Semanal", new DateTime(2026, 6, 1), new DateTime(2026, 1, 1)));
        badDates.IsSuccess.Should().BeFalse();

        var saved = await svc.SavePeriodicityLegacyAsync(new SavePayrollPeriodicityLegacyRequest(
            0, 1, "tester", "02", "Semanal", new DateTime(2026, 1, 1), new DateTime(2026, 12, 31)));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se ha guardado el registro.");

        var dup = await svc.SavePeriodicityLegacyAsync(new SavePayrollPeriodicityLegacyRequest(
            0, 1, "tester", "02", "Semanal 2", null, null));
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("DUPLICATE_CODE");

        var listed = await svc.ListPeriodicitiesLegacyAsync(1);
        listed.Value.Should().ContainSingle(x => x.Id == saved.Value.Id && x.Nombre == "Semanal");

        var deleted = await svc.DeletePeriodicityLegacyAsync(1, saved.Value.Id, "tester");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se ha elimnado el registro.");
    }

    [Fact]
    public async Task AbcNominaPeriodoEmpresa_ExistingPeriodCreationServices_CreateAndEnforceDuplicateGuards()
    {
        using var db = CreateDb("D0177_PeriodoEmpresaCore");
        var payrollSvc = CreatePayrollService(db, 1);
        var execSvc = CreateExecutionService(db);

        var p1 = await payrollSvc.CreatePeriodAsync(new CreatePayrollEnginePeriodRequest(
            "2026-S01", 2026, 1, PayrollPeriodType.Semanal,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 7), new DateTime(2026, 1, 8), "Periodo 1"), 1);
        p1.IsSuccess.Should().BeTrue();

        var p1Dup = await payrollSvc.CreatePeriodAsync(new CreatePayrollEnginePeriodRequest(
            "2026-S01", 2026, 1, PayrollPeriodType.Semanal,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 7), new DateTime(2026, 1, 8), "Duplicado"), 1);
        p1Dup.IsSuccess.Should().BeFalse();

        var p2 = await execSvc.CreatePeriodAsync(new CreatePayrollPeriodRequest(
            1, "EXEC-2026-S01", "SEMANAL", 2026, 1,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 7), new DateTime(2026, 1, 8)), "tester");
        p2.IsSuccess.Should().BeTrue();

        var p2Dup = await execSvc.CreatePeriodAsync(new CreatePayrollPeriodRequest(
            1, "EXEC-2026-S01", "SEMANAL", 2026, 1,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 7), new DateTime(2026, 1, 8)), "tester");
        p2Dup.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcNominaPeriodosEmpresa_ValidatesAguinaldoIsr_AndGuardsDeleteWithReceipts()
    {
        using var db = CreateDb("D0177_PeriodosEmpresa");
        db.PayrollCatalogDefinitionRecords.AddRange(
            new PayrollCatalogDefinitionRecord { CompanyId = 1, Codigo = "IND", Nombre = "Aguinaldo Independiente", PeriodoIndependiente = true },
            new PayrollCatalogDefinitionRecord { CompanyId = 1, Codigo = "ORD", Nombre = "Ordinaria", PeriodoIndependiente = false });
        await db.SaveChangesAsync();

        var svc = CreateCompensationService(db);
        var indCatalogs = await svc.ListIndependentPeriodCatalogsLegacyAsync(1);
        indCatalogs.Value.Should().ContainSingle(c => c.Codigo == "IND");

        var missingIsr = await svc.SaveCompanyPeriodLegacyAsync(new SavePayrollCompanyPeriodLegacyRequest(
            0, 1, "tester", 1, "Aguinaldo", 2026, 12, "AGU-2026",
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 15), new DateTime(2026, 12, 18),
            false, false, false, false, false, false, 0, 0, 15,
            true, false, false, true, false, false, false, "Anual", 99, null, 0m, 0m, 1, false));
        missingIsr.IsSuccess.Should().BeFalse();
        missingIsr.ErrorCode.Should().Be("AGUINALDO_ISR_TYPE_REQUIRED");
        missingIsr.Error.Should().Be("Debes Seleccionar un tipo de cálculo de ISR");

        var saved = await svc.SaveCompanyPeriodLegacyAsync(new SavePayrollCompanyPeriodLegacyRequest(
            0, 1, "tester", 1, "Aguinaldo", 2026, 12, "AGU-2026",
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 15), new DateTime(2026, 12, 18),
            true, false, false, false, false, false, 0, 0, 15,
            true, false, false, true, false, false, false, "Anual", 99, "ART_174_RISR", 0m, 0m, 1, false));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Bimestre.Should().Be(6);
        saved.Value.DiasAnio.Should().Be(365);

        var periodEntity = await db.PayrollCompanyPeriodLegacyRecords.FirstAsync(p => p.Id == saved.Value.Id);
        periodEntity.HasActiveReceipts = true;
        periodEntity.HasAuthorizedOrPaidReceipts = true;
        await db.SaveChangesAsync();

        var lockedView = await svc.GetCompanyPeriodByIdLegacyAsync(1, saved.Value.Id);
        lockedView.Value!.ModificaCampo.Should().BeFalse();

        var blockedPeriodDel = await svc.DeleteCompanyPeriodLegacyAsync(1, saved.Value.Id, "tester");
        blockedPeriodDel.IsSuccess.Should().BeFalse();
        blockedPeriodDel.ErrorCode.Should().Be("PERIOD_HAS_ACTIVE_RECEIPTS");

        var blockedReceiptDel = await svc.DeleteCompanyPeriodReceiptsLegacyAsync(1, saved.Value.Id, "tester");
        blockedReceiptDel.IsSuccess.Should().BeFalse();
        blockedReceiptDel.ErrorCode.Should().Be("RECEIPTS_AUTHORIZED_OR_PAID");

        periodEntity.HasAuthorizedOrPaidReceipts = false;
        await db.SaveChangesAsync();

        var receiptDel = await svc.DeleteCompanyPeriodReceiptsLegacyAsync(1, saved.Value.Id, "tester");
        receiptDel.IsSuccess.Should().BeTrue();

        var periodDel = await svc.DeleteCompanyPeriodLegacyAsync(1, saved.Value.Id, "tester");
        periodDel.IsSuccess.Should().BeTrue();
        periodDel.Value.Should().Be("Se ha eliminado el registro.");
    }

    [Fact]
    public async Task AbcNominaPeriodosEmpresaMasivo_GeneratesConsecutivePeriodsByToken_AndDeletesByTokenSafely()
    {
        using var db = CreateDb("D0177_PeriodosMasivo");
        var svc = CreateCompensationService(db);

        var missingDate = await svc.GenerateMassiveCompanyPeriodsLegacyAsync(new GenerateMassiveCompanyPeriodsLegacyRequest(
            1, "admin", 2, "Catorcenal", null, 14, 1, 4,
            false, false, false, true, false, true, false, "CATORCENAL", 4, "TABLAS", 0m, 0m, 1, false));
        missingDate.IsSuccess.Should().BeFalse();
        missingDate.ErrorCode.Should().Be("MISSING_START_DATE");

        var generated = await svc.GenerateMassiveCompanyPeriodsLegacyAsync(new GenerateMassiveCompanyPeriodsLegacyRequest(
            1, "admin", 2, "Catorcenal", new DateTime(2026, 1, 1), 14, 1, 4,
            false, false, false, true, false, true, false, "CATORCENAL", 4, "TABLAS", 0m, 0m, 1, false));
        generated.IsSuccess.Should().BeTrue();
        generated.Value!.GeneratedCount.Should().Be(4);
        generated.Value.Periods.Select(p => p.Periodo).Should().ContainInOrder("1", "2", "3", "4");
        generated.Value.Message.Should().Be("Se han generado los periodos.");

        var tokens = await svc.ListMassivePeriodTokensLegacyAsync(1);
        tokens.Value.Should().ContainSingle(t => t.Token == generated.Value.Token && t.PeriodCount == 4);

        var firstEntity = await db.PayrollCompanyPeriodLegacyRecords.FirstAsync(p => p.BatchToken == generated.Value.Token);
        firstEntity.HasActiveReceipts = true;
        await db.SaveChangesAsync();

        var blockedDel = await svc.DeleteCompanyPeriodsByTokenLegacyAsync(1, generated.Value.Token, "admin");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.ErrorCode.Should().Be("RECEIPTS_BLOCKING_DELETE");

        firstEntity.HasActiveReceipts = false;
        await db.SaveChangesAsync();

        var deleted = await svc.DeleteCompanyPeriodsByTokenLegacyAsync(1, generated.Value.Token, "admin");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"Se eliminaron los Periodos relacionados al Token: {generated.Value.Token}");
    }
}
