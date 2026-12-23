import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  BankMovementTransactionDto,
  ManualBankReconciliationBatchDto,
  CashFlowCategoryBudgetDto,
  TreasuryLayOutBatchDto,
  WorkerMedicalDisabilityDto,
} from '../../types/modular-engine';
import { CheckCircle2, Send, Upload } from 'lucide-react';

export const formatCurrency = (val: number, cur = 'MXN') =>
  new Intl.NumberFormat('es-MX', { style: 'currency', currency: cur }).format(val);

export function getMovementsColumns(): VortexDataTableColumn<BankMovementTransactionDto>[] {
  return [
    {
      header: 'Folio',
      render: (m) => (
        <span className="font-mono text-[var(--vtx-textPrimary)]">
          <VortexCopyChip value={m.movementFolio} label={m.movementFolio} />
        </span>
      ),
    },
    {
      header: 'Fecha',
      render: (m) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {new Date(m.valueDate).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      header: 'Tipo',
      render: (m) => (
        <span className="px-2 py-0.5 rounded text-[11px] font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">
          {m.movementType}
        </span>
      ),
    },
    {
      header: 'Referencia',
      render: (m) => (
        <span className="text-[var(--vtx-textMuted)] font-mono">{m.referenceNumber}</span>
      ),
    },
    {
      header: 'Beneficiario / Ordenante',
      render: (m) => (
        <span className="text-[var(--vtx-textPrimary)] truncate max-w-[180px] block">
          {m.beneficiaryOrPayerName || '—'}
        </span>
      ),
    },
    {
      header: 'Importe',
      align: 'right',
      render: (m) => (
        <span
          className={`font-bold ${
            m.movementType.includes('Deposito') || m.movementType.includes('Interes')
              ? 'text-[var(--vtx-semanticOkText)]'
              : 'text-[var(--vtx-semanticCritText)]'
          }`}
        >
          {formatCurrency(m.amount, m.currency)}
        </span>
      ),
    },
    {
      header: 'Conciliado',
      align: 'center',
      render: (m) => (
        <VortexStatusBadge
          status={m.isReconciled ? 'CONCILIADO' : 'PENDIENTE'}
          labelOverride={m.isReconciled ? 'Conciliado' : 'Pendiente'}
        />
      ),
    },
  ];
}

export function getReconciliationColumns(
  onApprove: (batchId: number) => void
): VortexDataTableColumn<ManualBankReconciliationBatchDto>[] {
  return [
    {
      header: 'Folio Lote',
      render: (b) => (
        <span className="font-mono text-[var(--vtx-textPrimary)]">
          <VortexCopyChip value={b.batchFolio} label={b.batchFolio} />
        </span>
      ),
    },
    {
      header: 'Cuenta Bancaria',
      render: (b) => <span className="text-[var(--vtx-textSecondary)] font-mono">{b.accountNumber}</span>,
    },
    {
      header: 'Periodo',
      render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.fiscalYear} / Mes {b.monthNumber}</span>,
    },
    {
      header: 'Saldo Extracto',
      align: 'right',
      render: (b) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(b.bankStatementClosingBalance)}</span>,
    },
    {
      header: 'Saldo Libros',
      align: 'right',
      render: (b) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(b.bookLedgerClosingBalance)}</span>,
    },
    {
      header: 'Diferencia',
      align: 'right',
      render: (b) => (
        <span className={`font-bold ${b.netReconciliationDifference > 0 ? 'text-[var(--vtx-semanticWarnText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
          {formatCurrency(b.netReconciliationDifference)}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (b) => (
        <VortexStatusBadge
          status={b.status === 'Conciliado' ? 'APROBADO' : 'OBSERVADO'}
          labelOverride={b.status}
        />
      ),
    },
    {
      header: 'Aprobado',
      align: 'center',
      render: (b) =>
        b.isApproved ? (
          <span className="text-[var(--vtx-semanticOkText)] font-semibold text-[11px] flex items-center justify-center gap-1">
            <CheckCircle2 className="w-3.5 h-3.5" />
            {b.approvedBy || 'Sí'}
          </span>
        ) : (
          <span className="text-[var(--vtx-semanticCritText)] font-semibold text-[11px]">Pendiente</span>
        ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (b) =>
        !b.isApproved ? (
          <VortexButton
            variant="secondary"
            size="sm"
            icon={CheckCircle2}
            onClick={() => onApprove(b.id)}
          >
            Aprobar
          </VortexButton>
        ) : null,
    },
  ];
}

export function getCashFlowColumns(): VortexDataTableColumn<CashFlowCategoryBudgetDto>[] {
  return [
    {
      header: 'Código',
      render: (cf) => <span className="font-mono text-[var(--vtx-textPrimary)] font-bold">{cf.conceptCode}</span>,
    },
    {
      header: 'Concepto de Flujo',
      render: (cf) => <span className="text-[var(--vtx-textPrimary)]">{cf.conceptName}</span>,
    },
    {
      header: 'Tipo',
      align: 'center',
      render: (cf) => (
        <span
          className={`px-2 py-0.5 rounded text-[11px] font-semibold ${
            cf.isIncome
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
          }`}
        >
          {cf.isIncome ? 'Ingreso' : 'Egreso'}
        </span>
      ),
    },
    {
      header: 'Clasificación',
      render: (cf) => <span className="text-[var(--vtx-textSecondary)]">{cf.classification}</span>,
    },
    {
      header: 'Presupuesto Mensual',
      align: 'right',
      render: (cf) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(cf.projectedMonthlyBudget)}</span>,
    },
    {
      header: 'Real Devengado',
      align: 'right',
      render: (cf) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(cf.realAccruedAmount)}</span>,
    },
    {
      header: 'Variación Neta',
      align: 'right',
      render: (cf) => (
        <span className={`font-bold ${cf.varianceDelta >= 0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'}`}>
          {formatCurrency(cf.varianceDelta)}
        </span>
      ),
    },
    {
      header: 'Grupo Contable',
      render: (cf) => <span className="text-[var(--vtx-textMuted)] font-mono">{cf.accountingLedgerGroup}</span>,
    },
  ];
}

export function getLayoutsColumns(
  onDisperse: (layoutId: number) => void
): VortexDataTableColumn<TreasuryLayOutBatchDto>[] {
  return [
    {
      header: 'Folio Layout',
      render: (l) => (
        <span className="font-mono text-[var(--vtx-textPrimary)]">
          <VortexCopyChip value={l.layoutFolio} label={l.layoutFolio} />
        </span>
      ),
    },
    {
      header: 'Protocolo Bancario',
      render: (l) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{l.bankDestinationProtocol}</span>,
    },
    {
      header: 'Fecha Ejecución',
      render: (l) => <span className="text-[var(--vtx-textSecondary)]">{new Date(l.executionDate).toLocaleDateString('es-MX')}</span>,
    },
    {
      header: 'No. Transacciones',
      align: 'center',
      render: (l) => <span className="font-bold text-[var(--vtx-textPrimary)]">{l.totalTransactionsCount}</span>,
    },
    {
      header: 'Importe Total',
      align: 'right',
      render: (l) => <span className="font-bold text-[var(--vtx-accentPrimary)]">{formatCurrency(l.totalBatchAmount)}</span>,
    },
    {
      header: 'Folio de Control',
      render: (l) => (
        <span className="font-mono text-[var(--vtx-textMuted)]">
          <VortexCopyChip value={l.payloadSha256Hash} label={l.payloadSha256Hash.substring(0, 10) + '...'} />
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (l) => (
        <VortexStatusBadge
          status={l.isDispersed ? 'DISPERSADO' : 'PENDIENTE'}
          labelOverride={l.status}
        />
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (l) =>
        !l.isDispersed ? (
          <VortexButton
            variant="secondary"
            size="sm"
            icon={Send}
            onClick={() => onDisperse(l.id)}
          >
            Dispersar
          </VortexButton>
        ) : null,
    },
  ];
}

export function getDisabilitiesColumns(
  onRegisterSua: (disabilityId: number) => void
): VortexDataTableColumn<WorkerMedicalDisabilityDto>[] {
  return [
    {
      header: 'Folio IMSS',
      render: (d) => (
        <span className="font-mono text-[var(--vtx-textPrimary)]">
          <VortexCopyChip value={d.certificateFolioImss} label={d.certificateFolioImss} />
        </span>
      ),
    },
    {
      header: 'Trabajador',
      render: (d) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{d.employeeName}</div>
          <div className="text-[11px] text-[var(--vtx-textSecondary)] font-mono">{d.employeeNumber}</div>
        </div>
      ),
    },
    {
      header: 'NSS',
      render: (d) => <span className="font-mono text-[var(--vtx-textSecondary)]">{d.nss}</span>,
    },
    {
      header: 'Ramo de Riesgo',
      render: (d) => (
        <span className="px-2 py-0.5 rounded text-[11px] font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">
          {d.riskBranch}
        </span>
      ),
    },
    {
      header: 'Días',
      align: 'center',
      render: (d) => <span className="font-bold text-[var(--vtx-textPrimary)]">{d.daysAuthorized}</span>,
    },
    {
      header: 'Vigencia',
      render: (d) => (
        <span className="text-[var(--vtx-textMuted)] text-[11px]">
          {new Date(d.startDate).toLocaleDateString('es-MX')} al {new Date(d.endDate).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      header: 'Subsidio Estimado',
      align: 'right',
      render: (d) => <span className="font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(d.totalEstimatedSubsidyAmount)}</span>,
    },
    {
      header: 'Evidencia Digital',
      align: 'center',
      render: (d) =>
        d.hasDigitalEvidenceAttached ? (
          <span className="text-[var(--vtx-semanticOkText)] font-medium text-[11px] flex items-center justify-center gap-1">
            <CheckCircle2 className="w-3.5 h-3.5" />
            Adjunto
          </span>
        ) : (
          <span className="text-[var(--vtx-semanticWarnText)] font-medium text-[11px]">Sin Adjunto</span>
        ),
    },
    {
      header: 'Registro SUA',
      align: 'center',
      render: (d) =>
        d.isRegisteredInSuaIdse ? (
          <VortexStatusBadge status="CONCILIADO" labelOverride={d.suaIncidentRegistrationFolio || 'SUA OK'} />
        ) : (
          <VortexButton
            variant="secondary"
            size="sm"
            icon={Upload}
            onClick={() => onRegisterSua(d.id)}
          >
            Registrar SUA
          </VortexButton>
        ),
    },
  ];
}
