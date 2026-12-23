using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0164ParityTests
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

    private static OperatorTripSettlementService CreateOperatorSettlementService(VortexDbContext db, int companyId = 32)
    {
        var tenantContext = new TestTenantContext { CurrentCompanyId = companyId };
        var policyProvider = new TestPolicyProvider();
        return new OperatorTripSettlementService(db, policyProvider, tenantContext, NullLogger<OperatorTripSettlementService>.Instance);
    }

    private static PartnerSettlementService CreatePartnerSettlementService(VortexDbContext db)
    {
        var policyProvider = new TestPolicyProvider();
        return new PartnerSettlementService(db, policyProvider);
    }

    [Fact]
    public async Task MasterSettlementV2_MissingDatesAndDualOperatorFiscalSplit_WorksAccurately()
    {
        await using var db = CreateDb(nameof(MasterSettlementV2_MissingDatesAndDualOperatorFiscalSplit_WorksAccurately));
        var svc = CreateOperatorSettlementService(db, 32);

        var missingDates = await svc.CalculateMasterSettlementV2LegacyAsync(new CalculateMasterSettlementV2LegacyRequest(
            32, 101, 102, 501, DateTime.Today, null, null, 12000m, 12850m, 1, "BIT-101,BIT-102",
            12000m, 1500m, 3000m, 1000m, 500m, 6000m, 500m, 1000m, 200m, 300m));
        missingDates.IsSuccess.Should().BeFalse();
        missingDates.Error.Should().Be("No se pudieron obtener los días de cálculo para la liquidación, favor de seleccionar fecha Inicio y Fecha Fin");

        var startDate = new DateTime(2026, 11, 1);
        var endDate = new DateTime(2026, 11, 7);
        var deductions = new List<MasterSettlementV2DeductionLineItem>
        {
            new(201, "FONDO DE AHORRO", 350.00m, "MXN"),
            new(202, "CUOTA SINDICAL", 150.00m, "MXN")
        };

        var calc = await svc.CalculateMasterSettlementV2LegacyAsync(new CalculateMasterSettlementV2LegacyRequest(
            32, 101, 102, 501, DateTime.Today, startDate, endDate, 12000m, 12850m, 1, "BIT-101,BIT-102",
            12000m, 1500m, 3000m, 1000m, 500m, 6000m, 500m, 1000m, 200m, 300m, deductions));
        calc.IsSuccess.Should().BeTrue();
        calc.Value.CalculatedDays.Should().Be(7);
        calc.Value.NetTotal1.Should().Be(9000.00m);
        calc.Value.NetFiscal1.Should().Be(6300.00m);
        calc.Value.NetNoFiscal1.Should().Be(2700.00m);
        calc.Value.NetTotal2.Should().Be(5000.00m);

        var saved = await svc.SaveMasterSettlementV2LegacyAsync(new SaveMasterSettlementV2LegacyRequest(
            32, 101, 102, 501, DateTime.Today, startDate, endDate, 12000m, 12850m, 1, "BIT-101,BIT-102",
            12000m, 1500m, 3000m, 1000m, 500m, 6000m, 500m, 1000m, 200m, 300m, "Liquidación semanal ruta norte", "AUDITOR_VTX", deductions));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be("Liquidación Master generada con éxito");
        saved.Value.SettlementFolio.Should().StartWith("LIQ-M2-");

        var persisted = await db.MasterSettlementV2Records.FirstOrDefaultAsync(s => s.Id == saved.Value.Id);
        persisted.Should().NotBeNull();
        persisted!.CalculatedDays.Should().Be(7);
        persisted.NetFiscal1.Should().Be(6300.00m);

        var persistedDeds = await db.MasterSettlementV2DeductionLines
            .Where(d => d.MasterSettlementV2RecordId == saved.Value.Id).ToListAsync();
        persistedDeds.Should().HaveCount(2);
    }

    [Fact]
    public async Task PartnerSettlementExpenseConcept_CrudAndDependencyLock_WorksAccurately()
    {
        await using var db = CreateDb(nameof(PartnerSettlementExpenseConcept_CrudAndDependencyLock_WorksAccurately));
        var svc = CreatePartnerSettlementService(db);

        var emptyName = await svc.SavePartnerSettlementExpenseConceptLegacyAsync(32,
            new SavePartnerSettlementExpenseConceptRequest(null, "   ", true, false), "ADMIN");
        emptyName.IsSuccess.Should().BeFalse();
        emptyName.Error.Should().Be("Favor de capturar el nombre del concepto.");

        var created = await svc.SavePartnerSettlementExpenseConceptLegacyAsync(32,
            new SavePartnerSettlementExpenseConceptRequest(null, "combustible transfer aliado", false, true), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.ConceptName.Should().Be("COMBUSTIBLE TRANSFER ALIADO");
        created.Value.IsDeduction.Should().BeTrue();

        var list = await svc.ListPartnerSettlementExpenseConceptsLegacyAsync(32);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().ContainSingle(c => c.ConceptName == "COMBUSTIBLE TRANSFER ALIADO");

        db.SpecializedPartnerExpenseItems.Add(new SpecializedPartnerExpenseItem
        {
            CompanyId = 32,
            SpecializedPartnerSettlementId = 1,
            ExpenseConceptCode = "COMBUSTIBLE TRANSFER ALIADO",
            ConceptDescription = "Deducción de combustible aplicada",
            ExpenseAmount = 1500m,
            IsDeleted = false
        });
        await db.SaveChangesAsync();

        var blockedDelete = await svc.DeletePartnerSettlementExpenseConceptLegacyAsync(32, created.Value.Id, "ADMIN");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.Error.Should().Be("No se puede eliminar el concepto ya que tiene registros relacionados");

        var unlinked = await svc.SavePartnerSettlementExpenseConceptLegacyAsync(32,
            new SavePartnerSettlementExpenseConceptRequest(null, "maniobras patio temporal", true, false), "ADMIN");
        unlinked.IsSuccess.Should().BeTrue();

        var successfulDelete = await svc.DeletePartnerSettlementExpenseConceptLegacyAsync(32, unlinked.Value.Id, "ADMIN");
        successfulDelete.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task MassSettlement_PendingTripsAndSettleUnsettleCycle_WorksAccurately()
    {
        await using var db = CreateDb(nameof(MassSettlement_PendingTripsAndSettleUnsettleCycle_WorksAccurately));
        var svc = CreateOperatorSettlementService(db, 32);

        var trips = await svc.GetPendingTripsMassSettlementLegacyAsync(32, new MassSettlementPendingTripsFilter());
        trips.IsSuccess.Should().BeTrue();
        trips.Value.Should().NotBeEmpty();

        var firstTrip = trips.Value[0];
        var settled = await svc.SettleTripMassLegacyAsync(32, new ProcessMassSettlementTripRequest(
            firstTrip.TripAssignmentId, firstTrip.OperatorId, "LIQUIDADOR_VTX", "Liquidación lote semana 45"));
        settled.IsSuccess.Should().BeTrue();
        settled.Value.Action.Should().Be("LIQUIDAR");
        settled.Value.SettlementFolio.Should().StartWith("LIQ-MAS-");

        var unsettled = await svc.UnsettleTripMassLegacyAsync(32, new ProcessMassSettlementTripRequest(
            firstTrip.TripAssignmentId, firstTrip.OperatorId, "SUPERVISOR_VTX", "Reversión por ajuste de casetas"));
        unsettled.IsSuccess.Should().BeTrue();
        unsettled.Value.Action.Should().Be("QUITAR_LIQUIDACION");
        unsettled.Value.Message.Should().Be("Liquidación retirada con éxito");

        var auditLogs = await db.MassSettlementTripAuditLogs
            .Where(l => l.CompanyId == 32 && l.TripAssignmentId == firstTrip.TripAssignmentId)
            .ToListAsync();
        auditLogs.Should().HaveCount(2);
    }

    [Fact]
    public async Task PieceworkSettlement_GuaranteedSalaryAndCalculationFormulas_WorksAccurately()
    {
        await using var db = CreateDb(nameof(PieceworkSettlement_GuaranteedSalaryAndCalculationFormulas_WorksAccurately));
        var svc = CreateOperatorSettlementService(db, 32);

        var standard = await svc.CalculatePieceworkSettlementLegacyAsync(new PieceworkSettlementCalculationRequest(
            32, 101, 35.5m, "TONELADA", 280.00m, 6000.00m, 1200.00m, 800.00m));
        standard.IsSuccess.Should().BeTrue();
        standard.Value.CalculatedSalary.Should().Be(9940.00m);
        standard.Value.EffectiveSalary.Should().Be(9940.00m);
        standard.Value.GrossPay.Should().Be(11140.00m);
        standard.Value.NetPay.Should().Be(10340.00m);

        var lowVolume = await svc.CalculatePieceworkSettlementLegacyAsync(new PieceworkSettlementCalculationRequest(
            32, 102, 12.0m, "TONELADA", 280.00m, 6000.00m, 500.00m, 400.00m));
        lowVolume.IsSuccess.Should().BeTrue();
        lowVolume.Value.CalculatedSalary.Should().Be(3360.00m);
        lowVolume.Value.MinimumGuaranteedSalary.Should().Be(6000.00m);
        lowVolume.Value.EffectiveSalary.Should().Be(6000.00m);
        lowVolume.Value.GrossPay.Should().Be(6500.00m);
        lowVolume.Value.NetPay.Should().Be(6100.00m);
    }

    [Fact]
    public async Task CompanyPeriod_CrudAndActiveReceiptsLock_WorksAccurately()
    {
        await using var db = CreateDb(nameof(CompanyPeriod_CrudAndActiveReceiptsLock_WorksAccurately));
        var svc = CreateOperatorSettlementService(db, 32);

        var invalidYear = await svc.SaveCompanyPeriodLegacyAsync(32, new SaveSettlementCompanyPeriodRequest(
            null, 1, "PERIODO SEMANAL", 1850, 5, 20, DateTime.Today, DateTime.Today.AddDays(6), 0, 0, 1, "SEMANAL"), "ADMIN");
        invalidYear.IsSuccess.Should().BeFalse();
        invalidYear.Error.Should().Be("El ejercicio fiscal es inválido.");

        var created = await svc.SaveCompanyPeriodLegacyAsync(32, new SaveSettlementCompanyPeriodRequest(
            null, 1, "PERIODO SEMANAL 46", 2026, 11, 46, new DateTime(2026, 11, 9), new DateTime(2026, 11, 15), 1, 0, 2, "SEMANAL"), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.PeriodNumber.Should().Be(46);

        var dbPeriod = await db.SettlementCompanyPeriodRecords.FirstOrDefaultAsync(p => p.Id == created.Value.Id);
        dbPeriod.Should().NotBeNull();
        dbPeriod!.HasActiveReceipts = true;
        await db.SaveChangesAsync();

        var blockedUpdate = await svc.SaveCompanyPeriodLegacyAsync(32, new SaveSettlementCompanyPeriodRequest(
            created.Value.Id, 1, "PERIODO MODIFICADO", 2026, 11, 46, new DateTime(2026, 11, 9), new DateTime(2026, 11, 15), 1, 0, 2, "SEMANAL"), "ADMIN");
        blockedUpdate.IsSuccess.Should().BeFalse();
        blockedUpdate.Error.Should().Be("No se pueden modificar periodos con recibos activos.");

        var blockedDelete = await svc.DeleteCompanyPeriodLegacyAsync(32, created.Value.Id, "ADMIN");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.Error.Should().Be("No se pudo eliminar el periodo porque tiene recibos relacionados.");

        dbPeriod.HasActiveReceipts = false;
        await db.SaveChangesAsync();

        var successfulDelete = await svc.DeleteCompanyPeriodLegacyAsync(32, created.Value.Id, "ADMIN");
        successfulDelete.IsSuccess.Should().BeTrue();
    }
}
