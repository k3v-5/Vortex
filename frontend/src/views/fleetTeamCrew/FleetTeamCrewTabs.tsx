import React from 'react';
import {
  VortexButton,
  VortexTabs,
  VortexDataTable,
  VortexEmptyState,
  VORTEX_NORDIC_THEME, useVortexI18n,
} from '../../components/vortex';
import {
  Users,
  Truck,
  Plus,
  Clock,
  ArrowRightLeft,
  Globe,
  Sliders,
  Layers,
} from 'lucide-react';
import type { FleetTeamCrewState, FleetTeamCrewTab } from './useFleetTeamCrewState';
import type { FleetTeamCrewOperations } from './useFleetTeamCrewOperations';
import { shiftsColumns, transitionsColumns } from './fleetTeamCrewColumns';
import { FleetTeamCrewTeamsTab } from './FleetTeamCrewTeamsTab';
import { FleetTeamCrewReassignTab } from './FleetTeamCrewReassignTab';
import { FleetTeamCrewForeignTab } from './FleetTeamCrewForeignTab';

interface FleetTeamCrewTabsProps {
  state: FleetTeamCrewState;
  ops: FleetTeamCrewOperations;
}

export const FleetTeamCrewTabs: React.FC<FleetTeamCrewTabsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    teams,
    shifts,
    statuses,
    transitions,
    foreignUnits,
    groups,
    categories,
    setIsShiftModalOpen,
    setStatusForm,
    setIsStatusModalOpen,
  } = state;

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={[
          { id: 'teams', label: 'Tripulaciones Team', icon: Users, badge: teams.length },
          { id: 'shifts', label: 'Relevos & Turnos (HOS)', icon: Clock, badge: shifts.length },
          { id: 'reassign', label: 'Reasignación de Unidad/Operador', icon: ArrowRightLeft },
          { id: 'statuses', label: 'Estatus de Flota', icon: Sliders, badge: statuses.length },
          { id: 'transitions', label: 'Historial de Transiciones', icon: Layers, badge: transitions.length },
          { id: 'foreign', label: 'Unidades Extranjeras (Transfer)', icon: Globe, badge: foreignUnits.length },
          { id: 'groups', label: 'Grupos & Categorías', icon: Truck, badge: groups.length + categories.length },
        ]}
        activeTab={activeTab}
        onChange={(id) => setActiveTab(id as FleetTeamCrewTab)}
      />

      {activeTab === 'teams' && <FleetTeamCrewTeamsTab state={state} ops={ops} />}

      {activeTab === 'shifts' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="font-semibold text-[var(--vtx-textPrimary)]">
                Bitácora de Relevos de Turno y Control de Horas de Manejo
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Monitoreo conforme a la Norma Oficial Mexicana Horas de Servicio-SCT-2 y DOT Hours of Service (HOS)
              </p>
            </div>
            <VortexButton
              variant="primary"
              onClick={() => setIsShiftModalOpen(true)}
              className="flex items-center gap-1.5"
            >
              <Plus className="w-4 h-4" />
              Registrar Turno / Relevo
            </VortexButton>
          </div>

          {shifts.length === 0 ? (
            <VortexEmptyState
              title="No hay relevos de turno registrados"
              description="Utilice el botón superior para registrar los turnos de manejo de las cuadrillas activas."
            />
          ) : (
            <VortexDataTable
              data={shifts}
              columns={shiftsColumns}
              emptyMessage="No hay relevos de turno registrados."
            />
          )}
        </div>
      )}

      {activeTab === 'reassign' && <FleetTeamCrewReassignTab state={state} ops={ops} />}

      {activeTab === 'statuses' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="font-semibold text-[var(--vtx-textPrimary)]">
                Catálogo Maestro de Estatus Operativos de Unidades
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Define la disponibilidad, bloqueos para asignación y banderas de causa obligatoria
              </p>
            </div>
            <VortexButton
              variant="primary"
              onClick={() => {
                setStatusForm({
                  id: null,
                  statusCode: '',
                  name: '',
                  description: '',
                  colorHex: VORTEX_NORDIC_THEME.light.semanticOkText,
                  requiresReason: false,
                  allowsDispatch: true,
                  isActive: true,
                });
                setIsStatusModalOpen(true);
              }}
              className="flex items-center gap-1.5"
            >
              <Plus className="w-4 h-4" />
              Nuevo Estatus
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {statuses.map((st) => (
              <div
                key={st.id}
                className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-3"
              >
                <div className="flex justify-between items-center">
                  <div className="flex items-center gap-2">
                    <span
                      className="w-3.5 h-3.5 rounded-full"
                      style={{ backgroundColor: st.colorHex }}
                    />
                    <span className="font-mono font-bold text-sm text-[var(--vtx-textPrimary)]">
                      {st.statusCode}
                    </span>
                  </div>
                  <span
                    className={`text-xs px-2 py-0.5 rounded font-medium ${
                      st.allowsDispatch
                        ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                        : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                    }`}
                  >
                    {st.allowsDispatch ? 'Permite Despacho' : 'Bloqueado'}
                  </span>
                </div>

                <div>
                  <h4 className="font-semibold text-[var(--vtx-textPrimary)]">{st.name}</h4>
                  <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                    {st.description || 'Sin descripción'}
                  </p>
                </div>

                <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex justify-between items-center text-xs text-[var(--vtx-textMuted)]">
                  <span>Requiere Justificación: {st.requiresReason ? 'Sí (Obligatoria)' : 'No'}</span>
                  <VortexButton
                    variant="ghost"
                    onClick={() => {
                      setStatusForm({
                        id: st.id,
                        statusCode: st.statusCode,
                        name: st.name,
                        description: st.description,
                        colorHex: st.colorHex,
                        requiresReason: st.requiresReason,
                        allowsDispatch: st.allowsDispatch,
                        isActive: st.isActive,
                      });
                      setIsStatusModalOpen(true);
                    }}
                    className="text-xs"
                  >
                    
                    {t('Editar')}
                  </VortexButton>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'transitions' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <h3 className="font-semibold text-[var(--vtx-textPrimary)]">
              Auditoría de Transiciones de Estatus de Flota
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Registro inmutable de cambios de estado operativo de unidades, patios y justificaciones
            </p>
          </div>

          {transitions.length === 0 ? (
            <VortexEmptyState
              title="No hay transiciones registradas"
              description="El historial registrará automáticamente cualquier cambio de estatus de los vehículos."
            />
          ) : (
            <VortexDataTable
              data={transitions}
              columns={transitionsColumns}
              emptyMessage="No hay transiciones registradas."
            />
          )}
        </div>
      )}

      {activeTab === 'foreign' && <FleetTeamCrewForeignTab state={state} />}

      {activeTab === 'groups' && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div className="space-y-4">
            <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
              <h3 className="font-semibold text-[var(--vtx-textPrimary)]">
                Grupos y Segmentación de Flota
              </h3>
              <span className="text-xs text-[var(--vtx-textMuted)]">{groups.length} grupos</span>
            </div>

            <div className="space-y-3">
              {groups.map((g) => (
                <div
                  key={g.id}
                  className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-4 shadow-sm space-y-2"
                >
                  <div className="flex justify-between items-center">
                    <span className="font-mono text-xs font-bold text-[var(--vtx-semanticCryoText)]">
                      {g.groupCode}
                    </span>
                    <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-semibold">
                      {g.totalUnits} Unidades
                    </span>
                  </div>
                  <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm">{g.name}</h4>
                  <p className="text-xs text-[var(--vtx-textMuted)]">{g.description || 'Sin descripción'}</p>
                  <div className="text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] flex justify-between pt-1">
                    <span>Base: {g.operatingBase || 'General'}</span>
                    <span>{t('Cliente:')} {g.dedicatedClient || 'Flota Compartida'}</span>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="space-y-4">
            <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
              <h3 className="font-semibold text-[var(--vtx-textPrimary)]">
                Categorías Vehiculares & Capacidades
              </h3>
              <span className="text-xs text-[var(--vtx-textMuted)]">{categories.length} categorías</span>
            </div>

            <div className="space-y-3">
              {categories.map((c) => (
                <div
                  key={c.id}
                  className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-4 shadow-sm space-y-2"
                >
                  <div className="flex justify-between items-center">
                    <span className="font-mono text-xs font-bold text-[var(--vtx-semanticCritText)]">
                      {c.categoryCode}
                    </span>
                    <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] font-mono font-semibold">
                      Ejes: {c.axleConfiguration}
                    </span>
                  </div>
                  <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm">{c.name}</h4>
                  <div className="flex justify-between text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] pt-1">
                    <span>Peso Bruto Máx:</span>
                    <span className="font-bold text-[var(--vtx-textPrimary)] font-mono">
                      {c.maxGrossWeightTon} Ton
                    </span>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
