import { VortexButton, VortexDataTableColumn, VortexStatusBadge } from '../../components/vortex';
import {
  EmployeeSalaryAdvanceDto,
  PersonalLoanSettlementDto,
} from './employeePersonalLoanTypes';

export interface AdvanceColumnActions {
  handleApproveAdvance: (id: number) => void;
  handleRejectAdvance: (id: number) => void;
}

export function getAdvanceColumns(actions: AdvanceColumnActions): VortexDataTableColumn<EmployeeSalaryAdvanceDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio',
      render: (a) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{a.folio}</span>,
    },
    {
      id: 'employee',
      header: 'Colaborador',
      render: (a) => <span className="font-medium text-[var(--vtx-textPrimary)]">{a.employeeFullName}</span>,
    },
    {
      id: 'position',
      header: 'Puesto',
      render: (a) => <span className="text-[var(--vtx-textMuted)]">{a.employeePosition}</span>,
    },
    {
      id: 'amount',
      header: 'Monto',
      align: 'right',
      render: (a) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${a.advanceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'type',
      header: 'Tipo Anticipo',
      render: (a) => <span className="text-[var(--vtx-textSecondary)]">{a.advanceType}</span>,
    },
    {
      id: 'reason',
      header: 'Motivo / Justificación',
      render: (a) => (
        <span className="text-[var(--vtx-textMuted)] max-w-xs truncate block" title={a.reason}>
          {a.reason}
        </span>
      ),
    },
    {
      id: 'deductionDate',
      header: 'Nómina Descuento',
      align: 'center',
      render: (a) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {new Date(a.scheduledDeductionPayrollDateUtc).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (a) => <VortexStatusBadge status={a.status} />,
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (a) => (
        <div className="flex items-center justify-center gap-1.5">
          {a.status === 'Solicitado' && (
            <>
              <VortexButton
                variant="success"
                size="xs"
                onClick={() => actions.handleApproveAdvance(a.id)}
              >
                Autorizar
              </VortexButton>
              <VortexButton
                variant="danger"
                size="xs"
                onClick={() => actions.handleRejectAdvance(a.id)}
              >
                Rechazar
              </VortexButton>
            </>
          )}
          {a.status === 'Autorizado' && (
            <span className="text-[10px] font-mono text-[var(--vtx-semanticOkText)]">Firmado Control</span>
          )}
        </div>
      ),
    },
  ];
}

export function getSettlementColumns(): VortexDataTableColumn<PersonalLoanSettlementDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Finiquito',
      render: (s) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{s.folio}</span>,
    },
    {
      id: 'employee',
      header: 'Colaborador',
      render: (s) => <span className="font-medium text-[var(--vtx-textPrimary)]">{s.employeeFullName}</span>,
    },
    {
      id: 'date',
      header: 'Fecha',
      align: 'center',
      render: (s) => <span className="text-[var(--vtx-textMuted)]">{new Date(s.settlementDateUtc).toLocaleDateString('es-MX')}</span>,
    },
    {
      id: 'principal',
      header: 'Capital Original',
      align: 'right',
      render: (s) => (
        <span className="text-[var(--vtx-textSecondary)]">
          ${s.originalPrincipal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'remaining',
      header: 'Saldo al Liquidar',
      align: 'right',
      render: (s) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          ${s.remainingBalanceAtSettlement.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'discount',
      header: 'Condonación / Desc.',
      align: 'right',
      render: (s) => (
        <span className="text-[var(--vtx-semanticWarnText)] font-semibold">
          ${s.discountOrForgivenAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'finalPaid',
      header: 'Total Liquidado',
      align: 'right',
      render: (s) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${s.finalAmountPaid.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'method',
      header: 'Método Pago',
      align: 'center',
      render: (s) => <span className="text-[var(--vtx-textSecondary)]">{s.paymentMethod}</span>,
    },
    {
      id: 'hash',
      header: 'Firma Digital Control',
      align: 'center',
      render: (s) => (
        <span
          className="font-mono text-[10px] text-[var(--vtx-textMuted)] block truncate max-w-[100px]"
          title={s.receiptSignedHash || undefined}
        >
          {s.receiptSignedHash ? `${s.receiptSignedHash.substring(0, 12)}...` : 'Pendiente'}
        </span>
      ),
    },
  ];
}
