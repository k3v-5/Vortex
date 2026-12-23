export type ProcurementWorkflowTabId =
  | 'orders'
  | 'invoices'
  | 'payments'
  | 'price-lists'
  | 'warranty'
  | 'browsers'
  | 'lookups';

export interface ProcurementWorkflowViewProps {
  companyId?: number;
}

export interface NewOrderItem {
  partNumber: string;
  description: string;
  quantity: number;
  unitOfMeasure: string;
  unitPrice: number;
  vatRate: number;
  retentionRate: number;
}

export interface NewOrderFormState {
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  destinationType: string;
  destinationName: string;
  promisedDeliveryDate: string;
  currency: string;
  paymentTerms: string;
  notes: string;
  items: NewOrderItem[];
}

export interface NewInvoiceFormState {
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  invoiceSeries: string;
  invoiceFolio: string;
  fiscalUuid: string;
  issueDateUtc: string;
  dueDateUtc: string;
  subtotal: number;
  taxAmount: number;
  retentionAmount: number;
  totalAmount: number;
  currency: string;
  notes: string;
}

export interface NewPaymentFormState {
  invoiceId: number;
  invoiceFolio: string;
  paymentAmount: number;
  paymentDateUtc: string;
  paymentMethod: string;
  bankAccountId: number;
  bankAccountName: string;
  bankReference: string;
  notes: string;
}

export interface NewPriceListItem {
  partNumber: string;
  description: string;
  unitPrice: number;
  currency: string;
  minimumOrderQuantity: number;
  leadTimeDays: number;
}

export interface NewPriceListFormState {
  vendorId: number;
  vendorName: string;
  listCode: string;
  effectiveStartDate: string;
  effectiveEndDate: string;
  notes: string;
  items: NewPriceListItem[];
}

export interface NewWarrantyFormState {
  vendorId: number;
  vendorName: string;
  warrantyPolicyFolio: string;
  coverageType: string;
  effectiveUntil: string;
  maxCoverageAmount: number;
  contactPhone: string;
  contactEmail: string;
}
