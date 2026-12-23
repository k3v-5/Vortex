import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type { LookupItem } from '../../types/modular-engine';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { FleetTeamCrewState } from './useFleetTeamCrewState';
import type { FleetTeamCrewOperations } from './useFleetTeamCrewOperations';

interface FleetTeamCrewModalsProps {
  state: FleetTeamCrewState;
  ops: FleetTeamCrewOperations;
}

export const FleetTeamCrewModals: React.FC<FleetTeamCrewModalsProps> = ({ state, ops }) => {
  const { t: vt } = useVortexI18n();
  const {
    teams,
    actionLoading,
    isTeamModalOpen,
    setIsTeamModalOpen,
    teamForm,
    setTeamForm,
    isShiftModalOpen,
    setIsShiftModalOpen,
    shiftForm,
    setShiftForm,
  } = state;

  const { handleSaveTeam, handleSaveShift } = ops;

  return (
    <>
      <VortexModal
        isOpen={isTeamModalOpen}
        onClose={() => setIsTeamModalOpen(false)}
        title={teamForm.id ? 'Editar Tripulación Team' : 'Nueva Tripulación Team (Conducción en Pareja)'}
      >
        <form onSubmit={handleSaveTeam} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="Código de Tripulación *"
              required
              value={teamForm.teamCode}
              onChange={(val) => setTeamForm({ ...teamForm, teamCode: val })}
            />

            <VortexInput
              label="Nombre de Cuadrilla *"
              required
              placeholder={vt('Ej. Cuadrilla Express Norte')}
              value={teamForm.name}
              onChange={(val) => setTeamForm({ ...teamForm, name: val })}
            />

            <LookupPicker
              lookupKey="unidades-tracto"
              label="Tractocamión (No. Económico) *"
              value={teamForm.tractorUnitEconomicNumber}
              placeholder="Seleccionar unidad disponible..."
              onSelect={(item: LookupItem | null) =>
                setTeamForm({
                  ...teamForm,
                  tractorUnitId: item ? Number(item.id) : 0,
                  tractorUnitEconomicNumber: item ? (item.code || item.description) : '',
                })
              }
            />

            <LookupPicker
              lookupKey="operadores"
              label="Operador Titular (Operador 1) *"
              value={teamForm.primaryOperatorName}
              placeholder="Seleccionar operador titular..."
              onSelect={(item: LookupItem | null) =>
                setTeamForm({
                  ...teamForm,
                  primaryOperatorId: item ? Number(item.id) : 0,
                  primaryOperatorName: item ? (item.description || item.code || '') : '',
                })
              }
            />

            <LookupPicker
              lookupKey="operadores"
              label="Operador Copiloto (Operador 2)"
              value={teamForm.secondaryOperatorName || ''}
              placeholder="Seleccionar operador copiloto..."
              onSelect={(item: LookupItem | null) =>
                setTeamForm({
                  ...teamForm,
                  secondaryOperatorId: item ? Number(item.id) : undefined,
                  secondaryOperatorName: item ? (item.description || item.code) : '',
                })
              }
            />

            <VortexSelect
              label="Estatus Operativo"
              value={teamForm.status}
              onChange={(val) => setTeamForm({ ...teamForm, status: val })}
              options={[
                { value: 'Activo', label: 'Activo' },
                { value: 'EnRuta', label: 'En Ruta' },
                { value: 'Descanso', label: 'En Descanso' },
                { value: 'Inactivo', label: 'Inactivo' },
              ]}
            />

            <LookupPicker
              lookupKey="remolques"
              label="Remolque 1 (No. Económico)"
              value={teamForm.trailer1EconomicNumber || ''}
              placeholder="Seleccionar remolque principal..."
              onSelect={(item: LookupItem | null) =>
                setTeamForm({
                  ...teamForm,
                  trailer1Id: item ? Number(item.id) : undefined,
                  trailer1EconomicNumber: item ? (item.code || item.description) : '',
                })
              }
            />

            <LookupPicker
              lookupKey="remolques"
              label="Remolque 2 / Dolly"
              value={teamForm.trailer2EconomicNumber || ''}
              placeholder="Seleccionar segundo remolque..."
              onSelect={(item: LookupItem | null) =>
                setTeamForm({
                  ...teamForm,
                  trailer2Id: item ? Number(item.id) : undefined,
                  trailer2EconomicNumber: item ? (item.code || item.description) : '',
                })
              }
            />
          </div>

          <div className="flex flex-wrap gap-4 pt-2">
            <VortexCheckbox
              label="Certificado para Cadena Fría (Reefer)"
              checked={teamForm.isRefrigeratedCertified}
              onChange={(checked) => setTeamForm({ ...teamForm, isRefrigeratedCertified: checked })}
            />

            <VortexCheckbox
              label="Certificado Hazmat (Materiales Peligrosos)"
              checked={teamForm.isSpecializedHazmat}
              onChange={(checked) => setTeamForm({ ...teamForm, isSpecializedHazmat: checked })}
            />

            <VortexCheckbox
              label="Permite Viajes Múltiples"
              checked={teamForm.isMultipleTripsAllowed}
              onChange={(checked) => setTeamForm({ ...teamForm, isMultipleTripsAllowed: checked })}
            />
          </div>

          <VortexTextarea
            label={vt('Comentarios')}
            rows={2}
            value={teamForm.comments || ''}
            onChange={(val) => setTeamForm({ ...teamForm, comments: val })}
          />

          <div className="flex justify-end gap-3 pt-3">
            <VortexButton variant="ghost" type="button" onClick={() => setIsTeamModalOpen(false)}>
              
              {vt('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              Guardar Tripulación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isShiftModalOpen}
        onClose={() => setIsShiftModalOpen(false)}
        title="Registro de Relevo de Turno (Conducción Horas de Servicio / HOS)"
      >
        <form onSubmit={handleSaveShift} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexSelect
              label="Tripulación Team *"
              value={String(shiftForm.teamId)}
              onChange={(val) => {
                const selId = Number(val);
                const t = teams.find((x) => x.id === selId);
                setShiftForm({
                  ...shiftForm,
                  teamId: selId,
                  activeOperatorId: t?.primaryOperatorId || 0,
                  activeOperatorName: t?.primaryOperatorName || '',
                });
              }}
              required
              options={teams.map((t) => ({
                value: String(t.id),
                label: `${t.teamCode} — ${t.name}`,
              }))}
            />

            <LookupPicker
              lookupKey="operadores"
              label="Operador en Turno de Conducción *"
              value={shiftForm.activeOperatorName}
              placeholder="Seleccionar operador en turno..."
              onSelect={(item: LookupItem | null) =>
                setShiftForm({
                  ...shiftForm,
                  activeOperatorId: item ? Number(item.id) : 0,
                  activeOperatorName: item ? (item.description || item.code || '') : '',
                })
              }
            />

            <div className="space-y-1">
              <VortexInput
                label="Horas de Conducción Continua *"
                type="number"
                step="0.5"
                min={0.5}
                max={12}
                required
                value={String(shiftForm.drivingHours)}
                onChange={(val) => setShiftForm({ ...shiftForm, drivingHours: Number(val) })}
              />
              <span className="text-[10px] text-[var(--vtx-textMuted)]">
                Límite Horas de Servicio: 5.0 hrs / Límite Seguridad: 4.5 hrs
              </span>
            </div>

            <VortexInput
              label="Odómetro Inicial (Km)"
              type="number"
              required
              value={String(shiftForm.odometerStart)}
              onChange={(val) => setShiftForm({ ...shiftForm, odometerStart: Number(val) })}
            />

            <VortexInput
              label="Odómetro Final (Km)"
              type="number"
              required
              value={String(shiftForm.odometerEnd)}
              onChange={(val) => setShiftForm({ ...shiftForm, odometerEnd: Number(val) })}
            />

            <VortexInput
              label="Ubicación / Punto de Relevo"
              placeholder="Ej. Parador El Huache, Matehuala SLP"
              value={shiftForm.endLocation || ''}
              onChange={(val) => setShiftForm({ ...shiftForm, endLocation: val })}
            />
          </div>

          <VortexTextarea
            label="Notas de Turno"
            rows={2}
            value={shiftForm.notes || ''}
            onChange={(val) => setShiftForm({ ...shiftForm, notes: val })}
          />

          <div className="flex justify-end gap-3 pt-3">
            <VortexButton variant="ghost" type="button" onClick={() => setIsShiftModalOpen(false)}>
              
              {vt('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              Guardar Relevo
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
