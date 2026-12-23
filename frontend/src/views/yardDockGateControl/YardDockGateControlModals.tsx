import React from 'react';
import { YardDockGateControlState } from './useYardDockGateControlState';
import { YardDockGateControlFacilityModals } from './YardDockGateControlFacilityModals';
import { YardDockGateControlInspectionModals } from './YardDockGateControlInspectionModals';

interface Props {
  state: YardDockGateControlState;
  operations: {
    handleCreateLocation: (e: React.FormEvent) => Promise<void>;
    handleConfigureBay: (e: React.FormEvent) => Promise<void>;
    handleRegisterGateAccess: (e: React.FormEvent) => Promise<void>;
    handleCreateManeuver: (e: React.FormEvent) => Promise<void>;
    handleRegisterSeal: (e: React.FormEvent) => Promise<void>;
    handleAuditSeal: (e: React.FormEvent) => Promise<void>;
    handleRecordDemurrage: (e: React.FormEvent) => Promise<void>;
    handleRegisterTool: (e: React.FormEvent) => Promise<void>;
  };
}

export const YardDockGateControlModals: React.FC<Props> = ({ state, operations }) => {
  return (
    <>
      <YardDockGateControlFacilityModals state={state} operations={operations} />
      <YardDockGateControlInspectionModals state={state} operations={operations} />
    </>
  );
};
