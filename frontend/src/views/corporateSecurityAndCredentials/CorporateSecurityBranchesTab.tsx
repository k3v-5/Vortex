import React from 'react';
import { VortexButton } from '../../components/vortex';
import { CorporateBranchBaseLocationDto } from '../../types/modular-engine';
import { PlusCircle } from 'lucide-react';

export interface CorporateSecurityBranchesTabProps {
  branches: CorporateBranchBaseLocationDto[];
  setShowBranchModal: (show: boolean) => void;
}

export const CorporateSecurityBranchesTab: React.FC<CorporateSecurityBranchesTabProps> = ({
  branches,
  setShowBranchModal,
}) => {
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
            Bases Operativas, Terminales y Sucursales de la Flota
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Centros operativos de despacho, patios de maniobras y terminales fronterizas.
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={PlusCircle}
          onClick={() => setShowBranchModal(true)}
        >
          Nueva Base Operativa
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {branches.map((b) => (
          <div
            key={b.id}
            className="rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] p-4 shadow-sm"
          >
            <div className="flex items-center justify-between">
              <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCryoText)]">
                {b.baseCode}
              </span>
              <span className="rounded bg-[var(--vtx-bgElevated)] px-2 py-0.5 text-xs font-medium text-[var(--vtx-textSecondary)]">
                Zona {b.operationalZone}
              </span>
            </div>

            <h4 className="mt-2 text-base font-bold text-[var(--vtx-textPrimary)]">
              {b.baseName}
            </h4>

            <p className="mt-1 text-xs text-[var(--vtx-textMuted)]">
              {b.streetAddress}, {b.city}, {b.state} C.P. {b.postalCode}
            </p>

            <div className="mt-4 border-t border-[var(--vtx-borderDefault)] pt-3 text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
              <p>
                Coordinador: <strong className="text-[var(--vtx-textPrimary)]">{b.coordinatorName}</strong>
              </p>
              <p>
                Teléfono: <strong>{b.contactPhone}</strong>
              </p>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
