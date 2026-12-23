// Vortex ERP - Modular Engine Types Part 59
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { FuelChargeStatusEnum, FuelProviderTypeEnum, FuelReconciliationStatusEnum } from './engineTypesPart058';

export interface FuelChargeDto {
  id: number;
  companyId: number;
  folio: string;
  fuelVoucherId?: number | null;
  fuelVoucherFolio?: string | null;
  unitId: number;
  unitCode: string;
  driverId: number;
  driverFullName: string;
  tripId?: number | null;
  tripFolio?: string | null;
  stationId: number;
  stationName: string;
  ticketNumber: string;
  cardNumber?: string | null;
  fuelType: string;
  litersCharged: number;
  unitPrice: number;
  subtotalAmount: number;
  iepsAmount: number;
  ivaAmount: number;
  totalAmount: number;
  odometer: number;
  sourceLayoutBatchFolio?: string | null;
  status: FuelChargeStatusEnum;
  dispatchedAtUtc: string;
  settlementFolio?: string | null;
  dispersedAtUtc?: string | null;
  notes?: string | null;
  createdAtUtc: string;
}

export interface RegisterFuelChargeDto {
  companyId: number;
  fuelVoucherId?: number | null;
  unitId: number;
  unitCode: string;
  driverId: number;
  driverFullName: string;
  tripId?: number | null;
  tripFolio?: string | null;
  stationId: number;
  stationName: string;
  ticketNumber: string;
  cardNumber?: string | null;
  fuelType: string;
  litersCharged: number;
  unitPrice: number;
  odometer: number;
  dispatchedAtUtc: string;
  notes?: string | null;
}

export interface FuelLayoutImportBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  providerType: FuelProviderTypeEnum;
  originalFileName: string;
  totalRecords: number;
  totalLiters: number;
  totalAmount: number;
  matchedRecords: number;
  unmatchedRecords: number;
  status: string;
  processedBy: string;
  processedAtUtc: string;
  errorSummary?: string | null;
}

export interface ImportFuelLayoutBatchDto {
  companyId: number;
  providerType: FuelProviderTypeEnum;
  originalFileName: string;
  records: RegisterFuelChargeDto[];
  processedBy: string;
}

export interface FuelVoucherChargeReconciliationDto {
  id: number;
  companyId: number;
  reconciliationFolio: string;
  fuelVoucherId: number;
  fuelVoucherFolio: string;
  fuelChargeId: number;
  fuelChargeFolio: string;
  voucherLiters: number;
  chargedLiters: number;
  literVariance: number;
  voucherAmount: number;
  chargedAmount: number;
  amountVariance: number;
  status: FuelReconciliationStatusEnum;
  chargeToDriver: boolean;
  amountChargedToDriver: number;
  discrepancyReason?: string | null;
  evaluatedBy: string;
  evaluatedAtUtc: string;
}

export interface ReconcileFuelChargeDto {
  companyId: number;
  fuelVoucherId: number;
  fuelChargeId: number;
  chargeExcessToDriver: boolean;
  discrepancyReason?: string | null;
  evaluatedBy: string;
}

export interface DisperseFuelToSettlementDto {
  companyId: number;
  fuelChargeIds: number[];
  settlementFolio: string;
  dispersedBy: string;
}

export interface FuelStationConvenioDto {
  id: number;
  companyId: number;
  stationCode: string;
  name: string;
  providerType: FuelProviderTypeEnum;
  corporateName: string;
  taxIdRfc: string;
  address: string;
  city: string;
  state: string;
  contactPhone?: string | null;
  contactEmail?: string | null;
  agreedDieselPrice: number;
  agreedUreaPrice: number;
  corporateDiscountPerLiter: number;
  latitude: number;
  longitude: number;
  isActive: boolean;
  operatingHours?: string | null;
  notes?: string | null;
}

export interface CreateFuelStationDto {
  companyId: number;
  stationCode: string;
  name: string;
  providerType: FuelProviderTypeEnum;
  corporateName: string;
  taxIdRfc: string;
  address: string;
  city: string;
  state: string;
  contactPhone?: string | null;
  contactEmail?: string | null;
  agreedDieselPrice: number;
  agreedUreaPrice: number;
  corporateDiscountPerLiter: number;
  latitude: number;
  longitude: number;
  operatingHours?: string | null;
  notes?: string | null;
}

export interface FuelSummaryKpiDto {
  totalVouchersIssued: number;
  totalLitersAuthorized: number;
  pendingApprovalCount: number;
  totalChargesRecorded: number;
  totalLitersCharged: number;
  totalAmountCharged: number;
  reconciledChargesCount: number;
  unmatchedChargesCount: number;
  dispersedChargesCount: number;
  totalLitersVariance: number;
}

export type DriverPayrollSettlementStatus =
  | 'Draft'
  | 'Calculated'
  | 'InReview'
  | 'Authorized'
  | 'DisbursedSpei'
  | 'StampedCfdi'
  | 'Cancelled';

export type DriverSettlementBonusType =
  | 'DieselEfficiency'
  | 'OnTimeDelivery'
  | 'SafeDrivingMileage'
  | 'CustomerService'
  | 'ExtraordinaryService';

export type DriverSettlementExpenseCategory =
  | 'TollHighway'
  | 'WeighStation'
  | 'UnloadingManeuver'
  | 'TruckWash'
  | 'MinorEmergencyRepair'
  | 'ParkingOrYard'
  | 'OtherOperational';

export type DriverSettlementBankCode =
  | 'BBVA'
  | 'Banorte'
  | 'Santander'
  | 'Citibanamex'
  | 'HSBC'
  | 'Scotiabank'
  | 'Other';

export interface DriverSettlementBonusDetailDto {
  id: number;
  companyId: number;
  driverPayrollSettlementId: number;
  bonusType: DriverSettlementBonusType;
  bonusDescription: string;
  targetMetricValue: number;
  actualMetricValue: number;
  bonusAmount: number;
  approvedByUser: string;
  isFiscalExempt: boolean;
  notes?: string | null;
  createdAtUtc: string;
}

export interface DriverSettlementExpenseLineDto {
  id: number;
  companyId: number;
  driverPayrollSettlementId: number;
  expenseCategory: DriverSettlementExpenseCategory;
  ticketInvoiceNumber: string;
  stationOrVendorName: string;
  expenseAmount: number;
  isReimbursable: boolean;
  voucherFolio?: string | null;
  approvedByUser: string;
  justification?: string | null;
  createdAtUtc: string;
}
