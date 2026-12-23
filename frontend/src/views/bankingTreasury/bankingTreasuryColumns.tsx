import { Landmark, ShieldCheck } from 'lucide-react';
import { VortexDataTableColumn } from '../../components/vortex';
import {
  CompanyBankAccount,
  BankMovementSummary,
  BankConciliationAuditRecord,
  BankInternalTransfer,
  BankBeneficiaryAccount,
} from '../../types/modular-engine';

export function createAccountColumns(): VortexDataTableColumn<CompanyBankAccount>[] {
  return [
    {
      header: 'Institución Bancaria',
      render: (a) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <Landmark className="h-4 w-4 text-[var(--vtx-semanticCryoText)]" />
          {a.bankName}
        </span>
      ),
    },
    {
      header: 'Alias / Nombre de Cuenta',
      render: (a) => <span className="text-[var(--vtx-textPrimary)]">{a.alias}</span>,
    },
    {
      header: 'No. Cuenta & CLABE',
      render: (a) => (
        <div>
          <div className="font-mono text-xs text-[var(--vtx-textPrimary)]">{a.accountNumber}</div>
          <div className="font-mono text-xs text-[var(--vtx-textMuted)]">{a.clabe}</div>
        </div>
      ),
    },
    {
      header: 'Tipo de Cuenta',
      render: (a) => (
        <span className="px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
          {a.accountType} ({a.currency})
        </span>
      ),
    },
    {
      header: 'Cuenta Contable',
      render: (a) => <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)]">{a.accountingAccountCode}</span>,
    },
    {
      header: 'Saldo en Libros',
      align: 'right',
      render: (a) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${a.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {a.currency}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (a) => (
        <span className="px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          {a.isActive ? 'Activa' : 'Inactiva'}
        </span>
      ),
    },
  ];
}

export function createMovementColumns(): VortexDataTableColumn<BankMovementSummary>[] {
  return [
    {
      header: 'Folio',
      render: (mov) => <span className="font-mono text-xs font-bold text-[var(--vtx-textPrimary)]">{mov.movementFolio}</span>,
    },
    {
      header: 'Fecha',
      render: (mov) => <span className="text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{new Date(mov.movementDateUtc).toLocaleDateString()}</span>,
    },
    {
      header: 'Tipo / Categoría',
      render: (mov) => (
        <div>
          <span
            className={`px-2 py-0.5 rounded text-xs font-semibold ${
              mov.movementType === 'INGRESO'
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            {mov.movementType}
          </span>
          <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{mov.category}</div>
        </div>
      ),
    },
    {
      header: 'Concepto & Beneficiario',
      render: (mov) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{mov.concept}</div>
          {mov.beneficiaryOrClientName && (
            <div className="text-xs text-[var(--vtx-textMuted)]">
              {mov.beneficiaryOrClientName} ({mov.beneficiaryRfc})
            </div>
          )}
        </div>
      ),
    },
    {
      header: 'Referencia SPEI',
      render: (mov) => <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)]">{mov.referenceNumber}</span>,
    },
    {
      header: 'Importe',
      align: 'right',
      render: (mov) => (
        <span
          className={`font-bold ${
            mov.movementType === 'INGRESO' ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-textPrimary)]'
          }`}
        >
          {mov.movementType === 'INGRESO' ? '+' : '-'}${mov.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus Conciliación',
      align: 'center',
      render: (mov) => (
        <span
          className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
            mov.isReconciled || mov.status === 'CONCILIADO'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
          }`}
        >
          {mov.isReconciled || mov.status === 'CONCILIADO' ? 'Conciliado' : 'Pendiente'}
        </span>
      ),
    },
  ];
}

export function createConciliationColumns(): VortexDataTableColumn<BankConciliationAuditRecord>[] {
  return [
    {
      header: 'Folio Cierre',
      render: (c) => <span className="font-mono text-xs font-bold text-[var(--vtx-semanticCryoText)]">{c.conciliationFolio}</span>,
    },
    {
      header: 'Periodo',
      render: (c) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{c.periodCode}</span>,
    },
    {
      header: 'Cuenta Bancaria',
      render: (c) => <span className="text-[var(--vtx-textSecondary)]">{c.bankAccountAlias}</span>,
    },
    {
      header: 'Saldo Extracto',
      align: 'right',
      render: (c) => <span>${c.statementClosingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      header: 'Saldo Libros',
      align: 'right',
      render: (c) => <span>${c.bookClosingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      header: 'Diferencia (Descuadre)',
      align: 'right',
      render: (c) => (
        <span className={`font-mono text-xs font-bold ${c.varianceAmount === 0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'}`}>
          ${c.varianceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estado de Cuadre',
      align: 'center',
      render: (c) => (
        <span
          className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
            c.isBalancedSquare
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
          }`}
        >
          {c.isBalancedSquare ? 'Cuadrado' : 'Descuadrado'}
        </span>
      ),
    },
    {
      header: 'Folio de Control',
      render: (c) => (
        <span className="font-mono text-xs text-[var(--vtx-textMuted)]" title={c.digitalSealSha256}>
          {c.digitalSealSha256.substring(0, 20)}...
        </span>
      ),
    },
  ];
}

export function createTransferColumns(): VortexDataTableColumn<BankInternalTransfer>[] {
  return [
    {
      header: 'Folio Traspaso',
      render: (trasp) => <span className="font-mono text-xs font-bold text-[var(--vtx-textPrimary)]">{trasp.transferFolio}</span>,
    },
    {
      header: 'Fecha',
      render: (trasp) => <span className="text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{new Date(trasp.transferDateUtc).toLocaleDateString()}</span>,
    },
    {
      header: 'Cuenta Origen (Cargo)',
      render: (trasp) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{trasp.sourceBankName}</div>
          <div className="font-mono text-xs text-[var(--vtx-textMuted)]">{trasp.sourceAccountNumber}</div>
        </div>
      ),
    },
    {
      header: 'Cuenta Destino (Abono)',
      render: (trasp) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{trasp.destinationBankName}</div>
          <div className="font-mono text-xs text-[var(--vtx-textMuted)]">{trasp.destinationAccountNumber}</div>
        </div>
      ),
    },
    {
      header: 'Importe',
      align: 'right',
      render: (trasp) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${trasp.transferAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {trasp.sourceCurrency}
        </span>
      ),
    },
    {
      header: 'Póliza Contable',
      render: (trasp) => <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)]">{trasp.accountingJournalEntryFolio}</span>,
    },
    {
      header: 'Firma Dual',
      align: 'center',
      render: (trasp) =>
        trasp.requiresDualApproval ? (
          <span
            className={`px-2 py-0.5 rounded text-xs font-semibold ${
              trasp.dualApprovalGranted
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            }`}
          >
            {trasp.dualApprovalGranted ? 'Autorizada' : 'Pendiente'}
          </span>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">No Requerida</span>
        ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (trasp) => (
        <span className="px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          {trasp.status}
        </span>
      ),
    },
  ];
}

export function createBeneficiaryColumns(): VortexDataTableColumn<BankBeneficiaryAccount>[] {
  return [
    {
      header: 'Beneficiario',
      render: (ben) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{ben.beneficiaryName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{ben.accountAlias}</div>
        </div>
      ),
    },
    {
      header: 'Tipo',
      render: (ben) => (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
          {ben.beneficiaryType}
        </span>
      ),
    },
    {
      header: 'RFC',
      render: (ben) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{ben.beneficiaryRfc}</span>,
    },
    {
      header: 'Banco & Clave SAT',
      render: (ben) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{ben.institutionName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">SAT: {ben.institutionCodeSat}</div>
        </div>
      ),
    },
    {
      header: 'CLABE Interbancaria (18 Dígitos)',
      render: (ben) => <span className="font-mono text-xs font-bold text-[var(--vtx-textPrimary)]">{ben.clabe18Digits}</span>,
    },
    {
      header: 'Validación Banxico CEP',
      align: 'center',
      render: (ben) =>
        ben.isValidatedWithBanxicoCep ? (
          <span className="px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] inline-flex items-center gap-1">
            <ShieldCheck className="h-3 w-3" /> Validada CEP
          </span>
        ) : (
          <span className="px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
            Estándar
          </span>
        ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (ben) => (
        <span className="px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          {ben.isActive ? 'Activa' : 'Inactiva'}
        </span>
      ),
    },
  ];
}
