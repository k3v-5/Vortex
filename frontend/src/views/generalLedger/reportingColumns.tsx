import type { VortexDataTableColumn } from '../../components/vortex';
import { VortexStatusBadge } from '../../components/vortex';
import type {
  TrialBalanceAccountDto,
  AccountingAccountDto,
  DiotRecordDto,
} from '../../types/modular-engine';

export const trialBalanceColumns: VortexDataTableColumn<TrialBalanceAccountDto>[] = [
  {
    key: 'code',
    header: 'Código Cuenta',
    render: (item: TrialBalanceAccountDto) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{item.accountCode}</span>
    ),
  },
  {
    key: 'name',
    header: 'Nombre de la Cuenta',
    render: (item: TrialBalanceAccountDto) => (
      <span className="text-[var(--vtx-textPrimary)] text-xs">{item.accountName}</span>
    ),
  },
  {
    key: 'sat',
    header: 'Cód. SAT',
    render: (item: TrialBalanceAccountDto) => (
      <span className="text-[var(--vtx-semanticCryoText)] text-xs font-mono">{item.satGroupCode}</span>
    ),
  },
  {
    key: 'initDebit',
    header: 'Saldo Inicial Debe',
    align: 'right',
    render: (item: TrialBalanceAccountDto) => (
      <span className="font-mono text-[var(--vtx-textMuted)]">${item.initialDebit.toFixed(2)}</span>
    ),
  },
  {
    key: 'initCredit',
    header: 'Saldo Inicial Haber',
    align: 'right',
    render: (item: TrialBalanceAccountDto) => (
      <span className="font-mono text-[var(--vtx-textMuted)]">${item.initialCredit.toFixed(2)}</span>
    ),
  },
  {
    key: 'debits',
    header: 'Cargos Periodo',
    align: 'right',
    render: (item: TrialBalanceAccountDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)] font-semibold">${item.periodDebits.toFixed(2)}</span>
    ),
  },
  {
    key: 'credits',
    header: 'Abonos Periodo',
    align: 'right',
    render: (item: TrialBalanceAccountDto) => (
      <span className="font-mono text-[var(--vtx-semanticCryoText)] font-semibold">${item.periodCredits.toFixed(2)}</span>
    ),
  },
  {
    key: 'finalDebit',
    header: 'Saldo Final Debe',
    align: 'right',
    render: (item: TrialBalanceAccountDto) => (
      <span className="font-mono text-[var(--vtx-textPrimary)] font-bold">${item.finalDebit.toFixed(2)}</span>
    ),
  },
  {
    key: 'finalCredit',
    header: 'Saldo Final Haber',
    align: 'right',
    render: (item: TrialBalanceAccountDto) => (
      <span className="font-mono text-[var(--vtx-textPrimary)] font-bold">${item.finalCredit.toFixed(2)}</span>
    ),
  },
];

export const accountColumns: VortexDataTableColumn<AccountingAccountDto>[] = [
  {
    key: 'code',
    header: 'Código',
    render: (acc: AccountingAccountDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{acc.accountCode}</span>
    ),
  },
  {
    key: 'name',
    header: 'Nombre de la Cuenta',
    render: (acc: AccountingAccountDto) => (
      <span className="text-[var(--vtx-textPrimary)] font-medium">{acc.accountName}</span>
    ),
  },
  {
    key: 'level',
    header: 'Nivel',
    render: (acc: AccountingAccountDto) => (
      <span className="text-[var(--vtx-textMuted)] text-xs">Nivel {acc.level}</span>
    ),
  },
  {
    key: 'nature',
    header: 'Naturaleza',
    render: (acc: AccountingAccountDto) => (
      <VortexStatusBadge
        status={acc.nature === 1 ? 'ok' : 'cryo'}
        size="sm"
        labelOverride={acc.nature === 1 ? 'Deudora' : 'Acreedora'}
      />
    ),
  },
  {
    key: 'classification',
    header: 'Clasificación',
    render: (acc: AccountingAccountDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {acc.classification === 1
          ? 'Activo'
          : acc.classification === 2
          ? 'Pasivo'
          : acc.classification === 3
          ? 'Capital'
          : 'Resultados'}
      </span>
    ),
  },
  {
    key: 'sat',
    header: 'Cód. SAT Agrupador',
    render: (acc: AccountingAccountDto) => (
      <span className="font-mono text-xs text-[var(--vtx-semanticWarnText)]">
        {acc.satGroupCode} {acc.satGroupDescription ? `(${acc.satGroupDescription})` : ''}
      </span>
    ),
  },
  {
    key: 'postable',
    header: 'Afectable',
    align: 'center',
    render: (acc: AccountingAccountDto) => (
      <VortexStatusBadge
        status={acc.isPostable ? 'ok' : 'warn'}
        size="sm"
        labelOverride={acc.isPostable ? 'Sí' : 'No (Mayor)'}
      />
    ),
  },
];

export const diotColumns: VortexDataTableColumn<DiotRecordDto>[] = [
  {
    key: 'rfc',
    header: 'RFC Proveedor',
    render: (rec: DiotRecordDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{rec.vendorRfc}</span>
    ),
  },
  {
    key: 'name',
    header: 'Razón Social',
    render: (rec: DiotRecordDto) => (
      <span className="text-[var(--vtx-textPrimary)] font-medium">{rec.vendorName}</span>
    ),
  },
  {
    key: 'type',
    header: 'Tipo Tercero / Operación',
    align: 'center',
    render: (rec: DiotRecordDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {rec.thirdPartyType === 1 ? 'Nacional' : 'Extranjero'} /{' '}
        {rec.operationType === 1 ? 'Serv. Prof.' : 'Otros'}
      </span>
    ),
  },
  {
    key: 'base16',
    header: 'Base IVA 16%',
    align: 'right',
    render: (rec: DiotRecordDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">
        ${rec.basePaidAt16Vat.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'base8',
    header: 'Base 8% Frontera',
    align: 'right',
    render: (rec: DiotRecordDto) => (
      <span className="font-mono text-[var(--vtx-textMuted)]">
        ${rec.basePaidAt8VatBorder.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'retained',
    header: 'IVA Retenido',
    align: 'right',
    render: (rec: DiotRecordDto) => (
      <span className="font-mono text-[var(--vtx-semanticWarnText)]">
        ${rec.retainedVatAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'total',
    header: 'Total Pagado',
    align: 'right',
    render: (rec: DiotRecordDto) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
        ${rec.totalPaidAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'uuid',
    header: 'CFDI UUID',
    align: 'center',
    render: (rec: DiotRecordDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textMuted)]">
        {rec.fiscalUuid ? rec.fiscalUuid.substring(0, 8) + '...' : 'N/A'}
      </span>
    ),
  },
];
