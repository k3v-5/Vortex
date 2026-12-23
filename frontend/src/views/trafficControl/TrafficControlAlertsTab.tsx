import React from 'react';
import { ShieldAlert, MapPin } from 'lucide-react';
import {
  VortexBlockShell,
  VortexEmptyState,
  VortexDataTable,
  VortexStatusBadge,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TripOperationalAlertDto } from '../../types/modular-engine';

interface TrafficControlAlertsTabProps {
  alerts: TripOperationalAlertDto[];
  onOpenAlertModal: () => void;
  onAcknowledgeAlert: (alertId: number) => void;
  onOpenResolveModal: (alertItem: TripOperationalAlertDto) => void;
}

export const TrafficControlAlertsTab: React.FC<TrafficControlAlertsTabProps> = ({
  alerts,
  onOpenAlertModal,
  onAcknowledgeAlert,
  onOpenResolveModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title="Panel Central de Alertas e Incidencias en Ruta"
      subtitle={t('Monitoreo de botones de pánico, desviaciones geocerca, excesos de velocidad y demoras operativas.')}
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenAlertModal}
          icon={ShieldAlert}
        >
          Detonar Alerta
        </VortexButton>
      }
    >
      {alerts.length === 0 ? (
        <VortexEmptyState
          title={t('No hay alertas registradas')}
          description="Todos los viajes operan en parámetros normales sin alertas activas."
        />
      ) : (
        <VortexDataTable<TripOperationalAlertDto>
          data={alerts}
          keyExtractor={(alt) => String(alt.id)}
          columns={[
            {
              header: 'Código / Fecha',
              key: 'alertCode',
              render: (alt) => (
                <div>
                  <span className="font-semibold text-[var(--vtx-textPrimary)] block font-mono">{alt.alertCode}</span>
                  <span className="text-xs text-[var(--vtx-textSecondary)]">
                    {new Date(alt.triggeredAtUtc).toLocaleTimeString()}
                  </span>
                </div>
              ),
            },
            {
              header: 'Viaje / Tractor',
              key: 'tripFolio',
              render: (alt) => (
                <div>
                  <span className="font-medium text-[var(--vtx-textPrimary)] block">{alt.tripFolio || 'Sin viaje'}</span>
                  <span className="text-xs text-[var(--vtx-textSecondary)]">Tractor: {alt.unitCode}</span>
                </div>
              ),
            },
            {
              header: 'Categoría',
              key: 'alertCategory',
              render: (alt) => <span className="text-xs font-semibold">{alt.alertCategory}</span>,
            },
            {
              header: 'Severidad',
              key: 'alertSeverity',
              render: (alt) => (
                <VortexStatusBadge
                  status={alt.alertSeverity}
                  labelOverride={alt.alertSeverity}
                />
              ),
            },
            {
              header: 'Descripción / Ubicación',
              key: 'description',
              render: (alt) => (
                <div className="text-xs max-w-xs">
                  <p className="text-[var(--vtx-textPrimary)] font-medium">{alt.description}</p>
                  <span className="text-[var(--vtx-textSecondary)] flex items-center gap-1 mt-0.5">
                    <MapPin className="w-3 h-3 text-[var(--vtx-semanticCryoText)]" />
                    {alt.location}
                  </span>
                </div>
              ),
            },
            {
              header: 'Atención',
              key: 'acknowledgedAtUtc',
              render: (alt) => (
                <div className="text-xs">
                  {alt.acknowledgedAtUtc ? (
                    <span className="text-[var(--vtx-semanticOkText)] font-medium">
                      Atendido ({alt.acknowledgedBy})
                    </span>
                  ) : (
                    <span className="text-[var(--vtx-semanticCritText)] font-semibold animate-pulse">Sin atender</span>
                  )}
                </div>
              ),
            },
            {
              header: 'Resolución',
              key: 'isResolved',
              render: (alt) => (
                <div className="text-xs">
                  {alt.isResolved ? (
                    <div>
                      <span className="text-[var(--vtx-semanticOkText)] font-semibold">Resuelta</span>
                      <span className="text-[var(--vtx-textSecondary)] block truncate max-w-xs">
                        {alt.resolutionNotes}
                      </span>
                    </div>
                  ) : (
                    <span className="text-[var(--vtx-semanticWarnText)] font-medium">{t('Abierta')}</span>
                  )}
                </div>
              ),
            },
            {
              header: 'Acciones',
              key: 'id',
              render: (alt) => (
                <div className="flex items-center justify-end gap-1">
                  {!alt.acknowledgedAtUtc && !alt.isResolved && (
                    <VortexButton
                      variant="secondary"
                      size="sm"
                      onClick={() => onAcknowledgeAlert(alt.id)}
                    >
                      Atender
                    </VortexButton>
                  )}
                  {!alt.isResolved && (
                    <VortexButton
                      variant="primary"
                      size="sm"
                      onClick={() => onOpenResolveModal(alt)}
                    >
                      
                      {t('Resolver')}
                    </VortexButton>
                  )}
                </div>
              ),
            },
          ]}
        />
      )}
    </VortexBlockShell>
  );
};
