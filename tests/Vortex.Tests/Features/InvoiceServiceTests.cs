using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Features.Billing.DTOs;
using Vortex.Application.Features.Billing.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Services;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public class InvoiceServiceTests : IDisposable
{
    private readonly VortexDbContext _context;
    private readonly InvoiceService _service;
    private readonly IPacTimbradoService _pacService;

    public InvoiceServiceTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"InvoiceTestDb_{Guid.NewGuid()}")
            .Options;

        var services = new ServiceCollection();
        services.AddTransient<DefaultBillingPolicy>();
        services.AddTransient<StrictProfileBillingPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddSingleton<IPacTimbradoService, PacTimbradoEmulatorService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();
        _pacService = provider.GetRequiredService<IPacTimbradoService>();

        _context = new VortexDbContext(options);
        _context.Companies.AddRange(
            new Company(1, "EKU9003173C9 TEST SA", "VTX", "EKU9003173C9", "EMP-01") { TaxProfile = new CompanyTaxProfile { CompanyId = 1, TaxRegime = "601", PostalCode = "64000" } },
            new Company(2, "URE180429TM6 TEST SA", "VLE", "URE180429TM6", "EMP-02") { TaxProfile = new CompanyTaxProfile { CompanyId = 2, TaxRegime = "601", PostalCode = "65000" } });
        _context.SaveChanges();
        _service = new InvoiceService(_context, policyProvider, _pacService);
    }

    [Fact]
    public async Task CreateInvoice_ValidData_ShouldCreateInDraftState()
    {

        var dto = new CreateInvoiceDto(
            Folio: "INV-001",
            Serie: "A",
            CompanyId: 1,
            ClientId: 101,
            ClientRfc: "APM920310XYZ",
            ClientBusinessName: "Aceros Monterrey SA",
            ClientTaxRegime: "601",
            ClientPostalCode: "64000",
            CfdiUse: "G03"
        );

        var result = await _service.CreateInvoiceAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("BORRADOR");
        result.Value.Folio.Should().Be("INV-001");
        result.Value.Totals.Total.Should().Be(0m);
    }

    [Fact]
    public async Task AddItem_ShouldRecalculateTotalsAndTaxesCorrectly()
    {

        var createResult = await _service.CreateInvoiceAsync(new CreateInvoiceDto(
            Folio: "INV-002",
            Serie: "A",
            CompanyId: 1,
            ClientId: 101,
            ClientRfc: "APM920310XYZ",
            ClientBusinessName: "Aceros Monterrey SA",
            ClientTaxRegime: "601",
            ClientPostalCode: "64000",
            CfdiUse: "G03"
        ));
        var invoiceId = createResult.Value.Id;

        var itemResult = await _service.CreateItemAsync(invoiceId, new AddInvoiceItemDto(
            ProductServiceCode: "78101802",
            Description: "Flete Monterrey - CDMX",
            UnitCode: "E48",
            Unit: "Servicio",
            Quantity: 1m,
            UnitPrice: 50000m,
            TaxRate: 0.16m,
            RetentionRate: 0.04m
        ));

        itemResult.IsSuccess.Should().BeTrue();
        var totals = itemResult.Value.Totals;
        totals.Subtotal.Should().Be(50000m);
        totals.TaxIvaAmount.Should().Be(8000m);
        totals.RetentionIvaAmount.Should().Be(2000m);
        totals.Total.Should().Be(56000m); 
    }

    [Fact]
    public async Task StampAsync_Company1_DefaultPolicy_ShouldSucceedAndMarkAsStamped()
    {

        var createResult = await _service.CreateInvoiceAsync(new CreateInvoiceDto(
            Folio: "INV-003",
            Serie: "A",
            CompanyId: 1,
            ClientId: 101,
            ClientRfc: "APM920310XYZ",
            ClientBusinessName: "Aceros Monterrey SA",
            ClientTaxRegime: "601",
            ClientPostalCode: "64000",
            CfdiUse: "G03"
        ));
        var invoiceId = createResult.Value.Id;

        await _service.CreateItemAsync(invoiceId, new AddInvoiceItemDto(
            ProductServiceCode: "84111506",
            Description: "Servicios administrativos y de despacho",
            UnitCode: "E48",
            Unit: "Servicio",
            Quantity: 1m,
            UnitPrice: 10000m,
            TaxRate: 0.16m,
            RetentionRate: 0m
        ));

        var stampResult = await _service.StampAsync(invoiceId);

        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.Status.Should().Be("TIMBRADO");
        stampResult.Value.Timbre.Should().NotBeNull();
        stampResult.Value.Timbre!.Uuid.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.Timbre.SatCertificateNumber.Should().Be("30001000000400002434");

        var xmlResult = await _service.GetXmlAsync(invoiceId);
        xmlResult.IsSuccess.Should().BeTrue();
        xmlResult.Value.Should().Contain("cfdi:Comprobante");
        xmlResult.Value.Should().Contain(stampResult.Value.Timbre.Uuid);
    }

    [Fact]
    public async Task StampAsync_Company2_FreightWithoutCartaPorte_ShouldBeRejectedBySpecializedPolicy()
    {

        var createResult = await _service.CreateInvoiceAsync(new CreateInvoiceDto(
            Folio: "INV-RL-01",
            Serie: "RL",
            CompanyId: 2, 
            ClientId: 102,
            ClientRfc: "LAN100520ABC",
            ClientBusinessName: "Nissan Logistics SA",
            ClientTaxRegime: "601",
            ClientPostalCode: "20000",
            CfdiUse: "G03"
        ));
        var invoiceId = createResult.Value.Id;

        await _service.CreateItemAsync(invoiceId, new AddInvoiceItemDto(
            ProductServiceCode: "78101802", 
            Description: "Transporte de vehículos",
            UnitCode: "E48",
            Unit: "Servicio",
            Quantity: 1m,
            UnitPrice: 40000m,
            TaxRate: 0.16m,
            RetentionRate: 0.04m
        ));

        var stampResult = await _service.StampAsync(invoiceId);

        stampResult.IsFailure.Should().BeTrue();
        stampResult.ErrorCode.Should().Be("CARTA_PORTE_MANDATORY");
        stampResult.Error.Should().Contain("Vortex Logistics");
    }

    [Fact]
    public async Task StampAsync_Company2_WithCartaPorteAndRetention_ShouldSucceed()
    {

        var cpDto = new CreateCartaPorteDto(
            IdCcp: "CCC88888-9999-0000-1111-222233334444",
            TotalDistanceKm: 620m,
            OriginLocation: "Aguascalientes",
            OriginRfc: "LAN100520ABC",
            OriginPostalCode: "20000",
            DepartureDateUtc: DateTime.UtcNow,
            DestinationLocation: "Laredo",
            DestinationRfc: "LAN100520ABC",
            DestinationPostalCode: "88000",
            ArrivalDateUtc: DateTime.UtcNow.AddHours(9),
            VehiclePlate: "99-AA-11",
            VehicleConfig: "T3S2",
            VehicleModelYear: 2024,
            SctPermitType: "TPAF01",
            SctPermitNumber: "SCT-AGS-9911",
            InsuranceCompany: "Axa Seguros",
            InsurancePolicy: "POL-AXA-01",
            OperatorName: "Carlos Gomez",
            OperatorRfc: "GOC800101XYZ",
            OperatorLicense: "FED-112233",
            GoodsDescription: "Autopartes y chasises",
            WeightInKg: 18000m
        );

        var createResult = await _service.CreateInvoiceAsync(new CreateInvoiceDto(
            Folio: "INV-RL-02",
            Serie: "RL",
            CompanyId: 2,
            ClientId: 102,
            ClientRfc: "LAN100520ABC",
            ClientBusinessName: "Nissan Logistics SA",
            ClientTaxRegime: "601",
            ClientPostalCode: "20000",
            CfdiUse: "G03",
            CartaPorte: cpDto
        ));
        var invoiceId = createResult.Value.Id;

        await _service.CreateItemAsync(invoiceId, new AddInvoiceItemDto(
            ProductServiceCode: "78101802",
            Description: "Flete nodriza Aguascalientes - Laredo",
            UnitCode: "E48",
            Unit: "Servicio",
            Quantity: 1m,
            UnitPrice: 40000m,
            TaxRate: 0.16m,
            RetentionRate: 0.04m
        ));

        var stampResult = await _service.StampAsync(invoiceId);

        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.Status.Should().Be("TIMBRADO");
        stampResult.Value.CartaPorte.Should().NotBeNull();
        stampResult.Value.Timbre.Should().NotBeNull();
    }

    [Fact]
    public async Task CancelAsync_StampedInvoice_ShouldMarkAsCancelledWithAcuse()
    {

        var createResult = await _service.CreateInvoiceAsync(new CreateInvoiceDto(
            Folio: "INV-CAN-01",
            Serie: "A",
            CompanyId: 1,
            ClientId: 101,
            ClientRfc: "APM920310XYZ",
            ClientBusinessName: "Aceros Monterrey SA",
            ClientTaxRegime: "601",
            ClientPostalCode: "64000",
            CfdiUse: "G03"
        ));
        var invoiceId = createResult.Value.Id;

        await _service.CreateItemAsync(invoiceId, new AddInvoiceItemDto(
            ProductServiceCode: "84111506",
            Description: "Servicio a cancelar",
            UnitCode: "E48",
            Unit: "Servicio",
            Quantity: 1m,
            UnitPrice: 1000m,
            TaxRate: 0.16m,
            RetentionRate: 0m
        ));

        await _service.StampAsync(invoiceId);

        var cancelResult = await _service.CancelAsync(invoiceId, new CancelInvoiceRequestDto(
            MotivoCancelacion: "02"
        ));

        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.Status.Should().Be("CANCELADO");
        cancelResult.Value.Timbre!.CancellationMotive.Should().Be("02");
        cancelResult.Value.Timbre.CancellationStatus.Should().Be("Cancelado sin aceptación");

        var acuseResult = await _service.GetCancellationAcuseAsync(invoiceId);
        acuseResult.IsSuccess.Should().BeTrue();
        acuseResult.Value.Should().Contain("Acuse");
    }

    [Fact]
    public async Task CreateInvoice_DuplicateFolio_ShouldFail()
    {

        var dto = new CreateInvoiceDto(
            Folio: "INV-DUP",
            Serie: "A",
            CompanyId: 1,
            ClientId: 101,
            ClientRfc: "APM920310XYZ",
            ClientBusinessName: "Aceros Monterrey SA",
            ClientTaxRegime: "601",
            ClientPostalCode: "64000",
            CfdiUse: "G03"
        );

        await _service.CreateInvoiceAsync(dto);

        var result = await _service.CreateInvoiceAsync(dto);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("DUPLICATE_FOLIO");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
