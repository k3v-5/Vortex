import React from 'react';
import { Plus } from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import { AutomotiveAiagDamageClaimDto } from '../../types/modular-engine';

interface CarHaulerDamagesTabProps {
  claims: AutomotiveAiagDamageClaimDto[];
  onOpenDamageModal: () => void;
  handleApproveQuality: (claimId: number, approved: boolean) => Promise<void>;
}

export const CarHaulerDamagesTab: React.FC<CarHaulerDamagesTabProps> = ({
  claims,
  onOpenDamageModal,
  handleApproveQuality
}) => {
  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
        <div>
          <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <span className="w-2.5 h-2.5 rounded-full bg-[var(--vtx-semanticCritText)]"></span>
            Matriz de Siniestros & Codificación Cuatripartita AIAG (ECG Standard)
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
            Código estandarizado: [PE: Parte] + [TD: Tipo] + [SD: Severidad] + [LD: Lado] con dictamen de responsabilidad.
          </p>
        </div>
        <VortexButton
          size="sm"
          variant="danger"
          icon={Plus}
          onClick={onOpenDamageModal}
        >
          Levantar Reporte AIAG
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {claims.map((claim) => (
          <div
            key={claim.id}
            className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)] flex flex-col justify-between shadow-lg"
          >
            <div>
              <div className="flex justify-between items-start">
                <span className="text-xs font-mono font-bold text-[var(--vtx-semanticCryoText)]">{claim.claimFolio}</span>
                <span
                  className={`px-2 py-0.5 text-[10px] font-bold rounded ${
                    claim.status === 'AprobadoCalidad'
                      ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                      : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                  }`}
                >
                  {claim.status}
                </span>
              </div>

              <div className="mt-2 font-mono text-sm font-extrabold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <span className="px-2 py-0.5 bg-[var(--vtx-bgSurface)] rounded border border-[var(--vtx-borderStrong)] text-[var(--vtx-semanticCritText)]">
                  {claim.fullAiagCode}
                </span>
                <span className="text-xs text-[var(--vtx-textMuted)] font-sans font-normal truncate">
                  VIN: {claim.vin}
                </span>
              </div>

              <div className="mt-3 space-y-1 text-xs text-[var(--vtx-textSecondary)]">
                <div>
                  <strong>PE (Parte):</strong> {claim.aiagPartDescription}
                </div>
                <div>
                  <strong>TD (Tipo):</strong> {claim.aiagDamageTypeDescription}
                </div>
                <div>
                  <strong>SD (Severidad):</strong> {claim.aiagSeverityDescription}
                </div>
                <div>
                  <strong>LD (Lado):</strong> {claim.aiagLocationSideDescription}
                </div>
                <div>
                  <strong>Valuación Reparación:</strong>{' '}
                  <span className="text-[var(--vtx-semanticOkText)] font-bold">
                    ${claim.repairCostMxn.toLocaleString('es-MX')} MXN
                  </span>
                </div>
              </div>

              <p className="text-[11px] text-[var(--vtx-textMuted)] mt-2 p-2 bg-[var(--vtx-bgSurface)] rounded border border-[var(--vtx-borderDefault)]">
                "{claim.observations}"
              </p>
            </div>

            <div className="mt-4 pt-3 border-t border-[var(--vtx-borderStrong)] flex items-center justify-between text-xs">
              <span className="text-[var(--vtx-textMuted)] text-[10px]">
                {claim.qualityApproved ? '✓ Validado por Calidad' : '⏳ Pendiente Dictamen'}
              </span>
              <div className="flex items-center gap-2">
                {!claim.qualityApproved && (
                  <VortexButton
                    size="xs"
                    onClick={() => handleApproveQuality(claim.id, true)}
                  >
                    Aprobar Calidad
                  </VortexButton>
                )}
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
