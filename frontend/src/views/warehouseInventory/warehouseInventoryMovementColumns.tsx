import { VortexDataTableColumn, VortexStatusBadge, VortexButton, VortexInput } from '../../components/vortex';
import {
  WarehouseMovementSummaryDto,
  WarehouseCyclicAuditSummaryDto,
} from '../../types/modular-engine';
import { Zap, Repeat, ShieldAlert } from 'lucide-react';

export const getExpressColumns = (): VortexDataTableColumn<WarehouseMovementSummaryDto>[] => [
  {
    header: 'Folio Movimiento',
    render: (m) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
        <Zap className="h-4 w-4 text-[var(--vtx-semanticWarnText)]" />
        {m.folio}
      </span>
    ),
  },
  {
    header: 'Fecha / Hora',
    render: (m) => <span className="text-xs text-[var(--vtx-textMuted)]">{new Date(m.documentDateUtc).toLocaleString('es-MX')}</span>,
  },
  {
    header: 'Almacén Origen',
    render: (m) => <span className="text-[var(--vtx-textSecondary)] font-mono text-xs">{m.sourceWarehouseCode}</span>,
  },
  {
    header: 'Eco / Unidad',
    render: (m) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{m.vehicleEcoNumber || 'N/A'}</span>,
  },
  {
    header: 'Mecánico Solicitante',
    render: (m) => <span className="text-[var(--vtx-textSecondary)]">{m.requesterEmployeeName}</span>,
  },
  {
    header: 'Almacenista Despachador',
    render: (m) => <span className="text-[var(--vtx-textSecondary)]">{m.dispatcherEmployeeName}</span>,
  },
  {
    header: 'Total Valuado',
    align: 'right',
    render: (m) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)] font-mono">
        ${m.totalCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (m) => {
      const badgeStatus = m.status === 2 ? 'ACTIVE' : 'WARNING';
      const label = m.status === 2 ? 'Completado' : 'En Proceso';
      return <VortexStatusBadge status={badgeStatus} labelOverride={label} />;
    },
  },
  {
    header: 'Firma Hash',
    render: (m) => (
      <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] px-1 py-0.5 rounded truncate max-w-[120px] inline-block">
        {m.integrityHash || 'N/A'}
      </span>
    ),
  },
];

export const getTransferColumns = (
  onOpenConfirmModal: (transfer: WarehouseMovementSummaryDto) => void
): VortexDataTableColumn<WarehouseMovementSummaryDto>[] => [
  {
    header: 'Folio Traspaso',
    render: (m) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
        <Repeat className="h-4 w-4 text-[var(--vtx-semanticCryoText)]" />
        {m.folio}
      </span>
    ),
  },
  {
    header: 'Fecha Despacho',
    render: (m) => <span className="text-xs text-[var(--vtx-textMuted)]">{new Date(m.documentDateUtc).toLocaleString('es-MX')}</span>,
  },
  {
    header: 'Ruta (Origen -> Destino)',
    render: (m) => (
      <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCryoText)] bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 rounded">
        {m.sourceWarehouseCode} &rarr; {m.targetWarehouseCode}
      </span>
    ),
  },
  {
    header: 'Despachador',
    render: (m) => <span className="text-[var(--vtx-textSecondary)]">{m.dispatcherEmployeeName}</span>,
  },
  {
    header: 'Receptor',
    render: (m) => <span className="text-[var(--vtx-textSecondary)]">{m.receiverEmployeeName || 'Pendiente'}</span>,
  },
  {
    header: 'Importe Valuado',
    align: 'right',
    render: (m) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)] font-mono">
        ${m.totalCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (m) => {
      const badgeStatus = m.status === 3 ? 'ACTIVE' : m.status === 2 ? 'PENDING' : 'INACTIVE';
      const label = m.status === 3 ? 'Completado' : m.status === 2 ? 'En Tránsito' : 'Borrador';
      return <VortexStatusBadge status={badgeStatus} labelOverride={label} />;
    },
  },
  {
    header: 'Acciones',
    align: 'center',
    render: (m) => (
      m.status === 2 ? (
        <VortexButton
          variant="success"
          size="sm"
          onClick={() => onOpenConfirmModal(m)}
        >
          Confirmar Recepción
        </VortexButton>
      ) : null
    ),
  },
];

export const getCyclicColumns = (): VortexDataTableColumn<WarehouseCyclicAuditSummaryDto>[] => [
  {
    header: 'Folio Conteo Cíclico',
    render: (a) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
        <ShieldAlert className="h-4 w-4 text-[var(--vtx-semanticCritText)]" />
        {a.auditFolio}
      </span>
    ),
  },
  {
    header: 'Fecha Programada',
    render: (a) => <span className="text-xs text-[var(--vtx-textMuted)]">{new Date(a.scheduledDateUtc).toLocaleDateString()}</span>,
  },
  {
    header: 'Almacén',
    render: (a) => <span className="text-[var(--vtx-textSecondary)] font-mono text-xs">{a.warehouseCode}</span>,
  },
  {
    header: 'Clasificación ABC',
    render: (a) => {
      const classLabel =
        a.abcClassificationFilter === 2
          ? 'Clase A'
          : a.abcClassificationFilter === 3
          ? 'Clase B'
          : a.abcClassificationFilter === 4
          ? 'Clase C'
          : 'Todos';
      return (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
          {classLabel}
        </span>
      );
    },
  },
  {
    header: 'Auditor Responsable',
    render: (a) => <span className="text-[var(--vtx-textSecondary)]">{a.auditorEmployeeName}</span>,
  },
  {
    header: 'Supervisor',
    render: (a) => <span className="text-[var(--vtx-textSecondary)]">{a.supervisorEmployeeName || 'N/A'}</span>,
  },
  {
    header: 'Partidas / Con Diferencia',
    align: 'center',
    render: (a) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{a.totalItemsAudited}</span>
        {a.itemsWithDiscrepancyCount > 0 && (
          <span className="ml-1 text-xs text-[var(--vtx-semanticCritText)] font-bold">
            ({a.itemsWithDiscrepancyCount} dif.)
          </span>
        )}
      </div>
    ),
  },
  {
    header: 'Discrepancia Neta',
    align: 'right',
    render: (a) => (
      <span
        className={`font-bold font-mono ${
          a.netDiscrepancyAmountMxn < 0
            ? 'text-[var(--vtx-semanticCritText)]'
            : a.netDiscrepancyAmountMxn > 0
            ? 'text-[var(--vtx-semanticOkText)]'
            : 'text-[var(--vtx-textSecondary)]'
        }`}
      >
        ${a.netDiscrepancyAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (a) => {
      const badgeStatus =
        a.status === 4
          ? 'ACTIVE'
          : a.status === 2
          ? 'PENDING'
          : 'WARNING';
      const label =
        a.status === 4
          ? 'Cerrada Conciliada'
          : a.status === 2
          ? 'En Conteo'
          : 'Programada';
      return <VortexStatusBadge status={badgeStatus} labelOverride={label} />;
    },
  },
];

export const getReconcileColumns = (
  reconcileCounts: { [sku: string]: number },
  onCountChange: (sku: string, value: number) => void
): VortexDataTableColumn<any>[] => [
  {
    header: 'SKU / Descripción',
    render: (item) => (
      <div>
        <span className="font-bold text-[var(--vtx-textPrimary)]">{item.productCode}</span>
        <div className="text-xs text-[var(--vtx-textMuted)]">{item.description}</div>
      </div>
    ),
  },
  {
    header: 'Teórico',
    align: 'right',
    render: (item) => <span className="font-bold text-[var(--vtx-textSecondary)]">{item.theoreticalStock}</span>,
  },
  {
    header: 'Físico Contado',
    align: 'right',
    render: (item) => {
      const counted = reconcileCounts[item.productCode] ?? item.theoreticalStock;
      return (
        <div className="w-24 ml-auto">
          <VortexInput
            type="number"
            value={String(counted)}
            onChange={(val) => onCountChange(item.productCode, Number(val))}
            className="text-right font-bold"
          />
        </div>
      );
    },
  },
  {
    header: 'Diferencia',
    align: 'right',
    render: (item) => {
      const counted = reconcileCounts[item.productCode] ?? item.theoreticalStock;
      const diff = counted - item.theoreticalStock;
      return (
        <span className={`font-bold ${diff < 0 ? 'text-[var(--vtx-semanticCritText)]' : diff > 0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-textMuted)]'}`}>
          {diff > 0 ? `+${diff}` : diff}
        </span>
      );
    },
  },
  {
    header: 'Ajuste ($)',
    align: 'right',
    render: (item) => {
      const counted = reconcileCounts[item.productCode] ?? item.theoreticalStock;
      const diff = counted - item.theoreticalStock;
      const costAdjustment = diff * (item.unitCost || 0);
      return (
        <span className={`font-mono text-xs font-semibold ${costAdjustment < 0 ? 'text-[var(--vtx-semanticCritText)]' : costAdjustment > 0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-textMuted)]'}`}>
          ${costAdjustment.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      );
    },
  },
];
