// Vortex ERP - Modular Engine Types Part 155
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateExtraordinaryExpenseRequest {
  incidentFolio?: string;
  tripFolio: string;
  employeeId: number;
  employeeFullName: string;
  expenseConcept: string;
  amountRequested: number;
  justification: string;
  locationHighway?: string;
}

export interface AuthorizeExtraordinaryExpenseRequest {
  isApproved: boolean;
  approvedAmount: number;
  authorizedBy: string;
  notes?: string;
}

export interface FinalizeExpenseVerificationRequest {
  expenseHeaderId: number;
  finalNotes?: string;
  closedBy: string;
}

export interface FuelDispatchVoucherDto {
  id: number;
  companyId: number;
  folio: string;
  vehicleCode: string;
  driverId: number;
  driverFullName: string;
  tripFolio: string;
  gasStationId: number;
  gasStationName: string;
  fuelType: string;
  requestedLiters: number;
  confirmedLiters: number;
  unitPrice: number;
  subtotalAmount: number;
  vatPercentage: number;
  vatAmount: number;
  iepsAmount: number;
  totalAmount: number;
  odometerReading: number;
  odometerEcm?: number;
  status: string;
  isExternalPermit: boolean;
  externalCarrierName?: string;
  notes?: string;
  validityStartDateUtc: string;
  validityEndDateUtc?: string;
  authorizedAtUtc?: string;
  authorizedBy?: string;
  createdAtUtc: string;
}

export interface FuelLoadingEventDto {
  id: number;
  companyId: number;
  voucherId?: number;
  loadingFolio: string;
  vehicleCode: string;
  driverId: number;
  driverFullName: string;
  tripFolio: string;
  fuelCardNumber?: string;
  ticketNumber?: string;
  authorizationCode?: string;
  gasStationId: number;
  gasStationName: string;
  fuelDateUtc: string;
  litersLoaded: number;
  costPerLiter: number;
  totalCost: number;
  odometerAtLoading: number;
  previousOdometer?: number;
  kilometersTraveled?: number;
  efficiencyKmL?: number;
  status: string;
  isFullTank: boolean;
  notes?: string;
  createdAtUtc: string;
}

export interface FuelGasStationDispensaryDto {
  id: number;
  companyId: number;
  stationCode: string;
  stationName: string;
  supplierRfc: string;
  supplierCommercialName: string;
  crePermitNumber: string;
  highwayLocation: string;
  state: string;
  latitude: number;
  longitude: number;
  hasDirectCreditAgreement: boolean;
  acceptsElectronicCard: boolean;
  acceptsVoucherPaper: boolean;
  contactPhone?: string;
  contactEmail?: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface FuelPriceAgreementDto {
  id: number;
  companyId: number;
  gasStationId: number;
  agreementCode: string;
  fuelType: string;
  contractedPricePerLiter: number;
  wholesaleDiscountPerLiter: number;
  netPricePerLiter: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  isActive: boolean;
  notes?: string;
  createdAtUtc: string;
}

export interface FuelInvoiceConciliationMatchDto {
  id: number;
  companyId: number;
  fuelLoadingEventId: number;
  supplierInvoiceFolio: string;
  fiscalUuid: string;
  supplierRfc: string;
  invoiceDateUtc: string;
  invoicedLiters: number;
  invoicedAmount: number;
  dispatchedLiters: number;
  dispatchedAmount: number;
  varianceLiters: number;
  varianceAmount: number;
  matchStatus: string;
  passedToAccountsPayable: boolean;
  cxpFolio?: string;
  conciliatedAtUtc?: string;
  conciliatedBy?: string;
  observations?: string;
  createdAtUtc: string;
}

export interface FuelTelemetryEcmComparisonDto {
  id: number;
  companyId: number;
  vehicleCode: string;
  tripFolio: string;
  driverId: number;
  driverFullName: string;
  ecmFuelConsumedLiters: number;
  actualPumpLoadedLiters: number;
  varianceLiters: number;
  variancePercentage: number;
  ecmEfficiencyKmL: number;
  calculatedEfficiencyKmL: number;
  deviationSeverity: string;
  comparisonDateUtc: string;
  diagnosticNotes?: string;
  createdAtUtc: string;
}

export interface FuelDieselSummaryKpisDto {
  activeVouchersCount: number;
  pendingConciliationLoadingsCount: number;
  totalLitersLoadedMonth: number;
  totalFuelExpenditureMonth: number;
  averageFleetEfficiencyKmL: number;
  ecmAnomaliesCount: number;
  approvedStationsCount: number;
}

export interface CreateFuelDispatchVoucherRequest {
  vehicleCode: string;
  driverId: number;
  driverFullName: string;
  tripFolio: string;
  gasStationId: number;
  gasStationName: string;
  fuelType: string;
  requestedLiters: number;
  unitPrice: number;
  odometerReading: number;
  odometerEcm?: number;
  isExternalPermit: boolean;
  externalCarrierName?: string;
  notes?: string;
}

export interface AuthorizeFuelVoucherRequest {
  voucherId: number;
  approvedLiters: number;
  authorizedBy: string;
  notes?: string;
}

export interface RegisterFuelLoadingEventRequest {
  voucherId?: number;
  vehicleCode: string;
  driverId: number;
  driverFullName: string;
  tripFolio: string;
  fuelCardNumber?: string;
  ticketNumber?: string;
  authorizationCode?: string;
  gasStationId: number;
  gasStationName: string;
  fuelDateUtc: string;
  litersLoaded: number;
  costPerLiter: number;
  odometerAtLoading: number;
  previousOdometer?: number;
  isFullTank: boolean;
  notes?: string;
}

export interface CreateGasStationRequest {
  stationCode: string;
  stationName: string;
  supplierRfc: string;
  supplierCommercialName: string;
  crePermitNumber: string;
  highwayLocation: string;
  state: string;
  latitude: number;
  longitude: number;
  hasDirectCreditAgreement: boolean;
  acceptsElectronicCard: boolean;
  acceptsVoucherPaper: boolean;
  contactPhone?: string;
  contactEmail?: string;
}

export interface CreatePriceAgreementRequest {
  gasStationId: number;
  agreementCode: string;
  fuelType: string;
  contractedPricePerLiter: number;
  wholesaleDiscountPerLiter: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  notes?: string;
}
