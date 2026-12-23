// Vortex ERP - Modular Engine Types Part 92
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface UncollectibleDebtWriteOff {
  id: number;
  companyId: number;
  writeOffFolio: string;
  customerId: number;
  customerName: string;
  invoiceId: number;
  invoiceFolio: string;
  outstandingAmountMxn: number;
  uncollectibleReason: string;
  taxDeductionApproved: boolean;
  accountingJournalEntryFolio: string;
  authorizedByUser: string;
  authorizedAtUtc: string;
  notes: string;
  digitalSealSha256: string;
  status: string;
}

export interface LegalDebtCollectionKpis {
  totalDebtInLitigationMxn: number;
  totalOverdueDebtAbove90DaysMxn: number;
  activeLitigationCasesCount: number;
  activePrecautionaryEmbargoesCount: number;
  activeDebtAgreementsCount: number;
  totalRecoveredLitigationAmountMxn: number;
  totalWrittenOffAmountMxn: number;
  litigationRecoveryRatePercentage: number;
}

export interface CreateLitigationCasePayload {
  customerId: number;
  customerName: string;
  customerRfc: string;
  lawFirmOrAttorneyName: string;
  courtJurisdiction: string;
  docketNumber: string;
  totalDebtClaimedMxn: number;
  interestRateMoratoriaMonthlyPercentage: number;
  filingDateUtc: string;
  legalStrategyNotes: string;
  invoicesToAttach?: {
    invoiceId: number;
    invoiceSeries: string;
    invoiceFolio: string;
    fiscalUuid: string;
    emissionDateUtc: string;
    dueDateUtc: string;
    invoicedAmountMxn: number;
    outstandingBalanceMxn: number;
    overdueDaysCount: number;
  }[];
}

export interface UpdateLitigationStagePayload {
  newStage: string;
  actionNotes: string;
  actionDateUtc: string;
}

export interface RegisterPrecautionaryEmbargoPayload {
  assetType: string;
  assetDescription: string;
  estimatedAssetValueMxn: number;
  embargoDateUtc: string;
  officialActuatorName: string;
  depositaryTrusteeName: string;
  courtOrderFolio: string;
}

export interface ReleasePrecautionaryEmbargoPayload {
  releaseCourtOrderFolio: string;
  justificationReason: string;
  releaseDateUtc: string;
}

export interface CreateRestructuredDebtAgreementPayload {
  litigationCaseId?: number;
  customerId: number;
  customerName: string;
  agreementType: string;
  originalTotalDebtMxn: number;
  agreedDiscountQuitaMxn: number;
  installmentsCount: number;
  paymentFrequency: string;
  firstDueDateUtc: string;
  isPromissoryNoteBacked: boolean;
  courtAgreementFolio: string;
}

export interface RecordPromissoryNotePaymentPayload {
  installmentId: number;
  paidAmountMxn: number;
  paymentDateUtc: string;
  bankDepositReference: string;
}

export interface SuspendAgreementPayload {
  suspensionReason: string;
  suspensionDateUtc: string;
}

export interface AuthorizeDebtWriteOffPayload {
  customerId: number;
  customerName: string;
  invoiceId: number;
  invoiceFolio: string;
  outstandingAmountMxn: number;
  uncollectibleReason: string;
  taxDeductionApproved: boolean;
  accountingJournalEntryFolio: string;
  authorizedByUser: string;
  notes: string;
}

export interface DriverDailyAvailabilityRecord {
  id: number;
  companyId: number;
  availabilityDateUtc: string;
  driverId: number;
  driverName: string;
  driverEmployeeNumber: string;
  assignedTractorId?: number;
  tractorEconomicNumber?: string;
  assignedTrailerId?: number;
  trailerEconomicNumber?: string;
  operationalCellId?: number;
  operationalCellName?: string;
  availabilityStatus: string;
  drivingHoursAccumulated: number;
  restHoursAccumulated: number;
  isOnCallGuard: boolean;
  isTeamDrivingEligible: boolean;
  notes: string;
  digitalSignatureSha256: string;
  status: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface RegisterDriverDailyAvailabilityPayload {
  companyId: number;
  availabilityDateUtc: string;
  driverId: number;
  driverName: string;
  driverEmployeeNumber: string;
  assignedTractorId?: number;
  tractorEconomicNumber?: string;
  assignedTrailerId?: number;
  trailerEconomicNumber?: string;
  operationalCellId?: number;
  operationalCellName?: string;
  availabilityStatus: string;
  drivingHoursAccumulated: number;
  restHoursAccumulated: number;
  isOnCallGuard: boolean;
  isTeamDrivingEligible: boolean;
  notes: string;
  createdBy: string;
}

export interface DriverRestCycleNom087 {
  id: number;
  companyId: number;
  driverId: number;
  driverName: string;
  shiftDateUtc: string;
  drivingHoursAccumulated: number;
  restHoursAccumulated: number;
  lastBreakStartUtc?: string;
  lastBreakDurationMinutes: number;
  continuousDrivingHoursWithoutBreak: number;
  isNom087Compliant: boolean;
  violationCode: string;
  violationNotes: string;
  digitalAuditSealSha256: string;
  status: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface EvaluateDriverRestCyclePayload {
  companyId: number;
  driverId: number;
  driverName: string;
  shiftDateUtc: string;
  drivingHoursAccumulated: number;
  restHoursAccumulated: number;
  lastBreakStartUtc?: string;
  lastBreakDurationMinutes: number;
  continuousDrivingHoursWithoutBreak: number;
  auditorUser: string;
}

export interface DriverAbsenceIncident {
  id: number;
  companyId: number;
  incidentFolio: string;
  driverId: number;
  driverName: string;
  absenceTypeCode: string;
  absenceTypeName: string;
  startDateUtc: string;
  endDateUtc: string;
  totalDaysCount: number;
  isPreNotified: boolean;
  noticeDateUtc?: string;
  noticeAdvanceHours: number;
  approvedByUserId?: number;
  approvedByUserName?: string;
  approvedAtUtc?: string;
  supportingDocumentFolio: string;
  reason: string;
  resolutionNotes: string;
  digitalSignatureSha256: string;
  status: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface RegisterDriverAbsenceIncidentPayload {
  companyId: number;
  driverId: number;
  driverName: string;
  absenceTypeCode: string;
  absenceTypeName: string;
  startDateUtc: string;
  endDateUtc: string;
  totalDaysCount: number;
  isPreNotified: boolean;
  noticeDateUtc?: string;
  supportingDocumentFolio: string;
  reason: string;
  createdBy: string;
}

export interface ApproveDriverAbsenceIncidentPayload {
  incidentId: number;
  companyId: number;
  approvedByUserId: number;
  approvedByUserName: string;
  resolutionNotes: string;
}
