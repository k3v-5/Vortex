// Vortex ERP - Modular Engine Types Part 126
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CommercialQuotationItemDto } from './engineTypesPart125';

export interface CommercialFreightQuotationDto {
  id: number;
  companyId: number;
  folioNumber: string;
  crmCompanyAccountId: number;
  accountName: string;
  executiveId?: number | null;
  executiveName?: string | null;
  quotationDate: string;
  expirationDate: string;
  originCity: string;
  destinationCity: string;
  distanceKm: number;
  vehicleConfiguration: string;
  isHazMat: boolean;
  isRefrigerated: boolean;
  requiresCofepris: boolean;
  baseFreightCharge: number;
  estimatedDieselCost: number;
  estimatedTollsCost: number;
  specialChargesAmount: number;
  marginPercentage: number;
  subtotalAmount: number;
  vatTaxAmount: number;
  vatRetentionAmount: number;
  totalAmount: number;
  currencyCode: string;
  quotationStatus: string;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
  legalTermsConditions?: string | null;
  auditTokenHash?: string | null;
  items: CommercialQuotationItemDto[];
}

export interface CreateQuotationItemRequest {
  itemCode: string;
  description: string;
  quantity: number;
  unitOfMeasure: string;
  unitPrice: number;
  isTaxable: boolean;
}

export interface CreateFreightQuotationRequest {
  crmCompanyAccountId: number;
  executiveId?: number | null;
  originCity: string;
  destinationCity: string;
  distanceKm: number;
  vehicleConfiguration: string;
  isHazMat: boolean;
  isRefrigerated: boolean;
  requiresCofepris: boolean;
  baseFreightCharge: number;
  estimatedDieselCost: number;
  estimatedTollsCost: number;
  specialChargesAmount: number;
  marginPercentage: number;
  legalTermsConditions?: string;
  items?: CreateQuotationItemRequest[];
}

export interface AuthorizeQuotationRequest {
  quotationId: number;
  authorizedBy: string;
  comments?: string;
}

export interface SimulateFreightPricingRequest {
  distanceKm: number;
  vehicleConfiguration: string;
  isHazMat: boolean;
  isRefrigerated: boolean;
  requiresCofepris: boolean;
  targetMarginPercentage: number;
}

export interface SimulatedPricingResult {
  recommendedFreightCharge: number;
  estimatedDieselCost: number;
  estimatedTollsCost: number;
  minimumAcceptableMarginPercentage: number;
  projectedMarginAmount: number;
  subtotal: number;
  vatTax: number;
  vatRetention: number;
  totalMxn: number;
  requiresExecutiveApproval: boolean;
}

export interface CommercialSalesAgreementDto {
  id: number;
  companyId: number;
  agreementFolio: string;
  crmCompanyAccountId: number;
  accountName: string;
  agreementTitle: string;
  validFrom: string;
  validTo: string;
  agreedFreightRate: number;
  rateType: string;
  requiresCofeprisValidation: boolean;
  cofeprisSector?: string | null;
  sanitaryRegistrationNumber?: string | null;
  agreementStatus: string;
  approvedBy?: string | null;
  approvedAtUtc?: string | null;
  approvalComments?: string | null;
  securityTokenSha256?: string | null;
}

export interface CreateSalesAgreementRequest {
  crmCompanyAccountId: number;
  agreementTitle: string;
  validFrom: string;
  validTo: string;
  agreedFreightRate: number;
  rateType: string;
  requiresCofeprisValidation: boolean;
  cofeprisSector?: string;
  sanitaryRegistrationNumber?: string;
}

export interface AuthorizeSalesAgreementRequest {
  agreementId: number;
  approvedBy: string;
  comments?: string;
}

export interface CrmActivityScheduleDto {
  id: number;
  companyId: number;
  crmCompanyAccountId: number;
  accountName: string;
  executiveId?: number | null;
  executiveName?: string | null;
  activityType: string;
  subject: string;
  description: string;
  scheduledStartUtc: string;
  scheduledEndUtc: string;
  activityStatus: string;
  outcomeNotes?: string | null;
}

export interface ScheduleCrmActivityRequest {
  crmCompanyAccountId: number;
  executiveId?: number | null;
  activityType: string;
  subject: string;
  description: string;
  scheduledStartUtc: string;
  scheduledEndUtc: string;
}

export interface CompleteCrmActivityRequest {
  activityId: number;
  outcomeNotes: string;
}

export interface AdvancedInventoryDashboardKpis {
  totalPhysicalAuditsCount: number;
  auditsPendingReconciliationCount: number;
  activeTransfersInTransitCount: number;
  totalInventoryValuationMxn: number;
  criticalItemsBelowMinimumCount: number;
  monthlyUreaDispersedLiters: number;
}

export interface AdvancedPhysicalInventoryAuditDto {
  id: number;
  companyId: number;
  auditFolio: string;
  warehouseId: number;
  warehouseName: string;
  auditType: string;
  status: string;
  freezeDateUtc: string;
  totalItemsCounted: number;
  totalTheoreticalCost: number;
  totalPhysicalCost: number;
  totalCostVariance: number;
  approvalSignatureToken?: string | null;
  leadAuditorName?: string | null;
  remarks: string;
  createdAtUtc: string;
}

export interface CreatePhysicalInventoryAuditRequest {
  warehouseId: number;
  warehouseName: string;
  auditType: string;
  leadAuditorName?: string;
  remarks?: string;
}

export interface ReconcileAuditRequest {
  auditId: number;
  auditorNotes?: string;
}

export interface ApplyAuditAdjustmentRequest {
  auditId: number;
  approvedByUserName: string;
  approvalSignatureToken?: string;
}

export interface PhysicalInventoryDetailDto {
  id: number;
  companyId: number;
  physicalInventoryAuditId: number;
  productId: number;
  productCode: string;
  productName: string;
  locationAisleShelf: string;
  theoreticalQuantity: number;
  physicalCountQuantity: number;
  varianceQuantity: number;
  unitCost: number;
  varianceAmount: number;
  unitOfMeasure: string;
  auditorEmployeeId?: number | null;
  auditorEmployeeName: string;
  itemStatus: string;
  discrepancyReason: string;
}

export interface RecordPhysicalCountItemRequest {
  auditId: number;
  productId: number;
  productCode: string;
  productName: string;
  locationAisleShelf: string;
  theoreticalQuantity: number;
  physicalCountQuantity: number;
  unitCost: number;
  unitOfMeasure: string;
  auditorEmployeeId?: number;
  auditorEmployeeName?: string;
  discrepancyReason?: string;
}
