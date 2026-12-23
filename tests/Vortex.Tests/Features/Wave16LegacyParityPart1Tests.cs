using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave16LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave16Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1298ToL1315_PayrollSavingsAdvancesCommercialCartaPorteWarehouseWorkshop_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var emp = new Employee(0, CompanyOne, "E-1601", "Hugo", null, "Silva", null, "SILH850101AAA", "SILH850101HMNL01", "OPERADOR", "h@vortex.mx", "8110002222");
        ctx.Employees.Add(emp);
        var cell = new OperationalWorkCell { CompanyId = CompanyOne, CellCode = "CEL-16", CellName = "Celula Norte", TargetDriversCapacity = 5, CreatedBy = "seed" };
        ctx.OperationalWorkCells.Add(cell);
        var sav = new EmployeeSavingsAccount { CompanyId = CompanyOne, AccountNumber = "CA-1601", EmployeeId = 1, EmployeeFullName = "Hugo Silva", EmployeeRfc = "SILH850101AAA", TotalAccumulatedSavings = 3000m, Status = "ACTIVA", CreatedBy = "seed" };
        ctx.EmployeeSavingsAccounts.Add(sav);
        var adv = new TravelExpenseAdvance { CompanyId = CompanyOne, Folio = "VIA-1601", EmployeeId = 1, EmployeeFullName = "Hugo Silva", RequestedAmount = 1500m, CreatedBy = "seed" };
        ctx.TravelExpenseAdvances.Add(adv);
        var agr = new CommercialAgreement { CompanyId = CompanyOne, AgreementFolio = "CONV-16", CustomerId = 1, CustomerName = "Cli 16", CustomerRfc = "CLI850101AAA", EffectiveStartDateUtc = DateTime.UtcNow, EffectiveEndDateUtc = DateTime.UtcNow.AddYears(1), CreatedBy = "seed" };
        ctx.CommercialAgreements.Add(agr);
        var cp = new CartaPorte31Comprobante { CompanyId = CompanyOne, Folio = "CP-16", CustomerId = 1, CustomerRfc = "CLI850101AAA", CustomerLegalName = "Cli 16", CreatedBy = "seed" };
        ctx.CartaPorteComprobantes.Add(cp);
        var stock = new WarehouseStockItem { CompanyId = CompanyOne, WarehouseStoreId = 1, ProductCode = "P-16", Description = "Filtro", CurrentPhysicalStock = 10m, AvailableStock = 10m, CreatedBy = "seed" };
        ctx.WarehouseStockItems.Add(stock);
        ctx.WorkOrderPartRequisitions.Add(new WorkOrderPartRequisition { CompanyId = CompanyOne, WorkOrderId = 1, ProductPartId = 1, ProductCode = "P-16", PartDescription = "Filtro", QuantityRequested = 2m, Status = "Pendiente", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Payroll cell/portal + Savings notification
        var paySvc = new PayrollService(ctx, policy, tenant,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.ManageWorkerPortalCellOrSchoolWave16Async(CompanyOne, new WorkerPortalCellSchoolWave16Request(CompanyOne, "CELL", emp.Id, null, cell.Id))).IsSuccess.Should().BeTrue();
        (await ctx.OperationalWorkCells.FirstAsync(c => c.Id == cell.Id)).TargetDriversCapacity.Should().Be(6);

        var savSvc = new EmployeeSavingsService(ctx, policy,
            Mock.Of<IValidator<CreateSavingsFundCycleDto>>(), Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(),
            Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(),
            Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(), Mock.Of<IValidator<CreateSavingsContributionDto>>(),
            Mock.Of<IValidator<RequestSavingsLoanDto>>(), Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(),
            Mock.Of<IValidator<DisburseSavingsLoanDto>>(), Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());
        (await savSvc.GenerateSavingsContributionNotificationWave16Async(CompanyOne, new SavingsFundNotificationWave16Request(CompanyOne, sav.Id, 500m, 600m))).IsSuccess.Should().BeTrue();

        // 2. TripAdvance duplicate productivity bonus guard
        var taSvc = new TripAdvanceService(ctx, policy, NullLogger<TripAdvanceService>.Instance);
        (await taSvc.RecordAdvanceOrBonusExpenseWave16Async(CompanyOne, new AdvanceBonusExpenseWave16Request(CompanyOne, adv.Id, "BONO", 1000m, 0m, 0m, true))).IsSuccess.Should().BeTrue();
        (await taSvc.RecordAdvanceOrBonusExpenseWave16Async(CompanyOne, new AdvanceBonusExpenseWave16Request(CompanyOne, adv.Id, "BONO", 500m, 0m, 0m, true))).Error.Should().Be("El operador ya cuenta con un bono de productividad.");

        // 3. Commercial docs, CartaPorte PDF regen, Warehouse stock dispatch, Workshop supplies
        var comSvc = new CommercialAgreementsPricingService(ctx, policy, NullLogger<CommercialAgreementsPricingService>.Instance);
        (await comSvc.ManageAgreementScheduleOrDocsWave16Async(CompanyOne, new CustomerAgreementDocFlagWave16Request(CompanyOne, agr.Id, "POD", true, true))).IsSuccess.Should().BeTrue();

        var cpSvc = new CfdiCartaPorteService(ctx, policy);
        (await cpSvc.RegenerateCartaPortePdfWave16Async(CompanyOne, new RegenerateCartaPortePdfWave16Request(CompanyOne, cp.Id, "cp16.pdf"))).IsSuccess.Should().BeTrue();

        var whSvc = new WarehouseInventoryService(ctx, policy);
        (await whSvc.DispatchOrAdjustWarehouseStockWave16Async(CompanyOne, new WarehouseProductStockDispatchWave16Request(CompanyOne, 1, null, "DISPATCH", 2m))).Error.Should().Be("Debe seleccionar un producto");
        (await whSvc.DispatchOrAdjustWarehouseStockWave16Async(CompanyOne, new WarehouseProductStockDispatchWave16Request(CompanyOne, 1, (int)stock.Id, "DISPATCH", 4m))).IsSuccess.Should().BeTrue();
        (await ctx.WarehouseStockItems.FirstAsync(s => s.Id == stock.Id)).CurrentPhysicalStock.Should().Be(6m);

        var wkSvc = new WorkshopService(ctx, policy, tenant,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(), Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(), Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(), Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(), null);
        (await wkSvc.GetPreventiveSuppliesAndPartsWave16Async(CompanyOne)).Value.Should().ContainSingle(r => r.ProductCode == "P-16");
    }
}
