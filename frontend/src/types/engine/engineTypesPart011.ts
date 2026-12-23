// Vortex ERP - Modular Engine Types Part 11
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface VehicleInsurancePolicyDto {
  id: number;
  companyId: number;
  insuranceCompanyName: string;
  policyNumber: string;
  endorsementNumber: string;
  unitId: number;
  unitNumber: string;
  coverageType: string;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  insuredAmount: number;
  netPremium: number;
  materialDamageDeductiblePercentage: number;
  totalTheftDeductiblePercentage: number;
  includesTowingAndRoadsideAssistance: boolean;
  policyStatus: 'VIGENTE' | 'POR_VENCER' | 'VENCIDA' | 'CANCELADA' | string;
  brokerContact: string;
  emergencyPhone: string;
  notes: string;
  daysRemaining: number;
  alertLevel: string;
  createdAtUtc: string;
}

export interface CreateVehicleInsurancePolicyRequest {
  companyId: number;
  insuranceCompanyName: string;
  policyNumber: string;
  endorsementNumber?: string;
  unitId: number;
  unitNumber: string;
  coverageType: string;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  insuredAmount: number;
  netPremium: number;
  materialDamageDeductiblePercentage?: number;
  totalTheftDeductiblePercentage?: number;
  includesTowingAndRoadsideAssistance?: boolean;
  brokerContact?: string;
  emergencyPhone?: string;
  notes?: string;
}

export interface FixedAssetAndTireDashboardSummaryDto {
  totalFixedAssets: number;
  totalMoiValue: number;
  totalBookValue: number;
  totalActiveTires: number;
  alertTiresCount: number;
  criticalRetireTiresCount: number;
  totalInsurancePolicies: number;
  expiringInsurancePoliciesCount: number;
  expiredInsurancePoliciesCount: number;
}

export interface CommercialAgreementDto {
  id: number;
  companyId: number;
  agreementFolio: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  agreementType: string;
  currency: 'MXN' | 'USD' | string;
  agreedFixExchangeRate: number;
  creditDays: number;
  creditLimit: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  paymentTermCondition: string;
  appliesFuelSurcharge: boolean;
  baseDieselPrice: number;
  freeGraceHoursLoading: number;
  freeGraceHoursUnloading: number;
  layoverHourlyRate: number;
  status: 'VIGENTE' | 'POR_AUTORIZAR' | 'VENCIDO' | 'CANCELADO' | string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  notes: string;
  activeRoutesCount: number;
}

export interface CreateCommercialAgreementPayload {
  customerId?: number;
  customerName: string;
  customerRfc: string;
  agreementType: string;
  currency: string;
  agreedFixExchangeRate: number;
  creditDays: number;
  creditLimit: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  paymentTermCondition: string;
  appliesFuelSurcharge: boolean;
  baseDieselPrice: number;
  freeGraceHoursLoading: number;
  freeGraceHoursUnloading: number;
  layoverHourlyRate: number;
  notes: string;
}

export interface RouteRateItemDto {
  id: number;
  companyId: number;
  commercialAgreementId: number;
  agreementFolio: string;
  customerName: string;
  routeCode: string;
  originState: string;
  originCity: string;
  destinationState: string;
  destinationCity: string;
  routeDescription: string;
  distanceKm: number;
  vehicleConfiguration: string;
  baseFreightRate: number;
  currency: string;
  tollsAmount: number;
  tollsIncludedInBaseRate: boolean;
  emptyMovementRate: number;
  ratePerTonOrPallet: number;
  targetProfitMarginPercentage: number;
  estimatedCostAmount: number;
  requiresManagerAuthorization: boolean;
  status: 'ACTIVA' | 'POR_AUTORIZAR' | 'SUSPENDIDA' | string;
  authorizationNotes?: string;
}

export interface CreateRouteRateItemPayload {
  commercialAgreementId: number;
  routeCode: string;
  originState: string;
  originCity: string;
  destinationState: string;
  destinationCity: string;
  distanceKm: number;
  vehicleConfiguration: string;
  baseFreightRate: number;
  currency: string;
  tollsAmount: number;
  tollsIncludedInBaseRate: boolean;
  emptyMovementRate: number;
  ratePerTonOrPallet: number;
  targetProfitMarginPercentage: number;
  estimatedCostAmount: number;
  authorizationNotes?: string;
}

export interface CommercialQuotationInputPayload {
  baseFreightRate: number;
  distanceKm: number;
  vehicleConfiguration: string;
  tollsAmount: number;
  tollsIncludedInBaseRate: boolean;
  currentDieselPrice: number;
  baseDieselPrice: number;
  layoverHours: number;
  requiresArmedEscort: boolean;
  corridorOrRoute: string;
  currency?: string;
  exchangeRate?: number;
  estimatedOperatingCost?: number;
  additionalAccessorials?: number;
}

export interface FreightQuotationResultDto {
  baseFreightRate: number;
  currency: string;
  distanceKm: number;
  vehicleConfiguration: string;
  tollsAmount: number;
  tollsIncludedInBaseRate: boolean;
  tollsBillableAmount: number;
  fuelSurchargePercentage: number;
  fuelSurchargeAmount: number;
  layoverHoursRequested: number;
  layoverFreeGraceHours: number;
  layoverBillableHours: number;
  layoverHourlyRate: number;
  layoverTotalCharge: number;
  armedEscortCharge: number;
  armedEscortMandatory: boolean;
  additionalAccessorials: number;
  subtotalBeforeTax: number;
  vatRate: number;
  vatAmount: number;
  vatWithholdingRate: number;
  vatWithholdingAmount: number;
  totalQuotationAmount: number;
  estimatedOperatingCost: number;
  projectedProfitMarginPercentage: number;
  minimumRequiredProfitMargin: number;
  requiresManagerAuthorization: boolean;
  authorizationStatus: string;
  policyApplied: string;
  summaryNotes: string;
}

export interface CommercialPricingDashboardSummaryDto {
  totalAgreements: number;
  activeAgreements: number;
  pendingAuthorizationAgreements: number;
  totalRoutes: number;
  averageProfitMarginPercentage: number;
  currentNationalAverageDieselPrice: number;
  quotesGeneratedThisMonth: number;
  activePolicyName: string;
}

export interface PayrollPeriodSummaryDto {
  id: number;
  companyId: number;
  code: string;
  periodType: string;
  fiscalYear: number;
  periodNumber: number;
  startDate: string;
  endDate: string;
  paymentDate: string;
  status: string;
  totalEmployees: number;
  totalGrossPay: number;
  totalDeductions: number;
  totalNetPay: number;
}
