import React from 'react';
import { CreateFleetAccessoryRequest } from '../../types/modular-engine';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

export interface FleetAccessoryCatalogModalProps {
  isOpen: boolean;
  onClose: () => void;
  newAccessory: CreateFleetAccessoryRequest;
  setNewAccessory: React.Dispatch<React.SetStateAction<CreateFleetAccessoryRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const FleetAccessoryCatalogModal: React.FC<FleetAccessoryCatalogModalProps> = ({
  isOpen,
  onClose,
  newAccessory,
  setNewAccessory,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Accesorio en Catálogo Maestro</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Clave Única"
            required
            value={newAccessory.code}
            onChange={(val) => setNewAccessory({ ...newAccessory, code: val })}
            placeholder={t('Ej. CAND-SAT-02')}
          />
          <VortexSelect
            label={t('Categoría')}
            value={newAccessory.category}
            onChange={(val) => setNewAccessory({ ...newAccessory, category: Number(val) })}
            options={[
              { value: 1, label: 'Tractocamión' },
              { value: 2, label: 'Caja / Remolque' },
              { value: 3, label: 'Cómputo Móvil' },
              { value: 4, label: 'Telefonía / Radio' },
              { value: 5, label: 'Seguridad Físico-Mecánica' },
              { value: 6, label: 'Herramientas' },
            ]}
          />
        </div>

        <VortexInput
          label="Nombre / Descripción"
          required
          value={newAccessory.name}
          onChange={(val) => setNewAccessory({ ...newAccessory, name: val })}
          placeholder={t('Ej. Candado Satelital de Apertura Remota')}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Ubicación Típica"
            value={newAccessory.defaultLocation}
            onChange={(val) => setNewAccessory({ ...newAccessory, defaultLocation: val })}
            placeholder={t('Ej. Puertas Traseras')}
          />
          <VortexInput
            label="Valor Estimado MXN"
            type="number"
            value={newAccessory.estimatedValueMxn}
            onChange={(val) => setNewAccessory({ ...newAccessory, estimatedValueMxn: Number(val) })}
          />
        </div>

        <div className="flex items-center gap-4 py-2">
          <VortexCheckbox
            label="Mandatorio Físico-Mecánica"
            checked={newAccessory.isMandatoryNom068}
            onChange={(checked) => setNewAccessory({ ...newAccessory, isMandatoryNom068: checked })}
          />
          <VortexCheckbox
            label="Mandatorio Seguridad"
            checked={newAccessory.isMandatoryCtpat}
            onChange={(checked) => setNewAccessory({ ...newAccessory, isMandatoryCtpat: checked })}
          />
        </div>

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
            Guardar Accesorio
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
