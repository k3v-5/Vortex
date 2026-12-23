import React from 'react';
import type { VehicleEnvironmentalVerificationDto } from '../../types/modular-engine';

interface HologramsTabProps {
  verifications: VehicleEnvironmentalVerificationDto[];
}

export const HologramsTab: React.FC<HologramsTabProps> = ({ verifications }) => (
  <div className="space-y-4">
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
      <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-semanticCryoBorder)] p-5 rounded-2xl">
        <div className="flex items-center justify-between mb-3">
          <span className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-semanticCryoText)]">Holograma 00</span>
          <span className="px-2 py-0.5 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded text-xs">Exento 2-4 años</span>
        </div>
        <h3 className="text-xl font-bold text-[var(--vtx-textPrimary)] mb-1">Doble Cero (00)</h3>
        <p className="text-xs text-[var(--vtx-textMuted)]">
          Unidades Euro VI o EPA 2010 de última generación. Circulan todos los días en contingencia ambiental CAMe.
        </p>
        <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] text-sm font-semibold text-[var(--vtx-semanticCryoText)]">
          {verifications.filter((v) => v.hologramType === 'DobleCero_00').length} unidades con calcomanía
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-semanticOkBorder)] p-5 rounded-2xl">
        <div className="flex items-center justify-between mb-3">
          <span className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-semanticOkText)]">Holograma 0</span>
          <span className="px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded text-xs">Semestral</span>
        </div>
        <h3 className="text-xl font-bold text-[var(--vtx-textPrimary)] mb-1">Cero (0)</h3>
        <p className="text-xs text-[var(--vtx-textMuted)]">
          Unidades con sistema de control de emisiones SCR/DPF y opacidad k ≤ 0.80 m⁻¹. Circulación libre de restricciones.
        </p>
        <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] text-sm font-semibold text-[var(--vtx-semanticOkText)]">
          {verifications.filter((v) => v.hologramType === 'Cero_0').length} unidades con calcomanía
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-semanticWarnBorder)] p-5 rounded-2xl">
        <div className="flex items-center justify-between mb-3">
          <span className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-semanticWarnText)]">Holograma 1</span>
          <span className="px-2 py-0.5 bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] rounded text-xs">1 día + 2 sábados</span>
        </div>
        <h3 className="text-xl font-bold text-[var(--vtx-textPrimary)] mb-1">Uno (1)</h3>
        <p className="text-xs text-[var(--vtx-textMuted)]">
          Vehículos con catalizador estándar y opacidad k ≤ 1.50 m⁻¹. Sujetos al programa Hoy No Circula metropolitano.
        </p>
        <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] text-sm font-semibold text-[var(--vtx-semanticWarnText)]">
          {verifications.filter((v) => v.hologramType === 'Uno_1').length} unidades con calcomanía
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] p-5 rounded-2xl">
        <div className="flex items-center justify-between mb-3">
          <span className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-textMuted)]">Holograma 2</span>
          <span className="px-2 py-0.5 bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] rounded text-xs">Restricción amplia</span>
        </div>
        <h3 className="text-xl font-bold text-[var(--vtx-textPrimary)] mb-1">Dos (2)</h3>
        <p className="text-xs text-[var(--vtx-textMuted)]">
          Flota más antigua o de transición. No circulan un día hábil y ningún sábado del mes en el Valle de México.
        </p>
        <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] text-sm font-semibold text-[var(--vtx-textSecondary)]">
          {verifications.filter((v) => v.hologramType === 'Dos_2').length} unidades con calcomanía
        </div>
      </div>
    </div>
  </div>
);
