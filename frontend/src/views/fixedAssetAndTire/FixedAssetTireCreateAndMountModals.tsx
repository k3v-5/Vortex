import { Disc, Wrench } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  TireAssetDto,
  CreateTireAssetRequest,
  MountTireRequest,
} from '../../types/modular-engine';

export interface FixedAssetTireCreateAndMountModalsProps {
  isCreateTireModalOpen: boolean;
  onCloseCreateTireModal: () => void;
  newTire: CreateTireAssetRequest;
  setNewTire: (req: CreateTireAssetRequest) => void;
  onCreateTire: (e: React.FormEvent) => void;

  isMountModalOpen: boolean;
  onCloseMountModal: () => void;
  selectedTireForMount: TireAssetDto | null;
  mountData: MountTireRequest;
  setMountData: (req: MountTireRequest) => void;
  onMountTire: (e: React.FormEvent) => void;

  loading: boolean;
}

export function FixedAssetTireCreateAndMountModals({
  isCreateTireModalOpen,
  onCloseCreateTireModal,
  newTire,
  setNewTire,
  onCreateTire,
  isMountModalOpen,
  onCloseMountModal,
  selectedTireForMount,
  mountData,
  setMountData,
  onMountTire,
  loading,
}: FixedAssetTireCreateAndMountModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {isCreateTireModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCreateTireModal}
          title={
            <div className="flex items-center gap-2">
              <Disc className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Alta de Neumático en Inventario</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onCreateTire} className="p-5 space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Interno"
                required
                value={newTire.tireCode}
                onChange={(val) => setNewTire({ ...newTire, tireCode: val })}
                placeholder="LL-2026-0041"
              />

              <VortexInput
                label="Serie DOT"
                required
                value={newTire.serialNumber}
                onChange={(val) => setNewTire({ ...newTire, serialNumber: val })}
                placeholder="DOT-MICH-4823"
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('Marca')}
                required
                value={newTire.brand}
                onChange={(val) => setNewTire({ ...newTire, brand: val })}
              />

              <VortexInput
                label={t('Modelo')}
                required
                value={newTire.model}
                onChange={(val) => setNewTire({ ...newTire, model: val })}
              />

              <VortexInput
                label="Medida"
                required
                value={newTire.size}
                onChange={(val) => setNewTire({ ...newTire, size: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Profundidad Original (mm)"
                type="number"
                step="0.1"
                required
                value={newTire.originalTreadDepthMm}
                onChange={(val) =>
                  setNewTire({ ...newTire, originalTreadDepthMm: parseFloat(val) || 0 })
                }
              />

              <VortexInput
                label="Costo Adquisición ($)"
                type="number"
                step="0.01"
                value={newTire.purchaseCost}
                onChange={(val) =>
                  setNewTire({ ...newTire, purchaseCost: parseFloat(val) || 0 })
                }
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={onCloseCreateTireModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
                Guardar Neumático
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isMountModalOpen && selectedTireForMount && (
        <VortexModal
          isOpen={true}
          onClose={onCloseMountModal}
          title={
            <div className="flex items-center gap-2">
              <Wrench className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Montaje / Rotación en Unidad</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onMountTire} className="p-5 space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg">
              <div className="font-bold text-[var(--vtx-textPrimary)]">
                {selectedTireForMount.tireCode} ({selectedTireForMount.tireType})
              </div>
              <div className="text-[var(--vtx-textMuted)]">
                Renovados: {selectedTireForMount.retreadCount} | Dibujo:{' '}
                {selectedTireForMount.currentTreadDepthMm.toFixed(1)} mm
              </div>
            </div>

            <VortexInput
              label={t('Unidad Económica')}
              required
              value={mountData.unitNumber}
              onChange={(val) => setMountData({ ...mountData, unitNumber: val })}
              placeholder="T-101"
            />

            <VortexSelect
              label="Posición en Eje"
              value={mountData.axlePosition}
              onChange={(val) => {
                const isSteer = val.startsWith('DIRECCIONAL');
                setMountData({
                  ...mountData,
                  axlePosition: val,
                  isSteerAxle: isSteer,
                });
              }}
              options={[
                { value: 'DIRECCIONAL_IZQ', label: 'Direccional Izquierdo (Eje Delantero)' },
                { value: 'DIRECCIONAL_DER', label: 'Direccional Derecho (Eje Delantero)' },
                { value: 'TRACCION_1_IZQ_EXT', label: 'Tracción 1 Izq Exterior' },
                { value: 'TRACCION_1_IZQ_INT', label: 'Tracción 1 Izq Interior' },
                { value: 'TRACCION_1_DER_EXT', label: 'Tracción 1 Der Exterior' },
                { value: 'TRACCION_1_DER_INT', label: 'Tracción 1 Der Interior' },
                { value: 'REMOLQUE_1_IZQ_EXT', label: 'Remolque 1 Izq Exterior' },
                { value: 'REMOLQUE_1_DER_EXT', label: 'Remolque 1 Der Exterior' },
              ]}
            />

            <VortexInput
              label="Odómetro de Instalación (Km)"
              type="number"
              required
              value={mountData.installationOdometerKm}
              onChange={(val) =>
                setMountData({ ...mountData, installationOdometerKm: parseFloat(val) || 0 })
              }
            />

            {mountData.isSteerAxle && selectedTireForMount.retreadCount > 0 && (
              <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] rounded-lg">
                Atención: Se prohíben neumáticos renovados en eje direccional por normativa de seguridad vial.
              </div>
            )}

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={onCloseMountModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
                Confirmar Montaje
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
}
