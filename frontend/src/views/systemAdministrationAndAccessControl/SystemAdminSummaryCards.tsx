import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { SystemAdministrationKpisDto } from './types';

interface SystemAdminSummaryCardsProps {
  kpis: SystemAdministrationKpisDto;
}

export const SystemAdminSummaryCards: React.FC<SystemAdminSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-ADM-MODULES"
        title={t('Módulos Activos')}
        value={kpis.totalActiveModulesCount}
        delta="+100% operativos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ADM-PROFILES"
        title="Perfiles RBAC"
        value={kpis.registeredSecurityProfilesCount}
        delta="Matrices activas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ADM-NOTICES"
        title={t('Avisos Activos')}
        value={kpis.activeSystemNoticesCount}
        delta="En emisión"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-ADM-VISITS"
        title="Visitas Registradas"
        value={kpis.todayPageVisitsCount}
        delta="Auditoría hoy"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ADM-RULES"
        title="Reglas de Validación"
        value={kpis.activeValidationRulesCount}
        delta="Supervisión viva"
        deltaStatus="ok"
      />
    </div>
  );
};
