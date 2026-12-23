// Vortex ERP - Modular Engine Types Part 138
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ElectronicTrialBalanceEntryDto {
  accountId: number;
  accountNumber: string;
  accountName: string;
  satGroupingCode: string;
  level: number;
  nature: string;
  initialBalance: number;
  totalDebits: number;
  totalCredits: number;
  finalBalance: number;
}

export interface ElectronicTrialBalanceReportDto {
  companyId: number;
  fiscalYear: number;
  periodNumber: number;
  sumInitialDebits: number;
  sumInitialCredits: number;
  sumTotalDebits: number;
  sumTotalCredits: number;
  sumFinalDebits: number;
  sumFinalCredits: number;
  isBalanced: boolean;
  entries: ElectronicTrialBalanceEntryDto[];
}

export interface ElectronicSatXmlBatchDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  periodNumber: number;
  xmlType: string;
  rfc: string;
  version: string;
  generatedXmlContent: string;
  totalAccountsOrVouchers: number;
  totalDebits: number;
  totalCredits: number;
  status: string;
  generatedAtUtc: string;
}

export interface ElectronicAccountingSummaryDto {
  totalAccounts: number;
  affectableAccounts: number;
  totalVouchers: number;
  totalDebitsYear: number;
  totalCreditsYear: number;
  openPeriods: number;
  closedPeriods: number;
  xmlBatchesGenerated: number;
}

export interface CreateElectronicAccountPayload {
  companyId?: number;
  parentAccountId?: number;
  accountNumber: string;
  accountName: string;
  accountType: string;
  accountSubtype: string;
  level: number;
  nature: string;
  isAffectable: boolean;
  satGroupingCodeId?: number;
  satGroupingCode?: string;
  currency?: string;
}

export interface CreateElectronicJournalVoucherItemPayload {
  lineNumber: number;
  accountId: number;
  accountNumber: string;
  accountName: string;
  movementType: string;
  debitAmount: number;
  creditAmount: number;
  concept: string;
  reference?: string;
  fiscalUuid?: string;
  costCenter?: string;
}

export interface CreateElectronicJournalVoucherPayload {
  companyId?: number;
  fiscalYear: number;
  periodNumber: number;
  voucherType: string;
  series: string;
  folio: number;
  concept: string;
  voucherDateUtc: string;
  beneficiary?: string;
  beneficiaryType?: string;
  sourceModule: string;
  items: CreateElectronicJournalVoucherItemPayload[];
}

export interface ChangeElectronicAccountingPeriodStatusPayload {
  companyId?: number;
  fiscalYear: number;
  periodNumber: number;
  targetStatus: string;
  user: string;
}

export interface GenerateElectronicSatXmlPayload {
  companyId?: number;
  fiscalYear: number;
  periodNumber: number;
  xmlType: string;
  rfc: string;
}

export interface TripLogDto {
  id: number;
  companyId: number;
  assignmentOrderId: number;
  unitId: number;
  unitEconomicNumber: string;
  trailer1Plate?: string;
  trailer2Plate?: string;
  dollyPlate?: string;
  operatorEmployeeId: number;
  operatorName: string;
  routeId: number;
  routeName: string;
  originName: string;
  destinationName: string;
  plannedStartUtc: string;
  plannedEndUtc: string;
  actualStartUtc?: string;
  actualEndUtc?: string;
  status: string;
  isRefrigerated: boolean;
  reeferSetpointCelsius?: number;
  currentTemperatureCelsius?: number;
  isTemperatureAlarmActive: boolean;
  initialOdometerKm: number;
  finalOdometerKm?: number;
  currentOdometerKm?: number;
  odometerDiscrepancyKm?: number;
  currentLocationDescription?: string;
  lastLatitude?: number;
  lastLongitude?: number;
  isTruncated: boolean;
  truncatedReason?: string;
  comments?: string;
  createdAtUtc: string;
}

export interface TripLogCheckpointDto {
  id: number;
  tripLogId: number;
  checkpointSequence: number;
  locationName: string;
  checkpointType: string;
  plannedArrivalUtc?: string;
  actualArrivalUtc?: string;
  departureUtc?: string;
  odometerAtCheckpointKm?: number;
  temperatureAtCheckpointCelsius?: number;
  status: string;
  isConfirmed: boolean;
  notes?: string;
  recordedBy?: string;
}

export interface TripLogObservationDto {
  id: number;
  tripLogId: number;
  observationType: string;
  observationText: string;
  recordedAtUtc: string;
  recordedBy: string;
  urgencyLevel: string;
  isResolved: boolean;
  latitude?: number;
  longitude?: number;
}

export interface TripRouteDeviationDto {
  id: number;
  tripLogId: number;
  detectedAtUtc: string;
  reason: string;
  latitude: number;
  longitude: number;
  deviationKm: number;
  isAuthorized: boolean;
  authorizedBy?: string;
}

export interface TripTemperatureReadingDto {
  id: number;
  tripLogId: number;
  sensorId: string;
  recordedAtUtc: string;
  temperatureCelsius: number;
  humidityPercent?: number;
  reeferMode?: string;
  isAlarm: boolean;
  alarmReason?: string;
}

export interface TripLogDetailDto {
  trip: TripLogDto;
  checkpoints: TripLogCheckpointDto[];
  observations: TripLogObservationDto[];
  deviations: TripRouteDeviationDto[];
  recentTemperatures: TripTemperatureReadingDto[];
}

export interface OperationalTrackingSummaryDto {
  totalTrips: number;
  inTransitTrips: number;
  scheduledTrips: number;
  loadingTrips: number;
  unloadingTrips: number;
  stoppedTrips: number;
  completedTripsToday: number;
  refrigeratedTripsInTransit: number;
  temperatureAlertsActive: number;
  pendingObservations: number;
}
