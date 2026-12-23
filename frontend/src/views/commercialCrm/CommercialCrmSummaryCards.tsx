import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CommercialCrmDashboardKpis } from '../../types/modular-engine';

interface CommercialCrmSummaryCardsProps {
  kpis: CommercialCrmDashboardKpis | null;
  isLoading: boolean;
}

export const CommercialCrmSummaryCards: React.FC<CommercialCrmSummaryCardsProps> = ({
  kpis,
  isLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="CTAS"
        title={t('Cuentas Activas')}
        value={kpis?.totalActiveAccounts ?? 0}
        delta="Vigentes"
        deltaStatus="ok"
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="COTI"
        title="Cotizaciones"
        value={kpis?.openQuotationsCount ?? 0}
        delta="En Negociación"
        deltaStatus="cryo"
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="PIPE"
        title="Pipeline Volumen"
        value={kpis ? `$${(kpis.pipelineQuotationVolumeMxn / 1000000).toFixed(2)}M` : '$0M'}
        delta="Proyectado MXN"
        deltaStatus="ok"
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="CONV"
        title={t('Convenios Activos')}
        value={kpis?.activeSalesAgreementsCount ?? 0}
        delta="Tarifas Marco"
        deltaStatus="ok"
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="PEND"
        title="Pendientes Firma"
        value={kpis?.pendingAgreementsApprovalCount ?? 0}
        delta="Dirección Comercial"
        deltaStatus={kpis && kpis.pendingAgreementsApprovalCount > 0 ? 'warn' : 'ok'}
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="ACTV"
        title={t('Agenda Comercial')}
        value={kpis?.scheduledActivitiesCount ?? 0}
        delta="Visitas y Cierres"
        deltaStatus="cryo"
        skeleton={isLoading}
      />
    </div>
  );
};
