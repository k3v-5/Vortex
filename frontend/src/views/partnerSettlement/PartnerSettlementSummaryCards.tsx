import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { PartnerSettlementSummaryKpisDto } from '../../types/modular-engine';

export interface PartnerSettlementSummaryCardsProps {
  kpis: PartnerSettlementSummaryKpisDto | null;
}

export const PartnerSettlementSummaryCards = ({ kpis }: PartnerSettlementSummaryCardsProps) => {
  const { t } = useVortexI18n();
  if (!kpis) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="LIQ-01"
        title="Total Liquidaciones"
        value={kpis.totalSettlementsCount}
        delta={`${kpis.pendingApprovalCount} pend. / ${kpis.authorizedCount} aut.`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="LIQ-02"
        title={t('Flete Facturado')}
        value={`$${kpis.totalFreightRevenueMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Ingresos flete socios"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="LIQ-03"
        title={t('Deducciones Aplicadas')}
        value={`$${kpis.totalDeductionsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Diésel, casetas, taller"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="LIQ-04"
        title={t('Neto Dispersado')}
        value={`$${kpis.totalNetDisbursedMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Saldos liquidados"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="LIQ-05"
        title={t('Líneas Aliadas')}
        value={kpis.allySettlementsCount}
        delta={`$${kpis.totalAllyDisbursementMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="LIQ-06"
        title="Patio y Amarradores"
        value={kpis.yardMovementsCount + kpis.tieDownServicesCount}
        delta={`$${(kpis.totalYardMovementsAmountMxn + kpis.totalTieDownAmountMxn).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus="ok"
      />
    </div>
  );
};
