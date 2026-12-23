import { VortexStatusBadge } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import type {
  WarehouseMaterialRecoveryItem,
  WarehouseInterTransferItem,
  WarehouseConsignmentReconciliationItem,
} from './types';

export const getRecoveryColumns = (
  tokens: any
): VortexGridColumnConfig<WarehouseMaterialRecoveryItem>[] => [
  {
    key: 'recoveryFolio',
    label: 'Folio Recuperación',
    width: 140,
    pinned: true,
    render: (row) => (
      <span className="font-mono font-bold text-xs" style={{ color: tokens.accentPrimary }}>
        {row.recoveryFolio}
      </span>
    ),
  },
  {
    key: 'recoveredDescription',
    label: 'Refacción / Core Recuperado',
    width: 240,
    render: (row) => (
      <div className="flex flex-col">
        <span className="text-xs font-medium">{row.recoveredDescription}</span>
        <span className="font-mono text-[10px] opacity-75">Orig: {row.originalPartNumber}</span>
      </div>
    ),
  },
  {
    key: 'recoveryCondition',
    label: 'Condición Técnica',
    width: 140,
    align: 'center',
    render: (row) => (
      <VortexStatusBadge
        status={
          row.recoveryCondition === 'BUENO'
            ? 'OK'
            : row.recoveryCondition === 'REMANUFACTURABLE'
            ? 'WARNING'
            : 'ERROR'
        }
        labelOverride={row.recoveryCondition}
      />
    ),
  },
  {
    key: 'originUnitEconomicNumber',
    label: 'Origen (OT / Unidad)',
    width: 150,
    render: (row) => (
      <div className="flex flex-col text-xs font-mono">
        <span>Unidad: {row.originUnitEconomicNumber || 'N/A'}</span>
        <span className="text-[10px] opacity-75">OT: {row.originWorkOrderId || 'N/A'}</span>
      </div>
    ),
  },
  {
    key: 'assignedValuationAmount',
    label: 'Valuación Asignada',
    width: 130,
    align: 'right',
    render: (row) => (
      <span className="font-mono text-xs font-bold">
        ${row.assignedValuationAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    label: 'Estado',
    width: 120,
    align: 'center',
    render: (row) => <VortexStatusBadge status="OK" labelOverride={row.status} />,
  },
];

export const getTransferColumns = (
  tokens: any
): VortexGridColumnConfig<WarehouseInterTransferItem>[] => [
  {
    key: 'transferFolio',
    label: 'Folio Traspaso',
    width: 130,
    pinned: true,
    render: (row) => (
      <span className="font-mono font-bold text-xs" style={{ color: tokens.accentPrimary }}>
        {row.transferFolio}
      </span>
    ),
  },
  {
    key: 'sourceWarehouseName',
    label: 'Ruta de Traspaso (Origen → Destino)',
    width: 250,
    render: (row) => (
      <div className="flex flex-col text-xs">
        <span className="font-medium truncate">{row.sourceWarehouseName}</span>
        <span className="text-[10px] font-bold opacity-75">→ {row.destinationWarehouseName}</span>
      </div>
    ),
  },
  {
    key: 'carrierPersonOrUnit',
    label: 'Transportador / Unidad',
    width: 170,
    render: (row) => <span className="text-xs truncate">{row.carrierPersonOrUnit}</span>,
  },
  {
    key: 'totalItemsCount',
    label: 'Piezas',
    width: 90,
    align: 'right',
    render: (row) => <span className="font-mono text-xs font-bold">{row.totalItemsCount}</span>,
  },
  {
    key: 'totalTransferCost',
    label: 'Costo Total',
    width: 120,
    align: 'right',
    render: (row) => (
      <span className="font-mono text-xs font-bold">
        ${row.totalTransferCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'transferStatus',
    label: 'Estado',
    width: 120,
    align: 'center',
    render: (row) => (
      <VortexStatusBadge
        status={row.transferStatus === 'TRANSITO' ? 'WARNING' : 'COMPLETED'}
        labelOverride={row.transferStatus}
      />
    ),
  },
];

export const getConsignmentColumns = (
  tokens: any
): VortexGridColumnConfig<WarehouseConsignmentReconciliationItem>[] => [
  {
    key: 'reconciliationFolio',
    label: 'Folio Conciliación',
    width: 140,
    pinned: true,
    render: (row) => (
      <span className="font-mono font-bold text-xs" style={{ color: tokens.accentPrimary }}>
        {row.reconciliationFolio}
      </span>
    ),
  },
  {
    key: 'vendorName',
    label: 'Proveedor en Consigna',
    width: 230,
    render: (row) => (
      <div className="flex flex-col text-xs">
        <span className="font-medium truncate">{row.vendorName}</span>
        <span className="text-[10px] font-mono opacity-70">
          Periodo: {new Date(row.periodStartDateUtc).toLocaleDateString('es-MX')} -{' '}
          {new Date(row.periodEndDateUtc).toLocaleDateString('es-MX')}
        </span>
      </div>
    ),
  },
  {
    key: 'vendorInvoiceFolio',
    label: 'Factura Proveedor',
    width: 150,
    render: (row) => (
      <span className="font-mono text-xs font-semibold">{row.vendorInvoiceFolio || 'PENDIENTE'}</span>
    ),
  },
  {
    key: 'totalPartsConsumed',
    label: 'Consumo Pzas',
    width: 110,
    align: 'right',
    render: (row) => <span className="font-mono text-xs font-bold">{row.totalPartsConsumed}</span>,
  },
  {
    key: 'totalAmountPayable',
    label: 'Total a Liquidar',
    width: 130,
    align: 'right',
    render: (row) => (
      <span className="font-mono text-xs font-bold">
        ${row.totalAmountPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'reconciliationStatus',
    label: 'Estado',
    width: 120,
    align: 'center',
    render: (row) => (
      <VortexStatusBadge
        status={row.reconciliationStatus === 'CONCILIADA' ? 'OK' : 'WARNING'}
        labelOverride={row.reconciliationStatus}
      />
    ),
  },
];
