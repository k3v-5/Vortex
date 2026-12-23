import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  WorkforceAttendanceKpisDto,
  OvertimeWorkDto,
  TeleworkHomeOfficeDto,
  TimeOffRequestDto,
  BiometricAttendanceLogDto,
  PayrollDeductionDto,
  WorkforceGroupDeductionDto,
  MinimumWageTabulatorDto,
  EmployeeSeparationReasonDto,
  OperationalIncidentDto
} from '../../types/modular-engine';
import {
  OvertimeFormState,
  HomeOfficeFormState,
  TimeOffFormState,
  PunchFormState,
  DeductionFormState,
  IncidentFormState
} from './types';

export const useWorkforceAttendanceOperations = (
  companyId: number,
  reporterName: string,
  forms: {
    overtimeForm: OvertimeFormState;
    homeOfficeForm: HomeOfficeFormState;
    timeOffForm: TimeOffFormState;
    punchForm: PunchFormState;
    deductionForm: DeductionFormState;
    incidentForm: IncidentFormState;
    setShowOvertimeModal: (show: boolean) => void;
    setShowHomeOfficeModal: (show: boolean) => void;
    setShowTimeOffModal: (show: boolean) => void;
    setShowPunchModal: (show: boolean) => void;
    setShowDeductionModal: (show: boolean) => void;
    setShowIncidentModal: (show: boolean) => void;
  }
) => {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<WorkforceAttendanceKpisDto | null>(null);

  const [overtimeList, setOvertimeList] = useState<OvertimeWorkDto[]>([]);
  const [homeOfficeList, setHomeOfficeList] = useState<TeleworkHomeOfficeDto[]>([]);
  const [timeOffList, setTimeOffList] = useState<TimeOffRequestDto[]>([]);
  const [punchesList, setPunchesList] = useState<BiometricAttendanceLogDto[]>([]);
  const [deductionsList, setDeductionsList] = useState<PayrollDeductionDto[]>([]);
  const [groupRulesList, setGroupRulesList] = useState<WorkforceGroupDeductionDto[]>([]);
  const [wagesList, setWagesList] = useState<MinimumWageTabulatorDto[]>([]);
  const [separationsList, setSeparationsList] = useState<EmployeeSeparationReasonDto[]>([]);
  const [incidentsList, setIncidentsList] = useState<OperationalIncidentDto[]>([]);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [kpisRes, otRes, hoRes, toRes, punchesRes, dedRes, grpRes, wagesRes, sepRes, incRes] =
        await Promise.all([
          api.workforceAttendance.getKpis(),
          api.workforceAttendance.getPendingOvertime(),
          api.workforceAttendance.getPendingHomeOffice(),
          api.workforceAttendance.getPendingTimeOff(),
          api.workforceAttendance.getTodayPunches(),
          api.workforceAttendance.getDeductions(),
          api.workforceAttendance.getGroupDeductionRules(),
          api.workforceAttendance.getMinimumWages(),
          api.workforceAttendance.getSeparationReasons(),
          api.workforceAttendance.getOperationalIncidents()
        ]);

      setKpis(kpisRes);
      setOvertimeList(otRes);
      setHomeOfficeList(hoRes);
      setTimeOffList(toRes);
      setPunchesList(punchesRes);
      setDeductionsList(dedRes);
      setGroupRulesList(grpRes);
      setWagesList(wagesRes);
      setSeparationsList(sepRes);
      setIncidentsList(incRes);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error cargando datos de control de asistencia');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleAuthorizeOvertime = async (id: number, approved: boolean) => {
    setActionError(null);
    try {
      await api.workforceAttendance.authorizeOvertime({
        id,
        approvedBy: reporterName,
        approved
      });
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error procesando autorización de tiempo extra');
    }
  };

  const handleAuthorizeHomeOffice = async (id: number, approved: boolean) => {
    setActionError(null);
    try {
      await api.workforceAttendance.authorizeHomeOffice({
        id,
        approvedBy: reporterName,
        approved
      });
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error procesando autorización de home office');
    }
  };

  const handleAuthorizeTimeOff = async (id: number, approved: boolean) => {
    setActionError(null);
    try {
      await api.workforceAttendance.authorizeTimeOff({
        id,
        approvedBy: reporterName,
        approved
      });
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error procesando autorización de permiso');
    }
  };

  const handleCreateOvertime = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.workforceAttendance.requestOvertime({
        ...forms.overtimeForm,
        hoursRequested: Number(forms.overtimeForm.hoursRequested),
        hourlyRateMxn: Number(forms.overtimeForm.hourlyRateMxn)
      });
      forms.setShowOvertimeModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Límite excedido';
      setActionError(`Error al registrar horas extras: ${msg}`);
    }
  };

  const handleCreateHomeOffice = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.workforceAttendance.requestHomeOffice(forms.homeOfficeForm);
      forms.setShowHomeOfficeModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Verifique IP/VPN';
      setActionError(`Error al solicitar home office: ${msg}`);
    }
  };

  const handleCreateTimeOff = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.workforceAttendance.requestTimeOff({
        ...forms.timeOffForm,
        totalDays: Number(forms.timeOffForm.totalDays)
      });
      forms.setShowTimeOffModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Conflicto de fechas';
      setActionError(`Error al solicitar permiso: ${msg}`);
    }
  };

  const handleRecordPunch = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.workforceAttendance.recordBiometricPunch(forms.punchForm);
      forms.setShowPunchModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Dispositivo no autorizado';
      setActionError(`Error al registrar checada: ${msg}`);
    }
  };

  const handleCreateDeduction = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.workforceAttendance.createDeduction({
        ...forms.deductionForm,
        defaultAmountMxn: Number(forms.deductionForm.defaultAmountMxn),
        defaultPercentage: Number(forms.deductionForm.defaultPercentage)
      });
      forms.setShowDeductionModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Código duplicado';
      setActionError(`Error al crear deducción: ${msg}`);
    }
  };

  const handleCreateIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.workforceAttendance.createOperationalIncident(forms.incidentForm);
      forms.setShowIncidentModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Datos incompletos';
      setActionError(`Error al registrar incidencia: ${msg}`);
    }
  };

  return {
    loading,
    error,
    setError,
    actionError,
    setActionError,
    kpis,
    overtimeList,
    homeOfficeList,
    timeOffList,
    punchesList,
    deductionsList,
    groupRulesList,
    wagesList,
    separationsList,
    incidentsList,
    loadData,
    handleAuthorizeOvertime,
    handleAuthorizeHomeOffice,
    handleAuthorizeTimeOff,
    handleCreateOvertime,
    handleCreateHomeOffice,
    handleCreateTimeOff,
    handleRecordPunch,
    handleCreateDeduction,
    handleCreateIncident
  };
};
