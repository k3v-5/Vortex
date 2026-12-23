import {
  AlertTriangle,
  CheckCircle,
} from 'lucide-react';
import {
  VortexButton,
  VortexDataTableColumn,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  VendorTaxInvoiceValidationDto,
  DiotTaxTransactionRecordDto,
  DisbursementPaymentBeneficiaryDto,
} from '../../types/modular-engine';
import { formatCurrency } from './vendorContraReceiptColumns';

export const getTaxInvoicesColumns = (
  onValidate: (id: number) => void
): VortexDataTableColumn<VendorTaxInvoiceValidationDto>[] => [
  {
    header: 'Serie / Folio',
    render: (inv) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{inv.series} {inv.folio}</span>,
  },
  {
    header: 'UUID SAT',
    accessor: 'satUuid',
    render: (inv) => <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)]">{inv.satUuid.substring(0, 18)}...</span>,
  },
  {
    header: 'Emisor / RFC',
    accessor: 'issuerBusinessName',
    render: (inv) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{inv.issuerBusinessName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{inv.issuerRfc}</div>
      </div>
    ),
  },
  {
    header: 'Subtotal',
    accessor: 'subtotal',
    align: 'right',
    render: (inv) => <span className="text-[var(--vtx-textSecondary)]">{formatCurrency(inv.subtotal)}</span>,
  },
  {
    header: 'IVA 16%',
    accessor: 'vatTransferred16',
    align: 'right',
    render: (inv) => <span className="text-[var(--vtx-textSecondary)]">{formatCurrency(inv.vatTransferred16)}</span>,
  },
  {
    header: 'Total',
    accessor: 'total',
    align: 'right',
    render: (inv) => <span className="font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(inv.total)}</span>,
  },
  {
    header: 'Estatus SAT',
    accessor: 'satStatus',
    align: 'center',
    render: (inv) => (
      <VortexStatusBadge
        status={inv.satStatus === 'VIGENTE' ? 'active' : 'inactive'}
        labelOverride={inv.satStatus}
      />
    ),
  },
  {
    header: 'EFOS 69-B',
    align: 'center',
    render: (inv) =>
      inv.isEfosBlacklisted ? (
        <span className="inline-flex items-center gap-1 px-2 py-0.5 text-xs rounded-full font-medium bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
          <AlertTriangle className="w-3 h-3 text-[var(--vtx-semanticCritText)]" />
          EFOS DETECTADO
        </span>
      ) : (
        <span className="inline-flex items-center gap-1 px-2 py-0.5 text-xs rounded-full font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
          <CheckCircle className="w-3 h-3 text-[var(--vtx-semanticOkText)]" />
          LIMPIO
        </span>
      ),
  },
  {
    header: 'Validar',
    align: 'center',
    render: (inv) => (
      <VortexButton
        size="xs"
        variant="secondary"
        onClick={() => onValidate(inv.id)}
      >
        Validar SAT
      </VortexButton>
    ),
  },
];

export const getDiotColumns = (): VortexDataTableColumn<DiotTaxTransactionRecordDto>[] => [
  {
    header: 'Tipo Tercero',
    render: (rec) => (
      <span className="text-xs font-semibold text-[var(--vtx-semanticCryoText)] font-mono">
        {rec.vendorType} ({rec.operationType})
      </span>
    ),
  },
  {
    header: 'Proveedor / RFC',
    accessor: 'vendorBusinessName',
    render: (rec) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{rec.vendorBusinessName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{rec.vendorRfc}</div>
      </div>
    ),
  },
  {
    header: 'UUID Comprobante',
    accessor: 'satUuid',
    render: (rec) => (
      <span className="font-mono text-xs text-[var(--vtx-textMuted)]">
        {rec.satUuid ? rec.satUuid.substring(0, 16) + '...' : '-'}
      </span>
    ),
  },
  {
    header: 'Base 16%',
    accessor: 'baseAmount16Vat',
    align: 'right',
    render: (rec) => <span className="text-[var(--vtx-textSecondary)]">{formatCurrency(rec.baseAmount16Vat)}</span>,
  },
  {
    header: 'IVA 16%',
    accessor: 'paidVat16Amount',
    align: 'right',
    render: (rec) => <span className="text-[var(--vtx-semanticOkText)] font-medium">{formatCurrency(rec.paidVat16Amount)}</span>,
  },
  {
    header: 'Ret. IVA',
    accessor: 'retainedVatAmount',
    align: 'right',
    render: (rec) => <span className="text-[var(--vtx-semanticCritText)]">{formatCurrency(rec.retainedVatAmount)}</span>,
  },
  {
    header: 'Total Pagado',
    accessor: 'totalDisbursedPaymentAmount',
    align: 'right',
    render: (rec) => <span className="font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(rec.totalDisbursedPaymentAmount)}</span>,
  },
  {
    header: 'Declarado',
    align: 'center',
    render: (rec) => (
      <VortexStatusBadge
        status={rec.isIncludedInOfficialDeclarationFile ? 'active' : 'pending'}
        labelOverride={rec.isIncludedInOfficialDeclarationFile ? 'LOTE GENERADO' : 'PENDIENTE'}
      />
    ),
  },
];

export const getBeneficiariesColumns = (): VortexDataTableColumn<DisbursementPaymentBeneficiaryDto>[] => [
  {
    header: 'Código',
    accessor: 'beneficiaryCode',
    render: (b) => <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{b.beneficiaryCode}</span>,
  },
  {
    header: 'Beneficiario / RFC',
    accessor: 'businessName',
    render: (b) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{b.businessName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{b.rfc}</div>
      </div>
    ),
  },
  {
    header: 'Banco',
    accessor: 'bankName',
    render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.bankName}</span>,
  },
  {
    header: 'CLABE Interbancaria (18)',
    accessor: 'bankClabe',
    render: (b) => <span className="font-mono text-xs text-[var(--vtx-semanticOkText)] tracking-wider">{b.bankClabe}</span>,
  },
  {
    header: 'Días Crédito',
    accessor: 'creditDaysDefault',
    align: 'center',
    render: (b) => <span className="font-medium text-[var(--vtx-textPrimary)]">{b.creditDaysDefault} días</span>,
  },
  {
    header: 'Límite Crédito',
    accessor: 'creditLimitAmount',
    align: 'right',
    render: (b) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(b.creditLimitAmount)}</span>,
  },
  {
    header: 'Estatus',
    accessor: 'isActive',
    align: 'center',
    render: (b) => (
      <VortexStatusBadge
        status={b.isActive ? 'active' : 'inactive'}
        labelOverride={b.isActive ? 'ACTIVO' : 'INACTIVO'}
      />
    ),
  },
];
