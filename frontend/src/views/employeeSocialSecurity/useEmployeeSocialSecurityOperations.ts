import React, { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateEmployeeSocialSecurityProfileRequest,
  CreateSocialSecurityMovementRequest,
  TransmitMovementIdseRequest,
  CreateImssMedicalDisabilityRequest,
  CreateInfonavitLoanRetentionRequest,
  CreateFonacotRetentionCreditRequest,
  GenerateSocialSecurityTaxReportRequest,
} from './employeeSocialSecurityTypes';

interface OperationsParams {
  selectedCompanyId: number;
  userId?: string | number;
  loadData: () => Promise<void>;
  setLoading: (loading: boolean) => void;
  showNotification: (type: 'success' | 'error', text: string) => void;
}

export function useEmployeeSocialSecurityOperations({
  selectedCompanyId,
  userId,
  loadData,
  setLoading,
  showNotification,
}: OperationsParams) {
  const [showProfileModal, setShowProfileModal] = useState<boolean>(false);
  const [showMovementModal, setShowMovementModal] = useState<boolean>(false);
  const [showDisabilityModal, setShowDisabilityModal] = useState<boolean>(false);
  const [showInfonavitModal, setShowInfonavitModal] = useState<boolean>(false);
  const [showFonacotModal, setShowFonacotModal] = useState<boolean>(false);
  const [showTaxReportModal, setShowTaxReportModal] = useState<boolean>(false);

  const [profileForm, setProfileForm] = useState<CreateEmployeeSocialSecurityProfileRequest>({
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    curp: '',
    rfc: '',
    nss: '',
    employerRegistrationNumber: '',
    department: 'Operaciones',
    jobPosition: '',
    workerType: 1,
    workingDayType: 1,
    dailySalary: 0,
    seniorityYears: 1,
    affiliationDateUtc: new Date().toISOString().substring(0, 10),
    medicalClinicUmf: '',
    stateCodeImss: '',
    hasInfonavitCredit: false,
    hasFonacotCredit: false,
    remarks: '',
    companyId: selectedCompanyId,
  });

  const [movementForm, setMovementForm] = useState<CreateSocialSecurityMovementRequest>({
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    curp: '',
    nss: '',
    employerRegistrationNumber: '',
    movementType: 3,
    movementDateUtc: new Date().toISOString().substring(0, 10),
    previousBaseContributionSalarySbc: 0,
    newBaseContributionSalarySbc: 0,
    separationCauseCode: '',
    separationCauseDescription: '',
    transmittedByUserId: '',
    companyId: selectedCompanyId,
  });

  const [disabilityForm, setDisabilityForm] = useState<CreateImssMedicalDisabilityRequest>({
    certificateFolio: '',
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    nss: '',
    disabilityBranch: 2,
    authorizedDaysCount: 0,
    startDateUtc: new Date().toISOString().substring(0, 10),
    endDateUtc: new Date(Date.now() + 86400000 * 4).toISOString().substring(0, 10),
    isInitialDisability: true,
    stFormatNumber: '',
    attendingDoctorName: '',
    medicalClinicUmf: '',
    diagnosisSummary: '',
    companyId: selectedCompanyId,
  });

  const [infonavitForm, setInfonavitForm] = useState<CreateInfonavitLoanRetentionRequest>({
    loanCreditNumber: '',
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    nss: '',
    noticeRetentionFolio: 'INF-RET-' + new Date().getFullYear() + '-001',
    noticeDateUtc: new Date().toISOString().substring(0, 10),
    discountType: 0,
    discountValue: 0,
    monthlyHousingInsuranceDeduction: 15.00,
    remarks: '',
    companyId: selectedCompanyId,
  });

  const [fonacotForm, setFonacotForm] = useState<CreateFonacotRetentionCreditRequest>({
    creditNumber: '',
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    rfc: '',
    totalInstallmentsCount: 0,
    currentInstallmentNumber: 1,
    monthlyRetentionAmount: 0,
    totalCreditAmount: 0,
    confrontaDiscrepancyNotes: '',
    companyId: selectedCompanyId,
  });

  const [taxReportForm, setTaxReportForm] = useState<GenerateSocialSecurityTaxReportRequest>({
    fiscalYear: new Date().getFullYear(),
    fiscalMonth: new Date().getMonth() + 1,
    employerRegistrationNumber: '',
    companyId: selectedCompanyId,
  });

  const handleCreateProfile = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.createSocialSecurityProfile({ ...profileForm, companyId: selectedCompanyId });
      showNotification('success', 'Expediente patronal registrado exitosamente.');
      setShowProfileModal(false);
      loadData();
    } catch (err: any) {
      showNotification('error', 'Error al registrar expediente: ' + (err.message || err));
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterMovement = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.registerSocialSecurityMovement({ ...movementForm, companyId: selectedCompanyId });
      showNotification('success', 'Movimiento afiliatorio registrado correctamente (Pendiente de envío IDSE).');
      setShowMovementModal(false);
      loadData();
    } catch (err: any) {
      showNotification('error', 'Error al registrar movimiento IDSE: ' + (err.message || err));
    } finally {
      setLoading(false);
    }
  };

  const handleTransmitIdse = async (movementId: number) => {
    setLoading(true);
    try {
      const payload: TransmitMovementIdseRequest = {
        movementId,
        transmittedByUserId: String(userId || ''),
      };
      await api.transmitMovementIdse(movementId, payload, selectedCompanyId);
      showNotification('success', 'Movimiento transmitido y aceptado por el IMSS. Acuse digital generado.');
      loadData();
    } catch (err: any) {
      showNotification('error', 'Error al transmitir lote IDSE: ' + (err.message || err));
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterDisability = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.registerSocialSecurityDisability({ ...disabilityForm, companyId: selectedCompanyId });
      showNotification('success', 'Certificado de incapacidad registrado con éxito.');
      setShowDisabilityModal(false);
      loadData();
    } catch (err: any) {
      showNotification('error', 'Error al registrar incapacidad: ' + (err.message || err));
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterInfonavit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.registerInfonavitRetention({ ...infonavitForm, companyId: selectedCompanyId });
      showNotification('success', 'Aviso de retención INFONAVIT registrado correctamente.');
      setShowInfonavitModal(false);
      loadData();
    } catch (err: any) {
      showNotification('error', 'Error al registrar retención INFONAVIT: ' + (err.message || err));
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterFonacot = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.registerFonacotCredit({ ...fonacotForm, companyId: selectedCompanyId });
      showNotification('success', 'Crédito FONACOT programado para descuento vía nómina.');
      setShowFonacotModal(false);
      loadData();
    } catch (err: any) {
      showNotification('error', 'Error al registrar crédito FONACOT: ' + (err.message || err));
    } finally {
      setLoading(false);
    }
  };

  const handleGenerateTaxReport = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.generateSocialSecurityTaxReport({ ...taxReportForm, companyId: selectedCompanyId });
      showNotification('success', 'Cédula de liquidación mensual EMA/EBA generada exitosamente con línea SIPARE.');
      setShowTaxReportModal(false);
      loadData();
    } catch (err: any) {
      showNotification('error', 'Error al generar liquidación fiscal: ' + (err.message || err));
    } finally {
      setLoading(false);
    }
  };

  return {
    showProfileModal,
    setShowProfileModal,
    showMovementModal,
    setShowMovementModal,
    showDisabilityModal,
    setShowDisabilityModal,
    showInfonavitModal,
    setShowInfonavitModal,
    showFonacotModal,
    setShowFonacotModal,
    showTaxReportModal,
    setShowTaxReportModal,
    profileForm,
    setProfileForm,
    movementForm,
    setMovementForm,
    disabilityForm,
    setDisabilityForm,
    infonavitForm,
    setInfonavitForm,
    fonacotForm,
    setFonacotForm,
    taxReportForm,
    setTaxReportForm,
    handleCreateProfile,
    handleRegisterMovement,
    handleTransmitIdse,
    handleRegisterDisability,
    handleRegisterInfonavit,
    handleRegisterFonacot,
    handleGenerateTaxReport,
  };
}
