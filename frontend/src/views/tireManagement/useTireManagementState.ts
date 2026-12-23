import { useState } from 'react';
import {
  VehicleTireAssetDto,
  CreateVehicleTireAssetRequest,
  MountVehicleTireRequest,
  DismountVehicleTireRequest,
  VehicleTireInspectionLogDto,
  RecordVehicleTireInspectionRequest,
  VehicleTireRetreadOrderDto,
  CreateVehicleTireRetreadOrderRequest,
  ReceiveVehicleTireRetreadOrderRequest,
  VehicleTireTpmsSensorTelemetryDto,
  IngestVehicleTpmsTelemetryRequest,
  VehicleTireManagementSummaryDto,
} from '../../types/modular-engine';

export type TireTabType = 'inventory' | 'mounting' | 'inspections' | 'tpms' | 'retread';

export const useTireManagementState = () => {
  const [activeTab, setActiveTab] = useState<TireTabType>('inventory');
  const [loading, setLoading] = useState<boolean>(true);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [summary, setSummary] = useState<VehicleTireManagementSummaryDto | null>(null);
  const [tires, setTires] = useState<VehicleTireAssetDto[]>([]);
  const [inspections, setInspections] = useState<VehicleTireInspectionLogDto[]>([]);
  const [retreadOrders, setRetreadOrders] = useState<VehicleTireRetreadOrderDto[]>([]);
  const [tpmsTelemetry, setTpmsTelemetry] = useState<VehicleTireTpmsSensorTelemetryDto[]>([]);

  const [statusFilter, setStatusFilter] = useState<string>('');
  const [axleFilter, setAxleFilter] = useState<string>('');
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [showCreateTireModal, setShowCreateTireModal] = useState<boolean>(false);
  const [showDismountModal, setShowDismountModal] = useState<boolean>(false);
  const [showInspectionModal, setShowInspectionModal] = useState<boolean>(false);
  const [showCreateRetreadModal, setShowCreateRetreadModal] = useState<boolean>(false);
  const [showReceiveRetreadModal, setShowReceiveRetreadModal] = useState<boolean>(false);
  const [selectedTire, setSelectedTire] = useState<VehicleTireAssetDto | null>(null);
  const [selectedRetreadOrder, setSelectedRetreadOrder] = useState<VehicleTireRetreadOrderDto | null>(null);

  const [newTireForm, setNewTireForm] = useState<CreateVehicleTireAssetRequest>({
    tireCode: '',
    dotSerialNumber: '',
    brand: 'Michelin',
    model: '',
    sizeSpecification: '',
    recommendedAxleType: 'TRACCION',
    purchaseCost: 0,
    originalTreadDepthMm: 22.0,
    purchaseInvoiceFolio: '',
    supplierName: '',
  });

  const [mountForm, setMountForm] = useState<MountVehicleTireRequest>({
    tireAssetId: 0,
    unitId: 0,
    unitEconomicNumber: '',
    axleNumber: 0,
    positionCode: '',
    axleType: 'TRACCION',
    mountOdometerKm: 0,
    mountedByTechnician: '',
  });

  const [dismountForm, setDismountForm] = useState<DismountVehicleTireRequest>({
    dismountOdometerKm: 0,
    dismountTreadDepthMm: 8.5,
    dismountReason: '',
    dismountedByTechnician: '',
  });

  const [inspectionForm, setInspectionForm] = useState<RecordVehicleTireInspectionRequest>({
    tireAssetId: 0,
    unitId: 0,
    unitEconomicNumber: '',
    positionCode: '',
    odometerAtInspectionKm: 0,
    inspectorName: '',
    inspectionYardLocation: '',
    outerTreadDepthMm: 14.5,
    centerTreadDepthMm: 14.2,
    innerTreadDepthMm: 14.0,
    measuredPressurePsi: 0,
    wearPattern: 'UNIFORME',
    detectedDamageType: 'NINGUNO',
    notes: '',
  });

  const [retreadForm, setRetreadForm] = useState<CreateVehicleTireRetreadOrderRequest>({
    tireAssetId: 0,
    retreadSupplierId: 0,
    retreadSupplierName: '',
    treadPatternName: '',
    targetTreadDepthMm: 0,
    retreadCost: 0,
    warrantyNotes: '',
  });

  const [receiveForm, setReceiveForm] = useState<ReceiveVehicleTireRetreadOrderRequest>({
    supplierCertificateFolio: '',
    actualTreadDepthMm: 0,
    isCasqueApproved: true,
    rejectionReason: '',
    scrappedCasqueCreditAmount: 0,
  });

  const [tpmsSimForm, setTpmsSimForm] = useState<IngestVehicleTpmsTelemetryRequest>({
    sensorMacAddress: '',
    unitId: 0,
    unitEconomicNumber: '',
    tireAssetId: 0,
    positionCode: '',
    currentPressurePsi: 0,
    currentTemperatureCelsius: 42.0,
    batteryPercentage: 0,
    isRapidLeakDetected: false,
  });

  return {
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
    inspections,
    setInspections,
    retreadOrders,
    setRetreadOrders,
    tpmsTelemetry,
    setTpmsTelemetry,
    statusFilter,
    setStatusFilter,
    axleFilter,
    setAxleFilter,
    searchTerm,
    setSearchTerm,
    showCreateTireModal,
    setShowCreateTireModal,
    showDismountModal,
    setShowDismountModal,
    showInspectionModal,
    setShowInspectionModal,
    showCreateRetreadModal,
    setShowCreateRetreadModal,
    showReceiveRetreadModal,
    setShowReceiveRetreadModal,
    selectedTire,
    setSelectedTire,
    selectedRetreadOrder,
    setSelectedRetreadOrder,
    newTireForm,
    setNewTireForm,
    mountForm,
    setMountForm,
    dismountForm,
    setDismountForm,
    inspectionForm,
    setInspectionForm,
    retreadForm,
    setRetreadForm,
    receiveForm,
    setReceiveForm,
    tpmsSimForm,
    setTpmsSimForm,
  };
};

export type TireManagementState = ReturnType<typeof useTireManagementState>;
