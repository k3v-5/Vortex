import { Activity, Disc } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  TireAssetDto,
  InspectTireRequest,
  RetreadTireRequest,
} from '../../types/modular-engine';

export interface FixedAssetTireInspectAndRetreadModalsProps {
  isInspectModalOpen: boolean;
  onCloseInspectModal: () => void;
  selectedTireForInspection: TireAssetDto | null;
  inspectionData: InspectTireRequest;
  setInspectionData: (req: InspectTireRequest) => void;
  onInspectTire: (e: React.FormEvent) => void;

  isRetreadModalOpen: boolean;
  onCloseRetreadModal: () => void;
  selectedTireForRetread: TireAssetDto | null;
  retreadData: RetreadTireRequest;
  setRetreadData: (req: RetreadTireRequest) => void;
  onRetreadTire: (e: React.FormEvent) => void;

  loading: boolean;
}

export function FixedAssetTireInspectAndRetreadModals({
  isInspectModalOpen,
  onCloseInspectModal,
  selectedTireForInspection,
  inspectionData,
  setInspectionData,
  onInspectTire,
  isRetreadModalOpen,
  onCloseRetreadModal,
  selectedTireForRetread,
  retreadData,
  setRetreadData,
  onRetreadTire,
  loading,
}: FixedAssetTireInspectAndRetreadModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {isInspectModalOpen && selectedTireForInspection && (
        <VortexModal
          isOpen={true}
          onClose={onCloseInspectModal}
          title={
            <div className="flex items-center gap-2">
              <Activity className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Inspección de Desgaste Milimétrico</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onInspectTire} className="p-5 space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg">
              <div className="font-bold text-[var(--vtx-textPrimary)]">
                {selectedTireForInspection.tireCode} - {selectedTireForInspection.brand}{' '}
                {selectedTireForInspection.model}
              </div>
              <div className="text-[var(--vtx-textMuted)]">
                
                {t('Unidad:')} {selectedTireForInspection.currentUnitNumber || 'En Almacén'} |{' '}
                {selectedTireForInspection.axlePosition}
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Profundidad Medida (mm)"
                type="number"
                step="0.1"
                required
                value={inspectionData.measuredTreadDepthMm}
                onChange={(val) =>
                  setInspectionData({
                    ...inspectionData,
                    measuredTreadDepthMm: parseFloat(val) || 0,
                  })
                }
              />

              <VortexInput
                label="Presión Medida (PSI)"
                type="number"
                step="0.1"
                required
                value={inspectionData.measuredPressurePsi}
                onChange={(val) =>
                  setInspectionData({
                    ...inspectionData,
                    measuredPressurePsi: parseFloat(val) || 0,
                  })
                }
              />
            </div>

            <VortexSelect
              label="Patrón de Desgaste"
              value={inspectionData.wearPattern}
              onChange={(val) => setInspectionData({ ...inspectionData, wearPattern: val })}
              options={[
                { value: 'UNIFORME', label: 'Uniforme regular' },
                { value: 'DESGASTE_IRREGULAR', label: 'Desgaste Irregular' },
                { value: 'DESGASTE_HOMBROS', label: 'Desgaste en Hombros (Baja presión)' },
                { value: 'DESGASTE_CENTRAL', label: 'Desgaste Central (Sobrepresión)' },
              ]}
            />

            <VortexInput
              label="Inspector a Cargo"
              required
              value={inspectionData.inspectorName}
              onChange={(val) => setInspectionData({ ...inspectionData, inspectorName: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={onCloseInspectModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
                Guardar Inspección
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isRetreadModalOpen && selectedTireForRetread && (
        <VortexModal
          isOpen={true}
          onClose={onCloseRetreadModal}
          title={
            <div className="flex items-center gap-2">
              <Disc className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
              <span>Renovado / Vulcanizado de Casco</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onRetreadTire} className="p-5 space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-semanticCritBg)] rounded-lg text-[var(--vtx-semanticCritText)]">
              <div className="font-bold">
                {selectedTireForRetread.tireCode} - Ciclo de Renovado #
                {selectedTireForRetread.retreadCount + 1}
              </div>
              <div>
                Límite permitido para la empresa: {selectedTireForRetread.maxAllowedRetreads} ciclos
              </div>
            </div>

            <VortexInput
              label="Proveedor de Renovado"
              required
              value={retreadData.retreadProviderName}
              onChange={(val) => setRetreadData({ ...retreadData, retreadProviderName: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Banda de Rodadura"
                required
                value={retreadData.treadBandModel}
                onChange={(val) => setRetreadData({ ...retreadData, treadBandModel: val })}
              />

              <VortexInput
                label="Profundidad Nueva (mm)"
                type="number"
                step="0.1"
                required
                value={retreadData.initialTreadDepthMm}
                onChange={(val) =>
                  setRetreadData({
                    ...retreadData,
                    initialTreadDepthMm: parseFloat(val) || 0,
                  })
                }
              />
            </div>

            <VortexInput
              label="Costo de Renovado ($)"
              type="number"
              step="0.01"
              required
              value={retreadData.retreadCost}
              onChange={(val) =>
                setRetreadData({ ...retreadData, retreadCost: parseFloat(val) || 0 })
              }
            />

            <VortexCheckbox
              checked={retreadData.cascoInspectionPassed}
              onChange={(checked) =>
                setRetreadData({ ...retreadData, cascoInspectionPassed: checked })
              }
              label="El casco aprobó inspección estructural no destructiva (NDT)"
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={onCloseRetreadModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
                Registrar Renovado
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
}
