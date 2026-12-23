import {
  EmployeeSavingsAccountDto,
  SavingsLoanDto,
  SavingsContributionDto,
} from './employeeSavingsFundTypes';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';

export function getAccountColumns(handleOpenBeneficiaries: (acc: EmployeeSavingsAccountDto) => void) {
  return [
    {
      header: 'No. Cuenta',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <span className="font-mono font-medium text-[var(--vtx-semanticOkText)]">{acc.accountNumber}</span>
      ),
    },
    {
      header: 'Trabajador / RFC',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{acc.employeeFullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{acc.employeeRfc}</div>
        </div>
      ),
    },
    {
      header: 'Puesto',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] border border-[var(--vtx-borderStrong)] text-xs text-[var(--vtx-textSecondary)]">
          {acc.employeePosition}
        </span>
      ),
    },
    {
      header: 'Tipo Retención',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <span className="text-xs font-medium text-[var(--vtx-semanticCryoText)]">
          {acc.savingsDeductionType === 'MONTO_FIJO' ? 'Monto Fijo' : '% Sueldo'}
        </span>
      ),
    },
    {
      header: 'Cuota Programada',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          {acc.savingsDeductionType === 'MONTO_FIJO'
            ? `$${acc.scheduledDeductionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`
            : `${acc.scheduledDeductionAmount}%`}
        </span>
      ),
    },
    {
      header: 'Ahorro Acumulado',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${acc.totalAccumulatedSavings.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Rendimientos',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">
          ${acc.totalAccumulatedInterest.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Saldo Préstamo',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <span className="font-medium text-[var(--vtx-semanticCritText)]">
          ${acc.currentOutstandingLoanBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <VortexStatusBadge status={acc.status} />
      ),
    },
    {
      header: 'Acciones',
      accessor: (acc: EmployeeSavingsAccountDto) => (
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={() => handleOpenBeneficiaries(acc)}
        >
          Beneficiarios
        </VortexButton>
      ),
    },
  ];
}

export function getLoanColumns(
  handleOpenAuthorizeLoan: (loan: SavingsLoanDto) => void,
  handleOpenDisburseLoan: (loan: SavingsLoanDto) => void,
  handleOpenRecordPayment: (loan: SavingsLoanDto) => void,
  handleOpenLoanPayments: (loan: SavingsLoanDto) => void
) {
  return [
    {
      header: 'Folio',
      accessor: (loan: SavingsLoanDto) => (
        <span className="font-mono font-medium text-[var(--vtx-semanticOkText)]">{loan.loanFolio}</span>
      ),
    },
    {
      header: 'Trabajador',
      accessor: (loan: SavingsLoanDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{loan.employeeFullName}</span>
      ),
    },
    {
      header: 'Monto Solicitado',
      accessor: (loan: SavingsLoanDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${loan.principalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Tasa Anual',
      accessor: (loan: SavingsLoanDto) => (
        <span className="text-xs font-semibold text-[var(--vtx-semanticCryoText)]">{loan.interestRatePercentage}%</span>
      ),
    },
    {
      header: 'Total a Pagar',
      accessor: (loan: SavingsLoanDto) => (
        <span className="font-medium text-[var(--vtx-semanticWarnText)]">
          ${loan.totalAmountPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Plazo',
      accessor: (loan: SavingsLoanDto) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">{loan.termInstallmentsCount} quincenas</span>
      ),
    },
    {
      header: 'Cuota Quincenal',
      accessor: (loan: SavingsLoanDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          ${loan.installmentAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Saldo Insoluto',
      accessor: (loan: SavingsLoanDto) => (
        <span className="font-bold text-[var(--vtx-semanticCritText)]">
          ${loan.outstandingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      accessor: (loan: SavingsLoanDto) => (
        <VortexStatusBadge status={loan.status} />
      ),
    },
    {
      header: 'Acciones',
      accessor: (loan: SavingsLoanDto) => (
        <div className="flex items-center space-x-1">
          {loan.status === 'SOLICITADO' && (
            <VortexButton
              size="sm"
              variant="cryo"
              onClick={() => handleOpenAuthorizeLoan(loan)}
            >
              Dictaminar
            </VortexButton>
          )}
          {loan.status === 'AUTORIZADO_COMITE' && (
            <VortexButton
              size="sm"
              variant="primary"
              onClick={() => handleOpenDisburseLoan(loan)}
            >
              Dispersar
            </VortexButton>
          )}
          {(loan.status === 'DISPERSADO' || loan.status === 'EN_AMORTIZACION') && (
            <VortexButton
              size="sm"
              variant="success"
              onClick={() => handleOpenRecordPayment(loan)}
            >
              Abonar
            </VortexButton>
          )}
          <VortexButton
            size="sm"
            variant="secondary"
            onClick={() => handleOpenLoanPayments(loan)}
          >
            Bitácora
          </VortexButton>
        </div>
      ),
    },
  ];
}

export const contributionColumns = [
  {
    header: 'Folio Aportación',
    accessor: (item: SavingsContributionDto) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticOkText)]">{item.contributionFolio}</span>
    ),
  },
  {
    header: 'Fecha',
    accessor: (item: SavingsContributionDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(item.contributionDateUtc).toLocaleDateString('es-MX')}
      </span>
    ),
  },
  {
    header: 'Tipo Aportación',
    accessor: (item: SavingsContributionDto) => (
      <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textPrimary)] text-xs">
        {item.contributionType}
      </span>
    ),
  },
  {
    header: 'Módulo / Origen',
    accessor: (item: SavingsContributionDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{item.paymentModule}</span>
    ),
  },
  {
    header: 'Periodo Nómina / Ref',
    accessor: (item: SavingsContributionDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
        {item.payrollReceiptFolio || item.settlementFolio || 'SPEI'}
      </span>
    ),
  },
  {
    header: 'Importe Aportado',
    accessor: (item: SavingsContributionDto) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        ${item.contributionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    accessor: (item: SavingsContributionDto) => (
      <VortexStatusBadge status={item.status} />
    ),
  },
];
