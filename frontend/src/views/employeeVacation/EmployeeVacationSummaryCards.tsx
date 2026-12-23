import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { VacationIncidentSummaryKpisDto } from './types';

interface EmployeeVacationSummaryCardsProps {
  kpis: VacationIncidentSummaryKpisDto | null;
}

export const EmployeeVacationSummaryCards: React.FC<EmployeeVacationSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-VAC-01"
        title="Padrón Vacacional"
        value={kpis?.totalActiveWorkersWithVacation || 0}
        delta="Colaboradores activos"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-VAC-02"
        title="Por Autorizar"
        value={kpis?.pendingApprovalVacationRequests || 0}
        delta="Jefe o RH pendiente"
        deltaStatus={(kpis?.pendingApprovalVacationRequests || 0) > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-VAC-03"
        title={t('Días Disfrutados')}
        value={kpis?.totalDaysTakenThisYear || 0}
        delta="Días gozados año 2026"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-VAC-04"
        title="Prima Pagada"
        value={`$${(kpis?.totalVacationBonusPaidYear || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Adelantada en solicitudes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-VAC-05"
        title={t('Incidencias Mes')}
        value={kpis?.activeWorkIncidentsMonth || 0}
        delta="Ausencias y permisos"
        deltaStatus={(kpis?.activeWorkIncidentsMonth || 0) > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-VAC-06"
        title={t('Días Festivos')}
        value={kpis?.upcomingHolidaysCount || 0}
        delta="Descansos por venir"
        deltaStatus="ok"
      />
    </div>
  );
};
