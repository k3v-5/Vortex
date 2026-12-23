import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { VortexThemeTokens } from '../../components/vortex';
import type { OperationalExpenseVerificationSummaryDto } from '../../types/modular-engine';

interface OperationalExpenseVerificationSummaryCardsProps {
  summary: OperationalExpenseVerificationSummaryDto | null;
  loading: boolean;
  tokens: VortexThemeTokens;
}

export const OperationalExpenseVerificationSummaryCards: React.FC<
  OperationalExpenseVerificationSummaryCardsProps
> = ({ summary, loading, tokens }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="KPI-ADV"
        title="Total Anticipado"
        value={`$${(summary?.totalAdvancedAmountMxn || 0).toLocaleString('es-MX')}`}
        unit="MXN"
        delta={`${summary?.totalVouchersCount || 0} Vales`}
        deltaStatus="cryo"
        spark={[55, 65, 72, 80, 90, 95]}
        tokens={tokens}
        skeleton={loading}
      />
      <VortexKpiCard
        code="KPI-VER"
        title="Total Comprobado"
        value={`$${(summary?.totalVerifiedAmountMxn || 0).toLocaleString('es-MX')}`}
        unit="MXN"
        delta={`${summary?.totalReceiptsCount || 0} CFDI/Vales`}
        deltaStatus="ok"
        spark={[40, 58, 70, 82, 88, 96]}
        tokens={tokens}
        skeleton={loading}
      />
      <VortexKpiCard
        code="KPI-PND"
        title="Saldo por Comprobar"
        value={`$${(summary?.totalPendingBalanceMxn || 0).toLocaleString('es-MX')}`}
        unit="MXN"
        delta={`${summary?.pendingVerificationCount || 0} Abiertos`}
        deltaStatus="warn"
        spark={[75, 68, 60, 52, 48, 42]}
        tokens={tokens}
        skeleton={loading}
      />
      <VortexKpiCard
        code="KPI-AKW"
        title={t('Clasificados Auto KW')}
        value={summary?.autoClassifiedByKeywordCount ?? 0}
        unit="Comprobantes"
        delta={`${summary?.activeKeywordsCount || 0} Reglas`}
        deltaStatus="ok"
        spark={[30, 50, 65, 80, 92, 100]}
        tokens={tokens}
        skeleton={loading}
      />
      <VortexKpiCard
        code="KPI-YRD"
        title="Tarifas Gasto Patio"
        value={summary?.yardExpenseTypesCount ?? 0}
        unit="Conceptos"
        delta="Patios Activos"
        deltaStatus="cryo"
        spark={[60, 65, 70, 75, 85, 90]}
        tokens={tokens}
        skeleton={loading}
      />
      <VortexKpiCard
        code="KPI-CNV"
        title="Saldos en Convenio"
        value={`$${(summary?.totalAgreedBalanceMxn || 0).toLocaleString('es-MX')}`}
        unit="MXN"
        delta={`${summary?.activeBalanceAgreementsCount || 0} Vigentes`}
        deltaStatus="warn"
        spark={[50, 55, 60, 58, 52, 45]}
        tokens={tokens}
        skeleton={loading}
      />
    </div>
  );
};
