// Vortex ERP - Modular Engine Types Part 23
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface DriverSettlementPerceptionDto {
  id: number;
  companyId: number;
  driverTripSettlementId: number;
  perceptionType: string;
  description: string;
  quantity: number;
  unitRate: number;
  totalAmount: number;
  satPerceptionCode: string;
  isFiscalExempt: boolean;
}

export interface AddPerceptionDto {
  driverTripSettlementId: number;
  perceptionType: string;
  description: string;
  quantity: number;
  unitRate: number;
  satPerceptionCode: string;
  isFiscalExempt: boolean;
}

export interface DriverSettlementDeductionDto {
  id: number;
  companyId: number;
  driverTripSettlementId: number;
  deductionType: string;
  description: string;
  amount: number;
  satDeductionCode: string;
  isFiscalDeduction: boolean;
  sourceEntityId?: number;
  sourceReferenceFolio?: string;
}

export interface AddDeductionDto {
  driverTripSettlementId: number;
  deductionType: string;
  description: string;
  amount: number;
  satDeductionCode: string;
  isFiscalDeduction: boolean;
  sourceEntityId?: number;
  sourceReferenceFolio?: string;
}

export interface DriverRouteLegPaymentDto {
  id: number;
  companyId: number;
  driverTripSettlementId: number;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  routeOrigin: string;
  routeDestination: string;
  distanceKm: number;
  isLoadedLeg: boolean;
  freightBilledAmount: number;
  ratePerKmOrPercent: number;
  subtotalLegEarnings: number;
}

export interface AddRouteLegPaymentDto {
  driverTripSettlementId: number;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  routeOrigin: string;
  routeDestination: string;
  distanceKm: number;
  isLoadedLeg: boolean;
  freightBilledAmount: number;
}

export interface DriverSettlementFiscalStampDto {
  id: number;
  companyId: number;
  driverTripSettlementId: number;
  uuid: string;
  pacCertificateNumber: string;
  stampedAtUtc: string;
  pacProviderName: string;
  originalChainSat: string;
  digitalSealSat: string;
  digitalSealEmisor: string;
  stampingStatus: string;
  cancellationAckUuid?: string;
  cancelledAtUtc?: string;
}

export interface DriverTripSettlementDto {
  id: number;
  companyId: number;
  settlementFolio: string;
  operatorEmployeeId: number;
  operatorName: string;
  operatorRfc: string;
  settlementType: 'COMISION_FLETE' | 'KILOMETRAJE_DESTADO' | string;
  fiscalPeriodYear: number;
  fiscalPeriodWeekOrMonth: number;
  settlementDateUtc: string;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  initialOdometerKm: number;
  finalOdometerKm: number;
  totalLoadedDistanceKm: number;
  totalEmptyDistanceKm: number;
  totalDistanceKm: number;
  totalFreightInvoicedAmount: number;
  baseSalaryAmount: number;
  totalPerceptionsAmount: number;
  totalDeductionsAmount: number;
  netPayableAmount: number;
  currency: string;
  totalDieselLitersReal: number;
  totalDieselLitersExpected: number;
  averageFuelEconomyKmPerLiter: number;
  fuelBonusOrPenaltyAmount: number;
  paymentMethod: string;
  bankAccountOrClabe: string;
  bankReference: string;
  disbursedAtUtc?: string;
  status: 'BORRADOR' | 'AUTORIZADO' | 'RECHAZADO' | 'TIMBRADO' | 'PAGADO' | string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  rejectionReason?: string;
  notes: string;
  createdAtUtc: string;
  perceptions: DriverSettlementPerceptionDto[];
  deductions: DriverSettlementDeductionDto[];
  routeLegs: DriverRouteLegPaymentDto[];
  fiscalStamp?: DriverSettlementFiscalStampDto;
}

export interface CreateDriverTripSettlementDto {
  operatorEmployeeId: number;
  operatorName: string;
  operatorRfc: string;
  settlementType: string;
  fiscalPeriodYear: number;
  fiscalPeriodWeekOrMonth: number;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  initialOdometerKm: number;
  finalOdometerKm: number;
  currency: string;
  paymentMethod: string;
  bankAccountOrClabe: string;
  notes: string;
}

export interface AuthorizeSettlementDto {
  isApproved: boolean;
  authorizedBy: string;
  rejectionReason?: string;
}

export interface CalculateFuelEconomyDto {
  driverTripSettlementId: number;
  totalDieselLitersReal: number;
  fuelPricePerLiter: number;
}

export interface DriverSettlementDashboardSummaryDto {
  activeSettlementsCount: number;
  pendingAuthorizationCount: number;
  stampedSettlementsMonthCount: number;
  totalNetDisbursedMonthAmount: number;
  averageNetPayPerDriverAmount: number;
  totalFuelBonusesPaidMonthAmount: number;
  totalFuelPenaltiesDeductedMonthAmount: number;
}

export interface VehicleCargoInsurancePolicyDto {
  id: number;
  companyId: number;
  policyFolio: string;
  insuranceCarrierName: string;
  policyType: string;
  unitId?: number;
  unitEconomicNumber?: string;
  trailerId?: number;
  trailerEconomicNumber?: string;
  policyStartUtc: string;
  policyExpirationUtc: string;
  insuredSumAmount: number;
  deductiveMaterialDamagePercent: number;
  deductiveTotalTheftPercent: number;
  deductiveCargoPercent: number;
  annualPremiumAmount: number;
  currency: string;
  policyStatus: string;
  contactPhoneEmergency?: string;
  agentBrokerName?: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateVehicleCargoInsurancePolicyDto {
  policyFolio: string;
  insuranceCarrierName: string;
  policyType: string;
  unitId?: number;
  unitEconomicNumber?: string;
  trailerId?: number;
  trailerEconomicNumber?: string;
  policyStartUtc: string;
  policyExpirationUtc: string;
  insuredSumAmount: number;
  deductiveMaterialDamagePercent: number;
  deductiveTotalTheftPercent: number;
  deductiveCargoPercent: number;
  annualPremiumAmount: number;
  currency: string;
  contactPhoneEmergency?: string;
  agentBrokerName?: string;
  notes: string;
}
