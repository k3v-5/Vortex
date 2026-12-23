import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { useYardTireState } from './useYardTireState';

type YardTireState = ReturnType<typeof useYardTireState>;

interface YardTireInventoryModalsProps {
  state: YardTireState;
  handleCreateTire: (e: React.FormEvent) => Promise<void>;
}

export const YardTireInventoryModals: React.FC<YardTireInventoryModalsProps> = ({
  state,
  handleCreateTire,
}) => {
  const { t } = useVortexI18n();
  const {
    showCreateTireModal,
    setShowCreateTireModal,
    tireForm,
    setTireForm,
    ids,
  } = state;

  return (
    <>
      {showCreateTireModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTireModal(false)}
          title={
            <>
              <Plus className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              Alta de Neumático en Patio
            </>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateTire} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalTireCodeId}
                label="Código Llanta"
                required
                value={tireForm.tireCode}
                onChange={(val) => setTireForm({ ...tireForm, tireCode: val })}
              />
              <VortexInput
                id={ids.modalTireDotId}
                label="Serie DOT"
                required
                value={tireForm.dotSerialNumber}
                onChange={(val) => setTireForm({ ...tireForm, dotSerialNumber: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalTireBrandId}
                label={t('Marca')}
                required
                value={tireForm.brand}
                onChange={(val) => setTireForm({ ...tireForm, brand: val })}
              />
              <VortexInput
                id={ids.modalTireModelId}
                label={t('Modelo')}
                required
                value={tireForm.model}
                onChange={(val) => setTireForm({ ...tireForm, model: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={ids.modalTireSizeId}
                label="Medida"
                value={tireForm.sizeSpecification}
                onChange={(val) => setTireForm({ ...tireForm, sizeSpecification: val })}
                options={[
                  { value: '295/75R22.5', label: '295/75R22.5 (Estándar)' },
                  { value: '11R22.5', label: '11R22.5' },
                  { value: '11R24.5', label: '11R24.5' },
                  { value: '315/80R22.5', label: '315/80R22.5' },
                ]}
              />
              <VortexSelect
                id={ids.modalTireConditionId}
                label="Condición"
                value={tireForm.tireCondition}
                onChange={(val) => setTireForm({ ...tireForm, tireCondition: val })}
                options={[
                  { value: 'NUEVA', label: 'NUEVA (De Fábrica)' },
                  { value: 'RENOVADA_R1', label: 'RENOVADA_R1' },
                  { value: 'RENOVADA_R2', label: 'RENOVADA_R2' },
                  { value: 'CASCO_USADO', label: 'CASCO_USADO' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalTireYardId}
                label="Patio"
                required
                value={tireForm.yardLocationCode}
                onChange={(val) => setTireForm({ ...tireForm, yardLocationCode: val })}
              />
              <VortexInput
                id={ids.modalTireRackId}
                label="Rack / Ubicación"
                required
                value={tireForm.currentRackPosition}
                onChange={(val) => setTireForm({ ...tireForm, currentRackPosition: val })}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                id={ids.modalTireTreadId}
                label="Milimetraje (mm)"
                type="number"
                step="0.1"
                required
                value={tireForm.treadDepthMm}
                onChange={(val) => setTireForm({ ...tireForm, treadDepthMm: Number(val) })}
              />
              <VortexInput
                id={ids.modalTirePressureId}
                label="Presión (PSI)"
                type="number"
                required
                value={tireForm.pressurePsi}
                onChange={(val) => setTireForm({ ...tireForm, pressurePsi: Number(val) })}
              />
              <VortexInput
                id={ids.modalTireCostId}
                label="Costo ($ MXN)"
                type="number"
                required
                value={tireForm.purchaseCost}
                onChange={(val) => setTireForm({ ...tireForm, purchaseCost: Number(val) })}
              />
            </div>

            <VortexInput
              id={ids.modalTireSensorId}
              label="Sensor TPMS (Opcional)"
              placeholder="TPMS-SN-XXXX"
              value={tireForm.attachedTpmsSensorCode || ''}
              onChange={(val) => setTireForm({ ...tireForm, attachedTpmsSensorCode: val })}
            />

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateTireModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Neumático
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
