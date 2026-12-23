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
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01150CxpReceiptAndGateTests
{
    private static VortexDbContext CreateDb(string prefix) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid():N}")
            .Options);

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext db)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(1);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");
        return new CorporateGovernanceService(db, new Mock<ITenantPolicyProvider>().Object, tenantMock.Object, NullLogger<CorporateGovernanceService>.Instance);
    }

    private static TreasuryService CreateTreasuryService(VortexDbContext db)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(1);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");
        return new TreasuryService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            new Mock<IPacTimbradoService>().Object,
            NullLogger<TreasuryService>.Instance,
            new Mock<IValidator<CreateBankAccountRequest>>().Object,
            new Mock<IValidator<CreateBankMovementRequest>>().Object,
            new Mock<IValidator<ReconcileBankMovementRequest>>().Object,
            new Mock<IValidator<CreatePaymentComplementRequest>>().Object);
    }

    private static FleetMasterService CreateFleetService(VortexDbContext db)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(1);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");
        return new FleetMasterService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            NullLogger<FleetMasterService>.Instance,
            new Mock<IValidator<CreateUnitRequest>>().Object,
            new Mock<IValidator<UpdateUnitRequest>>().Object,
            new Mock<IValidator<CreateCompanyRequest>>().Object,
            new Mock<IValidator<UpdateCompanyRequest>>().Object);
    }

    [Fact]
    public async Task L782_BatchCxpAccounting_ShouldApplyPoliciesAndReportPartialResults()
    {
        await using var db = CreateDb("D01150_BatchCxp");
        var service = CreateGovernanceService(db);

        var okItem = await service.UpsertBatchCxpQueueItemLegacyAsync(
            new UpsertBatchCxpQueueItemLegacyRequest(1, "Prov Uno", "A", "1001", "UUID-1", "POL-1001", DateTime.UtcNow, 5000m, "tester"));
        var noPolicyItem = await service.UpsertBatchCxpQueueItemLegacyAsync(
            new UpsertBatchCxpQueueItemLegacyRequest(1, "Prov Dos", "B", "1002", "UUID-2", null, DateTime.UtcNow, 2500m, "tester"));

        var batch = await service.ProcessBatchCxpAccountingLegacyAsync(
            new ProcessBatchCxpAccountingLegacyRequest(1, new List<int> { okItem.Value!.Id, noPolicyItem.Value!.Id }, "contador"));

        batch.IsSuccess.Should().BeTrue();
        batch.Value!.TotalSelected.Should().Be(2);
        batch.Value.ProcessedSuccessCount.Should().Be(1);
        batch.Value.SummaryMessage.Should().Be("Procesamiento finalizado. 1 de 2 facturas procesadas con éxito. Revise los resultados.");
        batch.Value.Results.Should().Contain(x => x.Id == okItem.Value.Id && x.Status == "PROCESADO");
        batch.Value.Results.Should().Contain(x => x.Id == noPolicyItem.Value.Id && x.Status == "ERROR");
    }

    [Fact]
    public async Task L784_VendorReceiptVouchers_ShouldComputeTotalAndFormatPdfFileName()
    {
        await using var db = CreateDb("D01150_ReceiptVoucher");
        var service = CreateTreasuryService(db);

        var voucher = await service.UpsertVendorInvoiceReceiptVoucherLegacyAsync(
            new UpsertVendorInvoiceReceiptVoucherLegacyRequest(
                1, "CR-2026-01", "Proveedor Logistico", "MTY", DateTime.UtcNow, DateTime.UtcNow.AddDays(30), "002", 3, 10000m, 1600m, 400m, "tester"));

        voucher.IsSuccess.Should().BeTrue();
        voucher.Value!.TotalAmount.Should().Be(11200m);
        voucher.Value.PdfAttachmentFileName.Should().Be("ContraReciboCR-2026-01.pdf");

        var list = await service.ListVendorInvoiceReceiptVouchersLegacyAsync(1, "Logistico", "CR-2026");
        list.Value.Should().ContainSingle(x => x.Id == voucher.Value.Id);
    }

    [Fact]
    public async Task L785_YardGateControl_ShouldPreventDoubleCheckInAndProcessCheckOut()
    {
        await using var db = CreateDb("D01150_YardGate");
        var service = CreateFleetService(db);

        var checkIn = await service.RegisterYardGateCheckInLegacyAsync(
            new RegisterYardGateCheckInLegacyRequest(1, "ECO-77", "REM-10", "Patio Monterrey", "GATE-1", "Juan Operador", "SELL-99", null, "caseta"));
        checkIn.IsSuccess.Should().BeTrue();
        checkIn.Value!.Status.Should().Be("EN_PATIO");

        var duplicateCheckIn = await service.RegisterYardGateCheckInLegacyAsync(
            new RegisterYardGateCheckInLegacyRequest(1, "ECO-77", null, "Patio Monterrey", "GATE-2", "Juan Operador", null, null, "caseta"));
        duplicateCheckIn.IsSuccess.Should().BeFalse();
        duplicateCheckIn.ErrorCode.Should().Be("UNIT_ALREADY_IN_YARD");

        var checkOut = await service.RegisterYardGateCheckOutLegacyAsync(
            new RegisterYardGateCheckOutLegacyRequest(1, checkIn.Value.Id, null, "caseta"));
        checkOut.IsSuccess.Should().BeTrue();
        checkOut.Value!.Status.Should().Be("DESPACHADA");
        checkOut.Value.CheckOutUtc.Should().NotBeNull();
    }
}
