import React, { useState } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexSpinner, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { RotateCw } from 'lucide-react';
import { WorkshopExternalTabId, WorkshopExternalServicesViewProps } from './types';
import { useWorkshopExternalData } from './useWorkshopExternalData';
import { useWorkshopExternalOperations } from './useWorkshopExternalOperations';
import { useWorkshopExternalColumns } from './workshopExternalColumns';
import { WorkshopExternalSummaryCards } from './WorkshopExternalSummaryCards';
import { WorkshopExternalTabs } from './WorkshopExternalTabs';
import { WorkshopExternalModals } from './WorkshopExternalModals';

const serviceCategoryOptions = [
  { value: 'SISTEMA_FRENOS', label: 'Sistema de Frenos' },
  { value: 'MOTOR_DIESEL', label: 'Motor Diésel' },
  { value: 'TRANSMISION', label: 'Transmisión' },
  { value: 'SISTEMA_ELECTRICO', label: 'Sistema Eléctrico' },
  { value: 'SUSPENSION', label: 'Suspensión y Ejes' },
  { value: 'SISTEMA_ENFRIAMIENTO', label: 'Sistema de Enfriamiento' },
  { value: 'NEUMATICOS', label: 'Neumáticos' },
];

export const WorkshopExternalServicesView: React.FC<WorkshopExternalServicesViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const [activeTab, setActiveTab] = useState<WorkshopExternalTabId>('externalOrders');

  const {
    selectedCompanyId,
    setSelectedCompanyId,
    companyOptions,
    loading,
    feedbackMessage,
    showNotification,
    dashboard,
    filteredOrders,
    appointments,
    preventativeSchedules,
    maintenanceTasks,
    taskSupplies,
    selectedTaskIdForSupplies,
    statusFilter,
    setStatusFilter,
    searchTerm,
    setSearchTerm,
    systemCodeFilter,
    setSystemCodeFilter,
    loadAllData,
    handleSelectTaskForSupplies,
  } = useWorkshopExternalData(companyId);

  const ops = useWorkshopExternalOperations({
    loadAllData,
    showNotification,
    handleSelectTaskForSupplies,
    selectedTaskIdForSupplies,
  });

  const {
    orderColumns,
    appointmentColumns,
    preventativeColumns,
    taskColumns,
    supplyColumns,
  } = useWorkshopExternalColumns({
    onAuthorizeOrder: (order) => {
      ops.setSelectedOrderForAction(order);
      ops.setAuthOrderForm({
        workOrderId: order.id,
        approvedBudgetMxn: order.authorizedBudgetMxn,
        authorizedByUsername: '',
        comments: '',
      });
      ops.setShowAuthOrderModal(true);
    },
    onCompleteOrder: (order) => {
      ops.setSelectedOrderForAction(order);
      ops.setCompleteOrderForm({
        workOrderId: order.id,
        actualCostMxn: order.authorizedBudgetMxn,
        invoiceUuid: '',
        receivedByUsername: '',
        completionSummary: '',
      });
      ops.setShowCompleteOrderModal(true);
    },
    onConfirmAppt: (appt) => {
      ops.setSelectedApptForAction(appt);
      ops.setConfirmApptForm({
        appointmentId: appt.id,
        confirmedByUsername: '',
        confirmationNotes: '',
      });
      ops.setShowConfirmApptModal(true);
    },
    onReceiveUnit: (appt) => {
      ops.setSelectedApptForAction(appt);
      ops.setReceiveUnitForm({
        appointmentId: appt.id,
        receivedByMechanicUsername: '',
        associatedWorkOrderId: undefined,
      });
      ops.setShowReceiveUnitModal(true);
    },
    onUpdateOdometer: (sched) => {
      ops.setSelectedScheduleForOdometer(sched);
      ops.setUpdateOdometerForm({
        scheduleId: sched.id,
        currentOdometerKm: sched.currentOdometerKm,
      });
      ops.setShowUpdateOdometerModal(true);
    },
    onSelectTaskForSupplies: (taskId) => {
      handleSelectTaskForSupplies(taskId);
      setActiveTab('supplies');
    },
  });

  return (
    <PermissionGuard screenKey="Workshop.ExternalrepairworkorderManagement">
      <VortexBlockShell
        blockId="blk-workshopexternalservices"
        code="WRK-02"
        title="Servicios Externos de Taller y Mantenimiento"
        businessRulesKey="Workshop.WorkshopExternalServices"
      >
        <div className="space-y-6">
          <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
            <div className="flex items-center gap-3">
              <label htmlFor="company-select" className="text-sm font-semibold text-[var(--vtx-textSecondary)]">
                
                {t('Empresa:')}
              </label>
              <div className="w-72">
                <VortexSelect
                  id="company-select"
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => setSelectedCompanyId(Number(val))}
                  options={companyOptions}
                />
              </div>
            </div>
            <div className="flex items-center gap-3">
              {loading && <VortexSpinner size="sm" />}
              <VortexButton
                variant="secondary"
                size="sm"
                icon={RotateCw}
                onClick={loadAllData}
                loading={loading} disabled={loading}
              >
                
                {t('Actualizar')}
              </VortexButton>
            </div>
          </div>

          {feedbackMessage && (
            <div
              className={`p-4 rounded-lg text-sm font-medium ${
                feedbackMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
              }`}
            >
              {feedbackMessage.text}
            </div>
          )}

          <WorkshopExternalSummaryCards dashboard={dashboard} />

          <WorkshopExternalTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            filteredOrders={filteredOrders}
            appointments={appointments}
            preventativeSchedules={preventativeSchedules}
            maintenanceTasks={maintenanceTasks}
            taskSupplies={taskSupplies}
            orderColumns={orderColumns}
            appointmentColumns={appointmentColumns}
            preventativeColumns={preventativeColumns}
            taskColumns={taskColumns}
            supplyColumns={supplyColumns}
            statusFilter={statusFilter}
            setStatusFilter={setStatusFilter}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            systemCodeFilter={systemCodeFilter}
            setSystemCodeFilter={setSystemCodeFilter}
            selectedTaskIdForSupplies={selectedTaskIdForSupplies}
            setShowCreateOrderModal={ops.setShowCreateOrderModal}
            setShowCreateApptModal={ops.setShowCreateApptModal}
            setShowCreateScheduleModal={ops.setShowCreateScheduleModal}
            setShowCreateTaskModal={ops.setShowCreateTaskModal}
            setShowCreateSupplyModal={ops.setShowCreateSupplyModal}
          />

          <WorkshopExternalModals
            showCreateOrderModal={ops.showCreateOrderModal}
            setShowCreateOrderModal={ops.setShowCreateOrderModal}
            createOrderForm={ops.createOrderForm}
            setCreateOrderForm={ops.setCreateOrderForm}
            handleCreateOrder={ops.handleCreateOrder}
            serviceCategoryOptions={serviceCategoryOptions}
            showAuthOrderModal={ops.showAuthOrderModal}
            setShowAuthOrderModal={ops.setShowAuthOrderModal}
            selectedOrderForAction={ops.selectedOrderForAction}
            authOrderForm={ops.authOrderForm}
            setAuthOrderForm={ops.setAuthOrderForm}
            handleAuthorizeOrder={ops.handleAuthorizeOrder}
            showCompleteOrderModal={ops.showCompleteOrderModal}
            setShowCompleteOrderModal={ops.setShowCompleteOrderModal}
            completeOrderForm={ops.completeOrderForm}
            setCompleteOrderForm={ops.setCompleteOrderForm}
            handleCompleteOrder={ops.handleCompleteOrder}
            showCreateApptModal={ops.showCreateApptModal}
            setShowCreateApptModal={ops.setShowCreateApptModal}
            createApptForm={ops.createApptForm}
            setCreateApptForm={ops.setCreateApptForm}
            handleCreateAppt={ops.handleCreateAppt}
            showConfirmApptModal={ops.showConfirmApptModal}
            setShowConfirmApptModal={ops.setShowConfirmApptModal}
            selectedApptForAction={ops.selectedApptForAction}
            confirmApptForm={ops.confirmApptForm}
            setConfirmApptForm={ops.setConfirmApptForm}
            handleConfirmAppt={ops.handleConfirmAppt}
            showReceiveUnitModal={ops.showReceiveUnitModal}
            setShowReceiveUnitModal={ops.setShowReceiveUnitModal}
            receiveUnitForm={ops.receiveUnitForm}
            setReceiveUnitForm={ops.setReceiveUnitForm}
            handleReceiveUnit={ops.handleReceiveUnit}
            showCreateScheduleModal={ops.showCreateScheduleModal}
            setShowCreateScheduleModal={ops.setShowCreateScheduleModal}
            createScheduleForm={ops.createScheduleForm}
            setCreateScheduleForm={ops.setCreateScheduleForm}
            handleCreateSchedule={ops.handleCreateSchedule}
            showUpdateOdometerModal={ops.showUpdateOdometerModal}
            setShowUpdateOdometerModal={ops.setShowUpdateOdometerModal}
            selectedScheduleForOdometer={ops.selectedScheduleForOdometer}
            updateOdometerForm={ops.updateOdometerForm}
            setUpdateOdometerForm={ops.setUpdateOdometerForm}
            handleUpdateOdometer={ops.handleUpdateOdometer}
            showCreateTaskModal={ops.showCreateTaskModal}
            setShowCreateTaskModal={ops.setShowCreateTaskModal}
            createTaskForm={ops.createTaskForm}
            setCreateTaskForm={ops.setCreateTaskForm}
            handleCreateTask={ops.handleCreateTask}
            systemCodeOptions={serviceCategoryOptions}
            showCreateSupplyModal={ops.showCreateSupplyModal}
            setShowCreateSupplyModal={ops.setShowCreateSupplyModal}
            createSupplyForm={ops.createSupplyForm}
            setCreateSupplyForm={ops.setCreateSupplyForm}
            handleCreateSupply={ops.handleCreateSupply}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
