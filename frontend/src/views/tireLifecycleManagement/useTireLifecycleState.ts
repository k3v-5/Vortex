import { useState } from 'react';
import {
  TireLifecycleDashboardSummaryDto,
  TireTechnicalSpecificationDto,
  TireAxleSchemePositionDto,
  TireModelDesignDto,
  TireDamageDiagnosisDto,
  TireRoadsideEmergencyServiceDto,
  TireRetreadBatchItemDto,
  CreateTireSpecificationDto,
  MountTireRequestDto,
  DismountTireRequestDto,
  CreateTireDamageDiagnosisDto,
  CreateRoadsideEmergencyServiceDto,
  CreateRetreadBatchItemDto,
} from '../../types/modular-engine';

export function useTireLifecycleState() {
  const [activeTab, setActiveTab] = useState<'especificaciones' | 'posiciones' | 'danios' | 'talachas' | 'renovado'>('especificaciones');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [dashboard, setDashboard] = useState<TireLifecycleDashboardSummaryDto | null>(null);
  const [specifications, setSpecifications] = useState<TireTechnicalSpecificationDto[]>([]);
  const [axlePositions, setAxlePositions] = useState<TireAxleSchemePositionDto[]>([]);
  const [modelDesigns, setModelDesigns] = useState<TireModelDesignDto[]>([]);
  const [damageDiagnoses, setDamageDiagnoses] = useState<TireDamageDiagnosisDto[]>([]);
  const [roadsideServices, setRoadsideServices] = useState<TireRoadsideEmergencyServiceDto[]>([]);
  const [retreadBatches, setRetreadBatches] = useState<TireRetreadBatchItemDto[]>([]);

  const [conditionFilter, setConditionFilter] = useState<string>('');
  const [mountedFilter, setMountedFilter] = useState<string>('');
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [showSpecModal, setShowSpecModal] = useState<boolean>(false);
  const [showMountModal, setShowMountModal] = useState<boolean>(false);
  const [showDismountModal, setShowDismountModal] = useState<boolean>(false);
  const [showDamageModal, setShowDamageModal] = useState<boolean>(false);
  const [showRoadsideModal, setShowRoadsideModal] = useState<boolean>(false);
  const [showRetreadModal, setShowRetreadModal] = useState<boolean>(false);

  const [selectedTire, setSelectedTire] = useState<TireTechnicalSpecificationDto | null>(null);

  const [specForm, setSpecForm] = useState<CreateTireSpecificationDto>({
    tireCode: '',
    serialNumber: '',
    dotCode: '',
    modelDesignId: 0,
    brand: '',
    model: '',
    size: '',
    rimType: '',
    purchaseCost: 0,
    conditionStatus: '',
    initialTreadDepthMm: 0,
  });

  const [mountForm, setMountForm] = useState<MountTireRequestDto>({
    tireCode: '',
    unitPlate: '',
    positionCode: '',
    mountingOdometer: 0,
    mountingTreadDepthMm: 16.0,
    currentPressurePsi: 0,
    technicianUsername: '',
    isCtpatCleared: true,
  });

  const [dismountForm, setDismountForm] = useState<DismountTireRequestDto>({
    tireCode: '',
    dismountOdometer: 0,
    currentTreadDepthMm: 5.5,
    reason: '',
    destinationStatus: '',
    technicianUsername: '',
  });

  const [damageForm, setDamageForm] = useState<CreateTireDamageDiagnosisDto>({
    tireCode: '',
    unitPlate: '',
    positionCode: '',
    affectedZone: '',
    damageType: '',
    rootCause: '',
    treadDepthAtDiagnosisMm: 8.0,
    odometerAtDiagnosis: 0,
    technicalVerdict: '',
    residualCasqueValue: 0,
    technicianUsername: '',
    destructionCertificateFolio: '',
  });

  const [roadsideForm, setRoadsideForm] = useState<CreateRoadsideEmergencyServiceDto>({
    tireCode: '',
    unitPlate: '',
    positionCode: '',
    routeLocation: '',
    repairType: '',
    serviceProviderName: '',
    providerInvoiceOrTicket: '',
    serviceCost: 0,
    odometerAtService: 0,
    pressureBeforePsi: 0,
    pressureAfterPsi: 0,
    driverLicenseNumber: '',
    authorizedByUsername: '',
  });

  const [retreadForm, setRetreadForm] = useState<CreateRetreadBatchItemDto>({
    batchFolio: '',
    tireCode: '',
    dotCode: '',
    originalBrand: '',
    sizeSpecification: '',
    retreadCycleNumber: 1,
    retreadPlantName: '',
    appliedTreadPattern: '',
    appliedTreadDepthMm: 19.0,
    retreadUnitCost: 0,
    casingAcceptanceVerdict: '',
    rejectionReason: '',
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedbackMessage,
    setFeedbackMessage,
    dashboard,
    setDashboard,
    specifications,
    setSpecifications,
    axlePositions,
    setAxlePositions,
    modelDesigns,
    setModelDesigns,
    damageDiagnoses,
    setDamageDiagnoses,
    roadsideServices,
    setRoadsideServices,
    retreadBatches,
    setRetreadBatches,
    conditionFilter,
    setConditionFilter,
    mountedFilter,
    setMountedFilter,
    searchTerm,
    setSearchTerm,
    showSpecModal,
    setShowSpecModal,
    showMountModal,
    setShowMountModal,
    showDismountModal,
    setShowDismountModal,
    showDamageModal,
    setShowDamageModal,
    showRoadsideModal,
    setShowRoadsideModal,
    showRetreadModal,
    setShowRetreadModal,
    selectedTire,
    setSelectedTire,
    specForm,
    setSpecForm,
    mountForm,
    setMountForm,
    dismountForm,
    setDismountForm,
    damageForm,
    setDamageForm,
    roadsideForm,
    setRoadsideForm,
    retreadForm,
    setRetreadForm,
  };
}
