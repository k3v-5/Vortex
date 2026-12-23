import React, { useEffect } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTabs,
 useVortexI18n, } from '../components/vortex';
import {
  useTrailerMaintenanceState,
  useTrailerMaintenanceOperations,
  TrailerMaintenanceSummaryCards,
  TrailerMaintenanceTabs,
  TrailerMaintenanceModals,
} from './trailerMaintenance';

export const TrailerMaintenanceView: React.FC = () => {
  const { t } = useVortexI18n();
  const state = useTrailerMaintenanceState();
  const operations = useTrailerMaintenanceOperations(state);

  useEffect(() => {
    operations.loadData();
  }, [state.filterType, state.filterStatus]);

  return (
    <VortexBlockShell
      blockId="blk-trailermaintenance"
      code="FLT-23"
      title={t('Mantenimiento de Remolques, Dollys y Termógrafos')}
      subtitle="Operaciones de Flota y Taller · Equipos de Arrastre, Acoplamientos Full NOM-035, Cadena de Frío y Certificación Seguridad"
      businessRulesKey="Fleet.TrailerMaintenance"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        <div className="flex flex-wrap items-center justify-between gap-4 border-b border-[var(--vtx-borderStrong)] pb-5">
          <div>
            <div className="flex items-center gap-3">
              <span className="text-3xl">🚛</span>
              <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)] tracking-tight">
                
                {t('Mantenimiento de Remolques, Dollys y Termógrafos')}
              </h1>
              <span className="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                NOM-035 & Seguridad
              </span>
            </div>
            <p className="text-sm text-[var(--vtx-textMuted)] mt-1">
              Gestión y mantenimiento integral de equipos de arrastre, acoplamientos Full, control de termógrafos de frío y calibración.
            </p>
          </div>
        </div>

        {state.error && (
          <div className="p-4 rounded-xl bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] text-sm flex items-center justify-between">
            <span>⚠️ {state.error}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setError(null)}>✕</VortexButton>
          </div>
        )}
        {state.successMsg && (
          <div className="p-4 rounded-xl bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] text-sm flex items-center justify-between">
            <span>✅ {state.successMsg}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setSuccessMsg(null)}>✕</VortexButton>
          </div>
        )}

        <TrailerMaintenanceSummaryCards kpis={state.kpis} />

        <VortexTabs
          activeTab={state.activeTab}
          onChange={(tabId) => state.setActiveTab(tabId as any)}
          tabs={[
            { id: 'catalogo', label: `Catálogo de Arrastre (${state.equipments.length})` },
            { id: 'couplings', label: `Acoplamiento Dollys & Full (${state.couplings.length})` },
            { id: 'orders', label: `Órdenes de Mantenimiento (${state.orders.length})` },
            { id: 'telemetry', label: `Telemetría de Frío & Termógrafo (${state.telemetryLogs.length})` },
            { id: 'inspections', label: `Inspecciones NOM-035 & Seguridad (${state.inspections.length})` },
          ]}
        />

        <div className="flex flex-wrap items-center justify-between gap-4">
          <div className="flex items-center gap-3 flex-1 max-w-2xl">
            <div className="flex-1">
              <VortexInput
                placeholder={t('Buscar por código, marca, placas o patio...')}
                value={state.searchTerm}
                onChange={(val) => state.setSearchTerm(val)}
                onKeyDown={(e) => e.key === 'Enter' && operations.loadData()}
              />
            </div>
            <VortexButton variant="secondary" size="sm" onClick={operations.loadData}>
              🔍
            </VortexButton>
            <div className="w-48">
              <VortexSelect
                value={state.filterType}
                onChange={(val) => state.setFilterType(val)}
                options={[
                  { value: 'all', label: 'Todos los Equipos' },
                  { value: 'DryVan53', label: "Cajas Secas 53'" },
                  { value: 'ReeferVan53', label: "Cajas Refrigeradas 53'" },
                  { value: 'Flatbed', label: 'Plataformas' },
                  { value: 'DollyTandemAxle', label: 'Dollys Tándem' },
                  { value: 'DollySingleAxle', label: 'Dollys 1 Eje' },
                ]}
              />
            </div>
            <div className="w-48">
              <VortexSelect
                value={state.filterStatus}
                onChange={(val) => state.setFilterStatus(val)}
                options={[
                  { value: 'all', label: 'Todos los Estatus' },
                  { value: 'Available', label: 'Disponible' },
                  { value: 'AssignedInTransit', label: 'En Tránsito' },
                  { value: 'InWorkshopMaintenance', label: 'En Taller' },
                  { value: 'ScheduledPreventive', label: 'Mtto Programado' },
                  { value: 'CoupledInFull', label: 'Acoplado en Full' },
                  { value: 'OutOfService', label: 'Fuera de Servicio' },
                ]}
              />
            </div>
          </div>

          <div className="flex items-center gap-3">
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setShowCreateEquipmentModal(true)}
            >
              ➕ Nuevo Equipo
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => state.setShowCouplingModal(true)}
            >
              🔗 Acoplar Dolly
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              disabled={!state.selectedEquipment}
              onClick={() => {
                if (state.selectedEquipment) {
                  state.setShowCreateOrderModal(true);
                }
              }}
            >
              🛠️ Crear Orden Taller
            </VortexButton>
          </div>
        </div>

        <TrailerMaintenanceTabs
          activeTab={state.activeTab}
          equipments={state.equipments}
          selectedEquipment={state.selectedEquipment}
          couplings={state.couplings}
          orders={state.orders}
          selectedOrder={state.selectedOrder}
          orderTasks={state.orderTasks}
          telemetryLogs={state.telemetryLogs}
          inspections={state.inspections}
          onSelectEquipment={operations.selectEquipment}
          onSelectOrder={operations.selectOrder}
          onDecouple={operations.handleDecouple}
          onOpenCouplingModal={() => state.setShowCouplingModal(true)}
          onOpenAddTaskModal={() => state.setShowAddTaskModal(true)}
          onOpenInspectionModal={() => {
            if (state.selectedEquipment) {
              state.setNewInspectionForm((prev) => ({ ...prev, equipmentId: state.selectedEquipment!.id }));
              state.setShowInspectionModal(true);
            }
          }}
          onOpenTelemetryModal={() => {
            if (state.selectedEquipment) {
              state.setNewTelemetryForm((prev) => ({
                ...prev,
                equipmentId: state.selectedEquipment!.id,
                setPointTemperatureCelsius: state.selectedEquipment!.targetSetPointTemperatureCelsius,
              }));
              state.setShowTelemetryModal(true);
            }
          }}
          onCertifyOrder={operations.handleCertifyOrder}
          onCompleteTask={operations.handleCompleteTask}
        />

        <TrailerMaintenanceModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};

export default TrailerMaintenanceView;
