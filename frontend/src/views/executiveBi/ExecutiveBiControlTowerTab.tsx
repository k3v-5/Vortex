import React from 'react';
import { CheckCircle2 } from 'lucide-react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { ControlTowerAlertDto, ExecutiveBiSummaryDto } from '../../types/modular-engine';
import { getSeverityBadge } from './ExecutiveBiBadges';

interface ExecutiveBiControlTowerTabProps {
  summary: ExecutiveBiSummaryDto | null;
  openResolveModal: (alert: ControlTowerAlertDto) => void;
}

export const ExecutiveBiControlTowerTab: React.FC<ExecutiveBiControlTowerTabProps> = ({
  summary,
  openResolveModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
        <div className="flex items-center justify-between mb-4">
          <div>
            <h2 className="text-lg font-semibold text-[color:var(--vtx-textPrimary)]">
              Alertas Operativas y de Seguridad en Tiempo Real
            </h2>
            <p className="text-xs text-[color:var(--vtx-textMuted)]">
              Monitoreo unificado de desviaciones de ruta, anomalías GPS Jammer, demoras OTD, exceso de tiempo en andén y riesgos fiscales
            </p>
          </div>
        </div>

        {summary && summary.activeAlerts.length === 0 ? (
          <div className="text-center py-12 text-[color:var(--vtx-textMuted)] bg-[color:var(--vtx-bgSubtle)] rounded-lg border border-dashed border-[color:var(--vtx-borderDefault)]">
            <CheckCircle2 className="w-12 h-12 text-[color:var(--vtx-semanticOkText)] mx-auto mb-3" />
            <p className="font-medium text-[color:var(--vtx-textSecondary)]">Torre de Control sin Alertas Activas</p>
          </div>
        ) : (
          <div className="divide-y divide-[color:var(--vtx-borderDefault)]">
            {summary?.activeAlerts.map((alert) => (
              <div
                key={alert.id}
                className="py-4 flex flex-col md:flex-row items-start md:items-center justify-between gap-4"
              >
                <div className="space-y-1">
                  <div className="flex items-center gap-2">
                    {getSeverityBadge(alert.severity)}
                    <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textSecondary)]">
                      {alert.category}
                    </span>
                    <span className="text-xs text-[color:var(--vtx-textMuted)]">
                      {new Date(alert.triggeredAtUtc).toLocaleTimeString([], {
                        hour: '2-digit',
                        minute: '2-digit',
                      })}
                    </span>
                  </div>
                  <h4 className="font-semibold text-[color:var(--vtx-textPrimary)] text-sm">{alert.title}</h4>
                  <p className="text-xs text-[color:var(--vtx-textSecondary)] max-w-3xl">{alert.description}</p>
                  {alert.relatedEntityId && (
                    <div className="text-xs text-[color:var(--vtx-textMuted)]">
                      
                      {t('Ref:')}{' '}
                      <span className="font-mono text-[color:var(--vtx-textSecondary)]">
                        {alert.relatedEntity} #{alert.relatedEntityId}
                      </span>
                    </div>
                  )}
                </div>

                <VortexButton
                  variant="secondary"
                  size="xs"
                  onClick={() => openResolveModal(alert)}
                >
                  <CheckCircle2 className="w-3.5 h-3.5 mr-1" />
                  Emitir Dictamen
                </VortexButton>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
};
