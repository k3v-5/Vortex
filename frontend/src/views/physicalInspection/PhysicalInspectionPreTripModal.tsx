import React from 'react';
import { ClipboardCheck } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import { PhysicalInspectionState } from './usePhysicalInspectionState';

interface PhysicalInspectionPreTripModalProps {
  state: PhysicalInspectionState;
  onSubmit: (e: React.FormEvent) => void;
}

export const PhysicalInspectionPreTripModal: React.FC<PhysicalInspectionPreTripModalProps> = ({ state, onSubmit }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const {
    showNewPreTripModal,
    setShowNewPreTripModal,
    preTripUnitId,
    setPreTripUnitId,
    preTripOperatorId,
    setPreTripOperatorId,
    preTripEconomic,
    setPreTripEconomic,
    preTripOdometer,
    setPreTripOdometer,
    preTripOperator,
    setPreTripOperator,
    preTripHasCritical,
    setPreTripHasCritical,
    preTripComments,
    setPreTripComments,
  } = state;

  if (!showNewPreTripModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowNewPreTripModal(false)}
      title={
        <div className="flex items-center gap-2">
          <ClipboardCheck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          <span>Registrar Checklist Pre-Viaje</span>
        </div>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('ID Unidad')}
            type="number"
            value={preTripUnitId ? String(preTripUnitId) : ''}
            onChange={(val) => setPreTripUnitId(Number(val) || 0)}
            min={1}
            required
          />
          <VortexInput
            label={t('ID Operador')}
            type="number"
            value={preTripOperatorId ? String(preTripOperatorId) : ''}
            onChange={(val) => setPreTripOperatorId(Number(val) || 0)}
            min={1}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('No. Económico')}
            type="text"
            value={preTripEconomic}
            onChange={(val) => setPreTripEconomic(val)}
            required
          />
          <VortexInput
            label="Odómetro (Km)"
            type="number"
            value={preTripOdometer.toString()}
            onChange={(val) => setPreTripOdometer(Number(val))}
            required
          />
        </div>

        <VortexInput
          label="Operador Responsable"
          type="text"
          value={preTripOperator}
          onChange={(val) => setPreTripOperator(val)}
          required
        />

        <div
          className="p-3 rounded-lg space-y-2 border"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <VortexCheckbox
            checked={preTripHasCritical}
            onChange={(checked) => setPreTripHasCritical(checked)}
            label="Falla crítica detectada (fuga de aire en mangueras / frenos)"
          />
          <p className="text-xs" style={{ color: tokens.textMuted }}>
            Si se activa, el sistema evaluará automáticamente el Semáforo en ROJO y bloqueará el despacho conforme a la directiva de seguridad operativa.
          </p>
        </div>

        <VortexTextarea
          label="Comentarios de Salida"
          value={preTripComments}
          onChange={(val) => setPreTripComments(val)}
          rows={2}
        />

        <div
          className="flex justify-end gap-3 pt-3 border-t"
          style={{ borderColor: tokens.borderDefault }}
        >
          <VortexButton
            variant="secondary"
            onClick={() => setShowNewPreTripModal(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
          >
            Evaluar y Firmar Salida
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
