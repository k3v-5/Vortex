import { VortexDataTableColumn, VortexStatusBadge, VortexButton } from '../../components/vortex';
import {
  WarehouseInboundReceiptDto,
  WarehouseOutboundDispatchDto,
  PhysicalInventoryAuditDto,
} from '../../types/modular-engine';

export const getInboundColumns = (onReceiveAndStock: (id: number) => void): VortexDataTableColumn<WarehouseInboundReceiptDto>[] => [
  {
    header: 'Folio Entrada',
    render: (inb) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{inb.receiptFolio}</span>,
  },
  {
    header: 'Almacén Destino',
    render: (inb) => <span className="text-[var(--vtx-textSecondary)]">{inb.warehouseName}</span>,
  },
  {
    header: 'Proveedor / Remisión',
    render: (inb) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{inb.supplierName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">
          RFC: {inb.supplierRfc} | Rem/Fact: {inb.supplierInvoiceOrRemision}
        </div>
      </div>
    ),
  },
  {
    header: 'Fecha Recepción',
    render: (inb) => <span className="text-[var(--vtx-textSecondary)]">{new Date(inb.receiptDateUtc).toLocaleDateString()}</span>,
  },
  {
    header: 'Recibido Por',
    render: (inb) => <span className="text-[var(--vtx-textSecondary)]">{inb.receivedByEmployeeName}</span>,
  },
  {
    header: 'Total Importe',
    align: 'right',
    render: (inb) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        ${inb.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {inb.currency}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (inb) => {
      const badgeStatus =
        inb.status === 'ReceivedAndStocked'
          ? 'ACTIVE'
          : inb.status === 'PendingInspection'
          ? 'PENDING'
          : 'INACTIVE';
      return <VortexStatusBadge status={badgeStatus} labelOverride={inb.status} />;
    },
  },
  {
    header: 'Acciones',
    align: 'center',
    render: (inb) => (
      inb.status === 'PendingInspection' ? (
        <VortexButton
          variant="success"
          size="sm"
          onClick={() => onReceiveAndStock(inb.id)}
        >
          Ingresar a Stock
        </VortexButton>
      ) : null
    ),
  },
];

export const getOutboundColumns = (onAuthorizeAndDispatch: (id: number) => void): VortexDataTableColumn<WarehouseOutboundDispatchDto>[] => [
  {
    header: 'Folio Despacho',
    render: (outb) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{outb.dispatchFolio}</span>,
  },
  {
    header: 'Tipo Despacho',
    render: (outb) => <span className="text-[var(--vtx-textSecondary)]">{outb.dispatchType}</span>,
  },
  {
    header: 'Almacén Origen',
    render: (outb) => <span className="text-[var(--vtx-textSecondary)]">{outb.warehouseName}</span>,
  },
  {
    header: 'Destino / OT / Unidad',
    render: (outb) => (
      <div>
        {outb.vehicleEconomicNumber && (
          <span className="font-semibold text-[var(--vtx-textPrimary)]">
            Unidad: {outb.vehicleEconomicNumber}{' '}
          </span>
        )}
        {outb.workOrderId && (
          <span className="text-xs text-[var(--vtx-semanticCryoText)]">(OT #{outb.workOrderId})</span>
        )}
        {outb.destinationWarehouseName && (
          <div className="text-xs text-[var(--vtx-textMuted)]">
            Hacia: {outb.destinationWarehouseName}
          </div>
        )}
      </div>
    ),
  },
  {
    header: 'Solicitado Por',
    render: (outb) => <span className="text-[var(--vtx-textSecondary)]">{outb.requestedByEmployeeName}</span>,
  },
  {
    header: 'Costo Valuación',
    align: 'right',
    render: (outb) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">
        ${outb.totalCostValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (outb) => {
      const badgeStatus =
        outb.status === 'DeliveredAndClosed' || outb.status === 'Dispatched'
          ? 'ACTIVE'
          : outb.status === 'Draft'
          ? 'PENDING'
          : 'INACTIVE';
      return <VortexStatusBadge status={badgeStatus} labelOverride={outb.status} />;
    },
  },
  {
    header: 'Acciones',
    align: 'center',
    render: (outb) => (
      outb.status === 'Draft' ? (
        <VortexButton
          variant="primary"
          size="sm"
          onClick={() => onAuthorizeAndDispatch(outb.id)}
        >
          Autorizar y Despachar
        </VortexButton>
      ) : null
    ),
  },
];

export const getAuditColumns = (onOpenReconcileModal: (audit: PhysicalInventoryAuditDto) => void): VortexDataTableColumn<PhysicalInventoryAuditDto>[] => [
  {
    header: 'Folio Auditoría',
    render: (aud) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{aud.auditFolio}</span>,
  },
  {
    header: 'Almacén',
    render: (aud) => <span className="text-[var(--vtx-textSecondary)]">{aud.warehouseName}</span>,
  },
  {
    header: 'Tipo Auditoría',
    render: (aud) => <span className="text-[var(--vtx-textSecondary)]">{aud.auditType}</span>,
  },
  {
    header: 'Fecha Programada',
    render: (aud) => <span className="text-[var(--vtx-textSecondary)]">{new Date(aud.scheduledDateUtc).toLocaleDateString()}</span>,
  },
  {
    header: 'Auditor Responsable',
    render: (aud) => <span className="text-[var(--vtx-textSecondary)]">{aud.auditorEmployeeName}</span>,
  },
  {
    header: 'Partidas / Con Diferencia',
    align: 'center',
    render: (aud) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{aud.totalItemsAudited}</span>
        {aud.discrepantItemsCount > 0 && (
          <span className="ml-1 text-xs text-[var(--vtx-semanticCritText)] font-bold">
            ({aud.discrepantItemsCount} dif.)
          </span>
        )}
      </div>
    ),
  },
  {
    header: 'Ajuste Neto ($)',
    align: 'right',
    render: (aud) => (
      <span
        className={`font-bold ${
          aud.totalNetCostAdjustment < 0
            ? 'text-[var(--vtx-semanticCritText)]'
            : aud.totalNetCostAdjustment > 0
            ? 'text-[var(--vtx-semanticOkText)]'
            : 'text-[var(--vtx-textSecondary)]'
        }`}
      >
        ${aud.totalNetCostAdjustment.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (aud) => {
      const badgeStatus =
        aud.status === 'ReconciledAndAdjusted'
          ? 'ACTIVE'
          : aud.status === 'CountingInProgress'
          ? 'PENDING'
          : 'WARNING';
      return <VortexStatusBadge status={badgeStatus} labelOverride={aud.status} />;
    },
  },
  {
    header: 'Acciones',
    align: 'center',
    render: (aud) => (
      aud.status !== 'ReconciledAndAdjusted' ? (
        <VortexButton
          variant="primary"
          size="sm"
          onClick={() => onOpenReconcileModal(aud)}
        >
          Capturar y Conciliar
        </VortexButton>
      ) : null
    ),
  },
];
