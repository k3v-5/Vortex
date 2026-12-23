using Vortex.Application.Features.Procurement.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementPaymentService
{
    private static PurchaseOrderAuthorizationDto MapToDto(PurchaseOrderAuthorization a) =>
        new(a.Id, a.CompanyId, a.PurchaseOrderId, a.PurchaseOrderFolio, a.SupplierId, a.SupplierName,
            a.TotalAmountMxn, a.AuthorizationStatus, a.RequiresTieredAuthorization, a.AuthorizedBy,
            a.AuthorizationDateUtc, a.RejectionReason, a.OperationalBaseCode, a.CreatedAtUtc);

    private static PurchaseOrderLineItemDto MapToDto(PurchaseOrderLineItem l) =>
        new(l.Id, l.CompanyId, l.PurchaseOrderId, l.PurchaseOrderFolio, l.LineItemNumber, l.ProductCode,
            l.Description, l.Quantity, l.UnitPriceMxn, l.SubtotalMxn, l.VatRatePercentage, l.VatAmountMxn,
            l.TotalMxn, l.UnitOfMeasure, l.PartCategory);

    private static InvoicePurchaseOrderLinkDto MapToDto(InvoicePurchaseOrderLink l) =>
        new(l.Id, l.CompanyId, l.SupplierInvoiceId, l.SupplierInvoiceFolio, l.FiscalUuid, l.PurchaseOrderId,
            l.PurchaseOrderFolio, l.LinkedAmountMxn, l.InvoiceTotalMxn, l.PendingBalanceMxn, l.LinkStatus,
            l.Notes, l.CreatedAtUtc);

    private static InvoicePartRelationshipDto MapToDto(InvoicePartRelationship p) =>
        new(p.Id, p.CompanyId, p.SupplierInvoiceId, p.SupplierInvoiceFolio, p.PartCode, p.PartName,
            p.WorkOrderId, p.Quantity, p.UnitCostMxn, p.TotalCostMxn, p.IsInventoryItem, p.WarehouseCode);

    private static PaymentSchedulingBatchDto MapToDto(PaymentSchedulingBatch b) =>
        new(b.Id, b.CompanyId, b.BatchFolio, b.ScheduledPaymentDateUtc, b.BankAccountId, b.BankAccountNumber,
            b.CurrencyCode, b.TotalBatchAmountMxn, b.TotalItemsCount, b.BatchStatus, b.ApprovedBy,
            b.Remarks, b.CreatedAtUtc);

    private static PaymentSchedulingItemDto MapToDto(PaymentSchedulingItem i) =>
        new(i.Id, i.CompanyId, i.BatchId, i.SupplierInvoiceId, i.SupplierInvoiceFolio, i.SupplierId,
            i.SupplierName, i.ScheduledAmountMxn, i.RemainingBalanceMxn, i.CommissionPercentage,
            i.CommissionAmountMxn, i.PaymentMethodCode, i.PaymentStatus);

    private static MassivePaymentDisbursementDto MapToDto(MassivePaymentDisbursement d) =>
        new(d.Id, d.CompanyId, d.DisbursementFolio, d.BatchId, d.AccountingVoucherId, d.BankingReference,
            d.TotalDisbursedMxn, d.DisbursementDateUtc, d.ExecutedBy, d.BankConfirmationSlip, d.ExecutionNotes);

    private static WarehousePurchaseRequisitionDto MapToDto(WarehousePurchaseRequisition r) =>
        new(r.Id, r.CompanyId, r.RequisitionFolio, r.DepartmentCode, r.RequestedBy, r.RequiredDateUtc,
            r.EstimatedCostMxn, r.Status, r.ConvertedToPurchaseOrderId, r.Justification, r.CreatedAtUtc);

    private static GoodsReceiptConfirmationDto MapToDto(GoodsReceiptConfirmation r) =>
        new(r.Id, r.CompanyId, r.ReceiptFolio, r.PurchaseOrderId, r.PurchaseOrderFolio, r.WarehouseId,
            r.WarehouseName, r.ReceiverName, r.ReceiptDateUtc, r.HasDiscrepancy, r.DiscrepancyNotes,
            r.IsLiberated, r.LiberationDateUtc);
}
