import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TravelExpenseDashboardSummaryDto } from '../../types/modular-engine';

interface TravelExpensesSummaryCardsProps {
  summary: TravelExpenseDashboardSummaryDto | null;
}

export const TravelExpensesSummaryCards: React.FC<TravelExpensesSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="EXP-01"
        title="Solicitudes"
        value={summary?.totalAdvancesRequested ?? 0}
        delta="Registradas en sistema"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="EXP-02"
        title="Autorizados"
        value={summary?.totalAdvancesAuthorized ?? 0}
        delta="Con firma directiva"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="EXP-03"
        title={t('Dispersado')}
        value={`$${(summary?.totalAmountDisbursed ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}`}
        delta={`${summary?.totalAdvancesDisbursed ?? 0} dispersiones`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="EXP-04"
        title={t('Comprobado')}
        value={`$${(summary?.totalAmountVouchersSubmitted ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}`}
        delta="En comprobantes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="EXP-05"
        title={t('Deducibles SAT')}
        value={`$${(summary?.totalAmountDeductible ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}`}
        delta={`No deducible: $${(summary?.totalAmountNonDeductible ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="EXP-06"
        title="Saldo Pendiente"
        value={`$${(summary?.totalOutstandingBalance ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}`}
        delta="Por reintegrar o liquidar"
        deltaStatus="warn"
      />
    </div>
  );
};
