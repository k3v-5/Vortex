// Vortex ERP - Modular Engine Types Part 156
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ConciliateFuelInvoiceRequest {
  fuelLoadingEventId: number;
  supplierInvoiceFolio: string;
  fiscalUuid: string;
  supplierRfc: string;
  invoiceDateUtc: string;
  invoicedLiters: number;
  invoicedAmount: number;
  conciliatedBy: string;
  observations?: string;
}

export interface PassToAccountsPayableRequest {
  conciliationMatchId: number;
  cxpFolio: string;
  approvedBy: string;
}

export interface RegisterEcmTelemetryComparisonRequest {
  vehicleCode: string;
  tripFolio: string;
  driverId: number;
  driverFullName: string;
  ecmFuelConsumedLiters: number;
  actualPumpLoadedLiters: number;
  ecmEfficiencyKmL: number;
  diagnosticNotes?: string;
}

export interface BillingInvoiceItemDto {
  id: number;
  invoiceMasterId: number;
  satProductCode: string;
  satUnitCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  subtotalAmount: number;
  vatAmount: number;
  retentionVatAmount: number;
  retentionIsrAmount: number;
  totalAmount: number;
}

export interface BillingOrderLinkDto {
  id: number;
  invoiceMasterId: number;
  shippingOrderId: number;
  orderFolio: string;
  tripFolio: string;
  originLocation: string;
  destinationLocation: string;
  billedOrderAmount: number;
  linkedAtUtc: string;
}

export interface BillingInvoiceMasterDto {
  id: number;
  companyId: number;
  series: string;
  folio: string;
  fiscalUuid: string;
  clientId: number;
  clientRfc: string;
  clientBusinessName: string;
  paymentMethod: string;
  paymentForm: string;
  cfdiUse: string;
  currency: string;
  exchangeRate: number;
  subtotalAmount: number;
  vatPercentage: number;
  vatAmount: number;
  retentionVatPercentage: number;
  retentionVatAmount: number;
  retentionIsrPercentage: number;
  retentionIsrAmount: number;
  totalAmount: number;
  pendingBalance: number;
  status: string; 
  isRetained: boolean;
  retainedUntilUtc?: string;
  retentionReason?: string;
  stampedAtUtc?: string;
  pacAuthorizationNumber?: string;
  digitalStampSat?: string;
  originalStringSat?: string;
  notes?: string;
  createdAtUtc: string;
  items: BillingInvoiceItemDto[];
  orderLinks: BillingOrderLinkDto[];
}

export interface BillingConceptGroupDto {
  id: number;
  companyId: number;
  groupCode: string;
  name: string;
  defaultSatProductCode: string;
  defaultSatUnitCode: string;
  appliesVatRetention4Pct: boolean;
  appliesIsrRetention: boolean;
  isActive: boolean;
  createdAtUtc: string;
}

export interface BillingClientFrequencyConfigDto {
  id: number;
  companyId: number;
  clientId: number;
  clientBusinessName: string;
  frequencyType: string;
  cutoffDay: number;
  creditDaysAllowed: number;
  maxCreditAmount: number;
  requiresProofOfDeliveryPod: boolean;
  requiresPurchaseOrderRef: boolean;
  isActive: boolean;
  createdAtUtc: string;
}

export interface BillingCancellationRecordDto {
  id: number;
  companyId: number;
  invoiceMasterId: number;
  fiscalUuid: string;
  cancellationMotive: string;
  replacementUuid?: string;
  satAcknowledgmentXml?: string;
  cancellationStatus: string;
  requestedBy: string;
  cancellationRequestedAtUtc: string;
  cancellationConfirmedAtUtc?: string;
  notes?: string;
}

export interface BillingVaultDocumentDto {
  id: number;
  companyId: number;
  documentType: string;
  fiscalUuid: string;
  issuerRfc: string;
  receiverRfc: string;
  totalAmount: number;
  fileName: string;
  storagePath: string;
  hashSha256: string;
  isValidXmlStructure: boolean;
  issueDateUtc: string;
  createdAtUtc: string;
}

export interface AdvancedBillingSummaryKpisDto {
  totalPrefacturasCount: number;
  totalPrefacturasAmount: number;
  stampedInvoicesCount: number;
  stampedInvoicesAmount: number;
  outstandingBalanceAmount: number;
  cancellationsSatCount: number;
  vaultDocumentsCount: number;
}

export interface CreateInvoiceItemRequest {
  satProductCode: string;
  satUnitCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  vatAmount: number;
  retentionVatAmount: number;
  retentionIsrAmount: number;
}

export interface CreateBillingInvoiceRequest {
  series: string;
  folio: string;
  clientId: number;
  clientRfc: string;
  clientBusinessName: string;
  paymentMethod: string;
  paymentForm: string;
  cfdiUse: string;
  currency: string;
  exchangeRate: number;
  subtotalAmount: number;
  vatAmount: number;
  retentionVatAmount: number;
  retentionIsrAmount: number;
  totalAmount: number;
  notes?: string;
  items?: CreateInvoiceItemRequest[];
  shippingOrderIds?: number[];
}

export interface AddOrdersToInvoiceRequest {
  invoiceId: number;
  shippingOrderIds: number[];
}

export interface CancelInvoiceSatRequest {
  invoiceId: number;
  cancellationMotive: string;
  replacementUuid?: string;
  requestedBy: string;
  notes?: string;
}

export interface CreateConceptGroupRequest {
  groupCode: string;
  name: string;
  defaultSatProductCode: string;
  defaultSatUnitCode: string;
  appliesVatRetention4Pct: boolean;
  appliesIsrRetention: boolean;
}

export interface SetClientFrequencyRequest {
  clientId: number;
  clientBusinessName: string;
  frequencyType: string;
  cutoffDay: number;
  creditDaysAllowed: number;
  maxCreditAmount: number;
  requiresProofOfDeliveryPod: boolean;
  requiresPurchaseOrderRef: boolean;
}

export interface UploadVaultDocumentRequest {
  documentType: string;
  fiscalUuid: string;
  issuerRfc: string;
  receiverRfc: string;
  totalAmount: number;
  fileName: string;
  storagePath: string;
  hashSha256: string;
  issueDateUtc: string;
}

export interface ReleaseRetainedInvoiceRequest {
  invoiceId: number;
  releasedBy: string;
  notes?: string;
}
