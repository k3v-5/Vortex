import React from 'react';
import { ArrowRightLeft } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { TireManagementState } from './useTireManagementState';

export interface TireManagementMountModalProps {
  state: TireManagementState;
  onSubmit: (e: React.FormEvent) => void;
}

export const TireManagementMountModal = ({
  state,
  onSubmit,
}: TireManagementMountModalProps) => {
  const { t } = useVortexI18n();
  const {
    showDismountModal,
    setShowDismountModal,
    selectedTire,
    setSelectedTire,
    dismountForm,
    setDismountForm,
  } = state;

  if (!showDismountModal || !selectedTire) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => {
        setShowDismountModal(false);
        setSelectedTire(null);
      }}
      title={
        <span className="flex items-center gap-2">
          <ArrowRightLeft className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
          Desmontar / Rotar Neumático {selectedTire.tireCode}
        </span>
      }
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="bg-[var(--vtx-semanticWarnBg)] p-3 rounded-lg border border-[var(--vtx-semanticWarnBorder)] text-xs text-[var(--vtx-semanticWarnText)]">
          Actualmente montada en <strong>{selectedTire.currentUnitEconomicNumber}</strong> posición{' '}
          <strong>{selectedTire.currentPositionCode}</strong>. El odómetro de montaje fue{' '}
          <strong>{selectedTire.mountOdometerKm?.toLocaleString()} km</strong>.
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Odómetro Actual al Desmontar (Km)</label>
          <VortexInput
            type="number"
            value={dismountForm.dismountOdometerKm}
            onChange={(val) => setDismountForm({ ...dismountForm, dismountOdometerKm: parseInt(val) })}
            required
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Profundidad Remanente Medida (mm)</label>
          <VortexInput
            type="number"
            step="0.1"
            value={dismountForm.dismountTreadDepthMm}
            onChange={(val) => setDismountForm({ ...dismountForm, dismountTreadDepthMm: parseFloat(val) })}
            required
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Motivo / Destino de Desmontaje</label>
          <VortexSelect
            value={dismountForm.dismountReason}
            onChange={(val) => setDismountForm({ ...dismountForm, dismountReason: val })}
            options={[
              { value: '', label: '-- Seleccione Motivo --' },
              { value: 'ROTACION_PROGRAMADA', label: 'Rotación Preventiva (Vuelve a Stock)' },
              { value: 'ENVIO_RENOVADO', label: 'Envío a Planta de Renovado' },
              { value: 'FIN_VIDA_UTIL', label: 'Fin de Vida Útil / Baja Definitiva' },
              { value: 'DAÑO_ESTRUCTURAL', label: 'Daño Estructural / Ponchadura Severa' },
              { value: 'DESGASTE_IRREGULAR', label: 'Desgaste Irregular (Alineación / Balanceo)' },
            ]}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Técnico que Desmonta</label>
          <VortexInput
            value={dismountForm.dismountedByTechnician}
            onChange={(val) => setDismountForm({ ...dismountForm, dismountedByTechnician: val })}
            required
          />
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t">
          <VortexButton
            variant="ghost"
            type="button"
            onClick={() => {
              setShowDismountModal(false);
              setSelectedTire(null);
            }}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Confirmar Desmontaje
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
