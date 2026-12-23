import React from 'react';
import { VortexDataTableColumn } from '../../components/vortex';
import { WarehouseInventoryState } from './useWarehouseInventoryState';
import { WarehouseInventoryStoreModals } from './WarehouseInventoryStoreModals';
import { WarehouseInventoryMovementModals } from './WarehouseInventoryMovementModals';
import { WarehouseInventoryDocModals } from './WarehouseInventoryDocModals';
import { WarehouseInventoryAuditModals } from './WarehouseInventoryAuditModals';

interface WarehouseInventoryModalsProps {
  state: WarehouseInventoryState;
  reconcileColumns: VortexDataTableColumn<any>[];
  operations: {
    handleRegisterExpressIssue: (e: React.FormEvent) => Promise<void>;
    handleCreateTransfer: (e: React.FormEvent) => Promise<void>;
    handleConfirmTransferSubmit: (e: React.FormEvent) => Promise<void>;
    handleScheduleCyclicAudit: (e: React.FormEvent) => Promise<void>;
    handleCreateStore: (e: React.FormEvent) => Promise<void>;
    handleCreateStockItem: (e: React.FormEvent) => Promise<void>;
    handleCreateInbound: (e: React.FormEvent) => Promise<void>;
    handleCreateOutbound: (e: React.FormEvent) => Promise<void>;
    handleCreateAudit: (e: React.FormEvent) => Promise<void>;
    handleReconcileSubmit: (e: React.FormEvent) => Promise<void>;
  };
}

export const WarehouseInventoryModals: React.FC<WarehouseInventoryModalsProps> = ({
  state,
  reconcileColumns,
  operations,
}) => {
  return (
    <>
      <WarehouseInventoryStoreModals
        state={state}
        handleCreateStore={operations.handleCreateStore}
        handleCreateStockItem={operations.handleCreateStockItem}
      />
      <WarehouseInventoryMovementModals
        state={state}
        handleRegisterExpressIssue={operations.handleRegisterExpressIssue}
        handleCreateTransfer={operations.handleCreateTransfer}
        handleConfirmTransferSubmit={operations.handleConfirmTransferSubmit}
      />
      <WarehouseInventoryDocModals
        state={state}
        handleCreateInbound={operations.handleCreateInbound}
        handleCreateOutbound={operations.handleCreateOutbound}
      />
      <WarehouseInventoryAuditModals
        state={state}
        reconcileColumns={reconcileColumns}
        handleCreateAudit={operations.handleCreateAudit}
        handleScheduleCyclicAudit={operations.handleScheduleCyclicAudit}
        handleReconcileSubmit={operations.handleReconcileSubmit}
      />
    </>
  );
};
