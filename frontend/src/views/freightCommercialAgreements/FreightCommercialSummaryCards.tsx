import React from 'react';
import { VortexKpiCard, type VortexThemeTokens, useVortexI18n } from '../../components/vortex';
import type { FreightCommercialKpis } from '../../types/modular-engine';

interface FreightCommercialSummaryCardsProps {
  tokens: VortexThemeTokens;
  kpis: FreightCommercialKpis;
  loadingKpis: boolean;
  formatCurrency: (val: number) => string;
}

export const FreightCommercialSummaryCards: React.FC<FreightCommercialSummaryCardsProps> = ({
  tokens,
  kpis,
  loadingKpis,
  formatCurrency,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-COM-AGREEMENTS"
        tokens={tokens}
        title={t('Convenios Vigentes')}
        value={loadingKpis ? '...' : kpis.activeAgreementsCount.toString()}
        unit="Contratos"
        delta="Tarifas autorizadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-COM-DEPOSITS"
        tokens={tokens}
        title={t('Depósitos Disponibles')}
        value={loadingKpis ? '...' : formatCurrency(kpis.totalAvailableDepositsMxn)}
        unit="MXN"
        delta="Fondos en garantía"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-COM-CREDITNOTES"
        tokens={tokens}
        title="Notas Crédito en Cartera"
        value={loadingKpis ? '...' : formatCurrency(kpis.totalCreditNotesAvailableMxn)}
        unit="MXN"
        delta="Saldo bonificable"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-COM-APPLICATIONS"
        tokens={tokens}
        title={t('Cobranza Aplicada (Mes)')}
        value={loadingKpis ? '...' : formatCurrency(kpis.totalAppliedThisMonthMxn)}
        unit="MXN"
        delta="Amortización fletes"
        deltaStatus="ok"
      />
    </div>
  );
};
