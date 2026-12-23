using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave12LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave12Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2044ToL2100_TripAdvanceDepositGuardApClosedPeriodPayrollMultiIncidents_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var adv = new TripAdvanceRequest { CompanyId = CompanyOne, AdvanceFolio = "LIQ-12", AssignmentOrderId = 1, AssignmentOrderFolio = "OA-12", OperatorName = "Juan", TotalRequestedAmount = 1000m, CreatedBy = "seed" };
        ctx.TripAdvanceRequests.Add(adv);
        var vInv = new VendorPayableInvoice { CompanyId = CompanyOne, BeneficiaryId = 1, VendorRfc = "PROV120101AAA", VendorName = "Prov 12", InvoiceSeries = "F", InvoiceFolio = "1201", IssueDate = now, DueDate = now.AddDays(30), ReceptionDate = now, Subtotal = 1000m, TotalAmount = 1160m, CurrentBalance = 1160m, CreatedBy = "seed" };
        ctx.VendorPayableInvoices.Add(vInv);
        var po = new PurchaseOrder(CompanyOne, "OC-12", 1, "Prov 12", 1, "Sol", 1, "Alm", "MTY", "MXN", "Obs", "seed");
        ctx.PurchaseOrders.Add(po);
        var emp = new Employee(0, CompanyOne, "E-1201", "Pedro", null, "Gomez", null, "GOMP850101AAA", "GOMP850101HMNL", "OPERADOR", "p@vortex.mx", "8112223333");
        ctx.Employees.Add(emp);
        var order = new AssignmentOrder(CompanyOne, "OA", "BIT-1201", "SENCILLO", "MTY", "LAREDO");
        ctx.AssignmentOrders.Add(order);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Trip Advance cancellation blocked if deposit linked; rounding exception works
        var taSvc = new TripAdvanceService(ctx, policy, NullLogger<TripAdvanceService>.Instance);
        var depErr = await taSvc.CancelOrDeauthorizeLiquidationWave12Async(CompanyOne, new CancelTripLiquidationWave12Request(CompanyOne, adv.Id, "Error", false, true));
        depErr.IsSuccess.Should().BeFalse();
        depErr.Error.Should().Be("No se puede Cancelar la liquidiacion ya tiene Deposito.");
        (await taSvc.RecordTripBitacoraExceptionOrRoundingWave12Async(CompanyOne, new TripBitacoraExceptionWave12Request(CompanyOne, adv.Id, "Redondeo", 5.50m))).IsSuccess.Should().BeTrue();
        (await taSvc.CancelOrDeauthorizeLiquidationWave12Async(CompanyOne, new CancelTripLiquidationWave12Request(CompanyOne, adv.Id, "Duplicada", false, false))).IsSuccess.Should().BeTrue();

        // 2. Vendor AP unlink reason + closed accounting period guard on PO invoice + complement payment
        var apSvc = new VendorAccountsPayableMatchingService(ctx, policy);
        var closedErr = await apSvc.LinkPurchaseOrderInvoiceWave12Async(CompanyOne, new LinkPurchaseOrderInvoiceWave12Request(CompanyOne, po.Id, vInv.Id, false));
        closedErr.IsSuccess.Should().BeFalse();
        closedErr.Error.Should().Contain("periodos se encuentren abiertos");

        (await apSvc.LinkPurchaseOrderInvoiceWave12Async(CompanyOne, new LinkPurchaseOrderInvoiceWave12Request(CompanyOne, po.Id, vInv.Id, true))).IsSuccess.Should().BeTrue();
        (await apSvc.ManagePurchasePaymentComplementWave12Async(CompanyOne, new ManagePurchasePaymentComplementWave12Request(CompanyOne, vInv.Id, "REP-12", 1160m))).IsSuccess.Should().BeTrue();
        (await ctx.VendorPayableInvoices.FirstAsync(v => v.Id == vInv.Id)).Status.Should().Be("PAID");
        (await apSvc.UnlinkOrRemoveVendorInvoiceWithReasonWave12Async(CompanyOne, new VendorInvoiceUnlinkReasonWave12Request(CompanyOne, vInv.Id, "Error captura"))).IsSuccess.Should().BeTrue();

        // 3. Payroll multi-incidents add & delete + operator trip wage
        var paySvc = new PayrollService(ctx, policy, tenant,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        var addInc = await paySvc.ManagePayrollMultipleIncidentsWave12Async(CompanyOne, new ManagePayrollMultiIncidentsWave12Request(CompanyOne, emp.Id, "FALTA", now, now, 500m, "Ausencia"));
        addInc.Value.Should().Be("Se guardó correctamente la incidencia");
        var incId = (await ctx.Set<EmployeeIncident>().FirstAsync(i => i.EmployeeId == emp.Id)).Id;
        var delInc = await paySvc.ManagePayrollMultipleIncidentsWave12Async(CompanyOne, new ManagePayrollMultiIncidentsWave12Request(CompanyOne, emp.Id, "FALTA", now, now, 0m, "", true, incId));
        delInc.Value.Should().Be("Se eliminó correctamente la incidencia");
        (await paySvc.UpdateOperatorTripWageWave12Async(CompanyOne, new UpdateOperatorTripWageWave12Request(CompanyOne, order.Id, 4500m))).IsSuccess.Should().BeTrue();
    }
}
