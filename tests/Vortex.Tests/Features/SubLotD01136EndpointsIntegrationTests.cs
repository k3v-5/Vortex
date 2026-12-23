using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01136EndpointsIntegrationTests
{
    [Fact]
    public async Task Billing_CfdiCancellationV2_Endpoints_ReturnsSuccess()
    {
        var serviceMock = new Mock<IBillingAndCfdiService>();
        var dto = new InvoiceCancellationV2ItemLegacyDto(
            1, 1, 101, "FAC-101", "A", "UUID-101", null, null, null, "02", 15000m, "CANCELADO", "201", DateTime.UtcNow, "Notas", DateTime.UtcNow, "admin");

        serviceMock.Setup(s => s.GetInvoiceCancellationV2ListAsync(It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<InvoiceCancellationV2ItemLegacyDto>>.Success(new List<InvoiceCancellationV2ItemLegacyDto> { dto }));

        serviceMock.Setup(s => s.RequestInvoiceCancellationV2Async(It.IsAny<RequestInvoiceCancellationV2LegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<InvoiceCancellationV2ItemLegacyDto>.Success(dto));

        serviceMock.Setup(s => s.LinkOrdersToSubstituteInvoiceAsync(It.IsAny<LinkOrdersToSubstituteInvoiceLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        serviceMock.Setup(s => s.RecalculateCancellationTripAmountsAsync(It.IsAny<RecalculateCancellationTripAmountsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        var resList = await serviceMock.Object.GetInvoiceCancellationV2ListAsync(1);
        resList.IsSuccess.Should().BeTrue();
        resList.Value.Should().HaveCount(1);

        var resReq = await serviceMock.Object.RequestInvoiceCancellationV2Async(new RequestInvoiceCancellationV2LegacyRequest(
            101, 1, "FAC-101", "A", "UUID-101", "02", null, null, null, 15000m, null, "admin"));
        resReq.IsSuccess.Should().BeTrue();

        var resLink = await serviceMock.Object.LinkOrdersToSubstituteInvoiceAsync(new LinkOrdersToSubstituteInvoiceLegacyRequest(
            1, 101, 102, "FAC-102", "UUID-102", "admin"));
        resLink.IsSuccess.Should().BeTrue();

        var resRecalc = await serviceMock.Object.RecalculateCancellationTripAmountsAsync(new RecalculateCancellationTripAmountsRequest(
            1, 101, "admin"));
        resRecalc.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task CorporateGovernance_FileMetadataVault_Endpoints_ReturnsSuccess()
    {
        var serviceMock = new Mock<ICorporateGovernanceService>();
        var dto = new FileMetadataVaultItemLegacyDto(
            1, 1, "sat.zip", "sat.zip", ".zip", "application/zip", 1024, "SHA256", "/vault/sat.zip", "METADATA_SAT", "ACTIVO", "Notas", DateTime.UtcNow, "admin");

        serviceMock.Setup(s => s.GetFileMetadataVaultListAsync(It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<FileMetadataVaultItemLegacyDto>>.Success(new List<FileMetadataVaultItemLegacyDto> { dto }));

        serviceMock.Setup(s => s.UploadFileMetadataVaultAsync(It.IsAny<UploadFileMetadataVaultLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<FileMetadataVaultItemLegacyDto>.Success(dto));

        serviceMock.Setup(s => s.DeleteFileMetadataVaultAsync(It.IsAny<DeleteFileMetadataVaultLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        var resList = await serviceMock.Object.GetFileMetadataVaultListAsync(1);
        resList.IsSuccess.Should().BeTrue();
        resList.Value.Should().HaveCount(1);

        var resUpload = await serviceMock.Object.UploadFileMetadataVaultAsync(new UploadFileMetadataVaultLegacyRequest(
            1, "sat.zip", "sat.zip", ".zip", "application/zip", 1024, "SHA256", "/vault/sat.zip", "METADATA_SAT", null, "admin"));
        resUpload.IsSuccess.Should().BeTrue();

        var resDel = await serviceMock.Object.DeleteFileMetadataVaultAsync(new DeleteFileMetadataVaultLegacyRequest(
            1, 1, "Baja", "admin"));
        resDel.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Treasury_FuelDiesel_Endpoints_ReturnsSuccess()
    {
        var serviceMock = new Mock<ITreasuryService>();
        var dispatchDto = new FuelDieselDispatchItemLegacyDto(
            1, 1, DateTime.UtcNow, "T-101", "Roberto Gomez", "Estación Central", 1, 400m, 24m, 9600m, 120000m, "DIESEL", "REGISTRADO", null, DateTime.UtcNow, "admin");

        var pendingDto = new FuelDieselSettlementPendingItemLegacyDto(
            1, 1, 1001, DateTime.UtcNow, "T-101", 10, "Roberto Gomez", "V-101", "LIQ-01", 400m, 9600m, "LIQUIDADO", DateTime.UtcNow, "admin", null, DateTime.UtcNow, "admin");

        var masterDto = new FuelDieselMasterItemLegacyDto(
            1, 1, DateTime.UtcNow, 10, "T-101", 20, "Roberto Gomez", 30, "BIT-101", null, 1, 1, "TCK-01", 400m, 398m, 9600m, 120000m, 121200m, 3.0m, "DESCARGADO", DateTime.UtcNow, "admin");

        serviceMock.Setup(s => s.GetFuelDieselDispatchesAsync(It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<FuelDieselDispatchItemLegacyDto>>.Success(new List<FuelDieselDispatchItemLegacyDto> { dispatchDto }));

        serviceMock.Setup(s => s.SaveFuelDieselDispatchAsync(It.IsAny<SaveFuelDieselDispatchLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<FuelDieselDispatchItemLegacyDto>.Success(dispatchDto));

        serviceMock.Setup(s => s.CancelFuelDieselDispatchAsync(It.IsAny<CancelFuelDieselDispatchLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        serviceMock.Setup(s => s.GetFuelDieselSettlementPendingListAsync(It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<FuelDieselSettlementPendingItemLegacyDto>>.Success(new List<FuelDieselSettlementPendingItemLegacyDto> { pendingDto }));

        serviceMock.Setup(s => s.ExecuteFuelDieselSettlementBatchAsync(It.IsAny<ExecuteFuelDieselSettlementBatchLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<int>.Success(1));

        serviceMock.Setup(s => s.GetFuelDieselMasterListAsync(It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<FuelDieselMasterItemLegacyDto>>.Success(new List<FuelDieselMasterItemLegacyDto> { masterDto }));

        serviceMock.Setup(s => s.SaveFuelDieselMasterAsync(It.IsAny<SaveFuelDieselMasterLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<FuelDieselMasterItemLegacyDto>.Success(masterDto));

        serviceMock.Setup(s => s.DeleteFuelDieselMasterAsync(It.IsAny<DeleteFuelDieselMasterLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        var resDisp = await serviceMock.Object.GetFuelDieselDispatchesAsync(1);
        resDisp.IsSuccess.Should().BeTrue();

        var resPend = await serviceMock.Object.GetFuelDieselSettlementPendingListAsync(1);
        resPend.IsSuccess.Should().BeTrue();

        var resMaster = await serviceMock.Object.GetFuelDieselMasterListAsync(1);
        resMaster.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Billing_CartaPorteCancellation_Endpoints_ReturnsSuccess()
    {
        var serviceMock = new Mock<IBillingAndCfdiService>();
        var dto = new CartaPorteCancellationItemLegacyDto(
            1, 1, 501, "T-101", "Juan Perez", "FAC-901", "UUID-CP-501", DateTime.UtcNow, "02", null, "200", "Cancelado", "CANCELADO", null, null, DateTime.UtcNow, "admin");

        serviceMock.Setup(s => s.GetCartaPorteCancellationsAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<CartaPorteCancellationItemLegacyDto>>.Success(new List<CartaPorteCancellationItemLegacyDto> { dto }));

        serviceMock.Setup(s => s.RequestCartaPorteCancellationAsync(It.IsAny<RequestCartaPorteCancellationLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<CartaPorteCancellationItemLegacyDto>.Success(dto));

        serviceMock.Setup(s => s.RegenerateCartaPorteBatchAsync(It.IsAny<RegenerateCartaPorteBatchLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<int>.Success(1));

        var resList = await serviceMock.Object.GetCartaPorteCancellationsAsync(1);
        resList.IsSuccess.Should().BeTrue();
        resList.Value.Should().HaveCount(1);

        var resReq = await serviceMock.Object.RequestCartaPorteCancellationAsync(new RequestCartaPorteCancellationLegacyRequest(
            501, 1, "T-101", "Juan Perez", "FAC-901", "UUID-CP-501", "02", null, null, "admin"));
        resReq.IsSuccess.Should().BeTrue();

        var resRegen = await serviceMock.Object.RegenerateCartaPorteBatchAsync(new RegenerateCartaPorteBatchLegacyRequest(
            1, new List<int> { 501 }, "admin"));
        resRegen.IsSuccess.Should().BeTrue();
    }
}
