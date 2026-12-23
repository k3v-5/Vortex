import React from 'react';
import type {
  CreateInspectionRequest,
  PhysicalMechanicalInspectionDto,
} from './types';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';

interface NewInspectionModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateInspectionRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateInspectionRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const NewInspectionModal: React.FC<NewInspectionModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Nueva Inspección Físico-Mecánica (SCT)</>}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Unidad Económico"
            required
            value={form.economicNumber}
            onChange={(val) => setForm({ ...form, economicNumber: val })}
          />
          <VortexInput
            label={t('Nombre Operador')}
            required
            value={form.operatorName}
            onChange={(val) => setForm({ ...form, operatorName: val })}
          />
          <VortexInput
            label="Inspector Técnico"
            required
            value={form.inspectorName}
            onChange={(val) => setForm({ ...form, inspectorName: val })}
          />
          <VortexInput
            label={t('Odómetro (km)')}
            type="number"
            required
            value={String(form.odometerKm)}
            onChange={(val) => setForm({ ...form, odometerKm: Number(val) })}
          />
          <VortexSelect
            label="Tipo de Inspección"
            value={form.inspectionType}
            onChange={(val) => setForm({ ...form, inspectionType: val })}
            options={[
              { value: 'PRE_VIAJE_PATIO', label: 'Previa al Viaje en Patio' },
              { value: 'PERIODICA_SEMESTRAL', label: 'Periódica Semestral' },
              { value: 'DICTAMEN_UVA', label: 'Dictamen UVA (Verificación Acreditada)' },
              { value: 'INSPECCION_CARRETERA_SICT', label: 'Inspección en Carretera SICT' },
            ]}
          />
          <VortexInput
            label="Holograma UVA (Opcional)"
            value={form.uvaHologramNumber || ''}
            onChange={(val) => setForm({ ...form, uvaHologramNumber: val })}
            placeholder="HOL-NOM068-..."
          />
        </div>

        <div className="space-y-3">
          <label className="block text-xs font-bold text-[var(--vtx-textPrimary)] uppercase">Checklist de Sistemas de Seguridad:</label>
          {form.items.map((item, idx) => (
            <div key={idx} className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border flex items-center justify-between text-xs">
              <div>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{item.systemCategory}:</span> {item.itemConcept}
              </div>
              <div className="flex gap-2">
                <VortexButton
                  type="button"
                  size="xs"
                  variant={item.conditionStatus === 'OK' ? 'success' : 'secondary'}
                  onClick={() => {
                    const newItems = [...form.items];
                    newItems[idx].conditionStatus = 'OK';
                    setForm({ ...form, items: newItems });
                  }}
                >
                  OK
                </VortexButton>
                <VortexButton
                  type="button"
                  size="xs"
                  variant={item.conditionStatus === 'NG_MENOR' ? 'cryo' : 'secondary'}
                  onClick={() => {
                    const newItems = [...form.items];
                    newItems[idx].conditionStatus = 'NG_MENOR';
                    newItems[idx].defectDescription = 'Defecto menor programado para taller';
                    setForm({ ...form, items: newItems });
                  }}
                >
                  NG Menor
                </VortexButton>
                <VortexButton
                  type="button"
                  size="xs"
                  variant={item.conditionStatus === 'NG_CRITICO' ? 'danger' : 'secondary'}
                  onClick={() => {
                    const newItems = [...form.items];
                    newItems[idx].conditionStatus = 'NG_CRITICO';
                    newItems[idx].defectDescription = 'Falla crítica detectada en sistema';
                    setForm({ ...form, items: newItems });
                  }}
                >
                  Crítico OOS
                </VortexButton>
              </div>
            </div>
          ))}
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t">
          <VortexButton
            type="button"
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
          >
            
            {t('Guardar Dictamen')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface DetailInspectionModalProps {
  isOpen: boolean;
  onClose: () => void;
  inspection: PhysicalMechanicalInspectionDto | null;
}

export const DetailInspectionModal: React.FC<DetailInspectionModalProps> = ({
  isOpen,
  onClose,
  inspection,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !inspection) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Detalle de Inspección: {inspection.inspectionFolio}</>}
      subtitle={<>{t('Unidad')} {inspection.economicNumber} &bull; Inspector {inspection.inspectorName}</>}
      maxWidthClass="max-w-2xl"
    >
      <div className="space-y-3">
        <h4 className="font-semibold text-sm text-[var(--vtx-textSecondary)]">Puntos de Inspección Revisados:</h4>
        <div className="space-y-2">
          {inspection.items.map((item, idx) => (
            <div key={idx} className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] flex items-start justify-between">
              <div>
                <span className="text-xs font-semibold text-[var(--vtx-semanticCryoText)] uppercase">{item.systemCategory}</span>
                <p className="text-sm font-medium text-[var(--vtx-textPrimary)]">{item.itemConcept}</p>
                {item.defectDescription && (
                  <p className="text-xs text-[var(--vtx-semanticCritText)] mt-1">Defecto: {item.defectDescription}</p>
                )}
                {item.correctiveAction && (
                  <p className="text-xs text-[var(--vtx-semanticWarnText)]">Acción: {item.correctiveAction}</p>
                )}
              </div>
              <div>
                {item.conditionStatus === 'OK' && (
                  <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">OK</span>
                )}
                {item.conditionStatus === 'NG_MENOR' && (
                  <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">Defecto Menor</span>
                )}
                {item.conditionStatus === 'NG_CRITICO' && (
                  <span className="px-2 py-0.5 text-xs font-bold rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">Crítico OOS</span>
                )}
              </div>
            </div>
          ))}
        </div>
      </div>

      <div className="flex justify-end pt-3 border-t">
        <VortexButton
          variant="secondary"
          onClick={onClose}
        >
          
          {t('Cerrar')}
        </VortexButton>
      </div>
    </VortexModal>
  );
};
