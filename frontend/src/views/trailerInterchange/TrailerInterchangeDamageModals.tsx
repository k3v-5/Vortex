import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n
} from '../../components/vortex';
import { TrailerInterchangeState } from './useTrailerInterchangeState';

interface TrailerInterchangeDamageModalsProps {
  state: TrailerInterchangeState;
  onAddDamage: (e: React.FormEvent) => void;
}

export const TrailerInterchangeDamageModals: React.FC<TrailerInterchangeDamageModalsProps> = ({
  state,
  onAddDamage
}) => {
  const { t } = useVortexI18n();
  if (!state.showDamageModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => state.setShowDamageModal(false)}
      title={<>Registrar Daño TIR</>}
      subtitle={<>Inspección anatómica del remolque</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onAddDamage} className="space-y-3 text-xs">
        <VortexSelect
          label="Intercambio EIR Asociado*"
          value={state.damageForm.trailerInterchangeRecordId.toString()}
          onChange={(val) => state.setDamageForm({ ...state.damageForm, trailerInterchangeRecordId: Number(val) })}
          options={state.interchanges.map((i) => ({
            label: `${i.interchangeFolio} - ${i.trailerNumber} (${i.lineName})`,
            value: i.id.toString(),
          }))}
        />

        <div className="grid grid-cols-2 gap-2">
          <VortexSelect
            label="Ubicación Anatómica*"
            value={state.damageForm.damageLocation}
            onChange={(val) => state.setDamageForm({ ...state.damageForm, damageLocation: val })}
            options={[
              { label: 'Frontal', value: 'FRONTAL' },
              { label: 'Lateral Izquierdo', value: 'LATERAL_IZQUIERDO' },
              { label: 'Lateral Derecho', value: 'LATERAL_DERECHO' },
              { label: 'Trasero / Puertas', value: 'TRASERO_PUERTAS' },
              { label: 'Techo Exterior', value: 'TECHO' },
              { label: 'Piso Interior', value: 'PISO_INTERIOR' },
              { label: 'Tren Aterrizaje / Chasis', value: 'TREN_ATERRIZAJE_CHASIS' },
            ]}
          />
          <VortexSelect
            label="Severidad*"
            value={state.damageForm.damageSeverity}
            onChange={(val) => state.setDamageForm({ ...state.damageForm, damageSeverity: val })}
            options={[
              { label: 'LEVE (Cosmético)', value: 'LEVE' },
              { label: 'MODERADO', value: 'MODERADO' },
              { label: 'ESTRUCTURAL', value: 'ESTRUCTURAL' },
              { label: 'CRÍTICO (Detener Unidad)', value: 'CRITICO' },
            ]}
          />
        </div>

        <VortexInput
          label="Componente Específico*"
          type="text"
          required
          placeholder="Panel de aluminio, bisagra de puerta, lona..."
          value={state.damageForm.specificComponent}
          onChange={(val) => state.setDamageForm({ ...state.damageForm, specificComponent: val })}
        />

        <div className="grid grid-cols-2 gap-2">
          <VortexSelect
            label="Responsable Deslindado*"
            value={state.damageForm.responsibleParty}
            onChange={(val) => state.setDamageForm({ ...state.damageForm, responsibleParty: val })}
            options={[
              { label: 'Línea Propietaria', value: 'LINEA_PROPIETARIA' },
              { label: 'Transportista Transfer', value: 'TRANSPORTISTA_TRANSFER' },
              { label: 'Cliente Cargador', value: 'CLIENTE_CARGADOR' },
              { label: 'Operador Local', value: 'OPERADOR_LOCAL' },
            ]}
          />
          <VortexInput
            label="Costo Estimado ($ USD)*"
            type="number"
            step="0.01"
            min="0"
            required
            value={state.damageForm.estimatedRepairCostUsd.toString()}
            onChange={(val) => state.setDamageForm({ ...state.damageForm, estimatedRepairCostUsd: parseFloat(val) || 0 })}
          />
        </div>

        <VortexInput
          label="Ruta de Foto / Evidencia Digital"
          type="text"
          placeholder="/storage/damages/panel_01.jpg"
          value={state.damageForm.photographicEvidenceUrl || ''}
          onChange={(val) => state.setDamageForm({
            ...state.damageForm,
            photographicEvidenceUrl: val,
            hasPhotographicEvidence: !!val
          })}
        />

        <VortexTextarea
          label="Comentarios del Inspector"
          rows={2}
          value={state.damageForm.inspectorComments || ''}
          onChange={(val) => state.setDamageForm({ ...state.damageForm, inspectorComments: val })}
        />

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
          <VortexButton
            variant="ghost"
            onClick={() => state.setShowDamageModal(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Guardar Daño
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
