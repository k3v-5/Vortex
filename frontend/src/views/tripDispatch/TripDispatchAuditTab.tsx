import React from 'react';
import {
  VortexDataTable,
  VortexDataTableColumn,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  TripDispatchAuthorizationDto,
  TripRouteStretchLogDto,
  TripDispatchStatusEnum,
} from '../../types/modular-engine';

interface TripDispatchAuditTabProps {
  dispatches: TripDispatchAuthorizationDto[];
  onAddStretch: (disp: TripDispatchAuthorizationDto) => void;
  onCheckpoint: (stretch: TripRouteStretchLogDto) => void;
  getStatusBadge: (status: TripDispatchStatusEnum) => React.ReactNode;
  formatDateTime: (dateStr?: string | null) => string;
}

export const TripDispatchAuditTab: React.FC<TripDispatchAuditTabProps> = ({
  dispatches,
  onAddStretch,
  onCheckpoint,
  getStatusBadge,
  formatDateTime,
}) => {
  const { t } = useVortexI18n();
  const stretchesColumns: VortexDataTableColumn<TripRouteStretchLogDto>[] = [
    {
      header: '#',
      render: (s) => <span className="font-bold">{s.stretchOrder}</span>,
    },
    {
      header: 'Tramo (Origen → Destino)',
      render: (s) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          {s.originLocationName} → {s.destinationLocationName}
        </span>
      ),
    },
    {
      header: 'Distancia',
      align: 'right',
      render: (s) => <span className="font-mono">{s.distanceKm} km</span>,
    },
    {
      header: 'Tiempo Estimado',
      align: 'right',
      render: (s) => <span className="font-mono">{s.estimatedHours} hrs</span>,
    },
    {
      header: 'Tipo Vía',
      align: 'center',
      render: (s) =>
        s.isTollHighway ? (
          <span className="text-[var(--vtx-semanticCryoText)] font-semibold">Cuota</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">Libre</span>
        ),
    },
    {
      header: 'Llegada Checkpoint',
      render: (s) =>
        s.checkpointArrivalUtc ? (
          <span className="text-[var(--vtx-semanticOkText)] font-semibold font-mono">
            {formatDateTime(s.checkpointArrivalUtc)}
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">{t('Pendiente')}</span>
        ),
    },
    {
      header: 'Acción',
      align: 'right',
      render: (s) =>
        !s.checkpointArrivalUtc ? (
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => onCheckpoint(s)}
          >
            Check In
          </VortexButton>
        ) : null,
    },
  ];

  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">
            Auditoría de Retrasos y Trazabilidad de Tramos
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Monitoreo de checkpoints en ruta, autopistas de cuota y tiempos de tránsito
          </p>
        </div>
      </div>

      <div className="space-y-4">
        {dispatches.map((disp) => (
          <div key={disp.id} className="p-4 border rounded-xl bg-[var(--vtx-bgElevated)] space-y-3">
            <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2">
              <div className="flex items-center gap-2">
                <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)] text-base">
                  {disp.dispatchFolio}
                </span>
                <span className="text-xs text-[var(--vtx-textMuted)]">|</span>
                <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
                  {disp.routeOrigin} → {disp.routeDestination}
                </span>
              </div>
              <div className="flex items-center gap-2">
                {getStatusBadge(disp.status)}
                <VortexButton
                  variant="primary"
                  size="xs"
                  onClick={() => onAddStretch(disp)}
                >
                  + Agregar Tramo
                </VortexButton>
              </div>
            </div>

            <VortexDataTable
              columns={stretchesColumns}
              data={disp.stretches || []}
              emptyMessage="No hay tramos registrados para este viaje aún."
            />
          </div>
        ))}
      </div>
    </div>
  );
};
