import { useState } from 'react';
import type {
  FleetWarrantiesAndDealersKpiDto,
  FleetOemWarrantyPolicyDto,
  CreateWarrantyPolicyRequest,
  FleetWarrantyClaimDto,
  CreateWarrantyClaimRequest,
  SettleWarrantyClaimRequest,
  AuthorizedDealerAgencyDto,
  CreateDealerAgencyRequest,
  DealerServiceAgreementDto,
  CreateServiceAgreementRequest,
  RecoveredWorkshopPartDto,
  CreateRecoveredPartRequest,
  InspectRecoveredPartRequest,
  VehicleVinWarrantyAssignmentDto,
  CreateVinAssignmentRequest,
} from '../../types/modular-engine';

export type FleetWarrantyTab =
  | 'polizas_garantia'
  | 'reclamos_garantia'
  | 'red_distribuidores'
  | 'acuerdos_sla'
  | 'piezas_recuperadas'
  | 'cobertura_vins';

export const initialPolicyForm: CreateWarrantyPolicyRequest = {
  companyId: 0,
  policyFolio: '',
  oemManufacturer: '',
  equipmentType: '',
  coverageName: '',
  startDateUtc: new Date().toISOString().split('T')[0],
  expirationDateUtc: new Date(Date.now() + 365 * 24 * 3600 * 1000).toISOString().split('T')[0],
  maxKilometers: 0,
  maxEngineHours: 0,
  laborCoveragePercent: 0,
  partsCoveragePercent: 0,
  deductibleUsd: 0,
  deductibleMxn: 0,
  remarks: '',
};

export const initialClaimForm: CreateWarrantyClaimRequest = {
  companyId: 0,
  claimFolio: '',
  policyId: 0,
  vehicleVin: '',
  unitNumber: '',
  odometerKm: 0,
  engineHours: 0,
  dealerAgencyId: undefined,
  serviceOrderId: undefined,
  failureDateUtc: new Date().toISOString().split('T')[0],
  technicalDiagnosis: '',
  claimedPartsAmountMxn: 0,
  claimedLaborAmountMxn: 0,
  coreReturnTrackingNumber: '',
};

export const initialSettleForm: SettleWarrantyClaimRequest = {
  id: 0,
  companyId: 0,
  approvedAmountMxn: 0,
  status: 'APPROVED_CREDITED',
  approvalRejectionNotes: '',
};

export const initialDealerForm: CreateDealerAgencyRequest = {
  companyId: 0,
  dealerCode: '',
  legalBusinessName: '',
  tradeName: '',
  brandOem: '',
  stateProvince: '',
  city: '',
  fullAddress: '',
  emergencyPhone247: '',
  warrantyEmail: '',
  serviceManagerName: '',
  creditDays: 0,
  creditLimitMxn: 0,
};

export const initialAgreementForm: CreateServiceAgreementRequest = {
  companyId: 0,
  agreementFolio: '',
  dealerAgencyId: 0,
  brandOem: '',
  agreedLaborHourlyRateMxn: 0,
  originalPartsDiscountPercent: 0,
  roadsideAssistanceSlaHours: 0,
  towingDiscountPercent: 0,
  creditDays: 0,
  effectiveStartDateUtc: new Date().toISOString().split('T')[0],
  effectiveEndDateUtc: new Date(Date.now() + 365 * 24 * 3600 * 1000).toISOString().split('T')[0],
  termsConditionsNotes: '',
};

export const initialRecoveredPartForm: CreateRecoveredPartRequest = {
  companyId: 0,
  recoveryFolio: '',
  sourceServiceOrderId: undefined,
  sourceUnitNumber: '',
  partNumber: '',
  partDescription: '',
  brandManufacturer: '',
  componentCategory: '',
  physicalCondition: '',
  recoveryCostMxn: 0,
  estimatedRefurbishedValueMxn: 0,
  warehouseBinLocation: '',
};

export const initialInspectForm: InspectRecoveredPartRequest = {
  id: 0,
  companyId: 0,
  physicalCondition: '',
  qualityInspectorNotes: '',
  finalRefurbishedValueMxn: 0,
  warehouseBinLocation: '',
};

export const initialVinForm: CreateVinAssignmentRequest = {
  companyId: 0,
  vehicleVin: '',
  unitNumber: '',
  unitType: '',
  brandModel: '',
  deliveryDateUtc: new Date().toISOString().split('T')[0],
  warrantyStartDateUtc: new Date().toISOString().split('T')[0],
  warrantyEndDateUtc: new Date(Date.now() + 730 * 24 * 3600 * 1000).toISOString().split('T')[0],
  initialWarrantyKm: 0,
  extendedWarrantyCovered: false,
};

export const useFleetWarrantyState = () => {
  const [activeTab, setActiveTab] = useState<FleetWarrantyTab>('polizas_garantia');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<FleetWarrantiesAndDealersKpiDto | null>(null);

  const [policies, setPolicies] = useState<FleetOemWarrantyPolicyDto[]>([]);
  const [policyFilter, setPolicyFilter] = useState<string>('');
  const [showPolicyModal, setShowPolicyModal] = useState<boolean>(false);
  const [policyForm, setPolicyForm] = useState<CreateWarrantyPolicyRequest>(initialPolicyForm);

  const [claims, setClaims] = useState<FleetWarrantyClaimDto[]>([]);
  const [claimFilter, setClaimFilter] = useState<string>('');
  const [showClaimModal, setShowClaimModal] = useState<boolean>(false);
  const [claimForm, setClaimForm] = useState<CreateWarrantyClaimRequest>(initialClaimForm);

  const [showSettleModal, setShowSettleModal] = useState<boolean>(false);
  const [selectedClaimForSettle, setSelectedClaimForSettle] = useState<FleetWarrantyClaimDto | null>(null);
  const [settleForm, setSettleForm] = useState<SettleWarrantyClaimRequest>(initialSettleForm);

  const [dealers, setDealers] = useState<AuthorizedDealerAgencyDto[]>([]);
  const [dealerFilter, setDealerFilter] = useState<string>('');
  const [showDealerModal, setShowDealerModal] = useState<boolean>(false);
  const [dealerForm, setDealerForm] = useState<CreateDealerAgencyRequest>(initialDealerForm);

  const [agreements, setAgreements] = useState<DealerServiceAgreementDto[]>([]);
  const [agreementFilter, setAgreementFilter] = useState<string>('');
  const [showAgreementModal, setShowAgreementModal] = useState<boolean>(false);
  const [agreementForm, setAgreementForm] = useState<CreateServiceAgreementRequest>(initialAgreementForm);

  const [recoveredParts, setRecoveredParts] = useState<RecoveredWorkshopPartDto[]>([]);
  const [recoveredPartFilter, setRecoveredPartFilter] = useState<string>('');
  const [showRecoveredPartModal, setShowRecoveredPartModal] = useState<boolean>(false);
  const [recoveredPartForm, setRecoveredPartForm] = useState<CreateRecoveredPartRequest>(initialRecoveredPartForm);

  const [showInspectModal, setShowInspectModal] = useState<boolean>(false);
  const [selectedPartForInspect, setSelectedPartForInspect] = useState<RecoveredWorkshopPartDto | null>(null);
  const [inspectForm, setInspectForm] = useState<InspectRecoveredPartRequest>(initialInspectForm);

  const [vinAssignments, setVinAssignments] = useState<VehicleVinWarrantyAssignmentDto[]>([]);
  const [vinFilter, setVinFilter] = useState<string>('');
  const [showVinModal, setShowVinModal] = useState<boolean>(false);
  const [vinForm, setVinForm] = useState<CreateVinAssignmentRequest>(initialVinForm);

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    kpis,
    setKpis,
    policies,
    setPolicies,
    policyFilter,
    setPolicyFilter,
    showPolicyModal,
    setShowPolicyModal,
    policyForm,
    setPolicyForm,
    claims,
    setClaims,
    claimFilter,
    setClaimFilter,
    showClaimModal,
    setShowClaimModal,
    claimForm,
    setClaimForm,
    showSettleModal,
    setShowSettleModal,
    selectedClaimForSettle,
    setSelectedClaimForSettle,
    settleForm,
    setSettleForm,
    dealers,
    setDealers,
    dealerFilter,
    setDealerFilter,
    showDealerModal,
    setShowDealerModal,
    dealerForm,
    setDealerForm,
    agreements,
    setAgreements,
    agreementFilter,
    setAgreementFilter,
    showAgreementModal,
    setShowAgreementModal,
    agreementForm,
    setAgreementForm,
    recoveredParts,
    setRecoveredParts,
    recoveredPartFilter,
    setRecoveredPartFilter,
    showRecoveredPartModal,
    setShowRecoveredPartModal,
    recoveredPartForm,
    setRecoveredPartForm,
    showInspectModal,
    setShowInspectModal,
    selectedPartForInspect,
    setSelectedPartForInspect,
    inspectForm,
    setInspectForm,
    vinAssignments,
    setVinAssignments,
    vinFilter,
    setVinFilter,
    showVinModal,
    setShowVinModal,
    vinForm,
    setVinForm,
  };
};

export type FleetWarrantyState = ReturnType<typeof useFleetWarrantyState>;
