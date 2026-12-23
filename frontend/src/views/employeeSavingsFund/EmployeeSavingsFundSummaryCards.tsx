import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { EmployeeSavingsDashboardSummaryDto } from './employeeSavingsFundTypes';

interface SummaryCardsProps {
  summary: EmployeeSavingsDashboardSummaryDto | null;
}

export const EmployeeSavingsFundSummaryCards: React.FC<SummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="KPI-ESF-01"
        title={t('Ciclos Activos')}
        value={summary ? summary.totalActiveCycles : 0}
        unit="En operación"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ESF-02"
        title="Trabajadores"
        value={summary ? summary.totalEnrolledEmployees : 0}
        unit="Cuentas inscritas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ESF-03"
        title={t('Fondo Ahorrado')}
        value={`$${summary ? summary.totalSavingsFundBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 }) : '0.00'}`}
        unit="Saldo acumulado"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-ESF-04"
        title="Rendimientos"
        value={`$${summary ? summary.totalYieldInterestPaid.toLocaleString('es-MX', { minimumFractionDigits: 2 }) : '0.00'}`}
        unit="Intereses pagados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ESF-05"
        title="Saldo Préstamos"
        value={`$${summary ? summary.totalOutstandingLoansBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 }) : '0.00'}`}
        unit={`${summary?.activeLoansCount || 0} activos`}
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-ESF-06"
        title="Revisión Comité"
        value={summary ? summary.pendingCommitteeAuthorizationsCount : 0}
        unit="Firmas pendientes"
        deltaStatus="warn"
      />
    </div>
  );
};
