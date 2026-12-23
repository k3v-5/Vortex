import React, { useMemo } from 'react';
import { Eye } from 'lucide-react';
import {
  VortexDataTable,
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { TripTrackingControlMasterDto } from '../../types/modular-engine';

export interface TripTrackingTripsTabProps {
  trips: TripTrackingControlMasterDto[];
  onOpenDetail: (trip: TripTrackingControlMasterDto) => void;
}

export const TripTrackingTripsTab: React.FC<TripTrackingTripsTabProps> = ({
  trips,
  onOpenDetail,
}) => {
  const { t } = useVortexI18n();
  const tripsColumns = useMemo<VortexDataTableColumn<TripTrackingControlMasterDto>[]>(
    () => [
      {
        header: 'Folio',
        render: (trip) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{trip.folio}</span>,
      },
      {
        header: 'Orden',
        render: (trip) => (
          <span className="font-mono text-[var(--vtx-textSecondary)]">{trip.assignmentOrderFolio}</span>
        ),
      },
      {
        header: 'Operador',
        render: (trip) => (
          <span className="font-medium text-[var(--vtx-textPrimary)]">{trip.employeeFullName}</span>
        ),
      },
      {
        header: 'Tracto',
        render: (trip) => (
          <span className="font-mono text-[var(--vtx-textSecondary)]">{trip.vehicleEconomicNumber}</span>
        ),
      },
      {
        header: 'Origen / Destino',
        render: (trip) => (
          <span className="text-[var(--vtx-textSecondary)]">
            {trip.originCity} → {trip.destinationCity}
          </span>
        ),
      },
      {
        header: 'Distancia',
        align: 'right',
        render: (trip) => (
          <span className="font-mono">
            {trip.coveredDistanceKm} / {trip.totalDistanceKm} km
          </span>
        ),
      },
      {
        header: 'Retraso',
        align: 'center',
        render: (trip) => (
          <span
            className={`font-bold ${trip.delayMinutes > 0 ? 'text-[var(--vtx-semanticWarnText)]' : 'text-[var(--vtx-semanticOkText)]'}`}
          >
            {trip.delayMinutes} min
          </span>
        ),
      },
      {
        header: 'Riesgo',
        align: 'center',
        render: (trip) => (
          <span
            className={`px-2 py-0.5 rounded text-[10px] font-bold ${
              trip.securityRiskLevel === 3
                ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
                : trip.securityRiskLevel === 2
                ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
            }`}
          >
            
            {t('Nivel')} {trip.securityRiskLevel}
          </span>
        ),
      },
      {
        header: 'Estatus',
        align: 'center',
        render: (trip) => (
          <VortexStatusBadge
            status={
              trip.status === 'Concluido'
                ? 'ACTIVE'
                : trip.status === 'AlertaCritica'
                ? 'ERROR'
                : 'INFO'
            }
            labelOverride={trip.status}
          />
        ),
      },
      {
        header: 'Acciones',
        align: 'center',
        render: (trip) => (
          <VortexButton
            size="xs"
            variant="ghost"
            onClick={() => onOpenDetail(trip)}
            title="Ver detalle"
            icon={Eye}
          />
        ),
      },
    ],
    [onOpenDetail]
  );

  return (
    <div className="mt-6">
      <VortexDataTable
        data={trips}
        columns={tripsColumns}
        emptyMessage="No hay bitácoras de seguimiento activas."
      />
    </div>
  );
};
