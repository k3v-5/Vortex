import { useState, useId } from 'react';
import {
  YardTireResponseDto,
  CreateYardTireDto,
  YardTireMountingResponseDto,
  MountYardTireDto,
  DismountYardTireDto,
  YardTireInspectionResponseDto,
  RecordMillimeterInspectionDto,
  YardTireRotationResponseDto,
  ExecuteYardTireRotationDto,
  YardTireRetreadResponseDto,
  CreateRetreadShipmentDto,
  ReceiveRetreadOrderDto,
  YardTireScrapResponseDto,
  RecordScrapDisposalDto,
  YardTireDashboardSummaryDto,
} from '../../types/modular-engine';

export function useYardTireState(initialCompanyId: number) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [activeTab, setActiveTab] = useState<'inventory' | 'mountings' | 'inspections' | 'rotations' | 'pending' | 'retreadScrap'>('inventory');
  const [loading, setLoading] = useState<boolean>(true);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [summary, setSummary] = useState<YardTireDashboardSummaryDto | null>(null);
  const [tires, setTires] = useState<YardTireResponseDto[]>([]);
  const [mountings, setMountings] = useState<YardTireMountingResponseDto[]>([]);
  const [inspections, setInspections] = useState<YardTireInspectionResponseDto[]>([]);
  const [pendingTires, setPendingTires] = useState<YardTireInspectionResponseDto[]>([]);
  const [rotations, setRotations] = useState<YardTireRotationResponseDto[]>([]);
  const [retreadOrders, setRetreadOrders] = useState<YardTireRetreadResponseDto[]>([]);
  const [scraps, setScraps] = useState<YardTireScrapResponseDto[]>([]);
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [showCreateTireModal, setShowCreateTireModal] = useState<boolean>(false);
  const [showMountModal, setShowMountModal] = useState<boolean>(false);
  const [showDismountModal, setShowDismountModal] = useState<boolean>(false);
  const [selectedMounting, setSelectedMounting] = useState<YardTireMountingResponseDto | null>(null);
  const [showInspectionModal, setShowInspectionModal] = useState<boolean>(false);
  const [showRotationModal, setShowRotationModal] = useState<boolean>(false);
  const [showRetreadShipModal, setShowRetreadShipModal] = useState<boolean>(false);
  const [showRetreadRecModal, setShowRetreadRecModal] = useState<boolean>(false);
  const [selectedRetreadOrder, setSelectedRetreadOrder] = useState<YardTireRetreadResponseDto | null>(null);
  const [showScrapModal, setShowScrapModal] = useState<boolean>(false);

  const [tireForm, setTireForm] = useState<CreateYardTireDto>({
    companyId: initialCompanyId,
    tireCode: '',
    dotSerialNumber: '',
    brand: '',
    model: '',
    sizeSpecification: '',
    tireCondition: '',
    yardLocationCode: '',
    currentRackPosition: '',
    treadDepthMm: 0,
    pressurePsi: 0,
    purchaseCost: 0,
    attachedTpmsSensorCode: '',
    notes: '',
  });

  const [mountForm, setMountForm] = useState<MountYardTireDto>({
    companyId: initialCompanyId,
    tireInventoryId: 0,
    unitId: 0,
    unitEconomicNumber: '',
    axleNumber: 1,
    positionCode: '',
    axleType: 'DIRECCION',
    mountingOdometerKm: 0,
    mountingTreadDepthMm: 0,
    technicianName: '',
    calibratedTorqueFootPounds: 0,
    torqueWrenchSerial: '',
    notes: '',
  });

  const [dismountForm, setDismountForm] = useState<DismountYardTireDto>({
    mountingId: 0,
    dismountOdometerKm: 0,
    dismountTreadDepthMm: 0,
    dismountReason: '',
    dismountTechnicianName: '',
    targetDestination: '',
    notes: '',
  });

  const [inspForm, setInspForm] = useState<RecordMillimeterInspectionDto>({
    companyId: initialCompanyId,
    tireInventoryId: 0,
    unitEconomicNumber: '',
    positionCode: '',
    axleType: 'DIRECCION',
    odometerKm: 0,
    inspectorTechnicianName: '',
    inspectionYardCode: '',
    outerShoulderDepthMm: 19.5,
    centerTreadDepthMm: 20.0,
    innerShoulderDepthMm: 19.2,
    tpmsMeasuredPressurePsi: 0,
    temperatureCelsius: 28.0,
    irregularWearType: 'NINGUNO',
    actionTaken: 'CONTINUAR',
    notes: '',
  });

  const [rotForm, setRotForm] = useState<ExecuteYardTireRotationDto>({
    companyId: initialCompanyId,
    unitEconomicNumber: '',
    odometerKm: 0,
    rotationTechnicianName: '',
    yardLocationCode: '',
    rotationPattern: 'CRUZADA_X',
    requiresWheelBalancing: true,
    wheelBalancingCompleted: true,
    appliedTorqueFootPounds: 475.0,
    torqueWrenchSerial: '',
    movements: [
      { tireCode: 'LL-PATIO-101', fromPositionCode: 'E2-TRAC-EXT-IZQ', toPositionCode: 'E3-TRAC-EXT-DER', treadDepthBeforeMm: 16.5, pressureBeforePsi: 105.0 },
      { tireCode: 'LL-PATIO-102', fromPositionCode: 'E3-TRAC-EXT-DER', toPositionCode: 'E2-TRAC-EXT-IZQ', treadDepthBeforeMm: 16.8, pressureBeforePsi: 105.0 }
    ],
    notes: '',
  });

  const [shipForm, setShipForm] = useState<CreateRetreadShipmentDto>({
    companyId: initialCompanyId,
    tireInventoryId: 0,
    retreadPlantName: '',
    shipmentGuideNumber: '',
    preRetreadCasingInspectionApproved: true,
    approvedRetreadTreadPattern: '',
    retreadCycleIndex: 'R1',
    notes: '',
  });

  const [recForm, setRecForm] = useState<ReceiveRetreadOrderDto>({
    orderId: 0,
    receptionQualityInspector: '',
    postRetreadTreadDepthMm: 20.0,
    retreadCost: 0,
    warrantyPeriodMonths: 12,
    isApproved: true,
    rejectionReason: '',
    notes: '',
  });

  const [scrapForm, setScrapForm] = useState<RecordScrapDisposalDto>({
    companyId: initialCompanyId,
    tireInventoryId: 0,
    certifiedTechnicianName: '',
    authorizingManagerName: '',
    damageClassification: '',
    finalOdometerKm: 0,
    accumulatedTotalKm: 0,
    finalTreadDepthMm: 2.2,
    ecologicalDisposalCertificateNumber: '',
    scrapRecyclingFacilityName: '',
    salvageRecoveryAmount: 0,
    rootCauseDiagnosis: '',
    notes: '',
  });

  // Unique IDs for accessibility
  const ids = {
    modalTireCodeId: useId(),
    modalTireDotId: useId(),
    modalTireBrandId: useId(),
    modalTireModelId: useId(),
    modalTireSizeId: useId(),
    modalTireConditionId: useId(),
    modalTireYardId: useId(),
    modalTireRackId: useId(),
    modalTireTreadId: useId(),
    modalTirePressureId: useId(),
    modalTireCostId: useId(),
    modalTireSensorId: useId(),
    modalMountTireId: useId(),
    modalMountUnitId: useId(),
    modalMountAxleId: useId(),
    modalMountPosId: useId(),
    modalMountAxleTypeId: useId(),
    modalMountOdoId: useId(),
    modalMountTreadId: useId(),
    modalMountTechId: useId(),
    modalMountTorqueId: useId(),
    modalMountWrenchId: useId(),
    modalDismountOdoId: useId(),
    modalDismountTreadId: useId(),
    modalDismountReasonId: useId(),
    modalDismountTechId: useId(),
    modalDismountDestId: useId(),
    modalInspTireId: useId(),
    modalInspUnitId: useId(),
    modalInspPosId: useId(),
    modalInspAxleTypeId: useId(),
    modalInspOdoId: useId(),
    modalInspTechId: useId(),
    modalInspOuterId: useId(),
    modalInspCenterId: useId(),
    modalInspInnerId: useId(),
    modalInspPressureId: useId(),
    modalInspTempId: useId(),
    modalInspWearTypeId: useId(),
    modalInspActionId: useId(),
    modalRotUnitId: useId(),
    modalRotOdoId: useId(),
    modalRotTechId: useId(),
    modalRotPatternId: useId(),
    modalRotTorqueId: useId(),
    modalRotWrenchId: useId(),
    modalRotTireCode1: useId(),
    modalRotFromPos1: useId(),
    modalRotToPos1: useId(),
    modalShipTireId: useId(),
    modalShipPlantId: useId(),
    modalShipGuideId: useId(),
    modalShipPatternId: useId(),
    modalShipCycleId: useId(),
    modalRecInspectorId: useId(),
    modalRecTreadId: useId(),
    modalRecCostId: useId(),
    modalRecWarrantyId: useId(),
    modalRecDecisionId: useId(),
    modalScrapTireId: useId(),
    modalScrapTechId: useId(),
    modalScrapMgrId: useId(),
    modalScrapDamageId: useId(),
    modalScrapTreadId: useId(),
    modalScrapCertId: useId(),
    modalScrapFacilityId: useId(),
    modalScrapAmountId: useId(),
  };

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    summary,
    setSummary,
    tires,
    setTires,
    mountings,
    setMountings,
    inspections,
    setInspections,
    pendingTires,
    setPendingTires,
    rotations,
    setRotations,
    retreadOrders,
    setRetreadOrders,
    scraps,
    setScraps,
    searchTerm,
    setSearchTerm,
    showCreateTireModal,
    setShowCreateTireModal,
    showMountModal,
    setShowMountModal,
    showDismountModal,
    setShowDismountModal,
    selectedMounting,
    setSelectedMounting,
    showInspectionModal,
    setShowInspectionModal,
    showRotationModal,
    setShowRotationModal,
    showRetreadShipModal,
    setShowRetreadShipModal,
    showRetreadRecModal,
    setShowRetreadRecModal,
    selectedRetreadOrder,
    setSelectedRetreadOrder,
    showScrapModal,
    setShowScrapModal,
    tireForm,
    setTireForm,
    mountForm,
    setMountForm,
    dismountForm,
    setDismountForm,
    inspForm,
    setInspForm,
    rotForm,
    setRotForm,
    shipForm,
    setShipForm,
    recForm,
    setRecForm,
    scrapForm,
    setScrapForm,
    ids,
  };
}
