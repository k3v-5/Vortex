import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { FixedAssetKpiSummaryDto } from '../../types/modular-engine';

interface FixedAssetAndDepreciationSummaryCardsProps {
  kpis: FixedAssetKpiSummaryDto | null;
}

export const FixedAssetAndDepreciationSummaryCards: React.FC<
  FixedAssetAndDepreciationSummaryCardsProps
> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="AST-01"
        title={t('Activos Monitoreados')}
        value={kpis?.totalAssetsTracked ?? 0}
        delta="Tractos, Cajas y Dollies"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="AST-02"
        title={t('Activos Operativos')}
        value={kpis?.operationalAssetsCount ?? 0}
        delta="En tránsito o patio"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="AST-03"
        title={t('Detenidos Sin Viaje')}
        value={kpis?.idleAssetsCount ?? 0}
        delta="Requieren autorización"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="AST-04"
        title={t('Costo MOI Activos')}
        value={`$${(kpis?.totalMoiValue ?? 0).toLocaleString('es-MX', {
          maximumFractionDigits: 0,
        })}`}
        delta="Monto original invertido"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="AST-05"
        title={t('Depreciación Mes')}
        value={`$${(kpis?.monthlyDepreciationExpense ?? 0).toLocaleString(
          'es-MX',
          { maximumFractionDigits: 0 }
        )}`}
        delta="Gasto contable mensual"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="AST-06"
        title={t('Enajenaciones CFDI')}
        value={kpis?.totalDisposalInvoicesYtd ?? 0}
        delta={`$${(kpis?.totalDisposalSalesAmount ?? 0).toLocaleString(
          'es-MX',
          { maximumFractionDigits: 0 }
        )} MXN`}
        deltaStatus="ok"
      />
    </div>
  );
};
