import { SpecializedPayrollKpiSummaryDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface SpecializedPayrollSummaryCardsProps {
  kpis: SpecializedPayrollKpiSummaryDto | null;
}

export const SpecializedPayrollSummaryCards: React.FC<SpecializedPayrollSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="KPI-SPT-01"
        title={t('Aguinaldos Calculados')}
        value={kpis?.totalEmployeesEligibleForBonus ?? 0}
        unit="elegibles"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SPT-02"
        title={t('Monto Bruto Aguinaldo')}
        value={`$${(kpis?.totalGrossBonusFiscalAmount ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="fiscal LFT"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SPT-03"
        title="PTU Total Topado"
        value={`$${(kpis?.totalDistributedPtuAmount ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="Art. 127 LFT"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SPT-04"
        title="Pensiones Alimenticias"
        value={kpis?.activeAlimonyOrdersCount ?? 0}
        unit="órdenes activas"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-SPT-05"
        title={t('Créditos FONACOT')}
        value={kpis?.activeFonacotCreditsCount ?? 0}
        unit={`$${(kpis?.monthlyFonacotWithholdingTotal ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 0 })}/m`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SPT-06"
        title={t('ISN Estatal Mensual')}
        value={`$${(kpis?.monthlyStateTaxTotalPayable ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="entidades fed."
        deltaStatus="ok"
      />
    </div>
  );
};
