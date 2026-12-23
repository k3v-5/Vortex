import React from 'react';
import {
  Navigation,
  RotateCcw,
  Route,
  Radio,
  Clock,
  ArrowRightLeft,
  Plus,
  RefreshCw,
  ShieldCheck,
  CheckCircle2,
  AlertCircle,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  useVortexTheme, useVortexI18n,
} from '../components/vortex';
import { DynamicBrowserGrid } from '../components/modular/DynamicBrowserGrid';
import { SpecializedDispatchSummaryCards } from './specializedDispatch/SpecializedDispatchSummaryCards';
import { SpecializedDispatchModals } from './specializedDispatch/SpecializedDispatchModals';
import { SpecializedDispatchTelemetryModals } from './specializedDispatch/SpecializedDispatchTelemetryModals';
import { useSpecializedDispatchState } from './specializedDispatch/useSpecializedDispatchState';
import { useSpecializedDispatchOperations } from './specializedDispatch/useSpecializedDispatchOperations';

export interface SpecializedDispatchFleetTelemetryViewProps {
  companyId?: number;
}

export const SpecializedDispatchFleetTelemetryView: React.FC<SpecializedDispatchFleetTelemetryViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useSpecializedDispatchState(initialCompanyId);
  const ops = useSpecializedDispatchOperations(state);

  const {
    companyId,
    activeTab,
    setActiveTab,
    loadingSummary,
    actionFeedback,
    setActionFeedback,
    summary,
    setShowDispatchModal,
    setShowReturnModal,
    setShowAuthorizeReturnModal,
    setShowSpecialRouteModal,
    setShowTelemetryModal,
    setShowReallocationModal,
    setShowRetentionHoldModal,
    setShowReleaseHoldModal,
  } = state;

  return (
    <VortexBlockShell
      blockId="blk-specializeddispatch"
      code="FLT-27"
      title={t('Despacho Especializado y Telemetría de Flota')}
      subtitle={t('Asignaciones agrupadas, logística inversa de retornos, compensación diesel y telemetría MyScania')}
      businessRulesKey="Fleet.SpecializedDispatch"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={ops.loadSummary}
            disabled={loadingSummary}
            className="flex items-center gap-1.5"
          >
            <RefreshCw className={`w-3.5 h-3.5 ${loadingSummary ? 'animate-spin' : ''}`} />
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {actionFeedback && (
          <div
            className="p-4 rounded-xl border flex items-center justify-between shadow-sm animate-in fade-in"
            style={{
              backgroundColor: actionFeedback.type === 'success' ? tokens.semanticOkBg : tokens.semanticCritBg,
              borderColor: actionFeedback.type === 'success' ? tokens.semanticOkBorder : tokens.semanticCritBorder,
              color: actionFeedback.type === 'success' ? tokens.semanticOkText : tokens.semanticCritText,
            }}
          >
            <div className="flex items-center gap-3">
              {actionFeedback.type === 'success' ? (
                <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
              ) : (
                <AlertCircle className="w-5 h-5 flex-shrink-0" />
              )}
              <span className="text-sm font-medium">{actionFeedback.message}</span>
            </div>
            <VortexButton
              size="sm"
              variant="ghost"
              onClick={() => setActionFeedback(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <SpecializedDispatchSummaryCards summary={summary} loading={loadingSummary} />

        <VortexBlockShell title={t('Centro de Operaciones y Monitoreo Logístico')} tokens={tokens}>
          <div className="p-4 border-b flex flex-col md:flex-row justify-between items-start md:items-center gap-4" style={{ borderColor: tokens.borderDefault }}>
            <VortexTabs
              activeTab={activeTab}
              onChange={setActiveTab}
              tokens={tokens}
              tabs={[
                { id: 'despacho_especializado', label: 'Despacho Especializado', icon: Navigation },
                { id: 'retornos_logistica_inversa', label: 'Retornos y Devoluciones', icon: RotateCcw },
                { id: 'rutas_especiales', label: 'Rutas Especiales', icon: Route },
                { id: 'myscania_telemetria', label: 'Telemetría MyScania', icon: Radio },
                { id: 'unidades_pendientes', label: 'Unidades en Patio', icon: Clock },
                { id: 'reasignacion_bases', label: 'Distribución por Base', icon: ArrowRightLeft },
              ]}
            />

            <div className="flex items-center gap-2">
              {activeTab === 'despacho_especializado' && (
                <VortexButton
                  variant="primary"
                  onClick={() => setShowDispatchModal(true)}
                  className="flex items-center gap-2"
                >
                  <Plus className="w-4 h-4" />
                  Nuevo Despacho
                </VortexButton>
              )}

              {activeTab === 'retornos_logistica_inversa' && (
                <div className="flex items-center gap-2">
                  <VortexButton
                    variant="secondary"
                    onClick={() => setShowAuthorizeReturnModal(true)}
                    className="flex items-center gap-2"
                  >
                    <ShieldCheck className="w-4 h-4" />
                    Autorizar Retorno
                  </VortexButton>
                  <VortexButton
                    variant="primary"
                    onClick={() => setShowReturnModal(true)}
                    className="flex items-center gap-2"
                  >
                    <Plus className="w-4 h-4" />
                    Crear Retorno
                  </VortexButton>
                </div>
              )}

              {activeTab === 'rutas_especiales' && (
                <VortexButton
                  variant="primary"
                  onClick={() => setShowSpecialRouteModal(true)}
                  className="flex items-center gap-2"
                >
                  <Plus className="w-4 h-4" />
                  Crear Ruta Especial
                </VortexButton>
              )}

              {activeTab === 'myscania_telemetria' && (
                <VortexButton
                  variant="primary"
                  onClick={() => setShowTelemetryModal(true)}
                  className="flex items-center gap-2"
                >
                  <Radio className="w-4 h-4" />
                  Sincronizar Telemetría
                </VortexButton>
              )}

              {activeTab === 'unidades_pendientes' && (
                <div className="flex items-center gap-2">
                  <VortexButton
                    variant="secondary"
                    onClick={() => setShowReleaseHoldModal(true)}
                    className="flex items-center gap-2"
                  >
                    <CheckCircle2 className="w-4 h-4" />
                    Liberar Unidad
                  </VortexButton>
                  <VortexButton
                    variant="primary"
                    onClick={() => setShowRetentionHoldModal(true)}
                    className="flex items-center gap-2"
                  >
                    <Plus className="w-4 h-4" />
                    Registrar Retención
                  </VortexButton>
                </div>
              )}

              {activeTab === 'reasignacion_bases' && (
                <VortexButton
                  variant="primary"
                  onClick={() => setShowReallocationModal(true)}
                  className="flex items-center gap-2"
                >
                  <ArrowRightLeft className="w-4 h-4" />
                  Reasignar Base
                </VortexButton>
              )}
            </div>
          </div>

          <div className="p-4">
            {activeTab === 'despacho_especializado' && (
              <div className="flex flex-col gap-4">
                <DynamicBrowserGrid
                  browserKey="retornos-operativos-grid"
                  companyId={companyId}
                />
              </div>
            )}

            {activeTab === 'retornos_logistica_inversa' && (
              <div className="flex flex-col gap-4">
                <DynamicBrowserGrid
                  browserKey="retornos-operativos-grid"
                  companyId={companyId}
                />
              </div>
            )}

            {activeTab === 'rutas_especiales' && (
              <div className="flex flex-col gap-4">
                <DynamicBrowserGrid
                  browserKey="rutas-especiales-grid"
                  companyId={companyId}
                />
              </div>
            )}

            {activeTab === 'myscania_telemetria' && (
              <div className="flex flex-col gap-4">
                <DynamicBrowserGrid
                  browserKey="monitoreo-myscania-grid"
                  companyId={companyId}
                />
              </div>
            )}

            {activeTab === 'unidades_pendientes' && (
              <div className="flex flex-col gap-4">
                <DynamicBrowserGrid
                  browserKey="unidades-no-liberadas-grid"
                  companyId={companyId}
                />
              </div>
            )}

            {activeTab === 'reasignacion_bases' && (
              <div className="flex flex-col gap-6">
                <div>
                  <h3 className="text-sm font-semibold mb-2" style={{ color: tokens.textPrimary }}>
                    Distribución de Flota por Base Operativa
                  </h3>
                  <DynamicBrowserGrid
                    browserKey="unidades-por-base-grid"
                    companyId={companyId}
                  />
                </div>

                <div className="pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
                  <h3 className="text-sm font-semibold mb-2" style={{ color: tokens.textPrimary }}>
                    Trazabilidad e Historial de Movimientos de Unidades
                  </h3>
                  <DynamicBrowserGrid
                    browserKey="trazabilidad-unidades-grid"
                    companyId={companyId}
                  />
                </div>
              </div>
            )}
          </div>
        </VortexBlockShell>

        <SpecializedDispatchModals state={state} ops={ops} />
        <SpecializedDispatchTelemetryModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};
