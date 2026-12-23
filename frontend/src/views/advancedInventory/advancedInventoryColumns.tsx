import {
  Eye,
  AlertTriangle,
} from 'lucide-react';
import {
  AdvancedPhysicalInventoryAuditDto,
  WarehouseStockTransferDto,
  UreaTransferDispersionDto,
  InventoryValuationItemDto,
  WarehouseProductKitDto,
} from '../../types/modular-engine';
import {
  VortexDataGridColumn,
  VortexCopyChip,
  VortexStatusBadge,
  VortexIconButton,
  VortexButton,
} from '../../components/vortex';

interface AuditColumnCallbacks {
  onInspectAudit: (row: AdvancedPhysicalInventoryAuditDto) => void;
  onAddCount: (row: AdvancedPhysicalInventoryAuditDto) => void;
  onReconcileAudit: (auditId: number) => void;
  onApplyAdjustment: (auditId: number) => void;
}

export function createAuditColumns(
  callbacks: AuditColumnCallbacks
): VortexDataGridColumn<AdvancedPhysicalInventoryAuditDto>[] {
  return [
    {
      key: 'auditFolio',
      header: 'Folio Auditoría',
      width: 180,
      render: (row) => (
        <div className="flex items-center gap-2">
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{row.auditFolio}</span>
          <VortexCopyChip value={row.auditFolio} label="Copiar" />
        </div>
      ),
    },
    { key: 'warehouseName', header: 'Almacén', width: 240, render: (row) => row.warehouseName },
    {
      key: 'auditType',
      header: 'Tipo',
      width: 150,
      render: (row) => (
        <span className="px-2 py-0.5 rounded text-xs font-mono font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">
          {row.auditType}
        </span>
      ),
    },
    {
      key: 'totalItemsCounted',
      header: 'Partidas',
      width: 90,
      align: 'right',
      render: (row) => row.totalItemsCounted,
    },
    {
      key: 'totalTheoreticalCost',
      header: 'Teórico (MXN)',
      width: 140,
      align: 'right',
      render: (row) => `$${row.totalTheoreticalCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'totalPhysicalCost',
      header: 'Físico (MXN)',
      width: 140,
      align: 'right',
      render: (row) => `$${row.totalPhysicalCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'totalCostVariance',
      header: 'Varianza Neta',
      width: 140,
      align: 'right',
      render: (row) => (
        <span
          className={`font-mono font-bold ${
            row.totalCostVariance < 0
              ? 'text-[var(--vtx-semanticCritText)]'
              : 'text-[var(--vtx-semanticOkText)]'
          }`}
        >
          {row.totalCostVariance < 0 ? '-' : '+'}$
          {Math.abs(row.totalCostVariance).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      width: 130,
      align: 'center',
      render: (row) => {
        let badgeType: 'info' | 'success' | 'warning' | 'neutral' = 'neutral';
        if (row.status === 'APPLIED') badgeType = 'success';
        else if (row.status === 'RECONCILED') badgeType = 'info';
        else if (row.status === 'IN_PROGRESS') badgeType = 'warning';
        return <VortexStatusBadge status={badgeType} labelOverride={row.status} />;
      },
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 240,
      align: 'center',
      render: (row) => (
        <div className="flex items-center gap-1.5">
          <VortexIconButton
            icon={Eye}
            variant="ghost"
            size="xs"
            onClick={() => callbacks.onInspectAudit(row)}
            ariaLabel="Ver Detalle y Partidas"
            title="Ver Detalle y Partidas"
          />
          {row.status === 'IN_PROGRESS' && (
            <>
              <VortexButton
                variant="secondary"
                size="xs"
                onClick={() => callbacks.onAddCount(row)}
              >
                + Conteo
              </VortexButton>
              <VortexButton
                variant="primary"
                size="xs"
                onClick={() => callbacks.onReconcileAudit(row.id)}
              >
                Conciliar
              </VortexButton>
            </>
          )}
          {row.status === 'RECONCILED' && (
            <VortexButton
              variant="cryo"
              size="xs"
              onClick={() => callbacks.onApplyAdjustment(row.id)}
            >
              Aplicar Ajuste
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

interface TransferColumnCallbacks {
  onConfirmReceive: (row: WarehouseStockTransferDto) => void;
}

export function createTransferColumns(
  callbacks: TransferColumnCallbacks
): VortexDataGridColumn<WarehouseStockTransferDto>[] {
  return [
    {
      key: 'transferFolio',
      header: 'Folio Traspaso',
      width: 180,
      render: (row) => (
        <div className="flex items-center gap-2">
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{row.transferFolio}</span>
          <VortexCopyChip value={row.transferFolio} label="Copiar" />
        </div>
      ),
    },
    { key: 'originWarehouseName', header: 'Origen', width: 200, render: (row) => row.originWarehouseName },
    { key: 'destinationWarehouseName', header: 'Destino', width: 200, render: (row) => row.destinationWarehouseName },
    { key: 'carrierName', header: 'Transportista', width: 180, render: (row) => row.carrierName },
    {
      key: 'securitySealNumber',
      header: 'Sello de Seguridad',
      width: 140,
      align: 'center',
      render: (row) => <span className="font-mono text-xs font-semibold">{row.securitySealNumber || 'N/A'}</span>,
    },
    {
      key: 'totalItemsCount',
      header: 'Piezas',
      width: 90,
      align: 'right',
      render: (row) => row.totalItemsCount,
    },
    {
      key: 'totalEstimatedCost',
      header: 'Valor Total',
      width: 130,
      align: 'right',
      render: (row) => `$${row.totalEstimatedCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'transferStatus',
      header: 'Estatus',
      width: 120,
      align: 'center',
      render: (row) => {
        let badgeType: 'info' | 'success' | 'warning' | 'neutral' = 'neutral';
        if (row.transferStatus === 'RECEIVED') badgeType = 'success';
        else if (row.transferStatus === 'IN_TRANSIT') badgeType = 'warning';
        else if (row.transferStatus === 'PARTIAL') badgeType = 'info';
        return <VortexStatusBadge status={badgeType} labelOverride={row.transferStatus} />;
      },
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 180,
      align: 'center',
      render: (row) => (
        <div className="flex items-center gap-2">
          {row.transferStatus === 'IN_TRANSIT' && (
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => callbacks.onConfirmReceive(row)}
            >
              Confirmar Recepción
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export const ureaColumns: VortexDataGridColumn<UreaTransferDispersionDto>[] = [
  {
    key: 'dispersionFolio',
    header: 'Folio Despacho',
    width: 170,
    render: (row) => (
      <div className="flex items-center gap-2">
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{row.dispersionFolio}</span>
        <VortexCopyChip value={row.dispersionFolio} label="Copiar" />
      </div>
    ),
  },
  { key: 'originWarehouseName', header: 'Tanque Origen', width: 220, render: (row) => row.originWarehouseName },
  { key: 'targetVehicleEconomicNumber', header: 'Unidad / Pipa', width: 130, align: 'center', render: (row) => row.targetVehicleEconomicNumber },
  {
    key: 'litersDispatched',
    header: 'Litros Despachados',
    width: 150,
    align: 'right',
    render: (row) => `${row.litersDispatched.toLocaleString('es-MX')} L`,
  },
  {
    key: 'liquidDensityGramsCm3',
    header: 'Densidad (g/cm³)',
    width: 140,
    align: 'right',
    render: (row) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">
        {row.liquidDensityGramsCm3.toFixed(4)}
      </span>
    ),
  },
  {
    key: 'totalCostAmount',
    header: 'Importe Total',
    width: 130,
    align: 'right',
    render: (row) => `$${row.totalCostAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'status',
    header: 'Estatus',
    width: 120,
    align: 'center',
    render: (row) => <VortexStatusBadge status="success" labelOverride={row.status} />,
  },
];

export const criticalItemsColumns: VortexDataGridColumn<InventoryValuationItemDto>[] = [
  { key: 'productCode', header: 'Código', width: 140, render: (row) => <span className="font-mono font-bold">{row.productCode}</span> },
  { key: 'productName', header: 'Refacción / Insumo', width: 260, render: (row) => row.productName },
  { key: 'category', header: 'Familia', width: 160, render: (row) => row.category },
  {
    key: 'currentStockQuantity',
    header: 'Stock Actual',
    width: 110,
    align: 'right',
    render: (row) => <span className="font-bold text-[var(--vtx-textPrimary)]">{row.currentStockQuantity}</span>,
  },
  {
    key: 'minimumStockAlert',
    header: 'Mínimo Alerta',
    width: 110,
    align: 'right',
    render: (row) => row.minimumStockAlert,
  },
  {
    key: 'isBelowMinimum',
    header: 'Alerta Crítica',
    width: 130,
    align: 'center',
    render: (row) =>
      row.isBelowMinimum ? (
        <span className="inline-flex items-center gap-1 text-xs font-bold text-[var(--vtx-semanticCritText)]">
          <AlertTriangle className="w-3.5 h-3.5" /> REORDEN
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium">NORMAL</span>
      ),
  },
];

export const kitColumns: VortexDataGridColumn<WarehouseProductKitDto>[] = [
  { key: 'kitCode', header: 'Código Kit', width: 150, render: (row) => <span className="font-mono font-bold">{row.kitCode}</span> },
  { key: 'kitName', header: 'Nombre del Kit', width: 280, render: (row) => row.kitName },
  {
    key: 'maintenanceCategory',
    header: 'Categoría Mtto',
    width: 160,
    render: (row) => (
      <span className="px-2 py-0.5 rounded text-xs font-mono font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">
        {row.maintenanceCategory}
      </span>
    ),
  },
  {
    key: 'componentsCount',
    header: 'Componentes',
    width: 120,
    align: 'center',
    render: (row) => `${row.components.length} piezas`,
  },
  {
    key: 'estimatedTotalCost',
    header: 'Costo Kit (MXN)',
    width: 150,
    align: 'right',
    render: (row) => `$${row.estimatedTotalCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'isActive',
    header: 'Estatus',
    width: 110,
    align: 'center',
    render: (row) => (
      <VortexStatusBadge
        status={row.isActive ? 'success' : 'neutral'}
        labelOverride={row.isActive ? 'ACTIVO' : 'INACTIVO'}
      />
    ),
  },
];
