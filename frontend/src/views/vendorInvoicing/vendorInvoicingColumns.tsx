import {
  VendorTaxInvoiceDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexButton,
  VortexCheckbox,
} from '../../components/vortex';
import {
  Eye,
  ShieldCheck,
  Key,
  Truck,
  XCircle,
} from 'lucide-react';

interface ColumnActions {
  onViewDetail: (inv: VendorTaxInvoiceDto) => void;
  onValidateSat: (inv: VendorTaxInvoiceDto) => void;
  onAuthorize: (inv: VendorTaxInvoiceDto) => void;
  onCarrier: (inv: VendorTaxInvoiceDto) => void;
  onCancel: (inv: VendorTaxInvoiceDto) => void;
}

export const createVaultColumns = (actions: ColumnActions): VortexDataTableColumn<VendorTaxInvoiceDto>[] => [
  {
    header: 'Folio Interno',
    accessor: 'internalFolio',
    render: (inv) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
        {inv.internalFolio}
        <div className="text-[10px] text-[var(--vtx-textMuted)] font-normal">{inv.series}-{inv.invoiceFolio}</div>
      </span>
    ),
  },
  {
    header: 'UUID Fiscal (CFDI 4.0)',
    accessor: 'fiscalUuid',
    render: (inv) => (
      <div>
        <div className="font-mono text-[11px] text-[var(--vtx-semanticCryoText)]" title={inv.fiscalUuid}>
          {inv.fiscalUuid.substring(0, 18)}...
        </div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">
          {new Date(inv.issuedAtUtc).toLocaleDateString('es-MX')}
        </div>
      </div>
    ),
  },
  {
    header: 'Proveedor / RFC',
    accessor: 'vendorLegalName',
    render: (inv) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{inv.vendorLegalName}</div>
        <div className="font-mono text-[10px] text-[var(--vtx-textMuted)]">{inv.vendorRfc}</div>
      </div>
    ),
  },
  {
    header: 'Categoría Gasto',
    accessor: 'expenseCategory',
    render: (inv) => (
      <span className="text-[11px] text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded-lg border border-[var(--vtx-borderStrong)]">
        {inv.expenseCategory}
      </span>
    ),
  },
  {
    header: 'Total CFDI',
    accessor: 'totalAmount',
    align: 'right',
    render: (inv) => (
      <div className="text-right">
        <div className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          ${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
        {inv.ivaWithholdingAmount > 0 && (
          <div className="text-[10px] text-[var(--vtx-semanticWarnText)] font-mono">
            Ret. IVA: ${inv.ivaWithholdingAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
        )}
      </div>
    ),
  },
  {
    header: 'Estatus SAT',
    accessor: 'satStatus',
    render: (inv) => (
      <div>
        <span
          className={`px-2 py-0.5 rounded-full text-[10px] font-bold border ${
            inv.satStatus === 'Vigente'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
              : inv.satStatus === 'Cancelado' || inv.satStatus === 'RechazadoListaNegra69B'
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border-[var(--vtx-semanticWarnBorder)]'
          }`}
        >
          {inv.satStatus}
        </span>
        {inv.blacklist69BStatus !== 'Limpio' && (
          <div className="text-[10px] text-[var(--vtx-semanticCritText)] font-bold mt-0.5">
            69-B: {inv.blacklist69BStatus}
          </div>
        )}
      </div>
    ),
  },
  {
    header: 'Aprobación CXP',
    accessor: 'approvalStatus',
    render: (inv) => (
      <div>
        <span
          className={`px-2 py-0.5 rounded-full text-[10px] font-bold border ${
            inv.approvalStatus === 'Aprobada' || inv.approvalStatus === 'Contabilizada'
              ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border-[var(--vtx-semanticCryoBorder)]'
              : inv.approvalStatus === 'Rechazada'
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
              : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] border-[var(--vtx-borderStrong)]'
          }`}
        >
          {inv.approvalStatus}
        </span>
        {inv.digitalSealSha256 && (
          <div className="text-[9px] font-mono text-[var(--vtx-semanticCryoText)] mt-0.5" title={`Sello: ${inv.digitalSealSha256}`}>
            Control ✓
          </div>
        )}
      </div>
    ),
  },
  {
    header: 'Acciones',
    align: 'right',
    render: (inv) => (
      <div className="flex items-center justify-end gap-1">
        <VortexButton
          size="xs"
          variant="ghost"
          icon={Eye}
          onClick={() => actions.onViewDetail(inv)}
          title="Ver Detalle y Addendas"
        />
        <VortexButton
          size="xs"
          variant="ghost"
          icon={ShieldCheck}
          onClick={() => actions.onValidateSat(inv)}
          title="Validar SAT y Lista Negra"
        />
        {(inv.approvalStatus === 'PendienteRevision' || inv.approvalStatus === 'EnAprobacion') && (
          <VortexButton
            size="xs"
            variant="ghost"
            icon={Key}
            onClick={() => actions.onAuthorize(inv)}
            title="Autorizar Factura CXP"
          />
        )}
        {(inv.expenseCategory === 'FletePermisionarioTercero' || inv.expenseCategory === 'ManiobrasYPensiones') && (
          <VortexButton
            size="xs"
            variant="ghost"
            icon={Truck}
            onClick={() => actions.onCarrier(inv)}
            title="Carta Porte Fletista"
          />
        )}
        {inv.satStatus !== 'Cancelado' && (
          <VortexButton
            size="xs"
            variant="ghost"
            icon={XCircle}
            onClick={() => actions.onCancel(inv)}
            title="Registrar Cancelación SAT"
          />
        )}
      </div>
    ),
  },
];

export const createBatchPostColumns = (
  selectedIds: number[],
  onToggleSelect: (id: number) => void
): VortexDataTableColumn<VendorTaxInvoiceDto>[] => [
  {
    header: 'Sel.',
    align: 'center',
    render: (inv) => (
      <VortexCheckbox
        checked={selectedIds.includes(inv.id)}
        onChange={() => onToggleSelect(inv.id)}
      />
    ),
  },
  {
    header: 'Folio Interno',
    accessor: 'internalFolio',
    render: (inv) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{inv.internalFolio}</span>,
  },
  {
    header: 'Proveedor',
    accessor: 'vendorLegalName',
    render: (inv) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{inv.vendorLegalName}</div>
        <div className="font-mono text-[10px] text-[var(--vtx-textMuted)]">{inv.vendorRfc}</div>
      </div>
    ),
  },
  {
    header: 'Categoría',
    accessor: 'expenseCategory',
  },
  {
    header: 'Subtotal',
    accessor: 'subtotalAmount',
    align: 'right',
    render: (inv) => <span className="font-mono">${inv.subtotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'IVA',
    accessor: 'ivaAmount',
    align: 'right',
    render: (inv) => <span className="font-mono">${inv.ivaAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Total',
    accessor: 'totalAmount',
    align: 'right',
    render: (inv) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Estatus Aprobación',
    accessor: 'approvalStatus',
    render: (inv) => (
      <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
        {inv.approvalStatus}
      </span>
    ),
  },
  {
    header: 'Póliza Contable',
    accessor: 'accountingJournalEntryFolio',
    render: (inv) =>
      inv.accountingJournalEntryFolio ? (
        <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">{inv.accountingJournalEntryFolio}</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">Pendiente</span>
      ),
  },
];
