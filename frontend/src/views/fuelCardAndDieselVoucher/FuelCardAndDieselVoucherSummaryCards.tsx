import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { FuelCardsAndVouchersSummaryDto } from '../../types/modular-engine';

interface FuelCardAndDieselVoucherSummaryCardsProps {
  summary: FuelCardsAndVouchersSummaryDto | null;
}

export const FuelCardAndDieselVoucherSummaryCards: React.FC<FuelCardAndDieselVoucherSummaryCardsProps> = ({
  summary,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="TARJETAS_ACTIVAS"
        title="Tarjetas Activas"
        value={summary?.totalActiveCards ?? 0}
        delta={`Línea: $${(summary?.totalCreditAssigned ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="VALES_EMITIDOS"
        title="Vales Emitidos"
        value={summary?.totalVouchersIssued ?? 0}
        delta={`${(summary?.totalLitersAuthorized ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })} Litros`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TOTAL_COMBUSTIBLE"
        title={t('Gasto Combustible')}
        value={`$${(summary?.totalFuelExpenseAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        delta="Total Combustible"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PENDIENTES_CONCILIAR"
        title="Por Conciliar"
        value={summary?.pendingReconciliationsCount ?? 0}
        delta="Cargas x Conciliar"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="MANIOBRAS_PATIO"
        title="Maniobras"
        value={summary?.totalManeuverVouchersCount ?? 0}
        delta={`$${(summary?.totalManeuversAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })} Patio`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="CUMPLIMIENTO_CFDI"
        title={t('Cumplimiento CFDI')}
        value={`${summary?.reconciliationCompliancePercentage ?? 100}%`}
        delta="Cumplimiento Fiscal"
        deltaStatus="ok"
      />
    </div>
  );
};
