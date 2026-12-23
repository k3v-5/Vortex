// Vortex ERP - Modular Engine Types Part 73
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { DisbursementMethod, PurchaseDestinationType, PurchaseOrderStatus, VendorQuotationStatus } from './engineCoreTypes';

export interface VendorQuotationItemDto {
  id: number;
  vendorQuotationId: number;
  requisitionItemId?: number;
  itemCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  discountPercent: number;
  taxPercent: number;
  subtotal: number;
  totalAmount: number;
  isAvailable: boolean;
}

export interface VendorQuotationDto {
  id: number;
  companyId: number;
  purchaseRequisitionId: number;
  folio: string;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  quotationDateUtc: string;
  expirationDateUtc: string;
  currency: string;
  exchangeRate: number;
  subtotal: number;
  taxAmount: number;
  totalAmount: number;
  creditDays: number;
  deliveryDays: number;
  paymentTerms: string;
  status: VendorQuotationStatus;
  selectionNotes?: string;
  selectedByUser?: string;
  selectedAtUtc?: string;
  items: VendorQuotationItemDto[];
}

export interface CreateVendorQuotationItemRequest {
  requisitionItemId?: number;
  itemCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  discountPercent: number;
  taxPercent: number;
  isAvailable: boolean;
}

export interface CreateVendorQuotationRequest {
  companyId: number;
  purchaseRequisitionId: number;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  expirationDateUtc: string;
  currency: string;
  exchangeRate: number;
  creditDays: number;
  deliveryDays: number;
  paymentTerms: string;
  items: CreateVendorQuotationItemRequest[];
}

export interface SelectVendorQuotationRequest {
  quotationId: number;
  selectedByUser: string;
  selectionNotes: string;
}

export interface ProcurementOrderItemDto {
  id: number;
  procurementOrderId: number;
  requisitionItemId?: number;
  itemCode: string;
  description: string;
  partNumber: string;
  quantityOrdered: number;
  quantityReceived: number;
  unitOfMeasure: string;
  unitPrice: number;
  discountPercent: number;
  taxPercent: number;
  subtotal: number;
  taxAmount: number;
  totalAmount: number;
  warehouseId: number;
  notes: string;
}

export interface ProcurementOrderDto {
  id: number;
  companyId: number;
  folio: string;
  purchaseRequisitionId?: number;
  vendorQuotationId?: number;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  vendorEmail: string;
  vendorPhone: string;
  orderDateUtc: string;
  promisedDeliveryDateUtc: string;
  destinationType: PurchaseDestinationType;
  targetUnitNumber: string;
  costCenterCode: string;
  currency: string;
  exchangeRate: number;
  subtotal: number;
  taxAmount: number;
  totalAmount: number;
  paymentTerms: string;
  status: PurchaseOrderStatus;
  observations: string;
  firstApprovedByUser?: string;
  firstApprovedAtUtc?: string;
  secondApprovedByUser?: string;
  secondApprovedAtUtc?: string;
  requiresDualApproval: boolean;
  approvalDigestSha256?: string;
  supplierInvoiceFolio?: string;
  supplierInvoiceUuid?: string;
  isSentToVendor: boolean;
  items: ProcurementOrderItemDto[];
}

export interface CreateProcurementOrderItemRequest {
  requisitionItemId?: number;
  itemCode: string;
  description: string;
  partNumber?: string;
  quantityOrdered: number;
  unitOfMeasure?: string;
  unitPrice: number;
  discountPercent: number;
  taxPercent: number;
  warehouseId: number;
  notes?: string;
}

export interface CreateProcurementOrderRequest {
  companyId: number;
  purchaseRequisitionId?: number;
  vendorQuotationId?: number;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  vendorEmail: string;
  vendorPhone: string;
  promisedDeliveryDateUtc: string;
  destinationType: PurchaseDestinationType;
  targetUnitNumber: string;
  costCenterCode: string;
  currency: string;
  exchangeRate: number;
  paymentTerms: string;
  observations: string;
  items: CreateProcurementOrderItemRequest[];
}

export interface ApproveProcurementOrderRequest {
  orderId: number;
  approvedByUser: string;
  isSecondApproval: boolean;
  notes?: string;
}

export interface ConvertRequisitionToOrderRequest {
  requisitionId: number;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  vendorEmail: string;
  vendorPhone: string;
  promisedDeliveryDateUtc: string;
  paymentTerms: string;
  observations: string;
  createdBy: string;
}

export interface FulfillItemEntry {
  requisitionItemId: number;
  quantityToFulfill: number;
}

export interface FulfillRequisitionItemsRequest {
  requisitionId: number;
  items: FulfillItemEntry[];
  warehouseUser: string;
}

export interface ProcurementDashboardSummaryDto {
  openRequisitionsCount: number;
  pendingQuotesCount: number;
  ordersAwaitingApprovalCount: number;
  monthlyPurchasesTotalMxn: number;
  pendingDeliveryAmountMxn: number;
  activeSuppliersCount: number;
}

export interface VoucherTaxDetailDto {
  taxType: string;
  taxRate: number;
  baseAmount: number;
  taxAmount: number;
}

export interface TravelExpenseDisbursementDto {
  id: number;
  companyId: number;
  travelExpenseAdvanceId: number;
  disbursementFolio: string;
  paymentMethod: DisbursementMethod;
  bankKey: string;
  bankAccountNumber: string;
  disbursedAmount: number;
  disbursementDateUtc: string;
  transactionReference: string;
  disbursedBy: string;
  notes: string;
}
