import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  TireModelDesignDto,
  CreateTireSpecificationDto,
} from '../../types/modular-engine';
import { Disc } from 'lucide-react';

interface TireLifecycleSpecModalProps {
  showSpecModal: boolean;
  setShowSpecModal: (show: boolean) => void;
  specForm: CreateTireSpecificationDto;
  setSpecForm: React.Dispatch<React.SetStateAction<CreateTireSpecificationDto>>;
  modelDesigns: TireModelDesignDto[];
  loading: boolean;
  onSaveSpec: (e: React.FormEvent) => Promise<void>;
}

export const TireLifecycleSpecModal: React.FC<TireLifecycleSpecModalProps> = ({
  showSpecModal,
  setShowSpecModal,
  specForm,
  setSpecForm,
  modelDesigns,
  loading,
  onSaveSpec,
}) => {
  const { t } = useVortexI18n();
  if (!showSpecModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowSpecModal(false)}
      title={
        <div className="flex items-center gap-2">
          <Disc className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          <span>Registrar Ficha Técnica de Neumático</span>
        </div>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSaveSpec} className="space-y-4 text-xs">
        {modelDesigns.length > 0 && (
          <div>
            <label className="block font-semibold mb-1">Catálogo Maestro de Modelos / Diseños</label>
            <VortexSelect
              value={specForm.modelDesignId}
              onChange={(val) => {
                const id = Number(val);
                const m = modelDesigns.find((item) => item.id === id);
                if (m) {
                  setSpecForm({
                    ...specForm,
                    modelDesignId: m.id,
                    brand: m.brandName,
                    model: m.modelName,
                    size: m.sizeSpecification,
                    initialTreadDepthMm: m.originalTreadDepthMm,
                  });
                } else {
                  setSpecForm({ ...specForm, modelDesignId: id });
                }
              }}
              options={modelDesigns.map((m) => ({
                value: m.id,
                label: `${m.brandName} - ${m.modelName} (${m.sizeSpecification}) — ${m.operatingApplication}`,
              }))}
            />
          </div>
        )}

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block font-semibold mb-1">Código Identificador Llanta *</label>
            <VortexInput
              required
              placeholder="Ej. LL-MIC-9021"
              value={specForm.tireCode}
              onChange={(val) => setSpecForm({ ...specForm, tireCode: val })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1">Número de Serie Matriz *</label>
            <VortexInput
              required
              placeholder="Ej. SERIE-881923"
              value={specForm.serialNumber}
              onChange={(val) => setSpecForm({ ...specForm, serialNumber: val })}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block font-semibold mb-1">Código DOT Oficial *</label>
            <VortexInput
              required
              value={specForm.dotCode}
              onChange={(val) => setSpecForm({ ...specForm, dotCode: val })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1">{t('Marca *')}</label>
            <VortexInput
              required
              value={specForm.brand}
              onChange={(val) => setSpecForm({ ...specForm, brand: val })}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block font-semibold mb-1">Modelo *</label>
            <VortexInput
              required
              value={specForm.model}
              onChange={(val) => setSpecForm({ ...specForm, model: val })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1">Medida Canónica *</label>
            <VortexInput
              required
              value={specForm.size}
              onChange={(val) => setSpecForm({ ...specForm, size: val })}
            />
          </div>
        </div>

        <div className="grid grid-cols-3 gap-3">
          <div>
            <label className="block font-semibold mb-1">Costo Compra MXN</label>
            <VortexInput
              type="number"
              step="0.01"
              required
              value={specForm.purchaseCost}
              onChange={(val) => setSpecForm({ ...specForm, purchaseCost: Number(val) })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1">Milímetros Iniciales</label>
            <VortexInput
              type="number"
              step="0.1"
              required
              value={specForm.initialTreadDepthMm}
              onChange={(val) => setSpecForm({ ...specForm, initialTreadDepthMm: Number(val) })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1">Condición</label>
            <VortexSelect
              value={specForm.conditionStatus}
              onChange={(val) => setSpecForm({ ...specForm, conditionStatus: String(val) })}
              options={[
                { value: 'ORIGINAL_NUEVA', label: 'Original Nueva' },
                { value: 'EN_OPERACION_NORMAL', label: 'En Operación' },
                { value: 'RENOVADA_R1', label: 'Renovada R1' },
                { value: 'RENOVADA_R2', label: 'Renovada R2' },
              ]}
            />
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
          <VortexButton
            variant="secondary"
            onClick={() => setShowSpecModal(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
            loading={loading} disabled={loading}
          >
            {loading ? 'Guardando...' : 'Crear Ficha'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
