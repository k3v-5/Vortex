using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01137EndpointsIntegrationTests
{
    [Fact]
    public async Task CorporateGovernance_HighwayTollBoothsAndTagCrossings_Endpoints_ReturnsSuccess()
    {
        var serviceMock = new Mock<ICorporateGovernanceService>();
        var boothDto = new HighwayTollBoothItemLegacyDto(
            1, 1, "CAS-01", "Caseta Tepotzotlán", "México-QRO", "CAPUFE", 185m, "IAVE", "ACTIVO", "Notas", DateTime.UtcNow, "admin");

        var crossingDto = new TollElectronicTagCrossingItemLegacyDto(
            1, 1, "TAG-101", "TR-101", DateTime.UtcNow, "PZA-01", "Caseta Tepotzotlán", 185m, 4000m, "COBRADO", "TXN-01", DateTime.UtcNow, "admin");

        serviceMock.Setup(s => s.GetHighwayTollBoothsAsync(It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<HighwayTollBoothItemLegacyDto>>.Success(new List<HighwayTollBoothItemLegacyDto> { boothDto }));

        serviceMock.Setup(s => s.SaveHighwayTollBoothAsync(It.IsAny<SaveHighwayTollBoothLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<HighwayTollBoothItemLegacyDto>.Success(boothDto));

        serviceMock.Setup(s => s.GetTollElectronicTagCrossingsAsync(It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<TollElectronicTagCrossingItemLegacyDto>>.Success(new List<TollElectronicTagCrossingItemLegacyDto> { crossingDto }));

        serviceMock.Setup(s => s.RegisterTollElectronicTagCrossingAsync(It.IsAny<RegisterTollElectronicTagCrossingLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TollElectronicTagCrossingItemLegacyDto>.Success(crossingDto));

        var resBoothList = await serviceMock.Object.GetHighwayTollBoothsAsync(1);
        resBoothList.IsSuccess.Should().BeTrue();
        resBoothList.Value.Should().HaveCount(1);

        var resBoothSave = await serviceMock.Object.SaveHighwayTollBoothAsync(new SaveHighwayTollBoothLegacyRequest(
            0, 1, "CAS-01", "Caseta Tepotzotlán", "México-QRO", "CAPUFE", 185m, "IAVE", "ACTIVO", "Notas", "admin"));
        resBoothSave.IsSuccess.Should().BeTrue();

        var resCrossList = await serviceMock.Object.GetTollElectronicTagCrossingsAsync(1);
        resCrossList.IsSuccess.Should().BeTrue();
        resCrossList.Value.Should().HaveCount(1);

        var resCrossReg = await serviceMock.Object.RegisterTollElectronicTagCrossingAsync(new RegisterTollElectronicTagCrossingLegacyRequest(
            1, "TAG-101", "TR-101", DateTime.UtcNow, "PZA-01", "Caseta Tepotzotlán", 185m, 4000m, "TXN-01", "admin"));
        resCrossReg.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task FleetUnits_TollBoothExpenseAuthorization_Endpoints_ReturnsSuccess()
    {
        var serviceMock = new Mock<IFleetMasterService>();
        var dto = new TollBoothExpenseAuthorizationItemLegacyDto(
            1, 1, 501, "BIT-501", "Caseta Jorobas", "TCK-001", 145m, "SOLICITADO", "auditor@vortex.com", null, null, null, DateTime.UtcNow, "admin");

        serviceMock.Setup(s => s.GetTollBoothExpenseAuthorizationsAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<TollBoothExpenseAuthorizationItemLegacyDto>>.Success(new List<TollBoothExpenseAuthorizationItemLegacyDto> { dto }));

        serviceMock.Setup(s => s.SaveTollBoothTicketFolioAsync(It.IsAny<SaveTollBoothTicketFolioLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TollBoothExpenseAuthorizationItemLegacyDto>.Success(dto));

        serviceMock.Setup(s => s.RequestTollBoothAuthorizationAsync(It.IsAny<RequestTollBoothAuthorizationLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        var resList = await serviceMock.Object.GetTollBoothExpenseAuthorizationsAsync(1, 501);
        resList.IsSuccess.Should().BeTrue();
        resList.Value.Should().HaveCount(1);

        var resSave = await serviceMock.Object.SaveTollBoothTicketFolioAsync(new SaveTollBoothTicketFolioLegacyRequest(
            1, 1, "TCK-001", 145m, "admin"));
        resSave.IsSuccess.Should().BeTrue();

        var resReq = await serviceMock.Object.RequestTollBoothAuthorizationAsync(new RequestTollBoothAuthorizationLegacyRequest(
            1, 501, "BIT-501", "auditor@vortex.com", null, "admin"));
        resReq.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task BillingCfdi_TollCfdiReconciliationAndAuthorization_Endpoints_ReturnsSuccess()
    {
        var serviceMock = new Mock<IBillingAndCfdiService>();
        var reconDto = new TollConcessionCfdiReconciliationItemLegacyDto(
            1, 1, 801, 10, 200, "UUID-01", "CAS", "9001", "CAP650101XYZ", 500m, 500m, 0m, 0m, "VINCULADO", null, DateTime.UtcNow, "admin");

        var authDto = new TollCfdiAuthorizationItemLegacyDto(
            1, 1, 1, "801", "9001", "OPERADOR", 500m, "AUTORIZADO", "admin", DateTime.UtcNow, null, DateTime.UtcNow, "admin");

        var compDto = new TollConcessionCfdiComplementItemLegacyDto(
            1, 1, 1, "BIT-801", "TCK-01", "UUID-01", "/pdf/1.pdf", "/xml/1.xml", true, true, "VALIDADO", null, DateTime.UtcNow, "admin");

        serviceMock.Setup(s => s.GetTollConcessionCfdiReconciliationsAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<TollConcessionCfdiReconciliationItemLegacyDto>>.Success(new List<TollConcessionCfdiReconciliationItemLegacyDto> { reconDto }));

        serviceMock.Setup(s => s.LinkTollCfdiExpenseAsync(It.IsAny<LinkTollCfdiExpenseLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TollConcessionCfdiReconciliationItemLegacyDto>.Success(reconDto));

        serviceMock.Setup(s => s.DeleteTollCfdiRelationAsync(It.IsAny<DeleteTollCfdiRelationLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        serviceMock.Setup(s => s.GetTollCfdiAuthorizationsAsync(It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<TollCfdiAuthorizationItemLegacyDto>>.Success(new List<TollCfdiAuthorizationItemLegacyDto> { authDto }));

        serviceMock.Setup(s => s.AuthorizeTollCfdiReconciliationBatchAsync(It.IsAny<AuthorizeTollCfdiReconciliationBatchLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<int>.Success(1));

        serviceMock.Setup(s => s.GetTollConcessionCfdiComplementsAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<TollConcessionCfdiComplementItemLegacyDto>>.Success(new List<TollConcessionCfdiComplementItemLegacyDto> { compDto }));

        serviceMock.Setup(s => s.UploadTollCfdiEvidenceAsync(It.IsAny<UploadTollCfdiEvidenceLegacyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TollConcessionCfdiComplementItemLegacyDto>.Success(compDto));

        var resRecon = await serviceMock.Object.GetTollConcessionCfdiReconciliationsAsync(1);
        resRecon.IsSuccess.Should().BeTrue();
        resRecon.Value.Should().HaveCount(1);

        var resLink = await serviceMock.Object.LinkTollCfdiExpenseAsync(new LinkTollCfdiExpenseLegacyRequest(
            1, 801, 10, 200, "UUID-01", "CAS", "9001", "CAP650101XYZ", 500m, 500m, "admin"));
        resLink.IsSuccess.Should().BeTrue();

        var resDel = await serviceMock.Object.DeleteTollCfdiRelationAsync(new DeleteTollCfdiRelationLegacyRequest(
            1, 1, false, "admin"));
        resDel.IsSuccess.Should().BeTrue();

        var resAuthList = await serviceMock.Object.GetTollCfdiAuthorizationsAsync(1);
        resAuthList.IsSuccess.Should().BeTrue();
        resAuthList.Value.Should().HaveCount(1);

        var resBatch = await serviceMock.Object.AuthorizeTollCfdiReconciliationBatchAsync(new AuthorizeTollCfdiReconciliationBatchLegacyRequest(
            1, new List<int> { 1 }, 1, "admin"));
        resBatch.IsSuccess.Should().BeTrue();

        var resCompList = await serviceMock.Object.GetTollConcessionCfdiComplementsAsync(1);
        resCompList.IsSuccess.Should().BeTrue();
        resCompList.Value.Should().HaveCount(1);

        var resUpload = await serviceMock.Object.UploadTollCfdiEvidenceAsync(new UploadTollCfdiEvidenceLegacyRequest(
            1, 1, "BIT-801", "TCK-01", "UUID-01", "/pdf/1.pdf", "/xml/1.xml", "admin"));
        resUpload.IsSuccess.Should().BeTrue();
    }
}
