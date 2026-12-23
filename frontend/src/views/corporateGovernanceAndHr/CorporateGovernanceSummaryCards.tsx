import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CorporateGovernanceKpisDto } from '../../types/modular-engine';

interface CorporateGovernanceSummaryCardsProps {
  kpis: CorporateGovernanceKpisDto | null;
}

export const CorporateGovernanceSummaryCards: React.FC<CorporateGovernanceSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="GOV-01"
        title={t('Accionistas Registrados')}
        value={kpis?.totalShareholders ?? 0}
        delta={`${kpis?.totalShareholdingPercentageRepresented.toFixed(1) ?? '100'}% Representado`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="GOV-02"
        title="Parámetros de Empresa"
        value={kpis?.configuredParametersCount ?? 0}
        delta={`${kpis?.totalCompanyGroups ?? 0} Consorcios`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="GOV-03"
        title={t('Estructura Funcional')}
        value={kpis?.totalJobPositionsCount ?? 0}
        delta={`${kpis?.totalDepartmentsCount ?? 0} Departamentos`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="GOV-04"
        title="Requisiciones Activas"
        value={kpis?.pendingRequisitionsCount ?? 0}
        delta={`${kpis?.totalActiveVacanciesRequested ?? 0} Vacantes`}
        deltaStatus={kpis && kpis.pendingRequisitionsCount > 0 ? 'warn' : 'ok'}
      />
    </div>
  );
};
