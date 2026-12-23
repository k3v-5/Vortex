using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave11LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave11Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1948ToL2043_HealthMobileOrdersViaticosTiresModemTracking_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        ctx.EmployeeMedicalHistories.Add(new EmployeeMedicalHistoryRecord { CompanyId = CompanyOne, EmployeeId = 1, EmployeeName = "Mario", CreatedBy = "seed" });
        var mob = new MobileTelephonyAssignment { CompanyId = CompanyOne, AssignmentFolio = "TEL-11", EmployeeFullName = "Mario", DeviceModelAndImei = "Samsung 359999000111222" };
        ctx.MobileTelephonyAssignments.Add(mob);
        var emp = new Employee(0, CompanyOne, "E-1101", "Mario", null, "Lopez", null, "LOPM850101AAA", "LOPM850101HMNL", "OPERADOR", "m@vortex.mx", "8111111111");
        ctx.Employees.Add(emp);
        var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-1101", OriginLocationName = "MTY", DestinationLocationName = "LAREDO", CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(order);
        var exp = new TripExpenseVoucherExpense { CompanyId = CompanyOne, TripAdvanceRequestId = 5, ExpenseCategory = "ALIMENTOS", SubtotalAmount = 100m, TotalAmount = 100m, CreatedBy = "seed" };
        ctx.TripExpenseVouchers.Add(exp);
        var tire = new TireAsset { CompanyId = CompanyOne, TireCode = "LL-11", SerialNumber = "DOT-11", PurchaseDateUtc = now, CreatedBy = "seed" };
        ctx.TireAssets.Add(tire);
        var unit = new Unit(0, "U-1101", "1VIN1101000000001", "P-1101", "KENWORTH", 2025, "TRACTOCAMION", CompanyOne);
        ctx.Units.Add(unit);
        var assign = new AssignmentOrder(CompanyOne, "OA", "BIT-1101", "SENCILLO", "MTY", "LAREDO");
        ctx.AssignmentOrders.Add(assign);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Occupational health & prescriptions
        var ohSvc = new OccupationalHealthService(ctx, policy,
            Mock.Of<IValidator<CreateDriverMedicalExamDto>>(), Mock.Of<IValidator<AddMedicalExamCriterionDto>>(),
            Mock.Of<IValidator<CreateDrugAlcoholTestDto>>(), Mock.Of<IValidator<CreateOccupationalDisabilityDto>>(),
            Mock.Of<IValidator<AuthorizeDisabilityDto>>(), Mock.Of<IValidator<CreateFatigueAssessmentDto>>(),
            Mock.Of<IValidator<CreateConsultationPrescriptionDto>>());
        (await ohSvc.GetMedicalHistoriesPickWave11Async(CompanyOne)).Value.Should().ContainSingle();
        (await ohSvc.AddMedicalPrescriptionWave11Async(CompanyOne, new AddMedicalPrescriptionWave11Request(CompanyOne, 1, "Paracetamol", "500mg c/8h"))).IsSuccess.Should().BeTrue();

        // 2. Mobile IMEI empty guard + remove
        var mobSvc = new MobileTelephonyService(ctx, tenant, policy, NullLogger<MobileTelephonyService>.Instance);
        var imeiEmpty = await mobSvc.RemoveAppImeiAssignmentsWave11Async(CompanyOne, new RemoveAppImeiAssignmentsWave11Request(CompanyOne, new List<int>()));
        imeiEmpty.IsSuccess.Should().BeFalse();
        imeiEmpty.Error.Should().Contain("Seleccione almenos un registro");
        (await mobSvc.RemoveAppImeiAssignmentsWave11Async(CompanyOne, new RemoveAppImeiAssignmentsWave11Request(CompanyOne, new List<int> { mob.Id }))).Value.Should().Be(1);

        // 3. Payroll contact update + FreightOrder charges & total recalculation
        var paySvc = new PayrollService(ctx, policy, tenant,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.UpdateWorkerContactWave11Async(CompanyOne, new UpdateWorkerContactWave11Request(CompanyOne, emp.Id, "8188889999", "mario@vortex.mx"))).IsSuccess.Should().BeTrue();

        var foSvc = new FreightOrderService(ctx, policy);
        var chg = await foSvc.ManageOrderChargeWave11Async(CompanyOne, new ManageOrderChargeWave11Request(CompanyOne, order.Id, null, "FLETE", "Flete Base", 1000m, 16m, 4m));
        chg.Value!.TotalAmount.Should().Be(1120m);
        (await ctx.CustomerFreightOrders.FirstAsync(o => o.Id == order.Id)).TotalAmount.Should().Be(1120m);

        // 4. Viaticos tax guard + apply, Tire retread, Modem GPS, Assignment status localization guard
        var taSvc = new TripAdvanceService(ctx, policy, NullLogger<TripAdvanceService>.Instance);
        (await taSvc.ApplyOrDeleteViaticosTaxWave11Async(CompanyOne, new ApplyViaticosTaxWave11Request(CompanyOne, null, 100m))).Error.Should().Be("Debe seleccionar un Comprobante.");
        (await taSvc.ApplyOrDeleteViaticosTaxWave11Async(CompanyOne, new ApplyViaticosTaxWave11Request(CompanyOne, exp.Id, 200m, 0.16m))).Value.Should().Be(232m);

        var flSvc = new FleetMasterService(ctx, policy, tenant, NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await flSvc.SelectUsedTireForRetreadWave11Async(CompanyOne, new SelectUsedTireForRetreadWave11Request(CompanyOne, tire.Id, 1, "Bandag"))).IsSuccess.Should().BeTrue();
        (await flSvc.UpdateUnitModemGpsWave11Async(CompanyOne, new UpdateUnitModemGpsWave11Request(CompanyOne, unit.Id, "SAMSARA", "GW-1101", 25.68m, -100.31m))).IsSuccess.Should().BeTrue();

        var aoSvc = new AssignmentOrderService(ctx, policy, NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.UpdateAssignmentTripStatusWave11Async(CompanyOne, new UpdateTripAssignmentStatusWave11Request(CompanyOne, assign.Id, "DETENIDO", true, null))).Error.Should().Contain("localidades");
        (await aoSvc.UpdateAssignmentTripStatusWave11Async(CompanyOne, new UpdateTripAssignmentStatusWave11Request(CompanyOne, assign.Id, "EN_RUTA"))).Value.Should().Be("El estatus ha sido actualizado");
    }
}
