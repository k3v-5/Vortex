import {
  VortexModal,
  VortexInput,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { CreateAirBrakeInspectionRequest } from '../../types/modular-engine';
import { Disc } from 'lucide-react';

interface TrailerAirBrakeInspectionModalProps {
  isOpen: boolean;
  onClose: () => void;
  inspectionForm: CreateAirBrakeInspectionRequest;
  setInspectionForm: React.Dispatch<React.SetStateAction<CreateAirBrakeInspectionRequest>>;
  handleCreateInspection: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export function TrailerAirBrakeInspectionModal({
  isOpen,
  onClose,
  inspectionForm,
  setInspectionForm,
  handleCreateInspection,
  loading,
}: TrailerAirBrakeInspectionModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <Disc className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Inspección de Frenos de Aire (FMVSS 121 / Físico-Mecánica)
        </>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={handleCreateInspection} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="No. Remolque *"
            type="text"
            required
            value={inspectionForm.trailerNumber}
            onChange={(val) => setInspectionForm({ ...inspectionForm, trailerNumber: val })}
          />
          <VortexInput
            label="Inspector Técnico *"
            type="text"
            required
            value={inspectionForm.inspectorName}
            onChange={(val) => setInspectionForm({ ...inspectionForm, inspectorName: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Carrera Vástago Eje 1 (mm) *"
            type="number"
            step="0.1"
            required
            value={inspectionForm.strokeMeasurementMmAxle1}
            onChange={(val) => setInspectionForm({ ...inspectionForm, strokeMeasurementMmAxle1: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Carrera Vástago Eje 2 (mm) *"
            type="number"
            step="0.1"
            required
            value={inspectionForm.strokeMeasurementMmAxle2}
            onChange={(val) => setInspectionForm({ ...inspectionForm, strokeMeasurementMmAxle2: parseFloat(val) || 0 })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Espesor Balata Eje 1 (mm) *"
            type="number"
            step="0.1"
            required
            value={inspectionForm.liningThicknessMmAxle1}
            onChange={(val) => setInspectionForm({ ...inspectionForm, liningThicknessMmAxle1: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Espesor Balata Eje 2 (mm) *"
            type="number"
            step="0.1"
            required
            value={inspectionForm.liningThicknessMmAxle2}
            onChange={(val) => setInspectionForm({ ...inspectionForm, liningThicknessMmAxle2: parseFloat(val) || 0 })}
          />
        </div>

        <div>
          <VortexInput
            label="Fuga Neumática de Aire (psi / min) *"
            type="number"
            step="0.1"
            required
            value={inspectionForm.airPressureLeakPsiPerMin}
            onChange={(val) => setInspectionForm({ ...inspectionForm, airPressureLeakPsiPerMin: parseFloat(val) || 0 })}
          />
          <span className="text-xs text-[var(--vtx-textMuted)] mt-0.5 block">Máximo 3.0 psi/min estándar, 2.0 psi/min VLE fulles</span>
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
            Evaluar & Guardar
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
