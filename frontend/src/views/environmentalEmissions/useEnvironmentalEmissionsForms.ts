import { useState } from 'react';
import type {
  CreateEnvironmentalVerificationDto,
  CreateSmartWayAssessmentDto,
  CalculateTripCarbonFootprintDto,
  CreateEnvironmentalInsuranceOffsetDto,
} from '../../types/modular-engine';

export const useEnvironmentalEmissionsForms = () => {
  const [showCreateVerifModal, setShowCreateVerifModal] = useState<boolean>(false);
  const [showCreateSmartWayModal, setShowCreateSmartWayModal] = useState<boolean>(false);
  const [showCarbonModal, setShowCarbonModal] = useState<boolean>(false);
  const [showOffsetModal, setShowOffsetModal] = useState<boolean>(false);

  const [verifForm, setVerifForm] = useState<CreateEnvironmentalVerificationDto>({
    vehicleId: 0,
    economicNumber: '',
    verificationCertificateFolio: '',
    verificationPeriod: '',
    hologramType: 'DobleCero_00',
    verificationCenterName: '',
    locationState: '',
    locationMunicipality: '',
    testDateUtc: new Date().toISOString().substring(0, 10),
    smokeAbsorptionCoefficientK: 0.45,
    smokeOpacityPercentage: 0,
    dynamometerHydrocarbonsPpm: 25.0,
    dynamometerCarbonMonoxidePercent: 0,
    dynamometerNitrogenOxidesPpm: 180.0,
    odometerKm: 0,
    costAmount: 0,
    approvedByTechnician: '',
    technicalNotes: '',
    vehicleModelYear: 2024,
  });

  const [smartWayForm, setSmartWayForm] = useState<CreateSmartWayAssessmentDto>({
    assessmentYear: 2026,
    programType: 'DualCertified',
    vehicleId: 0,
    economicNumber: '',
    annualDistanceKm: 0,
    annualDieselConsumedLiters: 0,
    annualFreightTonKilometers: 0,
    hasSpeedGovernor: true,
    hasCabAeroRoofFairing: true,
    hasTrailerSideSkirts: true,
    hasLowRollingResistanceTires: true,
    hasAuxiliaryPowerUnitOrIdleReduction: true,
    hasTelematicsEcoDriving: true,
    assessmentNotes: '',
  });

  const [carbonForm, setCarbonForm] = useState<CalculateTripCarbonFootprintDto>({
    tripFolio: '',
    vehicleId: 0,
    economicNumber: '',
    originLocation: '',
    destinationLocation: '',
    distanceKm: 0,
    cargoWeightTons: 0,
    dieselConsumedLiters: 0,
    baselineEfficiencyKmPerLiter: 0,
  });

  const [offsetForm, setOffsetForm] = useState<CreateEnvironmentalInsuranceOffsetDto>({
    insuranceCarrierName: '',
    policyNumber: '',
    coverageType: 'ResponsabilidadAmbientalSCT',
    insuredAmount: 0,
    deductibleAmount: 0,
    validFromUtc: new Date().toISOString().substring(0, 10),
    validToUtc: new Date(Date.now() + 365 * 24 * 3600 * 1000).toISOString().substring(0, 10),
    carbonCreditsPurchasedTons: 0,
    carbonOffsetProjectName: '',
    carbonOffsetCertificateUrl: '',
    annualPremiumAmount: 0,
  });

  return {
    showCreateVerifModal,
    setShowCreateVerifModal,
    showCreateSmartWayModal,
    setShowCreateSmartWayModal,
    showCarbonModal,
    setShowCarbonModal,
    showOffsetModal,
    setShowOffsetModal,
    verifForm,
    setVerifForm,
    smartWayForm,
    setSmartWayForm,
    carbonForm,
    setCarbonForm,
    offsetForm,
    setOffsetForm,
  };
};
