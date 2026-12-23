import React from 'react';
import { Shield } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import { PhysicalInspectionState } from './usePhysicalInspectionState';

interface PhysicalInspectionModalProps {
  state: PhysicalInspectionState;
  onSubmit: (e: React.FormEvent) => void;
}

export const PhysicalInspectionModal: React.FC<PhysicalInspectionModalProps> = ({ state, onSubmit }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const {
    showNewInspectionModal,
    setShowNewInspectionModal,
    inspEconomic,
    setInspEconomic,
    inspPlates,
    setInspPlates,
    inspUnitId,
    setInspUnitId,
    inspInspectorUserId,
    setInspInspectorUserId,
    inspInspector,
    setInspInspector,
    inspOdometer,
    setInspOdometer,
    inspCriticalDefects,
    setInspCriticalDefects,
    inspMinorDefects,
    setInspMinorDefects,
    inspNotes,
    setInspNotes,
  } = state;

  if (!showNewInspectionModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowNewInspectionModal(false)}
      title={
        <div className="flex items-center gap-2">
          <Shield className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
          <span>Registrar Dictamen Físico-Mecánica-SCT</span>
        </div>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('No. Económico')}
            type="text"
            value={inspEconomic}
            onChange={(val) => setInspEconomic(val)}
            required
          />
          <VortexInput
            label={t('Placas')}
            type="text"
            value={inspPlates}
            onChange={(val) => setInspPlates(val)}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('ID Unidad')}
            type="number"
            value={inspUnitId ? String(inspUnitId) : ''}
            onChange={(val) => setInspUnitId(Number(val) || 0)}
            min={1}
            required
          />
          <VortexInput
            label="ID Usuario Inspector"
            type="number"
            value={inspInspectorUserId ? String(inspInspectorUserId) : ''}
            onChange={(val) => setInspInspectorUserId(Number(val) || 0)}
            min={1}
            required
          />
        </div>

        <VortexInput
          label="Perito Inspector Acreditado"
          type="text"
          value={inspInspector}
          onChange={(val) => setInspInspector(val)}
          required
        />

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Odómetro (Km)"
            type="number"
            value={inspOdometer.toString()}
            onChange={(val) => setInspOdometer(Number(val))}
            required
          />
          <VortexInput
            label="Defectos Tipo A (Críticos)"
            type="number"
            value={inspCriticalDefects.toString()}
            onChange={(val) => setInspCriticalDefects(Number(val))}
            min={0}
          />
          <VortexInput
            label="Defectos Tipo B (Menores)"
            type="number"
            value={inspMinorDefects.toString()}
            onChange={(val) => setInspMinorDefects(Number(val))}
            min={0}
          />
        </div>

        <VortexTextarea
          label="Observaciones y Hallazgos"
          value={inspNotes}
          onChange={(val) => setInspNotes(val)}
          rows={2}
        />

        <div
          className="flex justify-end gap-3 pt-3 border-t"
          style={{ borderColor: tokens.borderDefault }}
        >
          <VortexButton
            variant="secondary"
            onClick={() => setShowNewInspectionModal(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
          >
            Generar y Sellar Control
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
