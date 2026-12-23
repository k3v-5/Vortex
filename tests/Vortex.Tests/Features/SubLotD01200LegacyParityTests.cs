using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01200LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01200_{Guid.NewGuid():N}")
            .Options);

    private static GeneralLedgerService CreateGlService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateJournalEntryCommand>>(),
        Mock.Of<IValidator<ApplyJournalEntryCommand>>(),
        Mock.Of<IValidator<CancelJournalEntryCommand>>(),
        Mock.Of<IValidator<CreateAccountingAccountCommand>>(),
        Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(),
        Mock.Of<IValidator<GenerateDiotLayoutCommand>>());

    private static FleetMasterService CreateFleetService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        NullLogger<FleetMasterService>.Instance,
        Mock.Of<IValidator<CreateUnitRequest>>(),
        Mock.Of<IValidator<UpdateUnitRequest>>(),
        Mock.Of<IValidator<CreateCompanyRequest>>(),
        Mock.Of<IValidator<UpdateCompanyRequest>>());

    [Fact]
    public async Task L1082_LoanReturnsReport_ShouldEnforceOverReturnAndPendingQtyGuards()
    {
        await using var ctx = CreateDbContext();

        var catType = new ToolAccessoryTypeCatalog { CompanyId = CompanyOne, Code = "ACC", Name = "Accesorios" };
        var catSub = new ToolAccessorySubTypeCatalog { CompanyId = CompanyOne, TypeId = 1, Code = "CIN", Name = "Cinchos" };
        ctx.ToolAccessoryTypeCatalogs.Add(catType);
        ctx.ToolAccessorySubTypeCatalogs.Add(catSub);
        await ctx.SaveChangesAsync();

        var header = new ToolAccessoryAssignmentHeader
        {
            CompanyId = CompanyOne,
            TypeId = catType.Id,
            SubTypeId = catSub.Id,
            DestinationText = "TALLER CENTRAL",
            Observations = "Prestamo inicial",
            Status = "ACTIVO"
        };
        var detail = new ToolAccessoryAssignmentDetail
        {
            CompanyId = CompanyOne,
            WorkerId = 71,
            WorkerName = "Pedro Mecanico",
            UnitId = 15,
            UnitEconomicNumber = "TR-200",
            Status = "PENDIENTE"
        };
        var prodItem = new ToolAccessoryAssignmentProductItem
        {
            CompanyId = CompanyOne,
            ProductId = 500,
            WarehouseId = 1,
            RequestedQuantity = 5m,
            AssignedQuantity = 5m,
            ConfirmedQuantity = 0m,
            ReturnedQuantity = 0m,
            Status = "PENDIENTE"
        };
        detail.ProductItems.Add(prodItem);
        header.Details.Add(detail);
        ctx.ToolAccessoryAssignmentHeaders.Add(header);
        await ctx.SaveChangesAsync();

        var svc = new CorporateGovernanceService(
            ctx,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<ITenantContext>(),
            NullLogger<CorporateGovernanceService>.Instance);

        var hdrRes = await svc.GetLoanReturnHeaderLegacyAsync(CompanyOne, header.Id);
        hdrRes.IsSuccess.Should().BeTrue();
        hdrRes.Value!.LoanTypeName.Should().Be("Accesorios");
        hdrRes.Value.TotalPendingQty.Should().Be(5m);

        var overRes = await svc.SubmitLoanProductReturnQuantitiesLegacyAsync(
            new SubmitLoanProductReturnQuantitiesLegacyRequest(
                CompanyOne,
                detail.Id,
                new List<LoanReturnLineQuantityRequest> { new(prodItem.Id, 6m, 0) }));
        overRes.IsSuccess.Should().BeFalse();
        overRes.ErrorCode.Should().Be("EXCEEDS_LOANED_QTY");

        var partialRes = await svc.SubmitLoanProductReturnQuantitiesLegacyAsync(
            new SubmitLoanProductReturnQuantitiesLegacyRequest(
                CompanyOne,
                detail.Id,
                new List<LoanReturnLineQuantityRequest> { new(prodItem.Id, 2m, 0) },
                "almacen"));
        partialRes.IsSuccess.Should().BeTrue();
        partialRes.Value!.TotalReturnedQty.Should().Be(2m);

        var bulkRes = await svc.BulkReturnAllLoanProductsLegacyAsync(
            new BulkReturnAllLoanProductsLegacyRequest(CompanyOne, new List<int> { detail.Id }, "almacen"));
        bulkRes.IsSuccess.Should().BeTrue();
        bulkRes.Value!.TotalReturnedQty.Should().Be(3m);

        var secondBulk = await svc.BulkReturnAllLoanProductsLegacyAsync(
            new BulkReturnAllLoanProductsLegacyRequest(CompanyOne, new List<int> { detail.Id }, "almacen"));
        secondBulk.IsSuccess.Should().BeFalse();
        secondBulk.ErrorCode.Should().Be("PENDING_RETURN_REQUIRED");
    }

    [Fact]
    public async Task L1083_DiotSatReport_ShouldFilterFormatPipeLinesAndAggregateTaxes()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        ctx.DiotVendorOperationRecords.Add(new DiotVendorOperationRecord
        {
            CompanyId = CompanyOne,
            FiscalYear = nowUtc.Year,
            FiscalMonth = nowUtc.Month,
            VendorId = 90,
            VendorName = "Refacciones Norte SA",
            VendorRfc = "RNO900101AA1",
            ThirdPartyType = DiotThirdPartyType.ProveedorNacional,
            OperationType = DiotOperationType.PrestacionServiciosProfesionales,
            BasePaidAt16Vat = 10000m,
            BasePaidAt8VatBorder = 0m,
            BasePaidAt0Vat = 500m,
            ExemptAmount = 200m,
            RetainedVatAmount = 400m,
            TotalPaidAmount = 11200m,
            FiscalUuid = "UUID-DIOT-200",
            CryptographicHash = "HASH200"
        });
        await ctx.SaveChangesAsync();

        var svc = CreateGlService(ctx);
        var res = await svc.QueryDiotSatReportLegacyAsync(CompanyOne, nowUtc.Year, nowUtc.Month, vendorRfc: "RNO900");
        res.IsSuccess.Should().BeTrue();
        res.Value!.VendorCount.Should().Be(1);
        res.Value.TotalBase16.Should().Be(10000m);
        res.Value.TotalRetainedVat.Should().Be(400m);
        res.Value.Items[0].BatchLayoutLine.Should().Contain("04|85|RNO900101AA1||Refacciones Norte SA|10000|0|500|200|400");
    }

    [Fact]
    public async Task L1084_And_L1087_WarehouseInboundAndStockReports_ShouldFilterAndTotal()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var receipt = new WarehouseInboundReceipt
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 1,
            ReceiptFolio = "ENT-200-01",
            PurchaseOrderId = 401,
            PurchaseOrderFolio = "OC-200",
            SupplierName = "Proveedora Diesel",
            SupplierRfc = "PDI010101AAA",
            SupplierInvoiceOrRemision = "FAC-200",
            ReceiptDateUtc = nowUtc,
            ReceivedByEmployeeName = "Juan Almacen",
            Currency = "MXN",
            SubtotalAmount = 2000m,
            VatAmount = 320m,
            TotalAmount = 2320m,
            Status = WarehouseInboundStatus.Recibido,
            Items = new List<WarehouseInboundItem>
            {
                new()
                {
                    ProductCode = "INY-200",
                    Description = "Inyector Heavy Duty",
                    UnitOfMeasure = "PZA",
                    QuantityReceived = 2m,
                    UnitCost = 1000m,
                    TotalCost = 2000m
                }
            }
        };
        ctx.WarehouseInboundReceipts.Add(receipt);

        ctx.WarehouseStockItems.AddRange(
            new WarehouseStockItem
            {
                CompanyId = CompanyOne,
                WarehouseStoreId = 1,
                WarehouseCode = "ALM-MTY",
                ProductId = 201,
                ProductCode = "INY-200",
                Description = "Inyector Heavy Duty",
                ProductCategory = "MOTOR",
                BinLocation = "A1-R2",
                Aisle = "A1",
                Rack = "R2",
                Shelf = "E3",
                CurrentPhysicalStock = 10m,
                AverageUnitCost = 1000m,
                TotalInventoryValue = 10000m,
                IsActive = true
            },
            new WarehouseStockItem
            {
                CompanyId = CompanyOne,
                WarehouseStoreId = 2,
                WarehouseCode = "ALM-GDL",
                ProductId = 202,
                ProductCode = "LL-200",
                Description = "Llanta Direccional",
                ProductCategory = "LLANTAS",
                CurrentPhysicalStock = 4m,
                AverageUnitCost = 4000m,
                TotalInventoryValue = 16000m,
                IsActive = true
            });
        await ctx.SaveChangesAsync();

        var svc = new WarehouseInventoryService(ctx, Mock.Of<ITenantPolicyProvider>());

        var inbRes = await svc.QueryWarehouseInboundReportLegacyAsync(CompanyOne, productCode: "INY-200");
        inbRes.IsSuccess.Should().BeTrue();
        inbRes.Value!.RowCount.Should().Be(1);
        inbRes.Value.GrandTotalAmount.Should().Be(2320m);

        var stkRes = await svc.QueryWarehouseStockByWarehouseReportLegacyAsync(CompanyOne, warehouseCode: "ALM-MTY", aisle: "A1");
        stkRes.IsSuccess.Should().BeTrue();
        stkRes.Value!.AvailableWarehouses.Should().Contain(new[] { "ALM-GDL", "ALM-MTY" });
        stkRes.Value.RowCount.Should().Be(1);
        stkRes.Value.TotalInventoryValuationMxn.Should().Be(10000m);
    }

    [Fact]
    public async Task L1085_And_L1086_CustomerStatementAndEvidences_ShouldSumCurrenciesCreateCrAndFilter()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var invMxn = new FreightInvoice
        {
            CompanyId = CompanyOne,
            Serie = "F",
            Folio = "EC-201",
            CustomerId = 301,
            CustomerName = "Logistica Cliente 200",
            CustomerRfc = "LCL200101AA1",
            Currency = "MXN",
            ExchangeRate = 1.0m,
            Subtotal = 5000m,
            VatAmount = 800m,
            RetentionVatAmount = 200m,
            TotalAmount = 5600m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = "UUID-EC-201",
            CreatedAtUtc = nowUtc
        };
        var invDraft = new FreightInvoice
        {
            CompanyId = CompanyOne,
            Serie = "F",
            Folio = "EC-202",
            CustomerId = 301,
            CustomerName = "Logistica Cliente 200",
            CustomerRfc = "LCL200101AA1",
            Currency = "USD",
            ExchangeRate = 20.0m,
            Subtotal = 1000m,
            VatAmount = 0m,
            RetentionVatAmount = 0m,
            TotalAmount = 1000m,
            Status = FreightInvoiceStatus.Draft,
            CreatedAtUtc = nowUtc
        };
        ctx.FreightInvoices.AddRange(invMxn, invDraft);

        ctx.TripAttachmentDossierLegacyRecords.Add(new TripAttachmentDossierLegacyRecord
        {
            CompanyId = CompanyOne,
            DossierFolio = "EXP-200-01",
            TripFolio = "BIT-200-01",
            ClientName = "Logistica Cliente 200",
            DriverName = "Operador Evidencia",
            TractorNumber = "TR-200",
            AttachmentTypeCode = "POD",
            AttachmentTypeName = "Evidencia Entrega",
            UploadedDocumentsCount = 3,
            ValidatedDocumentsCount = 3,
            IsReleasedForBilling = true,
            Status = "LIBERADO",
            CreatedAtUtc = nowUtc
        });
        await ctx.SaveChangesAsync();

        var billSvc = new FreightBillingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<FreightBillingService>.Instance);

        var stStamped = await billSvc.QueryCustomerAccountStatementReportLegacyAsync(CompanyOne, customerId: 301, includeInTransit: false);
        stStamped.IsSuccess.Should().BeTrue();
        stStamped.Value!.RowCount.Should().Be(1);
        stStamped.Value.TotalMxn.Should().Be(5600m);

        var stAll = await billSvc.QueryCustomerAccountStatementReportLegacyAsync(CompanyOne, customerId: 301, includeInTransit: true);
        stAll.IsSuccess.Should().BeTrue();
        stAll.Value!.RowCount.Should().Be(2);
        stAll.Value.TotalUsd.Should().Be(1000m);

        var crRes = await billSvc.CreateContraReceiptFromStatementLegacyAsync(
            new CreateContraReceiptFromStatementLegacyRequest(CompanyOne, 301, "Logistica Cliente 200", new List<int> { invMxn.Id }));
        crRes.IsSuccess.Should().BeTrue();
        crRes.Value!.LinkedInvoicesCount.Should().Be(1);
        crRes.Value.TotalLinkedAmount.Should().Be(5600m);

        var fleetSvc = CreateFleetService(ctx);
        var evRes = await fleetSvc.QueryCustomerEvidencesReportLegacyAsync(CompanyOne, tripFolio: "BIT-200", isReleasedForBilling: true);
        evRes.IsSuccess.Should().BeTrue();
        evRes.Value!.RowCount.Should().Be(1);
        evRes.Value.TotalUploadedDocs.Should().Be(3);
    }
}
