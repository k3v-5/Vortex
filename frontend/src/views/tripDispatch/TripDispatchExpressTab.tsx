import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexDataTable,
  VortexDataTableColumn,
  VortexButton,
} from '../../components/vortex';
import { YardExpressDepartureDto } from '../../types/modular-engine';

interface TripDispatchExpressTabProps {
  expressDepartures: YardExpressDepartureDto[];
  onNewExpress: () => void;
  formatDateTime: (dateStr?: string | null) => string;
}

export const TripDispatchExpressTab: React.FC<TripDispatchExpressTabProps> = ({
  expressDepartures,
  onNewExpress,
  formatDateTime,
}) => {
  const expressColumns: VortexDataTableColumn<YardExpressDepartureDto>[] = [
    {
      header: 'Ticket Salida',
      render: (item) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{item.departureFolio}</span>
      ),
    },
    {
      header: 'Despacho',
      render: (item) => (
        <span className="font-mono text-[var(--vtx-textSecondary)]">{item.dispatchFolio}</span>
      ),
    },
    {
      header: 'Tracto / Remolque',
      render: (item) => (
        <span className="text-xs font-mono">
          {item.tractorUnitCode} / {item.trailerCode}
        </span>
      ),
    },
    {
      header: 'Operador',
      render: (item) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{item.driverFullName}</span>
      ),
    },
    {
      header: 'Odómetro (Km)',
      align: 'right',
      render: (item) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          {item.departureOdometerKm.toLocaleString()} km
        </span>
      ),
    },
    {
      header: 'Sello Verificado',
      align: 'center',
      render: (item) => (
        <span className="font-mono text-xs text-[var(--vtx-semanticOkText)] font-semibold">
          {item.securitySealNumber}
        </span>
      ),
    },
    {
      header: 'Oficial Caseta',
      render: (item) => <span className="text-xs text-[var(--vtx-textSecondary)]">{item.gateOfficerUser}</span>,
    },
    {
      header: 'Fecha Salida',
      render: (item) => (
        <span className="text-xs text-[var(--vtx-textMuted)] font-mono">
          {formatDateTime(item.departureTimestampUtc)}
        </span>
      ),
    },
  ];

  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">
            Salidas Express de Patio Registradas
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Salidas rápidas con validación y sello fiscal en caseta
          </p>
        </div>
        <VortexButton variant="primary" size="sm" onClick={onNewExpress}>
          <Plus className="w-3.5 h-3.5 mr-1 inline" />
          Nueva Salida Express
        </VortexButton>
      </div>

      <VortexDataTable
        columns={expressColumns}
        data={expressDepartures}
        emptyMessage="No hay salidas express registradas."
      />
    </div>
  );
};
