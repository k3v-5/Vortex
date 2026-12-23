import {
  VortexButton,
  VortexDataTableColumn
} from '../../components/vortex';
import {
  ClientCommercialRouteDto,
  RouteLegExecutionLogDto,
  RouteLegSequenceDto,
  RouteBillingType,
  RouteExecutionStatus,
} from '../../types/modular-engine';

export const getBillingTypeLabel = (bt: RouteBillingType) => {
  switch (bt) {
    case RouteBillingType.PerKilometer: return 'Por Kilómetro Recorrido';
    case RouteBillingType.PerTrip: return 'Tarifa Fija por Vuelta';
    case RouteBillingType.PerPassenger: return 'Por Pasajero Transportado';
    case RouteBillingType.FlatRateCircuits: return 'Circuito Abono Mensual';
    default: return 'No especificado';
  }
};

export const billingTypeOptions = [
  { value: String(RouteBillingType.PerKilometer), label: 'Por Kilómetro Recorrido' },
  { value: String(RouteBillingType.PerTrip), label: 'Tarifa Fija por Vuelta / Viaje' },
  { value: String(RouteBillingType.PerPassenger), label: 'Por Pasajero Transportado' },
  { value: String(RouteBillingType.FlatRateCircuits), label: 'Circuito Abono Mensual' },
];

export const getCommercialColumns = (
  onEditCommercial: (c: ClientCommercialRouteDto) => void
): VortexDataTableColumn<ClientCommercialRouteDto>[] => [
  {
    id: 'agreementFolio',
    header: 'Folio Convenio',
    accessor: 'agreementFolio',
    render: (c: ClientCommercialRouteDto) => <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{c.agreementFolio}</span>,
  },
  {
    id: 'customerName',
    header: 'Cliente / Planta',
    accessor: 'customerName',
    render: (c: ClientCommercialRouteDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{c.customerName}</span>,
  },
  {
    id: 'route',
    header: 'Ruta Asignada',
    render: (c: ClientCommercialRouteDto) => (
      <span className="text-[var(--vtx-textSecondary)]">
        <span className="font-semibold">{c.routeCode}</span> - {c.routeName}
      </span>
    ),
  },
  {
    id: 'billingType',
    header: 'Esquema Cobro',
    render: (c: ClientCommercialRouteDto) => (
      <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
        {getBillingTypeLabel(c.billingType)}
      </span>
    ),
  },
  {
    id: 'rates',
    header: 'Tarifas Pactadas',
    render: (c: ClientCommercialRouteDto) => (
      <span className="font-mono text-xs">
        {c.ratePerKm > 0 && <span className="block">${c.ratePerKm.toFixed(2)} / km</span>}
        {c.ratePerTrip > 0 && <span className="block">${c.ratePerTrip.toFixed(2)} / viaje</span>}
        {c.ratePerPassenger > 0 && <span className="block">${c.ratePerPassenger.toFixed(2)} / pasajero</span>}
      </span>
    ),
  },
  {
    id: 'validity',
    header: 'Vigencia',
    render: (c: ClientCommercialRouteDto) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">
        <span>{c.effectiveStartDateUtc.substring(0, 10)}</span>
        <span className="mx-1">➔</span>
        <span>{c.effectiveEndDateUtc.substring(0, 10)}</span>
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estado',
    render: (c: ClientCommercialRouteDto) => (
      c.isActive ? (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">Vigente</span>
      ) : (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">Inactivo</span>
      )
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    render: (c: ClientCommercialRouteDto) => (
      <VortexButton
        size="xs"
        onClick={() => onEditCommercial(c)}
      >
        Editar
      </VortexButton>
    ),
    className: 'text-center',
  },
];

export const getExecutionColumns = (): VortexDataTableColumn<RouteLegExecutionLogDto>[] => [
  {
    id: 'tripFolio',
    header: 'Folio Viaje',
    accessor: 'tripFolio',
    render: (log: RouteLegExecutionLogDto) => <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{log.tripFolio}</span>,
  },
  {
    id: 'legName',
    header: 'Tramo Carretero',
    accessor: 'legName',
    render: (log: RouteLegExecutionLogDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{log.legName}</span>,
  },
  {
    id: 'driver',
    header: 'Operador / Unidad',
    render: (log: RouteLegExecutionLogDto) => (
      <span className="text-[var(--vtx-textSecondary)]">
        <span className="font-semibold">{log.driverName}</span>
        <span className="text-[var(--vtx-textMuted)] block text-xs">Eco: {log.vehicleEconomicNumber}</span>
      </span>
    ),
  },
  {
    id: 'recordedDistanceKm',
    header: 'Km Registrados',
    accessor: 'recordedDistanceKm',
    render: (log: RouteLegExecutionLogDto) => <span className="font-mono font-semibold text-[var(--vtx-textSecondary)]">{log.recordedDistanceKm} km</span>,
  },
  {
    id: 'fuel',
    header: 'Combustible / Eficiencia',
    render: (log: RouteLegExecutionLogDto) => (
      <span className="text-xs">
        <span>{log.fuelConsumedLiters} L</span>
        <span className="font-semibold text-[var(--vtx-semanticCryoText)] block">{log.calculatedEfficiencyKmpl} km/l</span>
      </span>
    ),
  },
  {
    id: 'executionStatus',
    header: 'Estado Ejecución',
    render: (log: RouteLegExecutionLogDto) => (
      log.executionStatus === RouteExecutionStatus.CompletedWithDeviation ? (
        <span className="px-2 py-0.5 rounded text-xs font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
          Desvío Detectado
        </span>
      ) : log.executionStatus === RouteExecutionStatus.CompletedNormal ? (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          Normal
        </span>
      ) : (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
          En Tránsito
        </span>
      )
    ),
  },
  {
    id: 'deviationReason',
    header: 'Motivo Desvío',
    accessor: 'deviationReason',
    render: (log: RouteLegExecutionLogDto) => <span className="text-xs text-[var(--vtx-textMuted)]">{log.deviationReason || 'N/A'}</span>,
  },
  {
    id: 'sha256',
    header: 'Firma Control',
    render: (log: RouteLegExecutionLogDto) => (
      <span className="font-mono text-[11px] text-[var(--vtx-textMuted)]" title={log.logSignatureSha256}>
        {log.logSignatureSha256 ? `${log.logSignatureSha256.substring(0, 10)}...` : 'Sin sellar'}
      </span>
    ),
  },
];

export const getSequenceColumns = (): VortexDataTableColumn<RouteLegSequenceDto>[] => [
  {
    id: 'order',
    header: 'Orden',
    render: (_s: RouteLegSequenceDto, idx?: number) => <span className="font-bold font-mono">{(idx ?? 0) + 1}</span>,
  },
  {
    id: 'legCode',
    header: 'Código Tramo',
    accessor: 'legCode',
    render: (s: RouteLegSequenceDto) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{s.legCode}</span>,
  },
  {
    id: 'legName',
    header: 'Nombre Tramo',
    accessor: 'legName',
    render: (s: RouteLegSequenceDto) => <span>{s.legName}</span>,
  },
  {
    id: 'cumulativeDistanceKm',
    header: 'Km Acumulados',
    accessor: 'cumulativeDistanceKm',
    render: (s: RouteLegSequenceDto) => <span className="font-mono font-semibold">{s.cumulativeDistanceKm} km</span>,
  },
  {
    id: 'duration',
    header: 'Duración (min)',
    render: (s: RouteLegSequenceDto) => <span>{s.estimatedLegDurationMinutes}m</span>,
  },
  {
    id: 'isMandatoryLeg',
    header: 'Obligatorio',
    render: (s: RouteLegSequenceDto) => (
      <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] font-semibold">
        {s.isMandatoryLeg ? 'Sí' : 'Opcional'}
      </span>
    ),
  },
];
