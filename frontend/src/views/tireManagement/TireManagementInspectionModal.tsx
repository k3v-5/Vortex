import React from 'react';
import { FileCheck } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import { TireManagementState } from './useTireManagementState';

export interface TireManagementInspectionModalProps {
  state: TireManagementState;
  onSubmit: (e: React.FormEvent) => void;
}

export const TireManagementInspectionModal = ({
  state,
  onSubmit,
}: TireManagementInspectionModalProps) => {
  const { t: vt } = useVortexI18n();
  const {
    showInspectionModal,
    setShowInspectionModal,
    tires,
    inspectionForm,
    setInspectionForm,
  } = state;

  if (!showInspectionModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowInspectionModal(false)}
      title={
        <span className="flex items-center gap-2">
          <FileCheck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Registrar Inspección Física de Patio
        </span>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Neumático a Inspeccionar</label>
          <VortexSelect
            value={inspectionForm.tireAssetId}
            onChange={(val) => {
              const selectedId = parseInt(val);
              const found = tires.find(t => t.id === selectedId);
              setInspectionForm({
                ...inspectionForm,
                tireAssetId: selectedId,
                unitId: found?.currentUnitId || 0,
                unitEconomicNumber: found?.currentUnitEconomicNumber || '',
                positionCode: found?.currentPositionCode || '',
              });
            }}
            options={[
              { value: 0, label: '-- Seleccione Llanta --' },
              ...tires.map(t => ({
                value: t.id,
                label: `${t.tireCode} (${t.status} - ${t.currentUnitEconomicNumber || 'Patio'})`,
              })),
            ]}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{vt('Inspector')}</label>
            <VortexInput
              value={inspectionForm.inspectorName}
              onChange={(val) => setInspectionForm({ ...inspectionForm, inspectorName: val })}
              placeholder="Juan Inspector"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{vt('Ubicación / Patio')}</label>
            <VortexInput
              value={inspectionForm.inspectionYardLocation}
              onChange={(val) => setInspectionForm({ ...inspectionForm, inspectionYardLocation: val })}
              placeholder="Patio Monterrey"
              required
            />
          </div>
        </div>

        <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
          <div className="text-xs font-bold text-[var(--vtx-textSecondary)] mb-2">Medición de Profundidad Remanente (3 Puntos mm)</div>
          <div className="grid grid-cols-3 gap-2">
            <div>
              <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-0.5">Exterior</label>
              <VortexInput
                type="number"
                step="0.1"
                value={inspectionForm.outerTreadDepthMm}
                onChange={(val) => setInspectionForm({ ...inspectionForm, outerTreadDepthMm: parseFloat(val) })}
                required
              />
            </div>
            <div>
              <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-0.5">Centro</label>
              <VortexInput
                type="number"
                step="0.1"
                value={inspectionForm.centerTreadDepthMm}
                onChange={(val) => setInspectionForm({ ...inspectionForm, centerTreadDepthMm: parseFloat(val) })}
                required
              />
            </div>
            <div>
              <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-0.5">Interior</label>
              <VortexInput
                type="number"
                step="0.1"
                value={inspectionForm.innerTreadDepthMm}
                onChange={(val) => setInspectionForm({ ...inspectionForm, innerTreadDepthMm: parseFloat(val) })}
                required
              />
            </div>
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Presión Medida en Frío (PSI)</label>
            <VortexInput
              type="number"
              step="0.5"
              value={inspectionForm.measuredPressurePsi}
              onChange={(val) => setInspectionForm({ ...inspectionForm, measuredPressurePsi: parseFloat(val) })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Patrón de Desgaste</label>
            <VortexSelect
              value={inspectionForm.wearPattern}
              onChange={(val) => setInspectionForm({ ...inspectionForm, wearPattern: val })}
              options={[
                { value: 'UNIFORME', label: 'Uniforme (Normal)' },
                { value: 'ESCALONADO', label: 'Escalonado (Amortiguadores)' },
                { value: 'HOMBRO_EXTERIOR', label: 'Desgaste Hombro Exterior (Alineación)' },
                { value: 'CENTRO_EXCESIVO', label: 'Desgaste Central (Sobrepresión)' },
                { value: 'AMBOS_HOMBROS', label: 'Ambos Hombros (Baja Presión)' },
              ]}
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Daño Físico Detectado</label>
          <VortexSelect
            value={inspectionForm.detectedDamageType || 'NINGUNO'}
            onChange={(val) => setInspectionForm({ ...inspectionForm, detectedDamageType: val })}
            options={[
              { value: 'NINGUNO', label: 'Ninguno / Condición Aceptable' },
              { value: 'CORTE_BANDA', label: 'Corte Profundo en Banda de Rodadura' },
              { value: 'SEPARACION_CINTURON', label: 'Separación de Cinturón / Bolas' },
              { value: 'CHIPPEO_PIEDRAS', label: 'Chippeo Severo por Piedras / Balasto' },
              { value: 'GOLPE_CEJA', label: 'Golpe o Fisura en Ceja / Rin' },
            ]}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{vt('Observaciones')}</label>
          <VortexTextarea
            value={inspectionForm.notes || ''}
            onChange={(val) => setInspectionForm({ ...inspectionForm, notes: val })}
            rows={2}
          />
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t">
          <VortexButton
            variant="ghost"
            type="button"
            onClick={() => setShowInspectionModal(false)}
          >
            
            {vt('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            
            {vt('Guardar Dictamen')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
