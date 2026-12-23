import React from 'react';
import {
  VendorInvoiceSummaryKpiDto,
} from '../../types/modular-engine';
import {
  VortexKpiCard,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';

interface VendorInvoicingSummaryCardsProps {
  dashboard: VendorInvoiceSummaryKpiDto | null;
}

export const VendorInvoicingSummaryCards: React.FC<VendorInvoicingSummaryCardsProps> = ({
  dashboard,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="grid grid-cols-2 md:grid-cols-5 gap-3">
      <VortexKpiCard
        code="CFDI-01"
        tokens={tokens}
        title={t('CFDI en Bóveda')}
        value={dashboard ? String(dashboard.totalInvoicesCount) : '0'}
        unit="Doctos"
        delta="Bóveda"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CFDI-02"
        tokens={tokens}
        title="Pendientes SAT"
        value={dashboard ? String(dashboard.pendingValidationCount) : '0'}
        unit="Doctos"
        delta="Validación"
        deltaStatus={dashboard && dashboard.pendingValidationCount > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="CFDI-03"
        tokens={tokens}
        title="Por Autorizar CXP"
        value={dashboard ? String(dashboard.pendingApprovalCount) : '0'}
        unit="Doctos"
        delta="Flujo"
        deltaStatus={dashboard && dashboard.pendingApprovalCount > 0 ? 'cryo' : 'ok'}
      />
      <VortexKpiCard
        code="CFDI-04"
        tokens={tokens}
        title="Pasivo Total CXP"
        value={dashboard ? `$${dashboard.totalAccountsPayableBalance.toLocaleString('es-MX', { maximumFractionDigits: 0 })}` : '$0'}
        unit="MXN"
        delta="Saldo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CFDI-05"
        tokens={tokens}
        title={t('Alertas Lista 69-B')}
        value={dashboard ? String(dashboard.invoicesWith69BAlertCount) : '0'}
        unit="Riesgo"
        delta="SAT 69-B"
        deltaStatus={dashboard && dashboard.invoicesWith69BAlertCount > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
