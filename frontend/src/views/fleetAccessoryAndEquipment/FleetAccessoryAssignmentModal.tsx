import React from 'react';
import {
  FleetAccessorySummaryDto,
  AssignAccessoryRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';

export interface FleetAccessoryAssignmentModalProps {
  isOpen: boolean;
  onClose: () => void;
  catalog: FleetAccessorySummaryDto[];
  newAssignment: AssignAccessoryRequest;
  setNewAssignment: React.Dispatch<React.SetStateAction<AssignAccessoryRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const FleetAccessoryAssignmentModal: React.FC<FleetAccessoryAssignmentModalProps> = ({
  isOpen,
  onClose,
  catalog,
  newAssignment,
  setNewAssignment,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Asignar Accesorio / Equipamiento</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <VortexSelect
          label="Accesorio del Catálogo"
          required
          value={newAssignment.accessoryId}
          onChange={(val) => setNewAssignment({ ...newAssignment, accessoryId: Number(val) })}
          options={catalog.map((c) => ({
            value: c.id,
            label: `${c.code} - ${c.name} ($${c.estimatedValueMxn.toLocaleString('es-MX')})`,
          }))}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Tipo Destino"
            value={newAssignment.targetType}
            onChange={(val) => setNewAssignment({ ...newAssignment, targetType: Number(val) })}
            options={[
              { value: 1, label: 'Tractocamión' },
              { value: 2, label: 'Caja / Remolque' },
              { value: 3, label: 'Operador' },
              { value: 4, label: 'Empleado / Patio' },
            ]}
          />
          <VortexInput
            label="Eco Unidad"
            value={newAssignment.vehicleEcoNumber}
            onChange={(val) => setNewAssignment({ ...newAssignment, vehicleEcoNumber: val })}
            placeholder="Ej. TR-101"
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Número de Serie')}
            value={newAssignment.serialNumber}
            onChange={(val) => setNewAssignment({ ...newAssignment, serialNumber: val })}
            placeholder="Ej. SN-883921"
          />
          <VortexInput
            label="Marca / Modelo"
            value={newAssignment.brandModel}
            onChange={(val) => setNewAssignment({ ...newAssignment, brandModel: val })}
            placeholder="Ej. Kidde Pro-10"
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Condición Física"
            value={newAssignment.physicalCondition}
            onChange={(val) => setNewAssignment({ ...newAssignment, physicalCondition: Number(val) })}
            options={[
              { value: 1, label: 'Óptimo / Bueno' },
              { value: 2, label: 'Regular' },
              { value: 3, label: 'Dañado' },
              { value: 4, label: 'Calibración Pendiente' },
            ]}
          />
          <VortexInput
            label="Costo Adquisición MXN"
            type="number"
            value={newAssignment.acquisitionCostMxn}
            onChange={(val) => setNewAssignment({ ...newAssignment, acquisitionCostMxn: Number(val) })}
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
            Crear Resguardo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
