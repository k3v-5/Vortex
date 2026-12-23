// Vortex ERP - Modular Engine Types Part 33
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CleanTransportationAwardLevel, CleanTransportationProgramType, EnvironmentalCoverageType, EnvironmentalHologramType, VerificationInspectionStatus } from './engineTypesPart032';

export interface VehicleEnvironmentalVerificationDto {
  id: number;
  companyId: number;
  vehicleId: number;
  economicNumber: string;
  verificationCertificateFolio: string;
  verificationPeriod: string;
  hologramType: EnvironmentalHologramType;
  verificationCenterName: string;
  locationState: string;
  locationMunicipality: string;
  testDateUtc: string;
  validFromUtc: string;
  validToUtc: string;
  smokeAbsorptionCoefficientK: number;
  smokeOpacityPercentage: number;
  dynamometerHydrocarbonsPpm: number;
  dynamometerCarbonMonoxidePercent: number;
  dynamometerNitrogenOxidesPpm: number;
  odometerKm: number;
  costAmount: number;
  status: VerificationInspectionStatus;
  approvedByTechnician: string;
  technicalNotes: string;
  createdAtUtc: string;
}

export interface CreateEnvironmentalVerificationDto {
  vehicleId: number;
  economicNumber: string;
  verificationCertificateFolio: string;
  verificationPeriod: string;
  hologramType: EnvironmentalHologramType;
  verificationCenterName: string;
  locationState: string;
  locationMunicipality: string;
  testDateUtc: string;
  smokeAbsorptionCoefficientK: number;
  smokeOpacityPercentage: number;
  dynamometerHydrocarbonsPpm: number;
  dynamometerCarbonMonoxidePercent: number;
  dynamometerNitrogenOxidesPpm: number;
  odometerKm: number;
  costAmount: number;
  approvedByTechnician: string;
  technicalNotes: string;
  vehicleModelYear: number;
}

export interface CleanTransportationSmartWayAssessmentDto {
  id: number;
  companyId: number;
  assessmentYear: number;
  programType: CleanTransportationProgramType;
  vehicleId: number;
  economicNumber: string;
  annualDistanceKm: number;
  annualDieselConsumedLiters: number;
  averageFuelEfficiencyKmPerLiter: number;
  annualFreightTonKilometers: number;
  carbonIntensityGramsCo2PerTonKm: number;
  hasSpeedGovernor: boolean;
  hasCabAeroRoofFairing: boolean;
  hasTrailerSideSkirts: boolean;
  hasLowRollingResistanceTires: boolean;
  hasAuxiliaryPowerUnitOrIdleReduction: boolean;
  hasTelematicsEcoDriving: boolean;
  awardLevel: CleanTransportationAwardLevel;
  awardScore: number;
  assessmentNotes: string;
  createdAtUtc: string;
}

export interface CreateSmartWayAssessmentDto {
  assessmentYear: number;
  programType: CleanTransportationProgramType;
  vehicleId: number;
  economicNumber: string;
  annualDistanceKm: number;
  annualDieselConsumedLiters: number;
  annualFreightTonKilometers: number;
  hasSpeedGovernor: boolean;
  hasCabAeroRoofFairing: boolean;
  hasTrailerSideSkirts: boolean;
  hasLowRollingResistanceTires: boolean;
  hasAuxiliaryPowerUnitOrIdleReduction: boolean;
  hasTelematicsEcoDriving: boolean;
  assessmentNotes: string;
}

export interface TripCarbonFootprintEmissionDto {
  id: number;
  companyId: number;
  tripFolio: string;
  assignmentOrderId?: number;
  vehicleId: number;
  economicNumber: string;
  originLocation: string;
  destinationLocation: string;
  distanceKm: number;
  cargoWeightTons: number;
  tonKilometers: number;
  dieselConsumedLiters: number;
  emissionFactorKgCo2ePerLiter: number;
  totalCo2eEmissionsKg: number;
  carbonIntensityGramsCo2ePerTonKm: number;
  baselineExpectedEmissionsKg: number;
  emissionsSavedKg: number;
  calculationDateUtc: string;
  isOffsetCertified: boolean;
  createdAtUtc: string;
}

export interface CalculateTripCarbonFootprintDto {
  tripFolio: string;
  assignmentOrderId?: number;
  vehicleId: number;
  economicNumber: string;
  originLocation: string;
  destinationLocation: string;
  distanceKm: number;
  cargoWeightTons: number;
  dieselConsumedLiters: number;
  baselineEfficiencyKmPerLiter?: number;
}

export interface EnvironmentalInsuranceAndCarbonOffsetDto {
  id: number;
  companyId: number;
  policyFolio: string;
  insuranceCarrierName: string;
  policyNumber: string;
  coverageType: EnvironmentalCoverageType;
  insuredAmount: number;
  deductibleAmount: number;
  validFromUtc: string;
  validToUtc: string;
  carbonCreditsPurchasedTons: number;
  carbonOffsetProjectName: string;
  carbonOffsetCertificateUrl: string;
  status: string;
  annualPremiumAmount: number;
  createdAtUtc: string;
}

export interface CreateEnvironmentalInsuranceOffsetDto {
  insuranceCarrierName: string;
  policyNumber: string;
  coverageType: EnvironmentalCoverageType;
  insuredAmount: number;
  deductibleAmount: number;
  validFromUtc: string;
  validToUtc: string;
  carbonCreditsPurchasedTons: number;
  carbonOffsetProjectName: string;
  carbonOffsetCertificateUrl: string;
  annualPremiumAmount: number;
}

export interface EnvironmentalEmissionsSummaryDto {
  totalVerifications: number;
  activeValidVerifications: number;
  averageOpacityK: number;
  smartWayCertifiedVehicles: number;
  totalFleetCo2eEmissionsTons: number;
  totalCarbonCreditsOffsetTons: number;
  doubleZeroHologramCount: number;
  zeroHologramCount: number;
}

export interface TireRfidPairingDto {
  id: number;
  companyId: number;
  tireAssetId: number;
  tireCode: string;
  rfidTagEpcHex: string;
  rfidFrequencyBand: string;
  protocolStandard: string;
  pairingDateUtc: string;
  pairedByTechnician: string;
  isActiveTag: boolean;
  lastScannedDateUtc?: string;
  lastScannedLocation?: string;
  lastScannedRssiSignalDbm?: number;
  lastScannedVehicleEconomicNumber?: string;
}

export interface CreateTireRfidPairingDto {
  tireAssetId: number;
  tireCode: string;
  rfidTagEpcHex: string;
  rfidFrequencyBand: string;
  protocolStandard: string;
  pairedByTechnician: string;
}

export interface RecordRfidScanDto {
  pairingId: number;
  scannedLocation: string;
  rssiSignalDbm: number;
  vehicleEconomicNumber?: string;
}

export interface TireDismountRecordDto {
  id: number;
  companyId: number;
  dismountFolio: string;
  tireAssetId: number;
  tireCode: string;
  unitId: number;
  unitEconomicNumber: string;
  positionCode: string;
  axleNumber: number;
  dismountDateUtc: string;
  dismountOdometerKm: number;
  dismountTreadDepthMm: number;
  dismountReason: string;
  dismountedByTechnician: string;
  dispositionDestination: string;
  scrapAuthorizationSupervisor?: string;
  scrapDisposalCertificateFolio?: string;
  scrapSalvageCreditAmount?: number;
  diagnosticNotes?: string;
}

export interface CreateTireDismountRecordDto {
  tireAssetId: number;
  tireCode: string;
  unitId: number;
  unitEconomicNumber: string;
  positionCode: string;
  axleNumber: number;
  dismountOdometerKm: number;
  dismountTreadDepthMm: number;
  dismountReason: string;
  dismountedByTechnician: string;
  dispositionDestination: string;
  scrapAuthorizationSupervisor?: string;
  scrapDisposalCertificateFolio?: string;
  scrapSalvageCreditAmount?: number;
  diagnosticNotes?: string;
}
