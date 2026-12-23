import {
  VortexButton,
  VortexDataTableColumn
} from '../../components/vortex';
import {
  MasterRouteDto,
  RouteLegDto,
  RouteCategory,
} from '../../types/modular-engine';

export * from './routePlanningSecondaryColumns';

export const getRouteCategoryBadge = (cat: RouteCategory) => {
  switch (cat) {
    case RouteCategory.Highway:
      return <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">Carretera Federal</span>;
    case RouteCategory.UrbanShuttle:
      return <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">Shuttle Urbano</span>;
    case RouteCategory.IndustrialStaff:
      return <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">Personal Maquila</span>;
    case RouteCategory.DedicatedClient:
      return <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">Cliente Dedicado</span>;
    default:
      return <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">Estándar</span>;
  }
};

export const routeTypeOptions = [
  { value: String(RouteCategory.Highway), label: 'Carretera Federal / Troncal' },
  { value: String(RouteCategory.UrbanShuttle), label: 'Shuttle Urbano / Reparto' },
  { value: String(RouteCategory.IndustrialStaff), label: 'Personal Planta / Maquila' },
  { value: String(RouteCategory.DedicatedClient), label: 'Cliente Dedicado' },
];

export const roadTypeOptions = [
  { value: 'Cuota', label: 'Autopista de Cuota' },
  { value: 'Libre', label: 'Carretera Libre' },
  { value: 'Terracería', label: 'Terracería / Acceso' },
  { value: 'Urbano', label: 'Circuito Urbano' },
];

export const getRouteColumns = (
  onOpenSequenceModal: (r: MasterRouteDto) => void,
  onApproveRoute: (r: MasterRouteDto) => void
): VortexDataTableColumn<MasterRouteDto>[] => [
  {
    id: 'routeCode',
    header: 'Código',
    accessor: 'routeCode',
    render: (r: MasterRouteDto) => <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{r.routeCode}</span>,
  },
  {
    id: 'routeName',
    header: 'Nombre de Ruta',
    accessor: 'routeName',
    render: (r: MasterRouteDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{r.routeName}</span>,
  },
  {
    id: 'od',
    header: 'Origen ➔ Destino',
    render: (r: MasterRouteDto) => (
      <span className="text-[var(--vtx-textSecondary)]">
        <span className="font-semibold">{r.originLocationName}</span>
        <span className="text-[var(--vtx-textMuted)] mx-1.5">➔</span>
        <span className="font-semibold">{r.destinationLocationName}</span>
      </span>
    ),
  },
  {
    id: 'totalDistanceKm',
    header: 'Distancia (km)',
    accessor: 'totalDistanceKm',
    render: (r: MasterRouteDto) => <span className="font-mono font-semibold text-[var(--vtx-textSecondary)]">{r.totalDistanceKm} km</span>,
  },
  {
    id: 'estimatedDuration',
    header: 'Duración Est.',
    render: (r: MasterRouteDto) => (
      <span className="text-[var(--vtx-textSecondary)]">{Math.floor(r.estimatedDurationMinutes / 60)}h {r.estimatedDurationMinutes % 60}m</span>
    ),
  },
  {
    id: 'tolls',
    header: 'Casetas / Peaje',
    render: (r: MasterRouteDto) => (
      <span className="text-[var(--vtx-textSecondary)]">
        <span className="font-medium">{r.tollBoothsCount} casetas</span>
        <span className="text-xs text-[var(--vtx-textMuted)] block">${r.estimatedTollCostSingle.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      </span>
    ),
  },
  {
    id: 'routeType',
    header: 'Tipo / Clasificación',
    render: (r: MasterRouteDto) => (
      <div className="flex flex-col gap-1">
        {getRouteCategoryBadge(r.routeType)}
        {r.isCriticalRoute && (
          <span className="text-[10px] font-bold text-[var(--vtx-semanticCritText)] bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] px-1 rounded inline-block text-center">
            Ruta Crítica Seguridad
          </span>
        )}
      </div>
    ),
  },
  {
    id: 'sha256',
    header: 'Firma Control',
    render: (r: MasterRouteDto) => (
      <span className="font-mono text-[11px] text-[var(--vtx-textMuted)]" title={r.auditSignatureSha256}>
        {r.auditSignatureSha256 ? `${r.auditSignatureSha256.substring(0, 10)}...` : 'Sin sellar'}
      </span>
    ),
  },
  {
    id: 'approvalStatus',
    header: 'Estado Aprobación',
    render: (r: MasterRouteDto) => (
      r.approvedByUser ? (
        <div className="text-xs">
          <span className="text-[var(--vtx-semanticOkText)] font-semibold bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticOkBorder)]">
            Aprobada
          </span>
          <span className="text-[var(--vtx-textMuted)] block mt-0.5 text-[10px]">por {r.approvedByUser}</span>
        </div>
      ) : (
        <span className="text-[var(--vtx-semanticWarnText)] font-semibold bg-[var(--vtx-semanticWarnBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticWarnBorder)] text-xs">
          Pendiente Aprobación
        </span>
      )
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    render: (r: MasterRouteDto) => (
      <div className="flex items-center justify-center gap-1.5">
        <VortexButton
          variant="ghost"
          size="xs"
          onClick={() => onOpenSequenceModal(r)}
          title="Gestionar Secuencia de Tramos"
        >
          🔗 Tramos
        </VortexButton>
        {!r.approvedByUser && (
          <VortexButton
            variant="success"
            size="xs"
            onClick={() => onApproveRoute(r)}
            title="Aprobar Ruta"
          >
            ✓ Aprobar
          </VortexButton>
        )}
      </div>
    ),
    className: 'text-center',
  },
];

export const getLegColumns = (
  onEditLeg: (l: RouteLegDto) => void
): VortexDataTableColumn<RouteLegDto>[] => [
  {
    id: 'legCode',
    header: 'Código',
    accessor: 'legCode',
    render: (l: RouteLegDto) => <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{l.legCode}</span>,
  },
  {
    id: 'legName',
    header: 'Nombre del Tramo',
    accessor: 'legName',
    render: (l: RouteLegDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{l.legName}</span>,
  },
  {
    id: 'od',
    header: 'Nodo Origen ➔ Destino',
    render: (l: RouteLegDto) => (
      <span className="text-[var(--vtx-textSecondary)]">
        <span>{l.originLocationName}</span>
        <span className="text-[var(--vtx-textMuted)] mx-1.5">➔</span>
        <span>{l.destinationLocationName}</span>
      </span>
    ),
  },
  {
    id: 'distanceKm',
    header: 'Distancia',
    accessor: 'distanceKm',
    render: (l: RouteLegDto) => <span className="font-mono font-semibold text-[var(--vtx-textSecondary)]">{l.distanceKm} km</span>,
  },
  {
    id: 'times',
    header: 'Tiempo Normal / Full',
    render: (l: RouteLegDto) => <span className="text-[var(--vtx-textSecondary)]">{l.standardTimeMinutes}m / {l.fullTimeMinutes}m</span>,
  },
  {
    id: 'roadType',
    header: 'Tipo Carretera',
    render: (l: RouteLegDto) => (
      <span className={`px-2 py-0.5 rounded text-xs font-semibold ${
        l.roadType === 'Cuota' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
      }`}>
        {l.roadType}
      </span>
    ),
  },
  {
    id: 'efficiency',
    header: 'Eficiencia Esperada',
    render: (l: RouteLegDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
        <span>Sencillo: {l.singleFuelEfficiencyKmpl} km/l</span>
        <span className="block text-[var(--vtx-textMuted)]">Full: {l.fullFuelEfficiencyKmpl} km/l</span>
      </span>
    ),
  },
  {
    id: 'speedLimit',
    header: 'Límite Vel.',
    accessor: 'maxSpeedLimitKmH',
    render: (l: RouteLegDto) => <span className="font-semibold text-[var(--vtx-textSecondary)]">{l.maxSpeedLimitKmH} km/h</span>,
  },
  {
    id: 'actions',
    header: 'Acciones',
    render: (l: RouteLegDto) => (
      <VortexButton
        size="xs"
        onClick={() => onEditLeg(l)}
      >
        Editar
      </VortexButton>
    ),
    className: 'text-center',
  },
];
