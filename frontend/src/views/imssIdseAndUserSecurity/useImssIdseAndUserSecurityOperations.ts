import { useState, useEffect } from 'react';
import { api } from '../../api/client';
import type {
  RegisterAfiliatoryMovementPayload,
  ImssIdseBatchResultDto,
  CreateOrUpdateAppUserPayload,
  CreateReportSchedulePayload,
} from './imssIdseAndUserSecurityTypes';

export function useImssIdseAndUserSecurityOperations(
  selectedCompanyId: number,
  loadAllData: () => Promise<void>,
  showToast: (message: string, type?: 'success' | 'error') => void
) {
  const [selectedMovementIds, setSelectedMovementIds] = useState<number[]>([]);
  const [showNewMovementModal, setShowNewMovementModal] = useState<boolean>(false);
  const [movementForm, setMovementForm] = useState<RegisterAfiliatoryMovementPayload>({
    companyId: selectedCompanyId,
    workerId: 0,
    workerFullName: '',
    employerRegistrationNumber: '',
    socialSecurityNumber: '',
    curp: '',
    rfc: '',
    movementType: '08',
    integratedDailySalary: 0,
    movementDate: new Date().toISOString().split('T')[0],
    medicalUnitClinic: '025',
    subdelegationGuide: '00001',
    workerTypeCode: 0,
    salaryTypeCode: 0,
    workingDayTypeCode: 0,
  });

  const [selectedBatch, setSelectedBatch] = useState<ImssIdseBatchResultDto | null>(null);
  const [showBatchDetailModal, setShowBatchDetailModal] = useState<boolean>(false);

  const [showUserModal, setShowUserModal] = useState<boolean>(false);
  const [userForm, setUserForm] = useState<CreateOrUpdateAppUserPayload>({
    id: null,
    companyId: selectedCompanyId,
    username: '',
    email: '',
    fullName: '',
    profileRole: 'EJECUTIVO',
    password: '',
    departmentName: '',
    linkedWorkerId: '',
    requiresTwoFactor: false,
    isActive: true,
  });

  const [showScheduleModal, setShowScheduleModal] = useState<boolean>(false);
  const [scheduleForm, setScheduleForm] = useState<CreateReportSchedulePayload>({
    companyId: selectedCompanyId,
    userId: 0,
    username: '',
    reportKey: '',
    reportTitle: '',
    cronExpression: '',
    cronDescription: '',
    outputFormat: 'PDF',
    recipientEmails: '',
    eventTriggerType: 'CRON',
  });

  useEffect(() => {
    setMovementForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setUserForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setScheduleForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setSelectedMovementIds([]);
  }, [selectedCompanyId]);

  const handleRegisterMovement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.imssIdse.registerMovement(movementForm, selectedCompanyId);
      showToast('Movimiento afiliatorio registrado correctamente.');
      setShowNewMovementModal(false);
      loadAllData();
    } catch (err: unknown) {
      showToast(err instanceof Error ? err.message : 'Error al registrar movimiento.', 'error');
    }
  };

  const handleGenerateBatch = async (type: string) => {
    if (selectedMovementIds.length === 0) {
      showToast('Seleccione al menos un movimiento para conformar el lote DISPMAG.', 'error');
      return;
    }
    try {
      const res = await api.imssIdse.generateDispmagBatch(
        {
          companyId: selectedCompanyId,
          movementIds: selectedMovementIds,
          movementType: type,
        },
        selectedCompanyId
      );
      showToast(`Lote DISPMAG generado exitosamente: ${res.batchFolio}`);
      setSelectedMovementIds([]);
      loadAllData();
    } catch (err: unknown) {
      showToast(err instanceof Error ? err.message : 'Error al generar lote DISPMAG.', 'error');
    }
  };

  const handleSaveUser = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.imssIdse.createOrUpdateUser(userForm, selectedCompanyId);
      showToast(userForm.id ? 'Usuario actualizado exitosamente.' : 'Usuario registrado exitosamente.');
      setShowUserModal(false);
      loadAllData();
    } catch (err: unknown) {
      showToast(err instanceof Error ? err.message : 'Error al procesar usuario.', 'error');
    }
  };

  const handleToggleUser = async (id: number) => {
    try {
      const res = await api.imssIdse.toggleUserActive(id);
      showToast(`Estado de usuario actualizado: ${res.isActive ? 'ACTIVO' : 'INACTIVO'}`);
      loadAllData();
    } catch (err: unknown) {
      showToast(err instanceof Error ? err.message : 'Error al alternar estado de usuario.', 'error');
    }
  };

  const handleCreateSchedule = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.imssIdse.createReportSchedule(scheduleForm, selectedCompanyId);
      showToast('Programación de reporte automatizado creada correctamente.');
      setShowScheduleModal(false);
      loadAllData();
    } catch (err: unknown) {
      showToast(err instanceof Error ? err.message : 'Error al programar reporte.', 'error');
    }
  };

  const handleDownloadBatch = (batch: ImssIdseBatchResultDto) => {
    const element = document.createElement('a');
    const file = new Blob([batch.rawFileContent], { type: 'text/plain;charset=utf-8' });
    element.href = URL.createObjectURL(file);
    element.download = batch.dispmagFileName;
    document.body.appendChild(element);
    element.click();
    document.body.removeChild(element);
    showToast(`Descargando layout DISPMAG: ${batch.dispmagFileName}`);
  };

  return {
    selectedMovementIds,
    setSelectedMovementIds,
    showNewMovementModal,
    setShowNewMovementModal,
    movementForm,
    setMovementForm,
    selectedBatch,
    setSelectedBatch,
    showBatchDetailModal,
    setShowBatchDetailModal,
    showUserModal,
    setShowUserModal,
    userForm,
    setUserForm,
    showScheduleModal,
    setShowScheduleModal,
    scheduleForm,
    setScheduleForm,
    handleRegisterMovement,
    handleGenerateBatch,
    handleSaveUser,
    handleToggleUser,
    handleCreateSchedule,
    handleDownloadBatch,
  };
}
