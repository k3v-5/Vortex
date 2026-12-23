using Vortex.Infrastructure.Data;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Procurement.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class ProcurementPaymentCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.PurchaseOrderAuthorizations.AnyAsync(a => a.CompanyId == companyId, ct))
            return;

        var auth1 = new PurchaseOrderAuthorization
        {
            CompanyId = companyId,
            PurchaseOrderId = 1001,
            PurchaseOrderFolio = "OC-2026-1001",
            SupplierId = 501,
            SupplierName = "Distribuidora Diésel y Refacciones del Centro S.A.",
            TotalAmountMxn = 18500.00m,
            AuthorizationStatus = "AUTORIZADA",
            RequiresTieredAuthorization = true,
            AuthorizedBy = "Ing. Roberto Garza (Director de Operaciones)",
            AuthorizationDateUtc = DateTime.UtcNow.AddDays(-2),
            OperationalBaseCode = "BASE-MTY",
            CreatedBy = "SEED_ADMIN"
        };

        var auth2 = new PurchaseOrderAuthorization
        {
            CompanyId = companyId,
            PurchaseOrderId = 1002,
            PurchaseOrderFolio = "OC-2026-1002",
            SupplierId = 502,
            SupplierName = "Lubricantes y Filtros Industriales de México S.A.",
            TotalAmountMxn = 4200.00m,
            AuthorizationStatus = "PENDIENTE",
            RequiresTieredAuthorization = false,
            OperationalBaseCode = "BASE-GDL",
            CreatedBy = "SEED_ADMIN"
        };

        dbContext.PurchaseOrderAuthorizations.AddRange(auth1, auth2);
        await dbContext.SaveChangesAsync(ct);

        var line1 = new PurchaseOrderLineItem
        {
            CompanyId = companyId,
            PurchaseOrderId = 1001,
            PurchaseOrderFolio = "OC-2026-1001",
            LineItemNumber = 1,
            ProductCode = "REF-FILT-01",
            Description = "Filtro de combustible primario para tractocamión Kenworth T680",
            Quantity = 10,
            UnitPriceMxn = 850.00m,
            SubtotalMxn = 8500.00m,
            VatRatePercentage = 16m,
            VatAmountMxn = 1360.00m,
            TotalMxn = 9860.00m,
            UnitOfMeasure = "PZA",
            PartCategory = "REFACCIONES",
            CreatedBy = "SEED_ADMIN"
        };

        var line2 = new PurchaseOrderLineItem
        {
            CompanyId = companyId,
            PurchaseOrderId = 1001,
            PurchaseOrderFolio = "OC-2026-1001",
            LineItemNumber = 2,
            ProductCode = "REF-BAL-04",
            Description = "Balata de freno neumático para eje tándem Meritor",
            Quantity = 8,
            UnitPriceMxn = 930.00m,
            SubtotalMxn = 7440.00m,
            VatRatePercentage = 16m,
            VatAmountMxn = 1190.40m,
            TotalMxn = 8630.40m,
            UnitOfMeasure = "JGO",
            PartCategory = "FRENOS",
            CreatedBy = "SEED_ADMIN"
        };

        dbContext.PurchaseOrderLineItems.AddRange(line1, line2);

        var link1 = new InvoicePurchaseOrderLink
        {
            CompanyId = companyId,
            SupplierInvoiceId = 801,
            SupplierInvoiceFolio = "FAC-DDR-4421",
            FiscalUuid = "A1B2C3D4-E5F6-7890-ABCD-1234567890AB",
            PurchaseOrderId = 1001,
            PurchaseOrderFolio = "OC-2026-1001",
            LinkedAmountMxn = 18490.40m,
            InvoiceTotalMxn = 18490.40m,
            PendingBalanceMxn = 0.00m,
            LinkStatus = "CONCILIADO",
            Notes = "Factura conciliada con orden de compra y XML validado en bóveda SAT.",
            CreatedBy = "SEED_ADMIN"
        };

        dbContext.InvoicePurchaseOrderLinks.Add(link1);

        var part1 = new InvoicePartRelationship
        {
            CompanyId = companyId,
            SupplierInvoiceId = 801,
            SupplierInvoiceFolio = "FAC-DDR-4421",
            PartCode = "REF-FILT-01",
            PartName = "Filtro de combustible primario T680",
            WorkOrderId = 301,
            Quantity = 10,
            UnitCostMxn = 850.00m,
            TotalCostMxn = 8500.00m,
            IsInventoryItem = true,
            WarehouseCode = "ALM-MTY",
            CreatedBy = "SEED_ADMIN"
        };

        dbContext.InvoicePartRelationships.Add(part1);

        var batch1 = new PaymentSchedulingBatch
        {
            CompanyId = companyId,
            BatchFolio = "LOTE-PAGOS-2026-001",
            ScheduledPaymentDateUtc = DateTime.UtcNow.AddDays(1),
            BankAccountId = 1,
            BankAccountNumber = "BBVA-0123456789",
            CurrencyCode = "MXN",
            TotalBatchAmountMxn = 18490.40m,
            TotalItemsCount = 1,
            BatchStatus = "PROGRAMADO",
            ApprovedBy = "Lic. Fernando Salgado (Tesorero)",
            Remarks = "Lote semanal de pago a proveedores críticos de refacciones de flota.",
            CreatedBy = "SEED_ADMIN"
        };

        dbContext.PaymentSchedulingBatches.Add(batch1);
        await dbContext.SaveChangesAsync(ct);

        var item1 = new PaymentSchedulingItem
        {
            CompanyId = companyId,
            BatchId = batch1.Id,
            SupplierInvoiceId = 801,
            SupplierInvoiceFolio = "FAC-DDR-4421",
            SupplierId = 501,
            SupplierName = "Distribuidora Diésel y Refacciones del Centro S.A.",
            ScheduledAmountMxn = 18490.40m,
            RemainingBalanceMxn = 0.00m,
            CommissionPercentage = 0m,
            CommissionAmountMxn = 0m,
            PaymentMethodCode = "03",
            PaymentStatus = "PROGRAMADO",
            CreatedBy = "SEED_ADMIN"
        };

        dbContext.PaymentSchedulingItems.Add(item1);

        var req1 = new WarehousePurchaseRequisition
        {
            CompanyId = companyId,
            RequisitionFolio = "REQ-ALM-2026-045",
            DepartmentCode = "TALLER",
            RequestedBy = "Mecánico Líder Carlos Benítez",
            RequiredDateUtc = DateTime.UtcNow.AddDays(3),
            EstimatedCostMxn = 12000.00m,
            Status = "PENDIENTE",
            Justification = "Reposición de stock crítico de tambores de freno para semirremolques nodriza.",
            CreatedBy = "SEED_ADMIN"
        };

        dbContext.WarehousePurchaseRequisitions.Add(req1);

        var rcpt1 = new GoodsReceiptConfirmation
        {
            CompanyId = companyId,
            ReceiptFolio = "REC-ALM-2026-012",
            PurchaseOrderId = 1001,
            PurchaseOrderFolio = "OC-2026-1001",
            WarehouseId = 1,
            WarehouseName = "Almacén Central Monterrey",
            ReceiverName = "Almacenista Juan Pérez",
            ReceiptDateUtc = DateTime.UtcNow.AddDays(-1),
            HasDiscrepancy = false,
            DiscrepancyNotes = string.Empty,
            IsLiberated = true,
            LiberationDateUtc = DateTime.UtcNow.AddDays(-1),
            CreatedBy = "SEED_ADMIN"
        };

        dbContext.GoodsReceiptConfirmations.Add(rcpt1);

        await dbContext.SaveChangesAsync(ct);
    }

}
