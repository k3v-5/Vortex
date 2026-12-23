import { useState } from 'react';
import {
  DistributionCenterDto,
  DistributionSummaryDto,
  DistributionFacilityDetailDto,
  CreateOrUpdateDistributionCenterPayload,
  ConfigureFacilityAddressPayload,
  ConfigureOperatingSchedulePayload,
  AssignClientPayload,
  ConfigureSlaAgreementPayload,
  RegisterPortalUserPayload,
  ProximityValidationRequest,
  ProximityValidationResult,
  LookupItem,
} from '../../types/modular-engine';

export const initialCenterForm: CreateOrUpdateDistributionCenterPayload = {
  code: '',
  commercialName: '',
  legalName: '',
  taxId: '',
  foreignTaxId: '',
  fiscalResidence: 'MEX',
  facilityType: 1,
  brandManufacturer: '',
  zone: 'CENTRO',
  isActive: true,
  isBorderCrossing: false,
  isSeaport: false,
  isWarehouse: true,
  requiresSatCartaPorteValidation: true,
};

export const initialAddressForm: ConfigureFacilityAddressPayload = {
  streetAndNumber: '',
  exteriorNumber: '',
  interiorNumber: '',
  neighborhood: '',
  zipCode: '',
  city: '',
  state: '',
  country: 'MEX',
  municipality: '',
  latitude: 0,
  longitude: 0,
  geofenceRadiusMeters: 0,
  validateDeliveryCoordinates: false,
  coordinateToleranceMeters: 0,
};

export const initialScheduleForm: ConfigureOperatingSchedulePayload = {
  receptionHours: '',
  contactPerson: '',
  phoneNumber: '',
  managerEmail: '',
  secondaryEmail: '',
  notificationAlertsEnabled: true,
  automaticDocDeliveryEnabled: true,
  remarks: '',
};

export const initialClientForm: AssignClientPayload = {
  clientId: 0,
  clientCode: '',
  clientName: '',
  agreementCode: '',
  groupingCode: '',
};

export const initialSlaForm: ConfigureSlaAgreementPayload = {
  agreementFolio: '',
  serviceLevelName: '',
  maxUnloadingWindowMinutes: 120,
  maxDamageClaimHours: 0,
  strictCoordinateValidation: true,
  requiresSatCartaPorteValidation: true,
};

export const initialUserForm: RegisterPortalUserPayload = {
  username: '',
  email: '',
  fullName: '',
  role: 'RECEPCIONISTA',
};

export function useDistributionNetworkState() {
  const [activeTab, setActiveTab] = useState('centers');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [summary, setSummary] = useState<DistributionSummaryDto | null>(null);
  const [centers, setCenters] = useState<DistributionCenterDto[]>([]);

  const [selectedCenterId, setSelectedCenterId] = useState<number | null>(null);
  const [centerDetail, setCenterDetail] = useState<DistributionFacilityDetailDto | null>(null);
  const [loadingDetail, setLoadingDetail] = useState(false);

  const [showCenterModal, setShowCenterModal] = useState(false);
  const [showAddressModal, setShowAddressModal] = useState(false);
  const [showScheduleModal, setShowScheduleModal] = useState(false);
  const [showClientModal, setShowClientModal] = useState(false);
  const [showSlaModal, setShowSlaModal] = useState(false);
  const [showUserModal, setShowUserModal] = useState(false);
  const [showDetailModal, setShowDetailModal] = useState(false);

  const [centerForm, setCenterForm] = useState<CreateOrUpdateDistributionCenterPayload>(initialCenterForm);
  const [addressForm, setAddressForm] = useState<ConfigureFacilityAddressPayload>(initialAddressForm);
  const [scheduleForm, setScheduleForm] = useState<ConfigureOperatingSchedulePayload>(initialScheduleForm);
  const [clientForm, setClientForm] = useState<AssignClientPayload>(initialClientForm);
  const [slaForm, setSlaForm] = useState<ConfigureSlaAgreementPayload>(initialSlaForm);
  const [userForm, setUserForm] = useState<RegisterPortalUserPayload>(initialUserForm);

  const [proximityRequest, setProximityRequest] = useState<ProximityValidationRequest>({
    distributionCenterId: 0,
    deliveryLatitude: 0,
    deliveryLongitude: 0,
  });
  const [proximityResult, setProximityResult] = useState<ProximityValidationResult | null>(null);
  const [validatingProximity, setValidatingProximity] = useState(false);

  const [selectedLookupItem, setSelectedLookupItem] = useState<LookupItem | null>(null);

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    summary,
    setSummary,
    centers,
    setCenters,
    selectedCenterId,
    setSelectedCenterId,
    centerDetail,
    setCenterDetail,
    loadingDetail,
    setLoadingDetail,
    showCenterModal,
    setShowCenterModal,
    showAddressModal,
    setShowAddressModal,
    showScheduleModal,
    setShowScheduleModal,
    showClientModal,
    setShowClientModal,
    showSlaModal,
    setShowSlaModal,
    showUserModal,
    setShowUserModal,
    showDetailModal,
    setShowDetailModal,
    centerForm,
    setCenterForm,
    addressForm,
    setAddressForm,
    scheduleForm,
    setScheduleForm,
    clientForm,
    setClientForm,
    slaForm,
    setSlaForm,
    userForm,
    setUserForm,
    proximityRequest,
    setProximityRequest,
    proximityResult,
    setProximityResult,
    validatingProximity,
    setValidatingProximity,
    selectedLookupItem,
    setSelectedLookupItem,
  };
}

export type DistributionNetworkState = ReturnType<typeof useDistributionNetworkState>;
