// Vortex ERP - Modular Engine Types Part 78
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { AgingBucketRange, BillingFrequency, CashFlowForecastDetailDto, CollectionChannel, RetailAddendaType } from './engineTypesPart077';

export interface CashFlowCollectionForecastDto {
  id: number;
  companyId: number;
  forecastFolio: string;
  periodDescription: string;
  cutoffDateUtc: string;
  projectedPaymentDateUtc: string;
  totalProjectedAmount: number;
  totalCollectedAmount: number;
  complianceRatePercentage: number;
  isClosed: boolean;
  closedAtUtc?: string;
  closedByUsername?: string;
  digitalSealSha256?: string;
  notes?: string;
  createdAtUtc: string;
  details: CashFlowForecastDetailDto[];
}

export interface BillingFrequencyRuleDto {
  id: number;
  companyId: number;
  customerId: number;
  customerCode: string;
  customerName: string;
  frequency: BillingFrequency;
  consolidationCutoffDay: number;
  generateMassiveAddendas: boolean;
  preferredAddendaType: RetailAddendaType;
  requiresPodPhysicalRelease: boolean;
  notes?: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface AgingBucketSummaryDto {
  bucket: AgingBucketRange;
  bucketDescription: string;
  totalAmount: number;
  invoicesCount: number;
  percentageOfTotalPortfolio: number;
}

export interface AgingReportSummaryDto {
  asOfDateUtc: string;
  totalPortfolioBalance: number;
  totalCurrentBalance: number;
  totalOverdueBalance: number;
  overdueRatioPercentage: number;
  totalInvoicesCount: number;
  buckets: AgingBucketSummaryDto[];
}

export interface CollectionsDashboardSummaryDto {
  totalPortfolioBalance: number;
  totalOverdueBalance: number;
  overdueRatioPercentage: number;
  totalActiveInvoicesCount: number;
  totalForecastProjectedAmount: number;
  totalForecastCollectedAmount: number;
  forecastComplianceRatePercentage: number;
  totalInvoicesWithRetailAddenda: number;
  activeBillingRulesCount: number;
}

export interface CreateAccountsReceivableInvoiceRequest {
  companyId: number;
  invoiceFolio: string;
  fiscalUuid: string;
  customerId: number;
  customerCode: string;
  customerName: string;
  assignmentOrderFolio?: string;
  podFolio?: string;
  issuedAtUtc: string;
  creditDaysAllowed: number;
  totalAmount: number;
  currencyCode?: string;
  notes?: string;
}

export interface CreateCollectionForecastRequest {
  companyId: number;
  periodDescription: string;
  cutoffDateUtc: string;
  projectedPaymentDateUtc: string;
  notes?: string;
  createdByUsername: string;
  initialInvoiceIds: number[];
}

export interface ReconcileForecastCollectionRequest {
  forecastDetailId: number;
  actualCollectedAmount: number;
  bankReferenceTrackingKey: string;
  reconciledByUsername: string;
  channel?: CollectionChannel;
  notes?: string;
}

export interface CloseCollectionForecastRequest {
  forecastId: number;
  closedByUsername: string;
  closingNotes?: string;
}

export interface AttachRetailAddendaRequest {
  accountsReceivableInvoiceId: number;
  addendaType: RetailAddendaType;
  purchaseOrderNumber?: string;
  vendorGlnNumber?: string;
  deliveryStoreOrCedisCode?: string;
  dockAppointmentNumber?: string;
  injectedXmlSnippet?: string;
  customFields?: Record<string, string>;
}

export interface UpsertBillingFrequencyRuleRequest {
  companyId: number;
  customerId: number;
  customerCode: string;
  customerName: string;
  frequency: BillingFrequency;
  consolidationCutoffDay: number;
  generateMassiveAddendas: boolean;
  preferredAddendaType: RetailAddendaType;
  requiresPodPhysicalRelease: boolean;
  notes?: string;
}

export type VendorInvoiceSatStatus =
  | 'PendienteValidacion'
  | 'Vigente'
  | 'Cancelado'
  | 'NoEncontrado'
  | 'RechazadoListaNegra69B';

export type VendorTaxBlacklistStatus =
  | 'Limpio'
  | 'Presunto'
  | 'Desvirtuado'
  | 'Definitivo'
  | 'SentenciaFavorable';

export type VendorInvoiceApprovalStatus =
  | 'PendienteRevision'
  | 'EnAprobacion'
  | 'Aprobada'
  | 'Rechazada'
  | 'Contabilizada'
  | 'PagadaParcial'
  | 'PagadaTotal';

export type VendorPaymentMethod = 'PUE' | 'PPD';

export type VendorExpenseCategory =
  | 'RefaccionesTaller'
  | 'CombustibleDiesel'
  | 'CasetasPeajeIAVE'
  | 'FletePermisionarioTercero'
  | 'ManiobrasYPensiones'
  | 'ArrendamientoFinanciero'
  | 'SegurosYPolizas'
  | 'ServiciosAdministrativos';

export interface VendorBillPurchaseItemDto {
  id: number;
  itemNumber: number;
  productServiceSatCode: string;
  unitOfMeasureSatCode: string;
  internalSku: string;
  description: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
  discount: number;
  ivaRatePercentage: number;
  ivaAmount: number;
  total: number;
  linkedPurchaseOrderItemId?: number;
  linkedWorkOrderPartId?: number;
  notes?: string;
}

export interface VendorInvoiceAddendaDto {
  id: number;
  addendaFormat: string;
  fieldKey: string;
  fieldValue: string;
  dataType: string;
  isMandatory: boolean;
  createdAtUtc: string;
}

export interface VendorCarrierComplementDto {
  id: number;
  carrierPermitNumberSct: string;
  vehicleTractorPlate: string;
  driverLicenseNumber: string;
  driverFullName: string;
  originLocationAddress: string;
  destinationLocationAddress: string;
  totalDistanceKm: number;
  totalWeightTons: number;
  securitySealNumber: string;
  isVerifiedByLogistics: boolean;
  verifiedAtUtc?: string;
  verifiedByUsername?: string;
}

export interface VendorInvoiceCancellationLogDto {
  id: number;
  satCancellationReasonCode: string;
  replacementFiscalUuid?: string;
  requestedAtUtc: string;
  requestedByUsername: string;
  cancellationNotes?: string;
}
