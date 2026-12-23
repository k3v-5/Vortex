import React from 'react';
import { VortexBlockShell, useVortexI18n } from '../../components/vortex';
import type { PayrollEmployerLiabilityDto } from '../../types/modular-engine';

export interface LiabilitiesTabProps {
  liabilities: PayrollEmployerLiabilityDto[];
}

export const LiabilitiesTab: React.FC<LiabilitiesTabProps> = ({ liabilities }) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell code="PTU-LIAB" title={t('Catálogo y Cuotas de Obligaciones Patronales (Seguridad Social & Cargas Fiscales)')}>
      <div className="p-4 space-y-4">
        <p className="text-xs text-[color:var(--vtx-textMuted)]">
          Cuotas patronales del IMSS, INFONAVIT 5%, SAR 2% e Impuesto Sobre Nóminas (ISN 3%) asociadas a sueldos y percepciones de fin de ejercicio.
        </p>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          {liabilities.map((l) => (
            <div
              key={l.id}
              className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[color:var(--vtx-bgElevated)] space-y-2 text-xs"
            >
              <div className="flex items-center justify-between">
                <span className="font-mono font-bold text-[color:var(--vtx-textPrimary)]">{l.liabilityCode}</span>
                <span className="text-[10px] px-2 py-0.5 rounded-full font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
                  {(l.ratePercentage * 100).toFixed(2)}%
                </span>
              </div>

              <div className="text-sm font-bold text-[color:var(--vtx-textPrimary)]">{l.conceptName}</div>
              <div className="text-[11px] text-[color:var(--vtx-textMuted)]">Régimen: {l.liabilityType} &bull; SAT: {l.satCode}</div>

              <div className="grid grid-cols-2 gap-2 pt-2 border-t border-[color:var(--vtx-borderDefault)] text-[11px]">
                <div>
                  <span className="text-[color:var(--vtx-textMuted)]">Cargo:</span>
                  <div className="font-mono text-[color:var(--vtx-textPrimary)]">{l.debitAccount}</div>
                </div>
                <div>
                  <span className="text-[color:var(--vtx-textMuted)]">Abono:</span>
                  <div className="font-mono text-[color:var(--vtx-textPrimary)]">{l.creditAccount}</div>
                </div>
              </div>
            </div>
          ))}
        </div>
      </div>
    </VortexBlockShell>
  );
};
