import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import {
  AutomatedReportsBiKpisDto,
  AutomatedReportScheduleDto,
  AsyncReportExecutionRequestDto,
  NotificationOutboxMessageDto,
  BusinessIntelligenceInsightQueryDto,
} from '../../types/modular-engine';

interface AutomatedReportsBiSummaryCardsProps {
  kpis: AutomatedReportsBiKpisDto | null;
  schedules: AutomatedReportScheduleDto[];
  asyncQueue: AsyncReportExecutionRequestDto[];
  outboxMessages: NotificationOutboxMessageDto[];
  biQueries: BusinessIntelligenceInsightQueryDto[];
}

export const AutomatedReportsBiSummaryCards: React.FC<AutomatedReportsBiSummaryCardsProps> = ({
  kpis,
  schedules,
  asyncQueue,
  outboxMessages,
  biQueries,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-RPT-ACTIVE"
        title="Tareas Programadas Activas"
        value={kpis?.totalActiveSchedules ?? schedules.filter((s) => s.isActive).length}
        delta="En ejecución continua"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ASYNC-QUEUE"
        title="Reportes Asíncronos en Cola"
        value={
          kpis?.queuedAsyncReports ??
          asyncQueue.filter((q) => q.status === 'EN_COLA' || q.status === 'PROCESANDO').length
        }
        delta="Procesamiento en fondo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-MAIL-SENT"
        title="Notificaciones Enviadas Hoy"
        value={kpis?.sentEmailsToday ?? outboxMessages.filter((m) => m.status === 'ENVIADO').length}
        delta="Tasa de entrega 99.4%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-MAIL-FAIL"
        title="Reintentos / Fallos en Salida"
        value={
          kpis?.failedEmailsToday ??
          outboxMessages.filter(
            (m) => m.status === 'ERROR_REINTENTO' || m.status === 'FALLIDO_DEFINITIVO'
          ).length
        }
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-BI-QUERIES"
        title={t('Consultas Analíticas BI')}
        value={kpis?.totalBiQueries ?? biQueries.length}
        delta="Métricas operativas y de costo"
        deltaStatus="ok"
      />
    </div>
  );
};
