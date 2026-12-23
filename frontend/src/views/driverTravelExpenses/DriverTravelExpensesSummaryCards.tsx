import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { DriverTravelExpenseSummaryDto } from '../../types/modular-engine';

interface DriverTravelExpensesSummaryCardsProps {
  summary: DriverTravelExpenseSummaryDto | null;
}

export const DriverTravelExpensesSummaryCards: React.FC<DriverTravelExpensesSummaryCardsProps> = ({
  summary
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="VIA-01"
        title={t('Anticipos en Ruta')}
        value={summary?.activeAdvancesInRoute ?? 0}
        delta="+2 hoy"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="VIA-02"
        title="Saldo Pendiente Comprobar"
        value={`$${(summary?.totalPendingBalanceAmount ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="En ruta"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="VIA-03"
        title={t('Comprobantes por Auditar')}
        value={summary?.pendingProofsToAudit ?? 0}
        delta="Mesa CxP"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="VIA-04"
        title="Viáticos Liquidados Hoy"
        value={summary?.liquidatedAdvancesToday ?? 0}
        delta="Conciliados"
        deltaStatus="ok"
      />
    </div>
  );
};
