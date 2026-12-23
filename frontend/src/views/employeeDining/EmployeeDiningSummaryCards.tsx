import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import {
  DiningDashboardSummaryDto,
  EmployeeMealVoucherResponseDto
} from './employeeDiningTypes';

interface EmployeeDiningSummaryCardsProps {
  dashboard: DiningDashboardSummaryDto | null;
  facilitiesCount: number;
  vouchers: EmployeeMealVoucherResponseDto[];
  consumptionsCount: number;
  fraudAlertsCount: number;
  formatCurrency: (val?: number) => string;
}

export const EmployeeDiningSummaryCards: React.FC<EmployeeDiningSummaryCardsProps> = ({
  dashboard,
  facilitiesCount,
  vouchers,
  consumptionsCount,
  fraudAlertsCount,
  formatCurrency
}) => {
  const { t } = useVortexI18n();
  const activeVouchersCount = dashboard?.activeVouchersCount ?? vouchers.filter(v => v.status === 'Emitido').length;
  const fraudCount = dashboard?.suspectedFraudEventsCount ?? fraudAlertsCount;

  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3.5 mb-6">
      <VortexKpiCard
        code="KPI-EDN-01"
        title={t('Comedores Activos')}
        value={dashboard?.totalDiningFacilities ?? facilitiesCount}
        unit="patios"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-EDN-02"
        title="Vales Activos"
        value={activeVouchersCount}
        unit="pendientes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-EDN-03"
        title={t('Consumos del Mes')}
        value={dashboard?.totalConsumptionsThisMonth ?? consumptionsCount}
        unit="servicios"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-EDN-04"
        title="Subsidio Empresa"
        value={formatCurrency(dashboard?.totalCompanySubsidyThisMonth)}
        unit="patronal"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-EDN-05"
        title={t('Descuento Nómina')}
        value={formatCurrency(dashboard?.totalEmployeePayrollDeductionThisMonth)}
        unit="cuota"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-EDN-06"
        title={t('Alertas de Fraude')}
        value={fraudCount}
        unit="alertas"
        deltaStatus={fraudCount > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
