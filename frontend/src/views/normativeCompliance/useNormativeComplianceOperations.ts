import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  NormativeComplianceSummaryDto,
  PhysicalMechanicalInspectionDto,
  VehicleWeightAndDimensionAuditDto,
  DriverElectronicLogRecordDto,
  SctRegulatoryPermitDto,
  CreateInspectionRequest,
  CreateWeightDimensionAuditRequest,
  RegisterDriverDutyStatusRequest,
  RegisterSctPermitRequest,
} from './types';

interface UseNormativeComplianceOperationsProps {
  companyId: number;
  userName: string;
  inspectionForm: CreateInspectionRequest;
  weightForm: CreateWeightDimensionAuditRequest;
  eldForm: RegisterDriverDutyStatusRequest;
  permitForm: RegisterSctPermitRequest;
  ackNotes: string;
  selectedLogId: number | null;
  setShowInspectionModal: (show: boolean) => void;
  setShowWeightModal: (show: boolean) => void;
  setShowEldModal: (show: boolean) => void;
  setShowPermitModal: (show: boolean) => void;
  setShowAcknowledgeModal: (show: boolean) => void;
}

export const useNormativeComplianceOperations = ({
  companyId,
  userName,
  inspectionForm,
  weightForm,
  eldForm,
  permitForm,
  ackNotes,
  selectedLogId,
  setShowInspectionModal,
  setShowWeightModal,
  setShowEldModal,
  setShowPermitModal,
  setShowAcknowledgeModal,
}: UseNormativeComplianceOperationsProps) => {
  const [activeTab, setActiveTab] = useState<'inspections' | 'weights' | 'eld-logs' | 'permits'>('inspections');
  const [loading, setLoading] = useState<boolean>(true);
  const [summary, setSummary] = useState<NormativeComplianceSummaryDto | null>(null);
  const [error, setError] = useState<string | null>(null);

  const [inspections, setInspections] = useState<PhysicalMechanicalInspectionDto[]>([]);
  const [weightAudits, setWeightAudits] = useState<VehicleWeightAndDimensionAuditDto[]>([]);
  const [eldLogs, setEldLogs] = useState<DriverElectronicLogRecordDto[]>([]);
  const [permits, setPermits] = useState<SctRegulatoryPermitDto[]>([]);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [sumRes, inspRes, wRes, eldRes, prmRes] = await Promise.all([
        api.getNormativeComplianceSummary(),
        api.getNormativeInspections(),
        api.getWeightDimensionAudits(),
        api.getDriverElectronicLogs(),
        api.getSctPermits(),
      ]);

      setSummary(sumRes);
      setInspections(inspRes || []);
      setWeightAudits(wRes || []);
      setEldLogs(eldRes || []);
      setPermits(prmRes || []);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al conectar con el servidor.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [companyId, loadData]);

  const handleCreateInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createNormativeInspection(inspectionForm);
      setShowInspectionModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setError(`Error al registrar inspección: ${msg}`);
    }
  };

  const handleCreateWeightAudit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createWeightDimensionAudit(weightForm);
      setShowWeightModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setError(`Error al registrar auditoría de peso: ${msg}`);
    }
  };

  const handleCreateEldLog = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerDriverDutyStatus(eldForm);
      setShowEldModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setError(`Error al registrar bitácora ELD: ${msg}`);
    }
  };

  const handleCreatePermit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerSctPermit(permitForm);
      setShowPermitModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setError(`Error al registrar permiso SICT: ${msg}`);
    }
  };

  const handleAcknowledgeAlert = async () => {
    if (!selectedLogId) return;
    try {
      await api.acknowledgeDriverLogAlert(selectedLogId, {
        notes: ackNotes,
        acknowledgedBy: userName,
      });
      setShowAcknowledgeModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setError(`Error al atender alerta: ${msg}`);
    }
  };

  return {
    activeTab,
    setActiveTab,
    loading,
    summary,
    error,
    setError,
    inspections,
    weightAudits,
    eldLogs,
    permits,
    loadData,
    handleCreateInspection,
    handleCreateWeightAudit,
    handleCreateEldLog,
    handleCreatePermit,
    handleAcknowledgeAlert,
  };
};
