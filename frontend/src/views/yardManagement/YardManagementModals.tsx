import React from 'react';
import { YardManagementState } from './useYardManagementState';
import { YardManagementOperations } from './useYardManagementOperations';
import { YardManagementTerminalSlotModals } from './YardManagementTerminalSlotModals';
import { YardManagementMoveVoucherModals } from './YardManagementMoveVoucherModals';

interface YardManagementModalsProps {
  state: YardManagementState;
  operations: YardManagementOperations;
}

export const YardManagementModals: React.FC<YardManagementModalsProps> = ({ state, operations }) => {
  return (
    <>
      <YardManagementTerminalSlotModals state={state} operations={operations} />
      <YardManagementMoveVoucherModals state={state} operations={operations} />
    </>
  );
};
