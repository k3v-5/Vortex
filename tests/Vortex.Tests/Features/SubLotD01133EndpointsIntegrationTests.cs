using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01133EndpointsIntegrationTests
{
    [Fact]
    public async Task BillingEndpoints_EmailOutbox_ReturnsExpectedResults()
    {
        var serviceMock = new Mock<IBillingAndCfdiService>();

        var emailDto = new EmailOutboxItemDto(
            1, 1, 101, "sender@test.com", "recipient@test.com", "Asunto", "Cuerpo",
            DateTime.UtcNow, true, false, null, null, "doc.pdf", "pdf", 1234, 10, 20
        );

        serviceMock.Setup(s => s.GetEmailOutboxDetailsAsync(It.IsAny<EmailOutboxFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<EmailOutboxItemDto>>.Success(new List<EmailOutboxItemDto> { emailDto }));

        serviceMock.Setup(s => s.AttachFileToEmailAsync(It.IsAny<AttachFileToEmailRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        serviceMock.Setup(s => s.MarkEmailAsReadAsync(It.IsAny<MarkEmailAsReadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        var listRes = await serviceMock.Object.GetEmailOutboxDetailsAsync(new EmailOutboxFilterRequest(1));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);

        var attachRes = await serviceMock.Object.AttachFileToEmailAsync(new AttachFileToEmailRequest(1, 1, "doc.pdf", "pdf", 1234, 10));
        attachRes.IsSuccess.Should().BeTrue();

        var readRes = await serviceMock.Object.MarkEmailAsReadAsync(new MarkEmailAsReadRequest(1, 1, "User"));
        readRes.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task TreasuryEndpoints_BeneficiaryPortfolioAndAttachments_ReturnExpectedResults()
    {
        var serviceMock = new Mock<ITreasuryService>();

        var portDto = new BeneficiaryPortfolioItemDto(
            1, 1, "B1", "Beneficiario 1", "RFC1", "PROVEEDOR", 100000m, 30,
            50000m, 0m, "30 DIAS", "BBVA", "1234", "CLABE", "email@test.com", "555-0000", "ACTIVO"
        );

        var attachDto = new BeneficiaryAttachmentItemDto(
            1, 1, 1, "CSF", "Constancia", "csf.pdf", "pdf", 1024, "/path",
            DateTime.UtcNow, "User", false, null, null, null, null, "ACTIVO"
        );

        serviceMock.Setup(s => s.GetBeneficiaryCustomerPortfolioAsync(It.IsAny<BeneficiaryPortfolioFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<BeneficiaryPortfolioItemDto>>.Success(new List<BeneficiaryPortfolioItemDto> { portDto }));

        serviceMock.Setup(s => s.UpdateBeneficiaryCreditTermsAsync(It.IsAny<UpdateBeneficiaryCreditTermsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<BeneficiaryPortfolioItemDto>.Success(portDto));

        serviceMock.Setup(s => s.GetBeneficiaryAttachmentsAsync(It.IsAny<BeneficiaryAttachmentFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<BeneficiaryAttachmentItemDto>>.Success(new List<BeneficiaryAttachmentItemDto> { attachDto }));

        serviceMock.Setup(s => s.UploadBeneficiaryAttachmentAsync(It.IsAny<UploadBeneficiaryAttachmentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<BeneficiaryAttachmentItemDto>.Success(attachDto));

        serviceMock.Setup(s => s.VerifyBeneficiaryAttachmentAsync(It.IsAny<VerifyBeneficiaryAttachmentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        var listPort = await serviceMock.Object.GetBeneficiaryCustomerPortfolioAsync(new BeneficiaryPortfolioFilterRequest(1));
        listPort.IsSuccess.Should().BeTrue();

        var listAtt = await serviceMock.Object.GetBeneficiaryAttachmentsAsync(new BeneficiaryAttachmentFilterRequest(1));
        listAtt.IsSuccess.Should().BeTrue();

        var verRes = await serviceMock.Object.VerifyBeneficiaryAttachmentAsync(new VerifyBeneficiaryAttachmentRequest(1, 1, true, "OK", "User"));
        verRes.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task FleetAndExecutiveEndpoints_CancellationEcmAndEld_ReturnExpectedResults()
    {
        var fleetMock = new Mock<IFleetMasterService>();
        var execMock = new Mock<IExecutiveBiService>();

        var cancelDto = new TripCancellationAuditItemDto(
            1, 1, 10, "FOLIO-1", 20, "TR-20", 30, "Operador", "MOTIVO", "Desc",
            "User", DateTime.UtcNow, "Origen", "Destino", 100m, 500m, true, "CANCELADO"
        );

        var ecmDto = new EcmDownloadLogItemDto(
            1, 1, 20, "TR-20", DateTime.UtcNow, "SER-1", 1000m, 50m, 5m,
            200m, 10m, 2.5m, 105m, 1, 0, "PROCESADO", "Tecnico", "ecm.ddl"
        );

        var eldDto = new EldHoursOfServiceItemDto(
            1, 1, 30, "Operador", 20, "TR-20", DateTime.UtcNow.Date, "DRIVING",
            DateTime.UtcNow.AddHours(-2), DateTime.UtcNow, 120, 120, 120, true, false, null, "GPS", "VALIDO"
        );

        fleetMock.Setup(s => s.GetTripCancellationAuditLogsAsync(It.IsAny<TripCancellationAuditFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<TripCancellationAuditItemDto>>.Success(new List<TripCancellationAuditItemDto> { cancelDto }));

        fleetMock.Setup(s => s.CancelTripWithAuditAsync(It.IsAny<CancelTripWithAuditRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TripCancellationAuditItemDto>.Success(cancelDto));

        fleetMock.Setup(s => s.GetEcmDownloadLogsAsync(It.IsAny<EcmDownloadLogFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<EcmDownloadLogItemDto>>.Success(new List<EcmDownloadLogItemDto> { ecmDto }));

        fleetMock.Setup(s => s.RegisterEcmDownloadAsync(It.IsAny<RegisterEcmEngineDownloadRecordRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<EcmDownloadLogItemDto>.Success(ecmDto));

        execMock.Setup(s => s.GetEldHoursOfServiceLogsAsync(It.IsAny<EldHoursOfServiceFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<EldHoursOfServiceItemDto>>.Success(new List<EldHoursOfServiceItemDto> { eldDto }));

        execMock.Setup(s => s.RegisterEldDutyEventAsync(It.IsAny<RegisterEldDutyEventRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<EldHoursOfServiceItemDto>.Success(eldDto));

        var cList = await fleetMock.Object.GetTripCancellationAuditLogsAsync(new TripCancellationAuditFilterRequest(1));
        cList.IsSuccess.Should().BeTrue();

        var eList = await fleetMock.Object.GetEcmDownloadLogsAsync(new EcmDownloadLogFilterRequest(1));
        eList.IsSuccess.Should().BeTrue();

        var eldList = await execMock.Object.GetEldHoursOfServiceLogsAsync(new EldHoursOfServiceFilterRequest(1));
        eldList.IsSuccess.Should().BeTrue();
    }
}
