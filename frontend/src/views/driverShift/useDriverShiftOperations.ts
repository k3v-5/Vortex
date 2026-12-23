import React from 'react';
import { api } from '../../api/client';
import { OperationalWorkCell } from '../../types/modular-engine';
import { DriverShiftState } from './useDriverShiftState';

export function useDriverShiftOperations(
  companyId: number,
  state: DriverShiftState,
  user?: { id?: number; fullName?: string; username?: string } | null
) {
  const loadData = async () => {
    state.setLoading(true);
    try {
      const [kpiRes, dailyRes, restRes, absRes, cellsRes, schedRes] = await Promise.all([
        api.driverAvailability.getKpis(companyId),
        api.driverAvailability.getDailyRecords({ companyId }),
        api.driverAvailability.getRestCycles({ companyId }),
        api.driverAvailability.getAbsences({ companyId }),
        api.driverAvailability.getCells({ companyId }),
        api.driverAvailability.getSchedules({ companyId })
      ]);

      state.setKpis(kpiRes);
      state.setDailyRecords(dailyRes);
      state.setRestCycles(restRes);
      state.setAbsences(absRes);
      state.setCells(cellsRes);
      state.setSchedules(schedRes);

      if (cellsRes.length > 0 && !state.selectedCell) {
        state.setSelectedCell(cellsRes[0]);
        const assignments = await api.driverAvailability.getCellAssignments(cellsRes[0].id);
        state.setCellAssignments(assignments);
      }
    } catch (err: any) {
      state.setFeedbackMsg({ type: 'error', text: `Error al cargar datos operativos: ${err.message}` });
    } finally {
      state.setLoading(false);
    }
  };

  const handleSelectCell = async (cell: OperationalWorkCell) => {
    state.setSelectedCell(cell);
    try {
      const assignments = await api.driverAvailability.getCellAssignments(cell.id);
      state.setCellAssignments(assignments);
    } catch {
      state.setCellAssignments([]);
    }
  };

  const handleRegisterDaily = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.driverAvailability.registerDailyRecord(state.dailyForm);
      state.setFeedbackMsg({ type: 'success', text: `Disponibilidad de ${state.dailyForm.driverName} registrada exitosamente.` });
      state.setShowDailyModal(false);
      loadData();
    } catch (err: any) {
      state.setFeedbackMsg({ type: 'error', text: `Error: ${err.message}` });
    }
  };

  const handleEvaluateRest = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.driverAvailability.evaluateRestCycle(state.restForm);
      const isOk = res.isNom087Compliant;
      state.setFeedbackMsg({
        type: isOk ? 'success' : 'error',
        text: isOk
          ? `Jornada auditada: CUMPLE con normativa de no fatiga (Sello: ${res.digitalAuditSealSha256.substring(0, 16)}...).`
          : `ALERTA DE SEGURIDAD: Infracción detectada [${res.violationCode}]: ${res.violationNotes}`
      });
      state.setShowRestModal(false);
      loadData();
    } catch (err: any) {
      state.setFeedbackMsg({ type: 'error', text: `Error: ${err.message}` });
    }
  };

  const handleRegisterAbsence = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.driverAvailability.registerAbsence(state.absenceForm);
      state.setFeedbackMsg({
        type: 'success',
        text: `Incidencia ${res.incidentFolio} registrada exitosamente. ${res.reason.includes('ALERTA') ? 'Nota: Tiene advertencia de tiempo de aviso previo.' : ''}`
      });
      state.setShowAbsenceModal(false);
      loadData();
    } catch (err: any) {
      state.setFeedbackMsg({ type: 'error', text: `Error: ${err.message}` });
    }
  };

  const handleApproveAbsence = async () => {
    if (!state.selectedAbsenceForApproval) return;
    try {
      await api.driverAvailability.approveAbsence({
        incidentId: state.selectedAbsenceForApproval.id,
        companyId,
        approvedByUserId: user?.id || 0,
        approvedByUserName: user?.fullName || user?.username || '',
        resolutionNotes: state.approveAbsenceNotes
      });
      state.setFeedbackMsg({
        type: 'success',
        text: `Incidencia ${state.selectedAbsenceForApproval.incidentFolio} autorizada. El estado de disponibilidad del operador ha sido sincronizado.`
      });
      state.setShowApproveAbsenceModal(false);
      loadData();
    } catch (err: any) {
      state.setFeedbackMsg({ type: 'error', text: `Error: ${err.message}` });
    }
  };

  const handleCreateCell = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.driverAvailability.createCell(state.cellForm);
      state.setFeedbackMsg({ type: 'success', text: `Célula operativa ${state.cellForm.cellCode} creada exitosamente.` });
      state.setShowCellModal(false);
      loadData();
    } catch (err: any) {
      state.setFeedbackMsg({ type: 'error', text: `Error: ${err.message}` });
    }
  };

  const handleAssignDriver = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.driverAvailability.assignDriverToCell(state.assignForm);
      state.setFeedbackMsg({ type: 'success', text: `Operador ${state.assignForm.driverName} asignado exitosamente a la célula.` });
      state.setShowAssignDriverModal(false);
      if (state.selectedCell) {
        handleSelectCell(state.selectedCell);
      }
      loadData();
    } catch (err: any) {
      state.setFeedbackMsg({ type: 'error', text: `Error: ${err.message}` });
    }
  };

  const handleCreateSchedule = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.driverAvailability.createSchedule(state.scheduleForm);
      state.setFeedbackMsg({ type: 'success', text: `Rol semanal W${state.scheduleForm.weekNumber}-${state.scheduleForm.year} programado correctamente.` });
      state.setShowScheduleModal(false);
      loadData();
    } catch (err: any) {
      state.setFeedbackMsg({ type: 'error', text: `Error: ${err.message}` });
    }
  };

  return {
    loadData,
    handleSelectCell,
    handleRegisterDaily,
    handleEvaluateRest,
    handleRegisterAbsence,
    handleApproveAbsence,
    handleCreateCell,
    handleAssignDriver,
    handleCreateSchedule
  };
}
