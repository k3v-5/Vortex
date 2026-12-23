import {
  Navigation,
  Thermometer,
  AlertTriangle,
  MapPin,
  ArrowRight,
  Eye,
} from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
  VortexCopyChip,
} from '../../components/vortex';
import { TripLogDto } from '../../types/modular-engine';

interface BuildTripColumnsParams {
  onViewDetail: (tripId: number) => void;
  onOpenCheckpointModal: (tripId: number) => void;
  onOpenObservationModal: (tripId: number) => void;
  onOpenDeviationModal: (tripId: number) => void;
  onConfirmLoad: (tripId: number) => void;
  onConfirmUnload: (tripId: number) => void;
  onOpenFinishModal: (trip: TripLogDto) => void;
  onOpenTruncateModal: (tripId: number) => void;
}

export function buildTripColumns({
  onViewDetail,
  onOpenCheckpointModal,
  onOpenObservationModal,
  onOpenDeviationModal,
  onConfirmLoad,
  onConfirmUnload,
  onOpenFinishModal,
  onOpenTruncateModal,
}: BuildTripColumnsParams): VortexDataTableColumn<TripLogDto>[] {
  return [
    {
      id: 'id',
      header: 'Viaje / Asignación',
      accessor: (trip) => (
        <div>
          <div className="flex items-center gap-2">
            <VortexCopyChip value={String(trip.id)} label={`#${trip.id}`} />
            <span className="text-[10px] text-[var(--vtx-textMuted)] font-normal">
              (Asig: #{trip.assignmentOrderId})
            </span>
          </div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] mt-0.5">
            {new Date(trip.plannedStartUtc).toLocaleDateString()}
          </div>
        </div>
      ),
    },
    {
      id: 'unit',
      header: 'Unidad & Remolque',
      accessor: (trip) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{trip.unitEconomicNumber}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">
            Placas: {trip.trailer1Plate || 'Sin remolque'} {trip.trailer2Plate ? `+ ${trip.trailer2Plate}` : ''}
          </div>
        </div>
      ),
    },
    {
      id: 'operator',
      header: 'Operador',
      accessor: (trip) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{trip.operatorName}</span>
      ),
    },
    {
      id: 'route',
      header: 'Ruta (Origen - Destino)',
      accessor: (trip) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{trip.routeName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] flex items-center gap-1">
            <span>{trip.originName}</span>
            <ArrowRight className="w-3 h-3 inline" />
            <span>{trip.destinationName}</span>
          </div>
        </div>
      ),
    },
    {
      id: 'odometer',
      header: 'Odómetro Actual',
      accessor: (trip) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">
            {(trip.currentOdometerKm ?? trip.initialOdometerKm).toLocaleString()} km
          </div>
          {trip.currentLocationDescription && (
            <div className="text-[10px] text-[var(--vtx-textMuted)] truncate max-w-[150px]">
              {trip.currentLocationDescription}
            </div>
          )}
        </div>
      ),
    },
    {
      id: 'temperature',
      header: 'Temperatura',
      accessor: (trip) =>
        trip.isRefrigerated ? (
          <div className="flex items-center gap-1.5">
            <Thermometer className={`w-4 h-4 ${trip.isTemperatureAlarmActive ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`} />
            <span className={`font-semibold ${trip.isTemperatureAlarmActive ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
              {trip.currentTemperatureCelsius !== undefined ? `${trip.currentTemperatureCelsius}°C` : 'N/D'}
            </span>
            {trip.reeferSetpointCelsius !== undefined && (
              <span className="text-[10px] text-[var(--vtx-textMuted)]">
                (SP: {trip.reeferSetpointCelsius}°C)
              </span>
            )}
          </div>
        ) : (
          <span className="text-[10px] text-[var(--vtx-textMuted)]">Carga Seca</span>
        ),
    },
    {
      id: 'status',
      header: 'Estatus',
      accessor: (trip) => <VortexStatusBadge status={trip.status} />,
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      accessor: (trip) => (
        <div className="flex items-center justify-end gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onViewDetail(trip.id)}
            icon={Eye}
            title="Ver Detalle Completo"
          />
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onOpenCheckpointModal(trip.id)}
            icon={MapPin}
            title="Registrar Escala / Checkpoint"
          />
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onOpenObservationModal(trip.id)}
            icon={AlertTriangle}
            title="Agregar Observación"
          />
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onOpenDeviationModal(trip.id)}
            icon={Navigation}
            title="Reportar Desvío de Ruta"
          />
          {trip.status === 'PROGRAMADO' && (
            <VortexButton variant="secondary" size="xs" onClick={() => onConfirmLoad(trip.id)}>
              Cargar
            </VortexButton>
          )}
          {trip.status === 'CARGANDO' && (
            <VortexButton variant="secondary" size="xs" onClick={() => onConfirmUnload(trip.id)}>
              Descargar
            </VortexButton>
          )}
          {trip.status !== 'FINALIZADO' && trip.status !== 'TRUNCADO' && (
            <>
              <VortexButton variant="secondary" size="xs" onClick={() => onOpenFinishModal(trip)}>
                Fin Ruta
              </VortexButton>
              <VortexButton variant="danger" size="xs" onClick={() => onOpenTruncateModal(trip.id)}>
                Truncar
              </VortexButton>
            </>
          )}
        </div>
      ),
    },
  ];
}
