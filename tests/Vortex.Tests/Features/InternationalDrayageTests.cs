using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class InternationalDrayageTests
{
    private readonly DefaultInternationalDrayagePolicy _defaultPolicy = new();
    private readonly StrictProfileInternationalDrayagePolicy _specializedPolicy = new();

    private static (VortexDbContext Context, IInternationalDrayageService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultInternationalDrayagePolicy>();
        services.AddTransient<StrictProfileInternationalDrayagePolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateDrayageTransferTripDto>, CreateDrayageTransferTripDtoValidator>();
        services.AddScoped<IValidator<UpdateDrayageTransferTripStatusDto>, UpdateDrayageTransferTripStatusDtoValidator>();
        services.AddScoped<IValidator<CreateInterchangeContractTirDto>, CreateInterchangeContractTirDtoValidator>();
        services.AddScoped<IValidator<CreateCustomsPedimentoRegistrationDto>, CreateCustomsPedimentoRegistrationDtoValidator>();
        services.AddScoped<IValidator<CreateCrossBorderBridgeTollRecordDto>, CreateCrossBorderBridgeTollRecordDtoValidator>();
        services.AddScoped<IValidator<GenerateInternationalInvoiceDto>, GenerateInternationalInvoiceDtoValidator>();

        services.AddScoped<IInternationalDrayageService, InternationalDrayageService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IInternationalDrayageService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public void InternationalDrayagePolicies_DefaultVsSpecialized_EnforcesAppropriateTenancyRules()
    {

        _defaultPolicy.CompanyId.Should().Be(1);
        _defaultPolicy.CompanyName.Should().Be("Vortex Transportes");
        _defaultPolicy.StandardBridgeCrossingRateUsd.Should().Be(220.00m);
        _defaultPolicy.StandardEmptyTrailerDiscountPercent.Should().Be(20.00m);
        _defaultPolicy.DefaultInterchangeFreeDaysAllowed.Should().Be(3);
        _defaultPolicy.DefaultDailyDemurrageChargeUsd.Should().Be(35.00m);
        _defaultPolicy.EnforcesCbpAceManifestValidation.Should().BeFalse();
        _defaultPolicy.EnforcesDodaPitaQrVerification.Should().BeTrue();

        _specializedPolicy.CompanyId.Should().Be(2);
        _specializedPolicy.CompanyName.Should().Contain("Vortex Logistics");
        _specializedPolicy.StandardBridgeCrossingRateUsd.Should().Be(280.00m);
        _specializedPolicy.StandardEmptyTrailerDiscountPercent.Should().Be(15.00m);
        _specializedPolicy.DefaultInterchangeFreeDaysAllowed.Should().Be(2);
        _specializedPolicy.DefaultDailyDemurrageChargeUsd.Should().Be(50.00m);
        _specializedPolicy.EnforcesCbpAceManifestValidation.Should().BeTrue();
        _specializedPolicy.EnforcesDodaPitaQrVerification.Should().BeTrue();
    }

    [Fact]
    public void DemurrageCalculation_EnforcesFreeDaysAndDailyPenalties()
    {

        var noPenalty = _defaultPolicy.CalculateDemurragePenalty(totalDaysHeld: 3, freeDays: 3, dailyRateUsd: 35.00m);
        noPenalty.Should().Be(0m);

        var penalty2Days = _defaultPolicy.CalculateDemurragePenalty(totalDaysHeld: 5, freeDays: 3, dailyRateUsd: 35.00m);
        penalty2Days.Should().Be(70.00m); 

        var specializedPenalty = _specializedPolicy.CalculateDemurragePenalty(totalDaysHeld: 6, freeDays: 2, dailyRateUsd: 50.00m);
        specializedPenalty.Should().Be(200.00m); 
    }

    [Fact]
    public void InternationalFreightInvoicingTaxRules_ExportShuttle_AppliesZeroVatUnderLivaArt29()
    {

        var resultExport = _defaultPolicy.CalculateCrossBorderFreightInvoice(
            baseRateUsd: 250.00m,
            isInternationalExportShuttle: true,
            applicableVatRate: 0.00m);

        resultExport.SubtotalUsd.Should().Be(250.00m);
        resultExport.VatRate.Should().Be(0.00m);
        resultExport.VatAmount.Should().Be(0.00m);
        resultExport.VatRetentionRate.Should().Be(0.00m);
        resultExport.VatRetentionAmount.Should().Be(0.00m);
        resultExport.TotalUsd.Should().Be(250.00m);

        var resultDomestic = _defaultPolicy.CalculateCrossBorderFreightInvoice(
            baseRateUsd: 200.00m,
            isInternationalExportShuttle: false,
            applicableVatRate: 16.00m);

        resultDomestic.SubtotalUsd.Should().Be(200.00m);
        resultDomestic.VatRate.Should().Be(16.00m);
        resultDomestic.VatAmount.Should().Be(32.00m); 
        resultDomestic.VatRetentionRate.Should().Be(4.00m);
        resultDomestic.VatRetentionAmount.Should().Be(8.00m); 
        resultDomestic.TotalUsd.Should().Be(224.00m); 
    }

    [Fact]
    public async Task CreateTransferTripAsync_EmptyTrailer_AppliesDiscountAndGeneratesFolio()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var dto = new CreateDrayageTransferTripDto(
            TransferType: "RETORNO_VACIO",
            Requestor: "DESPACHO LAREDO",
            TransferDateUtc: DateTime.UtcNow,
            CargoType: "VACIA",
            TrailerId: 10,
            TrailerEconomicNumber: "R-5399",
            TrailerLine: "SCHNEIDER",
            TractorId: 5,
            TractorEconomicNumber: "T-105",
            DriverId: 3,
            DriverFullName: "CARLOS ORTIZ MENDOZA",
            IsCompanyOwnedUnit: true,
            DrayageCarrierSupplierId: null,
            DrayageCarrierSupplierName: null,
            CustomerId: 1,
            CustomerName: "SCHNEIDER DE MEXICO",
            ServiceOrderId: null,
            OriginFacilityId: 2,
            OriginFacilityName: "Terminal Laredo Texas",
            DestinationFacilityId: 1,
            DestinationFacilityName: "Patio Nuevo Laredo Tamps",
            CustomsBrokerId: 1,
            CustomsBrokerName: "Agencia Aduanal González & Asociados SC",
            CustomsBrokerPatent: "3450",
            CustomsPort: "240 - NUEVO LAREDO",
            InternationalBridgeName: "WORLD_TRADE_BRIDGE",
            RateAmount: 0m, 
            Currency: "USD",
            ExchangeRate: 18.50m,
            CrossBorderBridgeTollAmountUsd: 0m,
            DodaBarcodeSat: null,
            CbpAceManifestNumber: null,
            InBondNumber: null,
            Notes: "Retorno de equipo vacío a México"
        );

        var result = await service.CreateTransferTripAsync(dto, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("TRF-");
        result.Value.CargoType.Should().Be("VACIA");

        result.Value.RateAmount.Should().Be(176.00m);
        result.Value.TripStatus.Should().Be("PENDIENTE");
    }

    [Fact]
    public async Task UpdateTripStatusAsync_ValidTransitions_UpdatesStatusAndRecordsFalseFreight()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var createDto = new CreateDrayageTransferTripDto(
            TransferType: "EXPORTACION",
            Requestor: "LOGISTICA TERNIUM",
            TransferDateUtc: DateTime.UtcNow,
            CargoType: "CARGADA",
            TrailerId: 1,
            TrailerEconomicNumber: "R-5301",
            TrailerLine: "SWIFT",
            TractorId: 1,
            TractorEconomicNumber: "T-101",
            DriverId: 1,
            DriverFullName: "JUAN PEREZ GONZALEZ",
            IsCompanyOwnedUnit: true,
            DrayageCarrierSupplierId: null,
            DrayageCarrierSupplierName: null,
            CustomerId: 1,
            CustomerName: "TERNIUM MEXICO SA DE CV",
            ServiceOrderId: 1,
            OriginFacilityId: 1,
            OriginFacilityName: "Patio Nuevo Laredo Tamps",
            DestinationFacilityId: 2,
            DestinationFacilityName: "Terminal Laredo Texas",
            CustomsBrokerId: 1,
            CustomsBrokerName: "Agencia Aduanal González SC",
            CustomsBrokerPatent: "3450",
            CustomsPort: "240 - NUEVO LAREDO",
            InternationalBridgeName: "WORLD_TRADE_BRIDGE",
            RateAmount: 220.00m,
            Currency: "USD",
            ExchangeRate: 18.50m,
            CrossBorderBridgeTollAmountUsd: 28.50m,
            DodaBarcodeSat: "DODA-SAT-240-991",
            CbpAceManifestNumber: "ACE-8819",
            InBondNumber: null,
            Notes: "Cruce estándar"
        );

        var created = await service.CreateTransferTripAsync(createDto, "TEST_USER");
        created.IsSuccess.Should().BeTrue();

        var updateDto1 = new UpdateDrayageTransferTripStatusDto(
            NewStatus: "EN_MODULO_ADUANAL",
            Reason: null,
            DodaBarcodeSat: null,
            CbpAceManifestNumber: null
        );
        var res1 = await service.UpdateTripStatusAsync(created.Value.Id, updateDto1, "MODULO_SAT");
        res1.IsSuccess.Should().BeTrue();
        res1.Value.TripStatus.Should().Be("EN_MODULO_ADUANAL");

        var updateDto2 = new UpdateDrayageTransferTripStatusDto(
            NewStatus: "FALSO_FLETE",
            Reason: "Pedimento no liberado por sistema SAT caída de enlaces",
            DodaBarcodeSat: null,
            CbpAceManifestNumber: null
        );
        var res2 = await service.UpdateTripStatusAsync(created.Value.Id, updateDto2, "OPERACIONES_TRANSFER");
        res2.IsSuccess.Should().BeTrue();
        res2.Value.TripStatus.Should().Be("FALSO_FLETE");
        res2.Value.IsFalseFreight.Should().BeTrue();
        res2.Value.FalseFreightReason.Should().Contain("caída de enlaces");
    }

    [Fact]
    public async Task CreateInterchangeTirAsync_CalculatesDemurrageChargesAndRecordsSeals()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var dto = new CreateInterchangeContractTirDto(
            DrayageTransferTripId: 1,
            InterchangeType: "RECEPCION",
            BoxOwnerName: "JB_HUNT",
            TrailerId: 2,
            TrailerEconomicNumber: "R-5302",
            BoxType: "SECA_53",
            TractorId: 2,
            TractorEconomicNumber: "T-202",
            DriverId: 2,
            DriverFullName: "ROBERTO DIAZ SOTO",
            InterchangeDateTimeUtc: DateTime.UtcNow,
            InterchangeYardLocation: "Patio Nuevo Laredo Tamps",
            CtpatSecuritySealNumber1: "ISO17712-JBHUNT-88391",
            CtpatSecuritySealNumber2: null,
            PhysicalConditionAssessment: "BUENO",
            HasDamagesReported: false,
            DamagesDescription: "Sin novedad",
            DamagesEstimatedRepairCostUsd: 0m,
            TiresWearCondition: "GOOD",
            FreeDaysAllowed: 3,
            DailyDemurrageChargeUsd: 35.00m,
            DemurrageDaysIncurred: 5, 
            InspectorFullName: "INSP. CARLOS MENDOZA",
            ReceiverSignatureName: "ROBERTO DIAZ SOTO",
            Notes: "Recepción de caja US con estadía prolongada"
        );

        var result = await service.CreateInterchangeTirAsync(dto, "INSPECCION_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.ContractFolio.Should().StartWith("TIR-");
        result.Value.DemurrageTotalChargedUsd.Should().Be(70.00m);
        result.Value.CtpatSecuritySealNumber1.Should().Be("ISO17712-JBHUNT-88391");
    }

    [Fact]
    public async Task CreatePedimentoAndRegisterBridgeToll_UpdatesTransferRecords()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var pedDto = new CreateCustomsPedimentoRegistrationDto(
            DrayageTransferTripId: 1,
            PedimentoNumber: "26 24 3450 6009999",
            CustomsKey: "A1",
            CustomsPortCode: "240",
            CustomsBrokerPatent: "3450",
            CommercialInvoiceNumber: "INV-2026-999",
            CommercialValueUsd: 80000.00m,
            ExchangeRate: 18.50m,
            ImporterExporterRfcOrTaxId: "TME901201AAA",
            ImporterExporterName: "TERNIUM MEXICO SA DE CV",
            TariffFractionCode: "7208.38.01",
            TotalGrossWeightKg: 20000m,
            DodaGenerated: true,
            ValidationStatus: "VALIDADO_SAT"
        );

        var pedResult = await service.CreatePedimentoAsync(pedDto, "AGENCIA_ADUANAL");
        pedResult.IsSuccess.Should().BeTrue();
        pedResult.Value.CommercialValueMxn.Should().Be(1480000.00m); 

        var tollDto = new CreateCrossBorderBridgeTollRecordDto(
            DrayageTransferTripId: 1,
            BridgeName: "WORLD_TRADE_BRIDGE",
            CrossingDirection: "NORTHBOUND_MEX_TO_USA",
            CrossingDateTimeUtc: DateTime.UtcNow,
            TransponderTagNumber: "TAG-AVI-994821",
            AxlesCount: 5,
            TollCostUsd: 28.50m,
            ExchangeRate: 18.50m,
            PaymentMethod: "TAG_PREPAGO",
            TicketReceiptNumber: "WTB-2026-992831"
        );

        var tollResult = await service.CreateBridgeTollAsync(tollDto, "CASETA_PUENTE");
        tollResult.IsSuccess.Should().BeTrue();
        tollResult.Value.TollCostMxn.Should().Be(527.25m); 
    }

    [Fact]
    public async Task GenerateInternationalFreightInvoice_CreatesCFDIWithZeroVat()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var invoiceDto = new GenerateInternationalInvoiceDto(
            DrayageTransferTripId: 1,
            CustomerId: 1,
            CustomerName: "TERNIUM MEXICO SA DE CV",
            CustomerRfcOrTaxId: "TME901201AAA",
            Currency: "USD",
            ExchangeRate: 18.50m,
            BaseRateUsd: 220.00m,
            IsInternationalExportShuttle: true,
            ApplicableVatRate: 0.00m
        );

        var result = await service.GenerateInternationalFreightInvoiceAsync(invoiceDto, "FACTURACION");

        result.IsSuccess.Should().BeTrue();
        result.Value.InvoiceFolio.Should().StartWith("FINT-");
        result.Value.VatRatePercent.Should().Be(0.00m);
        result.Value.VatAmount.Should().Be(0.00m);
        result.Value.TotalUsd.Should().Be(220.00m);
        result.Value.TotalMxn.Should().Be(4070.00m); 
        result.Value.FiscalStampUuid.Should().NotBeNullOrEmpty();
        result.Value.CfdiVersion.Should().Be("4.0");
        result.Value.CartaPorteVersion.Should().Be("3.1");
    }
}
