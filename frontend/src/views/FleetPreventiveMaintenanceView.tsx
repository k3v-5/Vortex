import React, { useEffect, useMemo } from 'react';
import { RefreshCw, CheckCircle } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { VortexButton, VortexBlockShell, useVortexI18n } from '../components/vortex';
import {
  useFleetPreventiveState,
  useFleetPreventiveOperations,
  getForecastColumns,
  getPlanColumns,
  getFaultColumns,
  getBillableColumns,
  FleetPreventiveSummaryCards,
  FleetPreventiveTabs,
  FleetPreventivePlanModals,
  FleetPreventiveAppointmentModals,
  FleetPreventiveBillingModals,
} from './fleetPreventiveMaintenance';

export interface FleetPreventiveMaintenanceViewProps {
  companyId?: number;
}

export const FleetPreventiveMaintenanceView: React.FC<FleetPreventiveMaintenanceViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const activeCompanyId = companyId || getActiveCompanyId();
  const state = useFleetPreventiveState();
  const ops = useFleetPreventiveOperations(state);

  useEffect(() => {
    ops.loadData();
  }, [activeCompanyId]);

  const forecastColumns = useMemo(
    () =>
      getForecastColumns(
        (row) => {
          state.setSelectedForecastForOdo(row);
          state.setNewOdometerKms(row.currentOdometerKms.toString());
          state.setShowOdometerModal(true);
        },
        (row) => {
          state.setAppointmentForm((prev) => ({
            ...prev,
            vehicleId: row.vehicleId,
            economicNumber: row.economicNumber,
            planId: row.planId,
          }));
          state.setShowAppointmentModal(true);
        }
      ),
    [state]
  );

  const planColumns = useMemo(
    () =>
      getPlanColumns((row) => {
        state.setSelectedPlan(row);
      }),
    [state]
  );

  const faultColumns = useMemo(() => getFaultColumns(), []);

  const billableColumns = useMemo(
    () =>
      getBillableColumns(
        (r) => {
          state.setSelectedBillableOrder(r);
          state.setPartForm((prev) => ({ ...prev, billableOrderId: r.id }));
          state.setShowAddPartModal(true);
        },
        (r) => {
          state.setSelectedBillableOrder(r);
          state.setSatFiscalUuidInput('');
          state.setShowBillOrderModal(true);
        }
      ),
    [state]
  );

  return (
    <VortexBlockShell
      blockId="blk-preventive-maintenance"
      code="WRK-03"
      title={t('Mantenimiento Preventivo Avanzado y Pronóstico de Taller')}
      subtitle="Taller y Mantenimiento · Calendario de Servicios, Pronóstico de Odómetro/Fechas, Matriz de Tareas y Facturación"
      businessRulesKey="Workshop.PreventiveMaintenance"
      showBusinessRules={true}
      headerExtra={
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={ops.loadData}
          loading={state.loading}
          icon={RefreshCw}
        >
          
          {t('Actualizar')}
        </VortexButton>
      }
    >
      <div className="p-4 space-y-6">
        {state.errorMessage && (
          <div className="p-4 rounded-lg bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] text-sm flex items-center justify-between">
            <span>{state.errorMessage}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setErrorMessage(null)}
              className="text-xs font-bold underline ml-4"
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        {state.successMessage && (
          <div className="p-4 rounded-lg bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] text-sm flex items-center justify-between">
            <div className="flex items-center gap-2">
              <CheckCircle className="w-4 h-4" />
              <span>{state.successMessage}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setSuccessMessage(null)}
              className="text-xs font-bold underline ml-4"
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <FleetPreventiveSummaryCards kpis={state.kpis} />

        <FleetPreventiveTabs
          activeTab={state.activeTab}
          setActiveTab={state.setActiveTab}
          loading={state.loading}
          forecasts={state.forecasts}
          forecastColumns={forecastColumns}
          appointments={state.appointments}
          plans={state.plans}
          selectedPlan={state.selectedPlan}
          planColumns={planColumns}
          assignments={state.assignments}
          systems={state.systems}
          classifications={state.classifications}
          faultNotices={state.faultNotices}
          faultColumns={faultColumns}
          billableOrders={state.billableOrders}
          selectedBillableOrder={state.selectedBillableOrder}
          billableColumns={billableColumns}
          selectedBrowserClave={state.selectedBrowserClave}
          setSelectedBrowserClave={state.setSelectedBrowserClave}
          companyId={activeCompanyId}
          onOpenPlanModal={() => state.setShowPlanModal(true)}
          onOpenAssignModal={(planId) => {
            state.setAssignForm((prev) => ({ ...prev, planId }));
            state.setShowAssignModal(true);
          }}
          onOpenTaskModal={(planId) => {
            state.setTaskForm((prev) => ({ ...prev, planId }));
            state.setShowTaskModal(true);
          }}
          onOpenSystemModal={() => state.setShowSystemModal(true)}
          onOpenClassificationModal={() => state.setShowClassificationModal(true)}
          onOpenFaultModal={() => state.setShowFaultModal(true)}
          onOpenBillableOrderModal={() => state.setShowBillableOrderModal(true)}
          onOpenAddPartModal={(orderId) => {
            state.setPartForm((prev) => ({ ...prev, billableOrderId: orderId }));
            state.setShowAddPartModal(true);
          }}
        />

        <FleetPreventivePlanModals
          actionLoading={state.actionLoading}
          showOdometerModal={state.showOdometerModal}
          setShowOdometerModal={state.setShowOdometerModal}
          selectedForecastForOdo={state.selectedForecastForOdo}
          newOdometerKms={state.newOdometerKms}
          setNewOdometerKms={state.setNewOdometerKms}
          handleUpdateOdometer={ops.handleUpdateOdometer}
          showPlanModal={state.showPlanModal}
          setShowPlanModal={state.setShowPlanModal}
          planForm={state.planForm}
          setPlanForm={state.setPlanForm}
          handleCreatePlan={ops.handleCreatePlan}
          showTaskModal={state.showTaskModal}
          setShowTaskModal={state.setShowTaskModal}
          taskForm={state.taskForm}
          setTaskForm={state.setTaskForm}
          handleAddTask={ops.handleAddTask}
          showAssignModal={state.showAssignModal}
          setShowAssignModal={state.setShowAssignModal}
          assignForm={state.assignForm}
          setAssignForm={state.setAssignForm}
          handleAssignVehicle={ops.handleAssignVehicle}
          showSystemModal={state.showSystemModal}
          setShowSystemModal={state.setShowSystemModal}
          systemForm={state.systemForm}
          setSystemForm={state.setSystemForm}
          handleCreateSystem={ops.handleCreateSystem}
          showClassificationModal={state.showClassificationModal}
          setShowClassificationModal={state.setShowClassificationModal}
          classificationForm={state.classificationForm}
          setClassificationForm={state.setClassificationForm}
          handleCreateClassification={ops.handleCreateClassification}
        />

        <FleetPreventiveAppointmentModals
          activeCompanyId={activeCompanyId}
          actionLoading={state.actionLoading}
          modalError={state.modalError}
          onClearError={state.clearModalError}
          showAppointmentModal={state.showAppointmentModal}
          setShowAppointmentModal={state.setShowAppointmentModal}
          appointmentForm={state.appointmentForm}
          setAppointmentForm={state.setAppointmentForm}
          handleScheduleAppointment={ops.handleScheduleAppointment}
          showFaultModal={state.showFaultModal}
          setShowFaultModal={state.setShowFaultModal}
          faultForm={state.faultForm}
          setFaultForm={state.setFaultForm}
          handleCreateFaultNotice={ops.handleCreateFaultNotice}
        />

        <FleetPreventiveBillingModals
          actionLoading={state.actionLoading}
          selectedBillableOrder={state.selectedBillableOrder}
          showBillableOrderModal={state.showBillableOrderModal}
          setShowBillableOrderModal={state.setShowBillableOrderModal}
          billableOrderForm={state.billableOrderForm}
          setBillableOrderForm={state.setBillableOrderForm}
          handleCreateBillableOrder={ops.handleCreateBillableOrder}
          showAddPartModal={state.showAddPartModal}
          setShowAddPartModal={state.setShowAddPartModal}
          partForm={state.partForm}
          setPartForm={state.setPartForm}
          handleAddPart={ops.handleAddPart}
          showBillOrderModal={state.showBillOrderModal}
          setShowBillOrderModal={state.setShowBillOrderModal}
          satFiscalUuidInput={state.satFiscalUuidInput}
          setSatFiscalUuidInput={state.setSatFiscalUuidInput}
          handleAuthorizeAndBill={ops.handleAuthorizeAndBill}
        />
      </div>
    </VortexBlockShell>
  );
};

export default FleetPreventiveMaintenanceView;
