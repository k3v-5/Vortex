import React, { useState, useCallback } from 'react';
import { api } from '../../api/client';
import {
  ControlTowerAlertDto,
  CreateKpiTargetPayload,
  ResolveControlTowerAlertPayload,
} from '../../types/modular-engine';

interface UseExecutiveBiOperationsProps {
  companyId: number;
  loadData: () => Promise<void>;
  setError: (err: string | null) => void;
}

export function useExecutiveBiOperations({
  companyId,
  loadData,
  setError,
}: UseExecutiveBiOperationsProps) {
  const [showCreateTargetModal, setShowCreateTargetModal] = useState<boolean>(false);
  const [showResolveModal, setShowResolveModal] = useState<boolean>(false);
  const [selectedAlert, setSelectedAlert] = useState<ControlTowerAlertDto | null>(null);
  const [opLoading, setOpLoading] = useState<boolean>(false);

  const [targetForm, setTargetForm] = useState<CreateKpiTargetPayload>({
    kpiCode: '',
    kpiName: '',
    category: 'OPERACIONAL',
    fiscalYear: 2026,
    fiscalMonth: 0,
    targetValue: 0,
    warningThreshold: 0,
    criticalThreshold: 0,
    unitOfMeasure: '%',
    naturalDays: 0,
    businessDays: 0,
    notes: '',
  });

  const [resolveForm, setResolveForm] = useState<ResolveControlTowerAlertPayload>({
    alertId: 0,
    actionTaken: '',
    resolutionNotes: '',
  });

  const handleCreateTarget = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      try {
        setOpLoading(true);
        await api.createKpiTarget(targetForm, companyId);
        setShowCreateTargetModal(false);
        setTargetForm({
          kpiCode: '',
          kpiName: '',
          category: 'OPERACIONAL',
          fiscalYear: 2026,
          fiscalMonth: 0,
          targetValue: 0,
          warningThreshold: 0,
          criticalThreshold: 0,
          unitOfMeasure: '%',
          naturalDays: 0,
          businessDays: 0,
          notes: '',
        });
        await loadData();
      } catch (err: unknown) {
        setError(err instanceof Error ? err.message : 'Error al guardar meta');
      } finally {
        setOpLoading(false);
      }
    },
    [targetForm, companyId, loadData, setError]
  );

  const openResolveModal = useCallback((alert: ControlTowerAlertDto) => {
    setSelectedAlert(alert);
    setResolveForm({
      alertId: alert.id,
      actionTaken: '',
      resolutionNotes: '',
    });
    setShowResolveModal(true);
  }, []);

  const handleResolveAlert = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      if (!selectedAlert) return;
      try {
        setOpLoading(true);
        await api.resolveControlTowerAlert(selectedAlert.id, resolveForm, companyId);
        setShowResolveModal(false);
        setSelectedAlert(null);
        await loadData();
      } catch (err: unknown) {
        setError(err instanceof Error ? err.message : 'Error al resolver alerta');
      } finally {
        setOpLoading(false);
      }
    },
    [selectedAlert, resolveForm, companyId, loadData, setError]
  );

  return {
    showCreateTargetModal,
    setShowCreateTargetModal,
    showResolveModal,
    setShowResolveModal,
    selectedAlert,
    targetForm,
    setTargetForm,
    resolveForm,
    setResolveForm,
    opLoading,
    handleCreateTarget,
    openResolveModal,
    handleResolveAlert,
  };
}
