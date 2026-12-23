import { useState } from 'react';
import { api } from '../../api/client';
import type {
  TelecomAssignmentDto,
  AssignTelecomTerminalPayload,
  ReturnTelecomTerminalPayload,
  CreateOrUpdateTelecomMobileDevicePayload,
  CreateOrUpdateTelecomSimCardPayload,
  CreateOrUpdateTelecomDataPlanPayload,
  CreateOrUpdateTelecomAccountPayload,
  ConfigureTelecomMobileAppAccessPayload,
} from './types';

export function useTelecomOperations(onSuccess: () => void) {
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [showReturnModal, setShowReturnModal] = useState<boolean>(false);
  const [showDeviceModal, setShowDeviceModal] = useState<boolean>(false);
  const [showSimModal, setShowSimModal] = useState<boolean>(false);
  const [showPlanModal, setShowPlanModal] = useState<boolean>(false);
  const [showAccountModal, setShowAccountModal] = useState<boolean>(false);
  const [showAppAccessModal, setShowAppAccessModal] = useState<boolean>(false);

  const [selectedAssignment, setSelectedAssignment] = useState<TelecomAssignmentDto | null>(null);

  const [assignForm, setAssignForm] = useState<AssignTelecomTerminalPayload>({
    workerId: 0,
    workerFullName: '',
    workerJobTitle: '',
    unitId: 0,
    unitEconomicNumber: '',
    mobileDeviceId: 0,
    simCardId: 0,
    isAssignedToThirdParty: false,
    thirdPartySpecification: null,
    responsiveAgreementSignedSha256: '',
    includesVehicleCharger: false,
    includesHeavyDutyCase: false,
    includesScreenProtector: false,
  });

  const [returnForm, setReturnForm] = useState<ReturnTelecomTerminalPayload>({
    assignmentId: 0,
    returnConditionNotes: '',
    deviceInGoodCondition: false,
  });

  const [deviceForm, setDeviceForm] = useState<CreateOrUpdateTelecomMobileDevicePayload>({
    id: null,
    imei: '',
    serialNumber: '',
    brand: '',
    model: '',
    operatingSystem: '',
    storageCapacity: '',
    ramMemory: '',
    hasRuggedCase: false,
    purchaseCost: 0,
    purchaseDate: new Date().toISOString().split('T')[0],
    vendorName: '',
    notes: '',
  });

  const [simForm, setSimForm] = useState<CreateOrUpdateTelecomSimCardPayload>({
    id: null,
    telecomAccountId: 0,
    telecomDataPlanId: 0,
    phoneNumber: '',
    iccidSimNumber: '',
    shortVpnExtension: '',
    billingCutDay: 0,
    carrierProvider: '',
    contractStartDate: new Date().toISOString().split('T')[0],
    contractEndDate: '',
    remarks: '',
  });

  const [planForm, setPlanForm] = useState<CreateOrUpdateTelecomDataPlanPayload>({
    id: null,
    telecomAccountId: 0,
    planName: '',
    monthlyRentPrice: 0,
    includedDataGigabytes: 0,
    smsIncluded: '',
    nationalMinutes: '',
    vpnOrCommunityMinutes: '',
    roamingNorthAmericaIncluded: false,
  });

  const [accountForm, setAccountForm] = useState<CreateOrUpdateTelecomAccountPayload>({
    id: null,
    accountNumber: '',
    description: '',
    carrierName: '',
    isParentAccount: true,
    parentAccountId: null,
  });

  const [appAccessForm, setAppAccessForm] = useState<ConfigureTelecomMobileAppAccessPayload>({
    id: null,
    workerId: 0,
    workerNumber: '',
    workerFullName: '',
    appUsername: '',
    registeredImei: '',
    isAccessGranted: false,
    appVersionInstalled: '',
    mustResetPasswordOnNextLogin: false,
    newPassword: '',
  });

  const handleAssignTerminal = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.telecom.assignTerminal(assignForm);
      setShowAssignModal(false);
      setActionSuccess('Terminal asignada correctamente.');
      onSuccess();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al asignar terminal');
    }
  };

  const handleReturnTerminal = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.telecom.returnTerminal(returnForm);
      setShowReturnModal(false);
      setSelectedAssignment(null);
      setActionSuccess('Devolución de terminal registrada correctamente.');
      onSuccess();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al registrar devolución de terminal');
    }
  };

  const handleSaveDevice = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.telecom.saveDevice(deviceForm);
      setShowDeviceModal(false);
      setActionSuccess('Equipo celular guardado correctamente.');
      onSuccess();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al guardar equipo celular');
    }
  };

  const handleSaveSim = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.telecom.saveSim(simForm);
      setShowSimModal(false);
      setActionSuccess('Chip SIM guardado correctamente.');
      onSuccess();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al guardar chip SIM');
    }
  };

  const handleSavePlan = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.telecom.savePlan(planForm);
      setShowPlanModal(false);
      setActionSuccess('Plan de datos guardado correctamente.');
      onSuccess();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al guardar plan de datos');
    }
  };

  const handleSaveAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.telecom.saveAccount(accountForm);
      setShowAccountModal(false);
      setActionSuccess('Cuenta telefónica guardada correctamente.');
      onSuccess();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al guardar cuenta telefónica');
    }
  };

  const handleSaveAppAccess = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.telecom.configureAppAccess(appAccessForm);
      setShowAppAccessModal(false);
      setActionSuccess('Credenciales de app móvil configuradas correctamente.');
      onSuccess();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al guardar credenciales de app móvil');
    }
  };

  return {
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    showAssignModal,
    setShowAssignModal,
    showReturnModal,
    setShowReturnModal,
    showDeviceModal,
    setShowDeviceModal,
    showSimModal,
    setShowSimModal,
    showPlanModal,
    setShowPlanModal,
    showAccountModal,
    setShowAccountModal,
    showAppAccessModal,
    setShowAppAccessModal,
    selectedAssignment,
    setSelectedAssignment,
    assignForm,
    setAssignForm,
    returnForm,
    setReturnForm,
    deviceForm,
    setDeviceForm,
    simForm,
    setSimForm,
    planForm,
    setPlanForm,
    accountForm,
    setAccountForm,
    appAccessForm,
    setAppAccessForm,
    handleAssignTerminal,
    handleReturnTerminal,
    handleSaveDevice,
    handleSaveSim,
    handleSavePlan,
    handleSaveAccount,
    handleSaveAppAccess,
  };
}
