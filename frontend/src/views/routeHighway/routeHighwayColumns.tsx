import { ShieldCheck } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  HighwaySegmentDto,
  GeographicLocalityDto,
  SegmentMovementClassificationDto,
  RouteTrajectoryGeometryDto,
  RouteMapCheckpointDto,
} from '../../types/modular-engine';

export const getSegmentColumns = (
  onEditSegment: (seg: HighwaySegmentDto) => void
): VortexDataTableColumn<HighwaySegmentDto>[] => [
  {
    id: 'segmentName',
    header: 'Código / Nombre',
    accessor: 'segmentName',
    sortable: true,
    render: (seg) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{seg.segmentName}</div>
        <div className="text-xs text-[var(--vtx-semanticCryoText)] font-mono">{seg.segmentCode}</div>
      </div>
    ),
  },
  {
    id: 'originDestination',
    header: 'Origen / Destino',
    accessor: 'originLocalityName',
    render: (seg) => (
      <div>
        <div className="flex items-center gap-1.5 text-xs text-[var(--vtx-textSecondary)]">
          <span className="w-2 h-2 rounded-full bg-[var(--vtx-semanticOkText)]"></span>
          {seg.originLocalityName}
        </div>
        <div className="flex items-center gap-1.5 text-xs text-[var(--vtx-textMuted)] mt-1">
          <span className="w-2 h-2 rounded-full bg-[var(--vtx-semanticCritText)]"></span>
          {seg.destinationLocalityName}
        </div>
      </div>
    ),
  },
  {
    id: 'distanceKm',
    header: 'Distancia',
    accessor: 'distanceKm',
    align: 'right',
    sortable: true,
    render: (seg) => (
      <div className="font-mono">
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{seg.distanceKm} km</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{seg.distanceMiles} mi</div>
      </div>
    ),
  },
  {
    id: 'transitHours',
    header: 'Tiempo Estimado',
    accessor: 'standardTransitHours',
    align: 'center',
    render: (seg) => (
      <div className="font-mono text-xs">
        <div>{seg.standardTransitHours} h (Sencillo)</div>
        <div className="text-[var(--vtx-textMuted)]">{seg.fullTransitHours} h (Full)</div>
      </div>
    ),
  },
  {
    id: 'classification',
    header: 'Clasificación',
    align: 'center',
    render: (seg) => (
      <div className="flex flex-col items-center gap-1">
        {seg.isCriticalRoute && (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
            Ruta Crítica
          </span>
        )}
        {seg.isHazmatCertified && (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
            Hazmat SCT
          </span>
        )}
        {!seg.isCriticalRoute && !seg.isHazmatCertified && (
          <span className="text-xs text-[var(--vtx-textMuted)]">Regular</span>
        )}
      </div>
    ),
  },
  {
    id: 'toll',
    header: 'Cuota / Casetas',
    accessor: 'estimatedTollCostMxn',
    align: 'center',
    render: (seg) => (
      <div>
        <div className="font-mono text-[var(--vtx-semanticOkText)] font-semibold text-xs">
          ${seg.estimatedTollCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
        <div className="text-xs text-[var(--vtx-textMuted)] truncate max-w-[150px]">
          {seg.tollBoothSummary || 'Sin peaje'}
        </div>
      </div>
    ),
  },
  {
    id: 'status',
    header: 'Estado',
    accessor: 'status',
    align: 'center',
    render: (seg) => <VortexStatusBadge status={seg.status || 'ACTIVE'} size="sm" />,
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'right',
    render: (seg) => (
      <VortexButton
        variant="ghost"
        size="xs"
        onClick={() => onEditSegment(seg)}
      >
        Editar
      </VortexButton>
    ),
  },
];

export const getLocalityColumns = (
  onEditLocality: (loc: GeographicLocalityDto) => void
): VortexDataTableColumn<GeographicLocalityDto>[] => [
  {
    id: 'name',
    header: 'Código / Nombre',
    accessor: 'name',
    sortable: true,
    render: (loc) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{loc.name}</div>
        <div className="text-xs text-[var(--vtx-semanticCryoText)] font-mono">{loc.localityCode}</div>
      </div>
    ),
  },
  {
    id: 'location',
    header: 'Ubicación (Estado / Municipio / CP)',
    accessor: 'state',
    sortable: true,
    render: (loc) => (
      <div>
        <div className="text-[var(--vtx-textSecondary)]">{loc.municipality}, {loc.state}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">CP: {loc.postalCode}</div>
      </div>
    ),
  },
  {
    id: 'hubType',
    header: 'Tipo de Hub',
    accessor: 'hubType',
    align: 'center',
    render: (loc) => (
      <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] font-mono">
        {loc.hubType}
      </span>
    ),
  },
  {
    id: 'coordinates',
    header: 'Coordenadas GPS',
    align: 'center',
    render: (loc) => (
      <div className="font-mono text-xs text-[var(--vtx-textMuted)]">
        <div>Lat: {loc.latitude.toFixed(4)}</div>
        <div>Lon: {loc.longitude.toFixed(4)}</div>
      </div>
    ),
  },
  {
    id: 'geofence',
    header: 'Geocerca Operativa',
    align: 'center',
    render: (loc) =>
      loc.hasOperatingGeofence ? (
        <div className="flex items-center justify-center gap-1 text-[var(--vtx-semanticOkText)] text-xs font-medium">
          <ShieldCheck className="w-4 h-4" />
          <span>{loc.geofenceRadiusMeters} m</span>
        </div>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Sin geocerca</span>
      ),
  },
  {
    id: 'status',
    header: 'Estado',
    accessor: 'isActive',
    align: 'center',
    render: (loc) => <VortexStatusBadge status={loc.isActive ? 'ACTIVE' : 'INACTIVE'} size="sm" />,
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'right',
    render: (loc) => (
      <VortexButton
        variant="ghost"
        size="xs"
        onClick={() => onEditLocality(loc)}
      >
        Editar
      </VortexButton>
    ),
  },
];

export const getTrajectoryColumns = (): VortexDataTableColumn<RouteTrajectoryGeometryDto>[] => [
  {
    id: 'trajectoryName',
    header: 'Trayectoria',
    accessor: 'trajectoryName',
    sortable: true,
    render: (tr) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{tr.trajectoryName}</span>,
  },
  {
    id: 'routeType',
    header: 'Tipo Ruta',
    accessor: 'routeType',
    render: (tr) => <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)]">{tr.routeType}</span>,
  },
  {
    id: 'originName',
    header: 'Origen',
    accessor: 'originName',
    render: (tr) => <span className="text-xs text-[var(--vtx-textSecondary)]">{tr.originName}</span>,
  },
  {
    id: 'destName',
    header: 'Destino',
    accessor: 'destName',
    render: (tr) => <span className="text-xs text-[var(--vtx-textSecondary)]">{tr.destName}</span>,
  },
  {
    id: 'distanceKm',
    header: 'Distancia',
    accessor: 'distanceKm',
    align: 'right',
    render: (tr) => <span className="font-mono text-xs font-semibold">{tr.distanceKm} km</span>,
  },
  {
    id: 'durationFormatted',
    header: 'Duración',
    accessor: 'durationFormatted',
    align: 'center',
    render: (tr) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{tr.durationFormatted || '--'}</span>,
  },
  {
    id: 'status',
    header: 'Estado',
    accessor: 'isActive',
    align: 'center',
    render: (tr) => <VortexStatusBadge status={tr.isActive ? 'ACTIVE' : 'INACTIVE'} size="sm" />,
  },
];

export const getCheckpointColumns = (): VortexDataTableColumn<RouteMapCheckpointDto>[] => [
  {
    id: 'checkpointName',
    header: 'Punto de Control',
    accessor: 'checkpointName',
    sortable: true,
    render: (cp) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{cp.checkpointName}</span>,
  },
  {
    id: 'geofenceCategory',
    header: 'Categoría Geocerca',
    accessor: 'geofenceCategory',
    align: 'center',
    render: (cp) => (
      <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] font-mono">
        {cp.geofenceCategory}
      </span>
    ),
  },
  {
    id: 'coordinates',
    header: 'Coordenadas',
    align: 'center',
    render: (cp) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{cp.latitude.toFixed(4)}, {cp.longitude.toFixed(4)}</span>,
  },
  {
    id: 'radiusMeters',
    header: 'Radio',
    accessor: 'radiusMeters',
    align: 'center',
    render: (cp) => <span className="font-mono text-[var(--vtx-semanticOkText)] font-semibold">{cp.radiusMeters} m</span>,
  },
  {
    id: 'isMandatoryReport',
    header: 'Reporte Obligatorio',
    accessor: 'isMandatoryReport',
    align: 'center',
    render: (cp) =>
      cp.isMandatoryReport ? (
        <span className="text-[var(--vtx-semanticWarnText)] text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticWarnBorder)]">Sí (Alarma)</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">Opcional</span>
      ),
  },
  {
    id: 'maxDwellTimeMinutes',
    header: 'Tiempo Máx Parada',
    accessor: 'maxDwellTimeMinutes',
    align: 'center',
    render: (cp) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{cp.maxDwellTimeMinutes} min</span>,
  },
  {
    id: 'status',
    header: 'Estado',
    accessor: 'isActive',
    align: 'center',
    render: (cp) => <VortexStatusBadge status={cp.isActive ? 'ACTIVE' : 'INACTIVE'} size="sm" />,
  },
];

export const getMovementColumns = (): VortexDataTableColumn<SegmentMovementClassificationDto>[] => [
  {
    id: 'classificationCode',
    header: 'Código',
    accessor: 'classificationCode',
    render: (m) => <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCryoText)]">{m.classificationCode}</span>,
  },
  {
    id: 'description',
    header: 'Descripción',
    accessor: 'description',
    render: (m) => <span className="font-medium text-[var(--vtx-textPrimary)]">{m.description}</span>,
  },
  {
    id: 'movementType',
    header: 'Tipo de Movimiento',
    accessor: 'movementType',
    render: (m) => (
      <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
        {m.movementType}
      </span>
    ),
  },
  {
    id: 'driverPayRateMultiplier',
    header: 'Multiplicador Pago',
    accessor: 'driverPayRateMultiplier',
    align: 'center',
    render: (m) => <span className="font-mono text-xs">{m.driverPayRateMultiplier}x</span>,
  },
  {
    id: 'fuelAllowanceFactor',
    header: 'Factor Combustible',
    accessor: 'fuelAllowanceFactor',
    align: 'center',
    render: (m) => <span className="font-mono text-xs">{m.fuelAllowanceFactor}x</span>,
  },
  {
    id: 'escort',
    header: 'Custodia Obligatoria',
    align: 'center',
    render: (m) => (
      m.requiresAuthorizedSecurityEscort ? (
        <span className="px-2 py-0.5 rounded text-xs font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">Requiere Custodia</span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Estándar</span>
      )
    ),
  },
  {
    id: 'status',
    header: 'Estado',
    accessor: 'isActive',
    align: 'center',
    render: (m) => <VortexStatusBadge status={m.isActive ? 'ACTIVE' : 'INACTIVE'} size="sm" />,
  },
];
