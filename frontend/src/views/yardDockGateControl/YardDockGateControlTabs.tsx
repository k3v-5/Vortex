import React from 'react';
import {
  Clock,
  Plus,
  Search,
  ShieldCheck,
  DoorOpen,
  ArrowRightCircle
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexTabs,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
  VortexInput, useVortexI18n } from '../../components/vortex';
import { YardDockGateControlState, YardDockGateTabId } from './useYardDockGateControlState';
import {
  createGateColumns,
  demurrageColumns,
  createSealColumns,
  maneuverColumns,
  toolColumns,
  YardDockGateControlColumnCallbacks
} from './yardDockGateControlColumns';

interface Props {
  state: YardDockGateControlState;
  callbacks: YardDockGateControlColumnCallbacks;
}

export const YardDockGateControlTabs: React.FC<Props> = ({ state, callbacks }) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    loading,
    gateLogs,
    dockBays,
    demurrages,
    seals,
    maneuvers,
    toolInspections,
    searchTerm,
    setSearchTerm,
    setShowGateModal,
    setGateMovementType,
    setShowBayModal,
    setShowDemurrageModal,
    setShowSealModal,
    setShowManeuverModal,
    setShowToolModal
  } = state;

  const filteredGateLogs = gateLogs.filter(
    (log) =>
      log.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
      log.unitEconomicNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
      log.operatorName.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const gateColumns = createGateColumns(callbacks);
  const sealColumns = createSealColumns(callbacks);

  return (
    <>
      <VortexTabs
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as YardDockGateTabId)}
        tabs={[
          { id: 'gate-access', label: 'Bitácora de Caseta', badge: gateLogs.length },
          { id: 'docks-bays', label: 'Rampas & Andenes', badge: dockBays.length },
          { id: 'security-seals', label: 'Sellos Fiscales SAT / CBP', badge: seals.length },
          { id: 'maneuvers', label: 'Maniobras Internas', badge: maneuvers.length },
          { id: 'tool-inspections', label: 'Checklist de Caseta', badge: toolInspections.length }
        ]}
      />

      {loading ? (
        <div className="flex justify-center items-center py-20">
          <VortexSpinner />
        </div>
      ) : (
        <>
          {activeTab === 'gate-access' && (
            <VortexBlockShell
              businessRulesKey="fleet"
              title="Registro de Entradas y Salidas de Unidades en Caseta"
              headerExtra={
                <div className="flex items-center gap-3">
                  <div className="w-64">
                    <VortexInput
                      type="text"
                      placeholder={t('Buscar por folio, tracto u operador...')}
                      value={searchTerm}
                      onChange={(val) => setSearchTerm(val)}
                      leadingIcon={Search}
                      size="sm"
                    />
                  </div>

                  <VortexButton
                    variant="secondary"
                    icon={ArrowRightCircle}
                    onClick={() => {
                      setGateMovementType(1);
                      setShowGateModal(true);
                    }}
                  >
                    Registrar Salida
                  </VortexButton>
                  <VortexButton
                    variant="primary"
                    icon={DoorOpen}
                    onClick={() => {
                      setGateMovementType(0);
                      setShowGateModal(true);
                    }}
                  >
                    Registrar Entrada
                  </VortexButton>
                </div>
              }
            >
              {filteredGateLogs.length === 0 ? (
                <VortexEmptyState
                  title="Sin movimientos de caseta registrados"
                  description="No se han registrado accesos ni salidas de unidades para este patio."
                  actionLabel="Registrar Primer Acceso"
                  onAction={() => setShowGateModal(true)}
                />
              ) : (
                <VortexDataTable columns={gateColumns} data={filteredGateLogs} rowKey="id" />
              )}
            </VortexBlockShell>
          )}

          {activeTab === 'docks-bays' && (
            <div className="space-y-6">
              <VortexBlockShell
                title={t('Configuración y Estado de Andenes y Rampas')}
                headerExtra={
                  <div className="flex items-center gap-2">
                    <VortexButton
                      variant="secondary"
                      icon={Clock}
                      onClick={() => setShowDemurrageModal(true)}
                    >
                      Registrar Demora
                    </VortexButton>
                    <VortexButton
                      variant="primary"
                      icon={Plus}
                      onClick={() => setShowBayModal(true)}
                    >
                      Nuevo Andén
                    </VortexButton>
                  </div>
                }
              >
                {dockBays.length === 0 ? (
                  <VortexEmptyState
                    title={t('No hay andenes configurados')}
                    description="Configure las bahías y rampas hidráulicas para la asignación de maniobras."
                    actionLabel="Configurar Andén"
                    onAction={() => setShowBayModal(true)}
                  />
                ) : (
                  <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                    {dockBays.map((bay) => (
                      <div
                        key={bay.id}
                        className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] hover:border-[var(--vtx-accentPrimary)] transition-all shadow-sm space-y-3"
                      >
                        <div className="flex items-center justify-between">
                          <span className="font-bold text-base text-[var(--vtx-textPrimary)]">
                            {bay.bayNumber}
                          </span>
                          <VortexStatusBadge
                            status={
                              bay.status === 'DISPONIBLE'
                                ? 'APROBADO'
                                : bay.status === 'EN_MANIOBRA'
                                ? 'ALERTA'
                                : 'PENDIENTE'
                            }
                          />
                        </div>

                        <div className="text-xs text-[var(--vtx-textMuted)] space-y-1">
                          <div>{t('Tipo:')} <span className="font-medium text-[var(--vtx-textPrimary)]">{bay.dockType}</span></div>
                          <div>Sección: <span className="font-medium text-[var(--vtx-textPrimary)]">{bay.section}</span></div>
                        </div>

                        {bay.currentUnitNumber ? (
                          <div className="p-2.5 rounded-lg bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] text-xs space-y-1">
                            <div className="font-semibold text-[var(--vtx-accentPrimary)]">Unidad Asignada: {bay.currentUnitNumber}</div>
                            {bay.currentTrailerNumber && <div>{t('Remolque:')} {bay.currentTrailerNumber}</div>}
                            {bay.occupiedSinceUtc && (
                              <div className="text-[var(--vtx-textMuted)] flex items-center gap-1">
                                <Clock className="w-3 h-3" />
                                Ocupado desde: {new Date(bay.occupiedSinceUtc).toLocaleTimeString()}
                              </div>
                            )}
                          </div>
                        ) : (
                          <div className="text-xs text-[var(--vtx-textMuted)] italic">
                            Andén despejado y listo para asignación.
                          </div>
                        )}
                      </div>
                    ))}
                  </div>
                )}
              </VortexBlockShell>

              <VortexBlockShell title="Semáforo de Demoras y Tiempos de Ciclo en Andén">
                {demurrages.length === 0 ? (
                  <div className="text-center py-8 text-sm text-[var(--vtx-textMuted)]">
                    No se han registrado incidencias de demora en andén.
                  </div>
                ) : (
                  <VortexDataTable columns={demurrageColumns} data={demurrages} rowKey="id" />
                )}
              </VortexBlockShell>
            </div>
          )}

          {activeTab === 'security-seals' && (
            <VortexBlockShell
              title={t('Auditoría de Sellos Fiscales y Candados Aduanales SAT / CBP')}
              headerExtra={
                <VortexButton
                  variant="primary"
                  icon={ShieldCheck}
                  onClick={() => setShowSealModal(true)}
                >
                  Registrar Sello
                </VortexButton>
              }
            >
              {seals.length === 0 ? (
                <VortexEmptyState
                  title="No hay sellos fiscales registrados"
                  description="Registre la inspección de sellos de botella y candados fiscales al ingresar o salir de caseta."
                  actionLabel="Registrar Inspección de Sello"
                  onAction={() => setShowSealModal(true)}
                />
              ) : (
                <VortexDataTable columns={sealColumns} data={seals} rowKey="id" />
              )}
            </VortexBlockShell>
          )}

          {activeTab === 'maneuvers' && (
            <VortexBlockShell
              title={t('Asignación y Seguimiento de Maniobras de Patio')}
              headerExtra={
                <VortexButton
                  variant="primary"
                  icon={Plus}
                  onClick={() => setShowManeuverModal(true)}
                >
                  Nueva Maniobra
                </VortexButton>
              }
            >
              {maneuvers.length === 0 ? (
                <VortexEmptyState
                  title={t('No hay maniobras programadas')}
                  description="Asigne desenganches, acomodos y trasvases en patio."
                  actionLabel="Asignar Maniobra"
                  onAction={() => setShowManeuverModal(true)}
                />
              ) : (
                <VortexDataTable columns={maneuverColumns} data={maneuvers} rowKey="id" />
              )}
            </VortexBlockShell>
          )}

          {activeTab === 'tool-inspections' && (
            <VortexBlockShell
              title={t('Inspección Física y Checklist de Equipamiento en Caseta')}
              headerExtra={
                <VortexButton
                  variant="primary"
                  icon={ShieldCheck}
                  onClick={() => setShowToolModal(true)}
                >
                  Nuevo Checklist
                </VortexButton>
              }
            >
              {toolInspections.length === 0 ? (
                <VortexEmptyState
                  title="Sin inspecciones de equipo"
                  description="Verifique lonas, cadenas, extintores y triángulos reflejantes para autorización de salida."
                  actionLabel="Realizar Checklist"
                  onAction={() => setShowToolModal(true)}
                />
              ) : (
                <VortexDataTable columns={toolColumns} data={toolInspections} rowKey="id" />
              )}
            </VortexBlockShell>
          )}
        </>
      )}
    </>
  );
};
