import React from 'react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  ArrowRightLeft,
  CheckCircle2,
} from 'lucide-react';
import type { LookupItem } from '../../types/modular-engine';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { FleetTeamCrewState } from './useFleetTeamCrewState';
import type { FleetTeamCrewOperations } from './useFleetTeamCrewOperations';

interface FleetTeamCrewReassignTabProps {
  state: FleetTeamCrewState;
  ops: FleetTeamCrewOperations;
}

export const FleetTeamCrewReassignTab: React.FC<FleetTeamCrewReassignTabProps> = ({ state, ops }) => {
  const { t: vt } = useVortexI18n();
  const {
    teams,
    reassignForm,
    setReassignForm,
    actionLoading,
  } = state;

  const { handleSaveReassign } = ops;

  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-6 shadow-sm space-y-6">
      <div>
        <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <ArrowRightLeft className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Módulo de Reasignación Dinámica y Sustitución de Recursos
        </h3>
        <p className="text-sm text-[var(--vtx-textMuted)]">
          Permite sustituir tractocamión, remolques u operadores en viajes o tripulaciones activas por falla mecánica, relevo de emergencia o mantenimiento en patio.
        </p>
      </div>

      <form onSubmit={handleSaveReassign} className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <VortexSelect
          label="Tripulación Team Objetivo *"
          value={reassignForm.teamId || ''}
          onChange={(val) => {
            const selId = Number(val);
            const t = teams.find((x) => x.id === selId);
            setReassignForm({
              ...reassignForm,
              teamId: selId,
              newUnitId: t?.tractorUnitId || null,
              newUnitEconomicNumber: t?.tractorUnitEconomicNumber || '',
              newPrimaryOperatorId: t?.primaryOperatorId || null,
              newPrimaryOperatorName: t?.primaryOperatorName || '',
              newSecondaryOperatorId: t?.secondaryOperatorId || null,
              newSecondaryOperatorName: t?.secondaryOperatorName || '',
            });
          }}
          required
          placeholder="Seleccione una tripulación..."
          options={teams.map((t) => ({
            value: t.id,
            label: `${t.teamCode} — ${t.name} (Tractor: ${t.tractorUnitEconomicNumber})`,
          }))}
        />

        <VortexInput
          label="Motivo / Causa de Sustitución *"
          required
          placeholder={vt('Ej. Falla en compresor de aire, relevo por descanso Horas de Servicio')}
          value={reassignForm.reason}
          onChange={(val) => setReassignForm({ ...reassignForm, reason: val })}
        />

        <LookupPicker
          lookupKey="unidades-tracto"
          label="Nuevo Tractocamión (No. Económico)"
          value={reassignForm.newUnitEconomicNumber || ''}
          placeholder="Seleccionar unidad sustituta..."
          onSelect={(item: LookupItem | null) =>
            setReassignForm({
              ...reassignForm,
              newUnitId: item ? Number(item.id) : null,
              newUnitEconomicNumber: item ? (item.code || item.description) : '',
            })
          }
        />

        <LookupPicker
          lookupKey="operadores"
          label="Nuevo Operador Titular (Operador 1)"
          value={reassignForm.newPrimaryOperatorName || ''}
          placeholder="Seleccionar operador titular sustituto..."
          onSelect={(item: LookupItem | null) =>
            setReassignForm({
              ...reassignForm,
              newPrimaryOperatorId: item ? Number(item.id) : null,
              newPrimaryOperatorName: item ? (item.description || item.code) : '',
            })
          }
        />

        <LookupPicker
          lookupKey="remolques"
          label="Nuevo Remolque 1 (No. Económico)"
          value={reassignForm.newTrailer1EconomicNumber || ''}
          placeholder="Seleccionar remolque 1..."
          onSelect={(item: LookupItem | null) =>
            setReassignForm({
              ...reassignForm,
              newTrailer1Id: item ? Number(item.id) : null,
              newTrailer1EconomicNumber: item ? (item.code || item.description) : '',
            })
          }
        />

        <LookupPicker
          lookupKey="remolques"
          label="Nuevo Remolque 2 / Dolly"
          value={reassignForm.newTrailer2EconomicNumber || ''}
          placeholder="Seleccionar remolque 2 / dolly..."
          onSelect={(item: LookupItem | null) =>
            setReassignForm({
              ...reassignForm,
              newTrailer2Id: item ? Number(item.id) : null,
              newTrailer2EconomicNumber: item ? (item.code || item.description) : '',
            })
          }
        />

        <div className="md:col-span-2">
          <VortexTextarea
            label="Observaciones Operativas Adicionales"
            rows={3}
            placeholder={vt('Detalles sobre el punto de enganche, estado físico de la unidad o número de reporte de taller...')}
            value={reassignForm.notes || ''}
            onChange={(val) => setReassignForm({ ...reassignForm, notes: val })}
          />
        </div>

        <div className="md:col-span-2 flex justify-end">
          <VortexButton
            variant="primary"
            type="submit"
            loading={actionLoading} disabled={actionLoading || !reassignForm.teamId}
            icon={CheckCircle2}
          >
            Ejecutar Reasignación Operativa
          </VortexButton>
        </div>
      </form>
    </div>
  );
};
