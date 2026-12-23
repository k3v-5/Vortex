import React from 'react';
import { PodDashboardSummaryDto } from '../../types/modular-engine';
import {
  Clock,
  Search,
  ShieldCheck,
  AlertTriangle,
  XCircle,
  Award,
  DollarSign,
} from 'lucide-react';
import { useVortexI18n } from '../../components/vortex';

interface PodControlSummaryCardsProps {
  summary: PodDashboardSummaryDto;
}

export const PodControlSummaryCards: React.FC<PodControlSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-7 gap-3 mt-4">
      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] p-4 rounded-xl">
        <div className="flex items-center justify-between text-[var(--vtx-textMuted)] text-xs mb-1">
          <span>Pendientes</span>
          <Clock className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
        </div>
        <div className="text-xl font-bold text-[var(--vtx-textPrimary)]">{summary.totalPendingReception}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] mt-1">Por recibir de chofer</div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] p-4 rounded-xl">
        <div className="flex items-center justify-between text-[var(--vtx-textMuted)] text-xs mb-1">
          <span>En Auditoría</span>
          <Search className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
        </div>
        <div className="text-xl font-bold text-[var(--vtx-textPrimary)]">{summary.totalInAudit}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] mt-1">Legibilidad y sellos</div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] p-4 rounded-xl">
        <div className="flex items-center justify-between text-[var(--vtx-textMuted)] text-xs mb-1">
          <span>Liberados Fact.</span>
          <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
        </div>
        <div className="text-xl font-bold text-[var(--vtx-semanticOkText)]">{summary.totalApprovedForBilling}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] mt-1">Con sello Control</div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] p-4 rounded-xl">
        <div className="flex items-center justify-between text-[var(--vtx-textMuted)] text-xs mb-1">
          <span>Discrepancias</span>
          <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
        </div>
        <div className="text-xl font-bold text-[var(--vtx-semanticCritText)]">{summary.totalWithDiscrepancies}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] mt-1">Mermas / Daños</div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] p-4 rounded-xl">
        <div className="flex items-center justify-between text-[var(--vtx-textMuted)] text-xs mb-1">
          <span>Rechazados</span>
          <XCircle className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
        </div>
        <div className="text-xl font-bold text-[var(--vtx-textPrimary)]">{summary.totalRejectedLegibility}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] mt-1">Ilegibles / Incompletos</div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] p-4 rounded-xl">
        <div className="flex items-center justify-between text-[var(--vtx-textMuted)] text-xs mb-1">
          <span>SLA Evidencias</span>
          <Award className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
        </div>
        <div className="text-xl font-bold text-[var(--vtx-semanticCryoText)]">{summary.onTimePodUploadSlaPercentage}%</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] mt-1">{t('Cumplimiento SLA')}</div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] p-4 rounded-xl">
        <div className="flex items-center justify-between text-[var(--vtx-textMuted)] text-xs mb-1">
          <span>Tasa Liberación</span>
          <DollarSign className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
        </div>
        <div className="text-xl font-bold text-[var(--vtx-semanticOkText)]">{summary.billingLiberationRatePercentage}%</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] mt-1">Habilitado a Cobro</div>
      </div>
    </div>
  );
};
