import { useMemo } from 'react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  LogisticsLoadPlanDto,
  TransportOrderRequestDto,
  CarHaulerMadrinaYardItemDto,
  VehicleVinTrackingItemDto,
  CargoRiggingEquipmentAssignmentDto,
  CargoTypeClassificationDto,
} from '../../types/modular-engine';
import { CheckCircle2, ShieldAlert } from 'lucide-react';

export function usePlanColumns(onDispatch: (plan: LogisticsLoadPlanDto) => void) {
  return useMemo<VortexDataTableColumn<LogisticsLoadPlanDto>[]>(() => [
    {
      key: 'planFolio',
      header: 'Folio Plan',
      render: (p) => <VortexCopyChip value={p.planFolio} />,
    },
    {
      key: 'route',
      header: 'Ruta (Origen - Destino)',
      render: (p) => (
        <div>
          <div className="font-medium">{p.originTerminal} → {p.destinationTerminal}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">{p.description}</div>
        </div>
      ),
    },
    {
      key: 'hauler',
      header: 'Tractor / Madrina',
      render: (p) => (
        <div>
          <div className="font-semibold">{p.assignedCarHaulerMadrinaNumber || 'Sin asignar'}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">{p.assignedTractorNumber}</div>
        </div>
      ),
    },
    {
      key: 'assignedOperatorName',
      header: 'Operador',
      render: (p) => <span>{p.assignedOperatorName || 'Por definir'}</span>,
    },
    {
      key: 'capacity',
      header: 'Autos / Capacidad',
      render: (p) => (
        <span>
          <span className="font-bold">{p.loadedVehicleCount}</span> / {p.maxVehicleCapacity} slots
        </span>
      ),
    },
    {
      key: 'scheduledDepartureDateUtc',
      header: 'Salida Programada',
      render: (p) => (
        <span>
          {new Date(p.scheduledDepartureDateUtc).toLocaleDateString('es-MX', { hour: '2-digit', minute: '2-digit' })}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (p) => (
        <VortexStatusBadge
          status={p.status === 'Despachado' ? 'success' : p.status === 'EnCarga' ? 'info' : 'warning'}
          labelOverride={p.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (p) => (
        p.status !== 'Despachado' && p.status !== 'Completado' ? (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={(e) => { e?.stopPropagation(); onDispatch(p); }}
          >
            <CheckCircle2 className="w-3.5 h-3.5 mr-1" />
            Despachar
          </VortexButton>
        ) : null
      ),
    },
  ], [onDispatch]);
}

export function useOrderColumns(onAssign: (order: TransportOrderRequestDto) => void) {
  return useMemo<VortexDataTableColumn<TransportOrderRequestDto>[]>(() => [
    {
      key: 'orderFolio',
      header: 'Folio Pedido',
      render: (o) => <VortexCopyChip value={o.orderFolio} />,
    },
    {
      key: 'clientName',
      header: 'Cliente',
      render: (o) => <span className="font-medium">{o.clientName}</span>,
    },
    {
      key: 'route',
      header: 'Origen / Destino',
      render: (o) => (
        <div>
          <div>{o.pickupAddress}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">{o.deliveryAddress}</div>
        </div>
      ),
    },
    {
      key: 'requestedVehicleCount',
      header: 'Autos Requeridos',
      render: (o) => <span className="font-bold">{o.requestedVehicleCount} unidad(es)</span>,
    },
    {
      key: 'agreedFreightRate',
      header: 'Tarifa Pactada',
      render: (o) => (
        <span className="font-mono text-[var(--vtx-semanticOkText)]">
          ${o.agreedFreightRate.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {o.currencyCode}
        </span>
      ),
    },
    {
      key: 'requestedDeliveryDateUtc',
      header: 'Entrega Requerida',
      render: (o) => <span>{new Date(o.requestedDeliveryDateUtc).toLocaleDateString('es-MX')}</span>,
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (o) => (
        <VortexStatusBadge
          status={o.status === 'EnTransito' ? 'info' : o.status === 'Asignado' ? 'success' : 'neutral'}
          labelOverride={o.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Asignación',
      align: 'right',
      render: (o) => (
        o.status === 'Registrado' ? (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={(e) => { e?.stopPropagation(); onAssign(o); }}
          >
            Asignar a Plan
          </VortexButton>
        ) : null
      ),
    },
  ], [onAssign]);
}

export function useHaulerColumns() {
  return useMemo<VortexDataTableColumn<CarHaulerMadrinaYardItemDto>[]>(() => [
    {
      key: 'madrinaNumber',
      header: 'Económico',
      render: (m) => <span className="font-mono font-bold">{m.madrinaNumber}</span>,
    },
    {
      key: 'licensePlate',
      header: 'Placas',
      render: (m) => <span>{m.licensePlate || 'S/P'}</span>,
    },
    {
      key: 'serialOrDollyNumber',
      header: 'Serie Dolly',
      render: (m) => <span className="font-mono text-xs">{m.serialOrDollyNumber}</span>,
    },
    {
      key: 'vehicleCapacity',
      header: 'Capacidad Slots',
      render: (m) => <span className="font-semibold">{m.vehicleCapacity} vehículos</span>,
    },
    {
      key: 'currentYardLocation',
      header: 'Ubicación Patio',
      render: (m) => <span>{m.currentYardLocation}</span>,
    },
    {
      key: 'hasFrontLicensePlate',
      header: 'Placa Delantera',
      render: (m) => (
        <span className={m.hasFrontLicensePlate ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'}>
          {m.hasFrontLicensePlate ? 'Sí cuenta' : 'Faltante'}
        </span>
      ),
    },
    {
      key: 'operationalStatus',
      header: 'Estatus',
      render: (m) => (
        <VortexStatusBadge
          status={m.operationalStatus === 'Disponible' ? 'success' : m.operationalStatus === 'EnRuta' ? 'info' : 'warning'}
          labelOverride={m.operationalStatus}
        />
      ),
    },
  ], []);
}

export function useVinColumns() {
  return useMemo<VortexDataTableColumn<VehicleVinTrackingItemDto>[]>(() => [
    {
      key: 'vinNumber',
      header: 'Número VIN (17 Dígitos)',
      render: (v) => <VortexCopyChip value={v.vinNumber} />,
    },
    {
      key: 'brandModel',
      header: 'Marca / Modelo',
      render: (v) => <span className="font-medium">{v.brand} {v.model}</span>,
    },
    {
      key: 'yearColor',
      header: 'Año / Color',
      render: (v) => <span className="text-xs">{v.modelYear} • {v.color}</span>,
    },
    {
      key: 'assignedCarHaulerNumber',
      header: 'Madrina Asignada',
      render: (v) => <span className="font-mono">{v.assignedCarHaulerNumber || 'Sin Asignar'}</span>,
    },
    {
      key: 'positionDeckIndex',
      header: 'Posición Piso',
      render: (v) => <span className="font-semibold">Slot #{v.positionDeckIndex}</span>,
    },
    {
      key: 'damage',
      header: 'Novedad / Daño',
      render: (v) => (
        v.hasTransitDamageReported ? (
          <span className="text-[var(--vtx-semanticCritText)] font-medium text-xs flex items-center gap-1">
            <ShieldAlert className="w-3.5 h-3.5" /> Con Daño
          </span>
        ) : (
          <span className="text-[var(--vtx-semanticOkText)] text-xs">Sin Novedad</span>
        )
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (v) => (
        <VortexStatusBadge
          status={v.status === 'Entregado' ? 'success' : v.status === 'EnTransito' ? 'info' : 'neutral'}
          labelOverride={v.status}
        />
      ),
    },
  ], []);
}

export function useRiggingColumns() {
  return useMemo<VortexDataTableColumn<CargoRiggingEquipmentAssignmentDto>[]>(() => [
    {
      key: 'assignmentFolio',
      header: 'Folio Asignación',
      render: (r) => <VortexCopyChip value={r.assignmentFolio} />,
    },
    {
      key: 'equipmentType',
      header: 'Tipo de Equipo',
      render: (r) => <span className="font-medium">{r.equipmentType}</span>,
    },
    {
      key: 'quantity',
      header: 'Piezas',
      render: (r) => <span className="font-bold">{r.quantity} pzas</span>,
    },
    {
      key: 'assignedTractorOrTrailerNumber',
      header: 'Unidad / Madrina',
      render: (r) => <span>{r.assignedTractorOrTrailerNumber}</span>,
    },
    {
      key: 'assignedOperatorName',
      header: 'Operador Responsable',
      render: (r) => <span>{r.assignedOperatorName}</span>,
    },
    {
      key: 'assignedDateUtc',
      header: 'Fecha Entrega',
      render: (r) => <span>{new Date(r.assignedDateUtc).toLocaleDateString('es-MX')}</span>,
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (r) => (
        <VortexStatusBadge
          status={r.status === 'Asignado' ? 'success' : 'neutral'}
          labelOverride={r.status}
        />
      ),
    },
  ], []);
}

export function useCargoColumns() {
  return useMemo<VortexDataTableColumn<CargoTypeClassificationDto>[]>(() => [
    {
      key: 'cargoCode',
      header: 'Código',
      render: (c) => <span className="font-mono font-bold">{c.cargoCode}</span>,
    },
    {
      key: 'name',
      header: 'Nombre / Tipo',
      render: (c) => <span className="font-semibold">{c.name}</span>,
    },
    {
      key: 'category',
      header: 'Categoría',
      render: (c) => <span>{c.category}</span>,
    },
    {
      key: 'maxAllowableWeightKg',
      header: 'Peso Máximo (Kg)',
      render: (c) => <span className="font-mono">{c.maxAllowableWeightKg.toLocaleString()} Kg</span>,
    },
    {
      key: 'requiresSpecialRiggingPermit',
      header: 'Permiso Rigging Especial',
      render: (c) => (
        <span className={c.requiresSpecialRiggingPermit ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'}>
          {c.requiresSpecialRiggingPermit ? 'Requerido' : 'Estándar'}
        </span>
      ),
    },
    {
      key: 'description',
      header: 'Descripción',
      render: (c) => <span className="text-xs text-[var(--vtx-textSecondary)]">{c.description}</span>,
    },
  ], []);
}
