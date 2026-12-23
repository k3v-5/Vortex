import React from 'react';
import { PlusCircle } from 'lucide-react';
import {
  VortexBlockShell,
  VortexEmptyState,
  VortexDataTable,
  VortexStatusBadge,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { FleetEquipmentPlacementDto } from '../../types/modular-engine';

interface TrafficControlPlacementsTabProps {
  equipmentPlacements: FleetEquipmentPlacementDto[];
  onOpenPlacementModal: () => void;
  onUpdatePlacementStatus: (placementId: number, newStatus: string) => void;
}

export const TrafficControlPlacementsTab: React.FC<TrafficControlPlacementsTabProps> = ({
  equipmentPlacements,
  onOpenPlacementModal,
  onUpdatePlacementStatus,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title="Programación y Colocación de Equipos en Patios"
      subtitle="Posicionamiento previo de remolques y cajas secas en plantas y centros de distribución para carga."
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenPlacementModal}
          icon={PlusCircle}
        >
          Nueva Colocación
        </VortexButton>
      }
    >
      {equipmentPlacements.length === 0 ? (
        <VortexEmptyState
          title={t('No hay colocaciones registradas')}
          description="Programa la colocación de cajas o remolques en patios de clientes para optimizar tiempos."
        />
      ) : (
        <VortexDataTable<FleetEquipmentPlacementDto>
          data={equipmentPlacements}
          keyExtractor={(plc) => String(plc.id)}
          columns={[
            {
              header: 'Folio Colocación',
              key: 'placementFolio',
              render: (plc) => (
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{plc.placementFolio}</span>
              ),
            },
            {
              header: 'Cliente',
              key: 'customerName',
              render: (plc) => (
                <span className="font-medium text-[var(--vtx-textPrimary)]">{plc.customerName}</span>
              ),
            },
            {
              header: 'Patio Origen → Destino',
              key: 'originLocationName',
              render: (plc) => (
                <span className="text-xs text-[var(--vtx-textSecondary)]">
                  {plc.originLocationName} → <span className="font-semibold text-[var(--vtx-textPrimary)]">{plc.destinationLocationName}</span>
                </span>
              ),
            },
            {
              header: 'Tractor / Remolque',
              key: 'trailerCode',
              render: (plc) => (
                <div className="text-xs">
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{t('Remolque:')} {plc.trailerCode}</span>
                  <span className="text-[var(--vtx-textSecondary)] block">Tractor: {plc.unitCode || 'Sin tractor'}</span>
                </div>
              ),
            },
            {
              header: 'Fecha Cita Carga',
              key: 'targetLoadingDateUtc',
              render: (plc) => (
                <span className="text-xs text-[var(--vtx-textSecondary)]">
                  {new Date(plc.targetLoadingDateUtc).toLocaleString()}
                </span>
              ),
            },
            {
              header: 'Tarifa Maniobra',
              key: 'tariffAmount',
              render: (plc) => (
                <span className="font-mono text-xs">
                  ${plc.tariffAmount.toLocaleString()} {plc.currency}
                </span>
              ),
            },
            {
              header: 'Estatus',
              key: 'status',
              render: (plc) => (
                <VortexStatusBadge
                  status={plc.status}
                  labelOverride={plc.status}
                />
              ),
            },
            {
              header: 'Acciones',
              key: 'id',
              render: (plc) => (
                <div className="text-right">
                  {plc.status === 'PROGRAMADO' && (
                    <VortexButton
                      variant="secondary"
                      size="sm"
                      onClick={() => onUpdatePlacementStatus(plc.id, 'COLOCADO')}
                    >
                      Colocado
                    </VortexButton>
                  )}
                  {plc.status === 'COLOCADO' && (
                    <VortexButton
                      variant="secondary"
                      size="sm"
                      onClick={() => onUpdatePlacementStatus(plc.id, 'CARGADO')}
                    >
                      Cargado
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
