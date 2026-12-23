import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { FixedAssetAndTireDashboardSummaryDto } from '../../types/modular-engine';

export interface FixedAssetAndTireSummaryCardsProps {
  summary: FixedAssetAndTireDashboardSummaryDto | null;
}

export function FixedAssetAndTireSummaryCards({ summary }: FixedAssetAndTireSummaryCardsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="AST-01"
        title={t('Costo Original de Adquisición (MOI)')}
        value={`$${(summary?.totalMoiValue ?? 0).toLocaleString('es-MX', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2,
        })}`}
        delta={`${summary?.totalFixedAssets ?? 0} activos registrados`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="AST-02"
        title="Valor Neto en Libros"
        value={`$${(summary?.totalBookValue ?? 0).toLocaleString('es-MX', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2,
        })}`}
        delta="Art. 34 LISR línea recta"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="AST-03"
        title={t('Flota Activa de Llantas')}
        value={summary?.totalActiveTires ?? 0}
        delta={`${summary?.criticalRetireTiresCount ?? 0} retiros críticos`}
        deltaStatus={summary?.criticalRetireTiresCount ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="AST-04"
        title="Pólizas de Seguro Activas"
        value={summary?.totalInsurancePolicies ?? 0}
        delta={`${summary?.expiringInsurancePoliciesCount ?? 0} por vencer`}
        deltaStatus={
          summary?.expiredInsurancePoliciesCount
            ? 'crit'
            : summary?.expiringInsurancePoliciesCount
            ? 'warn'
            : 'ok'
        }
      />
    </div>
  );
}
