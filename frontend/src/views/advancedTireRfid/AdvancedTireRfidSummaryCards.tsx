import React from 'react';
import { Cpu, Trash2, Activity, Disc } from 'lucide-react';
import type { AdvancedTireDashboardSummaryDto } from '../../types/modular-engine';

interface AdvancedTireRfidSummaryCardsProps {
  summary: AdvancedTireDashboardSummaryDto | null;
}

export const AdvancedTireRfidSummaryCards: React.FC<AdvancedTireRfidSummaryCardsProps> = ({ summary }) => {
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
        <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] mb-2">
          <span className="text-xs font-semibold uppercase tracking-wider">Adopción RFID</span>
          <Cpu className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)]" />
        </div>
        <div className="flex items-baseline gap-2">
          <span className="text-2xl font-bold text-[color:var(--vtx-textPrimary)]">{summary?.rfidAdoptionPercentage ?? 0}%</span>
          <span className="text-xs text-[color:var(--vtx-textMuted)]">
            ({summary?.rfidEquippedCount ?? 0} de {summary?.totalActiveTires ?? 0} llantas)
          </span>
        </div>
        <div className="w-full bg-[color:var(--vtx-bgSubtle)] h-1.5 rounded-full mt-3 overflow-hidden">
          <div
            className="bg-[color:var(--vtx-semanticCryoBg)] h-full rounded-full transition-all duration-500"
            style={{ width: `${Math.min(summary?.rfidAdoptionPercentage ?? 0, 100)}%` }}
          />
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
        <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] mb-2">
          <span className="text-xs font-semibold uppercase tracking-wider">Desmontes del Mes</span>
          <Trash2 className="w-4 h-4 text-[color:var(--vtx-semanticWarnText)]" />
        </div>
        <div className="flex items-baseline gap-2">
          <span className="text-2xl font-bold text-[color:var(--vtx-textPrimary)]">{summary?.dismountsThisMonthCount ?? 0}</span>
          <span className="text-xs text-[color:var(--vtx-textMuted)]">operaciones</span>
        </div>
        <div className="text-xs text-[color:var(--vtx-textMuted)] mt-2">
          Bajas definitivas scrap: <span className="font-semibold text-[color:var(--vtx-semanticCritText)]">{summary?.scrapDecommissionedCount ?? 0}</span>
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
        <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] mb-2">
          <span className="text-xs font-semibold uppercase tracking-wider">Alertas Ejes / Alineación</span>
          <Activity className="w-4 h-4 text-[color:var(--vtx-semanticCritText)]" />
        </div>
        <div className="flex items-baseline gap-2">
          <span className="text-2xl font-bold text-[color:var(--vtx-semanticCritText)]">{summary?.axleAlignmentAlertsCount ?? 0}</span>
          <span className="text-xs text-[color:var(--vtx-textMuted)]">requieren OT taller</span>
        </div>
        <div className="text-xs text-[color:var(--vtx-textMuted)] mt-2">
          Tolerancia máxima TMC: <span className="font-medium text-[color:var(--vtx-textSecondary)]">1.5 mm – 2.0 mm</span>
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
        <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)] mb-2">
          <span className="text-xs font-semibold uppercase tracking-wider">Cascos para Renovado</span>
          <Disc className="w-4 h-4 text-[color:var(--vtx-semanticOkText)]" />
        </div>
        <div className="flex items-baseline gap-2">
          <span className="text-2xl font-bold text-[color:var(--vtx-semanticOkText)]">{summary?.casingsAwaitingRetreadPlantCount ?? 0}</span>
          <span className="text-xs text-[color:var(--vtx-textMuted)]">aptos en planta</span>
        </div>
        <div className="text-xs text-[color:var(--vtx-textMuted)] mt-2">
          Total evaluados: <span className="font-semibold text-[color:var(--vtx-textSecondary)]">{summary?.casingsInEvaluationCount ?? 0}</span>
        </div>
      </div>
    </div>
  );
};
