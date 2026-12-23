import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import {
  PayrollPeriodSummaryDto,
  PayrollReceiptSummaryDto,
  EmployeeLoanSummaryDto,
} from '../../types/modular-engine';
import { formatPayrollCurrency } from './usePayrollExecutionOperations';
import { Eye, CheckCircle } from 'lucide-react';

export function buildPayrollReceiptColumns(
  onViewDetails: (id: number) => void,
  onAuthorize: (id: number) => void,
  onStamp: (id: number) => void
) {
  return [
    {
      key: 'folio',
      header: 'Folio Recibo',
      render: (r: PayrollReceiptSummaryDto) => (
        <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{r.folio}</span>
      ),
    },
    {
      key: 'periodCode',
      header: 'Periodo',
      render: (r: PayrollReceiptSummaryDto) => (
        <span className="font-mono text-xs">{r.periodCode}</span>
      ),
    },
    {
      key: 'employee',
      header: 'Colaborador / Puesto',
      render: (r: PayrollReceiptSummaryDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{r.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{r.jobTitle} • {r.employeeNumber}</div>
        </div>
      ),
    },
    {
      key: 'daysWorked',
      header: 'Días',
      align: 'center' as const,
      render: (r: PayrollReceiptSummaryDto) => (
        <span className="font-medium">{r.daysWorked}</span>
      ),
    },
    {
      key: 'perceptions',
      header: 'Percepciones',
      align: 'right' as const,
      render: (r: PayrollReceiptSummaryDto) => (
        <span className="text-[var(--vtx-semanticOkText)] font-semibold">{formatPayrollCurrency(r.totalPerceptions)}</span>
      ),
    },
    {
      key: 'deductions',
      header: 'Deducciones',
      align: 'right' as const,
      render: (r: PayrollReceiptSummaryDto) => (
        <span className="text-[var(--vtx-semanticCritText)] font-semibold">{formatPayrollCurrency(r.totalDeductions)}</span>
      ),
    },
    {
      key: 'netPay',
      header: 'Neto a Pagar',
      align: 'right' as const,
      render: (r: PayrollReceiptSummaryDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{formatPayrollCurrency(r.netPay)}</span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center' as const,
      render: (r: PayrollReceiptSummaryDto) => (
        <VortexStatusBadge status={r.status} />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center' as const,
      render: (r: PayrollReceiptSummaryDto) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            size="sm"
            variant="ghost"
            icon={Eye}
            onClick={() => onViewDetails(r.id)}
            title="Ver Desglose del Recibo"
          />
          {r.status === 'CALCULADO' && (
            <VortexButton
              size="sm"
              variant="ghost"
              icon={CheckCircle}
              className="text-[var(--vtx-semanticCryoText)]"
              onClick={() => onAuthorize(r.id)}
              title="Autorizar para Pago"
            />
          )}
          {r.status === 'AUTORIZADO' && (
            <VortexButton
              size="sm"
              variant="primary"
              onClick={() => onStamp(r.id)}
              title="Timbrar CFDI 4.0 SAT"
            >
              Timbrar SAT
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function buildPayrollPeriodColumns(onClosePeriod: (id: number) => void) {
  return [
    {
      key: 'code',
      header: 'Código',
      render: (p: PayrollPeriodSummaryDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{p.code}</span>
      ),
    },
    {
      key: 'type',
      header: 'Tipo',
      render: (p: PayrollPeriodSummaryDto) => (
        <span className="px-2 py-0.5 text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] rounded-md">
          {p.periodType}
        </span>
      ),
    },
    {
      key: 'fiscalYear',
      header: 'Ejercicio / No.',
      align: 'center' as const,
      render: (p: PayrollPeriodSummaryDto) => (
        <span className="font-mono">{p.fiscalYear} • #{p.periodNumber}</span>
      ),
    },
    {
      key: 'range',
      header: 'Vigencia del Periodo',
      render: (p: PayrollPeriodSummaryDto) => (
        <span className="text-xs font-medium text-[var(--vtx-textSecondary)]">
          {new Date(p.startDate).toLocaleDateString('es-MX')} al {new Date(p.endDate).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      key: 'paymentDate',
      header: 'Fecha Pago',
      render: (p: PayrollPeriodSummaryDto) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">
          {new Date(p.paymentDate).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      key: 'totalEmployees',
      header: 'Colaboradores',
      align: 'center' as const,
      render: (p: PayrollPeriodSummaryDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{p.totalEmployees}</span>
      ),
    },
    {
      key: 'totalNetPay',
      header: 'Neto Dispersado',
      align: 'right' as const,
      render: (p: PayrollPeriodSummaryDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{formatPayrollCurrency(p.totalNetPay)}</span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center' as const,
      render: (p: PayrollPeriodSummaryDto) => (
        <VortexStatusBadge status={p.status} />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center' as const,
      render: (p: PayrollPeriodSummaryDto) =>
        p.status !== 'CERRADO' ? (
          <VortexButton size="sm" variant="danger" onClick={() => onClosePeriod(p.id)}>
            Cerrar Periodo
          </VortexButton>
        ) : null,
    },
  ];
}

export const employeeLoanColumns = [
  {
    key: 'folio',
    header: 'Folio Crédito',
    render: (l: EmployeeLoanSummaryDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{l.folio}</span>
    ),
  },
  {
    key: 'employee',
    header: 'Colaborador',
    render: (l: EmployeeLoanSummaryDto) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{l.employeeName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{l.employeeNumber}</div>
      </div>
    ),
  },
  {
    key: 'type',
    header: 'Tipo',
    render: (l: EmployeeLoanSummaryDto) => (
      <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{l.loanType}</span>
    ),
  },
  {
    key: 'requestDate',
    header: 'Fecha Solicitud',
    render: (l: EmployeeLoanSummaryDto) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">
        {new Date(l.requestDate).toLocaleDateString('es-MX')}
      </span>
    ),
  },
  {
    key: 'principal',
    header: 'Monto Original',
    align: 'right' as const,
    render: (l: EmployeeLoanSummaryDto) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">{formatPayrollCurrency(l.principalAmount)}</span>
    ),
  },
  {
    key: 'installment',
    header: 'Cuota Semanal',
    align: 'right' as const,
    render: (l: EmployeeLoanSummaryDto) => (
      <span className="text-[var(--vtx-semanticCryoText)] font-semibold">{formatPayrollCurrency(l.installmentAmount)}</span>
    ),
  },
  {
    key: 'totalRepaid',
    header: 'Total Pagado',
    align: 'right' as const,
    render: (l: EmployeeLoanSummaryDto) => (
      <span className="text-[var(--vtx-semanticOkText)] font-medium">{formatPayrollCurrency(l.totalRepaid)}</span>
    ),
  },
  {
    key: 'remainingBalance',
    header: 'Saldo Deudor',
    align: 'right' as const,
    render: (l: EmployeeLoanSummaryDto) => (
      <span className="font-bold text-[var(--vtx-semanticCritText)]">{formatPayrollCurrency(l.remainingBalance)}</span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center' as const,
    render: (l: EmployeeLoanSummaryDto) => (
      <VortexStatusBadge status={l.status} />
    ),
  },
];
