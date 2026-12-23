import React, { useState, useEffect } from 'react';
import { api } from '../../api/client';
import {
  VacationLeaveRequestDto,
  CreateVacationLeaveRequestDto,
  CreateVacationNonTakenSettlementRequest,
  CreateEmployeeWorkIncidentRequest,
  CreateOfficialHolidayRequest,
  CreateOrUpdateVacationLeaveBalanceRequest,
} from './types';

interface UseEmployeeVacationOperationsProps {
  selectedCompanyId: number;
  user: any;
  loadData: () => Promise<void>;
  setError: (msg: string | null) => void;
  setSuccessMessage: (msg: string | null) => void;
}

export const useEmployeeVacationOperations = ({
  selectedCompanyId,
  user,
  loadData,
  setError,
  setSuccessMessage,
}: UseEmployeeVacationOperationsProps) => {
  const [loading, setLoading] = useState<boolean>(false);

  const [showRequestModal, setShowRequestModal] = useState<boolean>(false);
  const [showApproveModal, setShowApproveModal] = useState<boolean>(false);
  const [showRejectModal, setShowRejectModal] = useState<boolean>(false);
  const [showSettlementModal, setShowSettlementModal] = useState<boolean>(false);
  const [showIncidentModal, setShowIncidentModal] = useState<boolean>(false);
  const [showHolidayModal, setShowHolidayModal] = useState<boolean>(false);
  const [showBalanceModal, setShowBalanceModal] = useState<boolean>(false);

  const [selectedRequest, setSelectedRequest] = useState<VacationLeaveRequestDto | null>(null);

  const [requestForm, setRequestForm] = useState<CreateVacationLeaveRequestDto>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    employeePosition: '',
    startDate: new Date(Date.now() + 86400000 * 7).toISOString().split('T')[0],
    endDate: new Date(Date.now() + 86400000 * 13).toISOString().split('T')[0],
    returnToWorkDate: new Date(Date.now() + 86400000 * 14).toISOString().split('T')[0],
    requestedDays: 0,
    includeVacationBonusPayment: true,
    notes: '',
  });

  const [approveRole, setApproveRole] = useState<'JEFE' | 'RH'>('JEFE');
  const [rejectReason, setRejectReason] = useState<string>('');

  const [settlementForm, setSettlementForm] = useState<CreateVacationNonTakenSettlementRequest>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    daysSettledCount: 0,
    dailySalaryRate: 0,
    reason: '',
    notes: '',
  });

  const [incidentForm, setIncidentForm] = useState<CreateEmployeeWorkIncidentRequest>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    employeePosition: '',
    incidentTypeId: 0,
    incidentDate: new Date().toISOString().split('T')[0],
    incidentEndDate: undefined,
    daysCount: 1,
    supervisorNotes: '',
    justificationEvidenceUrl: '',
  });

  const [holidayForm, setHolidayForm] = useState<CreateOfficialHolidayRequest>({
    companyId: selectedCompanyId,
    fiscalYear: 2026,
    holidayDate: '',
    name: '',
    description: '',
    isMandatoryLftArt74: true,
    isContractualUnionDay: false,
    overtimePremiumMultiplier: 2.0,
  });

  const [balanceForm, setBalanceForm] = useState<CreateOrUpdateVacationLeaveBalanceRequest>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    jobPosition: '',
    hireDate: '',
    seniorityYears: 2,
    dailySalary: 0,
  });

  useEffect(() => {
    setRequestForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setSettlementForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setIncidentForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setHolidayForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setBalanceForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const handleCreateRequest = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.createVacationLeaveRequest({
        ...requestForm,
        companyId: selectedCompanyId,
      });
      setSuccessMessage('Solicitud de vacaciones generada exitosamente con firma digital.');
      setShowRequestModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al generar solicitud de vacaciones');
    } finally {
      setLoading(false);
    }
  };

  const handleApprove = async () => {
    if (!selectedRequest) return;
    setLoading(true);
    setError(null);
    try {
      await api.approveVacationLeaveRequest({
        requestId: selectedRequest.id,
        companyId: selectedCompanyId,
        approverRole: approveRole,
        approverId: user?.id || 0,
        approverName: user?.fullName || user?.username || '',
      });
      setSuccessMessage(`Solicitud aprobada satisfactoriamente con rol ${approveRole}.`);
      setShowApproveModal(false);
      setSelectedRequest(null);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al autorizar solicitud de vacaciones');
    } finally {
      setLoading(false);
    }
  };

  const handleReject = async () => {
    if (!selectedRequest) return;
    if (!rejectReason.trim()) {
      setError('Debe especificar el motivo de rechazo.');
      return;
    }
    setLoading(true);
    setError(null);
    try {
      await api.rejectVacationLeaveRequest({
        requestId: selectedRequest.id,
        companyId: selectedCompanyId,
        approverId: user?.id || 0,
        approverName: user?.fullName || user?.username || '',
        rejectionReason: rejectReason,
      });
      setSuccessMessage('Solicitud rechazada y días restaurados al saldo disponible.');
      setShowRejectModal(false);
      setSelectedRequest(null);
      setRejectReason('');
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al rechazar solicitud');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.createVacationSettlement({
        ...settlementForm,
        companyId: selectedCompanyId,
      });
      setSuccessMessage('Compensación económica por vacaciones no disfrutadas registrada.');
      setShowSettlementModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al liquidar compensación de vacaciones');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.createEmployeeWorkIncident({
        ...incidentForm,
        companyId: selectedCompanyId,
      });
      setSuccessMessage('Incidencia laboral registrada en bitácora operativa.');
      setShowIncidentModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar incidencia laboral');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateHoliday = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.createOfficialHoliday({
        ...holidayForm,
        companyId: selectedCompanyId,
      });
      setSuccessMessage('Día festivo oficial registrado en el calendario laboral.');
      setShowHolidayModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar día festivo');
    } finally {
      setLoading(false);
    }
  };

  const handleCalculateBalance = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.calculateOrUpdateVacationLeaveBalance({
        ...balanceForm,
        companyId: selectedCompanyId,
      });
      setSuccessMessage('Saldo vacacional recalculado conforme a la reforma LFT de Vacaciones Dignas.');
      setShowBalanceModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al calcular saldo vacacional');
    } finally {
      setLoading(false);
    }
  };

  return {
    loading,
    showRequestModal,
    setShowRequestModal,
    showApproveModal,
    setShowApproveModal,
    showRejectModal,
    setShowRejectModal,
    showSettlementModal,
    setShowSettlementModal,
    showIncidentModal,
    setShowIncidentModal,
    showHolidayModal,
    setShowHolidayModal,
    showBalanceModal,
    setShowBalanceModal,
    selectedRequest,
    setSelectedRequest,
    requestForm,
    setRequestForm,
    approveRole,
    setApproveRole,
    rejectReason,
    setRejectReason,
    settlementForm,
    setSettlementForm,
    incidentForm,
    setIncidentForm,
    holidayForm,
    setHolidayForm,
    balanceForm,
    setBalanceForm,
    handleCreateRequest,
    handleApprove,
    handleReject,
    handleCreateSettlement,
    handleCreateIncident,
    handleCreateHoliday,
    handleCalculateBalance,
  };
};
