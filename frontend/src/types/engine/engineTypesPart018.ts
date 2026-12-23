// Vortex ERP - Modular Engine Types Part 18
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface DispenseFuelTransactionRequest {
  tankId: number;
  dispenserHoseCode: string;
  unitId: number;
  economicNumber: string;
  operatorId: number;
  operatorName: string;
  rfidCardNumber?: string;
  odometerKm: number;
  ecmOdometerKm: number;
  litersDispensed: number;
  unitCostPrice: number;
  previousOdometerKm: number;
  photoEvidenceUrl?: string;
}

export interface RouteFuelVoucherDto {
  id: number;
  companyId: number;
  voucherFolio: string;
  tripAssignmentFolio?: string;
  unitId: number;
  economicNumber: string;
  operatorId: number;
  operatorName: string;
  externalStationId: number;
  stationName: string;
  stationBrandCode: string;
  locationDescription?: string;
  authorizedLiters: number;
  maxAuthorizedAmount: number;
  fuelType: string;
  voucherAuthCode: string;
  cardFolio?: string;
  status: string; 
  confirmedLiters: number;
  confirmedUnitPrice: number;
  confirmedTotalAmount: number;
  confirmedAtUtc?: string;
  confirmedInvoiceFolio?: string;
  confirmedInvoiceUuid?: string;
  createdAtUtc: string;
}

export interface CreateRouteFuelVoucherRequest {
  tripAssignmentFolio?: string;
  unitId: number;
  economicNumber: string;
  operatorId: number;
  operatorName: string;
  externalStationId: number;
  stationName: string;
  stationBrandCode: string;
  locationDescription?: string;
  authorizedLiters: number;
  maxAuthorizedAmount: number;
  fuelType: string;
  cardFolio?: string;
}

export interface ConfirmRouteFuelVoucherRequest {
  confirmedLiters: number;
  confirmedUnitPrice: number;
  confirmedTotalAmount: number;
  confirmedInvoiceFolio: string;
  confirmedInvoiceUuid?: string;
}

export interface FuelInvoiceReconciliationDto {
  id: number;
  companyId: number;
  reconciliationFolio: string;
  vendorId: number;
  vendorName: string;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  totalVouchersCount: number;
  totalInvoicedLiters: number;
  totalVoucherLiters: number;
  litersDiscrepancy: number;
  totalInvoicedAmount: number;
  totalVoucherAmount: number;
  amountDiscrepancy: number;
  reconciliationStatus: string; 
  resolutionNotes?: string;
  createdAtUtc: string;
}

export interface RunFuelReconciliationRequest {
  vendorId: number;
  vendorName: string;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  totalInvoicedLiters: number;
  totalInvoicedAmount: number;
  resolutionNotes?: string;
}

export interface FuelManagementSummaryDto {
  activeTanksCount: number;
  totalStoredVolumeLiters: number;
  totalStorageCapacityLiters: number;
  blockedTanksCount: number;
  refillsThisMonthCount: number;
  refillVolumeLiters: number;
  dispenserTransactionsCount: number;
  averageFleetEfficiencyKmpl: number;
  pendingVouchersCount: number;
  monthlyFuelExpenseAmount: number;
}

export interface TollBoothDto {
  id: number;
  companyId: number;
  boothCode: string;
  boothName: string;
  highwayRoute: string;
  highwaySegment: string;
  concessionaireName: string;
  concessionaireRfc: string;
  latitude: number;
  longitude: number;
  kilometerMarker: number;
  rateAxles2: number;
  rateAxles3: number;
  rateAxles5: number;
  rateAxles6: number;
  rateAxles8: number;
  rateAxles9: number;
  vatRate: number;
  requiresTaxInvoice: boolean;
  iaveSctCode: string;
  status: string;
}

export interface CreateTollBoothRequest {
  boothCode: string;
  boothName: string;
  highwayRoute: string;
  highwaySegment: string;
  concessionaireName: string;
  concessionaireRfc: string;
  latitude: number;
  longitude: number;
  kilometerMarker: number;
  rateAxles2: number;
  rateAxles3: number;
  rateAxles5: number;
  rateAxles6: number;
  rateAxles8: number;
  rateAxles9: number;
  vatRate: number;
  iaveSctCode: string;
}

export interface VehicleTollTagDto {
  id: number;
  companyId: number;
  unitId: number;
  economicNumber: string;
  tagProvider: string;
  tagCardNumber: string;
  accountNumber: string;
  tagModality: string;
  currentBalanceAmount: number;
  creditLimitAmount: number;
  assignedDateUtc: string;
  status: string;
  systemNotes?: string;
}

export interface RegisterVehicleTollTagRequest {
  unitId: number;
  economicNumber: string;
  tagProvider: string;
  tagCardNumber: string;
  accountNumber: string;
  tagModality: string;
  creditLimitAmount: number;
  systemNotes?: string;
}

export interface TollCrossingTransactionDto {
  id: number;
  companyId: number;
  transactionFolio: string;
  vehicleTollTagId: number;
  tagCardNumber: string;
  unitId: number;
  economicNumber: string;
  operatorId?: number;
  operatorName?: string;
  tripAssignmentId?: number;
  tripAssignmentFolio?: string;
  tollBoothId?: number;
  boothCode: string;
  boothName: string;
  laneNumber: string;
  crossingTimestampUtc: string;
  billedAxlesCount: number;
  expectedAmount: number;
  chargedAmount: number;
  varianceAmount: number;
  paymentMethod: string;
  authorizationFolio: string;
  tagProvider: string;
  auditStatus: string;
  auditRemarks?: string;
  tollInvoiceReconciliationId?: number;
  createdAtUtc: string;
}

export interface RecordTollCrossingRequest {
  vehicleTollTagId: number;
  tagCardNumber: string;
  unitId: number;
  economicNumber: string;
  operatorId?: number;
  operatorName?: string;
  tripAssignmentId?: number;
  tripAssignmentFolio?: string;
  tollBoothId?: number;
  boothCode: string;
  boothName: string;
  laneNumber: string;
  crossingTimestampUtc: string;
  billedAxlesCount: number;
  expectedAmount: number;
  chargedAmount: number;
  paymentMethod: string;
  authorizationFolio: string;
  tagProvider: string;
  isAuthorizedRoute: boolean;
}
