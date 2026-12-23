using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01114VacationFuelManeuversTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(0);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);
        db.Companies.AddRange(
            new Company(CompanyOne, "Empresa 1 SA de CV", "Empresa 1", "E1010101AAA", "EMP1"),
            new Company(CompanyTwo, "Empresa 2 SA de CV", "Empresa 2", "E2020202BBB", "EMP2"));
        db.SaveChanges();
        return db;
    }

    private static VacationNonTakenLegacyService CreateNonTakenService(VortexDbContext db) =>
        new(db, new SaveVacationNonTakenPayrollRequestValidator());

    private static FuelVoucherLegacyService CreateFuelService(VortexDbContext db) =>
        new(
            db,
            new SaveFuelVoucherLegacyRequestValidator(),
            new SaveFuelVoucherV2LegacyRequestValidator(),
            new SaveExternalFuelVoucherLegacyRequestValidator());

    private static ManeuverVoucherLegacyService CreateManeuverService(VortexDbContext db) =>
        new(
            db,
            new SaveFieldManeuverVoucherLegacyRequestValidator(),
            new SaveYardContainerManeuverVoucherRequestValidator());

    [Fact]
    public async Task L566_AbcVacacionesNoTomadas_ShouldEnforceRemainingDaysPayrollPeriodicityAndLockGuards()
    {
        await using var db = CreateDb("D01114_VacNoTomadas");
        var emp = new Employee(0, CompanyOne, "EMP-566", "Laura", null, "Mendez", null, "MEL900101AA1", "MEL900101MDFRN01", "ADMIN", "l@vortex.mx", "5511223344");
        db.Employees.Add(emp);
        await db.SaveChangesAsync();
        db.EmployeeEmployments.Add(new EmployeeEmployment(emp.Id, new DateTime(2021, 1, 1), "RH", "ADMIN", "INDETERMINADO", "DIURNA", "SEMANAL", 1000m, 30000m, 7000m, 0m, "BBVA", "111", "111"));

        var vacPeriod = new VacationFiscalPeriodCatalog { CompanyId = CompanyOne, StartYear = 2025, EndYear = 2026, PeriodLabel = "2025-2026" };
        db.VacationFiscalPeriodCatalogs.Add(vacPeriod);
        await db.SaveChangesAsync();
        db.EmployeeVacationPeriodBalances.Add(new EmployeeVacationPeriodBalance
        {
            CompanyId = CompanyOne, EmployeeId = emp.Id, VacationPeriodId = vacPeriod.Id,
            EntitledDays = 14, RemainingBalanceDays = 6m
        });

        var payPeriodMonthly = new PayrollCompanyPeriodLegacyRecord
        {
            CompanyId = CompanyOne, Periodo = "MEN-06", TipoPeriodoNombre = "MENSUAL",
            FechaInicio = new DateTime(2026, 6, 1), FechaFin = new DateTime(2026, 6, 30), FechaPago = new DateTime(2026, 6, 30)
        };
        var payPeriodWeeklyLocked = new PayrollCompanyPeriodLegacyRecord
        {
            CompanyId = CompanyOne, Periodo = "SEM-20", TipoPeriodoNombre = "SEMANAL",
            FechaInicio = new DateTime(2026, 5, 11), FechaFin = new DateTime(2026, 5, 17), FechaPago = new DateTime(2026, 5, 17),
            HasAuthorizedOrPaidReceipts = true
        };
        var payPeriodWeeklyOpen = new PayrollCompanyPeriodLegacyRecord
        {
            CompanyId = CompanyOne, Periodo = "SEM-27", TipoPeriodoNombre = "SEMANAL",
            FechaInicio = new DateTime(2026, 7, 1), FechaFin = new DateTime(2026, 7, 7), FechaPago = new DateTime(2026, 7, 7),
            HasAuthorizedOrPaidReceipts = false
        };
        db.PayrollCompanyPeriodLegacyRecords.AddRange(payPeriodMonthly, payPeriodWeeklyLocked, payPeriodWeeklyOpen);
        await db.SaveChangesAsync();
        db.PayrollCompanyPeriodConfigRecords.AddRange(
            new PayrollCompanyPeriodConfigRecord { CompanyId = CompanyOne, CompanyPeriodId = payPeriodMonthly.Id, PeriodicidadPago = "MENSUAL" },
            new PayrollCompanyPeriodConfigRecord { CompanyId = CompanyOne, CompanyPeriodId = payPeriodWeeklyLocked.Id, PeriodicidadPago = "SEMANAL" },
            new PayrollCompanyPeriodConfigRecord { CompanyId = CompanyOne, CompanyPeriodId = payPeriodWeeklyOpen.Id, PeriodicidadPago = "SEMANAL" });
        await db.SaveChangesAsync();

        var svc = CreateNonTakenService(db);

        var exceed = await svc.SaveAsync(new SaveVacationNonTakenPayrollRequest(CompanyOne, emp.Id, vacPeriod.Id, new DateTime(2026, 7, 5), 10));
        exceed.ErrorCode.Should().Be("DAYS_EXCEED_REMAINING");

        var noPeriod = await svc.SaveAsync(new SaveVacationNonTakenPayrollRequest(CompanyOne, emp.Id, vacPeriod.Id, new DateTime(2026, 8, 15), 2));
        noPeriod.ErrorCode.Should().Be("PAYROLL_PERIOD_NOT_FOUND");

        var wrongFreq = await svc.SaveAsync(new SaveVacationNonTakenPayrollRequest(CompanyOne, emp.Id, vacPeriod.Id, new DateTime(2026, 6, 15), 2));
        wrongFreq.ErrorCode.Should().Be("PAYROLL_PERIOD_PERIODICITY_MISMATCH");

        var locked = await svc.SaveAsync(new SaveVacationNonTakenPayrollRequest(CompanyOne, emp.Id, vacPeriod.Id, new DateTime(2026, 5, 15), 2));
        locked.ErrorCode.Should().Be("PAYROLL_PERIOD_LOCKED");

        var ok = await svc.SaveAsync(new SaveVacationNonTakenPayrollRequest(CompanyOne, emp.Id, vacPeriod.Id, new DateTime(2026, 7, 5), 4, 0m, "Finiquito parcial", "rh.admin"));
        ok.IsSuccess.Should().BeTrue();
        ok.Value!.BasePayAmount.Should().Be(4000m);
        ok.Value.VacationBonusAmount.Should().Be(1000m);
        ok.Value.TotalPaidAmount.Should().Be(5000m);

        var summaryAfter = await svc.GetWorkerSummaryAsync(CompanyOne, emp.Id, vacPeriod.Id);
        summaryAfter.Value!.RemainingDays.Should().Be(2m);
        summaryAfter.Value.NonTakenPaidDays.Should().Be(4);

        var del = await svc.DeleteAsync(new DeleteVacationNonTakenPayrollRequest(CompanyOne, ok.Value.Id, "rh.admin"));
        del.IsSuccess.Should().BeTrue();
        (await svc.GetWorkerSummaryAsync(CompanyOne, emp.Id, vacPeriod.Id)).Value!.RemainingDays.Should().Be(6m);
    }

    [Fact]
    public async Task L567_AbcValeDiesel_ShouldEnforceCompanyRulesOdometerTankCapacityTaxesAndActions()
    {
        await using var db = CreateDb("D01114_ValeDiesel");
        var unit = new Unit(0, "T-501", "VIN501", "PLC501", "KENWORTH", 2025, "TRACTOCAMION", CompanyOne);
        var utilityUnit = new Unit(0, "U-10", "VIN10", "PLC10", "NISSAN", 2024, "UTILITARIO", CompanyOne);
        var warehouse = new WarehouseStore { CompanyId = CompanyOne, Code = "ALM-DIE", Name = "Autoconsumo Matriz", IsActive = true };
        var oa = new AssignmentOrder(CompanyOne, "OA", "OA-501", "SENCILLO", "MTY", "GDL");
        db.Units.AddRange(unit, utilityUnit);
        db.WarehouseStores.Add(warehouse);
        db.AssignmentOrders.Add(oa);
        db.FuelDieselCostPriceRecords.Add(new FuelDieselCostPriceRecord { CompanyId = CompanyOne, FuelType = "DIESEL", InteriorCost = 23.50m, BorderCost = 21.00m, PriceDate = new DateTime(2026, 6, 1) });
        db.TaxFuelIepsCostParameters.Add(new TaxFuelIepsCostParameter
        {
            CompanyId = CompanyOne, FuelTypeId = 1, FuelTypeDescription = "DIESEL",
            DecreeDateUtc = new DateTime(2026, 6, 1), EffectiveStartDateUtc = new DateTime(2026, 6, 1), EffectiveEndDateUtc = new DateTime(2026, 12, 31),
            QuotaAmountPerLiter = 0.60m
        });
        db.CompanyParameterSettings.AddRange(
            new CompanyParameterSetting { CompanyId = CompanyOne, ParameterKey = "NO_PERMITIR_COLOCAR_TANQUE_LLENO_EN_VALES_EXTERNOS", ParameterName = "No full tank", ParameterValue = "1" },
            new CompanyParameterSetting { CompanyId = CompanyOne, ParameterKey = "NO_EDITAR_PRECIO_DIESEL_VALE_AUTOCONSUMO", ParameterName = "Lock diesel price", ParameterValue = "1" });
        await db.SaveChangesAsync();
        db.UnitSpecifications.Add(new UnitSpecification { UnitId = unit.Id, FuelTankCapacityLiters = 700m });
        await db.SaveChangesAsync();

        var svc = CreateFuelService(db);

        var noFullExt = await svc.SaveCompleteOrSimpleAsync(new SaveFuelVoucherLegacyRequest(
            0, CompanyOne, null, "COMPLETO", null, oa.Id, oa.Folio, unit.Id, "T-501", null, 1, "Operador", null, null,
            new DateTime(2026, 6, 10), false, true, false, null, 10, null, 200m, 24m, null, null, 1000m, 1500m, 0m, 0m, true,
            null, null, 0m, 0m, null, 0m, 0m, false, 0m, 0m, true, false, "despacho"));
        noFullExt.ErrorCode.Should().Be("FULL_TANK_NOT_ALLOWED_EXTERNAL");

        var missingBitacora = await svc.SaveCompleteOrSimpleAsync(new SaveFuelVoucherLegacyRequest(
            0, CompanyOne, null, "COMPLETO", null, null, null, unit.Id, "T-501", null, 1, "Operador", null, null,
            new DateTime(2026, 6, 10), true, false, false, null, null, warehouse.Id, 200m, 99m, null, null, 1000m, 1500m, 0m, 0m, true,
            null, null, 0m, 0m, null, 0m, 0m, false, 0m, 0m, true, false, "despacho"));
        missingBitacora.ErrorCode.Should().Be("BITACORA_REQUIRED");

        var exceedTank = await svc.SaveCompleteOrSimpleAsync(new SaveFuelVoucherLegacyRequest(
            0, CompanyOne, null, "COMPLETO", null, oa.Id, oa.Folio, unit.Id, "T-501", null, 1, "Operador", null, null,
            new DateTime(2026, 6, 10), true, true, false, null, null, warehouse.Id, 750m, 23m, null, null, 1000m, 1500m, 0m, 0m, true,
            null, null, 0m, 0m, null, 0m, 0m, false, 0m, 0m, true, false, "despacho"));
        exceedTank.ErrorCode.Should().Be("EXCEEDS_TANK_CAPACITY");

        var ok = await svc.SaveCompleteOrSimpleAsync(new SaveFuelVoucherLegacyRequest(
            0, CompanyOne, null, "COMPLETO", null, oa.Id, oa.Folio, unit.Id, "T-501", null, 1, "Operador", null, null,
            new DateTime(2026, 6, 10), true, true, false, "Carga patio", null, warehouse.Id, 400m, 99m, 16m, null, 1000m, 2200m, 100m, 110m, false,
            null, warehouse.Id, 20m, 15m, null, 0m, 0m, true, 400m, 1200m, true, false, "despacho"));
        ok.IsSuccess.Should().BeTrue();
        ok.Value!.DieselUnitPrice.Should().Be(23.50m);
        ok.Value.DieselSubtotal.Should().Be(9400m);
        ok.Value.DieselIepsAmount.Should().Be(240m);
        ok.Value.DieselIvaAmount.Should().Be(1504m);
        ok.Value.YieldKmPerLiter.Should().Be(3.0m);
        ok.Value.ResetYieldKmPerLiter.Should().Be(3.0m);

        var utilityOk = await svc.SaveCompleteOrSimpleAsync(new SaveFuelVoucherLegacyRequest(
            0, CompanyOne, null, "SIMPLE", null, null, null, utilityUnit.Id, "U-10", null, 1, "Mensajero", null, null,
            new DateTime(2026, 6, 11), true, false, false, null, null, warehouse.Id, 40m, 0m, 16m, null, 0m, 500m, 0m, 0m, true,
            null, null, 0m, 0m, null, 0m, 0m, false, 0m, 0m, false, false, "despacho"));
        utilityOk.IsSuccess.Should().BeTrue();

        var badOdo = await svc.SaveCompleteOrSimpleAsync(new SaveFuelVoucherLegacyRequest(
            0, CompanyOne, null, "COMPLETO", null, oa.Id, oa.Folio, unit.Id, "T-501", null, 1, "Operador", null, null,
            new DateTime(2026, 6, 12), true, false, false, null, null, warehouse.Id, 100m, 0m, null, null, 2200m, 2100m, 0m, 0m, false,
            null, null, 0m, 0m, null, 0m, 0m, false, 0m, 0m, false, false, "despacho"));
        badOdo.ErrorCode.Should().Be("ODOMETER_LESS_THAN_PREVIOUS");

        var ret = await svc.RetransmitAsync(new FuelVoucherActionRequest(CompanyOne, ok.Value.Id, null, "despacho"));
        ret.Value!.RetransmittedCount.Should().Be(1);
        var rmCargo = await svc.RemoveOperatorChargeAsync(new FuelVoucherActionRequest(CompanyOne, ok.Value.Id, null, "supervisor"));
        rmCargo.Value!.OperatorChargeRemoved.Should().BeTrue();
        var cancelled = await svc.CancelAsync(new FuelVoucherActionRequest(CompanyOne, ok.Value.Id, "Error captura", "supervisor"));
        cancelled.Value!.Status.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task L568_L569_AbcValeDiesel2AndExterno_ShouldEnforceCardLockAndInvoiceSettlementGuards()
    {
        await using var db = CreateDb("D01114_Vale2AndExterno");
        db.FuelDieselCostPriceRecords.Add(new FuelDieselCostPriceRecord { CompanyId = CompanyOne, FuelType = "DIESEL", InteriorCost = 24.00m, BorderCost = 21.50m, PriceDate = new DateTime(2026, 6, 1) });
        await db.SaveChangesAsync();
        var svc = CreateFuelService(db);

        var v2 = await svc.SaveV2Async(new SaveFuelVoucherV2LegacyRequest(
            0, CompanyOne, null, null, null, "ECO-20", null, "Juan", 15, null, null,
            new DateTime(2026, 6, 10), false, false, 150m, null, 100m, 550m, "V2", "ops"));
        v2.IsSuccess.Should().BeTrue();
        v2.Value!.DieselUnitPrice.Should().Be(24.00m);
        (await svc.VerifyV2EditableAsync(CompanyOne, v2.Value.Id)).Value!.IsEditable.Should().BeTrue();

        var aux = await db.FuelVoucherAuxiliaryFuelsDetails.FirstAsync(a => a.VoucherMasterId == v2.Value.Id);
        aux.CardAuthorizationDateUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        (await svc.VerifyV2EditableAsync(CompanyOne, v2.Value.Id)).Value!.IsEditable.Should().BeFalse();

        var ext = await svc.SaveExternalAsync(new SaveExternalFuelVoucherLegacyRequest(
            0, CompanyOne, null, 77, "Permisionario Norte", 88, "EXT-01", "PLA-01", "Op Externo",
            null, null, null, null, null, new DateTime(2026, 6, 10), false, false,
            15, null, 100m, 23m, 5000m, 10m, 14m, null, 15, 0m, 0m, null, "Carga socio", "ops"));
        ext.IsSuccess.Should().BeTrue();

        var partnerRow = await db.FuelVoucherExternalPartnerDetails.FirstAsync(p => p.VoucherMasterId == ext.Value!.Id);
        partnerRow.IsReconciledToInvoice = true;
        await db.SaveChangesAsync();
        (await svc.DeleteExternalAsync(new FuelVoucherActionRequest(CompanyOne, ext.Value!.Id))).ErrorCode.Should().Be("VOUCHER_INVOICED");

        partnerRow.IsReconciledToInvoice = false;
        partnerRow.IsSettledInOwnerLiquidation = true;
        await db.SaveChangesAsync();
        (await svc.DeleteExternalAsync(new FuelVoucherActionRequest(CompanyOne, ext.Value.Id))).ErrorCode.Should().Be("VOUCHER_SETTLED");

        partnerRow.IsSettledInOwnerLiquidation = false;
        await db.SaveChangesAsync();
        var auth = await svc.AuthorizeExternalAsync(new FuelVoucherActionRequest(CompanyOne, ext.Value.Id, null, "auditor"));
        auth.Value!.Status.Should().Be("AUTORIZADO");
        (await svc.AuthorizeExternalAsync(new FuelVoucherActionRequest(CompanyOne, ext.Value.Id, null, "auditor"))).ErrorCode.Should().Be("ALREADY_AUTHORIZED");
    }

    [Fact]
    public async Task L570_L571_AbcValeManiobraAndValeManiobras_ShouldVerifySaveAndBlockDeleteWhenReconciled()
    {
        await using var db = CreateDb("D01114_Maniobras");
        db.FuelStationConvenios.Add(new FuelStationConvenio { CompanyId = CompanyOne, StationCode = "PROV-M", Name = "Maniobras Monterrey", IsActive = true });
        await db.SaveChangesAsync();
        var svc = CreateManeuverService(db);

        var defVendor = await svc.GetDefaultFieldVendorAsync(CompanyOne);
        defVendor.Value!.DefaultVendorName.Should().Be("Maniobras Monterrey");

        var field = await svc.SaveFieldVoucherAsync(new SaveFieldManeuverVoucherLegacyRequest(
            0, CompanyOne, defVendor.Value.DefaultVendorId, defVendor.Value.DefaultVendorName, true, 12, "OA-12", 1, "T-01",
            5, "Pedro Lopez", null, null, new DateTime(2026, 6, 15), 1850m, "MTY", "Patio Fiscal", "despacho"));
        field.IsSuccess.Should().BeTrue();
        (await svc.VerifyFieldVoucherEditableAsync(CompanyOne, field.Value!.Id)).Value!.IsEditable.Should().BeTrue();
        (await svc.NotifyFieldVoucherAsync(CompanyOne, field.Value.Id, "despacho")).IsSuccess.Should().BeTrue();

        var cont1 = await svc.SaveContainerVoucherAsync(new SaveYardContainerManeuverVoucherRequest(
            0, CompanyOne, null, null, null, "BKG-900", "MSCU1234567", "S1,S2", new DateTime(2026, 6, 14),
            new DateTime(2026, 6, 15), defVendor.Value.DefaultVendorId, "Maniobras Monterrey", "Op Patio", "Sello completo", "ops"));
        cont1.IsSuccess.Should().BeTrue();
        cont1.Value!.ContainerNumber.Should().Be("MSCU1234567");

        db.YardContainerManeuverInvoiceLinks.Add(new YardContainerManeuverInvoiceLink
        {
            CompanyId = CompanyOne, YardContainerManeuverVoucherId = cont1.Value.Id,
            CustomerInvoiceId = 500, InvoiceFolio = "FAC-500", MatchedAmount = 1850m
        });
        await db.SaveChangesAsync();

        var blockedDel = await svc.DeleteContainerVoucherAsync(new DeleteYardContainerManeuverVoucherRequest(CompanyOne, cont1.Value.Id, "ops"));
        blockedDel.ErrorCode.Should().Be("MANEUVER_VOUCHER_RECONCILED");

        var cont2 = await svc.SaveContainerVoucherAsync(new SaveYardContainerManeuverVoucherRequest(
            0, CompanyOne, null, null, null, "BKG-901", "CMAU7654321", "S9", null,
            new DateTime(2026, 6, 15), defVendor.Value.DefaultVendorId, "Maniobras Monterrey", null, null, "ops"));
        (await svc.DeleteContainerVoucherAsync(new DeleteYardContainerManeuverVoucherRequest(CompanyOne, cont2.Value!.Id, "ops"))).IsSuccess.Should().BeTrue();
    }
}
