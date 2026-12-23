import { VortexButton, VortexDataTableColumn, VortexStatusBadge } from '../../components/vortex';
import {
  EmployeePersonalLoanDto,
  PersonalLoanInstallmentDto,
} from './employeePersonalLoanTypes';
import { CheckCircle2, XCircle, FileText } from 'lucide-react';

export {
  getAdvanceColumns,
  getSettlementColumns,
} from './employeePersonalLoanAdvanceAndSettlementColumns';
export type { AdvanceColumnActions } from './employeePersonalLoanAdvanceAndSettlementColumns';

export interface ColumnActions {
  setTargetLoanId: (id: number) => void;
  setApprovalStage: (stage: 'Supervisor' | 'Finance') => void;
  setShowApproveModal: (show: boolean) => void;
  setShowRejectModal: (show: boolean) => void;
  handleOpenDetail: (loan: EmployeePersonalLoanDto) => void;
  setSelectedInstallmentId: (id: number | null) => void;
  setPaymentAmount: (amount: number) => void;
}

export function getAutorizaColumns(actions: ColumnActions): VortexDataTableColumn<EmployeePersonalLoanDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio',
      render: (l) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{l.folio}</span>,
    },
    {
      id: 'noteNo',
      header: 'No. Pagaré',
      render: (l) => <span className="font-mono text-[var(--vtx-textMuted)]">{l.promissoryNoteNumber}</span>,
    },
    {
      id: 'employee',
      header: 'Colaborador',
      render: (l) => <span className="font-medium text-[var(--vtx-textPrimary)]">{l.employeeFullName}</span>,
    },
    {
      id: 'position',
      header: 'Puesto',
      render: (l) => <span className="text-[var(--vtx-textMuted)]">{l.employeePosition}</span>,
    },
    {
      id: 'agreement',
      header: 'Convenio',
      render: (l) => <span className="text-[var(--vtx-textSecondary)]">{l.loanAgreementTypeName}</span>,
    },
    {
      id: 'principal',
      header: 'Capital',
      align: 'right',
      render: (l) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${l.principalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'rate',
      header: 'Tasa Anual',
      align: 'center',
      render: (l) => <span className="text-[var(--vtx-textMuted)]">{l.annualInterestRatePercentage}%</span>,
    },
    {
      id: 'installment',
      header: 'Cuota Quincenal',
      align: 'right',
      render: (l) => (
        <span className="text-[var(--vtx-semanticCryoText)] font-semibold">
          ${l.installmentAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (l) => (
        <VortexStatusBadge
          status={l.status === 'Solicitado' ? 'Pendiente Supervisor' : 'Aprobado Jefe (Pendiente Finanzas)'}
        />
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (l) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="success"
            size="xs"
            icon={CheckCircle2}
            onClick={() => {
              actions.setTargetLoanId(l.id);
              actions.setApprovalStage(l.status === 'AprobadoJefe' ? 'Finance' : 'Supervisor');
              actions.setShowApproveModal(true);
            }}
          >
            Autorizar
          </VortexButton>
          <VortexButton
            variant="danger"
            size="xs"
            icon={XCircle}
            onClick={() => {
              actions.setTargetLoanId(l.id);
              actions.setShowRejectModal(true);
            }}
          >
            Rechazar
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getLoanColumns(actions: ColumnActions): VortexDataTableColumn<EmployeePersonalLoanDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio',
      render: (l) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{l.folio}</span>,
    },
    {
      id: 'employee',
      header: 'Colaborador',
      render: (l) => <span className="font-medium text-[var(--vtx-textPrimary)]">{l.employeeFullName}</span>,
    },
    {
      id: 'agreement',
      header: 'Convenio',
      render: (l) => <span className="text-[var(--vtx-textMuted)]">{l.loanAgreementTypeName}</span>,
    },
    {
      id: 'principal',
      header: 'Capital',
      align: 'right',
      render: (l) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          ${l.principalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'totalPayable',
      header: 'Total a Pagar',
      align: 'right',
      render: (l) => (
        <span className="text-[var(--vtx-textSecondary)]">
          ${l.totalAmountPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'repaid',
      header: 'Amortizado',
      align: 'right',
      render: (l) => (
        <span className="text-[var(--vtx-semanticOkText)] font-semibold">
          ${l.totalAmountRepaid.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'outstanding',
      header: 'Saldo Insoluto',
      align: 'right',
      render: (l) => (
        <span className="text-[var(--vtx-semanticCritText)] font-bold">
          ${l.outstandingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (l) => <VortexStatusBadge status={l.status} />,
    },
    {
      id: 'hash',
      header: 'Firma Control',
      align: 'center',
      render: (l) => (
        <span
          className="font-mono text-[10px] text-[var(--vtx-textMuted)] block truncate max-w-[100px]"
          title={l.promissoryNoteSignedHash || undefined}
        >
          {l.promissoryNoteSignedHash ? `${l.promissoryNoteSignedHash.substring(0, 10)}...` : 'Pendiente'}
        </span>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (l) => (
        <VortexButton
          variant="secondary"
          size="xs"
          icon={FileText}
          onClick={() => actions.handleOpenDetail(l)}
        >
          Amortización
        </VortexButton>
      ),
    },
  ];
}

export function getInstallmentColumns(actions: ColumnActions): VortexDataTableColumn<PersonalLoanInstallmentDto>[] {
  return [
    {
      id: 'number',
      header: 'No.',
      align: 'center',
      render: (i) => <span className="font-bold text-[var(--vtx-textMuted)]">{i.installmentNumber}</span>,
    },
    {
      id: 'dueDate',
      header: 'Fecha Vencimiento',
      render: (i) => <span className="text-[var(--vtx-textSecondary)]">{new Date(i.dueDateUtc).toLocaleDateString('es-MX')}</span>,
    },
    {
      id: 'principal',
      header: 'Capital',
      align: 'right',
      render: (i) => <span className="text-[var(--vtx-textSecondary)]">${i.principalAmount.toFixed(2)}</span>,
    },
    {
      id: 'total',
      header: 'Cuota Total',
      align: 'right',
      render: (i) => <span className="font-semibold text-[var(--vtx-textPrimary)]">${i.totalInstallmentAmount.toFixed(2)}</span>,
    },
    {
      id: 'paid',
      header: 'Pagado',
      align: 'right',
      render: (i) => <span className="text-[var(--vtx-semanticOkText)] font-medium">${i.amountPaid.toFixed(2)}</span>,
    },
    {
      id: 'balance',
      header: 'Saldo',
      align: 'right',
      render: (i) => <span className="text-[var(--vtx-semanticCritText)] font-bold">${i.remainingBalance.toFixed(2)}</span>,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (i) => <VortexStatusBadge status={i.status} />,
    },
    {
      id: 'actions',
      header: 'Abonar',
      align: 'center',
      render: (i) =>
        i.status === 'Pendiente' ? (
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => {
              actions.setSelectedInstallmentId(i.id);
              actions.setPaymentAmount(i.remainingBalance);
            }}
          >
            Abonar
          </VortexButton>
        ) : null,
    },
  ];
}
