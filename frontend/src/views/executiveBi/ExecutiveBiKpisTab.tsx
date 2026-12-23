import React from 'react';
import { Plus } from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import { ExecutiveBiSummaryDto } from '../../types/modular-engine';
import { getHealthBadge } from './ExecutiveBiBadges';

interface ExecutiveBiKpisTabProps {
  summary: ExecutiveBiSummaryDto | null;
  onOpenCreateTargetModal: () => void;
}

export const ExecutiveBiKpisTab: React.FC<ExecutiveBiKpisTabProps> = ({
  summary,
  onOpenCreateTargetModal,
}) => {
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)]">
        <div>
          <h2 className="text-base font-semibold text-[color:var(--vtx-textPrimary)]">
            Catálogo y Evaluación de KPIs
          </h2>
          <p className="text-xs text-[color:var(--vtx-textMuted)]">
            Métricas acumuladas del periodo comparadas contra metas corporativas
          </p>
        </div>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onOpenCreateTargetModal}
        >
          <Plus className="w-4 h-4 mr-1" /> Nueva Meta de KPI
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {summary?.kpiSnapshots.map((kpi) => (
          <div
            key={kpi.kpiCode}
            className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm space-y-3"
          >
            <div className="flex items-center justify-between">
              <span className="text-xs font-mono font-semibold text-[color:var(--vtx-textMuted)]">
                {kpi.kpiCode}
              </span>
              {getHealthBadge(kpi.healthStatus)}
            </div>
            <div>
              <h4 className="font-bold text-[color:var(--vtx-textPrimary)] text-sm">{kpi.kpiName}</h4>
              <p className="text-xs text-[color:var(--vtx-textMuted)] capitalize">{kpi.category.toLowerCase()}</p>
            </div>
            <div className="flex items-baseline justify-between pt-2 border-t border-[color:var(--vtx-borderDefault)]">
              <div>
                <span className="text-xs text-[color:var(--vtx-textMuted)]">Real Alcanzado</span>
                <p className="text-xl font-bold text-[color:var(--vtx-textPrimary)]">
                  {kpi.actualValue}{' '}
                  <span className="text-xs font-normal text-[color:var(--vtx-textMuted)]">
                    {kpi.unitOfMeasure}
                  </span>
                </p>
              </div>
              <div className="text-right">
                <span className="text-xs text-[color:var(--vtx-textMuted)]">Meta Periodo</span>
                <p className="text-sm font-semibold text-[color:var(--vtx-textSecondary)]">
                  {kpi.targetValue}{' '}
                  <span className="text-xs font-normal text-[color:var(--vtx-textMuted)]">
                    {kpi.unitOfMeasure}
                  </span>
                </p>
              </div>
            </div>
            <div className="w-full bg-[color:var(--vtx-bgSubtle)] h-2 rounded-full overflow-hidden">
              <div
                className={`h-full ${
                  kpi.healthStatus === 'OPTIMO' || kpi.healthStatus === 'EN_META'
                    ? 'bg-[color:var(--vtx-semanticOkBg)]'
                    : 'bg-[color:var(--vtx-semanticWarnBg)]'
                }`}
                style={{ width: `${Math.min(100, kpi.achievementPercentage)}%` }}
              />
            </div>
            <div className="flex justify-between text-xs text-[color:var(--vtx-textMuted)]">
              <span>Logro: {kpi.achievementPercentage.toFixed(1)}%</span>
              <span>
                Varianza:{' '}
                {kpi.varianceValue >= 0
                  ? `+${kpi.varianceValue.toFixed(2)}`
                  : kpi.varianceValue.toFixed(2)}
              </span>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
