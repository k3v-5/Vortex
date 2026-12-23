import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  TireTechnicalSpecificationDto,
  MountTireRequestDto,
  DismountTireRequestDto,
} from '../../types/modular-engine';
import { ArrowUpRight, ArrowDownRight } from 'lucide-react';

interface TireLifecycleMountModalsProps {
  showMountModal: boolean;
  setShowMountModal: (show: boolean) => void;
  showDismountModal: boolean;
  setShowDismountModal: (show: boolean) => void;
  mountForm: MountTireRequestDto;
  setMountForm: React.Dispatch<React.SetStateAction<MountTireRequestDto>>;
  dismountForm: DismountTireRequestDto;
  setDismountForm: React.Dispatch<React.SetStateAction<DismountTireRequestDto>>;
  selectedTire: TireTechnicalSpecificationDto | null;
  loading: boolean;
  onMountTire: (e: React.FormEvent) => Promise<void>;
  onDismountTire: (e: React.FormEvent) => Promise<void>;
}

export const TireLifecycleMountModals: React.FC<TireLifecycleMountModalsProps> = ({
  showMountModal,
  setShowMountModal,
  showDismountModal,
  setShowDismountModal,
  mountForm,
  setMountForm,
  dismountForm,
  setDismountForm,
  selectedTire,
  loading,
  onMountTire,
  onDismountTire,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showMountModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowMountModal(false)}
          title={
            <div className="flex items-center gap-2">
              <ArrowUpRight className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Montaje de Neumático en Eje Vehicular</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onMountTire} className="space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] rounded-xl space-y-1">
              <p>
                <strong>{t('Neumático:')}</strong> <span className="font-mono text-[var(--vtx-semanticCryoText)] font-bold">{mountForm.tireCode}</span>
                {selectedTire && (
                  <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] font-medium ml-2">
                    ({selectedTire.brand} {selectedTire.model} — {selectedTire.size})
                  </span>
                )}
              </p>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Placas de la Unidad *</label>
                <VortexInput
                  required
                  value={mountForm.unitPlate}
                  onChange={(val) => setMountForm({ ...mountForm, unitPlate: val })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Código de Posición *</label>
                <VortexSelect
                  value={mountForm.positionCode}
                  onChange={(val) => setMountForm({ ...mountForm, positionCode: String(val) })}
                  options={[
                    { value: 'POS-01-DIR-IZQ', label: 'POS-01-DIR-IZQ (Dirección Izq)' },
                    { value: 'POS-02-DIR-DER', label: 'POS-02-DIR-DER (Dirección Der)' },
                    { value: 'POS-03-TRA-EXT-IZQ', label: 'POS-03-TRA-EXT-IZQ (Tracción Ext Izq)' },
                    { value: 'POS-04-TRA-INT-IZQ', label: 'POS-04-TRA-INT-IZQ (Tracción Int Izq)' },
                    { value: 'POS-05-TRA-INT-DER', label: 'POS-05-TRA-INT-DER (Tracción Int Der)' },
                    { value: 'POS-06-TRA-EXT-DER', label: 'POS-06-TRA-EXT-DER (Tracción Ext Der)' },
                    { value: 'POS-07-REM-EXT-IZQ', label: 'POS-07-REM-EXT-IZQ (Remolque Ext Izq)' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block font-semibold mb-1">Odómetro Montaje</label>
                <VortexInput
                  type="number"
                  required
                  value={mountForm.mountingOdometer}
                  onChange={(val) => setMountForm({ ...mountForm, mountingOdometer: Number(val) })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Milímetros Medidos</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={mountForm.mountingTreadDepthMm}
                  onChange={(val) => setMountForm({ ...mountForm, mountingTreadDepthMm: Number(val) })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Presión PSI</label>
                <VortexInput
                  type="number"
                  step="0.5"
                  required
                  value={mountForm.currentPressurePsi}
                  onChange={(val) => setMountForm({ ...mountForm, currentPressurePsi: Number(val) })}
                />
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] rounded-xl space-y-2">
              <VortexCheckbox
                checked={mountForm.isCtpatCleared}
                onChange={(checked) => setMountForm({ ...mountForm, isCtpatCleared: checked })}
                label="Inspección de Cavidad Ceja/Rin Seguridad Aprobada (Libre de Contrabando)"
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowMountModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                {loading ? 'Validando...' : 'Confirmar Enllantamiento'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDismountModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDismountModal(false)}
          title={
            <div className="flex items-center gap-2">
              <ArrowDownRight className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              <span>Desmonte y Cierre de Ciclo de Neumático</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onDismountTire} className="space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] rounded-xl space-y-1">
              <p><strong>{t('Neumático:')}</strong> <span className="font-mono text-[var(--vtx-semanticCryoText)]">{dismountForm.tireCode}</span></p>
              <p>El desmonte recalculará automáticamente los kilómetros del ciclo y el CPK acumulado.</p>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Odómetro al Desmontar *</label>
                <VortexInput
                  type="number"
                  required
                  value={dismountForm.dismountOdometer}
                  onChange={(val) => setDismountForm({ ...dismountForm, dismountOdometer: Number(val) })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Milímetros Remanentes *</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={dismountForm.currentTreadDepthMm}
                  onChange={(val) => setDismountForm({ ...dismountForm, currentTreadDepthMm: Number(val) })}
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold mb-1">Motivo del Desmonte *</label>
              <VortexInput
                required
                value={dismountForm.reason}
                onChange={(val) => setDismountForm({ ...dismountForm, reason: val })}
              />
            </div>

            <div>
              <label className="block font-semibold mb-1">Destino Post-Desmonte</label>
              <VortexSelect
                value={dismountForm.destinationStatus}
                onChange={(val) => setDismountForm({ ...dismountForm, destinationStatus: String(val) })}
                options={[
                  { value: 'ENVIADA_A_RENOVADO', label: 'Enviada a Planta de Renovado' },
                  { value: 'EN_INVENTARIO_PARA_ROTACION', label: 'En Inventario para Rotación' },
                  { value: 'REPARACION_EN_TALLER', label: 'Reparación en Taller Interno' },
                  { value: 'SCRAP_DESECHO', label: 'Baja Definitiva (Scrap / Desecho)' },
                ]}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDismountModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                {loading ? 'Calculando CPK...' : 'Desmontar y Recalcular'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
