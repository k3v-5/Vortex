import React from 'react';
import { MapPin } from 'lucide-react';
import {
  VortexBlockShell,
  VortexEmptyState,
  VortexDataTable,
  VortexCopyChip,
  VortexStatusBadge,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { MasterTrafficMonitoringItemDto } from '../../types/modular-engine';

interface TrafficControlMonitoringTabProps {
  monitoringItems: MasterTrafficMonitoringItemDto[];
  onOpenStatusModal: (item: MasterTrafficMonitoringItemDto) => void;
}

export const TrafficControlMonitoringTab: React.FC<TrafficControlMonitoringTabProps> = ({
  monitoringItems,
  onOpenStatusModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      businessRulesKey="fleet"
      title={t('Monitoreo en Tiempo Real de Flota en Tránsito')}
      subtitle={t('Itinerarios activos, avance porcentual, demoras calculadas y estados telemáticos reportados.')}
    >
      {monitoringItems.length === 0 ? (
        <VortexEmptyState
          title="No hay viajes activos en monitoreo"
          description="Actualmente no existen unidades con itinerario reportado en tránsito."
        />
      ) : (
        <VortexDataTable<MasterTrafficMonitoringItemDto>
          data={monitoringItems}
          keyExtractor={(item) => String(item.id)}
          columns={[
            {
              header: 'Folio / Viaje',
              key: 'tripFolio',
              render: (item) => (
                <div>
                  <div className="flex items-center gap-1">
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">{item.tripFolio}</span>
                    <VortexCopyChip value={item.tripFolio} />
                  </div>
                  {item.isPanicTriggered && (
                    <span className="inline-flex items-center px-2 py-0.5 mt-1 rounded text-xs font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] animate-pulse">
                      BOTÓN PÁNICO
                    </span>
                  )}
                </div>
              ),
            },
            {
              header: 'Cliente',
              key: 'customerName',
              render: (item) => <span className="text-[var(--vtx-textPrimary)]">{item.customerName}</span>,
            },
            {
              header: 'Origen → Destino',
              key: 'originCity',
              render: (item) => (
                <span className="text-xs text-[var(--vtx-textSecondary)]">
                  {item.originCity} → <span className="font-semibold text-[var(--vtx-textPrimary)]">{item.destinationCity}</span>
                </span>
              ),
            },
            {
              header: 'Unidad / Remolque',
              key: 'unitCode',
              render: (item) => (
                <div>
                  <span className="font-medium text-[var(--vtx-textPrimary)]">{item.unitCode}</span>
                  <span className="text-xs text-[var(--vtx-textSecondary)] block">{t('Remolque:')} {item.trailerCode}</span>
                </div>
              ),
            },
            {
              header: 'Operador',
              key: 'operatorName',
              render: (item) => (
                <div>
                  <span className="text-[var(--vtx-textPrimary)]">{item.operatorName}</span>
                  <span className="text-xs text-[var(--vtx-textSecondary)] block">{item.operatorPhone}</span>
                </div>
              ),
            },
            {
              header: 'Estatus',
              key: 'currentStatus',
              render: (item) => (
                <VortexStatusBadge
                  status={item.currentStatus}
                  labelOverride={item.currentStatus}
                />
              ),
            },
            {
              header: 'Retraso',
              key: 'delayMinutes',
              render: (item) =>
                item.delayMinutes > 0 ? (
                  <span className="text-xs font-semibold text-[var(--vtx-semanticCritText)]">+{item.delayMinutes} min</span>
                ) : (
                  <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium">A tiempo</span>
                ),
            },
            {
              header: 'Última Ubicación',
              key: 'lastReportLocation',
              render: (item) => (
                <div className="flex items-center gap-1 text-xs text-[var(--vtx-textSecondary)] max-w-xs truncate">
                  <MapPin className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)] shrink-0" />
                  <span>{item.lastReportLocation || 'Sin reporte reciente'}</span>
                </div>
              ),
            },
            {
              header: 'Avance',
              key: 'progressPercent',
              render: (item) => (
                <div className="w-24">
                  <div className="flex justify-between text-[10px] text-[var(--vtx-textSecondary)] mb-1">
                    <span>{item.progressPercent}%</span>
                  </div>
                  <div className="w-full bg-[var(--vtx-bgSubtle)] rounded-full h-1.5 overflow-hidden">
                    <div
                      className={`h-1.5 rounded-full ${
                        item.progressPercent >= 100
                          ? 'bg-[var(--vtx-semanticOkText)]'
                          : item.isLate
                          ? 'bg-[var(--vtx-semanticWarnText)]'
                          : 'bg-[var(--vtx-accentPrimary)]'
                      }`}
                      style={{ width: `${Math.min(item.progressPercent, 100)}%` }}
                    />
                  </div>
                </div>
              ),
            },
            {
              header: 'Acciones',
              key: 'id',
              render: (item) => (
                <div className="text-right">
                  <VortexButton
                    variant="ghost"
                    size="sm"
                    onClick={() => onOpenStatusModal(item)}
                  >
                    
                    {t('Actualizar')}
                  </VortexButton>
                </div>
              ),
            },
          ]}
        />
      )}
    </VortexBlockShell>
  );
};
