import { useState, useEffect } from 'react';
import { api } from '../../api/client';
import type {
  CreateEmployeeVacationBalanceDto,
  SubmitVacationRequestDto,
  RegisterLaborIncidentDto,
  RegisterMedicalDisabilityDto,
  CalculateAnnualBonusDto,
  CalculateProfitSharingDto
} from './humanResourcesTypes';

export function useHumanResourcesOperations(
  selectedCompanyId: number,
  loadData: () => Promise<void>,
  userName: string
) {
  const [showVacationModal, setShowVacationModal] = useState<boolean>(false);
  const [showRequestModal, setShowRequestModal] = useState<boolean>(false);
  const [showIncidentModal, setShowIncidentModal] = useState<boolean>(false);
  const [showDisabilityModal, setShowDisabilityModal] = useState<boolean>(false);
  const [showBonusModal, setShowBonusModal] = useState<boolean>(false);
  const [showPtuModal, setShowPtuModal] = useState<boolean>(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const [vacationForm, setVacationForm] = useState<CreateEmployeeVacationBalanceDto>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    jobPosition: '',
    department: 'Operaciones',
    hireDateUtc: '',
    dailyBaseSalary: 0,
    notes: ''
  });

  const [requestForm, setRequestForm] = useState<SubmitVacationRequestDto>({
    companyId: selectedCompanyId,
    vacationBalanceId: 0,
    employeeId: 0,
    employeeFullName: '',
    startDateUtc: new Date(Date.now() + 86400000 * 10).toISOString().split('T')[0],
    endDateUtc: new Date(Date.now() + 86400000 * 16).toISOString().split('T')[0],
    returnToWorkDateUtc: new Date(Date.now() + 86400000 * 17).toISOString().split('T')[0],
    daysRequested: 0,
    substituteEmployeeId: undefined,
    substituteEmployeeName: '',
    notes: ''
  });

  const [incidentForm, setIncidentForm] = useState<RegisterLaborIncidentDto>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    incidentType: 'FaltaInjustificada',
    incidentDateUtc: new Date().toISOString().split('T')[0],
    totalDays: 1,
    totalHours: 0,
    reasonOrCause: '',
    satAbsenceCode: '',
    imssAbsenceCode: '',
    deductionOrBonusAmount: 0,
    notes: ''
  });

  const [disabilityForm, setDisabilityForm] = useState<RegisterMedicalDisabilityDto>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeFullName: '',
    nssNumber: '',
    imssCertificateFolio: '',
    disabilityType: '',
    startDateUtc: new Date().toISOString().split('T')[0],
    endDateUtc: new Date(Date.now() + 86400000 * 7).toISOString().split('T')[0],
    daysAuthorized: 0,
    subsidizedPercentage: 0,
    medicalDiagnostic: '',
    clinicOrHospital: '',
    isExtendedCertificate: false,
    notes: ''
  });

  const [bonusForm, setBonusForm] = useState<CalculateAnnualBonusDto>({
    companyId: selectedCompanyId,
    fiscalYear: new Date().getFullYear(),
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    hireDateUtc: '',
    daysWorkedInYear: 365,
    dailyBaseSalary: 0,
    umaDailyValue: 0,
    notes: ''
  });

  const [ptuForm, setPtuForm] = useState<CalculateProfitSharingDto>({
    companyId: selectedCompanyId,
    fiscalYear: new Date().getFullYear(),
    employeeId: 0,
    employeeFullName: '',
    daysWorkedInYear: 360,
    annualWagesEarned: 0,
    totalDistributablePool: 0,
    totalCompanyDaysWorked: 0,
    totalCompanyWagesEarned: 0,
    umaDailyValue: 0,
    notes: ''
  });

  useEffect(() => {
    setVacationForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setRequestForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setIncidentForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setDisabilityForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setBonusForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setPtuForm(prev => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const handleSaveVacationBalance = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createOrUpdateVacationBalance({ ...vacationForm, companyId: selectedCompanyId });
      setActionSuccess('Saldo de vacaciones guardado exitosamente.');
      setShowVacationModal(false);
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al guardar saldo de vacaciones');
    }
  };

  const handleSubmitVacationRequest = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.submitVacationRequest({ ...requestForm, companyId: selectedCompanyId });
      setActionSuccess('Solicitud de vacaciones enviada exitosamente.');
      setShowRequestModal(false);
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al solicitar vacaciones');
    }
  };

  const handleApproveRequest = async (requestId: number, approverRole: 'MANAGER' | 'HR', action: 'APROBAR' | 'RECHAZAR') => {
    try {
      await api.approveVacationRequest({
        requestId,
        approverName: userName,
        approverRole,
        action,
        notes: ''
      }, selectedCompanyId);
      setActionSuccess(`Solicitud de vacaciones procesada (${action}).`);
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al procesar solicitud');
    }
  };

  const handleRegisterIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerLaborIncident({ ...incidentForm, companyId: selectedCompanyId });
      setActionSuccess('Incidencia laboral registrada exitosamente.');
      setShowIncidentModal(false);
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al registrar incidencia');
    }
  };

  const handleAuthorizeIncident = async (incidentId: number, action: 'AUTORIZAR' | 'RECHAZAR') => {
    try {
      await api.authorizeLaborIncident({
        incidentId,
        authorizedBy: userName,
        action,
        notes: ''
      }, selectedCompanyId);
      setActionSuccess(`Incidencia laboral actualizada (${action}).`);
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al autorizar incidencia');
    }
  };

  const handleRegisterDisability = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerMedicalDisability({ ...disabilityForm, companyId: selectedCompanyId });
      setActionSuccess('Certificado de incapacidad IMSS registrado exitosamente.');
      setShowDisabilityModal(false);
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al registrar incapacidad');
    }
  };

  const handleValidateDisability = async (disabilityId: number, action: 'VALIDAR' | 'RECHAZAR') => {
    try {
      await api.validateMedicalDisability({
        disabilityId,
        validatedByHR: 'Auditoría Médica IMSS',
        action,
        notes: `Cotejo IDSE digital: ${action}`
      }, selectedCompanyId);
      setActionSuccess(`Incapacidad IMSS validada (${action}).`);
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al validar incapacidad');
    }
  };

  const handleCalculateBonus = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.calculateAnnualBonus({ ...bonusForm, companyId: selectedCompanyId });
      setActionSuccess('Cálculo de aguinaldo completado exitosamente.');
      setShowBonusModal(false);
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al calcular aguinaldo');
    }
  };

  const handleDisburseBonus = async (bonusId: number) => {
    const ref = prompt('Ingrese la referencia bancaria de dispersión SPEI:', '');
    if (!ref) return;
    try {
      await api.disburseAnnualBonus({
        bonusId,
        bankDisbursementReference: ref,
        notes: 'Dispersión autorizada de nómina de aguinaldo'
      }, selectedCompanyId);
      setActionSuccess('Dispersión de aguinaldo registrada exitosamente.');
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al dispersar aguinaldo');
    }
  };

  const handleCalculatePtu = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.calculateProfitSharing({ ...ptuForm, companyId: selectedCompanyId });
      setActionSuccess('Cálculo de PTU completado exitosamente.');
      setShowPtuModal(false);
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al calcular PTU');
    }
  };

  const handleDisbursePtu = async (ptuId: number) => {
    const ref = prompt('Ingrese la referencia bancaria SPEI para reparto de utilidades:', '');
    if (!ref) return;
    try {
      await api.disburseProfitSharing({
        ptuId,
        bankDisbursementReference: ref,
        notes: 'Dispersión fiscal de PTU anual'
      }, selectedCompanyId);
      setActionSuccess('Dispersión de PTU registrada exitosamente.');
      loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al dispersar PTU');
    }
  };

  return {
    showVacationModal,
    setShowVacationModal,
    showRequestModal,
    setShowRequestModal,
    showIncidentModal,
    setShowIncidentModal,
    showDisabilityModal,
    setShowDisabilityModal,
    showBonusModal,
    setShowBonusModal,
    showPtuModal,
    setShowPtuModal,
    vacationForm,
    setVacationForm,
    requestForm,
    setRequestForm,
    incidentForm,
    setIncidentForm,
    disabilityForm,
    setDisabilityForm,
    bonusForm,
    setBonusForm,
    ptuForm,
    setPtuForm,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    handleSaveVacationBalance,
    handleSubmitVacationRequest,
    handleApproveRequest,
    handleRegisterIncident,
    handleAuthorizeIncident,
    handleRegisterDisability,
    handleValidateDisability,
    handleCalculateBonus,
    handleDisburseBonus,
    handleCalculatePtu,
    handleDisbursePtu
  };
}
