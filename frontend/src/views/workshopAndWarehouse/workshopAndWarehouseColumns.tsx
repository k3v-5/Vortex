import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import { CheckCircle2, Package } from 'lucide-react';
import type {
  WorkshopWorkOrderDto,
  WorkOrderPartRequisitionDto,
  MechanicLaborActionDto,
  WarehouseStorageLocationDto,
  CatalogPartProductItemDto,
  PreconfiguredMaintenanceKitDto,
} from './types';

export const getWorkOrderColumns = (
  onComplete: (order: WorkshopWorkOrderDto) => void
): VortexDataTableColumn<WorkshopWorkOrderDto>[] => [
  {
    key: 'workOrderNumber',
    header: 'Folio Orden',
    className: 'font-mono font-bold text-[var(--vtx-semanticCryoText)]',
  },
  {
    key: 'unitCode',
    header: 'Unidad',
    className: 'font-medium text-[var(--vtx-textPrimary)]',
  },
  {
    key: 'trailerCode',
    header: 'Remolque',
    render: (o) => <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{o.trailerCode || '—'}</span>,
  },
  {
    key: 'workOrderType',
    header: 'Tipo',
  },
  {
    key: 'priority',
    header: 'Prioridad',
    render: (o) => (
      <span
        className={`text-xs px-2 py-0.5 rounded font-semibold ${
          o.priority === 'Urgente'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
            : o.priority === 'Alta'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
        }`}
      >
        {o.priority}
      </span>
    ),
  },
  {
    key: 'odometerReading',
    header: 'Odómetro',
    render: (o) => <span className="font-mono">{o.odometerReading.toLocaleString()} km</span>,
  },
  {
    key: 'totalLaborCost',
    header: 'Mano Obra',
    render: (o) => `$${o.totalLaborCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'totalPartsCost',
    header: 'Refacciones',
    render: (o) => `$${o.totalPartsCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'totalCost',
    header: 'Costo Total',
    className: 'font-bold',
    render: (o) => `$${o.totalCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (o) => (
      <VortexStatusBadge
        status={o.status === 'Completada' ? 'active' : o.status === 'Cancelada' ? 'inactive' : 'warning'}
        labelOverride={o.status}
      />
    ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    render: (o) => (
      <div className="flex items-center gap-1.5" onClick={(e) => e.stopPropagation()}>
        {o.status !== 'Completada' && o.status !== 'Cancelada' && (
          <VortexButton
            variant="primary"
            size="sm"
            icon={CheckCircle2}
            onClick={() => onComplete(o)}
          >
            Finalizar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const getPartRequisitionColumns = (
  onDispatch: (requisition: WorkOrderPartRequisitionDto) => void
): VortexDataTableColumn<WorkOrderPartRequisitionDto>[] => [
  {
    key: 'productCode',
    header: 'Clave Refacción',
    className: 'font-mono font-semibold',
  },
  {
    key: 'partDescription',
    header: 'Descripción',
    className: 'text-[var(--vtx-textPrimary)]',
  },
  {
    key: 'warehouseLocationCode',
    header: 'Ubicación',
    className: 'font-mono text-xs',
  },
  {
    key: 'quantityRequested',
    header: 'Solicitada',
    className: 'font-mono',
  },
  {
    key: 'quantityDispatched',
    header: 'Despachada',
    className: 'font-mono',
  },
  {
    key: 'unitCost',
    header: 'Costo Unitario',
    render: (r) => `$${r.unitCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'totalCost',
    header: 'Importe Total',
    className: 'font-bold',
    render: (r) => `$${r.totalCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (r) => (
      <VortexStatusBadge
        status={r.status === 'Surtida' ? 'active' : 'warning'}
        labelOverride={r.status}
      />
    ),
  },
  {
    key: 'actions',
    header: 'Acción Almacén',
    render: (r) =>
      r.status === 'Pendiente' ? (
        <VortexButton
          variant="primary"
          size="sm"
          icon={Package}
          onClick={() => onDispatch(r)}
        >
          Despachar
        </VortexButton>
      ) : null,
  },
];

export const mechanicLaborColumns: VortexDataTableColumn<MechanicLaborActionDto>[] = [
  {
    key: 'mechanicName',
    header: 'Mecánico / Operario',
    className: 'font-medium text-[var(--vtx-textPrimary)]',
  },
  {
    key: 'category',
    header: 'Especialidad',
  },
  {
    key: 'actionDescription',
    header: 'Actividad Realizada',
    className: 'text-[var(--vtx-textSecondary)]',
  },
  {
    key: 'hoursSpent',
    header: 'Horas Hombre',
    render: (a) => <span className="font-mono">{a.hoursSpent} hrs</span>,
  },
  {
    key: 'hourlyRate',
    header: 'Tarifa Horaria',
    render: (a) => `$${a.hourlyRate.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'totalLaborAmount',
    header: 'Monto Total',
    className: 'font-bold text-[var(--vtx-semanticOkText)]',
    render: (a) => `$${a.totalLaborAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'actionDateUtc',
    header: 'Fecha',
    render: (a) => <span className="text-xs text-[var(--vtx-textMuted)]">{new Date(a.actionDateUtc).toLocaleDateString('es-MX')}</span>,
  },
];

export const warehouseLocationColumns: VortexDataTableColumn<WarehouseStorageLocationDto>[] = [
  {
    key: 'warehouseCode',
    header: 'Código Bodega',
    className: 'font-mono font-bold',
  },
  {
    key: 'warehouseName',
    header: 'Nombre Bodega',
    className: 'text-[var(--vtx-textPrimary)]',
  },
  {
    key: 'aisle',
    header: 'Pasillo',
    className: 'font-mono text-xs',
  },
  {
    key: 'rack',
    header: 'Rack',
    className: 'font-mono text-xs',
  },
  {
    key: 'shelf',
    header: 'Nivel',
    className: 'font-mono text-xs',
  },
  {
    key: 'bin',
    header: 'Gaveta',
    className: 'font-mono text-xs',
  },
  {
    key: 'capacityVolumeM3',
    header: 'Capacidad (m³)',
    render: (l) => `${l.capacityVolumeM3} m³`,
  },
  {
    key: 'responsiblePerson',
    header: 'Responsable',
    className: 'text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]',
  },
  {
    key: 'isActive',
    header: 'Estatus',
    render: (l) => (
      <VortexStatusBadge
        status={l.isActive ? 'active' : 'neutral'}
        labelOverride={l.isActive ? 'Activa' : 'Inactiva'}
      />
    ),
  },
];

export const catalogPartColumns: VortexDataTableColumn<CatalogPartProductItemDto>[] = [
  {
    key: 'partCode',
    header: 'Clave Refacción',
    className: 'font-mono font-bold text-[var(--vtx-semanticCryoText)]',
  },
  {
    key: 'partName',
    header: 'Descripción',
    className: 'font-medium text-[var(--vtx-textPrimary)]',
  },
  {
    key: 'brandName',
    header: 'Marca',
    className: 'text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]',
  },
  {
    key: 'satProductServiceCode',
    header: 'ProdServ SAT',
    className: 'font-mono text-xs',
  },
  {
    key: 'barcodeSku',
    header: 'Código Barras',
    className: 'font-mono text-xs',
  },
  {
    key: 'currentStock',
    header: 'Stock Actual',
    render: (p) => (
      <span className={`font-mono font-bold ${p.currentStock <= p.minimumStock ? 'text-[var(--vtx-semanticCritText)] font-bold' : ''}`}>
        {p.currentStock}
      </span>
    ),
  },
  {
    key: 'minimumStock',
    header: 'Stock Mínimo',
    className: 'font-mono',
  },
  {
    key: 'unitCost',
    header: 'Costo Unitario',
    render: (p) => `$${p.unitCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'isActive',
    header: 'Estatus',
    render: (p) => (
      <VortexStatusBadge
        status={p.isActive ? 'active' : 'neutral'}
        labelOverride={p.isActive ? 'Activo' : 'Inactivo'}
      />
    ),
  },
];

export const maintenanceKitColumns: VortexDataTableColumn<PreconfiguredMaintenanceKitDto>[] = [
  {
    key: 'kitCode',
    header: 'Clave Kit',
    className: 'font-mono font-bold',
  },
  {
    key: 'kitName',
    header: 'Nombre del Paquete',
    className: 'font-medium text-[var(--vtx-textPrimary)]',
  },
  {
    key: 'maintenanceServiceType',
    header: 'Tipo de Servicio',
  },
  {
    key: 'estimatedLaborHours',
    header: 'Horas Estimadas',
    render: (k) => <span className="font-mono">{k.estimatedLaborHours} hrs</span>,
  },
  {
    key: 'standardKitCost',
    header: 'Costo Estándar',
    className: 'font-bold',
    render: (k) => `$${k.standardKitCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'includedItemsSummary',
    header: 'Refacciones Incluidas',
    className: 'text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]',
  },
  {
    key: 'isActive',
    header: 'Estatus',
    render: (k) => (
      <VortexStatusBadge
        status={k.isActive ? 'active' : 'neutral'}
        labelOverride={k.isActive ? 'Activo' : 'Inactivo'}
      />
    ),
  },
];
