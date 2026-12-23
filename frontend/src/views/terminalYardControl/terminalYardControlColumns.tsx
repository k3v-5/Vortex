import { Truck, Clock, Eye, MapPin, Warehouse } from 'lucide-react';
import {
  TerminalYardFacilityDto,
  TerminalYardParkingSpotDto,
  TerminalYardGateEventDto,
  TerminalSpotOccupancyStatus,
  TerminalGateInspectionStatus,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTableColumn,
} from '../../components/vortex';

export const renderSpotOccupancyBadge = (status: TerminalSpotOccupancyStatus) => {
  switch (status) {
    case 'Available':
      return <VortexStatusBadge status="ON_TIME" labelOverride="Disponible" />;
    case 'Occupied':
      return <VortexStatusBadge status="PENDING" labelOverride="Ocupado" />;
    case 'Reserved':
      return <VortexStatusBadge status="PROCESSING" labelOverride="Reservado" />;
    case 'BlockedMaintenance':
      return <VortexStatusBadge status="ERROR" labelOverride="Mantenimiento" />;
    default:
      return <VortexStatusBadge status="INACTIVE" labelOverride={status} />;
  }
};

export const renderInspectionBadge = (status: TerminalGateInspectionStatus) => {
  switch (status) {
    case 'Passed':
      return <VortexStatusBadge status="ON_TIME" labelOverride="Aprobada" />;
    case 'PassedWithMinorDefects':
      return <VortexStatusBadge status="WARNING" labelOverride="Defectos Menores" />;
    case 'RejectedSafetyHazard':
      return <VortexStatusBadge status="CRITICAL" labelOverride="Riesgo Crítico" />;
    default:
      return <VortexStatusBadge status="PENDING" labelOverride="Pendiente" />;
  }
};

export const createFacilityColumns = (
  onSelectFacility: (facId: number) => void
): VortexDataTableColumn<TerminalYardFacilityDto>[] => [
  {
    id: 'code',
    header: 'Código / Nombre',
    accessor: (fac: TerminalYardFacilityDto) => (
      <div>
        <span className="font-mono font-bold text-[var(--vtx-accentPrimary)] block">
          {fac.code}
        </span>
        <span className="font-semibold text-sm text-[var(--vtx-textPrimary)]">
          {fac.name}
        </span>
      </div>
    ),
  },
  {
    id: 'address',
    header: 'Dirección / Ubicación',
    accessor: (fac: TerminalYardFacilityDto) => (
      <div className="flex items-center gap-1.5 text-xs text-[var(--vtx-textSecondary)]">
        <MapPin className="w-3.5 h-3.5 shrink-0 text-[var(--vtx-textMuted)]" />
        <span>{fac.locationAddress}</span>
      </div>
    ),
  },
  {
    id: 'capacity',
    header: 'Capacidad Cajones',
    accessor: (fac: TerminalYardFacilityDto) => (
      <div>
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          {fac.occupiedSpotsCount} / {fac.totalSpotsCapacity}
        </span>
        <span className="text-[10px] text-[var(--vtx-textMuted)] block">
          {fac.occupancyRatePercentage.toFixed(1)}% ocupación
        </span>
      </div>
    ),
  },
  {
    id: 'operatingHours',
    header: 'Horario Operación',
    accessor: (fac: TerminalYardFacilityDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {fac.operatingHours || '24/7'}
      </span>
    ),
  },
  {
    id: 'manager',
    header: 'Responsable',
    accessor: (fac: TerminalYardFacilityDto) => (
      <span className="text-xs text-[var(--vtx-textPrimary)]">
        {fac.managerContact || 'No asignado'}
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (fac: TerminalYardFacilityDto) => (
      <VortexStatusBadge
        status={fac.isActive ? 'ON_TIME' : 'INACTIVE'}
        labelOverride={fac.isActive ? 'Activo' : 'Inactivo'}
      />
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    accessor: (fac: TerminalYardFacilityDto) => (
      <div className="text-right">
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onSelectFacility(fac.id)}
          icon={Warehouse}
        >
          Ver Bahías
        </VortexButton>
      </div>
    ),
  },
];

export const createSpotColumns = (
  onToggleStatus: (spot: TerminalYardParkingSpotDto, nextStatus: TerminalSpotOccupancyStatus) => void
): VortexDataTableColumn<TerminalYardParkingSpotDto>[] => [
  {
    id: 'spotNumber',
    header: 'Cajón / Bloque',
    accessor: (spot: TerminalYardParkingSpotDto) => (
      <div>
        <span className="font-mono font-bold text-sm text-[var(--vtx-accentPrimary)] block">
          {spot.spotName}
        </span>
        <span className="text-[10px] font-semibold text-[var(--vtx-textMuted)]">
          Zona: {spot.blockZone} · #{spot.spotNumber}
        </span>
      </div>
    ),
  },
  {
    id: 'type',
    header: 'Tipo de Bahía',
    accessor: (spot: TerminalYardParkingSpotDto) => (
      <span className="text-xs font-medium text-[var(--vtx-textPrimary)]">
        {spot.spotType}
      </span>
    ),
  },
  {
    id: 'occupancy',
    header: 'Estatus',
    accessor: (spot: TerminalYardParkingSpotDto) => renderSpotOccupancyBadge(spot.occupancyStatus),
  },
  {
    id: 'occupant',
    header: 'Unidad / Remolque Actual',
    accessor: (spot: TerminalYardParkingSpotDto) => (
      <div>
        {spot.occupyingUnitNumber ? (
          <div className="font-bold flex items-center gap-1 text-[var(--vtx-textPrimary)]">
            <Truck className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
            {spot.occupyingUnitNumber}
          </div>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">Sin unidad</span>
        )}
        {spot.occupyingTrailerNumber && (
          <div className="text-[10px] text-[var(--vtx-textMuted)]">
            Remolque: {spot.occupyingTrailerNumber}
          </div>
        )}
      </div>
    ),
  },
  {
    id: 'dwell',
    header: 'Tiempo en Patio',
    accessor: (spot: TerminalYardParkingSpotDto) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">
        {spot.occupiedSinceUtc
          ? new Date(spot.occupiedSinceUtc).toLocaleString('es-MX', { timeZone: 'America/Mexico_City' })
          : 'Libre'}
      </span>
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    accessor: (spot: TerminalYardParkingSpotDto) => (
      <div className="flex items-center justify-end gap-1.5">
        {spot.occupancyStatus === 'Occupied' ? (
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => onToggleStatus(spot, 'Available')}
          >
            Liberar
          </VortexButton>
        ) : spot.occupancyStatus === 'Available' ? (
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => onToggleStatus(spot, 'BlockedMaintenance')}
          >
            Mantenimiento
          </VortexButton>
        ) : (
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => onToggleStatus(spot, 'Available')}
          >
            Habilitar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const createGateColumns = (
  onShowDetail: (event: TerminalYardGateEventDto) => void
): VortexDataTableColumn<TerminalYardGateEventDto>[] => [
  {
    id: 'folio',
    header: 'Folio / Fecha',
    accessor: (event: TerminalYardGateEventDto) => (
      <div>
        <span className="font-mono font-bold text-[var(--vtx-accentPrimary)] block">
          {event.folio}
        </span>
        <span className="text-[10px] text-[var(--vtx-textMuted)] flex items-center gap-1 mt-0.5">
          <Clock className="w-3 h-3" />
          {new Date(event.accessTimestampUtc).toLocaleString('es-MX', { timeZone: 'America/Mexico_City' })}
        </span>
      </div>
    ),
  },
  {
    id: 'movement',
    header: 'Movimiento',
    accessor: (event: TerminalYardGateEventDto) => (
      <div>
        {event.eventType === 'GateIn' ? (
          <span className="inline-flex items-center gap-1 font-bold text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticOkBorder)]">
            Gate In
          </span>
        ) : (
          <span className="inline-flex items-center gap-1 font-bold text-[var(--vtx-semanticCryoText)] bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticCryoBorder)]">
            Gate Out
          </span>
        )}
        {event.assignedSpotName && (
          <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-1">
            Bahía: {event.assignedSpotName}
          </span>
        )}
      </div>
    ),
  },
  {
    id: 'tractor',
    header: 'Tracto y Placas',
    accessor: (event: TerminalYardGateEventDto) => (
      <div>
        <div className="font-bold flex items-center gap-1">
          <Truck className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
          {event.tractorUnitNumber}
        </div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">
          Placas: {event.tractorPlates}
        </div>
      </div>
    ),
  },
  {
    id: 'trailer',
    header: 'Remolque / Contenedor',
    accessor: (event: TerminalYardGateEventDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">
          {event.trailerNumber || 'Sin remolque'}
        </div>
        {event.containerNumber && (
          <div className="text-[10px] text-[var(--vtx-textMuted)]">
            Contenedor: {event.containerNumber}
          </div>
        )}
      </div>
    ),
  },
  {
    id: 'driver',
    header: 'Operador / Transportista',
    accessor: (event: TerminalYardGateEventDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">
          {event.driverName}
        </div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">
          {event.carrierName} · Lic: {event.driverLicense}
        </div>
      </div>
    ),
  },
  {
    id: 'seals',
    header: 'Sellos Fiscales',
    accessor: (event: TerminalYardGateEventDto) => (
      <div>
        <div className="font-mono text-[11px] text-[var(--vtx-textPrimary)]">
          {event.sealNumber || 'N/A'}
        </div>
        {event.secondarySealNumber && (
          <div className="font-mono text-[10px] text-[var(--vtx-textMuted)]">
            Sec: {event.secondarySealNumber}
          </div>
        )}
      </div>
    ),
  },
  {
    id: 'inspection',
    header: 'Inspección',
    accessor: (event: TerminalYardGateEventDto) => (
      <div>
        {renderInspectionBadge(event.inspectionStatus)}
        <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">
          {event.checklistItems.length} puntos validados
        </span>
      </div>
    ),
  },
  {
    id: 'signature',
    header: 'Firma Digital',
    accessor: (event: TerminalYardGateEventDto) => (
      event.digitalSignatureHash ? (
        <VortexCopyChip
          value={event.digitalSignatureHash}
          label="Control"
        />
      ) : (
        <span className="text-[10px] text-[var(--vtx-textMuted)]">Sin firma</span>
      )
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    accessor: (event: TerminalYardGateEventDto) => (
      <div className="text-right">
        <VortexButton
          variant="ghost"
          size="sm"
          onClick={() => onShowDetail(event)}
          icon={Eye}
        >
          Checklist
        </VortexButton>
      </div>
    ),
  },
];
