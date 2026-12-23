import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { DirectDepositSummaryDto } from '../../types/modular-engine';

interface DirectDepositReimbursementSummaryCardsProps {
  metrics: DirectDepositSummaryDto | null;
}

export const DirectDepositReimbursementSummaryCards: React.FC<DirectDepositReimbursementSummaryCardsProps> = ({
  metrics,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-DDR-01"
        title={t('Depósitos Directos')}
        value={`$${(metrics?.totalDirectDepositsAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit={`${metrics?.totalDirectDepositsCount || 0} reg`}
      />

      <VortexKpiCard
        code="KPI-DDR-02"
        title={t('Depósitos Pendientes')}
        value={`$${(metrics?.pendingDirectDepositsAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit={`${metrics?.pendingDirectDepositsCount || 0} pend`}
        deltaStatus="warn"
      />

      <VortexKpiCard
        code="KPI-DDR-03"
        title="Reembolsos de Ruta"
        value={`$${(metrics?.totalReimbursementsAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit={`${metrics?.totalReimbursementsCount || 0} comp`}
      />

      <VortexKpiCard
        code="KPI-DDR-04"
        title="Reembolsos a Revisar"
        value={`$${(metrics?.pendingReimbursementsAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit={`${metrics?.pendingReimbursementsCount || 0} trámite`}
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="KPI-DDR-05"
        title="Viáticos Adicionales"
        value={`$${(metrics?.additionalViaticosAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit={`${metrics?.additionalViaticosCount || 0} cont`}
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="KPI-DDR-06"
        title={t('Caja Chica Dispersada')}
        value={`$${(metrics?.pettyCashDisbursementsAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit={`${metrics?.pettyCashDisbursementsCount || 0} layouts`}
        deltaStatus="ok"
      />
    </div>
  );
};
