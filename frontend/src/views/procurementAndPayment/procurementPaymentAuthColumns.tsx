import type { VortexDataTableColumn } from '../../components/vortex';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import { CheckCircle2, XCircle } from 'lucide-react';
import type {
  PurchaseOrderAuthorizationDto,
  PurchaseOrderLineItemDto,
  InvoicePurchaseOrderLinkDto,
  InvoicePartRelationshipDto,
} from './procurementPaymentTypes';

interface AuthColumnHandlers {
  onApprove: (auth: PurchaseOrderAuthorizationDto) => void;
  onReject: (auth: PurchaseOrderAuthorizationDto) => void;
}

export function getAuthColumns(handlers: AuthColumnHandlers): VortexDataTableColumn<PurchaseOrderAuthorizationDto>[] {
  return [
    {
      header: 'Folio OC',
      accessor: 'purchaseOrderFolio',
      render: (auth) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{auth.purchaseOrderFolio}</span>,
    },
    {
      header: 'Proveedor',
      accessor: 'supplierName',
      render: (auth) => <span className="text-[var(--vtx-textPrimary)]">{auth.supplierName}</span>,
    },
    {
      header: 'Monto MXN',
      accessor: (auth) => `$${auth.totalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      render: (auth) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${auth.totalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Escalonada',
      render: (auth) => (
        <span
          className={`inline-flex px-2 py-0.5 text-xs font-semibold rounded-full ${
            auth.requiresTieredAuthorization
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
              : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)] text-[var(--vtx-textSecondary)]'
          }`}
        >
          {auth.requiresTieredAuthorization ? 'Sí (Comité)' : 'Estándar'}
        </span>
      ),
    },
    {
      header: 'Estado',
      render: (auth) => (
        <VortexStatusBadge
          status={
            auth.authorizationStatus === 'AUTORIZADA'
              ? 'ACTIVE'
              : auth.authorizationStatus === 'RECHAZADA'
              ? 'CRITICAL'
              : 'PENDING'
          }
          labelOverride={auth.authorizationStatus}
        />
      ),
    },
    {
      header: 'Dictaminado Por',
      accessor: (auth) => auth.authorizedBy || '-',
      render: (auth) => <span className="text-[var(--vtx-textSecondary)]">{auth.authorizedBy || '-'}</span>,
    },
    {
      header: 'Base',
      accessor: 'operationalBaseCode',
      render: (auth) => <span className="text-[var(--vtx-textSecondary)]">{auth.operationalBaseCode}</span>,
    },
    {
      header: 'Acciones',
      align: 'right',
      render: (auth) =>
        auth.authorizationStatus === 'PENDIENTE' ? (
          <div className="flex items-center justify-end gap-2">
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => handlers.onApprove(auth)}
            >
              <CheckCircle2 className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)] mr-1" />
              Aprobar
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => handlers.onReject(auth)}
            >
              <XCircle className="w-3.5 h-3.5 text-[var(--vtx-semanticCritText)] mr-1" />
              Rechazar
            </VortexButton>
          </div>
        ) : (
          <span className="text-xs text-[var(--vtx-textSecondary)]">Concluido</span>
        ),
    },
  ];
}

export const lineItemColumns: VortexDataTableColumn<PurchaseOrderLineItemDto>[] = [
  {
    header: '#',
    accessor: 'lineItemNumber',
    render: (item) => <span className="font-mono text-[var(--vtx-textSecondary)]">{item.lineItemNumber}</span>,
  },
  {
    header: 'Código',
    accessor: 'productCode',
    render: (item) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{item.productCode}</span>,
  },
  {
    header: 'Descripción',
    accessor: 'description',
    render: (item) => <span className="text-[var(--vtx-textPrimary)]">{item.description}</span>,
  },
  {
    header: 'Categoría',
    render: (item) => (
      <span className="px-2 py-0.5 text-xs rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
        {item.partCategory}
      </span>
    ),
  },
  {
    header: 'Cantidad',
    accessor: (item) => `${item.quantity} ${item.unitOfMeasure}`,
  },
  {
    header: 'P. Unitario',
    accessor: (item) => `$${item.unitPriceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    header: 'IVA',
    accessor: (item) => `$${item.vatAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} (${item.vatRatePercentage}%)`,
  },
  {
    header: 'Total MXN',
    align: 'right',
    accessor: (item) => `$${item.totalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (item) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        ${item.totalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
];

export const invoicePartColumns: VortexDataTableColumn<InvoicePartRelationshipDto>[] = [
  {
    header: 'Factura',
    accessor: 'supplierInvoiceFolio',
    render: (part) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{part.supplierInvoiceFolio}</span>,
  },
  {
    header: 'Refacción',
    render: (part) => (
      <span className="text-[var(--vtx-textPrimary)]">
        <span className="font-semibold">{part.partCode}</span> - {part.partName}
      </span>
    ),
  },
  {
    header: 'Orden Servicio / Taller',
    render: (part) => (
      <span className="text-[var(--vtx-textSecondary)]">{part.workOrderId ? `OS #${part.workOrderId}` : 'Stock General'}</span>
    ),
  },
  {
    header: 'Cantidad',
    accessor: 'quantity',
  },
  {
    header: 'Costo Unitario',
    accessor: (part) => `$${part.unitCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    header: 'Almacén',
    accessor: 'warehouseCode',
    render: (part) => <span className="text-[var(--vtx-textSecondary)]">{part.warehouseCode}</span>,
  },
  {
    header: 'Tipo',
    render: (part) => (
      <span
        className={`px-2 py-0.5 text-xs rounded-full font-medium ${
          part.isInventoryItem
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
        }`}
      >
        {part.isInventoryItem ? 'Inventariable' : 'Gasto Directo'}
      </span>
    ),
  },
  {
    header: 'Costo Total',
    align: 'right',
    accessor: (part) => `$${part.totalCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (part) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        ${part.totalCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
];

export const invoiceLinkColumns: VortexDataTableColumn<InvoicePurchaseOrderLinkDto>[] = [
  {
    header: 'Factura',
    accessor: 'supplierInvoiceFolio',
    render: (link) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{link.supplierInvoiceFolio}</span>,
  },
  {
    header: 'Folio Fiscal (UUID)',
    accessor: 'fiscalUuid',
    render: (link) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{link.fiscalUuid}</span>,
  },
  {
    header: 'Folio OC',
    accessor: 'purchaseOrderFolio',
    render: (link) => <span className="font-medium text-[var(--vtx-textPrimary)]">{link.purchaseOrderFolio}</span>,
  },
  {
    header: 'Total Factura',
    accessor: (link) => `$${link.invoiceTotalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (link) => <span className="font-medium">${link.invoiceTotalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Monto Vinculado',
    accessor: (link) => `$${link.linkedAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (link) => (
      <span className="font-semibold text-[var(--vtx-semanticOkText)]">
        ${link.linkedAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Saldo Pendiente',
    accessor: (link) => `$${link.pendingBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (link) => <span className="text-[var(--vtx-textSecondary)]">${link.pendingBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Estado',
    render: (link) => (
      <VortexStatusBadge
        status={link.linkStatus === 'VINCULADA' ? 'ACTIVE' : 'PENDING'}
        labelOverride={link.linkStatus}
      />
    ),
  },
  {
    header: 'Observaciones',
    accessor: (link) => link.notes || '-',
    render: (link) => <span className="text-xs text-[var(--vtx-textSecondary)]">{link.notes || '-'}</span>,
  },
];
