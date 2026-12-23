import {
  VortexDataTableColumn,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  InfonavitLoanRetentionDto,
  FonacotRetentionCreditDto,
  SocialSecurityTaxReportDto,
} from './employeeSocialSecurityTypes';

export function getInfonavitColumns(): VortexDataTableColumn<InfonavitLoanRetentionDto>[] {
  return [
    {
      id: 'loanCreditNumber',
      header: 'No. Crédito',
      render: (r) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{r.loanCreditNumber}</span>,
    },
    {
      id: 'employee',
      header: 'Colaborador',
      render: (r) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{r.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">NSS: {r.nss}</div>
        </div>
      ),
    },
    {
      id: 'noticeRetentionFolio',
      header: 'Folio Aviso',
      render: (r) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{r.noticeRetentionFolio}</span>,
    },
    {
      id: 'discountType',
      header: 'Modalidad Descuento',
      render: (r) => (
        <span className="text-[var(--vtx-textSecondary)] font-medium">
          {r.discountType === 1 || r.discountType === 'PorcentajeSalario'
            ? 'Porcentaje sobre Salario'
            : r.discountType === 2 || r.discountType === 'CuotaFijaPesos'
            ? 'Cuota Fija en Pesos'
            : 'Factor de Descuento VSM/UMA'}
        </span>
      ),
    },
    {
      id: 'discountValue',
      header: 'Factor / Cuota',
      align: 'right',
      render: (r) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{r.discountValue.toFixed(4)}</span>,
    },
    {
      id: 'monthlyHousingInsuranceDeduction',
      header: 'Seguro Daños',
      align: 'right',
      render: (r) => <span className="font-mono text-[var(--vtx-textSecondary)]">${r.monthlyHousingInsuranceDeduction.toFixed(2)}</span>,
    },
    {
      id: 'accumulatedBimonthlyRetainedAmount',
      header: 'Retenido Bimestral',
      align: 'right',
      render: (r) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">${r.accumulatedBimonthlyRetainedAmount.toFixed(2)}</span>,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: () => <VortexStatusBadge status="ACTIVE" labelOverride="Activo" />,
    },
  ];
}

export function getFonacotColumns(): VortexDataTableColumn<FonacotRetentionCreditDto>[] {
  return [
    {
      id: 'creditNumber',
      header: 'No. Crédito',
      render: (f) => <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">{f.creditNumber}</span>,
    },
    {
      id: 'employeeName',
      header: 'Colaborador',
      render: (f) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{f.employeeName}</span>,
    },
    {
      id: 'rfc',
      header: 'RFC',
      render: (f) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{f.rfc}</span>,
    },
    {
      id: 'installment',
      header: 'Cuota / Plazo',
      align: 'center',
      render: (f) => <span className="font-medium text-[var(--vtx-textSecondary)]">{f.currentInstallmentNumber} de {f.totalInstallmentsCount} meses</span>,
    },
    {
      id: 'monthlyRetentionAmount',
      header: 'Retención Mensual',
      align: 'right',
      render: (f) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">${f.monthlyRetentionAmount.toFixed(2)}</span>,
    },
    {
      id: 'totalCreditAmount',
      header: 'Monto Total',
      align: 'right',
      render: (f) => <span className="font-mono text-[var(--vtx-textMuted)]">${f.totalCreditAmount.toFixed(2)}</span>,
    },
    {
      id: 'outstandingBalance',
      header: 'Saldo Insoluto',
      align: 'right',
      render: (f) => <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">${f.outstandingBalance.toFixed(2)}</span>,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: () => <VortexStatusBadge status="ACTIVE" labelOverride="Activo" />,
    },
  ];
}

export function getTaxReportColumns(): VortexDataTableColumn<SocialSecurityTaxReportDto>[] {
  return [
    {
      id: 'reportFolio',
      header: 'Folio',
      render: (t) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{t.reportFolio}</span>,
    },
    {
      id: 'period',
      header: 'Periodo',
      render: (t) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          {t.fiscalMonth}/{t.fiscalYear} {t.fiscalBimonth ? `(Bim ${t.fiscalBimonth})` : ''}
        </span>
      ),
    },
    {
      id: 'employerRegistrationNumber',
      header: 'Registro Patronal',
      render: (t) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{t.employerRegistrationNumber}</span>,
    },
    {
      id: 'workRiskPremiumRate',
      header: 'Prima RT',
      align: 'center',
      render: (t) => <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCritText)]">{t.workRiskPremiumRate.toFixed(5)}%</span>,
    },
    {
      id: 'activeWorkersCount',
      header: 'Trabajadores',
      align: 'center',
      render: (t) => <span className="font-bold text-[var(--vtx-textPrimary)]">{t.activeWorkersCount}</span>,
    },
    {
      id: 'totalEmployerImssQuota',
      header: 'Cuota Patronal',
      align: 'right',
      render: (t) => <span className="font-mono font-medium text-[var(--vtx-textSecondary)]">${t.totalEmployerImssQuota.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      id: 'totalWorkerImssQuota',
      header: 'Cuota Obrera',
      align: 'right',
      render: (t) => <span className="font-mono text-[var(--vtx-textMuted)]">${t.totalWorkerImssQuota.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      id: 'grandTotalSettlementAmount',
      header: 'Total Liquidación',
      align: 'right',
      render: (t) => <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">${t.grandTotalSettlementAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      id: 'bankPaymentReferenceSipare',
      header: 'Línea SIPARE',
      render: (t) => <span className="font-mono text-xs font-semibold text-[var(--vtx-textPrimary)]">{t.bankPaymentReferenceSipare || 'Pendiente línea captura'}</span>,
    },
    {
      id: 'settlementStatus',
      header: 'Estatus',
      align: 'center',
      render: (t) => <VortexStatusBadge status="ACTIVE" labelOverride={t.settlementStatus || 'Liquidado'} />,
    },
  ];
}
