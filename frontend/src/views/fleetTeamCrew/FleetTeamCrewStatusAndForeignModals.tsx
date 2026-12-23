import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type { FleetTeamCrewState } from './useFleetTeamCrewState';
import type { FleetTeamCrewOperations } from './useFleetTeamCrewOperations';

interface FleetTeamCrewStatusAndForeignModalsProps {
  state: FleetTeamCrewState;
  ops: FleetTeamCrewOperations;
}

export const FleetTeamCrewStatusAndForeignModals: React.FC<FleetTeamCrewStatusAndForeignModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const {
    actionLoading,
    isStatusModalOpen,
    setIsStatusModalOpen,
    statusForm,
    setStatusForm,
    isForeignModalOpen,
    setIsForeignModalOpen,
    foreignForm,
    setForeignForm,
  } = state;

  const { handleSaveStatus, handleSaveForeign } = ops;

  return (
    <>
      <VortexModal
        isOpen={isStatusModalOpen}
        onClose={() => setIsStatusModalOpen(false)}
        title={statusForm.id ? 'Editar Estatus de Unidad' : 'Nuevo Estatus Operativo de Flota'}
      >
        <form onSubmit={handleSaveStatus} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="Código de Estatus *"
              required
              placeholder={t('Ej. TALLER, RETEN, RUTA')}
              value={statusForm.statusCode}
              onChange={(val) => setStatusForm({ ...statusForm, statusCode: val })}
            />

            <VortexInput
              label="Nombre del Estatus *"
              required
              placeholder={t('Ej. En Mantenimiento Correctivo')}
              value={statusForm.name}
              onChange={(val) => setStatusForm({ ...statusForm, name: val })}
            />

            <VortexInput
              label="Color Identificador"
              type="color"
              value={statusForm.colorHex}
              onChange={(val) => setStatusForm({ ...statusForm, colorHex: val })}
            />

            <div className="flex flex-col justify-center space-y-2 pt-3">
              <VortexCheckbox
                label="Permite Despacho / Asignación a Viaje"
                checked={statusForm.allowsDispatch}
                onChange={(checked) => setStatusForm({ ...statusForm, allowsDispatch: checked })}
              />

              <VortexCheckbox
                label="Requiere Justificación Obligatoria"
                checked={statusForm.requiresReason}
                onChange={(checked) => setStatusForm({ ...statusForm, requiresReason: checked })}
              />
            </div>
          </div>

          <VortexTextarea
            label={t('Descripción')}
            rows={2}
            value={statusForm.description}
            onChange={(val) => setStatusForm({ ...statusForm, description: val })}
          />

          <div className="flex justify-end gap-3 pt-3">
            <VortexButton variant="ghost" type="button" onClick={() => setIsStatusModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              Guardar Estatus
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isForeignModalOpen}
        onClose={() => setIsForeignModalOpen(false)}
        title={foreignForm.id ? 'Editar Unidad Transfer' : 'Registrar Unidad Extranjera / Transfer Transfronterizo'}
      >
        <form onSubmit={handleSaveForeign} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="No. Económico de Unidad *"
              required
              placeholder="Ej. ECO-US-801"
              value={foreignForm.unitEconomicNumber}
              onChange={(val) => setForeignForm({ ...foreignForm, unitEconomicNumber: val })}
            />

            <VortexInput
              label="VIN / Número de Serie *"
              required
              placeholder={t('17 caracteres alfanuméricos')}
              value={foreignForm.vin}
              onChange={(val) => setForeignForm({ ...foreignForm, vin: val })}
              className="font-mono"
            />

            <VortexInput
              label="Número Regulación Vial"
              placeholder={t('Ej. 1234567')}
              value={foreignForm.usDotNumber}
              onChange={(val) => setForeignForm({ ...foreignForm, usDotNumber: val })}
            />

            <VortexInput
              label="Número MC (Motor Carrier)"
              placeholder="Ej. MC-987654"
              value={foreignForm.mcNumber}
              onChange={(val) => setForeignForm({ ...foreignForm, mcNumber: val })}
            />

            <div className="space-y-1">
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)]">
                Placas USA / Estado
              </label>
              <div className="flex gap-2">
                <div className="w-2/3">
                  <VortexInput
                    placeholder="Placa"
                    value={foreignForm.foreignPlateNumber}
                    onChange={(val) => setForeignForm({ ...foreignForm, foreignPlateNumber: val })}
                  />
                </div>
                <div className="w-1/3">
                  <VortexSelect
                    value={foreignForm.foreignPlateState}
                    onChange={(val) => setForeignForm({ ...foreignForm, foreignPlateState: val })}
                    options={[
                      { value: 'TX', label: 'TX' },
                      { value: 'CA', label: 'CA' },
                      { value: 'AZ', label: 'AZ' },
                      { value: 'NM', label: 'NM' },
                      { value: 'IL', label: 'IL' },
                    ]}
                  />
                </div>
              </div>
            </div>

            <VortexInput
              label="Permiso SCT Cruce Fronterizo"
              placeholder="Ej. SCT-TRANS-2026-99"
              value={foreignForm.sctCrossBorderPermit}
              onChange={(val) => setForeignForm({ ...foreignForm, sctCrossBorderPermit: val })}
            />

            <VortexInput
              label="Carrier Propietario / Subarrendador"
              placeholder="Ej. Vortex US Logistics Inc."
              value={foreignForm.carrierOwner}
              onChange={(val) => setForeignForm({ ...foreignForm, carrierOwner: val })}
            />

            <VortexSelect
              label="Estatus Transfronterizo"
              value={foreignForm.crossBorderStatus}
              onChange={(val) => setForeignForm({ ...foreignForm, crossBorderStatus: val })}
              options={[
                { value: 'Vigente', label: 'Vigente (Habilitado)' },
                { value: 'EnTramite', label: 'En Trámite de Renovación' },
                { value: 'Vencido', label: 'Vencido (Bloqueado)' },
              ]}
            />
          </div>

          <VortexTextarea
            label="Notas Adicionales"
            rows={2}
            value={foreignForm.notes || ''}
            onChange={(val) => setForeignForm({ ...foreignForm, notes: val })}
          />

          <div className="flex justify-end gap-3 pt-3">
            <VortexButton variant="ghost" type="button" onClick={() => setIsForeignModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              Guardar Unidad Transfer
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
