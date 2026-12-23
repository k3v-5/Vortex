import React from 'react';
import { VortexKpiCard } from '../../components/vortex';
import { SeveranceDashboardSummaryDto } from '../../types/modular-engine';

interface EmployeeSeveranceSummaryCardsProps {
  summary: SeveranceDashboardSummaryDto | null;
  formatCurrency: (val?: number) => string;
}

export const EmployeeSeveranceSummaryCards: React.FC<EmployeeSeveranceSummaryCardsProps> = ({
  summary,
  formatCurrency,
}) => {
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-SEV-01"
        title="Expedientes"
        value={summary?.totalSettlements || 0}
        unit="Total registrados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SEV-02"
        title="Por Aprobar RH"
        value={summary?.pendingApprovalCount || 0}
        unit="Pendiente Vo.Bo. RH"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-SEV-03"
        title="Vo.Bo. Jurídico"
        value={summary?.pendingLegalCount || 0}
        unit="Blindaje legal"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-SEV-04"
        title="Por Dispersar"
        value={summary?.pendingDisbursementCount || 0}
        unit="En Tesorería SPEI"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-SEV-05"
        title="Ratificados CFCRL"
        value={summary?.ratifiedCfcrlCount || 0}
        unit="Con fe pública laboral"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SEV-06"
        title="Total Pagado"
        value={formatCurrency(summary?.totalNetDisbursedAmount)}
        unit="Dispersión acumulada"
        deltaStatus="ok"
      />
    </div>
  );
};
