import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import {
  StateProvinceDto,
  MunicipalityDto,
  GeographicCoordinatesDto,
  LogisticsCorridorDto,
  SoilTerrainTypeDto,
  GeographicAddressDto,
} from './types';
import { ArrowRightLeft } from 'lucide-react';

export const getStateColumns = (): VortexDataTableColumn<StateProvinceDto>[] => [
  {
    key: 'satStateCode',
    header: 'Clave SAT',
    render: (s: StateProvinceDto) => <VortexCopyChip value={s.satStateCode} />,
  },
  {
    key: 'name',
    header: 'Nombre Entidad',
    render: (s: StateProvinceDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{s.name}</span>,
  },
  {
    key: 'capitalCity',
    header: 'Capital',
    render: (s: StateProvinceDto) => <span className="text-[var(--vtx-textSecondary)]">{s.capitalCity}</span>,
  },
  {
    key: 'nissanCode',
    header: 'Cód. Nissan',
    render: (s: StateProvinceDto) => (s.nissanCode ? <VortexCopyChip value={s.nissanCode} /> : <span>-</span>),
  },
  {
    key: 'status',
    header: 'Estado',
    render: (s: StateProvinceDto) => (
      <VortexStatusBadge
        status={s.isActive ? 'ACTIVO' : 'INACTIVO'}
        labelOverride={s.isActive ? 'Vigente' : 'Inactivo'}
      />
    ),
  },
];

export const getMunicipalityColumns = (): VortexDataTableColumn<MunicipalityDto>[] => [
  {
    key: 'stateProvinceCode',
    header: 'Estado',
    render: (m: MunicipalityDto) => <VortexCopyChip value={m.stateProvinceCode} />,
  },
  {
    key: 'satMunicipalityCode',
    header: 'Clave SAT',
    render: (m: MunicipalityDto) => <VortexCopyChip value={m.satMunicipalityCode} />,
  },
  {
    key: 'name',
    header: 'Municipio',
    render: (m: MunicipalityDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{m.name}</span>,
  },
  {
    key: 'inegiCode',
    header: 'Cód. INEGI',
    render: (m: MunicipalityDto) => <span className="text-xs text-[var(--vtx-textSecondary)]">{m.inegiCode || '-'}</span>,
  },
  {
    key: 'status',
    header: 'Estado',
    render: (m: MunicipalityDto) => (
      <VortexStatusBadge
        status={m.isActive ? 'ACTIVO' : 'INACTIVO'}
        labelOverride={m.isActive ? 'Activo' : 'Inactivo'}
      />
    ),
  },
];

export const getCoordinateColumns = (): VortexDataTableColumn<GeographicCoordinatesDto>[] => [
  {
    key: 'entityType',
    header: 'Tipo Entidad',
    render: (c: GeographicCoordinatesDto) => <VortexStatusBadge status="INFO" labelOverride={c.entityType} />,
  },
  {
    key: 'entityReference',
    header: 'Referencia',
    render: (c: GeographicCoordinatesDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{c.entityReference}</span>,
  },
  {
    key: 'latitude',
    header: 'Latitud',
    render: (c: GeographicCoordinatesDto) => <span className="font-mono text-xs text-[var(--vtx-textPrimary)]">{c.latitude.toFixed(6)}</span>,
  },
  {
    key: 'longitude',
    header: 'Longitud',
    render: (c: GeographicCoordinatesDto) => <span className="font-mono text-xs text-[var(--vtx-textPrimary)]">{c.longitude.toFixed(6)}</span>,
  },
  {
    key: 'altitudeMeters',
    header: 'Altitud',
    render: (c: GeographicCoordinatesDto) => <span className="text-xs text-[var(--vtx-textSecondary)]">{c.altitudeMeters ? `${c.altitudeMeters} m` : '-'}</span>,
  },
  {
    key: 'geocodingSource',
    header: 'Fuente',
    render: (c: GeographicCoordinatesDto) => <span className="text-xs text-[var(--vtx-textMuted)]">{c.geocodingSource}</span>,
  },
  {
    key: 'accuracyRadiusMeters',
    header: 'Precisión',
    render: (c: GeographicCoordinatesDto) => <span className="text-xs text-[var(--vtx-textSecondary)]">±{c.accuracyRadiusMeters} m</span>,
  },
  {
    key: 'isVerified',
    header: 'Verificación',
    render: (c: GeographicCoordinatesDto) => (
      <VortexStatusBadge
        status={c.isVerified ? 'OK' : 'PENDIENTE'}
        labelOverride={c.isVerified ? 'Verificado GPS' : 'Pendiente'}
      />
    ),
  },
];

export const getCorridorColumns = (
  onSwitchCorridor: (corridor: LogisticsCorridorDto) => void
): VortexDataTableColumn<LogisticsCorridorDto>[] => [
  {
    key: 'code',
    header: 'Código',
    render: (cor: LogisticsCorridorDto) => <VortexCopyChip value={cor.code} />,
  },
  {
    key: 'name',
    header: 'Nombre Corredor',
    render: (cor: LogisticsCorridorDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{cor.name}</span>,
  },
  {
    key: 'route',
    header: 'Origen ➔ Destino',
    render: (cor: LogisticsCorridorDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{cor.originHub} ➔ {cor.destinationHub}</span>
    ),
  },
  {
    key: 'classification',
    header: 'Tipo Carretera',
    render: (cor: LogisticsCorridorDto) => <VortexStatusBadge status="INFO" labelOverride={`Tipo ${cor.highwayClassification}`} />,
  },
  {
    key: 'distanceKm',
    header: 'Distancia',
    render: (cor: LogisticsCorridorDto) => <span className="text-xs font-mono">{cor.distanceKm} km</span>,
  },
  {
    key: 'estimatedTollCostMxn',
    header: 'Peaje Est.',
    render: (cor: LogisticsCorridorDto) => (
      <span className="text-xs font-mono text-[var(--vtx-semanticOkText)]">${cor.estimatedTollCostMxn.toLocaleString()} MXN</span>
    ),
  },
  {
    key: 'allowsDouble',
    header: 'Doble Art.',
    render: (cor: LogisticsCorridorDto) => (
      <VortexStatusBadge
        status={cor.allowsDoubleArticulatedFull ? 'OK' : 'WARN'}
        labelOverride={cor.allowsDoubleArticulatedFull ? 'Permitido' : 'Restringido'}
      />
    ),
  },
  {
    key: 'hazmat',
    header: 'Hazmat',
    render: (cor: LogisticsCorridorDto) => (
      <VortexStatusBadge
        status={cor.isHazmatPermitted ? 'OK' : 'WARN'}
        labelOverride={cor.isHazmatPermitted ? 'Permitido' : 'No Hazmat'}
      />
    ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    render: (cor: LogisticsCorridorDto) => (
      <VortexButton
        variant="secondary"
        size="sm"
        icon={ArrowRightLeft}
        onClick={() => onSwitchCorridor(cor)}
      >
        Switch Corredor
      </VortexButton>
    ),
  },
];

export const getSoilTypeColumns = (): VortexDataTableColumn<SoilTerrainTypeDto>[] => [
  {
    key: 'code',
    header: 'Código',
    render: (st: SoilTerrainTypeDto) => <VortexCopyChip value={st.code} />,
  },
  {
    key: 'description',
    header: 'Descripción',
    render: (st: SoilTerrainTypeDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{st.description}</span>,
  },
  {
    key: 'terrainCategory',
    header: 'Categoría de Terreno',
    render: (st: SoilTerrainTypeDto) => <span className="text-xs text-[var(--vtx-textSecondary)]">{st.terrainCategory}</span>,
  },
  {
    key: 'rollingResistanceFactor',
    header: 'Factor Resistencia',
    render: (st: SoilTerrainTypeDto) => <span className="text-xs font-mono">{st.rollingResistanceFactor.toFixed(2)}x</span>,
  },
  {
    key: 'tireWearImpactFactor',
    header: 'Impacto Neumáticos',
    render: (st: SoilTerrainTypeDto) => <span className="text-xs font-mono">{st.tireWearImpactFactor.toFixed(2)}x</span>,
  },
  {
    key: 'requiresAllTerrainTractor',
    header: 'Tracto Todo Terreno',
    render: (st: SoilTerrainTypeDto) => (
      <VortexStatusBadge
        status={st.requiresAllTerrainTractor ? 'WARN' : 'INFO'}
        labelOverride={st.requiresAllTerrainTractor ? 'Requerido 6x4' : 'Estándar 4x2 / 6x2'}
      />
    ),
  },
];

export const getAddressColumns = (): VortexDataTableColumn<GeographicAddressDto>[] => [
  {
    key: 'targetEntity',
    header: 'Entidad',
    render: (a: GeographicAddressDto) => (
      <VortexStatusBadge
        status="INFO"
        labelOverride={`${a.targetEntity} #${a.targetEntityId}`}
      />
    ),
  },
  {
    key: 'addressType',
    header: 'Tipo Dirección',
    render: (a: GeographicAddressDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{a.addressType}</span>,
  },
  {
    key: 'street',
    header: 'Calle y Número',
    render: (a: GeographicAddressDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {a.street} #{a.exteriorNumber} {a.interiorNumber ? `Int. ${a.interiorNumber}` : ''}
      </span>
    ),
  },
  {
    key: 'settlement',
    header: 'Colonia / CP',
    render: (a: GeographicAddressDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {a.settlementName} (CP {a.postalCode})
      </span>
    ),
  },
  {
    key: 'municipality',
    header: 'Municipio / Estado',
    render: (a: GeographicAddressDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {a.municipalityName}, {a.stateProvinceName} ({a.countryCode})
      </span>
    ),
  },
  {
    key: 'coordinates',
    header: 'Coordenadas',
    render: (a: GeographicAddressDto) => (
      <span className="text-xs font-mono">
        {a.latitude.toFixed(4)}, {a.longitude.toFixed(4)}
      </span>
    ),
  },
  {
    key: 'deliveryAccessNotes',
    header: 'Instrucciones de Entrega',
    render: (a: GeographicAddressDto) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">
        {a.deliveryAccessNotes || '-'}
      </span>
    ),
  },
];
