import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { CreateVehicleSafetyEquipmentDto } from '../../types/modular-engine';

interface PreTripInspectionEquipmentModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  eqForm: CreateVehicleSafetyEquipmentDto;
  setEqForm: React.Dispatch<React.SetStateAction<CreateVehicleSafetyEquipmentDto>>;
}

export const PreTripInspectionEquipmentModal: React.FC<PreTripInspectionEquipmentModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  eqForm,
  setEqForm,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Accesorio de Seguridad a Bordo"
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código Accesorio *"
            required
            placeholder="Ej. EQ-BOT-01"
            value={eqForm.equipmentCode}
            onChange={val => setEqForm({ ...eqForm, equipmentCode: val })}
          />
          <VortexSelect
            label="Categoría *"
            value={eqForm.category}
            onChange={val => setEqForm({ ...eqForm, category: val })}
            options={[
              { value: 'CONTRA_INCENDIO', label: 'Contra Incendio' },
              { value: 'SENIALIZACION', label: 'Señalización' },
              { value: 'PRIMEROS_AUXILIOS', label: 'Primeros Auxilios' },
              { value: 'HERRAMIENTAS_CALZAS', label: 'Calzas / Bloqueo' },
              { value: 'HAZMAT_DERRAMES', label: 'HazMat / Derrames' },
            ]}
          />
        </div>

        <VortexInput
          label="Descripción del Equipo *"
          required
          placeholder={t('Ej. Botiquín de Primeros Auxilios Tipo A')}
          value={eqForm.equipmentName}
          onChange={val => setEqForm({ ...eqForm, equipmentName: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Cantidad Obligatoria *"
            type="number"
            min="1"
            required
            value={eqForm.standardQuantityRequired}
            onChange={val => setEqForm({ ...eqForm, standardQuantityRequired: parseInt(val) || 1 })}
          />
          <VortexInput
            label="Norma de Referencia *"
            required
            value={eqForm.normativeReference}
            onChange={val => setEqForm({ ...eqForm, normativeReference: val })}
          />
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
            Registrar Accesorio
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
