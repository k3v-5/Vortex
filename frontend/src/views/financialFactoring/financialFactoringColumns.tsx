import {
  ShieldCheck,
  CheckCircle2,
  ArrowRight,
  Upload,
} from 'lucide-react';
import {
  FinancialFactoringContractDto,
  ClientBankDepositDto,
  FactoringAuditLogDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexButton,
} from '../../components/vortex';
import { formatCurrency } from './types';

interface ContractsColumnsOptions {
  onAuthorize: (contract: FinancialFactoringContractDto) => void;
}

export const getContractsColumns = (
  options: ContractsColumnsOptions
): VortexDataTableColumn<FinancialFactoringContractDto>[] => [
  {
    header: 'Folio',
    key: 'folio',
    render: (c) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{c.folio}</span>,
  },
  {
    header: 'Institución Financiera',
    key: 'factoringInstitutionName',
    render: (c) => (
      <div>
        <span className="font-medium text-[var(--vtx-textPrimary)]">{c.factoringInstitutionName}</span>
        <div className="text-xs text-[var(--vtx-textSecondary)] font-normal">{c.factoringInstitutionRfc}</div>
      </div>
    ),
  },
  {
    header: 'Modalidad',
    key: 'factoringType',
    render: (c) => (
      <span
        className={`px-2 py-0.5 rounded text-xs font-semibold ${
          c.factoringType === 'SIN_RECURSO'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
            : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
        }`}
      >
        {c.factoringType}
      </span>
    ),
  },
  {
    header: 'No. Contrato',
    key: 'contractNumber',
    render: (c) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{c.contractNumber}</span>,
  },
  {
    header: 'Cartera Cedida',
    key: 'totalAssignedInvoicesAmount',
    align: 'right',
    render: (c) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(c.totalAssignedInvoicesAmount)}</span>,
  },
  {
    header: 'Financiado',
    key: 'totalFinancedAmount',
    align: 'right',
    render: (c) => (
      <div>
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">{formatCurrency(c.totalFinancedAmount)}</span>
        <div className="text-xs text-[var(--vtx-textSecondary)] font-normal">Tasa: {c.discountRatePercentage}%</div>
      </div>
    ),
  },
  {
    header: 'Reserva',
    key: 'totalReserveAmount',
    align: 'right',
    render: (c) => (
      <div>
        <span className="font-medium text-[var(--vtx-semanticCritText)]">{formatCurrency(c.totalReserveAmount)}</span>
        <div className="text-xs text-[var(--vtx-textSecondary)] font-normal">{c.retentionReservePercentage}% aforo</div>
      </div>
    ),
  },
  {
    header: 'Estado',
    key: 'contractStatus',
    align: 'center',
    render: (c) => (
      <span
        className={`px-2.5 py-1 rounded-full text-xs font-semibold ${
          c.contractStatus === 'AUTORIZADO'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            : c.contractStatus === 'CEDIDO'
            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
            : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textMuted)]'
        }`}
      >
        {c.contractStatus}
      </span>
    ),
  },
  {
    header: 'Acciones',
    key: 'actions',
    align: 'center',
    render: (c) => (
      <>
        {c.contractStatus === 'BORRADOR' && (
          <VortexButton
            variant="success"
            size="xs"
            icon={CheckCircle2}
            onClick={() => options.onAuthorize(c)}
          >
            Autorizar
          </VortexButton>
        )}
        {c.contractStatus !== 'BORRADOR' && (
          <span className="text-xs text-[var(--vtx-semanticOkText)] font-semibold flex items-center justify-center gap-1">
            <ShieldCheck className="w-3.5 h-3.5" /> Certificado
          </span>
        )}
      </>
    ),
  },
];

interface DepositsColumnsOptions {
  onApplyPayment: (deposit: ClientBankDepositDto) => void;
  onAttachDoc: (deposit: ClientBankDepositDto) => void;
}

export const getDepositsColumns = (
  options: DepositsColumnsOptions
): VortexDataTableColumn<ClientBankDepositDto>[] => [
  {
    header: 'Folio Depósito',
    key: 'depositFolio',
    render: (d) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{d.depositFolio}</span>,
  },
  {
    header: 'Referencia SPEI',
    key: 'bankMovementReference',
    render: (d) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{d.bankMovementReference}</span>,
  },
  {
    header: 'Banco / Cuenta',
    key: 'bankName',
    render: (d) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{d.bankName}</div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">{d.bankAccountNumber}</div>
      </div>
    ),
  },
  {
    header: 'Cliente',
    key: 'customerName',
    render: (d) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{d.customerName}</div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">{d.customerRfc}</div>
      </div>
    ),
  },
  {
    header: 'Monto Total',
    key: 'totalDepositAmount',
    align: 'right',
    render: (d) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(d.totalDepositAmount)}</span>,
  },
  {
    header: 'Saldo Disponible',
    key: 'availableBalance',
    align: 'right',
    render: (d) => <span className="font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(d.availableBalance)}</span>,
  },
  {
    header: 'Aplicado',
    key: 'appliedAmount',
    align: 'right',
    render: (d) => <span className="font-medium text-[var(--vtx-textSecondary)]">{formatCurrency(d.appliedAmount)}</span>,
  },
  {
    header: 'Estado',
    key: 'reconciliationStatus',
    align: 'center',
    render: (d) => (
      <span
        className={`px-2 py-0.5 rounded text-xs font-semibold ${
          d.reconciliationStatus === 'TOTALMENTE_APLICADO'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            : d.reconciliationStatus === 'PARCIALMENTE_APLICADO'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
        }`}
      >
        {d.reconciliationStatus}
      </span>
    ),
  },
  {
    header: 'Acciones',
    key: 'actions',
    align: 'center',
    render: (d) => (
      <div className="flex items-center justify-center gap-1.5">
        <VortexButton
          variant="primary"
          size="xs"
          icon={ArrowRight}
          disabled={d.availableBalance <= 0}
          onClick={() => options.onApplyPayment(d)}
        />
        <VortexButton
          variant="secondary"
          size="xs"
          icon={Upload}
          onClick={() => options.onAttachDoc(d)}
        />
      </div>
    ),
  },
];

export const auditLogsColumns: VortexDataTableColumn<FactoringAuditLogDto>[] = [
  {
    header: 'Fecha UTC',
    key: 'eventTimestampUtc',
    render: (log) => (
      <span className="whitespace-nowrap text-xs text-[var(--vtx-textSecondary)]">
        {new Date(log.eventTimestampUtc).toLocaleString('es-MX')}
      </span>
    ),
  },
  {
    header: 'Acción',
    key: 'actionType',
    render: (log) => (
      <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
        {log.actionType}
      </span>
    ),
  },
  {
    header: 'Descripción',
    key: 'description',
    render: (log) => (
      <span className="text-xs text-[var(--vtx-textPrimary)] max-w-md block truncate">
        {log.description}
      </span>
    ),
  },
  {
    header: 'Hash Integridad Verificada',
    key: 'integrityHash',
    render: (log) => (
      <span
        className="text-xs font-mono text-[var(--vtx-textMuted)] truncate max-w-xs block"
        title={log.integrityHash}
      >
        {log.integrityHash}
      </span>
    ),
  },
  {
    header: 'Usuario',
    key: 'performedBy',
    render: (log) => (
      <span className="text-xs font-medium text-[var(--vtx-textSecondary)]">
        {log.performedBy}
      </span>
    ),
  },
];
