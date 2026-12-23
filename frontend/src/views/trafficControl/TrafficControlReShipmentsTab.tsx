import React from 'react';
import { PlusCircle } from 'lucide-react';
import {
  VortexBlockShell,
  VortexEmptyState,
  VortexDataTable,
  VortexStatusBadge,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TripReShipmentConfigurationDto } from '../../types/modular-engine';

interface TrafficControlReShipmentsTabProps {
  reShipments: TripReShipmentConfigurationDto[];
  onOpenReShipmentModal: () => void;
  onOpenCompleteModal: (item: TripReShipmentConfigurationDto) => void;
}

export const TrafficControlReShipmentsTab: React.FC<TrafficControlReShipmentsTabProps> = ({
  reShipments,
  onOpenReShipmentModal,
  onOpenCompleteModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Configuración y Autorización de Reembarques (Transbordos)')}
      subtitle={t('Gestión controlada de transferencia de carga entre unidades de flota por incidencias o logística.')}
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenReShipmentModal}
          icon={PlusCircle}
        >
          Programar Reembarque
        </VortexButton>
      }
    >
      {reShipments.length === 0 ? (
        <VortexEmptyState
          title="No hay reembarques registrados"
          description="Programa transferencias de mercancía entre tractocamiones ante fallas o relevos."
        />
      ) : (
        <VortexDataTable<TripReShipmentConfigurationDto>
          data={reShipments}
          keyExtractor={(reship) => String(reship.id)}
          columns={[
            {
              header: 'Folio Reembarque',
              key: 'folio',
              render: (reship) => (
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{reship.folio}</span>
              ),
            },
            {
              header: 'Viaje Origen → Destino',
              key: 'originalTripFolio',
              render: (reship) => (
                <div className="text-xs">
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{reship.originalTripFolio}</span>
                  {reship.newTripFolio && (
                    <span className="text-[var(--vtx-semanticOkText)] block font-semibold">→ {reship.newTripFolio}</span>
                  )}
                </div>
              ),
            },
            {
              header: 'Unidad Emisora → Receptora',
              key: 'originUnitCode',
              render: (reship) => (
                <span className="text-sm font-medium">
                  <span className="text-[var(--vtx-semanticCritText)]">{reship.originUnitCode}</span> →{' '}
                  <span className="text-[var(--vtx-semanticOkText)]">{reship.targetUnitCode}</span>
                </span>
              ),
            },
            {
              header: 'Terminal / Patio',
              key: 'transferTerminal',
              render: (reship) => (
                <span className="text-xs text-[var(--vtx-textSecondary)]">{reship.transferTerminal}</span>
              ),
            },
            {
              header: 'Carga (Tarimas / Ton)',
              key: 'transferredPalletsCount',
              render: (reship) => (
                <div className="text-xs">
                  <span className="font-medium text-[var(--vtx-textPrimary)]">
                    {reship.transferredPalletsCount} tarimas
                  </span>
                  <span className="text-[var(--vtx-textSecondary)] block">
                    {reship.transferredWeightTons} Tons
                  </span>
                </div>
              ),
            },
            {
              header: 'Motivo',
              key: 'transferReason',
              render: (reship) => <span className="text-xs">{reship.transferReason}</span>,
            },
            {
              header: 'Autorizado Por',
              key: 'authorizedBy',
              render: (reship) => (
                <span className="text-xs text-[var(--vtx-textSecondary)]">{reship.authorizedBy}</span>
              ),
            },
            {
              header: 'Estatus',
              key: 'status',
              render: (reship) => (
                <VortexStatusBadge
                  status={reship.status}
                  labelOverride={reship.status}
                />
              ),
            },
            {
              header: 'Acciones',
              key: 'id',
              render: (reship) => (
                <div className="text-right">
                  {reship.status !== 'COMPLETADO' && (
                    <VortexButton
                      variant="secondary"
                      size="sm"
                      onClick={() => onOpenCompleteModal(reship)}
                    >
                      Finalizar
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
