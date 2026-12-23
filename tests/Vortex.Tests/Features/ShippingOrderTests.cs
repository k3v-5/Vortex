using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public partial class ShippingOrderTests
{
    internal class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "DESPACHADOR_PRUEBAS";
        public string CurrentCompanyRfc { get; set; } = "TEST800101AA1";
        public string CurrentCompanyName { get; set; } = "Compañía 1";
        public bool IsSuperAdmin { get; set; } = false;

        public void SetTenant(int companyId, string companyName)
        {
            CurrentCompanyId = companyId;
            CurrentCompanyName = companyName;
        }
    }

    internal class MockServiceProvider : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(DefaultShippingOrderPolicy))
                return new DefaultShippingOrderPolicy();
            if (serviceType == typeof(StrictProfileShippingOrderPolicy))
                return new StrictProfileShippingOrderPolicy();

            return null;
        }
    }

    internal VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new VortexDbContext(options);
    }

    internal ShippingOrderService CreateService(VortexDbContext context, ITenantContext tenantContext)
    {
        var policyProvider = new TenantPolicyProvider(new MockServiceProvider(), Vortex.Tests.Helpers.TenantTestRuleHelper.CreateStrictProfileCache(2));
        return new ShippingOrderService(
            context,
            policyProvider,
            tenantContext,
            NullLogger<ShippingOrderService>.Instance,
            new CreateShippingOrderRequestValidator(),
            new UpdateShippingOrderRequestValidator(),
            new CreateCargoItemRequestValidator(),
            new AssignVehicleRequestValidator(),
            new IngestEdi204RequestValidator(),
            new UploadDocumentAttachmentRequestValidator(),
            new UpsertMachinerySpecRequestValidator()
        );
    }

    [Fact]
    public void Company1_Should_Allow_Standard_Assignment_Without_Ctpat()
    {
        var policy = new DefaultShippingOrderPolicy();
        var order = new CustomerShippingOrder
        {
            Id = 1,
            Folio = "ORD-01-202610-0001",
            CustomerId = 10
        };
        var assignment = new ShippingOrderVehicleAssignment
        {
            TractorEconomicNumber = "TR-101",
            TrailerEconomicNumber = "REM-501",
            DriverFullName = "Juan Pérez López",
            TractorHasActiveGps = false,
            TractorIsCtpatCertified = false,
            TrailerIsCtpatCertified = false,
            DriverIsCtpatCertified = false
        };

        var (isValid, message) = policy.ValidateVehicleAssignment(order, assignment);

        isValid.Should().BeTrue();
        message.Should().Contain("válida");
    }

    [Fact]
    public void Company2_Should_Reject_Assignment_If_Tractor_Not_Ctpat_Certified()
    {
        var policy = new StrictProfileShippingOrderPolicy();
        var order = new CustomerShippingOrder
        {
            Id = 2,
            Folio = "ORD-02-202610-0001",
            CustomerId = 20
        };
        var assignment = new ShippingOrderVehicleAssignment
        {
            TractorEconomicNumber = "TR-202",
            TrailerEconomicNumber = "REM-602",
            DriverFullName = "Carlos Santana",
            TractorHasActiveGps = true,
            TractorIsCtpatCertified = false,
            TrailerIsCtpatCertified = true,
            DriverIsCtpatCertified = true
        };

        var (isValid, message) = policy.ValidateVehicleAssignment(order, assignment);

        isValid.Should().BeFalse();
        message.Should().Contain("certificación Seguridad / FAST vigente");
    }

    [Fact]
    public void Company2_Should_Reject_Assignment_If_Gps_Not_Active()
    {
        var policy = new StrictProfileShippingOrderPolicy();
        var order = new CustomerShippingOrder
        {
            Id = 2,
            Folio = "ORD-02-202610-0002",
            CustomerId = 20
        };
        var assignment = new ShippingOrderVehicleAssignment
        {
            TractorEconomicNumber = "TR-202",
            TrailerEconomicNumber = "REM-602",
            DriverFullName = "Carlos Santana",
            TractorHasActiveGps = false,
            TractorIsCtpatCertified = true,
            TrailerIsCtpatCertified = true,
            DriverIsCtpatCertified = true
        };

        var (isValid, message) = policy.ValidateVehicleAssignment(order, assignment);

        isValid.Should().BeFalse();
        message.Should().Contain("señal satelital GPS activa");
    }

    [Fact]
    public void Company2_Should_Enforce_Usa_Commercial_Invoice_For_Border_Crossing()
    {
        var policy = new StrictProfileShippingOrderPolicy();
        var order = new CustomerShippingOrder
        {
            Id = 3,
            Folio = "ORD-02-202610-0003",
            CustomerId = 25,
            OrderDate = DateTime.UtcNow,
            ScheduledLoadingDate = DateTime.UtcNow.AddHours(24),
            ScheduledDeliveryDate = DateTime.UtcNow.AddHours(48),
            RequiresUsaCommercialInvoice = true,
            UsaCommercialInvoiceFolio = null
        };

        var (isValid, message) = policy.ValidateOrderCreation(order, new List<ShippingOrderCargoItem>());

        isValid.Should().BeFalse();
        message.Should().Contain("Factura Comercial USA");
    }

    [Fact]
    public void Company2_Digital_Seal_Should_Contain_Sha256_Format()
    {
        var policy = new StrictProfileShippingOrderPolicy();
        var order = new CustomerShippingOrder
        {
            Id = 5,
            Folio = "ORD-02-202610-0005",
            CustomerId = 30,
            ScheduledLoadingDate = DateTime.UtcNow,
            TotalWeightKg = 22000m,
            UsaCommercialInvoiceFolio = "USA-INV-99887"
        };
        var assignment = new ShippingOrderVehicleAssignment
        {
            TractorEconomicNumber = "TR-202",
            TrailerEconomicNumber = "REM-602",
            DriverFullName = "Carlos Santana"
        };

        var seal = policy.GenerateDispatchDigitalSeal(order, assignment);

        seal.Should().NotBeNullOrWhiteSpace();
        seal.Length.Should().Be(64);
    }

    [Fact]
    public async Task ShippingOrderService_CreateOrder_Should_Generate_Sequential_Folio_And_Seal()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(context, tenantContext);

        var request = new CreateShippingOrderRequest(
            CustomerId: 101,
            CustomerName: "Distribuidora Internacional SA",
            CommercialAgreementId: null,
            AgreementFolio: null,
            OriginLocationId: 1,
            OriginLocationName: "CEDIS Monterrey",
            DestinationLocationId: 2,
            DestinationLocationName: "Planta Querétaro",
            RouteId: 5,
            RouteDescription: "Monterrey - Querétaro",
            ScheduledLoadingDate: DateTime.UtcNow.AddHours(8),
            ScheduledDeliveryDate: DateTime.UtcNow.AddHours(24),
            TotalWeightKg: 18500m,
            TotalVolumeM3: 65m,
            TotalDeclaredValue: 250000m,
            Currency: "MXN",
            CargoClassification: "General",
            IsFullLoad: true,
            PalletCount: 24,
            BoxCount: 480,
            BookingReference: "BK-88210",
            ContainerNumber: "CONT-99120",
            SealNumbers: "SEAL-1,SEAL-2",
            ClientInternalFolio: "PO-7711",
            PurchaseOrderNumber: "OC-4422",
            SpecialTransportConditions: "Manejo cuidadoso estiba máx 2",
            FreightRateAmount: 38000m,
            ManeuversAmount: 1500m,
            OtherChargesAmount: 0m,
            FreightRateUsd: 0m,
            ManeuversUsd: 0m,
            OtherChargesUsd: 0m,
            RequiresUsaCommercialInvoice: false,
            UsaCommercialInvoiceFolio: null,
            IsHeavyMachinery: false,
            InitialCargoItems: new List<CreateCargoItemRequest>
            {
                new("Cajas de Envase de Vidrio", 480, "C62", 18500m, 250000m, "78101802", "4A", "KGM", "Cajas de cartón", false, null, null, null, false, null, null, null)
            },
            MachinerySpec: null
        );

        var result = await service.CreateOrderAsync(request, "TEST_DISPATCHER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("ORD-01-");
        result.Value.DispatchDigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.CargoItems.Should().HaveCount(1);
    }

    [Fact]
    public async Task ShippingOrderService_AssignVehicle_Should_Update_Status_To_Assigned()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(context, tenantContext);

        var createResult = await service.CreateOrderAsync(new CreateShippingOrderRequest(
            CustomerId: 102,
            CustomerName: "Aceros del Norte SA",
            CommercialAgreementId: null,
            AgreementFolio: null,
            OriginLocationId: 1,
            OriginLocationName: "Monterrey",
            DestinationLocationId: 2,
            DestinationLocationName: "San Luis Potosí",
            RouteId: 3,
            RouteDescription: "Monterrey - SLP",
            ScheduledLoadingDate: DateTime.UtcNow.AddHours(12),
            ScheduledDeliveryDate: DateTime.UtcNow.AddHours(28),
            TotalWeightKg: 20000m,
            TotalVolumeM3: 50m,
            TotalDeclaredValue: 500000m,
            Currency: "MXN",
            CargoClassification: "General",
            IsFullLoad: true,
            PalletCount: 10,
            BoxCount: 0,
            BookingReference: null,
            ContainerNumber: null,
            SealNumbers: null,
            ClientInternalFolio: null,
            PurchaseOrderNumber: null,
            SpecialTransportConditions: null,
            FreightRateAmount: 25000m,
            ManeuversAmount: 0m,
            OtherChargesAmount: 0m,
            FreightRateUsd: 0m,
            ManeuversUsd: 0m,
            OtherChargesUsd: 0m,
            RequiresUsaCommercialInvoice: false,
            UsaCommercialInvoiceFolio: null,
            IsHeavyMachinery: false,
            InitialCargoItems: null,
            MachinerySpec: null
        ), "DISPATCHER");

        createResult.IsSuccess.Should().BeTrue();
        var orderId = createResult.Value.Id;

        var assignRequest = new AssignVehicleRequest(
            TractorUnitId: 10,
            TractorEconomicNumber: "T-100",
            TractorPlateNumber: "88-AA-1X",
            TractorHasActiveGps: true,
            TractorIsCtpatCertified: false,
            TrailerUnitId: 20,
            TrailerEconomicNumber: "R-200",
            TrailerPlateNumber: "77-BB-2Y",
            TrailerType: "Plataforma",
            TrailerIsCtpatCertified: false,
            SecondaryTrailerUnitId: null,
            SecondaryTrailerEconomicNumber: null,
            DollyUnitId: null,
            DollyEconomicNumber: null,
            DriverEmployeeId: 30,
            DriverFullName: "Roberto Garza Cantú",
            DriverLicenseNumber: "LIC-NL-998811",
            DriverIsCtpatCertified: false,
            ReleaseNotes: "Asignación estándar E1"
        );

        var assignResult = await service.AssignVehicleAsync(orderId, assignRequest, "DISPATCHER");

        assignResult.IsSuccess.Should().BeTrue();
        assignResult.Value.Status.Should().Be("Assigned");
        assignResult.Value.VehicleAssignments.Should().HaveCount(1);
        assignResult.Value.VehicleAssignments[0].TractorEconomicNumber.Should().Be("T-100");
    }
}
