import React from 'react';
import { CheckCircle2, Gauge, TrendingUp, Truck } from 'lucide-react';
import { ExecutiveBiSummaryDto } from '../../types/modular-engine';
import { useVortexI18n } from '../../components/vortex';

interface ExecutiveBiSummaryCardsProps {
  summary: ExecutiveBiSummaryDto;
}

export const ExecutiveBiSummaryCards: React.FC<ExecutiveBiSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      {/* On-Time Delivery */}
      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm relative overflow-hidden">
        <div className="flex items-center justify-between">
          <span className="text-xs font-semibold text-[color:var(--vtx-textMuted)] uppercase tracking-wider">
            On-Time Delivery
          </span>
          <span className="p-2 bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] rounded-lg">
            <CheckCircle2 className="w-4 h-4" />
          </span>
        </div>
        <div className="mt-3 flex items-baseline gap-2">
          <span className="text-2xl font-bold text-[color:var(--vtx-textPrimary)]">
            {summary.actualOtd.toFixed(1)}%
          </span>
          <span className="text-xs text-[color:var(--vtx-textMuted)] font-medium">
            Meta: {summary.targetOtd.toFixed(1)}%
          </span>
        </div>
        <div className="mt-2 w-full bg-[color:var(--vtx-bgSubtle)] h-1.5 rounded-full overflow-hidden">
          <div
            className={`h-full ${
              summary.actualOtd >= summary.targetOtd
                ? 'bg-[color:var(--vtx-semanticOkBg)]'
                : 'bg-[color:var(--vtx-semanticWarnBg)]'
            }`}
            style={{ width: `${Math.min(100, summary.targetOtd > 0 ? (summary.actualOtd / summary.targetOtd) * 100 : 0)}%` }}
          />
        </div>
      </div>

      {/* Rendimiento Diésel */}
      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm relative overflow-hidden">
        <div className="flex items-center justify-between">
          <span className="text-xs font-semibold text-[color:var(--vtx-textMuted)] uppercase tracking-wider">
            Rendimiento Diésel
          </span>
          <span className="p-2 bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)] rounded-lg">
            <Gauge className="w-4 h-4" />
          </span>
        </div>
        <div className="mt-3 flex items-baseline gap-2">
          <span className="text-2xl font-bold text-[color:var(--vtx-textPrimary)]">
            {summary.actualDieselKmPerLiter.toFixed(2)}
          </span>
          <span className="text-xs text-[color:var(--vtx-textMuted)] font-medium">
            km/l (Meta: {summary.targetDieselKmPerLiter.toFixed(2)})
          </span>
        </div>
        <div className="mt-2 w-full bg-[color:var(--vtx-bgSubtle)] h-1.5 rounded-full overflow-hidden">
          <div
            className="h-full bg-[color:var(--vtx-semanticCryoBg)]"
            style={{
              width: `${Math.min(
                100,
                summary.targetDieselKmPerLiter > 0
                  ? (summary.actualDieselKmPerLiter / summary.targetDieselKmPerLiter) * 100
                  : 0
              )}%`,
            }}
          />
        </div>
      </div>

      {/* Margen Operativo */}
      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm relative overflow-hidden">
        <div className="flex items-center justify-between">
          <span className="text-xs font-semibold text-[color:var(--vtx-textMuted)] uppercase tracking-wider">
            
            {t('Margen Operativo')}
          </span>
          <span className="p-2 bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)] rounded-lg">
            <TrendingUp className="w-4 h-4" />
          </span>
        </div>
        <div className="mt-3 flex items-baseline gap-2">
          <span className="text-2xl font-bold text-[color:var(--vtx-textPrimary)]">
            {summary.actualGrossMarginPercentage.toFixed(1)}%
          </span>
          <span className="text-xs text-[color:var(--vtx-textMuted)] font-medium">
            Meta: {summary.targetGrossMarginPercentage.toFixed(1)}%
          </span>
        </div>
        <div className="mt-2 w-full bg-[color:var(--vtx-bgSubtle)] h-1.5 rounded-full overflow-hidden">
          <div
            className="h-full bg-[color:var(--vtx-semanticCryoBg)]"
            style={{
              width: `${Math.min(
                100,
                summary.targetGrossMarginPercentage > 0
                  ? (summary.actualGrossMarginPercentage / summary.targetGrossMarginPercentage) * 100
                  : 0
              )}%`,
            }}
          />
        </div>
      </div>

      {/* Utilización Flota */}
      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm relative overflow-hidden">
        <div className="flex items-center justify-between">
          <span className="text-xs font-semibold text-[color:var(--vtx-textMuted)] uppercase tracking-wider">
            Utilización Flota
          </span>
          <span className="p-2 bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)] rounded-lg">
            <Truck className="w-4 h-4" />
          </span>
        </div>
        <div className="mt-3 flex items-baseline gap-2">
          <span className="text-2xl font-bold text-[color:var(--vtx-textPrimary)]">
            {summary.fleetUtilization.utilizationPercentage.toFixed(1)}%
          </span>
          <span className="text-xs text-[color:var(--vtx-textMuted)] font-medium">
            ({summary.fleetUtilization.inTrip}/{summary.fleetUtilization.totalUnits} tractos en ruta)
          </span>
        </div>
        <div className="mt-2 w-full bg-[color:var(--vtx-bgSubtle)] h-1.5 rounded-full overflow-hidden">
          <div
            className="h-full bg-[color:var(--vtx-semanticCryoBg)]"
            style={{ width: `${Math.min(100, summary.fleetUtilization.utilizationPercentage)}%` }}
          />
        </div>
      </div>
    </div>
  );
};
