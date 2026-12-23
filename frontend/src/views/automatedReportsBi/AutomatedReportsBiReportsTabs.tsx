import React from 'react';
import { Plus, Play, Trash2 } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  AutomatedReportScheduleDto,
  AsyncReportExecutionRequestDto,
  GraphicDashboardGroupDto,
} from '../../types/modular-engine';

interface ReportsTabsProps {
  activeTab: string;
  isDark: boolean;
  selectedCompanyId: number;
  loading: boolean;
  schedules: AutomatedReportScheduleDto[];
  asyncQueue: AsyncReportExecutionRequestDto[];
  dashboardGroups: GraphicDashboardGroupDto[];
  setShowScheduleModal: (show: boolean) => void;
  setShowAsyncModal: (show: boolean) => void;
  setShowGroupModal: (show: boolean) => void;
  handleTriggerSchedule: (id: number) => Promise<void>;
  handleDeleteSchedule: (id: number) => Promise<void>;
  handleCancelAsync: (id: number) => Promise<void>;
}

export const AutomatedReportsBiReportsTabs: React.FC<ReportsTabsProps> = ({
  activeTab,
  isDark,
  selectedCompanyId,
  loading,
  schedules,
  asyncQueue,
  dashboardGroups,
  setShowScheduleModal,
  setShowAsyncModal,
  setShowGroupModal,
  handleTriggerSchedule,
  handleDeleteSchedule,
  handleCancelAsync,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'schedules') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          code="BI-SCH-01"
          businessRulesKey="executive"
          title="Programaciones de Envío Recurrente"
          subtitle={t('Automatización de generación y distribución multicanal de reportes con filtros dinámicos.')}
          headerExtra={
            <VortexButton variant="primary" size="sm" onClick={() => setShowScheduleModal(true)}>
              <Plus className="w-4 h-4 mr-2" />
              Nueva Programación
            </VortexButton>
          }
        >
          {loading && schedules.length === 0 ? (
            <div className="p-8 text-center"><VortexSpinner /></div>
          ) : schedules.length === 0 ? (
            <div className="p-8 text-center text-[var(--vtx-textMuted)]">No hay programaciones registradas en el catálogo.</div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {schedules.map((sch) => (
                <div
                  key={sch.id}
                  className={`p-4 rounded-lg border transition-all ${
                    isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)] hover:border-[var(--vtx-borderStrong)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)] hover:border-[var(--vtx-borderDefault)]'
                  }`}
                >
                  <div className="flex items-start justify-between">
                    <div>
                      <span className="text-xs font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{sch.scheduleCode}</span>
                      <h3 className="font-semibold text-base mt-0.5 line-clamp-1">{sch.reportName}</h3>
                    </div>
                    <VortexStatusBadge
                      status={sch.status === 'ACTIVO' ? 'ON_TIME' : sch.status === 'PAUSADO' ? 'CUSTOMS_HOLD' : 'SLA_WARN'}
                      labelOverride={sch.status}
                    />
                  </div>
                  <div className="mt-3 space-y-1.5 text-xs text-[var(--vtx-textMuted)]">
                    <div className="flex justify-between">
                      <span>Tipo / Formato:</span>
                      <span className="font-medium text-[var(--vtx-textSecondary)]">{sch.reportType} • {sch.exportFormat}</span>
                    </div>
                    <div className="flex justify-between">
                      <span>Frecuencia / Hora:</span>
                      <span className="font-medium text-[var(--vtx-textSecondary)]">{sch.frequency} a las {sch.executionTime} UTC</span>
                    </div>
                    <div className="flex justify-between">
                      <span>Destinatarios:</span>
                      <span className="font-medium text-[var(--vtx-textSecondary)]">{sch.recipients?.length || 0} cuentas</span>
                    </div>
                    {sch.lastExecutionMessage && (
                      <p className="mt-2 text-xs italic bg-[var(--vtx-bgElevated)] p-1.5 rounded text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
                        {sch.lastExecutionMessage}
                      </p>
                    )}
                  </div>
                  <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between">
                    <VortexButton variant="ghost" size="sm" onClick={() => handleTriggerSchedule(sch.id)}>
                      <Play className="w-3.5 h-3.5 mr-1.5 text-[var(--vtx-semanticOkText)]" />
                      Ejecutar Ahora
                    </VortexButton>
                    <VortexButton
                      variant="danger"
                      size="xs"
                      onClick={() => handleDeleteSchedule(sch.id)}
                      className="flex items-center gap-1"
                    >
                      <Trash2 className="w-3.5 h-3.5" />
                      
                      {t('Eliminar')}
                    </VortexButton>
                  </div>
                </div>
              ))}
            </div>
          )}
        </VortexBlockShell>

        <VortexBlockShell
          code="BI-SCH-02"
          title={t('Explorador Detallado de Programaciones')}
          subtitle={t('Consulta tabular de tareas periódicas registradas en el sistema.')}
        >
          <DynamicBrowserGrid browserKey="reportes-automaticos-grid" companyId={selectedCompanyId} customTitle="Explorador de Programaciones Recurrentes" />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'async') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          code="BI-ASY-01"
          title={t('Bandeja de Ejecuciones Asíncronas en Fondo')}
          subtitle={t('Control de generación desatendida para reportes analíticos masivos con enlace de descarga.')}
          headerExtra={
            <VortexButton variant="primary" size="sm" onClick={() => setShowAsyncModal(true)}>
              <Plus className="w-4 h-4 mr-2" />
              Solicitar Reporte Asíncrono
            </VortexButton>
          }
        >
          {asyncQueue.length === 0 ? (
            <div className="p-8 text-center text-[var(--vtx-textMuted)]">No hay reportes en la cola de procesamiento.</div>
          ) : (
            <div className="space-y-3">
              {asyncQueue.map((item) => (
                <div
                  key={item.id}
                  className={`p-4 rounded-lg border flex flex-col md:flex-row md:items-center justify-between gap-4 ${
                    isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'
                  }`}
                >
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="text-xs font-mono font-semibold text-[var(--vtx-semanticWarnText)]">{item.requestFolio}</span>
                      <h4 className="font-semibold text-sm">{item.reportTitle}</h4>
                      <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">{item.desiredFormat}</span>
                    </div>
                    <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
                      Solicitado por: <span className="text-[var(--vtx-textSecondary)] font-medium">{item.requestedByUsername}</span> • Filas procesadas:{' '}
                      <span className="text-[var(--vtx-textSecondary)] font-medium">{item.totalRowsProcessed.toLocaleString()}</span>
                    </p>
                  </div>
                  <div className="flex items-center gap-3">
                    <VortexStatusBadge
                      status={item.status === 'COMPLETADO' ? 'ON_TIME' : item.status === 'EN_COLA' ? 'CRYO_LOCK' : item.status === 'CANCELADO' ? 'CUSTOMS_HOLD' : 'SLA_WARN'}
                      labelOverride={item.status}
                    />
                    {item.status === 'EN_COLA' && (
                      <VortexButton variant="ghost" size="sm" onClick={() => handleCancelAsync(item.id)}>
                        
                        {t('Cancelar')}
                      </VortexButton>
                    )}
                  </div>
                </div>
              ))}
            </div>
          )}
        </VortexBlockShell>

        <VortexBlockShell
          code="BI-ASY-02"
          title={t('Histórico de Solicitudes Asíncronas')}
          subtitle={t('Auditoría de ejecuciones en cola y descargas masivas.')}
        >
          <DynamicBrowserGrid browserKey="solicitudes-reportes-asincronos-grid" companyId={selectedCompanyId} customTitle="Bandeja de Reportes Asíncronos" />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'dashboards') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          code="BI-DSH-01"
          title="Tableros Ejecutivos de Visualización Dinámica"
          subtitle={t('Administración de grupos de indicadores visuales organizados por área operativa.')}
          headerExtra={
            <VortexButton variant="primary" size="sm" onClick={() => setShowGroupModal(true)}>
              <Plus className="w-4 h-4 mr-2" />
              Nuevo Grupo de Tablero
            </VortexButton>
          }
        >
          {dashboardGroups.length === 0 ? (
            <div className="p-8 text-center text-[var(--vtx-textMuted)]">No hay grupos de tableros registrados.</div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {dashboardGroups.map((grp) => (
                <div
                  key={grp.id}
                  className={`p-4 rounded-lg border ${isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'}`}
                >
                  <div className="flex items-center justify-between">
                    <span className="text-xs font-mono font-semibold text-[var(--vtx-semanticOkText)]">{grp.groupCode}</span>
                    <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] font-medium">
                      {grp.operationalArea}
                    </span>
                  </div>
                  <h3 className="font-semibold text-base mt-1">{grp.name}</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)] mt-1 line-clamp-2">{grp.description || 'Sin descripción adicional'}</p>
                  <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between text-xs text-[var(--vtx-textMuted)]">
                    <span>{grp.items?.length || 0} gráficas configuradas</span>
                    <span className="text-[var(--vtx-semanticCryoText)] font-medium">{t('Orden:')} {grp.displayOrder}</span>
                  </div>
                </div>
              ))}
            </div>
          )}
        </VortexBlockShell>

        <VortexBlockShell
          code="BI-DSH-02"
          title={t('Catálogo de Grupos de Tableros')}
          subtitle={t('Consulta de configuraciones de tableros gráficos.')}
        >
          <DynamicBrowserGrid browserKey="grupos-graficas-grid" companyId={selectedCompanyId} customTitle="Grupos de Tableros Ejecutivos" />
        </VortexBlockShell>
      </div>
    );
  }

  return null;
};
