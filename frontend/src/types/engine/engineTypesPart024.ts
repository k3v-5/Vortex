// Vortex ERP - Modular Engine Types Part 24
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AccidentSiniestroRecordDto {
  id: number;
  companyId: number;
  siniestroFolio: string;
  insuranceReportNumber: string;
  insurancePolicyId?: number;
  assignmentOrderId?: number;
  assignmentOrderFolio?: string;
  unitId?: number;
  unitEconomicNumber: string;
  trailerEconomicNumber?: string;
  operatorEmployeeId?: number;
  operatorName: string;
  incidentDateUtc: string;
  highwayLocationDescription: string;
  latitude?: number;
  longitude?: number;
  siniestroType: string;
  siniestroSeverity: string;
  hasInjuries: boolean;
  injuredPersonsCount: number;
  hasFatalities: boolean;
  fatalitiesCount: number;
  isCompanyAtFault: boolean;
  requiresCraneTowTruck: boolean;
  towYardLocation: string;
  siniestroStatus: string;
  driverDeclarationStatement: string;
  legalRepresentativeAssigned: string;
  notes: string;
  createdAtUtc: string;
  adjusterAssessment?: SiniestroAdjusterAssessmentDto;
  cargoClaims?: CargoDamageClaimRecordDto[];
  indemnifications?: InsuranceIndemnificationRecoveryDto[];
}

export interface CreateAccidentSiniestroRecordDto {
  insuranceReportNumber: string;
  insurancePolicyId?: number;
  assignmentOrderId?: number;
  assignmentOrderFolio?: string;
  unitId?: number;
  unitEconomicNumber: string;
  trailerEconomicNumber?: string;
  operatorEmployeeId?: number;
  operatorName: string;
  incidentDateUtc: string;
  highwayLocationDescription: string;
  latitude?: number;
  longitude?: number;
  siniestroType: string;
  siniestroSeverity: string;
  hasInjuries: boolean;
  injuredPersonsCount: number;
  hasFatalities: boolean;
  fatalitiesCount: number;
  isCompanyAtFault: boolean;
  requiresCraneTowTruck: boolean;
  towYardLocation: string;
  driverDeclarationStatement: string;
  legalRepresentativeAssigned: string;
  notes: string;
}

export interface CargoDamageClaimRecordDto {
  id: number;
  companyId: number;
  claimFolio: string;
  accidentSiniestroRecordId?: number;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  customerId: number;
  customerBusinessName: string;
  goodsDescription: string;
  serialOrVinNumber?: string;
  damageOrigin: string;
  damageExternalPart: string;
  damageType: string;
  damageSeverity: string;
  claimedDamageAmount: number;
  assessedDamageAmount: number;
  deductibleApplicableAmount: number;
  insuranceCoveredAmount: number;
  operatorLiabilityAmount: number;
  companyAbsorbedAmount: number;
  resolutionType: string;
  claimStatus: string;
  isQualityInspectionApproved: boolean;
  qualityInspectorUser?: string;
  qualityInspectedAtUtc?: string;
  resolutionNotes: string;
  createdAtUtc: string;
}

export interface CreateCargoDamageClaimRecordDto {
  accidentSiniestroRecordId?: number;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  customerId: number;
  customerBusinessName: string;
  goodsDescription: string;
  serialOrVinNumber?: string;
  damageOrigin: string;
  damageExternalPart: string;
  damageType: string;
  damageSeverity: string;
  claimedDamageAmount: number;
  isOperatorNegligent: boolean;
  operatorMonthlySalary: number;
  resolutionNotes: string;
}

export interface SiniestroAdjusterAssessmentDto {
  id: number;
  companyId: number;
  accidentSiniestroRecordId: number;
  adjusterFullName: string;
  insuranceCompanyName: string;
  adjusterLicenseNumber: string;
  adjusterContactPhone: string;
  assessmentDateUtc: string;
  responsibilityVerdict: string;
  tractorDamageVerdict: string;
  trailerDamageVerdict: string;
  cargoDamageVerdict: string;
  estimatedTractorRepairCost: number;
  estimatedTrailerRepairCost: number;
  estimatedCargoLossCost: number;
  estimatedThirdPartyDamageCost: number;
  totalEstimatedLossAmount: number;
  deductiblePayableAmount: number;
  assignedWorkshopName: string;
  settlementAgreementNumber: string;
  assessmentNotes: string;
  createdAtUtc: string;
}

export interface RegisterAdjusterAssessmentDto {
  accidentSiniestroRecordId: number;
  adjusterFullName: string;
  insuranceCompanyName: string;
  adjusterLicenseNumber: string;
  adjusterContactPhone: string;
  responsibilityVerdict: string;
  tractorDamageVerdict: string;
  trailerDamageVerdict: string;
  cargoDamageVerdict: string;
  estimatedTractorRepairCost: number;
  estimatedTrailerRepairCost: number;
  estimatedCargoLossCost: number;
  estimatedThirdPartyDamageCost: number;
  deductiblePayableAmount: number;
  assignedWorkshopName: string;
  settlementAgreementNumber: string;
  assessmentNotes: string;
}

export interface InsuranceIndemnificationRecoveryDto {
  id: number;
  companyId: number;
  recoveryFolio: string;
  accidentSiniestroRecordId: number;
  cargoDamageClaimRecordId?: number;
  insuranceCarrierName: string;
  paymentConcept: string;
  indemnifiedGrossAmount: number;
  deductibleSubtractedAmount: number;
  netSettlementPaidAmount: number;
  currency: string;
  settlementDateUtc: string;
  paymentMethod: string;
  bankReferenceTrackingNumber: string;
  bankAccountId?: number;
  recoveryStatus: string;
  notes: string;
  createdAtUtc: string;
}

export interface RegisterIndemnificationRecoveryDto {
  accidentSiniestroRecordId: number;
  cargoDamageClaimRecordId?: number;
  insuranceCarrierName: string;
  paymentConcept: string;
  indemnifiedGrossAmount: number;
  deductibleSubtractedAmount: number;
  currency: string;
  paymentMethod: string;
  bankReferenceTrackingNumber: string;
  bankAccountId?: number;
  notes: string;
}

export interface CargoInsuranceDashboardSummaryDto {
  activePoliciesCount: number;
  activeSiniestrosCount: number;
  pendingClaimsCount: number;
  totalClaimedAmount: number;
  totalIndemnifiedRecoveredAmount: number;
  totalOperatorDeductionsAmount: number;
  totalCompanyAbsorbedAmount: number;
  fleetLossRatioPercent: number;
}
