import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { CreateSuspensionCalibrationRequest } from '../../types/modular-engine';
import { Sliders } from 'lucide-react';

interface TrailerAirBrakeSuspensionModalProps {
  isOpen: boolean;
  onClose: () => void;
  suspensionForm: CreateSuspensionCalibrationRequest;
  setSuspensionForm: React.Dispatch<React.SetStateAction<CreateSuspensionCalibrationRequest>>;
  handleCreateSuspension: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export function TrailerAirBrakeSuspensionModal({
  isOpen,
  onClose,
  suspensionForm,
  setSuspensionForm,
  handleCreateSuspension,
  loading,
}: TrailerAirBrakeSuspensionModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <Sliders className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Calibración de Suspensión y Altura de Manejo
        </>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={handleCreateSuspension} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="No. Remolque *"
            type="text"
            required
            value={suspensionForm.trailerNumber}
            onChange={(val) => setSuspensionForm({ ...suspensionForm, trailerNumber: val })}
          />
          <VortexInput
            label="Técnico Calibrador *"
            type="text"
            required
            value={suspensionForm.calibratedBy}
            onChange={(val) => setSuspensionForm({ ...suspensionForm, calibratedBy: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Altura Objetivo (mm) *"
            type="number"
            step="0.1"
            required
            value={suspensionForm.rideHeightTargetMm}
            onChange={(val) => setSuspensionForm({ ...suspensionForm, rideHeightTargetMm: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Altura Medida Real (mm) *"
            type="number"
            step="0.1"
            required
            value={suspensionForm.rideHeightActualMm}
            onChange={(val) => setSuspensionForm({ ...suspensionForm, rideHeightActualMm: parseFloat(val) || 0 })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Estado Bolsa de Aire"
            value={suspensionForm.airBagCondition}
            onChange={(val) => setSuspensionForm({ ...suspensionForm, airBagCondition: val })}
            options={[
              { label: 'EXCELENTE', value: 'EXCELENTE' },
              { label: 'BUENA', value: 'BUENA' },
              { label: 'AGRIETAMIENTO LEVE', value: 'AGRIETAMIENTO_LEVE' },
              { label: 'REEMPLAZO INMEDIATO', value: 'REEMPLAZO_INMEDIATO' },
            ]}
          />
          <VortexSelect
            label="Estado Amortiguadores"
            value={suspensionForm.shockAbsorberStatus}
            onChange={(val) => setSuspensionForm({ ...suspensionForm, shockAbsorberStatus: val })}
            options={[
              { label: 'OPERATIVO', value: 'OPERATIVO' },
              { label: 'FUGA ACEITE (RECHAZO)', value: 'FUGA_ACEITE' },
              { label: 'BUJES GASTADOS', value: 'BUJES_GASTADOS' },
            ]}
          />
        </div>

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton
            variant="ghost"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
            loading={loading} disabled={loading}
          >
            Calibrar & Registrar
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
