import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateAutomatedReportScheduleRequest,
  EnqueueAsyncReportRequest,
  CreateGraphicDashboardGroupRequest,
  CreateAnalyticsMetricRequest,
  ExecuteBiInsightQueryRequest,
  GraphicDashboardGroupDto,
  BusinessIntelligenceInsightQueryDto,
} from '../../types/modular-engine';

interface UseOperationsProps {
  dashboardGroups: GraphicDashboardGroupDto[];
  loadAllData: () => Promise<void>;
  showNotification: (type: 'ok' | 'error', text: string) => void;
  setLatestBiInsight: (insight: BusinessIntelligenceInsightQueryDto | null) => void;
}

export function useAutomatedReportsBiOperations({
  dashboardGroups,
  loadAllData,
  showNotification,
  setLatestBiInsight,
}: UseOperationsProps) {
  const [showScheduleModal, setShowScheduleModal] = useState<boolean>(false);
  const [showAsyncModal, setShowAsyncModal] = useState<boolean>(false);
  const [showGroupModal, setShowGroupModal] = useState<boolean>(false);
  const [showMetricModal, setShowMetricModal] = useState<boolean>(false);
  const [showBiQueryModal, setShowBiQueryModal] = useState<boolean>(false);

  const [newScheduleCode, setNewScheduleCode] = useState<string>('');
  const [newScheduleName, setNewScheduleName] = useState<string>('');
  const [newScheduleType, setNewScheduleType] = useState<string>('OPERATIVO');
  const [newScheduleFormat, setNewScheduleFormat] = useState<string>('EXCEL');
  const [newScheduleFreq, setNewScheduleFreq] = useState<string>('DIARIO');
  const [newScheduleTime, setNewScheduleTime] = useState<string>('');
  const [newScheduleEmail, setNewScheduleEmail] = useState<string>('');
  const [newScheduleDesc, setNewScheduleDesc] = useState<string>('');

  const [newAsyncIdentifier, setNewAsyncIdentifier] = useState<string>('');
  const [newAsyncTitle, setNewAsyncTitle] = useState<string>('');
  const [newAsyncUser, setNewAsyncUser] = useState<string>('');
  const [newAsyncFormat, setNewAsyncFormat] = useState<string>('EXCEL');

  const [newGroupCode, setNewGroupCode] = useState<string>('');
  const [newGroupName, setNewGroupName] = useState<string>('');
  const [newGroupArea, setNewGroupArea] = useState<string>('TRÁFICO');
  const [newGroupDesc, setNewGroupDesc] = useState<string>('');

  const [newMetricCode, setNewMetricCode] = useState<string>('');
  const [newMetricName, setNewMetricName] = useState<string>('');
  const [newMetricCat, setNewMetricCat] = useState<string>('OPERACIONES');
  const [newMetricFormula, setNewMetricFormula] = useState<string>('');
  const [newMetricUnit, setNewMetricUnit] = useState<string>('MXN/KM');
  const [newMetricTarget, setNewMetricTarget] = useState<string>('');

  const [biUserPrompt, setBiUserPrompt] = useState<string>('');
  const [biCategory, setBiCategory] = useState<string>('RENDIMIENTO_FLOTA');

  const handleCreateSchedule = async () => {
    if (!newScheduleCode || !newScheduleName || !newScheduleEmail) {
      showNotification('error', 'Código, nombre y correo del destinatario son obligatorios.');
      return;
    }

    try {
      const req: CreateAutomatedReportScheduleRequest = {
        scheduleCode: newScheduleCode.trim().toUpperCase(),
        reportName: newScheduleName.trim(),
        reportType: newScheduleType,
        exportFormat: newScheduleFormat,
        frequency: newScheduleFreq,
        executionTime: newScheduleTime,
        description: newScheduleDesc,
        recipients: [
          {
            recipientName: newScheduleEmail.trim(),
            emailAddress: newScheduleEmail.trim(),
            recipientType: 'TO',
          },
        ],
        filterParameters: [],
      };

      await api.automatedReportsBi.createSchedule(req);
      showNotification('ok', `Programación ${newScheduleCode} creada exitosamente.`);
      setShowScheduleModal(false);
      setNewScheduleCode('');
      setNewScheduleName('');
      setNewScheduleEmail('');
      setNewScheduleDesc('');
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar programación.';
      showNotification('error', msg);
    }
  };

  const handleTriggerSchedule = async (id: number) => {
    try {
      await api.automatedReportsBi.triggerSchedule(id);
      showNotification('ok', 'Reporte ejecutado y distribuido exitosamente.');
      await loadAllData();
    } catch {
      showNotification('error', 'Error al ejecutar reporte programado.');
    }
  };

  const handleDeleteSchedule = async (id: number) => {
    try {
      await api.automatedReportsBi.deleteSchedule(id);
      showNotification('ok', 'Programación eliminada del catálogo.');
      await loadAllData();
    } catch {
      showNotification('error', 'Error al eliminar programación.');
    }
  };

  const handleEnqueueAsync = async () => {
    if (!newAsyncIdentifier || !newAsyncTitle) {
      showNotification('error', 'El identificador y título son obligatorios.');
      return;
    }

    try {
      const req: EnqueueAsyncReportRequest = {
        reportIdentifier: newAsyncIdentifier.trim().toUpperCase(),
        reportTitle: newAsyncTitle.trim(),
        requestedByUsername: newAsyncUser.trim(),
        requestParametersJson: '',
        desiredFormat: newAsyncFormat,
      };

      const enqueued = await api.automatedReportsBi.enqueueAsyncReport(req);
      showNotification('ok', `Solicitud ${enqueued.requestFolio} encolada exitosamente.`);
      setShowAsyncModal(false);
      setNewAsyncIdentifier('');
      setNewAsyncTitle('');
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al encolar reporte.';
      showNotification('error', msg);
    }
  };

  const handleCancelAsync = async (id: number) => {
    try {
      await api.automatedReportsBi.cancelAsyncReport(id);
      showNotification('ok', 'Solicitud asíncrona cancelada.');
      await loadAllData();
    } catch {
      showNotification('error', 'No se pudo cancelar la solicitud.');
    }
  };

  const handleCreateGroup = async () => {
    if (!newGroupCode || !newGroupName) {
      showNotification('error', 'Código y nombre de grupo requeridos.');
      return;
    }

    try {
      const req: CreateGraphicDashboardGroupRequest = {
        groupCode: newGroupCode.trim().toUpperCase(),
        name: newGroupName.trim(),
        operationalArea: newGroupArea,
        description: newGroupDesc,
        displayOrder: dashboardGroups.length + 1,
      };

      await api.automatedReportsBi.createDashboardGroup(req);
      showNotification('ok', `Tablero ejecutivo ${newGroupCode} creado.`);
      setShowGroupModal(false);
      setNewGroupCode('');
      setNewGroupName('');
      setNewGroupDesc('');
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear tablero.';
      showNotification('error', msg);
    }
  };

  const handleCreateMetric = async () => {
    if (!newMetricCode || !newMetricName || !newMetricFormula) {
      showNotification('error', 'Código, nombre y fórmula son obligatorios.');
      return;
    }

    try {
      const req: CreateAnalyticsMetricRequest = {
        metricCode: newMetricCode.trim().toUpperCase(),
        name: newMetricName.trim(),
        businessCategory: newMetricCat,
        formulaExpression: newMetricFormula.trim(),
        unitOfMeasure: newMetricUnit.trim(),
        targetBenchmarkValue: parseFloat(newMetricTarget) || 0,
        warningThresholdValue: (parseFloat(newMetricTarget) || 0) * 1.15,
        criticalThresholdValue: (parseFloat(newMetricTarget) || 0) * 1.3,
      };

      await api.automatedReportsBi.createMetric(req);
      showNotification('ok', `Métrica ${newMetricCode} registrada exitosamente.`);
      setShowMetricModal(false);
      setNewMetricCode('');
      setNewMetricName('');
      setNewMetricFormula('');
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar métrica.';
      showNotification('error', msg);
    }
  };

  const handleExecuteBiQuery = async () => {
    if (!biUserPrompt || biUserPrompt.trim().length < 5) {
      showNotification('error', 'Ingrese una consulta analítica de al menos 5 caracteres.');
      return;
    }

    try {
      const req: ExecuteBiInsightQueryRequest = {
        userPrompt: biUserPrompt.trim(),
        analysisCategory: biCategory,
      };

      const res = await api.automatedReportsBi.executeBiQuery(req);
      setLatestBiInsight(res);
      showNotification('ok', `Análisis ${res.queryCode} completado en ${res.processingDurationMs}ms.`);
      setShowBiQueryModal(false);
      setBiUserPrompt('');
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al ejecutar análisis BI.';
      showNotification('error', msg);
    }
  };

  const handleRetryOutbox = async (id: number) => {
    try {
      await api.automatedReportsBi.retryNotification(id);
      showNotification('ok', 'Reintento de envío programado exitosamente.');
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al reintentar envío.';
      showNotification('error', msg);
    }
  };

  return {
    showScheduleModal,
    setShowScheduleModal,
    showAsyncModal,
    setShowAsyncModal,
    showGroupModal,
    setShowGroupModal,
    showMetricModal,
    setShowMetricModal,
    showBiQueryModal,
    setShowBiQueryModal,
    newScheduleCode,
    setNewScheduleCode,
    newScheduleName,
    setNewScheduleName,
    newScheduleType,
    setNewScheduleType,
    newScheduleFormat,
    setNewScheduleFormat,
    newScheduleFreq,
    setNewScheduleFreq,
    newScheduleTime,
    setNewScheduleTime,
    newScheduleEmail,
    setNewScheduleEmail,
    newScheduleDesc,
    setNewScheduleDesc,
    newAsyncIdentifier,
    setNewAsyncIdentifier,
    newAsyncTitle,
    setNewAsyncTitle,
    newAsyncUser,
    setNewAsyncUser,
    newAsyncFormat,
    setNewAsyncFormat,
    newGroupCode,
    setNewGroupCode,
    newGroupName,
    setNewGroupName,
    newGroupArea,
    setNewGroupArea,
    newGroupDesc,
    setNewGroupDesc,
    newMetricCode,
    setNewMetricCode,
    newMetricName,
    setNewMetricName,
    newMetricCat,
    setNewMetricCat,
    newMetricFormula,
    setNewMetricFormula,
    newMetricUnit,
    setNewMetricUnit,
    newMetricTarget,
    setNewMetricTarget,
    biUserPrompt,
    setBiUserPrompt,
    biCategory,
    setBiCategory,
    handleCreateSchedule,
    handleTriggerSchedule,
    handleDeleteSchedule,
    handleEnqueueAsync,
    handleCancelAsync,
    handleCreateGroup,
    handleCreateMetric,
    handleExecuteBiQuery,
    handleRetryOutbox,
  };
}
