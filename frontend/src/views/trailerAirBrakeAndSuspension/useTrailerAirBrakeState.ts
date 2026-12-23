import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  TrailerAirBrakeKpisSummaryDto,
  TrailerBrakeOrderDto,
  AirBrakeInspectionDto,
  PneumaticValveConfigDto,
  SuspensionCalibrationDto,
  TrailerNom068CertificationDto,
  CreateTrailerBrakeOrderRequest,
  CreateAirBrakeInspectionRequest,
  CreateSuspensionCalibrationRequest,
  CreatePneumaticValveConfigRequest,
  CreateNom068CertificationRequest,
} from '../../types/modular-engine';

export function useTrailerAirBrakeState(initialCompanyId: number = getActiveCompanyId()) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [activeTab, setActiveTab] = useState<'orders' | 'brakes' | 'suspensions' | 'valves' | 'certifications'>('orders');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedback, setFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [kpis, setKpis] = useState<TrailerAirBrakeKpisSummaryDto | null>(null);
  const [orders, setOrders] = useState<TrailerBrakeOrderDto[]>([]);
  const [inspections, setInspections] = useState<AirBrakeInspectionDto[]>([]);
  const [suspensions, setSuspensions] = useState<SuspensionCalibrationDto[]>([]);
  const [valves, setValves] = useState<PneumaticValveConfigDto[]>([]);
  const [certifications, setCertifications] = useState<TrailerNom068CertificationDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [showOrderModal, setShowOrderModal] = useState<boolean>(false);
  const [showInspectionModal, setShowInspectionModal] = useState<boolean>(false);
  const [showSuspensionModal, setShowSuspensionModal] = useState<boolean>(false);
  const [showValveModal, setShowValveModal] = useState<boolean>(false);
  const [showCertModal, setShowCertModal] = useState<boolean>(false);

  const [orderForm, setOrderForm] = useState<CreateTrailerBrakeOrderRequest>({
    companyId: selectedCompanyId,
    trailerNumber: '',
    trailerType: 'CajaSeca53',
    subtype: 'Semirremolque',
    maintenanceType: 'Preventivo',
    priority: 'MEDIA',
    workshopName: '',
    mechanicName: '',
    odometerKm: 0,
    scheduledDate: new Date().toISOString().substring(0, 10),
    observations: '',
  });

  const [inspectionForm, setInspectionForm] = useState<CreateAirBrakeInspectionRequest>({
    companyId: selectedCompanyId,
    trailerNumber: '',
    inspectorName: '',
    brakeChamberType: '',
    strokeMeasurementMmAxle1: 42.0,
    strokeMeasurementMmAxle2: 44.0,
    strokeMeasurementMmAxle3: undefined,
    liningThicknessMmAxle1: 10.0,
    liningThicknessMmAxle2: 9.5,
    drumDiameterMmAxle1: 419.1,
    drumDiameterMmAxle2: 419.1,
    airPressureLeakPsiPerMin: 0,
    recommendations: '',
  });

  const [suspensionForm, setSuspensionForm] = useState<CreateSuspensionCalibrationRequest>({
    companyId: selectedCompanyId,
    trailerNumber: '',
    suspensionType: '',
    rideHeightTargetMm: 0,
    rideHeightActualMm: 0,
    airBagCondition: 'BUENA',
    shockAbsorberStatus: 'OPERATIVO',
    axleAlignmentDeviationDegrees: 0.1,
    calibratedBy: '',
  });

  const [valveForm, setValveForm] = useState<CreatePneumaticValveConfigRequest>({
    companyId: selectedCompanyId,
    valveCode: '',
    valveType: 'ValvulaRelayRG2',
    manufacturer: 'Bendix',
    partNumber: '',
    operatingPressurePsi: 0,
    relayCrackPressurePsi: 0,
    notes: '',
  });

  const [certForm, setCertForm] = useState<CreateNom068CertificationRequest>({
    companyId: selectedCompanyId,
    trailerNumber: '',
    trailerVin: '',
    plates: '',
    authorizedInspectionUnit: '',
    technicianLicense: '',
    stickerNumber: '',
    brakesScore: 0,
    suspensionScore: 0,
    tiresScore: 0,
    lightsAndElectricalScore: 0,
    observations: '',
  });

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    setOrderForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setInspectionForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setSuspensionForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setValveForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setCertForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedback,
    setFeedback,
    kpis,
    setKpis,
    orders,
    setOrders,
    inspections,
    setInspections,
    suspensions,
    setSuspensions,
    valves,
    setValves,
    certifications,
    setCertifications,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showOrderModal,
    setShowOrderModal,
    showInspectionModal,
    setShowInspectionModal,
    showSuspensionModal,
    setShowSuspensionModal,
    showValveModal,
    setShowValveModal,
    showCertModal,
    setShowCertModal,
    orderForm,
    setOrderForm,
    inspectionForm,
    setInspectionForm,
    suspensionForm,
    setSuspensionForm,
    valveForm,
    setValveForm,
    certForm,
    setCertForm,
  };
}
