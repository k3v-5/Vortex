import type { VortexDataTableColumn } from '../../components/vortex';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import { Plus, CheckCircle2 } from 'lucide-react';
import type {
  PaymentSchedulingBatchDto,
  PaymentSchedulingItemDto,
  MassivePaymentDisbursementDto,
  WarehousePurchaseRequisitionDto,
  GoodsReceiptConfirmationDto,
} from './procurementPaymentTypes';

interface BatchColumnHandlers {
  onAddInvoice: (batch: PaymentSchedulingBatchDto) => void;
}

interface ReceiptColumnHandlers {
  onLiberate: (receiptId: number) => void;
}

export function getBatchColumns(handlers: BatchColumnHandlers): VortexDataTableColumn<PaymentSchedulingBatchDto>[] {
  return [
    {
      header: 'Folio Lote',
      accessor: 'batchFolio',
      render: (batch) => <span className="font-bold text-[var(--vtx-textPrimary)]">{batch.batchFolio}</span>,
    },
    {
      header: 'Fecha Pago',
      accessor: (batch) => new Date(batch.scheduledPaymentDateUtc).toLocaleDateString('es-MX'),
      render: (batch) => <span className="text-[var(--vtx-textSecondary)]">{new Date(batch.scheduledPaymentDateUtc).toLocaleDateString('es-MX')}</span>,
    },
    {
      header: 'Cuenta Bancaria',
      accessor: 'bankAccountNumber',
      render: (batch) => <span className="text-xs font-mono">{batch.bankAccountNumber}</span>,
    },
    {
      header: 'Partidas',
      accessor: 'totalItemsCount',
    },
    {
      header: 'Total Lote MXN',
      accessor: (batch) => `$${batch.totalBatchAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} ${batch.currencyCode}`,
      render: (batch) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${batch.totalBatchAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {batch.currencyCode}
        </span>
      ),
    },
    {
      header: 'Aprobador',
      accessor: (batch) => batch.approvedBy || '-',
      render: (batch) => <span className="text-[var(--vtx-textSecondary)]">{batch.approvedBy}</span>,
    },
    {
      header: 'Estado',
      render: (batch) => (
        <VortexStatusBadge
          status={batch.batchStatus === 'DISPERSADO' ? 'ACTIVE' : batch.batchStatus === 'PROGRAMADO' ? 'CRYO' : 'PENDING'}
          labelOverride={batch.batchStatus}
        />
      ),
    },
    {
      header: 'Acción',
      align: 'right',
      render: (batch) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={(e) => {
            e?.stopPropagation();
            handlers.onAddInvoice(batch);
          }}
        >
          <Plus className="w-3.5 h-3.5 mr-1" />
          Agregar Factura
        </VortexButton>
      ),
    },
  ];
}

export const batchItemColumns: VortexDataTableColumn<PaymentSchedulingItemDto>[] = [
  {
    header: 'Factura',
    accessor: 'supplierInvoiceFolio',
    render: (bItem) => <span className="font-bold text-[var(--vtx-textPrimary)]">{bItem.supplierInvoiceFolio}</span>,
  },
  {
    header: 'Proveedor',
    accessor: 'supplierName',
    render: (bItem) => <span className="text-[var(--vtx-textPrimary)]">{bItem.supplierName}</span>,
  },
  {
    header: 'Método',
    accessor: 'paymentMethodCode',
    render: (bItem) => <span className="font-mono text-xs">{bItem.paymentMethodCode}</span>,
  },
  {
    header: 'Saldo Anterior',
    accessor: (bItem) => `$${bItem.remainingBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (bItem) => <span className="text-[var(--vtx-textSecondary)]">${bItem.remainingBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Monto Programado',
    accessor: (bItem) => `$${bItem.scheduledAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (bItem) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        ${bItem.scheduledAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Comisión',
    accessor: (bItem) => `$${bItem.commissionAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} (${bItem.commissionPercentage}%)`,
    render: (bItem) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        ${bItem.commissionAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} ({bItem.commissionPercentage}%)
      </span>
    ),
  },
  {
    header: 'Estado',
    render: (bItem) => (
      <VortexStatusBadge
        status={bItem.paymentStatus === 'DISPERSADO' ? 'ACTIVE' : 'CRYO'}
        labelOverride={bItem.paymentStatus}
      />
    ),
  },
];

export const disbursementColumns: VortexDataTableColumn<MassivePaymentDisbursementDto>[] = [
  {
    header: 'Folio Dispersión',
    accessor: 'disbursementFolio',
    render: (d) => <span className="font-bold text-[var(--vtx-textPrimary)]">{d.disbursementFolio}</span>,
  },
  {
    header: 'Lote ID',
    accessor: (d) => `LOTE #${d.batchId}`,
    render: (d) => <span className="font-mono">LOTE #{d.batchId}</span>,
  },
  {
    header: 'Póliza Contable',
    accessor: (d) => d.accountingVoucherId ? `POL #${d.accountingVoucherId}` : 'Pendiente Contab',
    render: (d) => <span className="text-[var(--vtx-textSecondary)]">{d.accountingVoucherId ? `POL #${d.accountingVoucherId}` : 'Pendiente Contab'}</span>,
  },
  {
    header: 'Referencia Bancaria',
    accessor: 'bankingReference',
    render: (d) => <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)]">{d.bankingReference}</span>,
  },
  {
    header: 'Total Dispersado MXN',
    accessor: (d) => `$${d.totalDisbursedMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (d) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        ${d.totalDisbursedMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Fecha Ejecución',
    accessor: (d) => new Date(d.disbursementDateUtc).toLocaleDateString('es-MX'),
    render: (d) => <span className="text-[var(--vtx-textSecondary)]">{new Date(d.disbursementDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Operador',
    accessor: 'executedBy',
    render: (d) => <span className="text-xs">{d.executedBy}</span>,
  },
  {
    header: 'Comprobante',
    render: (d) => (
      <span className="font-mono text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
        {d.bankConfirmationSlip}
      </span>
    ),
  },
];

export const requisitionColumns: VortexDataTableColumn<WarehousePurchaseRequisitionDto>[] = [
  {
    header: 'Folio',
    accessor: 'requisitionFolio',
    render: (req) => <span className="font-bold text-[var(--vtx-textPrimary)]">{req.requisitionFolio}</span>,
  },
  {
    header: 'Depto',
    accessor: 'departmentCode',
    render: (req) => <span className="font-mono text-xs">{req.departmentCode}</span>,
  },
  {
    header: 'Solicitante',
    accessor: 'requestedBy',
    render: (req) => <span className="text-[var(--vtx-textPrimary)]">{req.requestedBy}</span>,
  },
  {
    header: 'Fecha Requerida',
    accessor: (req) => new Date(req.requiredDateUtc).toLocaleDateString('es-MX'),
    render: (req) => <span className="text-[var(--vtx-textSecondary)]">{new Date(req.requiredDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Costo Est. MXN',
    accessor: (req) => `$${req.estimatedCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (req) => <span className="font-medium">${req.estimatedCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Estado',
    render: (req) => (
      <VortexStatusBadge
        status={req.status === 'CONVERTIDA_OC' ? 'ACTIVE' : 'PENDING'}
        labelOverride={req.status}
      />
    ),
  },
  {
    header: 'OC Convertida',
    accessor: (req) => req.convertedToPurchaseOrderId ? `OC #${req.convertedToPurchaseOrderId}` : 'Pendiente',
    render: (req) => <span className="text-[var(--vtx-textSecondary)]">{req.convertedToPurchaseOrderId ? `OC #${req.convertedToPurchaseOrderId}` : 'Pendiente'}</span>,
  },
  {
    header: 'Justificación',
    accessor: (req) => req.justification || '-',
    render: (req) => <span className="text-xs text-[var(--vtx-textSecondary)]">{req.justification}</span>,
  },
];

export function getGoodsReceiptColumns(handlers: ReceiptColumnHandlers): VortexDataTableColumn<GoodsReceiptConfirmationDto>[] {
  return [
    {
      header: 'Folio Recepción',
      accessor: 'receiptFolio',
      render: (rcp) => <span className="font-bold text-[var(--vtx-textPrimary)]">{rcp.receiptFolio}</span>,
    },
    {
      header: 'Folio OC',
      accessor: 'purchaseOrderFolio',
      render: (rcp) => <span className="font-medium text-[var(--vtx-textPrimary)]">{rcp.purchaseOrderFolio}</span>,
    },
    {
      header: 'Almacén',
      accessor: 'warehouseName',
      render: (rcp) => <span className="text-[var(--vtx-textSecondary)]">{rcp.warehouseName}</span>,
    },
    {
      header: 'Recibido Por',
      accessor: 'receiverName',
    },
    {
      header: 'Fecha',
      accessor: (rcp) => new Date(rcp.receiptDateUtc).toLocaleDateString('es-MX'),
      render: (rcp) => <span className="text-[var(--vtx-textSecondary)]">{new Date(rcp.receiptDateUtc).toLocaleDateString('es-MX')}</span>,
    },
    {
      header: 'Discrepancia',
      render: (rcp) =>
        rcp.hasDiscrepancy ? (
          <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] font-medium">
            Sí: {rcp.discrepancyNotes}
          </span>
        ) : (
          <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] font-medium">
            Conforme
          </span>
        ),
    },
    {
      header: 'Factura Liberada',
      render: (rcp) => (
        <VortexStatusBadge
          status={rcp.isLiberated ? 'ACTIVE' : 'PENDING'}
          labelOverride={rcp.isLiberated ? 'LIBERADA' : 'PENDIENTE'}
        />
      ),
    },
    {
      header: 'Acción',
      align: 'right',
      render: (rcp) =>
        !rcp.isLiberated ? (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => handlers.onLiberate(rcp.id)}
          >
            <CheckCircle2 className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)] mr-1" />
            Liberar Factura
          </VortexButton>
        ) : (
          <span className="text-xs text-[var(--vtx-textSecondary)]">Liberada</span>
        ),
    },
  ];
}
