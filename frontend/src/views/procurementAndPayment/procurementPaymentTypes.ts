export type {
  ProcurementPaymentKpisDto,
  PurchaseOrderAuthorizationDto,
  CreatePurchaseOrderAuthorizationRequest,
  DecidePurchaseOrderAuthorizationRequest,
  PurchaseOrderLineItemDto,
  CreatePurchaseOrderLineItemRequest,
  InvoicePurchaseOrderLinkDto,
  LinkInvoicePurchaseOrderRequest,
  InvoicePartRelationshipDto,
  CreateInvoicePartRelationshipRequest,
  PaymentSchedulingBatchDto,
  CreatePaymentSchedulingBatchRequest,
  PaymentSchedulingItemDto,
  AddPaymentSchedulingItemRequest,
  MassivePaymentDisbursementDto,
  ExecuteMassivePaymentDisbursementRequest,
  WarehousePurchaseRequisitionDto,
  CreateWarehousePurchaseRequisitionRequest,
  GoodsReceiptConfirmationDto,
  CreateGoodsReceiptConfirmationRequest,
} from '../../types/modular-engine';

export interface ProcurementAndPaymentViewProps {
  companyId?: number;
}
