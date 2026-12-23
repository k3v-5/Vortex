import React from 'react';
import {
  Calendar,
  Wrench,
  Layers,
  AlertTriangle,
  Receipt,
  Search,
  Plus,
} from 'lucide-react';
import {
  PreventiveServiceForecastDto,
  WorkshopAppointmentDto,
  WorkshopNoticeOfFaultDto,
  PreventivePlanDto,
  VehiclePreventiveAssignmentDto,
  MechanicalSystemDto,
  PreventiveClassificationDto,
  MaintenanceBillableOrderDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexTabs,
  VortexEnterpriseDataGrid,
  VortexDataGridColumn,
  VortexCopyChip,
  VortexStatusBadge,
  VortexSpinner, useVortexI18n,
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { FleetPreventivePlanTab } from './FleetPreventivePlanTab';
import { FleetPreventiveSystemsTab } from './FleetPreventiveSystemsTab';
import { FleetPreventiveBillingTab } from './FleetPreventiveBillingTab';

interface FleetPreventiveTabsProps {
  activeTab: string;
  setActiveTab: (tab: string) => void;
  loading: boolean;
  forecasts: PreventiveServiceForecastDto[];
  forecastColumns: VortexDataGridColumn<PreventiveServiceForecastDto>[];
  appointments: WorkshopAppointmentDto[];
  plans: PreventivePlanDto[];
  selectedPlan: PreventivePlanDto | null;
  planColumns: VortexDataGridColumn<PreventivePlanDto>[];
  assignments: VehiclePreventiveAssignmentDto[];
  systems: MechanicalSystemDto[];
  classifications: PreventiveClassificationDto[];
  faultNotices: WorkshopNoticeOfFaultDto[];
  faultColumns: VortexDataGridColumn<WorkshopNoticeOfFaultDto>[];
  billableOrders: MaintenanceBillableOrderDto[];
  selectedBillableOrder: MaintenanceBillableOrderDto | null;
  billableColumns: VortexDataGridColumn<MaintenanceBillableOrderDto>[];
  selectedBrowserClave: string;
  setSelectedBrowserClave: (clave: string) => void;
  companyId: number;
  onOpenPlanModal: () => void;
  onOpenAssignModal: (planId: number) => void;
  onOpenTaskModal: (planId: number) => void;
  onOpenSystemModal: () => void;
  onOpenClassificationModal: () => void;
  onOpenFaultModal: () => void;
  onOpenBillableOrderModal: () => void;
  onOpenAddPartModal: (orderId: number) => void;
}

export const FleetPreventiveTabs: React.FC<FleetPreventiveTabsProps> = ({
  activeTab,
  setActiveTab,
  loading,
  forecasts,
  forecastColumns,
  appointments,
  plans,
  selectedPlan,
  planColumns,
  assignments,
  systems,
  classifications,
  faultNotices,
  faultColumns,
  billableOrders,
  selectedBillableOrder,
  billableColumns,
  selectedBrowserClave,
  setSelectedBrowserClave,
  companyId,
  onOpenPlanModal,
  onOpenAssignModal,
  onOpenTaskModal,
  onOpenSystemModal,
  onOpenClassificationModal,
  onOpenFaultModal,
  onOpenBillableOrderModal,
  onOpenAddPartModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] overflow-hidden shadow-sm">
      <div className="p-4 border-b border-[var(--vtx-borderDefault)]">
        <VortexTabs
          tabs={[
            { id: 'forecasts', label: 'Pronóstico y Calendario', icon: Calendar },
            { id: 'plans', label: 'Planes y Asignación', icon: Wrench },
            { id: 'systems', label: 'Sistemas Mecánicos', icon: Layers },
            { id: 'faults', label: 'Avisos Previos e Incidencias', icon: AlertTriangle },
            { id: 'billing', label: 'Facturación y Refacciones', icon: Receipt },
            { id: 'browsers', label: 'Reportes y Consultas de Taller', icon: Search },
          ]}
          activeTab={activeTab}
          onChange={setActiveTab}
        />
      </div>

      <div className="p-4">
        {loading ? (
          <div className="flex justify-center items-center py-20">
            <VortexSpinner />
          </div>
        ) : (
          <>
            {activeTab === 'forecasts' && (
              <div className="space-y-6">
                <div>
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                    Monitoreo de Pronóstico Preventivo por Odómetro y Fechas
                  </h3>
                  <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                    Cálculo dinámico del vencimiento de rutinas preventivas contra tolerancias operativas de tráfico.
                  </p>
                  <div className="mt-4">
                    <VortexEnterpriseDataGrid
                      columns={forecastColumns}
                      data={forecasts}
                      rowKey="id"
                    />
                  </div>
                </div>

                <div className="pt-4 border-t border-[var(--vtx-borderDefault)]">
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                    Citas de Mantenimiento Preventivo Programadas en Taller
                  </h3>
                  <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5 mb-4">
                    Bahías de fosa y mecánicos líderes asignados para la ejecución de preventivos.
                  </p>
                  <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                    {appointments.map((apt) => (
                      <div
                        key={apt.id}
                        className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] space-y-2 text-xs"
                      >
                        <div className="flex justify-between items-center">
                          <VortexCopyChip value={apt.appointmentFolio} />
                          <VortexStatusBadge status="PENDING" labelOverride={apt.appointmentStatus} />
                        </div>
                        <div>
                          <span className="font-semibold text-[var(--vtx-textSecondary)]">{t('Unidad:')}</span>{' '}
                          <span className="font-bold text-[var(--vtx-semanticCryoText)]">{apt.economicNumber}</span>
                        </div>
                        <div className="text-[var(--vtx-textMuted)]">
                          <span className="font-semibold">Plan:</span> {apt.planTitle}
                        </div>
                        <div className="text-[var(--vtx-textMuted)]">
                          <span className="font-semibold">Taller:</span> {apt.workshopFacilityName} ({apt.assignedBaySlot})
                        </div>
                        <div className="text-[var(--vtx-textMuted)]">
                          <span className="font-semibold">Mecánico:</span> {apt.assignedLeadMechanic}
                        </div>
                        <div className="text-[var(--vtx-textMuted)]">
                          <span className="font-semibold">Horario:</span> {new Date(apt.scheduledStartUtc).toLocaleString('es-MX')}
                        </div>
                      </div>
                    ))}
                    {appointments.length === 0 && (
                      <div className="col-span-full py-8 text-center text-[var(--vtx-textMuted)] text-sm">
                        No hay citas de taller activas actualmente.
                      </div>
                    )}
                  </div>
                </div>
              </div>
            )}

            {activeTab === 'plans' && (
              <FleetPreventivePlanTab
                plans={plans}
                selectedPlan={selectedPlan}
                assignments={assignments}
                planColumns={planColumns}
                onOpenPlanModal={onOpenPlanModal}
                onOpenAssignModal={onOpenAssignModal}
                onOpenTaskModal={onOpenTaskModal}
              />
            )}

            {activeTab === 'systems' && (
              <FleetPreventiveSystemsTab
                systems={systems}
                classifications={classifications}
                onOpenSystemModal={onOpenSystemModal}
                onOpenClassificationModal={onOpenClassificationModal}
              />
            )}

            {activeTab === 'faults' && (
              <div className="space-y-4">
                <div className="flex justify-between items-center">
                  <div>
                    <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                      Avisos Previos e Incidencias en Ruta
                    </h3>
                    <p className="text-xs text-[var(--vtx-textMuted)]">Reportes de falla temprana emitidos por operadores y telemática satelital.</p>
                  </div>
                  <VortexButton
                    variant="primary"
                    size="sm"
                    onClick={onOpenFaultModal}
                  >
                    <Plus className="w-4 h-4 mr-1.5" />
                    Reportar Aviso de Falla
                  </VortexButton>
                </div>

                <VortexEnterpriseDataGrid
                  columns={faultColumns}
                  data={faultNotices}
                  rowKey="id"
                />
              </div>
            )}

            {activeTab === 'billing' && (
              <FleetPreventiveBillingTab
                billableOrders={billableOrders}
                selectedBillableOrder={selectedBillableOrder}
                billableColumns={billableColumns}
                onOpenBillableOrderModal={onOpenBillableOrderModal}
                onOpenAddPartModal={onOpenAddPartModal}
              />
            )}

            {activeTab === 'browsers' && (
              <div className="space-y-4">
                <div className="flex flex-wrap gap-2 pb-4 border-b border-[var(--vtx-borderDefault)]">
                  {[
                    { clave: 'brw-pronostico-preventivo-calendario', label: 'Pronóstico y Calendario' },
                    { clave: 'brw-reporte-preventivos', label: 'Reporte de Preventivos' },
                    { clave: 'brw-preventivo-fecha-kms', label: 'Preventivo Fecha y Kms' },
                    { clave: 'brw-configuracion-plantilla-orden-mtto', label: 'Plantillas de Órdenes' },
                    { clave: 'brw-ordenes-mtto-pendiente-facturar', label: 'Pendientes Facturar v1' },
                    { clave: 'brw-ordenes-mtto-pendiente-facturar-v2', label: 'Pendientes Facturar v2' },
                    { clave: 'brw-reporte-mtto-detallado', label: 'Reporte Mtto Detallado' },
                    { clave: 'brw-reporte-mtto-por-dia', label: 'Reporte Mtto por Día' },
                    { clave: 'brw-reporte-mtto-por-unidad', label: 'Reporte Mtto por Unidad' },
                    { clave: 'brw-detalle-refacciones-asociadas', label: 'Detalle Refacciones' },
                    { clave: 'brw-incidencias-aviso-previo', label: 'Avisos Previos de Incidencias' },
                    { clave: 'brw-mtto-sistema', label: 'Sistemas Mecánicos' },
                  ].map((b) => (
                    <VortexButton
                      key={b.clave}
                      variant={selectedBrowserClave === b.clave ? 'primary' : 'secondary'}
                      size="xs"
                      onClick={() => setSelectedBrowserClave(b.clave)}
                    >
                      {b.label}
                    </VortexButton>
                  ))}
                </div>

                <div className="mt-4">
                  <DynamicBrowserGrid browserKey={selectedBrowserClave} companyId={companyId} />
                </div>
              </div>
            )}
          </>
        )}
      </div>
    </div>
  );
};
