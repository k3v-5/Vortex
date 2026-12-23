import { VortexDataTableColumn } from '../../components/vortex';
import { RouteSubSegmentDto, RouteTransitTimeMatrixDto } from '../../types/modular-engine';

export const getSubsegmentColumns = (): VortexDataTableColumn<RouteSubSegmentDto>[] => [
  {
    id: 'sequenceOrder',
    header: 'Sec',
    accessor: 'sequenceOrder',
    className: 'font-bold text-[var(--vtx-textMuted)] w-12',
  },
  {
    id: 'segmentCode',
    header: 'Código',
    accessor: 'segmentCode',
    render: (s: RouteSubSegmentDto) => <span className="font-mono text-[var(--vtx-semanticCryoText)] font-semibold">{s.segmentCode}</span>,
  },
  {
    id: 'points',
    header: 'Origen → Destino',
    render: (s: RouteSubSegmentDto) => <span className="text-[var(--vtx-textPrimary)] font-medium">{s.originPointName} → {s.destinationPointName}</span>,
  },
  {
    id: 'highway',
    header: 'Carretera',
    render: (s: RouteSubSegmentDto) => <span className="text-[var(--vtx-textMuted)]">{s.highwayName} ({s.roadType})</span>,
  },
  {
    id: 'distanceKm',
    header: 'Km',
    accessor: 'distanceKm',
    className: 'text-right font-mono text-[var(--vtx-textSecondary)]',
  },
  {
    id: 'duration',
    header: 'Duración',
    render: (s: RouteSubSegmentDto) => <span className="font-mono text-[var(--vtx-textSecondary)]">{s.estimatedDurationMinutes} min</span>,
    className: 'text-right',
  },
  {
    id: 'tollCost',
    header: 'Peaje',
    render: (s: RouteSubSegmentDto) => <span className="font-mono text-[var(--vtx-semanticOkText)] font-semibold">${s.tollCost.toLocaleString()}</span>,
    className: 'text-right',
  },
  {
    id: 'speed',
    header: 'Velocidad Máx',
    render: (s: RouteSubSegmentDto) => <span className="font-mono text-[var(--vtx-textSecondary)]">{s.maxAllowedSpeedKmH} km/h</span>,
    className: 'text-center',
  },
];

export const getTransitTimeColumns = (): VortexDataTableColumn<RouteTransitTimeMatrixDto>[] => [
  {
    id: 'vehicleConfigurationType',
    header: 'Configuración Vehicular',
    accessor: 'vehicleConfigurationType',
    className: 'font-bold text-[var(--vtx-textPrimary)]',
  },
  {
    id: 'cargoType',
    header: 'Tipo Carga',
    accessor: 'cargoType',
    className: 'text-[var(--vtx-textSecondary)]',
  },
  {
    id: 'transitHours',
    header: 'Rango Horas',
    render: (t: RouteTransitTimeMatrixDto) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{t.minTransitHours}h - {t.maxTransitHours}h</span>,
    className: 'text-right',
  },
  {
    id: 'maxSpeed',
    header: 'Velocidad Carretera',
    render: (t: RouteTransitTimeMatrixDto) => <span className="font-mono text-[var(--vtx-textSecondary)]">{t.maxSpeedHighwayKmH} km/h</span>,
    className: 'text-center',
  },
  {
    id: 'maxContinuous',
    header: 'Manejo Continuo',
    render: (t: RouteTransitTimeMatrixDto) => <span className="font-mono text-[var(--vtx-textSecondary)]">{t.maxContinuousDrivingHours} hrs</span>,
    className: 'text-center',
  },
  {
    id: 'restMinutes',
    header: 'Descanso',
    render: (t: RouteTransitTimeMatrixDto) => <span className="font-mono text-[var(--vtx-textSecondary)]">{t.mandatoryRestMinutes} min</span>,
    className: 'text-center',
  },
  {
    id: 'nightDriving',
    header: 'Conducción Nocturna',
    render: (t: RouteTransitTimeMatrixDto) => t.nightDrivingAllowed ? (
      <span className="text-[var(--vtx-semanticOkText)] font-medium">Autorizada</span>
    ) : (
      <span className="text-[var(--vtx-semanticCritText)] font-semibold">Prohibida ({t.restrictedHoursStart}-{t.restrictedHoursEnd})</span>
    ),
    className: 'text-center',
  },
];
