// Vortex ERP - Modular Engine Types Part 62
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { BillingPacProvider, CustomerAddendaType, FreightInvoiceCancellationReason, FreightInvoiceStatus } from './engineTypesPart061';

export interface FreightInvoiceSummary {
  id: number;
  companyId: number;
  folio: string;
  serie: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  customerTaxRegime: string;
  customerZipCode: string;
  cfdiUse: string;
  paymentMethod: string;
  paymentForm: string;
  subtotal: number;
  vatAmount: number;
  retentionVatAmount: number;
  totalAmount: number;
  status: FreightInvoiceStatus;
  fiscalUuid?: string;
  timbradoAtUtc?: string;
  pacProvider: BillingPacProvider;
  hasAddenda: boolean;
  addendaType: CustomerAddendaType;
  hasCartaPorteComplement: boolean;
  idCcp?: string;
  securityHashSha256: string;
  cancellationReasonCode?: FreightInvoiceCancellationReason;
  substituteUuid?: string;
  cancelledByUser?: string;
  cancellationAcuseSha256?: string;
  createdAtUtc: string;
}

export interface FreightInvoiceItem {
  id: number;
  freightInvoiceId: number;
  tripAssignmentId?: number;
  tripFolio?: string;
  satProductCode: string;
  satUnitCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
  vatAmount: number;
  retentionVatAmount: number;
  totalAmount: number;
  stretchOrigin?: string;
  stretchDestination?: string;
  distanceKm: number;
}

export interface FreightInvoiceAddendaPayload {
  id: number;
  freightInvoiceId: number;
  customerAddendaDefinitionId?: number;
  purchaseOrderNumber: string;
  deliveryNoteNumber: string;
  cedisStoreCode: string;
  payloadXml: string;
  generatedAtUtc: string;
  status: string;
  validationErrorMessage?: string;
}

export interface FreightInvoiceCancellationLog {
  id: number;
  freightInvoiceId: number;
  fiscalUuid: string;
  reasonCode: FreightInvoiceCancellationReason;
  reasonDescription: string;
  substituteUuid?: string;
  acuseXmlSha256: string;
  requestedByUser: string;
  authorizedByUser?: string;
  satResponseCode: string;
  satResponseMessage: string;
  status: string;
}

export interface FreightInvoiceDetail {
  invoice: FreightInvoiceSummary;
  items: FreightInvoiceItem[];
  addendaPayloads: FreightInvoiceAddendaPayload[];
  cancellationLogs: FreightInvoiceCancellationLog[];
}

export interface PendingTripToBill {
  tripAssignmentId: number;
  tripFolio: string;
  customerId: number;
  customerName: string;
  originCity: string;
  destinationCity: string;
  distanceKm: number;
  estimatedFreightAmount: number;
  vehiclePlate: string;
  driverName: string;
  deliveredAtUtc: string;
}

export interface CreateFreightInvoiceCommand {
  companyId: number;
  customerId: number;
  customerName: string;
  customerRfc: string;
  customerTaxRegime: string;
  customerZipCode: string;
  cfdiUse: string;
  paymentMethod: string;
  paymentForm: string;
  isBorderZone: boolean;
  applyVatRetention: boolean;
  hasAddenda: boolean;
  addendaType: CustomerAddendaType;
  hasCartaPorteComplement: boolean;
  selectedTripIds: number[];
  customItems?: Array<{
    tripAssignmentId?: number;
    tripFolio?: string;
    satProductCode: string;
    satUnitCode: string;
    description: string;
    quantity: number;
    unitPrice: number;
    stretchOrigin?: string;
    stretchDestination?: string;
    distanceKm: number;
  }>;
}

export interface StampFreightInvoiceCommand {
  invoiceId: number;
  requestedByUser?: string;
  forceFailoverPac: boolean;
}

export interface StampFreightInvoiceResult {
  invoiceId: number;
  fiscalUuid: string;
  satSeal: string;
  cfdiSeal: string;
  timbradoAtUtc: string;
  pacUsed: BillingPacProvider;
  wasFailover: boolean;
  securityHashSha256: string;
}

export interface CancelFreightInvoiceCommand {
  invoiceId: number;
  reasonCode: FreightInvoiceCancellationReason;
  substituteUuid?: string;
  reasonDescription: string;
  requestedByUser: string;
  hasCounterReceipt?: boolean;
  isTripSettled?: boolean;
}

export interface CancelFreightInvoiceResult {
  invoiceId: number;
  fiscalUuid: string;
  reasonCode: FreightInvoiceCancellationReason;
  substituteUuid?: string;
  acuseXmlSha256: string;
  cancelledAtUtc: string;
  satResponseCode: string;
  satResponseMessage: string;
}

export interface InjectAddendaCommand {
  invoiceId: number;
  addendaDefinitionId?: number;
  purchaseOrderNumber: string;
  deliveryNoteNumber: string;
  cedisStoreCode?: string;
}

export interface InjectAddendaResult {
  invoiceId: number;
  addendaPayloadId: number;
  addendaType: CustomerAddendaType;
  purchaseOrderNumber: string;
  payloadXml: string;
  status: string;
}

export interface CustomerAddendaDefinition {
  id: number;
  companyId: number;
  customerId: number;
  customerName: string;
  addendaType: CustomerAddendaType;
  vendorCode: string;
  customerGln?: string;
  storeCedisCode?: string;
  requiresPurchaseOrder: boolean;
  requiresDeliveryNote: boolean;
  xmlSchemaTemplate: string;
  isActive: boolean;
}

export interface FreightBillingConfig {
  companyId: number;
  defaultSeries: string;
  nextFolio: number;
  primaryPacProvider: BillingPacProvider;
  primaryPacUrl: string;
  secondaryPacProvider: BillingPacProvider;
  secondaryPacUrl: string;
  enableAutomaticFailover: boolean;
  pacTimeoutSeconds: number;
  certificateNumber: string;
  certificateValidToUtc: string;
  defaultPaymentMethod: string;
  defaultPaymentForm: string;
  requiresAddendaStrictValidation: boolean;
  enforceNoCancelWithReceiptRule: boolean;
}

export interface UpdateFreightBillingConfigCommand {
  companyId: number;
  defaultSeries: string;
  primaryPacProvider: BillingPacProvider;
  primaryPacUrl: string;
  secondaryPacProvider: BillingPacProvider;
  secondaryPacUrl: string;
  enableAutomaticFailover: boolean;
  pacTimeoutSeconds: number;
  defaultPaymentMethod: string;
  defaultPaymentForm: string;
  requiresAddendaStrictValidation: boolean;
  enforceNoCancelWithReceiptRule: boolean;
}

export interface FreightBillingStats {
  companyId: number;
  totalInvoicesCount: number;
  stampedCount: number;
  pendingPacCount: number;
  cancelledCount: number;
  addendasCount: number;
  totalBilledAmount: number;
  totalVatRetained: number;
  averagePacResponseMs: number;
}
