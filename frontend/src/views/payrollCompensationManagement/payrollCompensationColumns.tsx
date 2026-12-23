import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import {
  AnnualBonusBatchDto,
  AnnualBonusEmployeeReceiptDto,
  EmploymentSeveranceSettlementDto,
  PayrollScheduledDeductionDto,
  ChildSupportAlimonyRetentionDto,
  PayrollFonacotCreditDto,
} from '../../types/modular-engine';
import { CheckCircle2 } from 'lucide-react';

export function buildBonusReceiptColumns(
  selectedBatch: AnnualBonusBatchDto,
  onAdjustReceipt: (r: AnnualBonusEmployeeReceiptDto) => void
) {
  return [
    {
      key: 'employeeNumber', header: 'Clave / RFC',
      render: (r: AnnualBonusEmployeeReceiptDto) => (
        <div>
          <div className="font-medium">{r.employeeNumber}</div>
          <div className="text-[10px] text-[var(--vtx-textSecondary)]">{r.rfc}</div>
        </div>
      ),
    },
    { key: 'employeeName', header: 'Colaborador', render: (r: AnnualBonusEmployeeReceiptDto) => <span className="font-medium">{r.employeeName}</span> },
    { key: 'eligibleDays', header: 'Días Elegibles', align: 'right' as const, render: (r: AnnualBonusEmployeeReceiptDto) => <span>{r.eligibleDays} / 365</span> },
    { key: 'dailyBaseSalary', header: 'Salario Diario', align: 'right' as const, render: (r: AnnualBonusEmployeeReceiptDto) => <span>${r.dailyBaseSalary.toFixed(2)}</span> },
    { key: 'grossBonusAmount', header: 'Aguinaldo Bruto', align: 'right' as const, render: (r: AnnualBonusEmployeeReceiptDto) => <span className="font-medium">${r.grossBonusAmount.toFixed(2)}</span> },
    { key: 'exemptBonusAmount', header: 'Exento UMA', align: 'right' as const, render: (r: AnnualBonusEmployeeReceiptDto) => <span className="text-[var(--vtx-semanticOkText)]">${r.exemptBonusAmount.toFixed(2)}</span> },
    { key: 'calculatedIsr', header: 'Ret. ISR', align: 'right' as const, render: (r: AnnualBonusEmployeeReceiptDto) => <span className="text-[var(--vtx-semanticCritText)]">${r.calculatedIsr.toFixed(2)}</span> },
    { key: 'netBonusAmount', header: 'Neto a Recibir', align: 'right' as const, render: (r: AnnualBonusEmployeeReceiptDto) => <span className="font-bold text-[var(--vtx-accentPrimary)]">${r.netBonusAmount.toFixed(2)}</span> },
    {
      key: 'actions', header: 'Acciones', align: 'center' as const,
      render: (r: AnnualBonusEmployeeReceiptDto) =>
        selectedBatch.status !== 'StampedCfdi' ? (
          <VortexButton variant="secondary" onClick={() => onAdjustReceipt(r)}>Ajustar</VortexButton>
        ) : null,
    },
  ];
}

export function buildSeveranceColumns(
  onApprove: (s: EmploymentSeveranceSettlementDto) => void,
  onDisperse: (s: EmploymentSeveranceSettlementDto) => void
) {
  return [
    {
      key: 'settlementFolio', header: 'Folio / Fecha',
      render: (s: EmploymentSeveranceSettlementDto) => (
        <div>
          <div className="font-semibold text-sm">{s.settlementFolio}</div>
          <div className="text-[11px] text-[var(--vtx-textSecondary)]">Baja: {s.terminationDate.split('T')[0]}</div>
        </div>
      ),
    },
    {
      key: 'employeeName', header: 'Colaborador',
      render: (s: EmploymentSeveranceSettlementDto) => (
        <div>
          <div className="font-medium">{s.employeeName}</div>
          <div className="text-[10px] text-[var(--vtx-textSecondary)]">{s.employeeNumber} · {s.department}</div>
        </div>
      ),
    },
    { key: 'reason', header: 'Causa de Baja', render: (s: EmploymentSeveranceSettlementDto) => <span className="font-medium">{s.reason}</span> },
    { key: 'seniority', header: 'Antigüedad', align: 'right' as const, render: (s: EmploymentSeveranceSettlementDto) => `${s.seniorityYears} años (${s.seniorityDays} días)` },
    {
      key: 'indemnity', header: 'Indemnización (90/20)', align: 'right' as const,
      render: (s: EmploymentSeveranceSettlementDto) => (
        <span className="font-medium">${(s.constitutionalIndemnityAmount + s.twentyDaysPerYearAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      key: 'seniorityPremiumAmount', header: 'Prima Antigüedad', align: 'right' as const,
      render: (s: EmploymentSeveranceSettlementDto) => <span>${s.seniorityPremiumAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'totalGrossAmount', header: 'Bruto Total', align: 'right' as const,
      render: (s: EmploymentSeveranceSettlementDto) => <span className="font-medium">${s.totalGrossAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'netPayableAmount', header: 'Neto a Pagar', align: 'right' as const,
      render: (s: EmploymentSeveranceSettlementDto) => <span className="font-bold text-[var(--vtx-accentPrimary)]">${s.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'status', header: 'Estatus', align: 'center' as const,
      render: (s: EmploymentSeveranceSettlementDto) => (
        <div>
          <VortexStatusBadge status={s.status === 'Dispersed' ? 'ok' : s.status === 'LegalApproved' ? 'neutral' : 'warn'} labelOverride={s.status} />
          {s.hasRatificationAct && (
            <div className="text-[10px] text-[var(--vtx-semanticOkText)] mt-1 flex items-center justify-center gap-1">
              <CheckCircle2 className="w-3 h-3" /> Ratificado
            </div>
          )}
        </div>
      ),
    },
    {
      key: 'actions', header: 'Acciones', align: 'center' as const,
      render: (s: EmploymentSeveranceSettlementDto) => (
        <div className="flex items-center justify-center gap-2">
          {s.status === 'Calculated' && <VortexButton variant="secondary" onClick={() => onApprove(s)}>Ratificar</VortexButton>}
          {s.status === 'LegalApproved' && <VortexButton variant="cryo" onClick={() => onDisperse(s)}>Dispersar</VortexButton>}
        </div>
      ),
    },
  ];
}

export function buildScheduledDeductionColumns(onAdjustBalance: (d: PayrollScheduledDeductionDto) => void) {
  return [
    { key: 'deductionCode', header: 'Código', render: (d: PayrollScheduledDeductionDto) => <span className="font-semibold">{d.deductionCode}</span> },
    {
      key: 'employeeName', header: 'Colaborador',
      render: (d: PayrollScheduledDeductionDto) => (
        <div>
          <div className="font-medium">{d.employeeName}</div>
          <div className="text-[10px] text-[var(--vtx-textSecondary)]">{d.employeeNumber}</div>
        </div>
      ),
    },
    {
      key: 'description', header: 'Concepto / Tipo',
      render: (d: PayrollScheduledDeductionDto) => (
        <div>
          <div className="font-medium">{d.description}</div>
          <div className="text-[10px] text-[var(--vtx-textSecondary)]">{d.deductionType}</div>
        </div>
      ),
    },
    { key: 'totalDebtAmount', header: 'Deuda Inicial', align: 'right' as const, render: (d: PayrollScheduledDeductionDto) => <span>${d.totalDebtAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span> },
    { key: 'balanceRemaining', header: 'Saldo Insoluto', align: 'right' as const, render: (d: PayrollScheduledDeductionDto) => <span className="font-bold text-[var(--vtx-accentPrimary)]">${d.balanceRemaining.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span> },
    { key: 'scheduledPeriodAmount', header: 'Cuota Periódica', align: 'right' as const, render: (d: PayrollScheduledDeductionDto) => <span>${d.scheduledPeriodAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span> },
    { key: 'frequency', header: 'Periodicidad', align: 'center' as const, render: (d: PayrollScheduledDeductionDto) => d.frequency },
    { key: 'progress', header: 'Progreso', align: 'center' as const, render: (d: PayrollScheduledDeductionDto) => `${d.periodsPaid} / ${d.totalPeriods}` },
    { key: 'status', header: 'Estatus', align: 'center' as const, render: (d: PayrollScheduledDeductionDto) => <VortexStatusBadge status={d.isActive ? 'ok' : 'neutral'} labelOverride={d.isActive ? 'Vigente' : 'Liquidado'} /> },
    { key: 'actions', header: 'Acciones', align: 'center' as const, render: (d: PayrollScheduledDeductionDto) => <VortexButton variant="secondary" onClick={() => onAdjustBalance(d)}>Ajustar Saldo</VortexButton> },
  ];
}

export const alimonyColumns = [
  { key: 'retentionFolio', header: 'Folio Interno', render: (a: ChildSupportAlimonyRetentionDto) => <span className="font-semibold">{a.retentionFolio}</span> },
  {
    key: 'employeeName', header: 'Colaborador',
    render: (a: ChildSupportAlimonyRetentionDto) => (
      <div>
        <div className="font-medium">{a.employeeName}</div>
        <div className="text-[10px] text-[var(--vtx-textSecondary)]">{a.employeeNumber}</div>
      </div>
    ),
  },
  {
    key: 'court', header: 'Juzgado / Expediente',
    render: (a: ChildSupportAlimonyRetentionDto) => (
      <div>
        <div className="font-medium">{a.judicialCourtNumber}</div>
        <div className="text-[10px] text-[var(--vtx-textSecondary)]">{a.courtCaseNumber}</div>
      </div>
    ),
  },
  {
    key: 'beneficiaryName', header: 'Beneficiaria(o)',
    render: (a: ChildSupportAlimonyRetentionDto) => (
      <div>
        <div className="font-medium">{a.beneficiaryName}</div>
        <div className="text-[10px] text-[var(--vtx-textSecondary)]">RFC: {a.beneficiaryRfc || 'N/A'}</div>
      </div>
    ),
  },
  {
    key: 'bank', header: 'Banco / CLABE',
    render: (a: ChildSupportAlimonyRetentionDto) => (
      <div>
        <div>{a.beneficiaryBankName}</div>
        <div className="text-[10px] font-mono text-[var(--vtx-textSecondary)]">{a.beneficiaryClabe}</div>
      </div>
    ),
  },
  {
    key: 'amount', header: 'Monto / %', align: 'right' as const,
    render: (a: ChildSupportAlimonyRetentionDto) => (
      <span className="font-bold text-[var(--vtx-accentPrimary)]">
        {a.percentageOrAmount > 0 && a.percentageOrAmount <= 100
          ? `${a.percentageOrAmount}%`
          : `$${a.percentageOrAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
      </span>
    ),
  },
  { key: 'retentionType', header: 'Modalidad', render: (a: ChildSupportAlimonyRetentionDto) => <span>{a.retentionType}</span> },
  {
    key: 'deductFromAnnualBonus', header: 'Aplica Aguinaldo', align: 'center' as const,
    render: (a: ChildSupportAlimonyRetentionDto) =>
      a.deductFromAnnualBonus ? <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)] mx-auto" /> : <span className="text-[var(--vtx-textSecondary)]">-</span>,
  },
  { key: 'status', header: 'Estatus', align: 'center' as const, render: (a: ChildSupportAlimonyRetentionDto) => <VortexStatusBadge status={a.isActive ? 'ok' : 'neutral'} labelOverride={a.isActive ? 'Activa' : 'Revocada'} /> },
];

export const fonacotColumns = [
  { key: 'creditNumber', header: 'No. Crédito', render: (f: PayrollFonacotCreditDto) => <span className="font-semibold">{f.creditNumber}</span> },
  { key: 'layoutBatchNumber', header: 'Lote Ingesta', render: (f: PayrollFonacotCreditDto) => <span className="text-[11px] text-[var(--vtx-textSecondary)]">{f.layoutBatchNumber}</span> },
  {
    key: 'employeeName', header: 'Trabajador FONACOT',
    render: (f: PayrollFonacotCreditDto) => (
      <div>
        <div className="font-medium">{f.employeeName}</div>
        <div className="text-[10px] text-[var(--vtx-textSecondary)]">ID: {f.fonacotWorkerId}</div>
      </div>
    ),
  },
  { key: 'rfc', header: 'RFC', render: (f: PayrollFonacotCreditDto) => <span className="font-mono">{f.rfc}</span> },
  { key: 'monthlyRetentionFee', header: 'Cuota Mensual', align: 'right' as const, render: (f: PayrollFonacotCreditDto) => <span className="font-medium">${f.monthlyRetentionFee.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span> },
  { key: 'realWithheldFee', header: 'Retención Real', align: 'right' as const, render: (f: PayrollFonacotCreditDto) => <span>${f.realWithheldFee.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span> },
  { key: 'term', header: 'Plazo', align: 'center' as const, render: (f: PayrollFonacotCreditDto) => `${f.installmentsPaid} / ${f.termMonths} meses` },
  { key: 'totalDebt', header: 'Total Adeudo', align: 'right' as const, render: (f: PayrollFonacotCreditDto) => <span>${f.totalDebt.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span> },
  { key: 'totalPaid', header: 'Total Pagado', align: 'right' as const, render: (f: PayrollFonacotCreditDto) => <span className="font-bold text-[var(--vtx-accentPrimary)]">${f.totalPaid.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span> },
  { key: 'status', header: 'Estatus', align: 'center' as const, render: (f: PayrollFonacotCreditDto) => <VortexStatusBadge status={f.status === 'Active' ? 'ok' : 'neutral'} labelOverride={f.status} /> },
];
