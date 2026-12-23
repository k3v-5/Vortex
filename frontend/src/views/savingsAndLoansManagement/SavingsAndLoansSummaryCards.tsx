import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { SavingsAndLoansSummaryDto } from './savingsAndLoansTypes';

interface SavingsAndLoansSummaryCardsProps {
  summary: SavingsAndLoansSummaryDto | null;
}

export const SavingsAndLoansSummaryCards: React.FC<SavingsAndLoansSummaryCardsProps> = ({
  summary,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="CAJA-01"
        title={t('Fondo Total de Ahorro')}
        value={`$${(summary?.totalSavingsFundBalance || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${summary?.enrolledWorkersCount || 0} trabajadores activos`}
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="CAJA-02"
        title={t('Cartera Activa de Préstamos')}
        value={`$${(summary?.totalActiveLoansBalance || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${summary?.activeLoansCount || 0} préstamos vía nómina`}
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="CAJA-03"
        title={t('Apoyos Sindicales Otorgados')}
        value={`$${(summary?.totalSupportsDisbursed || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${summary?.activeSupportsCount || 0} fondos otorgados`}
        deltaStatus="warn"
      />

      <VortexKpiCard
        code="CAJA-04"
        title={t('Convenios Comerciales Activos')}
        value={summary?.activeSupplierAgreementsCount || 0}
        delta="Proveedores activos"
        deltaStatus="ok"
      />
    </div>
  );
};
