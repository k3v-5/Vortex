import React from 'react';
import {
  FleetAccessorySummaryDto,
  RecordInspectionComplianceRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

export interface FleetAccessoryInspectionModalProps {
  isOpen: boolean;
  onClose: () => void;
  catalog: FleetAccessorySummaryDto[];
  newInspection: RecordInspectionComplianceRequest;
  setNewInspection: React.Dispatch<React.SetStateAction<RecordInspectionComplianceRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const FleetAccessoryInspectionModal: React.FC<FleetAccessoryInspectionModalProps> = ({
  isOpen,
  onClose,
  catalog,
  newInspection,
  setNewInspection,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Inspección Pre-Viaje / Físico-Mecánica</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Folio Inspección"
            required
            value={newInspection.inspectionFolio}
            onChange={(val) => setNewInspection({ ...newInspection, inspectionFolio: val })}
          />
          <VortexInput
            label="Eco Unidad"
            required
            value={newInspection.vehicleEcoNumber}
            onChange={(val) => setNewInspection({ ...newInspection, vehicleEcoNumber: val })}
          />
        </div>

        <VortexSelect
          label="Accesorio Inspeccionado"
          required
          value={newInspection.accessoryId}
          onChange={(val) => setNewInspection({ ...newInspection, accessoryId: Number(val) })}
          options={catalog.map((c) => ({
            value: c.id,
            label: `${c.code} - ${c.name}`,
          }))}
        />

        <div className="grid grid-cols-3 gap-3 py-2">
          <VortexCheckbox
            label="Físicamente Presente"
            checked={newInspection.isPresent}
            onChange={(c) => setNewInspection({ ...newInspection, isPresent: c })}
          />
          <VortexCheckbox
            label="Calibrado / Operativo"
            checked={newInspection.isCalibratedOrCompliant}
            onChange={(c) => setNewInspection({ ...newInspection, isCalibratedOrCompliant: c })}
          />
          <VortexCheckbox
            label="Dictamen en Cabina"
            checked={newInspection.hasDocumentationInCab}
            onChange={(c) => setNewInspection({ ...newInspection, hasDocumentationInCab: c })}
          />
        </div>

        <VortexInput
          label="Observación o Causa de Discrepancia"
          value={newInspection.discrepancyReason}
          onChange={(val) => setNewInspection({ ...newInspection, discrepancyReason: val })}
          placeholder={t('Ej. Manómetro con carga baja / Sello roto')}
        />

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            
            {t('Guardar Dictamen')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
