// Vortex ERP - Modular Engine Types Part 93
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface OperationalWorkCell {
  id: number;
  companyId: number;
  cellCode: string;
  cellName: string;
  supervisorUserId: number;
  supervisorName: string;
  primaryOperatingZone: string;
  targetDriversCapacity: number;
  notes: string;
  isActive: boolean;
  assignedDriversCount: number;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateOperationalWorkCellPayload {
  companyId: number;
  cellCode: string;
  cellName: string;
  supervisorUserId: number;
  supervisorName: string;
  primaryOperatingZone: string;
  targetDriversCapacity: number;
  notes: string;
  createdBy: string;
}

export interface DriverCellAssignment {
  id: number;
  operationalWorkCellId: number;
  operationalWorkCellName: string;
  driverId: number;
  driverName: string;
  driverCategory: string;
  isPostureroGuard: boolean;
  designatedTractorId?: number;
  designatedTractorEconomicNumber?: string;
  designatedTrailerId?: number;
  designatedTrailerEconomicNumber?: string;
  isTeamDrivingEligible: boolean;
  teamPartnerDriverId?: number;
  teamPartnerDriverName?: string;
  assignmentDateUtc: string;
  status: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface AssignDriverToCellPayload {
  operationalWorkCellId: number;
  companyId: number;
  driverId: number;
  driverName: string;
  driverCategory: string;
  isPostureroGuard: boolean;
  designatedTractorId?: number;
  designatedTractorEconomicNumber?: string;
  designatedTrailerId?: number;
  designatedTrailerEconomicNumber?: string;
  isTeamDrivingEligible: boolean;
  teamPartnerDriverId?: number;
  teamPartnerDriverName?: string;
  createdBy: string;
}

export interface DriverWeeklyShiftSchedule {
  id: number;
  companyId: number;
  driverId: number;
  driverName: string;
  weekNumber: number;
  year: number;
  shiftPatternName: string;
  mondayActive: boolean;
  mondayStartTime?: string;
  mondayEndTime?: string;
  tuesdayActive: boolean;
  tuesdayStartTime?: string;
  tuesdayEndTime?: string;
  wednesdayActive: boolean;
  wednesdayStartTime?: string;
  wednesdayEndTime?: string;
  thursdayActive: boolean;
  thursdayStartTime?: string;
  thursdayEndTime?: string;
  fridayActive: boolean;
  fridayStartTime?: string;
  fridayEndTime?: string;
  saturdayActive: boolean;
  saturdayStartTime?: string;
  saturdayEndTime?: string;
  sundayActive: boolean;
  sundayStartTime?: string;
  sundayEndTime?: string;
  totalScheduledHours: number;
  isApproved: boolean;
  approvedByUserName: string;
  digitalSignatureSha256: string;
  status: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateDriverWeeklyShiftSchedulePayload {
  companyId: number;
  driverId: number;
  driverName: string;
  weekNumber: number;
  year: number;
  shiftPatternName: string;
  mondayActive: boolean;
  mondayStartTime?: string;
  mondayEndTime?: string;
  tuesdayActive: boolean;
  tuesdayStartTime?: string;
  tuesdayEndTime?: string;
  wednesdayActive: boolean;
  wednesdayStartTime?: string;
  wednesdayEndTime?: string;
  thursdayActive: boolean;
  thursdayStartTime?: string;
  thursdayEndTime?: string;
  fridayActive: boolean;
  fridayStartTime?: string;
  fridayEndTime?: string;
  saturdayActive: boolean;
  saturdayStartTime?: string;
  saturdayEndTime?: string;
  sundayActive: boolean;
  sundayStartTime?: string;
  sundayEndTime?: string;
  createdBy: string;
}

export interface DriverAvailabilityKpis {
  totalDriversAvailable: number;
  driversInTransit: number;
  driversInRest: number;
  driversWithAbsence: number;
  activeWorkCells: number;
  nom087ViolationsCount: number;
  onCallGuardsAvailable: number;
  teamDriversCount: number;
  complianceRatePercentage: number;
}

export interface TripCashAdvanceDisbursementDto {
  id: number;
  companyId: number;
  advanceNumber: string;
  assignmentOrderId: number;
  tripReference: string;
  operatorId: number;
  operatorName: string;
  secondaryOperatorId?: number;
  secondaryOperatorName?: string;
  conceptId: number;
  conceptName: string;
  amount: number;
  currency: string;
  exchangeRate: number;
  disbursementMethod: string;
  recipientAccount: string;
  recipientBank: string;
  status: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  treasuryDisbursementBatchId?: number;
  bankReference?: string;
  bankDisbursedAtUtc?: string;
  voucherToken?: string;
  notes?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateTripCashAdvanceDisbursementRequest {
  companyId: number;
  assignmentOrderId: number;
  tripReference: string;
  operatorId: number;
  operatorName: string;
  secondaryOperatorId?: number;
  secondaryOperatorName?: string;
  conceptId: number;
  conceptName: string;
  amount: number;
  currency: string;
  exchangeRate: number;
  disbursementMethod: string;
  recipientAccount: string;
  recipientBank: string;
  notes?: string;
  estimatedFreightAmount: number;
}

export interface AuthorizeCashAdvanceRequest {
  advanceId: number;
  approve: boolean;
  rejectionReason?: string;
  authorizedBy: string;
}

export interface TreasuryDisbursementBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  bankCode: string;
  originAccountNumber: string;
  totalAmount: number;
  itemCount: number;
  status: string;
  generationToken: string;
  generatedBy: string;
  generatedAtUtc: string;
  processedAtUtc?: string;
  bankResponseFolio?: string;
  layoutPayload?: string;
  notes?: string;
}

export interface GenerateTreasuryLayoutBatchRequest {
  companyId: number;
  bankCode: string;
  originAccountNumber: string;
  advanceIds: number[];
  generatedBy: string;
  notes?: string;
}

export interface ApplyBankDisbursementConfirmationRequest {
  batchId: number;
  bankResponseFolio: string;
  processedAtUtc: string;
  updatedBy: string;
  notes?: string;
}
