import { CheckCircle2, AlertTriangle } from 'lucide-react';
import { VortexDataTableColumn } from '../../components/vortex';
import {
  BankingInstitutionDto,
  TreasuryMovementDto,
  InterbankTransferDto,
  BankStatementImportItemDto,
  BeneficiaryBankAccountDto,
} from '../../types/modular-engine';

export const formatCurrency = (amount: number, currency: string = 'MXN') => {
  return new Intl.NumberFormat('es-MX', { style: 'currency', currency }).format(amount);
};

export const institutionColumns: VortexDataTableColumn<BankingInstitutionDto>[] = [
  {
    header: 'Clave SAT',
    render: (b) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{b.bankCode}</span>,
  },
  {
    header: 'Nombre Corto',
    render: (b) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.name}</span>,
  },
  {
    header: 'Razón Social',
    render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.businessName}</span>,
  },
  {
    header: 'RFC Banco',
    render: (b) => <span className="font-mono text-[var(--vtx-textSecondary)]">{b.rfc}</span>,
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (b) => (
      <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] text-xs font-semibold">
        {b.status}
      </span>
    ),
  },
];

export const movementColumns: VortexDataTableColumn<TreasuryMovementDto>[] = [
  {
    header: 'Folio',
    render: (m) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{m.folio}</span>,
  },
  {
    header: 'Fecha Op.',
    render: (m) => <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{new Date(m.operationDate).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Cuenta Corporativa',
    render: (m) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)] block">{m.accountAlias}</span>
        <span className="text-[var(--vtx-textMuted)] block text-xs font-mono">{m.accountNumber}</span>
      </div>
    ),
  },
  {
    header: 'Tipo',
    render: (m) => (
      <span
        className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
          m.movementType.includes('INGRESO') || m.movementType.includes('ENTRADA')
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
        }`}
      >
        {m.movementType}
      </span>
    ),
  },
  {
    header: 'Concepto & Beneficiario',
    render: (m) => (
      <div>
        <span className="text-[var(--vtx-textPrimary)] block font-medium">{m.concept}</span>
        {m.beneficiaryName && (
          <span className="text-[var(--vtx-textMuted)] text-xs block">
            Tercero: {m.beneficiaryName} {m.beneficiaryRfc ? `(${m.beneficiaryRfc})` : ''}
          </span>
        )}
      </div>
    ),
  },
  {
    header: 'Importe',
    align: 'right',
    render: (m) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
        {formatCurrency(m.amount, m.currency)}
      </span>
    ),
  },
  {
    header: 'Conciliado',
    align: 'center',
    render: (m) =>
      m.isReconciled ? (
        <span className="inline-flex items-center gap-1 text-[var(--vtx-semanticOkText)] text-xs font-semibold">
          <CheckCircle2 className="w-3.5 h-3.5" /> Sí
        </span>
      ) : (
        <span className="inline-flex items-center gap-1 text-[var(--vtx-semanticWarnText)] text-xs font-semibold">
          <AlertTriangle className="w-3.5 h-3.5" /> Tránsito
        </span>
      ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (m) => (
      <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] text-xs">
        {m.status}
      </span>
    ),
  },
];

export const transferColumns: VortexDataTableColumn<InterbankTransferDto>[] = [
  {
    header: 'Folio Traspaso',
    render: (t) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{t.transferFolio}</span>,
  },
  {
    header: 'Fecha',
    render: (t) => <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{new Date(t.transferDate).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Cuenta Origen',
    render: (t) => (
      <div>
        <span className="font-semibold text-[var(--vtx-semanticCritText)] block">{t.sourceAccountAlias}</span>
        <span className="text-[var(--vtx-textMuted)] block text-xs font-mono">{t.sourceAccountNumber}</span>
      </div>
    ),
  },
  {
    header: 'Cuenta Destino',
    render: (t) => (
      <div>
        <span className="font-semibold text-[var(--vtx-semanticOkText)] block">{t.targetAccountAlias}</span>
        <span className="text-[var(--vtx-textMuted)] block text-xs font-mono">{t.targetAccountNumber}</span>
      </div>
    ),
  },
  {
    header: 'Monto Origen',
    align: 'right',
    render: (t) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">
        -{formatCurrency(t.sourceAmount, t.sourceCurrency)}
      </span>
    ),
  },
  {
    header: 'Monto Destino',
    align: 'right',
    render: (t) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
        +{formatCurrency(t.targetAmount, t.targetCurrency)}
      </span>
    ),
  },
  {
    header: 'Comisión + IVA',
    align: 'right',
    render: (t) => (
      <span className="font-mono text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
        {formatCurrency(t.bankFee + t.bankFeeVat, 'MXN')}
      </span>
    ),
  },
  {
    header: 'Concepto',
    render: (t) => <span className="text-[var(--vtx-textSecondary)] max-w-xs truncate block">{t.concept}</span>,
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (t) => (
      <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] text-xs font-semibold">
        {t.status}
      </span>
    ),
  },
];

export const statementColumns: VortexDataTableColumn<BankStatementImportItemDto>[] = [
  {
    header: 'Fecha Op.',
    render: (item) => <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{new Date(item.operationDate).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Referencia',
    render: (item) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{item.reference || '-'}</span>,
  },
  {
    header: 'Descripción Banco',
    render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.description}</span>,
  },
  {
    header: 'Cargo (Débito)',
    align: 'right',
    render: (item) => (
      <span className="font-mono text-[var(--vtx-semanticCritText)]">
        {item.debitAmount > 0 ? formatCurrency(item.debitAmount) : '-'}
      </span>
    ),
  },
  {
    header: 'Abono (Crédito)',
    align: 'right',
    render: (item) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">
        {item.creditAmount > 0 ? formatCurrency(item.creditAmount) : '-'}
      </span>
    ),
  },
  {
    header: 'Saldo',
    align: 'right',
    render: (item) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
        {formatCurrency(item.balance)}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (item) =>
      item.isReconciled ? (
        <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] text-xs font-semibold inline-flex items-center gap-1">
          <CheckCircle2 className="w-3 h-3" /> Conciliada
        </span>
      ) : (
        <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] text-xs font-semibold inline-flex items-center gap-1">
          <AlertTriangle className="w-3 h-3" /> Pendiente
        </span>
      ),
  },
];

export const beneficiaryColumns: VortexDataTableColumn<BeneficiaryBankAccountDto>[] = [
  {
    header: 'Tipo Beneficiario',
    render: (b) => (
      <span
        className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
          b.beneficiaryType === 'PROVEEDOR'
            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
            : b.beneficiaryType === 'OPERADOR'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
        }`}
      >
        {b.beneficiaryType}
      </span>
    ),
  },
  {
    header: 'Nombre / Razón Social',
    render: (b) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.beneficiaryName}</span>,
  },
  {
    header: 'Banco',
    render: (b) => <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textPrimary)]">{b.bankName}</span>,
  },
  {
    header: 'No. Cuenta',
    render: (b) => <span className="font-mono text-[var(--vtx-textSecondary)]">{b.accountNumber}</span>,
  },
  {
    header: 'CLABE Interbancaria',
    render: (b) => <span className="font-mono text-[var(--vtx-semanticCryoText)] font-bold">{b.clabe}</span>,
  },
  {
    header: 'Moneda',
    align: 'center',
    render: (b) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{b.currency}</span>,
  },
  {
    header: 'Contacto / Correo',
    render: (b) => (
      <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
        {b.contact} {b.email ? `(${b.email})` : ''}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (b) => (
      <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] text-xs font-semibold">
        {b.status}
      </span>
    ),
  },
];
