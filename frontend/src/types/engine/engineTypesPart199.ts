// Vortex ERP - Modular Engine Types Part 199
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { MaintenanceType, WorkshopAppointmentStatus } from './engineCoreTypes';
import type { GeneralLedgerPeriodStatus } from './engineTypesPart065';

export interface SavingsFundPeriodEnrollmentDto {
  id: number;
  companyId: number;
  savingsPeriodYear: number;
  employeeId: number;
  employeeFullName: string;
  employeeTaxIdRfc: string;
  biweeklyContributionAmountMxn: number;
  companyMatchingPercentage: number;
  totalAccumulatedBalanceMxn: number;
  enrollmentDateUtc: string;
  status: string;
}

export interface EnrollEmployeeSavingsFundRequest {
  savingsPeriodYear: number;
  employeeId: number;
  employeeFullName: string;
  employeeTaxIdRfc: string;
  biweeklyContributionAmountMxn: number;
  companyMatchingPercentage: number;
}

export interface TravelAdvanceConsolidationDto {
  id: number;
  companyId: number;
  consolidationFolio: string;
  operatorId: number;
  operatorFullName: string;
  unifiedRequestsCount: number;
  totalUnifiedAmountMxn: number;
  disbursementBankClabe: string;
  authorizedByUserId: string;
  consolidatedAtUtc: string;
  status: string;
}

export interface ConsolidateTravelAdvancesRequest {
  consolidationFolio: string;
  operatorId: number;
  operatorFullName: string;
  unifiedRequestsCount: number;
  totalUnifiedAmountMxn: number;
  disbursementBankClabe: string;
}

export interface CommercialAgreementSupplementDto {
  id: number;
  companyId: number;
  baseAgreementId: number;
  supplementFolio: string;
  clientBusinessName: string;
  supplementType: string;
  adjustedRateMxn: number;
  validFromUtc: string;
  validToUtc: string;
  notes: string;
  status: string;
}

export interface CreateAgreementSupplementRequest {
  baseAgreementId: number;
  supplementFolio: string;
  clientBusinessName: string;
  supplementType: string;
  adjustedRateMxn: number;
  validFromUtc: string;
  validToUtc: string;
  notes: string;
}

export interface SystemChangelogAndHelpArticleDto {
  id: number;
  companyId: number;
  articleCode: string;
  title: string;
  moduleSection: string;
  contentHtml: string;
  releaseVersion: string;
  isReleaseChangelog: boolean;
  targetUserRole: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateHelpArticleRequest {
  articleCode: string;
  title: string;
  moduleSection: string;
  contentHtml: string;
  releaseVersion: string;
  isReleaseChangelog: boolean;
  targetUserRole: string;
}

export interface OperationsExcellenceKpiSummaryDto {
  openIncidentsCount: number;
  checklistsConcludedTodayCount: number;
  digitalEvidencesStoredCount: number;
  savingsFundEnrolledWorkersCount: number;
  totalConsolidatedAdvancesMxn: number;
  activeAgreementSupplementsCount: number;
  publishedHelpArticlesCount: number;
}

export interface WarehouseStockItemDto {
  id: number;
  companyId: number;
  warehouseStoreId: number;
  warehouseCode: string;
  productCode: string;
  description: string;
  productCategory: string;
  unitOfMeasure: string;
  currentPhysicalStock: number;
  reservedStock: number;
  availableStock: number;
  minimumStock: number;
  maximumStock: number;
  reorderPoint: number;
  aisle: string;
  rack: string;
  shelf: string;
  binLocation: string;
  averageUnitCost: number;
  lastPurchaseCost: number;
  totalInventoryValue: number;
  lastMovementAtUtc?: string;
}

export interface WarehouseStockItemDto {
  id: number;
  companyId: number;
  warehouseId: number;
  warehouseCode: string;
  productId: number;
  productCode: string;
  productName: string;
  familyCategory: string;
  unitOfMeasure: string;
  currentStock: number;
  allocatedStock: number;
  availableStock: number;
  minStock: number;
  maxStock: number;
  reorderPoint: number;
  averageCostMxn: number;
  lastCostMxn: number;
  storageBinLocation: string;
  isActive: boolean;
  lastRestockedAtUtc?: string | null;
}

export interface AccountingPeriodDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  startDate: string;
  endDate: string;
  status: GeneralLedgerPeriodStatus;
  isBankingClosed: boolean;
  isAccountsPayableClosed: boolean;
  isAccountsReceivableClosed: boolean;
  isPayrollClosed: boolean;
  isBillingClosed: boolean;
  closedAtUtc?: string;
  closedByUser?: string;
}

export interface AccountingPeriodDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  periodMonth: number;
  periodName: string;
  startDateUtc: string;
  endDateUtc: string;
  isClosed: boolean;
  allowAdjustmentEntries: boolean;
  closedBy?: string | null;
  closedDateUtc?: string | null;
  createdAtUtc: string;
}

export interface WorkshopAppointmentDto {
  id: number;
  companyId: number;
  appointmentFolio: string;
  unitId: number;
  economicNumber: string;
  vehicleType: string;
  workshopFacilityId: number;
  workshopName: string;
  scheduledDateTimeUtc: string;
  serviceType: MaintenanceType;
  routinePlanId?: number;
  bayAssigned: string;
  operatorName: string;
  reasonForVisit: string;
  status: WorkshopAppointmentStatus;
  generatedWorkOrderId?: number;
  notes: string;
}

export interface WorkshopAppointmentDto {
  id: number;
  companyId: number;
  appointmentFolio: string;
  vehicleId: number;
  economicNumber: string;
  planId: number;
  planTitle: string;
  workshopFacilityName: string;
  assignedBaySlot: string;
  scheduledStartUtc: string;
  scheduledEndUtc: string;
  assignedLeadMechanic: string;
  appointmentStatus: string;
  remarks?: string | null;
}
