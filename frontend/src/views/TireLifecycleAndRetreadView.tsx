import React, { useEffect } from 'react';
import {
  Plus,
  Gauge,
  AlertTriangle,
  CheckCircle2,
  ShieldCheck,
  X,
  RefreshCw
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexErrorState, useVortexI18n
} from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import {
  useTireLifecycleAndRetreadState,
  useTireLifecycleAndRetreadOperations,
  TireLifecycleAndRetreadSummaryCards,
  TireLifecycleAndRetreadModals,
  TireLifecycleAndRetreadTabs
} from './tireLifecycleAndRetread';

export interface TireLifecycleAndRetreadViewProps {
  companyId?: number;
}

export const TireLifecycleAndRetreadView: React.FC<TireLifecycleAndRetreadViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId()
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  const state = useTireLifecycleAndRetreadState(initialCompanyId);
  const operations = useTireLifecycleAndRetreadOperations(state);

  const {
    metrics,
    loadingMetrics,
    errorMetrics,
    setErrorMetrics,
    actionSuccess,
    setActionSuccess,
    actionError,
    setActionError,
    refreshKey,
    setRefreshKey,
    setShowCreateModal,
    setShowInspectionModal,
    setShowDualCheckModal,
    setDualCheckResult
  } = state;

  const { loadMetrics } = operations;

  useEffect(() => {
    loadMetrics();
  }, [loadMetrics, refreshKey]);

  return (
    <VortexBlockShell
      blockId="blk-tirelifecycleandretread"
      code="MNT-08"
      title={t('Ciclo de Vida de Neumáticos y Renovado (Revitalizado)')}
      subtitle={t('Control Integral de Neumáticos · Medición Milimétrica NOM-012/SCT, Pareo Dual, Cascos y Órdenes de Renovado')}
      businessRulesKey="Maintenance.TireLifecycleAndRetread"
      showBusinessRules={true}
      headerExtra={
        <div className="flex flex-wrap items-center gap-3">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => {
              loadMetrics();
              setRefreshKey((prev) => prev + 1);
            }}
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => {
              setDualCheckResult(null);
              setShowDualCheckModal(true);
            }}
          >
            <ShieldCheck className="w-4 h-4 mr-1.5" />
            Validar Pareo Dual
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => setShowInspectionModal(true)}
          >
            <Gauge className="w-4 h-4 mr-1.5" />
            Inspección Técnica
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => setShowCreateModal(true)}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nuevo Neumático
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {actionSuccess && (
          <div
            className="p-3.5 rounded-lg flex items-center justify-between text-sm shadow-sm"
            style={{
              backgroundColor: tokens.semanticOkBg,
              borderColor: tokens.semanticOkBorder,
              color: tokens.semanticOkText,
              borderWidth: '1px'
            }}
          >
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-4 h-4 shrink-0" />
              <span>{actionSuccess}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setActionSuccess(null)} className="text-current opacity-70 hover:opacity-100 !p-1 !h-auto">
              <X className="w-4 h-4" />
            </VortexButton>
          </div>
        )}

        {actionError && (
          <VortexErrorState
            title={t('Error en Ciclo de Vida de Llantas')}
            message={actionError}
            onDismiss={() => setActionError(null)}
          />
        )}

        {errorMetrics && (
          <div
            className="p-3.5 rounded-lg flex items-center justify-between text-sm shadow-sm"
            style={{
              backgroundColor: tokens.semanticCritBg,
              borderColor: tokens.semanticCritBorder,
              color: tokens.semanticCritText,
              borderWidth: '1px'
            }}
          >
            <div className="flex items-center gap-2">
              <AlertTriangle className="w-4 h-4 shrink-0" />
              <span>{errorMetrics}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setErrorMetrics(null)} className="text-current opacity-70 hover:opacity-100 !p-1 !h-auto">
              <X className="w-4 h-4" />
            </VortexButton>
          </div>
        )}

        <TireLifecycleAndRetreadSummaryCards
          metrics={metrics}
          loading={loadingMetrics}
        />

        <TireLifecycleAndRetreadTabs state={state} />

        <TireLifecycleAndRetreadModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};

export default TireLifecycleAndRetreadView;
