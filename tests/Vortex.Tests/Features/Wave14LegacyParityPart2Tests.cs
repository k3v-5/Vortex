using System;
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
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave14LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave14Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2435ToL2496_ViaticosWarehouseLocationsTiresCfdiTripsAndYardVin_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var tr = new TravelExpenseAdvance { CompanyId = CompanyOne, Folio = "VIA-14", EmployeeId = 1, EmployeeFullName = "Carlos", RequestedAmount = 1000m, CreatedBy = "seed" };
        ctx.TravelExpenseAdvances.Add(tr);
        var stock = new WarehouseStockItem { CompanyId = CompanyOne, WarehouseStoreId = 1, ProductCode = "BAL-14", Description = "Balata", CurrentPhysicalStock = 5m, AvailableStock = 5m, CreatedBy = "seed" };
        ctx.WarehouseStockItems.Add(stock);
        var arInv = new AccountsReceivableInvoice { CompanyId = CompanyOne, InvoiceFolio = "FAC-14", CustomerId = 1, CustomerName = "Cli 14", TotalAmount = 1160m, OutstandingBalance = 1160m, CreatedBy = "seed" };
        ctx.AccountsReceivableInvoices.Add(arInv);
        var apInv = new VendorPayableInvoice { CompanyId = CompanyOne, BeneficiaryId = 1, VendorRfc = "PRO140101AAA", VendorName = "Prov 14", InvoiceSeries = "F", InvoiceFolio = "1401", IssueDate = now, DueDate = now.AddDays(15), ReceptionDate = now, TotalAmount = 500m, CurrentBalance = 500m, CreatedBy = "seed" };
        ctx.VendorPayableInvoices.Add(apInv);
        var order = new AssignmentOrder(CompanyOne, "OA", "BIT-1401", "SENCILLO", "MTY", "SLW");
        ctx.AssignmentOrders.Add(order);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. TripAdvance companion viaticos + zero tax guard + tax computation
        var taSvc = new TripAdvanceService(ctx, policy, NullLogger<TripAdvanceService>.Instance);
        (await taSvc.AssignCompanionViaticosWave14Async(CompanyOne, new CompanionViaticosWave14Request(CompanyOne, tr.Id, "Pedro Acomp", 300m))).IsSuccess.Should().BeTrue();
        var zeroErr = await taSvc.CalculateViaticosTaxWave14Async(CompanyOne, new CalculateViaticosTaxWave14Request(CompanyOne, tr.Id, 1000m, 0m));
        zeroErr.Error.Should().Be("No se Genero ningúna Impuesto");
        var taxOk = await taSvc.CalculateViaticosTaxWave14Async(CompanyOne, new CalculateViaticosTaxWave14Request(CompanyOne, tr.Id, 1000m, 16m));
        taxOk.Value!.TaxAmount.Should().Be(160m);
        taxOk.Value.TotalAuthorizedAmount.Should().Be(1160m);

        // 2. Warehouse location + Tire inspections
        var whSvc = new WarehouseInventoryService(ctx, policy);
        (await whSvc.UpdateProductShelfLocationWave14Async(CompanyOne, new UpdateProductLocationWave14Request(CompanyOne, stock.Id, "P2", "R4", "E1", "P2-R4-E1"))).IsSuccess.Should().BeTrue();
        (await ctx.WarehouseStockItems.FirstAsync(s => s.Id == stock.Id)).BinLocation.Should().Be("P2-R4-E1");

        var tireSvc = new TireManagementService(ctx, tenant, policy);
        var ins = await tireSvc.RecordTireInspectionWave14Async(CompanyOne, new TireInspectionWave14Request(CompanyOne, 77, "Insp Luis", 9.5m, 105m, true, "Corte lateral"));
        ins.IsSuccess.Should().BeTrue();
        (await tireSvc.GetLatestTireInspectionsWave14Async(CompanyOne, 77)).Value.Should().ContainSingle(x => x.HasDamage);

        // 3. Invoice AR & AP CFDI relations with empty document guard
        var invSvc = new InvoiceService(ctx, policy, Mock.Of<IPacTimbradoService>());
        (await invSvc.RelateArInvoiceCfdiWave14Async(CompanyOne, new RelateInvoiceCfdiWave14Request(CompanyOne, arInv.Id, string.Empty))).Error.Should().Be("Es necesario seleccionar un documento.");
        (await invSvc.RelateArInvoiceCfdiWave14Async(CompanyOne, new RelateInvoiceCfdiWave14Request(CompanyOne, arInv.Id, "uuid-14-ar"))).IsSuccess.Should().BeTrue();
        (await ctx.AccountsReceivableInvoices.FirstAsync(i => i.Id == arInv.Id)).FiscalUuid.Should().Be("UUID-14-AR");

        var apSvc = new VendorAccountsPayableMatchingService(ctx, policy);
        (await apSvc.RelateVendorInvoiceCfdiWave14Async(CompanyOne, new RelateInvoiceCfdiWave14Request(CompanyOne, apInv.Id, "uuid-14-ap"))).IsSuccess.Should().BeTrue();
        (await ctx.VendorPayableInvoices.FirstAsync(i => i.Id == apInv.Id)).UuidFiscal.Should().Be("UUID-14-AP");

        // 4. Trips lookup & Yard/YardAndGate VIN damage registration
        var aoSvc = new AssignmentOrderService(ctx, policy, NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.LookupTripsWave14Async(CompanyOne, null, "BIT-1401")).Value.Should().ContainSingle();

        var ymGate = new YardAndGateManagementService(ctx, policy, tenant, NullLogger<YardAndGateManagementService>.Instance);
        (await ymGate.RegisterYardVinOrDamageWave14Async(CompanyOne, new RegisterYardVinDamageWave14Request(CompanyOne, 1, "1vin1400000000099", "U-99", true, "Defensa golpeada"))).IsSuccess.Should().BeTrue();
        (await ctx.YardVehicleMovementRecords.FirstAsync(y => y.Vin == "1VIN1400000000099")).Status.Should().Be("CON_DANOS");
    }
}
