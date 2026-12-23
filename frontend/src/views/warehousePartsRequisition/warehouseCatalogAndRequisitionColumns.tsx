import { AlertTriangle } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import type {
  WarehousePartCatalogItem,
  WarehouseRequisitionItem,
  WarehouseStockMovementItem,
} from './types';

export const getPartCatalogColumns = (
  tokens: any
): VortexGridColumnConfig<WarehousePartCatalogItem>[] => [
  {
    key: 'partNumber',
    label: 'No. Parte',
    width: 140,
    pinned: true,
    render: (row) => (
      <span className="font-mono font-bold text-xs" style={{ color: tokens.accentPrimary }}>
        {row.partNumber}
      </span>
    ),
  },
  {
    key: 'description',
    label: 'Descripción de Refacción',
    width: 250,
    render: (row) => (
      <div className="flex flex-col">
        <span className="font-medium text-xs truncate">{row.description}</span>
        <span className="text-[10px] opacity-70">
          Ubic: {row.binLocation || 'SIN ASIGNAR'} · {row.category}
        </span>
      </div>
    ),
  },
  {
    key: 'currentStock',
    label: 'Stock Actual',
    width: 110,
    align: 'right',
    render: (row) => (
      <div className="flex items-center justify-end gap-1.5 font-mono text-xs">
        {row.isBelowMinimumAlert && (
          <AlertTriangle className="w-3.5 h-3.5" style={{ color: tokens.semanticCritText }} />
        )}
        <span
          className="font-bold"
          style={{ color: row.isBelowMinimumAlert ? tokens.semanticCritText : tokens.textPrimary }}
        >
          {row.currentStock} {row.unitOfMeasure}
        </span>
      </div>
    ),
  },
  {
    key: 'minimumStock',
    label: 'Mínimo / Reorden',
    width: 130,
    align: 'center',
    render: (row) => (
      <span className="text-xs font-mono opacity-80">
        {row.minimumStock} / {row.reorderPoint}
      </span>
    ),
  },
  {
    key: 'averageUnitCost',
    label: 'Costo Promedio',
    width: 130,
    align: 'right',
    render: (row) => (
      <span className="text-xs font-mono font-medium">
        ${row.averageUnitCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {row.currency}
      </span>
    ),
  },
  {
    key: 'isConsignment',
    label: 'Régimen',
    width: 120,
    align: 'center',
    render: (row) => (
      <VortexStatusBadge
        status={row.isConsignment ? 'WARNING' : 'OK'}
        labelOverride={row.isConsignment ? 'CONSIGNACIÓN' : 'PROPIO'}
      />
    ),
  },
  {
    key: 'requiresSerialNumberTracking',
    label: 'Trazabilidad',
    width: 120,
    align: 'center',
    render: (row) => (
      <span className="text-[11px] font-mono">
        {row.requiresSerialNumberTracking ? 'N/S OBLIGATORIO' : 'ESTÁNDAR'}
      </span>
    ),
  },
];

export const getRequisitionColumns = (
  tokens: any,
  onApprove: (id: number) => void,
  onOpenDetail: (row: WarehouseRequisitionItem) => void
): VortexGridColumnConfig<WarehouseRequisitionItem>[] => [
  {
    key: 'requisitionFolio',
    label: 'Folio Requisición',
    width: 140,
    pinned: true,
    render: (row) => (
      <span className="font-mono font-bold text-xs" style={{ color: tokens.accentPrimary }}>
        {row.requisitionFolio}
      </span>
    ),
  },
  {
    key: 'workOrderFolio',
    label: 'Orden Trabajo / Unidad',
    width: 160,
    render: (row) => (
      <div className="flex flex-col">
        <span className="font-mono text-xs font-semibold">{row.workOrderFolio || 'N/A'}</span>
        <span className="text-[10px] opacity-70">Unidad: {row.unitEconomicNumber || 'GENERAL'}</span>
      </div>
    ),
  },
  {
    key: 'requestedBy',
    label: 'Solicitante / Prioridad',
    width: 170,
    render: (row) => (
      <div className="flex flex-col">
        <span className="text-xs truncate">{row.requestedBy}</span>
        <span className="text-[10px] font-mono uppercase opacity-75">Prioridad: {row.priority}</span>
      </div>
    ),
  },
  {
    key: 'totalEstimatedCost',
    label: 'Total Estimado',
    width: 130,
    align: 'right',
    render: (row) => (
      <span className="font-mono text-xs font-bold">
        ${row.totalEstimatedCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'requisitionStatus',
    label: 'Estado',
    width: 130,
    align: 'center',
    render: (row) => {
      const map: Record<string, 'ON_TIME' | 'WARNING' | 'COMPLETED' | 'STANDBY'> = {
        PENDIENTE: 'WARNING',
        AUTORIZADA: 'ON_TIME',
        DESPACHADA: 'COMPLETED',
        CANCELADA: 'STANDBY',
      };
      return (
        <VortexStatusBadge
          status={map[row.requisitionStatus] || 'INFO'}
          labelOverride={row.requisitionStatus}
        />
      );
    },
  },
  {
    key: 'actions',
    label: 'Acciones',
    width: 150,
    align: 'center',
    render: (row) => (
      <div className="flex items-center justify-center gap-1.5">
        {row.requisitionStatus === 'PENDIENTE' && (
          <VortexButton
            size="sm"
            variant="primary"
            onClick={(e) => {
              e?.stopPropagation();
              onApprove(row.id);
            }}
          >
            Autorizar
          </VortexButton>
        )}
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={(e) => {
            e?.stopPropagation();
            onOpenDetail(row);
          }}
        >
          Ver
        </VortexButton>
      </div>
    ),
  },
];

export const getMovementColumns = (
  tokens: any
): VortexGridColumnConfig<WarehouseStockMovementItem>[] => [
  {
    key: 'movementFolio',
    label: 'Folio Movimiento',
    width: 140,
    pinned: true,
    render: (row) => (
      <span className="font-mono font-bold text-xs" style={{ color: tokens.accentPrimary }}>
        {row.movementFolio}
      </span>
    ),
  },
  {
    key: 'movementType',
    label: 'Tipo Movimiento',
    width: 170,
    render: (row) => {
      const isEntry = row.movementType.startsWith('ENTRADA');
      return (
        <VortexStatusBadge
          status={isEntry ? 'OK' : 'INFO'}
          labelOverride={row.movementType.replace(/_/g, ' ')}
        />
      );
    },
  },
  {
    key: 'partNumber',
    label: 'Refacción',
    width: 220,
    render: (row) => (
      <div className="flex flex-col">
        <span className="font-mono text-xs font-semibold">{row.partNumber}</span>
        <span className="text-[10px] opacity-75 truncate">{row.description}</span>
      </div>
    ),
  },
  {
    key: 'quantity',
    label: 'Cantidad',
    width: 100,
    align: 'right',
    render: (row) => <span className="font-mono font-bold text-xs">{row.quantity}</span>,
  },
  {
    key: 'serialNumber',
    label: 'No. Serie / Ref',
    width: 160,
    render: (row) => (
      <div className="flex flex-col">
        <span className="font-mono text-[11px] font-medium">{row.serialNumber || 'SIN SERIE'}</span>
        <span className="text-[10px] opacity-70">Ref: {row.referenceFolio || 'N/A'}</span>
      </div>
    ),
  },
  {
    key: 'recipientPerson',
    label: 'Receptor / Fecha',
    width: 160,
    render: (row) => (
      <div className="flex flex-col">
        <span className="text-xs truncate">{row.recipientPerson || 'S/N'}</span>
        <span className="text-[10px] opacity-70">
          {new Date(row.movementDateUtc).toLocaleDateString('es-MX')}
        </span>
      </div>
    ),
  },
  {
    key: 'totalAmount',
    label: 'Total Movimiento',
    width: 130,
    align: 'right',
    render: (row) => (
      <span className="font-mono text-xs font-bold">
        ${row.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
];
