// Vortex ERP - Modular Engine Types Part 77
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { DeliveryDiscrepancyType, PodAuditStatus, PodDocumentType } from './engineCoreTypes';

export interface PodDocumentFileDto {
  id: number;
  companyId: number;
  podTripMasterId: number;
  documentType: PodDocumentType;
  documentTypeName: string;
  fileName: string;
  fileExtension: string;
  fileStorageUri: string;
  fileSizeBytes: number;
  fileHashSha256: string;
  isLegible: boolean;
  hasOfficialStamp: boolean;
  hasRecipientSignature: boolean;
  recipientFullName: string;
  recipientIdNumber: string;
  auditStatus: PodAuditStatus;
  auditNotes?: string;
  auditedByUsername?: string;
  auditedAtUtc?: string;
  createdAtUtc: string;
}

export interface PodDeliveryDiscrepancyDto {
  id: number;
  companyId: number;
  podTripMasterId: number;
  discrepancyType: DeliveryDiscrepancyType;
  productSku: string;
  productDescription: string;
  expectedQuantity: number;
  deliveredQuantity: number;
  shortageQuantity: number;
  estimatedLossAmount: number;
  unitOfMeasure: string;
  discrepancyNotes?: string;
  isResolved: boolean;
  resolutionNotes?: string;
  resolvedByUsername?: string;
  resolvedAtUtc?: string;
}

export interface CreatePodTripMasterRequest {
  companyId: number;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  tripTrackingFolio: string;
  customerId: number;
  customerCode: string;
  customerName: string;
  deliveryDestinationCity: string;
  deliveryAddress: string;
  plannedDeliveryUtc: string;
  actualDeliveryUtc?: string;
  notes?: string;
}

export interface UploadPodDocumentFileRequest {
  podTripMasterId: number;
  documentType: PodDocumentType;
  fileName: string;
  fileExtension: string;
  fileStorageUri: string;
  fileSizeBytes: number;
  fileHashSha256: string;
  recipientFullName: string;
  recipientIdNumber: string;
  uploadedByUsername: string;
}

export interface AuditPodDocumentFileRequest {
  documentFileId: number;
  isApproved: boolean;
  isLegible: boolean;
  hasOfficialStamp: boolean;
  hasRecipientSignature: boolean;
  auditNotes: string;
  auditedByUsername: string;
}

export interface RegisterPodDiscrepancyRequest {
  podTripMasterId: number;
  discrepancyType: DeliveryDiscrepancyType;
  productSku: string;
  productDescription: string;
  expectedQuantity: number;
  deliveredQuantity: number;
  estimatedLossAmount: number;
  unitOfMeasure: string;
  discrepancyNotes: string;
  reportedByUsername: string;
}

export interface ResolvePodDiscrepancyRequest {
  discrepancyId: number;
  resolutionNotes: string;
  resolvedByUsername: string;
}

export interface LiberatePodForBillingRequest {
  podTripMasterId: number;
  auditorUsername: string;
  supervisorUsername?: string;
  approvalNotes: string;
}

export interface PodDashboardSummaryDto {
  totalPendingReception: number;
  totalInAudit: number;
  totalApprovedForBilling: number;
  totalWithDiscrepancies: number;
  totalRejectedLegibility: number;
  onTimePodUploadSlaPercentage: number;
  billingLiberationRatePercentage: number;
}

export type AgingBucketRange =
  | 'Corriente0a15'
  | 'Corriente16a30'
  | 'Vencido1a30'
  | 'Vencido31a60'
  | 'Vencido61a90'
  | 'VencidoMasDe90'
  | 'IncobrableLitigio';

export type ForecastCollectionProbability =
  | 'Alta90'
  | 'Media70'
  | 'Baja40'
  | 'EnRiesgo10';

export type CollectionChannel =
  | 'TransferenciaSPEI'
  | 'Cheque'
  | 'Efectivo'
  | 'TarjetaCorporativa'
  | 'CompensacionContraflujo';

export type ForecastStatus =
  | 'Borrador'
  | 'Proyectado'
  | 'CobradoParcial'
  | 'CobradoTotal'
  | 'Diferido'
  | 'Cancelado';

export type RetailAddendaType =
  | 'Ninguna'
  | 'Walmart'
  | 'Liverpool'
  | 'Soriana'
  | 'FEMSA'
  | 'Chedraui'
  | 'PalacioDeHierro'
  | 'GenericaPersonalizada';

export type BillingFrequency =
  | 'DiariaPorViaje'
  | 'SemanalConsolidada'
  | 'Decenal'
  | 'Quincenal'
  | 'Mensual';

export interface AccountsReceivableInvoiceDto {
  id: number;
  companyId: number;
  invoiceFolio: string;
  fiscalUuid: string;
  customerId: number;
  customerCode: string;
  customerName: string;
  assignmentOrderFolio?: string;
  podFolio?: string;
  issuedAtUtc: string;
  dueDateUtc: string;
  creditDaysAllowed: number;
  totalAmount: number;
  paidAmount: number;
  outstandingBalance: number;
  currencyCode: string;
  isFullyPaid: boolean;
  isCreditBlocked: boolean;
  creditBlockReason?: string;
  agingBucket: AgingBucketRange;
  overdueDaysCount: number;
  hasRetailAddenda: boolean;
  addendaType: RetailAddendaType;
  notes?: string;
  createdAtUtc: string;
}

export interface RetailInvoiceAddendaFieldDto {
  id: number;
  fieldKey: string;
  fieldValue: string;
  dataType: string;
  isMandatory: boolean;
}

export interface RetailInvoiceAddendaDto {
  id: number;
  accountsReceivableInvoiceId: number;
  invoiceFolio: string;
  customerName: string;
  addendaType: RetailAddendaType;
  purchaseOrderNumber?: string;
  vendorGlnNumber?: string;
  deliveryStoreOrCedisCode?: string;
  dockAppointmentNumber?: string;
  isInjectedIntoCfdiXml: boolean;
  isValidated: boolean;
  validationErrorMessage?: string;
  fields: RetailInvoiceAddendaFieldDto[];
  createdAtUtc: string;
}

export interface CashFlowForecastDetailDto {
  id: number;
  cashFlowCollectionForecastId: number;
  accountsReceivableInvoiceId: number;
  invoiceFolio: string;
  customerId: number;
  customerName: string;
  projectedAmount: number;
  actualCollectedAmount: number;
  probability: ForecastCollectionProbability;
  channel: CollectionChannel;
  bankReferenceTrackingKey?: string;
  status: ForecastStatus;
  reconciledAtUtc?: string;
  reconciledByUsername?: string;
  notes?: string;
}
