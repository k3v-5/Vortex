import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { SpecializedOperationsKpiSummaryDto } from '../../types/modular-engine';

interface SpecializedPayrollSummaryCardsProps {
  kpis: SpecializedOperationsKpiSummaryDto | null;
}

export const SpecializedPayrollSummaryCards: React.FC<SpecializedPayrollSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-CAD-01"
        title={t('Cadetes en Academia')}
        value={kpis?.activeCadetsCount ?? 0}
        unit="alumnos"
      />
      <VortexKpiCard
        code="KPI-CAD-02"
        title={t('Dispersión Escuelita')}
        value={`$${(kpis?.cadetsDisbursedAmountMonth ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus="ok"
        unit="MXN"
      />
      <VortexKpiCard
        code="KPI-CAD-03"
        title={t('Amarradores de Patio')}
        value={kpis?.activeLashersCount ?? 0}
        unit="operarios"
      />
      <VortexKpiCard
        code="KPI-CAD-04"
        title={t('Dispersión Amarradores')}
        value={`$${(kpis?.lashingsDisbursedAmountMonth ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus="cryo"
        unit="MXN"
      />
      <VortexKpiCard
        code="KPI-CAD-05"
        title={t('Bonos & Deducciones')}
        value={`${kpis?.activeBonusRulesCount ?? 0} / ${kpis?.activeFleetDeductionsCount ?? 0}`}
        unit="reglas"
      />
      <VortexKpiCard
        code="KPI-CAD-06"
        title="Recibos Extraordinarios"
        value={kpis?.pendingExtraordinaryReceiptsCount ?? 0}
        deltaStatus="warn"
        unit="pendientes"
      />
    </div>
  );
};
