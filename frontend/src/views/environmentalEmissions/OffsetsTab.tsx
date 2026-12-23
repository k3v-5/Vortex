import React from 'react';
import { Plus } from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import type { EnvironmentalInsuranceAndCarbonOffsetDto } from '../../types/modular-engine';

interface OffsetsTabProps {
  offsets: EnvironmentalInsuranceAndCarbonOffsetDto[];
  onOpenModal: () => void;
}

export const OffsetsTab: React.FC<OffsetsTabProps> = ({ offsets, onOpenModal }) => (
  <div className="space-y-4">
    <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
      <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Pólizas de Seguro Ecológico y Compensación de Bonos de Carbono</h3>
      <VortexButton
        variant="primary"
        onClick={onOpenModal}
        icon={Plus}
      >
        Nueva Póliza / Compensación
      </VortexButton>
    </div>

    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
      {offsets.map((o) => (
        <div key={o.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-6 rounded-2xl space-y-4">
          <div className="flex items-center justify-between">
            <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">{o.policyFolio}</span>
            <span className="px-3 py-1 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-full text-xs font-semibold">
              {o.status}
            </span>
          </div>

          <div>
            <h4 className="text-lg font-bold text-[var(--vtx-textPrimary)]">{o.insuranceCarrierName}</h4>
            <p className="text-xs text-[var(--vtx-textMuted)]">Póliza Oficial: <strong className="text-[var(--vtx-textSecondary)]">{o.policyNumber}</strong></p>
          </div>

          <div className="grid grid-cols-2 gap-3 text-xs bg-[var(--vtx-bgCanvas)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Suma Asegurada Ambiental</span>
              <strong className="text-[var(--vtx-semanticOkText)] text-base font-bold">${o.insuredAmount.toLocaleString()} MXN</strong>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Deducible</span>
              <strong className="text-[var(--vtx-textPrimary)] text-base">${o.deductibleAmount.toLocaleString()} MXN</strong>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Créditos de Carbono</span>
              <strong className="text-[var(--vtx-semanticOkText)] text-base">{o.carbonCreditsPurchasedTons} Ton CO2</strong>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Prima Anual</span>
              <strong className="text-[var(--vtx-textPrimary)] text-base">${o.annualPremiumAmount.toLocaleString()} MXN</strong>
            </div>
          </div>

          {o.carbonOffsetProjectName && (
            <div className="text-xs bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] p-3 rounded-xl text-[var(--vtx-semanticOkText)]">
              <strong>Proyecto de Compensación:</strong> {o.carbonOffsetProjectName}
            </div>
          )}
        </div>
      ))}
    </div>
  </div>
);
