import { CustomerAgingReportItem } from '../../types/modular-engine';
import { VortexStatusBadge } from '../../components/vortex';

interface CustomerAgingColumnParams {
  tokens: any;
}

export const getCustomerAgingColumns = ({ tokens }: CustomerAgingColumnParams) => [
  {
    key: 'customer',
    header: 'Cliente Comercial',
    render: (r: CustomerAgingReportItem) => (
      <div>
        <div className="font-semibold" style={{ color: tokens.textPrimary }}>
          {r.customerName}
        </div>
        <div className="text-[11px] font-mono" style={{ color: tokens.textSecondary }}>
          {r.customerCode} • {r.rfc}
        </div>
      </div>
    ),
  },
  {
    key: 'totalBalance',
    header: 'Saldo Total',
    align: 'right' as const,
    render: (r: CustomerAgingReportItem) => (
      <span className="font-bold" style={{ color: tokens.textPrimary }}>
        ${r.totalBalance.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'currentAmount',
    header: 'Al Corriente',
    align: 'right' as const,
    render: (r: CustomerAgingReportItem) => (
      <span className="font-medium" style={{ color: tokens.semanticOkText }}>
        ${r.currentAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'amount1To30',
    header: '1 a 30 Días',
    align: 'right' as const,
    render: (r: CustomerAgingReportItem) => (
      <span className="font-medium" style={{ color: tokens.semanticWarnText }}>
        ${r.amount1To30.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'amount31To60',
    header: '31 a 60 Días',
    align: 'right' as const,
    render: (r: CustomerAgingReportItem) => (
      <span className="font-medium" style={{ color: tokens.semanticWarnText }}>
        ${r.amount31To60.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'amount61To90',
    header: '61 a 90 Días',
    align: 'right' as const,
    render: (r: CustomerAgingReportItem) => (
      <span className="font-medium" style={{ color: tokens.semanticCritText }}>
        ${r.amount61To90.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'amountOver90',
    header: '> 90 Días',
    align: 'right' as const,
    render: (r: CustomerAgingReportItem) => (
      <span className="font-bold" style={{ color: tokens.semanticCritText }}>
        ${r.amountOver90.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'riskLevel',
    header: 'Nivel de Riesgo',
    align: 'center' as const,
    render: (r: CustomerAgingReportItem) => (
      <VortexStatusBadge status={r.riskLevel} size="sm" />
    ),
  },
  {
    key: 'policyRecommendation',
    header: 'Recomendación de Política',
    render: (r: CustomerAgingReportItem) => (
      <span className="text-xs max-w-xs block" style={{ color: tokens.textSecondary }}>
        {r.policyRecommendation}
      </span>
    ),
  },
];
