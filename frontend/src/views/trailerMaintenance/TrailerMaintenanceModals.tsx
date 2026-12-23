import React from 'react';
import { useTrailerMaintenanceState } from './useTrailerMaintenanceState';
import { useTrailerMaintenanceOperations } from './useTrailerMaintenanceOperations';
import { TrailerMaintenanceEquipmentModals } from './TrailerMaintenanceEquipmentModals';
import { TrailerMaintenanceOrderModals } from './TrailerMaintenanceOrderModals';
import { TrailerMaintenanceTelemetryModals } from './TrailerMaintenanceTelemetryModals';

interface TrailerMaintenanceModalsProps {
  state: ReturnType<typeof useTrailerMaintenanceState>;
  operations: ReturnType<typeof useTrailerMaintenanceOperations>;
}

export const TrailerMaintenanceModals: React.FC<TrailerMaintenanceModalsProps> = ({ state, operations }) => {
  return (
    <>
      <TrailerMaintenanceEquipmentModals
        showCreateEquipmentModal={state.showCreateEquipmentModal}
        showCouplingModal={state.showCouplingModal}
        equipments={state.equipments}
        loading={state.loading}
        newEquipmentForm={state.newEquipmentForm}
        newCouplingForm={state.newCouplingForm}
        onCloseCreateEquipment={() => state.setShowCreateEquipmentModal(false)}
        onCloseCoupling={() => state.setShowCouplingModal(false)}
        onChangeEquipmentForm={state.setNewEquipmentForm}
        onChangeCouplingForm={state.setNewCouplingForm}
        onSubmitCreateEquipment={operations.handleCreateEquipment}
        onSubmitCoupleDolly={operations.handleCoupleDolly}
      />

      <TrailerMaintenanceOrderModals
        showCreateOrderModal={state.showCreateOrderModal}
        showAddTaskModal={state.showAddTaskModal}
        selectedEquipment={state.selectedEquipment}
        selectedOrder={state.selectedOrder}
        loading={state.loading}
        newOrderForm={state.newOrderForm}
        newTaskForm={state.newTaskForm}
        onCloseCreateOrder={() => state.setShowCreateOrderModal(false)}
        onCloseAddTask={() => state.setShowAddTaskModal(false)}
        onChangeOrderForm={state.setNewOrderForm}
        onChangeTaskForm={state.setNewTaskForm}
        onSubmitCreateOrder={operations.handleCreateOrder}
        onSubmitAddTask={operations.handleAddTask}
      />

      <TrailerMaintenanceTelemetryModals
        showTelemetryModal={state.showTelemetryModal}
        showInspectionModal={state.showInspectionModal}
        selectedEquipment={state.selectedEquipment}
        loading={state.loading}
        newTelemetryForm={state.newTelemetryForm}
        newInspectionForm={state.newInspectionForm}
        onCloseTelemetry={() => state.setShowTelemetryModal(false)}
        onCloseInspection={() => state.setShowInspectionModal(false)}
        onChangeTelemetryForm={state.setNewTelemetryForm}
        onChangeInspectionForm={state.setNewInspectionForm}
        onSubmitTelemetry={operations.handleRecordTelemetry}
        onSubmitInspection={operations.handleCreateInspection}
      />
    </>
  );
};
