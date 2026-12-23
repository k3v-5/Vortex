import React from 'react';
import { FiscalAuditKpisDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface FiscalConfrontaSummaryCardsProps {
  kpis: FiscalAuditKpisDto | null;
}

export const FiscalConfrontaSummaryCards: React.FC<FiscalConfrontaSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-BAT"
        title={t('Lotes Confronta')}
        value={kpis?.totalConfrontaBatches || 0}
        delta="Cargas procesadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-DISC"
        title="Discrepancias"
        value={kpis?.openDiscrepanciesCount || 0}
        delta="Incidencias abiertas"
        deltaStatus={(kpis?.openDiscrepanciesCount || 0) > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-CED"
        title={t('Cédulas IMSS')}
        value={kpis?.pendingCedulasCount || 0}
        delta="Por liquidar"
        deltaStatus={(kpis?.pendingCedulasCount || 0) > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-ADJ"
        title={t('Ajustes Anuales')}
        value={kpis?.annualTaxAdjustmentsCount || 0}
        delta="ISR calculado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-LAY"
        title="Layouts Activos"
        value={kpis?.configuredLayoutsCount || 0}
        delta="Estructuras"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-XML"
        title="XMLs Auditados"
        value={kpis?.auditedXmlsCount || 0}
        delta="CFDI 4.0"
        deltaStatus="ok"
      />
    </div>
  );
};
