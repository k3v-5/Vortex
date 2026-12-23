using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public partial class ShippingOrderTests
{
    [Fact]
    public async Task ShippingOrderService_AssignVehicle_E2_Should_Fail_If_Driver_Not_Ctpat()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 2 };
        var service = CreateService(context, tenantContext);

        var createResult = await service.CreateOrderAsync(new CreateShippingOrderRequest(
            CustomerId: 201,
            CustomerName: "Global Auto Parts Logistics",
            CommercialAgreementId: null,
            AgreementFolio: null,
            OriginLocationId: 1,
            OriginLocationName: "Saltillo",
            DestinationLocationId: 2,
            DestinationLocationName: "Laredo TX",
            RouteId: 8,
            RouteDescription: "Saltillo - Nuevo Laredo",
            ScheduledLoadingDate: DateTime.UtcNow.AddHours(24),
            ScheduledDeliveryDate: DateTime.UtcNow.AddHours(48),
            TotalWeightKg: 15000m,
            TotalVolumeM3: 40m,
            TotalDeclaredValue: 800000m,
            Currency: "USD",
            CargoClassification: "General",
            IsFullLoad: true,
            PalletCount: 18,
            BoxCount: 0,
            BookingReference: null,
            ContainerNumber: null,
            SealNumbers: null,
            ClientInternalFolio: null,
            PurchaseOrderNumber: null,
            SpecialTransportConditions: null,
            FreightRateAmount: 0m,
            ManeuversAmount: 0m,
            OtherChargesAmount: 0m,
            FreightRateUsd: 2200m,
            ManeuversUsd: 150m,
            OtherChargesUsd: 0m,
            RequiresUsaCommercialInvoice: true,
            UsaCommercialInvoiceFolio: "INV-USA-2026-99",
            IsHeavyMachinery: false,
            InitialCargoItems: null,
            MachinerySpec: null
        ), "DISPATCHER");

        createResult.IsSuccess.Should().BeTrue();
        var orderId = createResult.Value.Id;

        var assignRequest = new AssignVehicleRequest(
            TractorUnitId: 50,
            TractorEconomicNumber: "T-500",
            TractorPlateNumber: "99-CC-1Z",
            TractorHasActiveGps: true,
            TractorIsCtpatCertified: true,
            TrailerUnitId: 60,
            TrailerEconomicNumber: "R-600",
            TrailerPlateNumber: "66-DD-2W",
            TrailerType: "Caja Seca",
            TrailerIsCtpatCertified: true,
            SecondaryTrailerUnitId: null,
            SecondaryTrailerEconomicNumber: null,
            DollyUnitId: null,
            DollyEconomicNumber: null,
            DriverEmployeeId: 70,
            DriverFullName: "Conductor Sin Certificado",
            DriverLicenseNumber: "LIC-EXP-001",
            DriverIsCtpatCertified: false,
            ReleaseNotes: null
        );

        var assignResult = await service.AssignVehicleAsync(orderId, assignRequest, "DISPATCHER");

        assignResult.IsSuccess.Should().BeFalse();
        assignResult.Error.Should().Contain("certificación Seguridad / FAST aprobada");
    }

    [Fact]
    public async Task ShippingOrderService_IngestEdi204_Should_Create_Order_And_Edi_Log()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(context, tenantContext);

        var ediRequest = new IngestEdi204Request(
            PartnerCode: "WALMART_EDI",
            ControlNumber: "000049281",
            RawEdiPayload: "ISA*00*...GS*SM*...ST*204*0001~B2**WMT*...SE*15*0001~GE*1~",
            CustomerName: "Nueva Wal Mart de Mexico",
            OriginLocation: "CEDIS San Martin Obispo",
            DestinationLocation: "Tienda Supercenter Cumbres",
            ScheduledLoadingDate: DateTime.UtcNow.AddHours(12),
            ScheduledDeliveryDate: DateTime.UtcNow.AddHours(36),
            TotalWeightKg: 14000m,
            BookingReference: "WMT-BK-10029",
            ContainerNumber: "WMTU-482019"
        );

        var result = await service.IngestEdi204TenderAsync(ediRequest, "EDI_ROUTER");

        result.IsSuccess.Should().BeTrue();
        result.Value.IsExternalEdi.Should().BeTrue();
        result.Value.EdiTransactionType.Should().Be("EDI_204");
        result.Value.EdiTransactions.Should().HaveCount(1);
        result.Value.EdiTransactions[0].TransactionSetId.Should().Be("204");
    }

    [Fact]
    public async Task ShippingOrderService_UploadDocumentAttachment_Should_Store_Sha256_And_Link_Usa_Invoice()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service = CreateService(context, tenantContext);

        var orderRes = await service.CreateOrderAsync(new CreateShippingOrderRequest(
            CustomerId: 103,
            CustomerName: "Comercializadora Fronteriza",
            CommercialAgreementId: null,
            AgreementFolio: null,
            OriginLocationId: 1,
            OriginLocationName: "Guadalajara",
            DestinationLocationId: 2,
            DestinationLocationName: "Laredo",
            RouteId: 1,
            RouteDescription: "GDL - LAR",
            ScheduledLoadingDate: DateTime.UtcNow.AddHours(10),
            ScheduledDeliveryDate: DateTime.UtcNow.AddHours(30),
            TotalWeightKg: 10000m,
            TotalVolumeM3: 30m,
            TotalDeclaredValue: 100000m,
            Currency: "USD",
            CargoClassification: "General",
            IsFullLoad: true,
            PalletCount: 12,
            BoxCount: 0,
            BookingReference: null,
            ContainerNumber: null,
            SealNumbers: null,
            ClientInternalFolio: null,
            PurchaseOrderNumber: null,
            SpecialTransportConditions: null,
            FreightRateAmount: 0m,
            ManeuversAmount: 0m,
            OtherChargesAmount: 0m,
            FreightRateUsd: 1800m,
            ManeuversUsd: 0m,
            OtherChargesUsd: 0m,
            RequiresUsaCommercialInvoice: false,
            UsaCommercialInvoiceFolio: null,
            IsHeavyMachinery: false,
            InitialCargoItems: null,
            MachinerySpec: null
        ), "DISPATCHER");

        var orderId = orderRes.Value.Id;
        var fakePdfBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("%PDF-1.4 TEST COMMERCIAL INVOICE CONTENT"));

        var uploadReq = new UploadDocumentAttachmentRequest(
            DocumentCategory: "UsaCommercialInvoice",
            OriginalFileName: "FacturaComercialUSA_FRO_9918.pdf",
            FileContentBase64: fakePdfBase64,
            ContentType: "application/pdf",
            Description: "Factura comercial para pedimento aduanal"
        );

        var docResult = await service.UploadDocumentAttachmentAsync(orderId, uploadReq, "DOC_OFFICER");

        docResult.IsSuccess.Should().BeTrue();
        docResult.Value.Should().NotBeNull();
        docResult.Value!.DigitalSignatureSha256.Should().NotBeNullOrWhiteSpace();
        docResult.Value.DigitalSignatureSha256!.Length.Should().Be(64);

        var refreshed = await service.GetOrderByIdAsync(orderId);
        refreshed.Value.Should().NotBeNull();
        refreshed.Value!.RequiresUsaCommercialInvoice.Should().BeTrue();
        refreshed.Value.UsaCommercialInvoiceFolio.Should().Be("FacturaComercialUSA_FRO_9918");
    }

    [Fact]
    public async Task ShippingOrderService_Tenant_Isolation_Should_Not_Leak_Orders()
    {
        var dbName = Guid.NewGuid().ToString();
        using var context = CreateInMemoryDbContext(dbName);
        var tenantContext = new TestTenantContext { CurrentCompanyId = 1 };
        var service1 = CreateService(context, tenantContext);

        await service1.CreateOrderAsync(new CreateShippingOrderRequest(
            CustomerId: 101,
            CustomerName: "Cliente Empresa 1",
            CommercialAgreementId: null,
            AgreementFolio: null,
            OriginLocationId: 1,
            OriginLocationName: "Monterrey",
            DestinationLocationId: 2,
            DestinationLocationName: "Saltillo",
            RouteId: 1,
            RouteDescription: "MTY - SAL",
            ScheduledLoadingDate: DateTime.UtcNow.AddHours(8),
            ScheduledDeliveryDate: DateTime.UtcNow.AddHours(14),
            TotalWeightKg: 5000m,
            TotalVolumeM3: 15m,
            TotalDeclaredValue: 50000m,
            Currency: "MXN",
            CargoClassification: "General",
            IsFullLoad: true,
            PalletCount: 5,
            BoxCount: 0,
            BookingReference: null,
            ContainerNumber: null,
            SealNumbers: null,
            ClientInternalFolio: null,
            PurchaseOrderNumber: null,
            SpecialTransportConditions: null,
            FreightRateAmount: 8000m,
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
        ), "DISPATCHER_E1");

        tenantContext.CurrentCompanyId = 2;
        var service2 = CreateService(context, tenantContext);

        var ordersE2 = await service2.GetPagedOrdersAsync();

        ordersE2.IsSuccess.Should().BeTrue();
        ordersE2.Value.TotalCount.Should().Be(0);
    }
}
