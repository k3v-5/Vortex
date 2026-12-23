import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { CheckCircle2 } from 'lucide-react';
import type {
  DirectWarehouseReceiptDto,
  SupplierInvoiceMatchRecordDto,
  UpdateInvoicePaymentStatusRequest,
} from '../../types/modular-engine';

interface ReceiptColumnsOptions {
  tokens: any;
}

export function getReceiptColumns({
  tokens,
}: ReceiptColumnsOptions): VortexDataTableColumn<DirectWarehouseReceiptDto>[] {
  return [
    {
      id: 'receiptFolio',
      header: 'Folio Entrada',
      accessor: 'receiptFolio',
      sortable: true,
      render: (row) => (
        <span className="font-mono font-medium" style={{ color: tokens.accentPrimary }}>
          {row.receiptFolio}
        </span>
      ),
    },
    {
      id: 'receiptDate',
      header: 'Fecha',
      accessor: 'receiptDate',
      render: (row) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {new Date(row.receiptDate).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      id: 'supplierName',
      header: 'Proveedor',
      accessor: 'supplierName',
      sortable: true,
      render: (row) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {row.supplierName}
        </span>
      ),
    },
    {
      id: 'warehouseName',
      header: 'Almacén',
      accessor: 'warehouseName',
      render: (row) => <span className="text-xs" style={{ color: tokens.textMuted }}>{row.warehouseName}</span>,
    },
    {
      id: 'referenceDocumentNumber',
      header: 'Documento Ref.',
      accessor: 'referenceDocumentNumber',
      render: (row) => (
        <span className="font-mono text-xs" style={{ color: tokens.textPrimary }}>
          {row.referenceDocumentNumber}
        </span>
      ),
    },
    {
      id: 'vehicleEconomicNumber',
      header: 'Unidad Auxiliada',
      accessor: 'vehicleEconomicNumber',
      align: 'center',
      render: (row) => (
        <span className="font-mono text-xs" style={{ color: tokens.accentPrimary }}>
          {row.vehicleEconomicNumber || 'N/A'}
        </span>
      ),
    },
    {
      id: 'totalAmount',
      header: 'Importe Total',
      accessor: 'totalAmount',
      align: 'right',
      render: (row) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          ${row.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      accessor: 'status',
      align: 'center',
      render: (row) => <VortexStatusBadge status={row.status} />,
    },
  ];
}

interface InvoiceColumnsOptions {
  tokens: any;
  setSelectedInvoiceRecord: (row: SupplierInvoiceMatchRecordDto) => void;
  setPaymentStatusForm: (form: UpdateInvoicePaymentStatusRequest) => void;
  setIsPaymentStatusModalOpen: (open: boolean) => void;
}

export function getInvoiceColumns({
  tokens,
  setSelectedInvoiceRecord,
  setPaymentStatusForm,
  setIsPaymentStatusModalOpen,
}: InvoiceColumnsOptions): VortexDataTableColumn<SupplierInvoiceMatchRecordDto>[] {
  return [
    {
      id: 'folioUuid',
      header: 'Folio / UUID',
      accessor: 'invoiceSeriesFolio',
      sortable: true,
      render: (row) => (
        <div>
          <div className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>{row.invoiceSeriesFolio}</div>
          <div className="font-mono text-xs truncate max-w-xs" style={{ color: tokens.textMuted }}>{row.fiscalUuid}</div>
        </div>
      ),
    },
    {
      id: 'supplier',
      header: 'Proveedor',
      accessor: 'supplierName',
      sortable: true,
      render: (row) => (
        <div>
          <div className="font-medium" style={{ color: tokens.textPrimary }}>{row.supplierName}</div>
          <div className="text-xs" style={{ color: tokens.textMuted }}>RFC: {row.supplierRfc}</div>
        </div>
      ),
    },
    {
      id: 'purchaseOrderFolio',
      header: 'OC Vinculada',
      accessor: 'purchaseOrderFolio',
      align: 'center',
      render: (row) => <span className="font-mono text-xs" style={{ color: tokens.textPrimary }}>{row.purchaseOrderFolio || 'Sin OC'}</span>,
    },
    {
      id: 'subtotal',
      header: 'Subtotal',
      accessor: 'subtotal',
      align: 'right',
      render: (row) => (
        <span className="font-mono text-xs" style={{ color: tokens.textMuted }}>
          ${row.subtotal.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'taxAmount',
      header: 'IVA',
      accessor: 'taxAmount',
      align: 'right',
      render: (row) => (
        <span className="font-mono text-xs" style={{ color: tokens.textMuted }}>
          ${row.taxAmount.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'total',
      header: 'Total',
      accessor: 'total',
      align: 'right',
      render: (row) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          ${row.total.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} {row.currency}
        </span>
      ),
    },
    {
      id: 'evidence',
      header: 'Evidencias',
      align: 'center',
      render: (row) => (
        <span className="text-xs">
          {row.proofAttachmentFileName ? (
            <span className="inline-flex items-center text-[var(--vtx-semanticOkText)] font-semibold gap-1">
              <CheckCircle2 className="w-3.5 h-3.5" />
              Adjunto
            </span>
          ) : (
            <span style={{ color: tokens.textMuted }}>Pendiente</span>
          )}
        </span>
      ),
    },
    {
      id: 'treasuryPaymentStatus',
      header: 'Tesorería',
      accessor: 'treasuryPaymentStatus',
      align: 'center',
      render: (row) => <VortexStatusBadge status={row.treasuryPaymentStatus} />,
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (row) =>
        row.treasuryPaymentStatus !== 'PAGADO' ? (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => {
              setSelectedInvoiceRecord(row);
              setPaymentStatusForm({
                invoiceMatchId: row.id,
                treasuryPaymentStatus: 'PAGADO',
                scheduledPaymentDate: new Date().toISOString().slice(0, 10),
              });
              setIsPaymentStatusModalOpen(true);
            }}
          >
            Registrar Pago
          </VortexButton>
        ) : null,
    },
  ];
}
