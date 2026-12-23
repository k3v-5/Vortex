using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public partial class InternationalDispatchTests
{
    [Fact]
    public async Task AddCheckpoint_ShouldCalculateWaitTimes_AndSatStatus()
    {

        var sp = BuildServiceProvider();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var createDto = new CreateTransferCrossingDto(
            CompanyId: 1,
            AssignmentOrderId: 1003,
            CustomerId: 52,
            CustomerName: "Deacero",
            IsCompanyOwnedVehicle: true,
            TractorUnitId: 3,
            TractorUnitCode: "TR-03",
            Trailer1Id: 13,
            Trailer1Code: "REM-13",
            Trailer2Id: null,
            Trailer2Code: null,
            TransferDriverId: 3,
            TransferDriverFullName: "Mario Castillo",
            DriverGafeteUnico: "GUT-NL-03",
            DriverFastCardId: null,
            ThirdPartyCarrierId: null,
            ThirdPartyCarrierName: null,
            CrossingType: TransferCrossingType.ExportacionMexUsa,
            CustomsBridgeName: "Puente del Comercio Mundial",
            CustomsPortCode: "240",
            OriginLocation: "Patio Nuevo Laredo",
            DestinationLocation: "Laredo TX",
            DodaQrBarcode: "DODA|DEACERO|2026",
            MexicanCustomsPedimentoNumber: "26-24-3456-7001236",
            UsCustomsEntryNumber: null,
            SecuritySealNumber: "SEAL-003",
            CrossingCost: 250.00m,
            Currency: "USD",
            ScheduledCrossingDateUtc: DateTime.UtcNow,
            Notes: null
        );

        var created = await service.CreateCrossingAsync(createDto);

        var checkpointDto = new AddTransferCheckpointDto(
            TransferCrossingId: created.Value.Id,
            CheckpointStage: "PuenteInternacional",
            LocationName: "World Trade Bridge Laredo",
            Latitude: 27.5991m,
            Longitude: -99.5298m,
            BridgeWaitTimeMinutes: 45,
            SatResult: SatCustomsInspectionResult.VerdeDesaduanamientoLibre,
            CbpResult: CbpInspectionStatus.ClearedDirect,
            Observations: "Fila ágil sobre carril FAST",
            ReportedByUser: "OPERADOR_TRANSFER"
        );

        var result = await service.CreateCheckpointAsync(checkpointDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.BridgeWaitTimeMinutes.Should().Be(45);
        result.Value.CbpResult.Should().Be(CbpInspectionStatus.ClearedDirect);

        var allCp = await service.GetCheckpointsByCrossingIdAsync(created.Value.Id);
        allCp.Value.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateTariff_ShouldCalculateVatAndRetention_Correctly()
    {

        var sp = BuildServiceProvider();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var dto = new CreateBridgeCrossingTariffDto(
            CompanyId: 1,
            ThirdPartyCarrierId: null,
            ThirdPartyCarrierName: "Unidad Propia",
            CustomsBridgeName: "Puente del Comercio Mundial",
            ServiceType: ManeuverServiceType.CruceTransferOrdinario,
            BaseAmount: 1000.00m,
            VatPercentage: 16.0m,
            VatRetentionPercentage: 4.0m,
            Currency: "USD",
            BillableToCustomer: true,
            Notes: "Prueba cálculo impuestos"
        );

        var result = await service.CreateTariffAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.BaseAmount.Should().Be(1000.00m);
        result.Value.VatAmount.Should().Be(160.00m);
        result.Value.VatRetentionAmount.Should().Be(40.00m);
        result.Value.TotalAmount.Should().Be(1120.00m); 
    }

    [Fact]
    public async Task CreateVoucher_ShouldGenerateFolioAndQr_AndStartAsEmitido()
    {

        var sp = BuildServiceProvider();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var dto = new CreateCustomsManeuverVoucherDto(
            CompanyId: 1,
            ProviderId: 10,
            ProviderName: "Maniobras de Patio SA de CV",
            AssignmentOrderId: 1001,
            TransferCrossingId: 1,
            TractorUnitId: 1,
            TractorUnitCode: "TR-01",
            OperatorId: 1,
            OperatorFullName: "Juan Pérez",
            ServiceType: ManeuverServiceType.ManiobraRampaAduanal,
            IssueDateUtc: DateTime.UtcNow,
            Subtotal: 1500.00m,
            VatPercentage: 16.0m,
            VatRetentionPercentage: 4.0m,
            Currency: "MXN",
            Notes: "Apertura en rampa fiscal",
            IssuedByUser: "DESPACHADOR"
        );

        var result = await service.CreateManeuverVoucherAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("VALE-");
        result.Value.Status.Should().Be(ManeuverVoucherStatus.EmitidoPendiente);
        result.Value.QrCodePayload.Should().Contain("VALE|");
        result.Value.DigitalSignatureHash.Should().NotBeNullOrEmpty();
        result.Value.TotalAmount.Should().Be(1680.00m); 
    }

    [Fact]
    public async Task AuthorizeVoucher_ShouldChangeStatusToAutorizado()
    {

        var sp = BuildServiceProvider();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var dto = new CreateCustomsManeuverVoucherDto(
            CompanyId: 1,
            ProviderId: 11,
            ProviderName: "Maniobras Express",
            AssignmentOrderId: 1002,
            TransferCrossingId: null,
            TractorUnitId: 2,
            TractorUnitCode: "TR-02",
            OperatorId: 2,
            OperatorFullName: "Carlos Gómez",
            ServiceType: ManeuverServiceType.DesengancheEngancheDropHook,
            IssueDateUtc: DateTime.UtcNow,
            Subtotal: 800.00m,
            VatPercentage: 16.0m,
            VatRetentionPercentage: 4.0m,
            Currency: "MXN",
            Notes: "Drop hook",
            IssuedByUser: "OPERADOR"
        );

        var voucher = await service.CreateManeuverVoucherAsync(dto);

        var authResult = await service.AuthorizeManeuverVoucherAsync(new AuthorizeManeuverVoucherDto(
            VoucherId: voucher.Value.Id,
            AuthorizedBy: "JEFE_PATIO"
        ));

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be(ManeuverVoucherStatus.Autorizado);
        authResult.Value.AuthorizedBy.Should().Be("JEFE_PATIO");
    }

    [Fact]
    public async Task CancelVoucher_ShouldFail_IfAlreadyConciliated()
    {

        var sp = BuildServiceProvider();
        var context = sp.GetRequiredService<VortexDbContext>();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var v = new CustomsManeuverVoucher
        {
            CompanyId = 1,
            Folio = "VALE-2026-99999",
            ProviderName = "Maniobras Proveedor",
            Subtotal = 1000m,
            TotalAmount = 1120m,
            Currency = "MXN",
            Status = ManeuverVoucherStatus.ConciliadoFactura
        };
        context.CustomsManeuverVouchers.Add(v);
        await context.SaveChangesAsync();

        var result = await service.CancelManeuverVoucherAsync(new CancelManeuverVoucherDto(
            VoucherId: v.Id,
            Reason: "Error en costo",
            CancelledBy: "ADMIN"
        ));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("conciliado en factura");
    }

    [Fact]
    public async Task CreateReconciliation_ShouldMatchInvoiceAndVoucher_AndFlagDiscrepancy()
    {

        var sp = BuildServiceProvider();
        var service = sp.GetRequiredService<IInternationalDispatchService>();

        var voucherDto = new CreateCustomsManeuverVoucherDto(
            CompanyId: 1,
            ProviderId: 101,
            ProviderName: "Transfer Fronterizo SA",
            AssignmentOrderId: 1005,
            TransferCrossingId: null,
            TractorUnitId: 5,
            TractorUnitCode: "TR-05",
            OperatorId: 5,
            OperatorFullName: "Armando Garza",
            ServiceType: ManeuverServiceType.ManiobraRampaAduanal,
            IssueDateUtc: DateTime.UtcNow,
            Subtotal: 1000.00m,
            VatPercentage: 16.0m,
            VatRetentionPercentage: 4.0m,
            Currency: "MXN",
            Notes: null,
            IssuedByUser: "DESPACHADOR"
        );

        var voucher = await service.CreateManeuverVoucherAsync(voucherDto);
        await service.AuthorizeManeuverVoucherAsync(new AuthorizeManeuverVoucherDto(voucher.Value.Id, "SUPERVISOR"));

        var recDto = new CreateManeuverVoucherReconciliationDto(
            CompanyId: 1,
            ProviderId: 101,
            ProviderName: "Transfer Fronterizo SA",
            ProviderRfc: "TFS121212ABC",
            InvoiceUuid: "12345678-1234-1234-1234-123456789abc",
            InvoiceFolio: "FAC-100",
            InvoiceDateUtc: DateTime.UtcNow,
            InvoiceTotalAmount: 1120.00m, 
            ManeuverVoucherId: voucher.Value.Id,
            ReconciledBy: "CONTRALORIA",
            CxPPaymentReference: "PAGO-001",
            Notes: "Conciliación perfecta"
        );

        var result = await service.CreateReconciliationAsync(recDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("CONC-MAN-");
        result.Value.Status.Should().Be(VoucherReconciliationStatus.ConciliadoConforme);
        result.Value.DiscrepancyAmount.Should().Be(0.00m);

        var updatedVoucher = await service.GetManeuverVoucherByIdAsync(voucher.Value.Id);
        updatedVoucher.Value.Status.Should().Be(ManeuverVoucherStatus.ConciliadoFactura);
    }
}
