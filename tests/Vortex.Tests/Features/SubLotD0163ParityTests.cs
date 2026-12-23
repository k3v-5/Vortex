using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0163ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private sealed class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 32;
        public string CurrentUser { get; set; } = "ADMIN";
        public string CurrentCompanyRfc { get; set; } = "VOR800101AA1";
        public string CurrentCompanyName { get; set; } = "Vortex Logística SA";
        public bool IsSuperAdmin { get; set; } = true;

        public void SetTenant(int companyId, string companyName)
        {
            CurrentCompanyId = companyId;
            CurrentCompanyName = companyName;
        }
    }

    private sealed class TestPolicyProvider : ITenantPolicyProvider
    {
        public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class
        {
            if (typeof(TPolicy) == typeof(IOperatorTripSettlementPolicy))
                return (new OperatorTripSettlementDefaultPolicy() as TPolicy)!;
            return (Activator.CreateInstance(typeof(TPolicy)) as TPolicy)!;
        }
    }

    private static DriverSettlementPayrollService CreatePayrollService(VortexDbContext db, int companyId = 32)
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultDriverSettlementPayrollPolicy>();
        services.AddTransient<StrictProfileDriverSettlementPayrollPolicy>();
        var sp = services.BuildServiceProvider();
        return new DriverSettlementPayrollService(
            db,
            new TenantPolicyProvider(sp),
            new CreateDriverPayrollSettlementDtoValidator(),
            new AuthorizeDriverPayrollSettlementDtoValidator(),
            new RevokeDriverPayrollSettlementDtoValidator(),
            new CancelDriverPayrollSettlementDtoValidator(),
            new AddSettlementBonusDtoValidator(),
            new AddSettlementExpenseDtoValidator(),
            new AuditSettlementDocumentDtoValidator(),
            new GenerateBankBatchDtoValidator());
    }

    private static OperatorTripSettlementService CreateOperatorSettlementService(VortexDbContext db, int companyId = 32)
    {
        var tenantContext = new TestTenantContext { CurrentCompanyId = companyId };
        var policyProvider = new TestPolicyProvider();
        return new OperatorTripSettlementService(db, policyProvider, tenantContext, NullLogger<OperatorTripSettlementService>.Instance);
    }

    [Fact]
    public async Task SettlementComments_ValidationUppercaseAndTenantIsolation_WorksAccurately()
    {
        await using var db = CreateDb(nameof(SettlementComments_ValidationUppercaseAndTenantIsolation_WorksAccurately));
        var svc = CreateOperatorSettlementService(db, 32);

        var emptyDesc = await svc.SaveSettlementCommentCatalogLegacyAsync(
            new SaveSettlementCommentLegacyRequest(null, 32, "   ", "ACTIVO"), "OPERADOR");
        emptyDesc.IsSuccess.Should().BeFalse();
        emptyDesc.Error.Should().Be("Debe capturar la descripción del comentario");

        var created = await svc.SaveSettlementCommentCatalogLegacyAsync(
            new SaveSettlementCommentLegacyRequest(null, 32, "  pago retenido por aclaracion diesel  ", null), "OPERADOR");
        created.IsSuccess.Should().BeTrue();
        created.Value.Message.Should().Be("Comentario guardado correctamente");
        created.Value.Data.Description.Should().Be("PAGO RETENIDO POR ACLARACION DIESEL");
        created.Value.Data.Status.Should().Be("ACTIVO");

        var updated = await svc.SaveSettlementCommentCatalogLegacyAsync(
            new SaveSettlementCommentLegacyRequest(created.Value.Data.Id, 32, "PAGO RETENIDO POR BITACORA INCOMPLETA", "INACTIVO"), "OPERADOR");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Data.Description.Should().Be("PAGO RETENIDO POR BITACORA INCOMPLETA");
        updated.Value.Data.Status.Should().Be("INACTIVO");

        var listActive = await svc.ListSettlementCommentsCatalogLegacyAsync(32, "ACTIVO");
        listActive.IsSuccess.Should().BeTrue();
        listActive.Value.Should().BeEmpty();

        var listAll = await svc.ListSettlementCommentsCatalogLegacyAsync(32);
        listAll.IsSuccess.Should().BeTrue();
        listAll.Value.Should().HaveCount(1);

        var otherTenant = await svc.ListSettlementCommentsCatalogLegacyAsync(99);
        otherTenant.IsSuccess.Should().BeTrue();
        otherTenant.Value.Should().BeEmpty();

        var deleted = await svc.DeleteSettlementCommentCatalogLegacyAsync(32, created.Value.Data.Id, "OPERADOR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Comentario eliminado correctamente");
    }

    [Fact]
    public async Task SettlementBonusBenefitRules_TabulatorOrWorkerRequirementAndFixedOrPercentage_WorksAccurately()
    {
        await using var db = CreateDb(nameof(SettlementBonusBenefitRules_TabulatorOrWorkerRequirementAndFixedOrPercentage_WorksAccurately));
        var svc = CreatePayrollService(db, 32);

        var missingScope = await svc.SaveSettlementBonusBenefitRuleLegacyAsync(
            new SaveSettlementBonusBenefitRuleLegacyRequest(null, 32, 0, 0, 10, "Bono Rendimiento", 0.05m, 0m));
        missingScope.IsSuccess.Should().BeFalse();
        missingScope.Error.Should().Be("Debe seleccionar un catálogo de cálculo de salario o un trabajador.");

        var missingValues = await svc.SaveSettlementBonusBenefitRuleLegacyAsync(
            new SaveSettlementBonusBenefitRuleLegacyRequest(null, 32, 5, null, 10, "Bono Rendimiento", 0m, 0m));
        missingValues.IsSuccess.Should().BeFalse();
        missingValues.Error.Should().Be("Debe especificar un porcentaje de sueldo o un monto fijo.");

        var createdWorker = await svc.SaveSettlementBonusBenefitRuleLegacyAsync(
            new SaveSettlementBonusBenefitRuleLegacyRequest(null, 32, null, 101, 10, "Bono Maniobra Pesada", 0.0850m, 0m));
        createdWorker.IsSuccess.Should().BeTrue();
        createdWorker.Value.Should().Be("Se anexó correctamente la prestación");

        var createdTabulator = await svc.SaveSettlementBonusBenefitRuleLegacyAsync(
            new SaveSettlementBonusBenefitRuleLegacyRequest(null, 32, 7, null, 20, "Vales Despensa", 0m, 1500.00m));
        createdTabulator.IsSuccess.Should().BeTrue();

        var workerList = await svc.ListSettlementBonusBenefitRulesLegacyAsync(32, workerEmployeeId: 101);
        workerList.IsSuccess.Should().BeTrue();
        workerList.Value.Should().HaveCount(1);
        workerList.Value[0].PercentageOfSalary.Should().Be(0.0850m);

        var tabulatorList = await svc.ListSettlementBonusBenefitRulesLegacyAsync(32, salaryTabulatorCatalogId: 7);
        tabulatorList.IsSuccess.Should().BeTrue();
        tabulatorList.Value.Should().HaveCount(1);
        tabulatorList.Value[0].FixedAmount.Should().Be(1500.00m);

        var deleted = await svc.DeleteSettlementBonusBenefitRuleLegacyAsync(32, workerList.Value[0].Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se elimino correctamente la prestación");
    }

    [Fact]
    public async Task SettlementExpenseConceptsV9_SystemConceptLockAndUsedSettlementGuard_ProtectsIntegrity()
    {
        await using var db = CreateDb(nameof(SettlementExpenseConceptsV9_SystemConceptLockAndUsedSettlementGuard_ProtectsIntegrity));
        var svc = CreatePayrollService(db, 32);

        var updateSystem = await svc.SaveSettlementExpenseConceptV9LegacyAsync(
            new SaveSettlementExpenseConceptV9LegacyRequest(15, 32, "SYS-15", "Sueldo Base", null, null, "OPERADOR", true, true, false, false, false, false, false, "ADMIN"));
        updateSystem.IsSuccess.Should().BeFalse();
        updateSystem.Error.Should().Be("Este concepto no puede ser editado, ni eliminado. Es obligatorio por sistema.");

        var deleteSystem = await svc.DeleteSettlementExpenseConceptWithLockLegacyAsync(32, 50, "ADMIN");
        deleteSystem.IsSuccess.Should().BeFalse();
        deleteSystem.Error.Should().Be("Este concepto no puede ser editado, ni eliminado. Es obligatorio por sistema.");

        var created = await svc.SaveSettlementExpenseConceptV9LegacyAsync(
            new SaveSettlementExpenseConceptV9LegacyRequest(null, 32, "EXP-CROSS", "Pernocta Nuevo Laredo", "601-01", "Gastos Viaje", "OPERADOR", false, true, false, true, false, false, false, "ADMIN"));
        created.IsSuccess.Should().BeTrue();
        created.Value.Message.Should().Be("Guardado Correctamente");
        created.Value.Data.Id.Should().BeGreaterThan(0);
        created.Value.Data.IsExpense.Should().BeTrue();

        var ruleRes = await svc.SaveSettlementConceptRuleLegacyAsync(
            new SaveSettlementConceptRuleLegacyRequest(null, 32, created.Value.Data.Id, "REG-01", "Aplica solo en ruta foranea", "BITACORA"));
        ruleRes.IsSuccess.Should().BeTrue();
        ruleRes.Value.Should().Be("Se actualizó la carga correctamente.");

        var rulesList = await svc.GetSettlementConceptRulesLegacyAsync(32, created.Value.Data.Id);
        rulesList.IsSuccess.Should().BeTrue();
        rulesList.Value.Should().HaveCount(1);
        rulesList.Value[0].RuleCode.Should().Be("REG-01");

        db.Set<OperatorTripSettlementExpense>().Add(new OperatorTripSettlementExpense
        {
            CompanyId = 32,
            OperatorTripSettlementId = 1,
            ConceptCode = "EXP-CROSS",
            ConceptName = "Pernocta Nuevo Laredo",
            Amount = 450.00m,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        });
        await db.SaveChangesAsync();

        var blockedDelete = await svc.DeleteSettlementExpenseConceptWithLockLegacyAsync(32, created.Value.Data.Id, "ADMIN");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.Error.Should().Be("Este concepto no puede ser eliminado. Ya que fue utilizado dentro de las liquidaciones.");

        var unused = await svc.SaveSettlementExpenseConceptV9LegacyAsync(
            new SaveSettlementExpenseConceptV9LegacyRequest(null, 32, "EXP-UNUSED", "Caseta Extraordinaria", null, null, "OPERADOR", false, true, false, true, false, false, false, "ADMIN"));
        unused.IsSuccess.Should().BeTrue();

        var cleanDelete = await svc.DeleteSettlementExpenseConceptWithLockLegacyAsync(32, unused.Value.Data.Id, "ADMIN");
        cleanDelete.IsSuccess.Should().BeTrue();
        cleanDelete.Value.Should().Be("Eliminado correctamente.");
    }

    [Fact]
    public async Task NationalSettlement_PreviewAndSave_FormulasAndFiscalSplit_CalculatedAccurately()
    {
        await using var db = CreateDb(nameof(NationalSettlement_PreviewAndSave_FormulasAndFiscalSplit_CalculatedAccurately));
        var svc = CreateOperatorSettlementService(db, 32);

        var previewReq = new NationalSettlementLegacyPreviewRequest(
            32, 201, 202, new List<int> { 1001, 1002 }, "BITACORAS", 1);
        var preview = await svc.CalculateNationalSettlementLegacyAsync(previewReq);
        preview.IsSuccess.Should().BeTrue();

        preview.Value!.FreightTotalAmount.Should().Be(50000.00m);
        preview.Value.PerceptionsOP1.Should().Be(7500.00m);
        preview.Value.AdvancesOP1.Should().Be(2400.00m);
        preview.Value.CreditExpensesOP1.Should().Be(1000.00m);
        preview.Value.ExpensesOP1.Should().Be(600.00m);
        preview.Value.DeductionsOP1.Should().Be(400.00m);
        preview.Value.TotalOP1.Should().Be(6300.00m);

        preview.Value.TotalOP2.Should().BeGreaterThan(0);

        var saveReq = new SaveNationalSettlementLegacyRequest(
            32, 201, 202, new List<int> { 1001, 1002 }, "BITACORAS", 1, "Ruta México-Monterrey", "SUPERVISOR");
        var saveRes = await svc.SaveNationalSettlementLegacyAsync(saveReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.Message.Should().Be("Liquidación generada con éxito");
        saveRes.Value.SettlementId.Should().BeGreaterThan(0);
        saveRes.Value.Folio.Should().StartWith("LIQ-");

        var ext = await db.OperatorTripSettlementLegacyExtensions.FirstOrDefaultAsync(x => x.OperatorTripSettlementId == saveRes.Value.SettlementId);
        ext.Should().NotBeNull();
        ext!.IsB1.Should().BeFalse();
        ext.HistoricSaved.Should().BeTrue();
    }

    [Fact]
    public async Task B1Settlement_ValidationsAndUsdConversion_ProtectsCrossBorderRules()
    {
        await using var db = CreateDb(nameof(B1Settlement_ValidationsAndUsdConversion_ProtectsCrossBorderRules));
        var svc = CreateOperatorSettlementService(db, 32);

        var multiOdometer = await svc.CalculateB1SettlementLegacyAsync(new B1SettlementLegacyPreviewRequest(
            32, 301, null, new List<int> { 5001 }, 18.50m,
            new List<string> { "VALIDA_TOMAR_ODOMETRO_DE_BITACORAS", "VALIDA_TOMAR_ODOMETRO_DE_CARGAS_COMBUSTIBLE" },
            false, true, true));
        multiOdometer.IsSuccess.Should().BeFalse();
        multiOdometer.Error.Should().Be("La regla de rendimiento para la liquidación no ha sido configurada correctamente, favor de revisar con su ejecutivo de servicio al cliente");

        var reembarque = await svc.CalculateB1SettlementLegacyAsync(new B1SettlementLegacyPreviewRequest(
            32, 301, null, new List<int> { 5001 }, 18.50m,
            new List<string> { "VALIDA_TOMAR_ODOMETRO_DE_BITACORAS" },
            true, true, true));
        reembarque.IsSuccess.Should().BeFalse();
        reembarque.Error.Should().Be("El viaje es reembarque y no se ha generado nuevamente el despacho del pedido");

        var untwinned = await svc.CalculateB1SettlementLegacyAsync(new B1SettlementLegacyPreviewRequest(
            32, 301, null, new List<int> { 5001 }, 18.50m,
            new List<string> { "VALIDA_TOMAR_ODOMETRO_DE_BITACORAS" },
            false, false, true));
        untwinned.IsSuccess.Should().BeFalse();
        untwinned.Error.Should().Be("Se requiere que las facturas de México y USA estén timbradas para liquidar viaje B1");

        var missingEcm = await svc.CalculateB1SettlementLegacyAsync(new B1SettlementLegacyPreviewRequest(
            32, 301, null, new List<int> { 5001 }, 18.50m,
            new List<string> { "VALIDA_TOMAR_ODOMETRO_DE_BITACORAS" },
            false, true, false));
        missingEcm.IsSuccess.Should().BeFalse();
        missingEcm.Error.Should().Be("¡Para liquidar es necesario ECM de la unidad, no se generará recibo!");

        var validPreview = await svc.CalculateB1SettlementLegacyAsync(new B1SettlementLegacyPreviewRequest(
            32, 301, null, new List<int> { 5001 }, 18.5000m,
            new List<string> { "VALIDA_TOMAR_ODOMETRO_DE_BITACORAS" },
            false, true, true));
        validPreview.IsSuccess.Should().BeTrue();
        validPreview.Value!.TotalOP1Mxn.Should().Be(8100.00m);
        validPreview.Value.TotalOP1Usd.Should().Be(Math.Round(8100.00m / 18.5000m, 2));

        var saveB1 = await svc.SaveB1SettlementLegacyAsync(new SaveB1SettlementLegacyRequest(
            32, 301, null, new List<int> { 5001 }, 18.5000m,
            new List<string> { "VALIDA_TOMAR_ODOMETRO_DE_BITACORAS" },
            false, true, true, "Viaje Laredo B1", "ADMIN"));
        saveB1.IsSuccess.Should().BeTrue();
        saveB1.Value!.Message.Should().Be("Liquidación B1 generada con éxito");
        saveB1.Value.Folio.Should().StartWith("LIQ-B1-");
        saveB1.Value.NetPayableAmountUsd.Should().Be(Math.Round(8100.00m / 18.5000m, 2));

        var b1Ext = await db.OperatorTripSettlementLegacyExtensions.FirstOrDefaultAsync(x => x.OperatorTripSettlementId == saveB1.Value.SettlementId);
        b1Ext.Should().NotBeNull();
        b1Ext!.IsB1.Should().BeTrue();
        b1Ext.NetUsdAmount.Should().Be(saveB1.Value.NetPayableAmountUsd);
    }
}
