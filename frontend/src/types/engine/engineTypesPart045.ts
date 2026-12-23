// Vortex ERP - Modular Engine Types Part 45
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface SeveranceSettlementFilterDto {
  companyId?: number;
  employeeId?: number;
  department?: string;
  terminationType?: number;
  status?: number;
  startDateUtc?: string;
  endDateUtc?: string;
  page?: number;
  pageSize?: number;
}

export interface MealServiceShiftResponseDto {
  id: number;
  diningFacilityId: number;
  shiftName: string;
  serviceType: string;
  startTime: string;
  endTime: string;
  fullMealPriceToCompany: number;
  standardEmployeeCostShare: number;
  standardCompanySubsidyAmount: number;
  isActive: boolean;
  notes: string;
}

export interface IndustrialDiningFacilityResponseDto {
  id: number;
  companyId: number;
  facilityCode: string;
  facilityName: string;
  operatingYardLocation: string;
  seatingCapacity: number;
  isActive: boolean;
  cateringVendorId: number;
  cateringVendorName: string;
  cateringVendorRfc: string;
  contactPhone: string;
  notes: string;
  createdAtUtc: string;
  shifts: MealServiceShiftResponseDto[];
}

export interface CreateIndustrialDiningFacilityDto {
  companyId: number;
  facilityCode: string;
  facilityName: string;
  operatingYardLocation: string;
  seatingCapacity: number;
  cateringVendorId: number;
  cateringVendorName: string;
  cateringVendorRfc: string;
  contactPhone?: string;
  notes?: string;
}

export interface CreateMealServiceShiftDto {
  diningFacilityId: number;
  shiftName: string;
  serviceType: number;
  startTime: string;
  endTime: string;
  fullMealPriceToCompany: number;
  notes?: string;
}

export interface EmployeeMealVoucherResponseDto {
  id: number;
  companyId: number;
  voucherFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  jobPosition: string;
  isLongHaulDriver: boolean;
  diningFacilityId: number;
  serviceType: string;
  validDateUtc: string;
  status: string;
  qrSecurityToken: string;
  rfidBadgeTag?: string;
  agreedMealPrice: number;
  companySubsidyAmount: number;
  employeePayrollDeductionAmount: number;
  redeemedAtUtc?: string;
  redeemedAtFacilityName?: string;
  notes: string;
  createdAtUtc: string;
}

export interface IssueMealVoucherDto {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  jobPosition: string;
  isLongHaulDriver: boolean;
  diningFacilityId: number;
  serviceType: number;
  validDateUtc: string;
  mealPrice: number;
  rfidBadgeTag?: string;
  notes?: string;
}

export interface RedeemMealVoucherDto {
  qrSecurityToken: string;
  diningFacilityId: number;
  redeemedFacilityName?: string;
  notes?: string;
}

export interface MealConsumptionRecordResponseDto {
  id: number;
  companyId: number;
  consumptionFolio: string;
  diningFacilityId: number;
  diningFacilityName: string;
  mealVoucherId?: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  consumptionDateUtc: string;
  serviceType: string;
  menuDescription: string;
  totalMealCost: number;
  subsidizedAmountByCompany: number;
  chargedAmountToEmployee: number;
  isExemptFromSbcIntegration: boolean;
  isDeductedFromPayroll: boolean;
  payrollPeriodReference?: string;
  isFraudSuspect: boolean;
  fraudAlertReason?: string;
  notes: string;
  createdAtUtc: string;
}

export interface RegisterMealConsumptionDto {
  companyId: number;
  diningFacilityId: number;
  mealVoucherId?: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  isLongHaulDriver: boolean;
  serviceType: number;
  menuDescription: string;
  totalMealCost: number;
  notes?: string;
}

export interface CateringVendorSettlementResponseDto {
  id: number;
  companyId: number;
  settlementFolio: string;
  diningFacilityId: number;
  cateringVendorId: number;
  cateringVendorName: string;
  fiscalYear: number;
  fiscalMonth: number;
  totalMealsRecordedByFacility: number;
  totalMealsInvoicedByVendor: number;
  discrepancyMealsCount: number;
  facilityTotalAmount: number;
  vendorInvoicedAmount: number;
  discrepancyAmount: number;
  finalApprovedPaymentAmount: number;
  status: string;
  vendorInvoiceUuid?: string;
  bankDisbursementReference?: string;
  notes: string;
  createdAtUtc: string;
}

export interface GenerateCateringSettlementDto {
  companyId: number;
  diningFacilityId: number;
  cateringVendorId: number;
  cateringVendorName: string;
  fiscalYear: number;
  fiscalMonth: number;
  totalMealsInvoicedByVendor: number;
  vendorInvoicedAmount: number;
  vendorInvoiceUuid?: string;
  notes?: string;
}

export interface ApproveCateringSettlementDto {
  settlementId: number;
  approverUser: string;
  bankDisbursementReference?: string;
  notes?: string;
}

export interface DiningDashboardSummaryDto {
  totalDiningFacilities: number;
  activeVouchersCount: number;
  totalConsumptionsThisMonth: number;
  totalMealsCostThisMonth: number;
  totalCompanySubsidyThisMonth: number;
  totalEmployeePayrollDeductionThisMonth: number;
  suspectedFraudEventsCount: number;
  pendingCateringSettlementsCount: number;
}

export interface MealConsumptionFilterDto {
  companyId?: number;
  diningFacilityId?: number;
  employeeId?: number;
  serviceType?: number;
  onlyFraudSuspects?: boolean;
  startDateUtc?: string;
  endDateUtc?: string;
  page?: number;
  pageSize?: number;
}

export type UniformItemCategory =
  | 'Camisa'
  | 'Pantalon'
  | 'Calzado'
  | 'ChalecoReflejante'
  | 'ChamarraTermica'
  | 'CascoProteccion'
  | 'LentesSeguridad'
  | 'GuantesCarnaza'
  | 'TaponesAuditivos'
  | 'Impermeable'
  | string;

export type UniformIssuanceType =
  | 'PeriodicaProgramada'
  | 'IngresoNuevo'
  | 'ReposicionDesgaste'
  | 'ReposicionExtraordinariaDano'
  | 'ReposicionPerdidaExtravio'
  | string;

export type UniformReturnReason =
  | 'BajaLaboralFiniquito'
  | 'RenovacionCiclo'
  | 'CambioTalla'
  | 'BajaPorIncapacidad'
  | string;
