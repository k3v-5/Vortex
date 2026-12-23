import React from 'react';
import type { WorkshopAndWarehouseFormsReturn } from './useWorkshopAndWarehouseForms';
import type { WorkshopAndWarehouseOperationsReturn } from './useWorkshopAndWarehouseOperations';
import { WorkOrderModals } from './WorkOrderModals';
import { RequisitionAndLaborModals } from './RequisitionAndLaborModals';
import { LocationAndKitModals } from './LocationAndKitModals';

interface WorkshopAndWarehouseModalsProps {
  forms: WorkshopAndWarehouseFormsReturn;
  operations: WorkshopAndWarehouseOperationsReturn;
}

export const WorkshopAndWarehouseModals: React.FC<WorkshopAndWarehouseModalsProps> = ({
  forms,
  operations,
}) => {
  return (
    <>
      <WorkOrderModals
        forms={forms}
        onCreateOrder={operations.handleCreateOrder}
        onCompleteOrder={operations.handleCompleteOrder}
      />
      <RequisitionAndLaborModals
        forms={forms}
        onRequestPart={operations.handleRequestPart}
        onRecordLabor={operations.handleRecordLabor}
      />
      <LocationAndKitModals
        forms={forms}
        onCreateLocation={operations.handleCreateLocation}
        onCreateProduct={operations.handleCreateProduct}
        onCreateKit={operations.handleCreateKit}
      />
    </>
  );
};
