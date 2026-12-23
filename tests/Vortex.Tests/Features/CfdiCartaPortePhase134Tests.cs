using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.BillingCartaPorte.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Tenancy;

using Vortex.Domain.Entities;
namespace Vortex.Tests.Features;

public class CfdiCartaPortePhase134Tests
{
    private static (VortexDbContext context, ITenantPolicyProvider policyProvider, CfdiCartaPorteService service) CreateService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options);
        context.Companies.AddRange(
            new Company(1, "EKU9003173C9 TEST SA", "VTX", "EKU9003173C9", "EMP-01") { TaxProfile = new CompanyTaxProfile { CompanyId = 1, TaxRegime = "601", PostalCode = "64000" } },
            new Company(2, "URE180429TM6 TEST SA", "VLE", "URE180429TM6", "EMP-02") { TaxProfile = new CompanyTaxProfile { CompanyId = 2, TaxRegime = "601", PostalCode = "65000" } });
        context.SaveChanges();

        var serviceProvider = new SimpleServiceProvider();
        var policyProvider = new TenantPolicyProvider(serviceProvider);
        var service = new CfdiCartaPorteService(context, policyProvider);

        return (context, policyProvider, service);
    }

    [Fact]
    public async Task GetCartaPorteDocumentsAsync_ReturnsPagedDocumentsWithSeeds()
    {
        var (_, _, service) = CreateService(nameof(GetCartaPorteDocumentsAsync_ReturnsPagedDocumentsWithSeeds));

        var result = await service.GetCartaPorteDocumentsAsync(1, null, null, 1, 10);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Items.Should().NotBeEmpty();
        result.Value.TotalCount.Should().BeGreaterOrEqualTo(2);
    }

    [Fact]
    public async Task GetCartaPorteDocumentByIdAsync_ReturnsExistingDocument()
    {
        var (_, _, service) = CreateService(nameof(GetCartaPorteDocumentByIdAsync_ReturnsExistingDocument));
        await service.GetCartaPorteDocumentsAsync(1, null, null, 1, 10); 

        var result = await service.GetCartaPorteDocumentByIdAsync(1, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().Be("CP-2026-0001");
        result.Value.StampingStatus.Should().Be("TIMBRADO");
        result.Value.Locations.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetCartaPorteDocumentByIdAsync_ReturnsFailure_WhenNotFound()
    {
        var (_, _, service) = CreateService(nameof(GetCartaPorteDocumentByIdAsync_ReturnsFailure_WhenNotFound));

        var result = await service.GetCartaPorteDocumentByIdAsync(1, 9999);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no fue encontrado");
    }

    [Fact]
    public async Task CreateCartaPorteDocumentAsync_Success_ForIngreso()
    {
        var (_, _, service) = CreateService(nameof(CreateCartaPorteDocumentAsync_Success_ForIngreso));

        var request = new CreateCfdiCartaPorteRequest(
            CompanyId: 1,
            Series: "CP",
            Folio: "CP-TEST-001",
            CcpVersion: "3.1",
            DocumentType: "Ingreso",
            RelatedTripOrderId: 55,
            TripReferenceFolio: "TRIP-55",
            EconomicNumber: "ECO-100",
            VehiclePlates: "12-AB-3C",
            OperatorName: "Juan Pérez",
            OperatorTaxId: "PERJ800101AA1",
            ClientName: "Cliente Prueba S.A.",
            ClientTaxId: "CPR900101BB2",
            TotalDistanceKm: 350.0m,
            TotalGrossWeightKg: 18000.0m,
            SubtotalAmount: 15000.0m,
            TaxIvaAmount: 2400.0m,
            TaxRetainedAmount: 600.0m,
            TotalAmount: 16800.0m,
            Notes: "Prueba unitaria de emisión",
            Locations: new List<CreateCartaPorteLocationRequest>
            {
                new("ORIGEN", 1, "OR000001", "CPR900101BB2", "Planta", DateTime.UtcNow, 0, "Calle 1", "10", null, "Colonia", "Mty", "NLE", "MEX", "64000"),
                new("DESTINO", 2, "DE000001", "CPR900101BB2", "Bodega", DateTime.UtcNow.AddDays(1), 350.0m, "Calle 2", "20", null, "Colonia", "CDMX", "CMX", "MEX", "01000")
            },
            Merchandises: new List<CreateCartaPorteMerchandiseRequest>
            {
                new("24102100", "Mercancía general", 100.0m, "H87", 18000.0m, 200000.0m, "MXN", false, null, null, null, null)
            },
            FederalTransport: new CreateCartaPorteFederalTransportRequest("TPAF01", "SCT-1234", "T3S2", "12-AB-3C", 2024, 38.0m, "CTR001", "55-TR-1A", null, null),
            Insurance: new CreateCartaPorteInsuranceRequest("Aseguradora Mexicana", "POL-12345", null, null, null, null, 1000000.0m)
        );

        var result = await service.CreateCartaPorteDocumentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().Be("CP-TEST-001");
        result.Value.StampingStatus.Should().Be("BORRADOR");
    }

    [Fact]
    public async Task StampCartaPorteFiscalAsync_GeneratesSatUuidAndPacData()
    {
        var (_, _, service) = CreateService(nameof(StampCartaPorteFiscalAsync_GeneratesSatUuidAndPacData));
        await service.GetCartaPorteDocumentsAsync(1, null, null, 1, 10); 

        var result = await service.StampCartaPorteFiscalAsync(1, 2);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.StampingStatus.Should().Be("TIMBRADO");
        result.Value.SatFiscalUuid.Should().NotBeNullOrEmpty();
        result.Value.QrCodeUrl.Should().Contain("verificacfdi");
    }

    [Fact]
    public async Task StampCartaPorteFiscalAsync_Fails_WhenAlreadyStamped()
    {
        var (_, _, service) = CreateService(nameof(StampCartaPorteFiscalAsync_Fails_WhenAlreadyStamped));
        await service.GetCartaPorteDocumentsAsync(1, null, null, 1, 10); 

        var result = await service.StampCartaPorteFiscalAsync(1, 1);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ya se encuentra timbrado");
    }

    [Fact]
    public async Task CancelCartaPorteFiscalAsync_RecordsLogAndUpdatesStatus()
    {
        var (_, _, service) = CreateService(nameof(CancelCartaPorteFiscalAsync_RecordsLogAndUpdatesStatus));
        await service.GetCartaPorteDocumentsAsync(1, null, null, 1, 10); 

        var cancelRequest = new CancelCartaPorteFiscalRequest(
            CompanyId: 1,
            CartaPorteId: 1,
            CancellationReasonCode: "02",
            SubstitutionSatUuid: null,
            RequestedByUserName: "auditor.fiscal",
            JustificationComments: "Cancelación autorizada por error en RFC del cliente"
        );

        var result = await service.CancelCartaPorteFiscalAsync(cancelRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.SatCancellationStatus.Should().Contain("Cancelado");
        result.Value.CancellationReasonCode.Should().Be("02");

        var doc = await service.GetCartaPorteDocumentByIdAsync(1, 1);
        doc.Value!.StampingStatus.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task CancelCartaPorteFiscalAsync_RequiresSubstitutionUuid_ForReason01()
    {
        var (_, _, service) = CreateService(nameof(CancelCartaPorteFiscalAsync_RequiresSubstitutionUuid_ForReason01));
        await service.GetCartaPorteDocumentsAsync(1, null, null, 1, 10);

        var cancelRequest = new CancelCartaPorteFiscalRequest(
            CompanyId: 1,
            CartaPorteId: 1,
            CancellationReasonCode: "01",
            SubstitutionSatUuid: null, 
            RequestedByUserName: "auditor.fiscal",
            JustificationComments: "Cancelación con relación"
        );

        var result = await service.CancelCartaPorteFiscalAsync(cancelRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("obligatorio indicar el UUID de sustitución");
    }

    [Fact]
    public async Task GetPrintableRepresentationAsync_ReturnsValidQrAndHtml()
    {
        var (_, _, service) = CreateService(nameof(GetPrintableRepresentationAsync_ReturnsValidQrAndHtml));
        await service.GetCartaPorteDocumentsAsync(1, null, null, 1, 10);

        var result = await service.GetPrintableRepresentationAsync(1, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.QrCodeBase64.Should().NotBeNullOrEmpty();
        result.Value.PrintableHtml.Should().Contain("Representación Digital Oficial");
    }

    [Fact]
    public async Task GetInstructionLetters_And_TransitDamages_WorkCorrectly()
    {
        var (_, _, service) = CreateService(nameof(GetInstructionLetters_And_TransitDamages_WorkCorrectly));

        var lettersResult = await service.GetInstructionLettersAsync(1, null, 1, 10);
        lettersResult.IsSuccess.Should().BeTrue();
        lettersResult.Value!.Items.Should().NotBeEmpty();

        var damagesResult = await service.GetTransitDamageRecordsAsync(1, null, 1, 10);
        damagesResult.IsSuccess.Should().BeTrue();
        damagesResult.Value!.Items.Should().NotBeEmpty();

        var codesResult = await service.GetDamageCatalogCodesAsync();
        codesResult.IsSuccess.Should().BeTrue();
        codesResult.Value.Should().HaveCountGreaterOrEqualTo(5);
    }

    private class SimpleServiceProvider : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(DefaultCfdiCartaPortePolicy))
                return new DefaultCfdiCartaPortePolicy();
            if (serviceType == typeof(StrictProfileCfdiCartaPortePolicy))
                return new StrictProfileCfdiCartaPortePolicy();
            return null;
        }
    }
}
