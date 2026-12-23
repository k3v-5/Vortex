using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.Distribution.Dtos;
using Vortex.Application.Features.Distribution.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Vortex.Application.Features.Distribution.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class DealerNetworkPhase185Tests
{
    private static (VortexDbContext Context, IDealerNetworkAndPricingService Service) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultDealerNetworkAndPricingPolicy>();
        services.AddTransient<StrictProfileDealerNetworkAndPricingPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IValidator<CreateAutomotiveDealerRequest>, CreateAutomotiveDealerValidator>();
        services.AddScoped<IValidator<CreateDealerClientRelationshipRequest>, CreateDealerClientRelationshipValidator>();
        services.AddScoped<IValidator<RegisterDealerTransitUnitRequest>, RegisterDealerTransitUnitValidator>();
        services.AddScoped<IValidator<CreateFreightOrderPricingRequest>, CreateFreightOrderPricingValidator>();
        services.AddScoped<IValidator<ModifyFreightOrderPricingRequest>, ModifyFreightOrderPricingValidator>();
        services.AddScoped<IValidator<CreateCommercialAgreementPricingRequest>, CreateCommercialAgreementPricingValidator>();
        services.AddScoped<IValidator<CreateDirectPaymentAgreementRequest>, CreateDirectPaymentAgreementValidator>();
        services.AddScoped<IValidator<CreateLogisticsProjectRequest>, CreateLogisticsProjectValidator>();
        services.AddScoped<IValidator<CreateDistributionPlacementOrderRequest>, CreateDistributionPlacementOrderValidator>();
        services.AddScoped<IDealerNetworkAndPricingService, DealerNetworkAndPricingService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IDealerNetworkAndPricingService>();

        DealerNetworkAndPricingCatalogSeeder.SeedAsync(context, companyId).GetAwaiter().GetResult();
        return (context, service);
    }

    [Fact]
    public async Task GetKpisAsync_ShouldReturnValidKpisAndSeedDefaults()
    {

        var (_, service) = CreateTestEnvironment(1);

        var kpis = await service.GetKpisAsync(1);

        kpis.Should().NotBeNull();
        kpis.TotalDealersCount.Should().BeGreaterThan(0);
        kpis.InTransitUnitsCount.Should().BeGreaterThan(0);
        kpis.ActiveAgreementsCount.Should().BeGreaterThan(0);
        kpis.ActiveProjectsCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateDealerAsync_ShouldPersistSuccessfully()
    {

        var (_, service) = CreateTestEnvironment(1);
        var req = new CreateAutomotiveDealerRequest(
            DealerCode: "DLR-GDL-001",
            Name: "Agencia Automotriz Guadalajara Poniente",
            CommercialBrand: "Freightliner",
            SatLocationCode: "LOC-GDL-01",
            FullAddress: "Av. Vallarta 5000, Zapopan, Jalisco",
            StateProvince: "Jalisco",
            PostalCode: "45010",
            ContactPerson: "Lic. Roberto Garza",
            PhoneNumber: "3312345678",
            EmailAddress: "rgarza@agenciagdl.com",
            HasUnloadingBay: true,
            ReceivingHours: "08:00 - 18:00",
            Notes: "Concesionario principal occidente"
        );

        var created = await service.CreateDealerAsync(1, req);

        created.Should().NotBeNull();
        created.Id.Should().BeGreaterThan(0);
        created.DealerCode.Should().Be("DLR-GDL-001");
        created.CommercialBrand.Should().Be("Freightliner");
        created.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task CreateDealerClientRelationshipAsync_ShouldLinkClientToDealer()
    {

        var (_, service) = CreateTestEnvironment(1);
        var dealers = await service.GetDealersAsync(1);
        var dealerId = dealers.First().Id;

        var req = new CreateDealerClientRelationshipRequest(
            DealerId: dealerId,
            ClientBeneficiaryId: 101,
            ClientName: "Logística Nacional S.A. de C.V.",
            OriginSatLocation: "LOC-MTY-01",
            DestinationSatLocation: "LOC-GDL-01",
            ContractReferenceNumber: "CTR-2026-99",
            IsPreferredDealer: true,
            Notes: "Cliente corporativo con entrega directa en patio"
        );

        var rel = await service.CreateDealerClientRelationshipAsync(1, req);

        rel.Should().NotBeNull();
        rel.DealerId.Should().Be(dealerId);
        rel.ClientName.Should().Be("Logística Nacional S.A. de C.V.");
        rel.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task RegisterTransitUnitAndStatusUpdate_ShouldWorkCorrectly()
    {

        var (_, service) = CreateTestEnvironment(1);
        var dealers = await service.GetDealersAsync(1);
        var dealerId = dealers.First().Id;

        var regReq = new RegisterDealerTransitUnitRequest(
            DealerId: dealerId,
            AssignmentOrderId: 550,
            OrderFolio: "PED-2026-9001",
            VehiclePlate: "88-AA-1B",
            VehicleEconomicNumber: "TR-550",
            TrailerEconomicNumber: "REM-102",
            DriverFullName: "Juan Morales",
            VinNumber: "3ALACWDT8KD123456",
            EstimatedArrivalUtc: DateTime.UtcNow.AddDays(1),
            DeliveryEvidenceSlip: "SLIP-9001.PDF"
        );

        var unit = await service.RegisterTransitUnitAsync(1, regReq);

        unit.Should().NotBeNull();
        unit.TransitStatus.Should().Be("EN_TRANSITO");
        unit.VehiclePlate.Should().Be("88-AA-1B");

        var updateReq = new UpdateTransitStatusRequest(
            Id: unit.Id,
            TransitStatus: "ENTREGADO",
            ActualArrivalUtc: DateTime.UtcNow,
            DiscrepancyNotes: "Unidad entregada y recibida en rampa 4 sin daños"
        );
        var updated = await service.UpdateTransitStatusAsync(1, updateReq);

        updated.TransitStatus.Should().Be("ENTREGADO");
        updated.ActualArrivalUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateOrderPricing_ShouldCalculateVatAndRetentionAccurately()
    {

        var (_, service) = CreateTestEnvironment(1);
        var req = new CreateFreightOrderPricingRequest(
            OrderId: 800,
            OrderFolio: "PED-MKT-800",
            BillingConceptId: 1,
            BillingConceptCode: "FLETE-01",
            BillingConceptName: "Servicio de Transporte General",
            SubtotalMxn: 10000m,
            VatPercentage: 16m,
            RetentionVatPercentage: 4m,
            CurrencyCode: "MXN",
            ExchangeRate: 1m
        );

        var pricing = await service.CreateOrderPricingAsync(1, req);

        pricing.Should().NotBeNull();
        pricing.SubtotalMxn.Should().Be(10000m);
        pricing.VatAmountMxn.Should().Be(1600m);
        pricing.RetentionVatAmountMxn.Should().Be(400m);
        pricing.TotalAmountMxn.Should().Be(11200m);
    }

    [Fact]
    public async Task ModifyOrderPricing_ShouldUpdateAndRecordHistorySnapshot()
    {

        var (_, service) = CreateTestEnvironment(1);
        var initialReq = new CreateFreightOrderPricingRequest(
            OrderId: 801,
            OrderFolio: "PED-MKT-801",
            BillingConceptId: 1,
            BillingConceptCode: "FLETE-01",
            BillingConceptName: "Servicio de Transporte General",
            SubtotalMxn: 20000m,
            VatPercentage: 16m,
            RetentionVatPercentage: 4m,
            CurrencyCode: "MXN",
            ExchangeRate: 1m
        );
        var initial = await service.CreateOrderPricingAsync(1, initialReq);

        var modifyReq = new ModifyFreightOrderPricingRequest(
            Id: initial.Id,
            NewSubtotalMxn: 25000m,
            NewVatPercentage: 16m,
            NewRetentionVatPercentage: 4m,
            AuthorizedBy: "Director Comercial Lic. Salvador Ruiz",
            ModificationJustification: "Ajuste por estadías no contempladas y maniobras especiales"
        );
        var modified = await service.ModifyOrderPricingAsync(1, modifyReq);

        modified.SubtotalMxn.Should().Be(25000m);
        modified.VatAmountMxn.Should().Be(4000m);
        modified.RetentionVatAmountMxn.Should().Be(1000m);
        modified.TotalAmountMxn.Should().Be(28000m);

        var histories = await service.GetPricingHistoriesAsync(1, 801);
        histories.Should().NotBeEmpty();
        var latestHistory = histories.First();
        latestHistory.OldSubtotalMxn.Should().Be(20000m);
        latestHistory.NewSubtotalMxn.Should().Be(25000m);
        latestHistory.ChangedBy.Should().Be("Director Comercial Lic. Salvador Ruiz");
    }

    [Fact]
    public async Task CreateCommercialAgreement_ShouldPersistSuccessfully()
    {

        var (_, service) = CreateTestEnvironment(1);
        var req = new CreateCommercialAgreementPricingRequest(
            AgreementFolio: "CONV-AUTO-2026-05",
            ClientBeneficiaryId: 300,
            ClientName: "Distribuidora Automotriz del Bajío",
            RouteDescription: "Silao - Manzanillo",
            PricingScheme: "POR_VIAJE",
            AgreedBaseRateMxn: 18500m,
            HasB1Bonus: true,
            B1BonusPercentage: 5.5m,
            AuthorizedOverheadExpensesMxn: 1200m,
            TermsSummary: "Tarifa fija para ruta Silao - Manzanillo con bono B1"
        );

        var agreement = await service.CreateAgreementPricingAsync(1, req);

        agreement.Should().NotBeNull();
        agreement.AgreementFolio.Should().Be("CONV-AUTO-2026-05");
        agreement.AgreedBaseRateMxn.Should().Be(18500m);
        agreement.B1BonusPercentage.Should().Be(5.5m);
        agreement.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task CreateProjectAndPlacement_ShouldPersistSuccessfully()
    {

        var (_, service) = CreateTestEnvironment(1);
        var dealers = await service.GetDealersAsync(1);
        var dealerId = dealers.First().Id;

        var projReq = new CreateLogisticsProjectRequest(
            ProjectCode: "PRJ-STELLANTIS-2026",
            Name: "Distribución Nodrizas Ramos Arizpe",
            ClientBeneficiaryId: 400,
            ClientName: "Stellantis México",
            StartDateUtc: DateTime.UtcNow,
            TargetCompletionDateUtc: DateTime.UtcNow.AddYears(1),
            AllocatedBudgetMxn: 5000000m,
            ProjectManagerName: "Ing. Carlos Mendoza",
            Description: "Operación de nodrizas para exportación"
        );
        var project = await service.CreateLogisticsProjectAsync(1, projReq);

        var placeReq = new CreateDistributionPlacementOrderRequest(
            DealerId: dealerId,
            OrderId: 901,
            OrderFolio: "PED-NOD-901",
            VehicleId: 42,
            VehiclePlate: "12-BC-3D",
            AssignedDispatcher: "Juan Pérez Rosales",
            Notes: "Unidad nodriza colocada para carga matutina"
        );
        var placement = await service.CreatePlacementOrderAsync(1, placeReq);

        project.Should().NotBeNull();
        project.ProjectCode.Should().Be("PRJ-STELLANTIS-2026");
        project.AllocatedBudgetMxn.Should().Be(5000000m);

        placement.Should().NotBeNull();
        placement.VehiclePlate.Should().Be("12-BC-3D");
        placement.PlacementStatus.Should().Be("COLOCADO");
    }
}
