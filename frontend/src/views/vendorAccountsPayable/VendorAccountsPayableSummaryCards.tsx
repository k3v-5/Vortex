import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { VortexThemeTokens } from '../../components/vortex';
import type { AccountsPayableAgingSummaryDto } from '../../types/modular-engine';

interface VendorAccountsPayableSummaryCardsProps {
  agingSummary: AccountsPayableAgingSummaryDto | null;
  tokens: VortexThemeTokens;
}

export const VendorAccountsPayableSummaryCards: React.FC<VendorAccountsPayableSummaryCardsProps> = ({
  agingSummary,
  tokens,
}) => {
  const { t } = useVortexI18n();
  const overdueTotal = agingSummary
    ? agingSummary.overdue31To60Days + agingSummary.overdue61To90Days + agingSummary.overdueMoreThan90Days
    : 0;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="CXP-01"
        tokens={tokens}
        title="Pasivo Total Pendiente"
        value={agingSummary ? `$${agingSummary.totalOutstandingBalance.toLocaleString('es-MX', { maximumFractionDigits: 0 })}` : '$0'}
        unit="MXN"
        delta="En Cartera"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="CXP-02"
        tokens={tokens}
        title={t('Facturas Activas')}
        value={agingSummary ? agingSummary.totalActiveInvoicesCount.toString() : '0'}
        unit="Doctos"
        delta="En Flujo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CXP-03"
        tokens={tokens}
        title={t('Cartera Vencida (+30d)')}
        value={`$${overdueTotal.toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        unit="MXN"
        delta="Exigible"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="CXP-04"
        tokens={tokens}
        title={t('Facturas Autorizadas')}
        value={agingSummary ? agingSummary.authorizedInvoicesCount.toString() : '0'}
        unit="Doctos"
        delta="Para Pago"
        deltaStatus="cryo"
      />
    </div>
  );
};
