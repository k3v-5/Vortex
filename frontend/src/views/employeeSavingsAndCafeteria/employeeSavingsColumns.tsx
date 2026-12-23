import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import {
  SavingsContributionRecordDto,
  SavingsLoanApplicationDto,
  FinancialRunProjectionDto,
} from './employeeSavingsAndCafeteriaTypes';

export function getContributionColumns() {
  return [
    {
      header: 'Folio',
      accessor: (item: SavingsContributionRecordDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{item.contributionFolio}</span>
      ),
    },
    {
      header: 'Trabajador',
      accessor: (item: SavingsContributionRecordDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{item.employeeFullName}</span>
      ),
    },
    {
      header: 'Tipo',
      accessor: (item: SavingsContributionRecordDto) => (
        <span className="px-2 py-1 text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] rounded-md">
          {item.contributionType}
        </span>
      ),
    },
    {
      header: 'Aportación Obrera',
      accessor: (item: SavingsContributionRecordDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${item.authorizedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Matching Patronal',
      accessor: (item: SavingsContributionRecordDto) => (
        <span className="font-medium text-[var(--vtx-semanticOkText)]">
          ${item.employerMatchAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Total Acumulado',
      accessor: (item: SavingsContributionRecordDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${item.totalContributionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Fecha',
      accessor: (item: SavingsContributionRecordDto) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">
          {new Date(item.contributionDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      header: 'Estatus',
      accessor: (item: SavingsContributionRecordDto) => (
        <VortexStatusBadge status={item.status} />
      ),
    },
  ];
}

export function getLoanColumns(
  onSignCommittee: (l: SavingsLoanApplicationDto) => void,
  onRecordPayment: (l: SavingsLoanApplicationDto) => void
) {
  return [
    {
      header: 'Folio Préstamo',
      accessor: (l: SavingsLoanApplicationDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{l.loanFolio}</span>
      ),
    },
    {
      header: 'Empleado',
      accessor: (l: SavingsLoanApplicationDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{l.employeeFullName}</span>
      ),
    },
    {
      header: 'Capital',
      accessor: (l: SavingsLoanApplicationDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${l.requestedPrincipalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Total a Pagar',
      accessor: (l: SavingsLoanApplicationDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${l.totalAmountPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Saldo Insoluto',
      accessor: (l: SavingsLoanApplicationDto) => (
        <span className="font-bold text-[var(--vtx-semanticWarnText)]">
          ${l.outstandingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Cuotas',
      accessor: (l: SavingsLoanApplicationDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {l.termInstallmentsCount} ({l.deductionPeriodicity})
        </span>
      ),
    },
    {
      header: 'Firmas Comité',
      accessor: (l: SavingsLoanApplicationDto) => (
        <div className="flex items-center justify-center space-x-1">
          <span className={`w-2.5 h-2.5 rounded-full ${l.presidentApproved ? 'bg-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-bgSubtle)]'}`} title="Presidente" />
          <span className={`w-2.5 h-2.5 rounded-full ${l.treasurerApproved ? 'bg-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-bgSubtle)]'}`} title="Tesorero" />
          <span className={`w-2.5 h-2.5 rounded-full ${l.commissionerApproved ? 'bg-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-bgSubtle)]'}`} title="Comisario" />
        </div>
      ),
    },
    {
      header: 'Estatus',
      accessor: (l: SavingsLoanApplicationDto) => (
        <VortexStatusBadge status={l.status} />
      ),
    },
    {
      header: 'Acciones',
      accessor: (l: SavingsLoanApplicationDto) => (
        <div className="flex items-center justify-center space-x-2">
          {l.status === 'SOLICITADO' && (
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => onSignCommittee(l)}
            >
              Firmar Comité
            </VortexButton>
          )}
          {(l.status === 'AUTORIZADO_COMITE' || l.status === 'EN_AMORTIZACION') && (
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => onRecordPayment(l)}
            >
              Abonar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getRunColumns() {
  return [
    {
      header: 'Folio Corrida',
      accessor: (r: FinancialRunProjectionDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{r.runFolio}</span>
      ),
    },
    {
      header: 'Trabajador',
      accessor: (r: FinancialRunProjectionDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{r.employeeFullName}</span>
      ),
    },
    {
      header: 'Saldo Inicial',
      accessor: (r: FinancialRunProjectionDto) => (
        <span>${r.initialSavingsBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Ahorro Mensual',
      accessor: (r: FinancialRunProjectionDto) => (
        <span>${r.scheduledMonthlyContribution.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Matching Empresa',
      accessor: (r: FinancialRunProjectionDto) => (
        <span className="text-[var(--vtx-semanticOkText)]">${r.employerMatchContribution.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Rendimiento Proyectado',
      accessor: (r: FinancialRunProjectionDto) => (
        <span className="text-[var(--vtx-semanticCryoText)]">${r.accumulatedYieldEarned.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Saldo Créditos',
      accessor: (r: FinancialRunProjectionDto) => (
        <span className="text-[var(--vtx-semanticWarnText)]">${r.loanPrincipalBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Patrimonio Neto Proyectado',
      accessor: (r: FinancialRunProjectionDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">${r.projectedFinalEquity.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Rendimiento %',
      accessor: (r: FinancialRunProjectionDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{r.annualizedYieldPercentage}%</span>
      ),
    },
  ];
}
