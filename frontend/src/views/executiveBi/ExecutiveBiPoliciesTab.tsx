import React from 'react';
import { ShieldCheck, FileCheck, Target } from 'lucide-react';
import { ExecutiveBiSummaryDto } from '../../types/modular-engine';
import { useVortexI18n } from '../../components/vortex';

interface ExecutiveBiPoliciesTabProps {
  summary: ExecutiveBiSummaryDto | null;
}

export const ExecutiveBiPoliciesTab: React.FC<ExecutiveBiPoliciesTabProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm space-y-6">
      <div>
        <h2 className="text-lg font-semibold text-[color:var(--vtx-textPrimary)]">
          Gobernanza y Metas Operativas: {summary.policyName}
        </h2>
        <p className="text-xs text-[color:var(--vtx-textMuted)]">
          Parámetros de control de gestión, cumplimiento de acuerdos y directrices unificadas para {summary.companyName}.
        </p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        {/* Active Directives Card */}
        <div className="p-5 rounded-xl border border-[color:var(--vtx-semanticCryoBorder)] bg-[color:var(--vtx-semanticCryoBg)] shadow-md">
          <div className="flex items-center justify-between mb-3">
            <h3 className="font-bold text-[color:var(--vtx-textPrimary)] flex items-center gap-2">
              <Target className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)]" />
              {summary.policyName}
            </h3>
            <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textSecondary)]">
              {summary.companyName}
            </span>
          </div>
          <p className="text-xs text-[color:var(--vtx-textSecondary)] mb-4">
            Directrices operativas y umbrales de servicio aplicables a las operaciones de la entidad activa.
          </p>
          <ul className="space-y-2 text-xs">
            <li className="flex justify-between py-1 border-b border-[color:var(--vtx-borderDefault)]">
              <span className="text-[color:var(--vtx-textSecondary)]">Meta On-Time Delivery (OTD):</span>
              <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
                {summary.targetOtd.toFixed(1)}%
              </span>
            </li>
            <li className="flex justify-between py-1 border-b border-[color:var(--vtx-borderDefault)]">
              <span className="text-[color:var(--vtx-textSecondary)]">Tolerancia Kilómetros Vacíos:</span>
              <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
                &le; {summary.maxEmptyKmPercentage.toFixed(1)}%
              </span>
            </li>
            <li className="flex justify-between py-1 border-b border-[color:var(--vtx-borderDefault)]">
              <span className="text-[color:var(--vtx-textSecondary)]">Meta Rendimiento Diésel:</span>
              <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
                {summary.targetDieselKmPerLiter.toFixed(2)} km/l
              </span>
            </li>
            <li className="flex justify-between py-1 border-b border-[color:var(--vtx-borderDefault)]">
              <span className="text-[color:var(--vtx-textSecondary)]">Margen Bruto Mínimo:</span>
              <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
                {summary.targetGrossMarginPercentage.toFixed(1)}%
              </span>
            </li>
          </ul>
        </div>

        {/* Corporate Governance and Audit */}
        <div className="p-5 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[color:var(--vtx-bgSubtle)]">
          <div className="flex items-center justify-between mb-3">
            <h3 className="font-bold text-[color:var(--vtx-textPrimary)] flex items-center gap-2">
              <ShieldCheck className="w-4 h-4 text-[color:var(--vtx-semanticOkText)]" />
              Gobernanza y Control de Gestión
            </h3>
            <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-bgSurface)] text-[color:var(--vtx-textSecondary)] border border-[color:var(--vtx-borderDefault)]">
              
              {t('Auditoría')}
            </span>
          </div>
          <p className="text-xs text-[color:var(--vtx-textSecondary)] mb-4">
            Controles automáticos de mitigación de riesgos, bitácora de dictámenes y recalculo periódico de métricas.
          </p>
          <ul className="space-y-2 text-xs">
            <li className="flex items-start gap-2 py-1 border-b border-[color:var(--vtx-borderDefault)]">
              <FileCheck className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)] flex-shrink-0 mt-0.5" />
              <div>
                <span className="font-semibold text-[color:var(--vtx-textPrimary)]">Dictámenes de Torre de Control:</span>
                <p className="text-[color:var(--vtx-textMuted)]">Resolución formal de alertas críticas y advertencias con registro auditable.</p>
              </div>
            </li>
            <li className="flex items-start gap-2 py-1 border-b border-[color:var(--vtx-borderDefault)]">
              <FileCheck className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)] flex-shrink-0 mt-0.5" />
              <div>
                <span className="font-semibold text-[color:var(--vtx-textPrimary)]">Evaluación Mensual de Metas:</span>
                <p className="text-[color:var(--vtx-textMuted)]">Monitoreo continuo de varianzas y semaforización de salud operativa y financiera.</p>
              </div>
            </li>
            <li className="flex items-start gap-2 py-1">
              <FileCheck className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)] flex-shrink-0 mt-0.5" />
              <div>
                <span className="font-semibold text-[color:var(--vtx-textPrimary)]">Auditoría Multi-Tenant:</span>
                <p className="text-[color:var(--vtx-textMuted)]">Aislamiento por empresa y trazabilidad de cambios en parámetros corporativos.</p>
              </div>
            </li>
          </ul>
        </div>
      </div>
    </div>
  );
};
