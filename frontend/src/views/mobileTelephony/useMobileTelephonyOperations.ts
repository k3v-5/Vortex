import { useState, useEffect } from 'react';
import { api } from '../../api/client';
import type {
  MobileTelephonyDeviceDto,
  CreateMobileTelephonyDeviceDto,
  MobileTelephonySimChipDto,
  CreateMobileTelephonySimChipDto,
  CreateMobileTelephonyDataPlanDto,
  MobileTelephonyAssignmentDto,
  CreateMobileTelephonyAssignmentDto,
  ProcessAssignmentReturnDto,
  ReportLossOrDamageDto,
  CreateMobileTelephonyCorporateAccountDto,
  CreateMobileTelephonyAccessoryDto,
} from '../../types/modular-engine';

interface UseMobileTelephonyOperationsProps {
  companyId: number;
  devices: MobileTelephonyDeviceDto[];
  chips: MobileTelephonySimChipDto[];
  loadData: () => Promise<void>;
  setError: (err: string | null) => void;
  setSuccessMessage: (msg: string | null) => void;
}

export function useMobileTelephonyOperations({
  companyId,
  devices,
  chips,
  loadData,
  setError,
  setSuccessMessage,
}: UseMobileTelephonyOperationsProps) {
  const [showCreateDeviceModal, setShowCreateDeviceModal] = useState<boolean>(false);
  const [deviceForm, setDeviceForm] = useState<CreateMobileTelephonyDeviceDto>({
    brand: 'Samsung',
    model: '',
    imei: '',
    serialNumber: '',
    internalStorage: '',
    hasSdSlot: true,
    commercialValue: 0,
    purchaseDateUtc: new Date().toISOString(),
    supplier: '',
    deviceType: 'SMARTPHONE',
    operatingSystem: '',
    batteryHealthPercentage: 0,
    macAddressWifi: '',
    mdmEnrolled: true,
    notes: '',
  });

  const [showCreateChipModal, setShowCreateChipModal] = useState<boolean>(false);
  const [chipForm, setChipForm] = useState<CreateMobileTelephonySimChipDto>({
    simCardIccid: '',
    phoneNumber: '',
    carrierCompany: 'TELCEL',
    billingCutoffDay: 0,
    purchaseDateUtc: new Date().toISOString(),
    roamingEnabled: false,
    corporateAccountNumber: '',
    notes: '',
  });

  const [showCreateAssignmentModal, setShowCreateAssignmentModal] = useState<boolean>(false);
  const [showReturnModal, setShowReturnModal] = useState<boolean>(false);
  const [showLossDamageModal, setShowLossDamageModal] = useState<boolean>(false);
  const [selectedAssignment, setSelectedAssignment] = useState<MobileTelephonyAssignmentDto | null>(null);

  const [assignmentForm, setAssignmentForm] = useState<CreateMobileTelephonyAssignmentDto>({
    deviceId: 0,
    simChipId: 0,
    employeeId: 0,
    employeeFullName: '',
    utilityVehicleId: 0,
    utilityVehicleEconomicNumber: '',
    assignedToThirdParty: false,
    digitalBailmentToken: `TK-${Date.now()}`,
    notes: '',
  });

  useEffect(() => {
    const availableDevice = devices.find(d => d.status === 'DISPONIBLE');
    const availableChip = chips.find(c => c.status === 'DISPONIBLE');
    if (availableDevice) {
      setAssignmentForm(prev => ({ ...prev, deviceId: availableDevice.id }));
    }
    if (availableChip) {
      setAssignmentForm(prev => ({ ...prev, simChipId: availableChip.id }));
    }
  }, [devices, chips]);

  const [returnForm, setReturnForm] = useState<ProcessAssignmentReturnDto>({
    returnCondition: 'BUENO_FUNCIONAL',
    notes: '',
  });

  const [lossDamageForm, setLossDamageForm] = useState<ReportLossOrDamageDto>({
    status: 'EXTRAVIADO_ROBADO',
    hasPoliceReport: false,
    isNegligentDamage: false,
    employeeMonthlySalary: 0,
    deductionReason: '',
    notes: '',
  });

  const [showCreatePlanModal, setShowCreatePlanModal] = useState<boolean>(false);
  const [showCreateAccountModal, setShowCreateAccountModal] = useState<boolean>(false);

  const [planForm, setPlanForm] = useState<CreateMobileTelephonyDataPlanDto>({
    planName: '',
    includedMinutesAllCarriers: '5000',
    includedMinutesVpn: 'Ilimitado',
    includedSms: '1000',
    includedDataGigabytes: '',
    monthlyRentPrice: 599.0,
    isUnlimitedSocialMedia: true,
    speedThrottleAfterCapKbps: 512,
    notes: '',
  });

  const [accountForm, setAccountForm] = useState<CreateMobileTelephonyCorporateAccountDto>({
    accountNumber: '',
    accountDescription: '',
    isParentAccount: true,
    carrierName: '',
    creditLimitAmount: 0,
    notes: '',
  });

  const [showCreateAccessoryModal, setShowCreateAccessoryModal] = useState<boolean>(false);
  const [accessoryForm, setAccessoryForm] = useState<CreateMobileTelephonyAccessoryDto>({
    accessoryType: '',
    brand: 'Anker',
    serialNumber: '',
    conditionState: '',
    description: '',
    commercialValue: 0,
    supplier: '',
    purchaseDateUtc: new Date().toISOString(),
    notes: '',
  });

  const simulatedDeduction = () => {
    if (!selectedAssignment) return 0;
    const dev = devices.find(d => d.id === selectedAssignment.deviceId);
    const val = dev?.commercialValue || 5000;
    if (lossDamageForm.hasPoliceReport) {
      return 0;
    }
    if (lossDamageForm.isNegligentDamage) {
      return Math.min(val * 0.5, lossDamageForm.employeeMonthlySalary || 0);
    }
    return Math.min(val * 0.3, (lossDamageForm.employeeMonthlySalary || 0) * 0.5);
  };

  const handleCreateDevice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.createMobileTelephonyDevice(deviceForm, companyId);
      setSuccessMessage('Dispositivo móvil registrado exitosamente.');
      setShowCreateDeviceModal(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar dispositivo');
    }
  };

  const handleCreateChip = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.createMobileTelephonyChip(chipForm, companyId);
      setSuccessMessage('Chip SIM registrado exitosamente.');
      setShowCreateChipModal(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar chip SIM');
    }
  };

  const handleCreateAssignment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      if (!assignmentForm.deviceId) {
        setError('Debe seleccionar un dispositivo móvil disponible');
        return;
      }
      await api.createMobileTelephonyAssignment(assignmentForm, companyId);
      setSuccessMessage('Resguardo de telefonía asignado exitosamente.');
      setShowCreateAssignmentModal(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al generar asignación de telefonía');
    }
  };

  const handleProcessReturn = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAssignment) return;
    try {
      setError(null);
      await api.processMobileTelephonyAssignmentReturn(selectedAssignment.id, returnForm, companyId);
      setSuccessMessage(`Dispositivo de la asignación ${selectedAssignment.assignmentFolio} devuelto y reintegrado a almacén.`);
      setShowReturnModal(false);
      setSelectedAssignment(null);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al procesar devolución');
    }
  };

  const handleReportLossDamage = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAssignment) return;
    try {
      setError(null);
      const res = await api.reportMobileTelephonyLossOrDamage(selectedAssignment.id, lossDamageForm, companyId);
      setSuccessMessage(`Incidencia registrada para ${selectedAssignment.assignmentFolio}. Descuento LFT aplicado: $${(res.deductionAmountPayroll ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN.`);
      setShowLossDamageModal(false);
      setSelectedAssignment(null);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al reportar daño o extravío');
    }
  };

  const handleCreatePlan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.createMobileTelephonyPlan(planForm, companyId);
      setSuccessMessage('Plan tarifario registrado exitosamente.');
      setShowCreatePlanModal(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al crear plan tarifario');
    }
  };

  const handleCreateAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.createMobileTelephonyCorporateAccount(accountForm, companyId);
      setSuccessMessage('Cuenta corporativa registrada exitosamente.');
      setShowCreateAccountModal(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al crear cuenta corporativa');
    }
  };

  const handleCreateAccessory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.createMobileTelephonyAccessory(accessoryForm, companyId);
      setSuccessMessage('Accesorio registrado exitosamente.');
      setShowCreateAccessoryModal(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar accesorio');
    }
  };

  return {
    showCreateDeviceModal,
    setShowCreateDeviceModal,
    deviceForm,
    setDeviceForm,
    handleCreateDevice,
    showCreateChipModal,
    setShowCreateChipModal,
    chipForm,
    setChipForm,
    handleCreateChip,
    showCreateAssignmentModal,
    setShowCreateAssignmentModal,
    assignmentForm,
    setAssignmentForm,
    handleCreateAssignment,
    showReturnModal,
    setShowReturnModal,
    returnForm,
    setReturnForm,
    handleProcessReturn,
    showLossDamageModal,
    setShowLossDamageModal,
    lossDamageForm,
    setLossDamageForm,
    handleReportLossDamage,
    selectedAssignment,
    setSelectedAssignment,
    simulatedDeduction,
    showCreatePlanModal,
    setShowCreatePlanModal,
    planForm,
    setPlanForm,
    handleCreatePlan,
    showCreateAccountModal,
    setShowCreateAccountModal,
    accountForm,
    setAccountForm,
    handleCreateAccount,
    showCreateAccessoryModal,
    setShowCreateAccessoryModal,
    accessoryForm,
    setAccessoryForm,
    handleCreateAccessory,
  };
}
