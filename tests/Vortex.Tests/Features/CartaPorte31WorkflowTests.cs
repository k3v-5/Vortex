using System;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public class CartaPorte31WorkflowTests : CartaPorte31TestBase
{
    [Fact]
    public async Task FullLifecycle_DraftToValidationToPacStamping_ShouldGenerateSatDigitalSealAndUuid()
    {
        var comp = await CreateBaseComprobanteAsync(1);
        await AddBasicLocationsAsync(comp.Id);

        await _service.CreateGoodItemAsync(new AddCartaPorteGoodItemDto(
            CartaPorteComprobanteId: comp.Id,
            SatProductServiceCode: "50202200",
            Description: "Cerveza artesanal",
            Quantity: 500,
            SatUnitCode: "H87",
            UnitOfMeasure: "Pieza",
            WeightKg: 10000.0m,
            VolumeM3: 25.0m,
            PackagingTypeSat: "PX",
            IsHazardousMaterial: false,
            HazMatCode: null,
            HazMatPackagingGroup: null,
            EstimatedValueMxn: 350000.0m,
            CustomsPedimentoNumber: null,
            SectorCofepris: null,
            OriginLocationIdSat: "OR000001",
            DestinationLocationIdSat: "DE000001"
        ));

        var valRes = await _service.ValidateForStampingAsync(comp.Id);
        valRes.IsSuccess.Should().BeTrue();
        valRes.Value.Status.Should().Be(CartaPorte31Status.ValidadoListoTimbrar);

        var stampRes = await _service.StampWithPacAsync(new StampCartaPorte31Dto(
            Id: comp.Id,
            PacUsernameOrApiKey: "PAC_AUTH_TOKEN_TEST",
            StampedByUser: "TIMBRADOR_AUTORIZADO"
        ));

        stampRes.IsSuccess.Should().BeTrue();
        stampRes.Value.Status.Should().Be(CartaPorte31Status.TimbradoSat);
        stampRes.Value.PacUuid.Should().NotBeNullOrWhiteSpace();
        stampRes.Value.SatDigitalSeal.Should().NotBeNullOrWhiteSpace();
        stampRes.Value.PacCertificateNumber.Should().Be("30001000000500003416");
        stampRes.Value.QrCodeData.Should().Contain("verificacfdi.facturaelectronica.sat.gob.mx");

        var reStamp = await _service.StampWithPacAsync(new StampCartaPorte31Dto(
            Id: comp.Id,
            PacUsernameOrApiKey: "PAC_AUTH_TOKEN_TEST",
            StampedByUser: "TIMBRADOR_AUTORIZADO"
        ));
        reStamp.IsSuccess.Should().BeFalse();
        reStamp.Error.Should().Contain("ya se encuentra timbrado");
    }

    [Fact]
    public async Task CancelCartaPorte_WithReason02_ShouldGenerateCryptographicAcuseAndAuditLog()
    {
        var comp = await CreateBaseComprobanteAsync(1);
        await AddBasicLocationsAsync(comp.Id);

        await _service.CreateGoodItemAsync(new AddCartaPorteGoodItemDto(
            CartaPorteComprobanteId: comp.Id,
            SatProductServiceCode: "50202200",
            Description: "Cerveza para flete cancelado",
            Quantity: 200,
            SatUnitCode: "H87",
            UnitOfMeasure: "Pieza",
            WeightKg: 5000.0m,
            VolumeM3: 15.0m,
            PackagingTypeSat: "PX",
            IsHazardousMaterial: false,
            HazMatCode: null,
            HazMatPackagingGroup: null,
            EstimatedValueMxn: 150000.0m,
            CustomsPedimentoNumber: null,
            SectorCofepris: null,
            OriginLocationIdSat: "OR000001",
            DestinationLocationIdSat: "DE000001"
        ));

        await _service.StampWithPacAsync(new StampCartaPorte31Dto(
            Id: comp.Id,
            PacUsernameOrApiKey: "KEY",
            StampedByUser: "USER_TEST"
        ));

        var cancelRes = await _service.CancelCartaPorteAsync(new CancelCartaPorte31Dto(
            Id: comp.Id,
            CancellationReasonCode: "02",
            ReplacementUuid: null,
            CancelledByUser: "AUDITOR_FISCAL",
            Notes: "Cancelado por cambio de operador y tracto"
        ));

        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value.Status.Should().Be(CartaPorte31Status.Cancelado);
        cancelRes.Value.CancellationAcknowledgementSha256.Should().NotBeNullOrWhiteSpace();

        var logs = await _service.GetCancellationLogsAsync(1);
        logs.Value.Should().Contain(l => l.CartaPorteComprobanteId == comp.Id && l.CancellationReasonCode == "02");

        var reCancel = await _service.CancelCartaPorteAsync(new CancelCartaPorte31Dto(
            Id: comp.Id,
            CancellationReasonCode: "02",
            ReplacementUuid: null,
            CancelledByUser: "AUDITOR_FISCAL",
            Notes: "Re-intento"
        ));
        reCancel.IsSuccess.Should().BeFalse();
        reCancel.Error.Should().Contain("ya está cancelado");
    }
}
