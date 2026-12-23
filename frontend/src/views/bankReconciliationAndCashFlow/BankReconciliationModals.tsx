import React from 'react';
import {
  AutoMatchResult,
  BankReconciliationRecordItem,
  CreateBankReconciliationRecordPayload,
  CloseReconciliationPayload,
  CreateBankStatementItemPayload,
  CreateCashFlowForecastItemPayload,
  ManualMatchPayload,
} from '../../types/modular-engine';
import { BankReconciliationRecordModals } from './BankReconciliationRecordModals';
import { BankReconciliationMatchingModals } from './BankReconciliationMatchingModals';
import { BankReconciliationForecastModal } from './BankReconciliationForecastModal';

interface BankReconciliationModalsProps {
  tokens: any;
  loading: boolean;
  showCreateRecordModal: boolean;
  setShowCreateRecordModal: (s: boolean) => void;
  newRecord: CreateBankReconciliationRecordPayload;
  setNewRecord: React.Dispatch<React.SetStateAction<CreateBankReconciliationRecordPayload>>;
  handleCreateRecord: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;
  showDetailRecordModal: boolean;
  setShowDetailRecordModal: (s: boolean) => void;
  selectedRecord: BankReconciliationRecordItem | null;
  showCloseRecordModal: boolean;
  setShowCloseRecordModal: (s: boolean) => void;
  closePayload: CloseReconciliationPayload;
  setClosePayload: React.Dispatch<React.SetStateAction<CloseReconciliationPayload>>;
  handleCloseRecord: () => Promise<void>;
  showAutoMatchResultModal: boolean;
  setShowAutoMatchResultModal: (s: boolean) => void;
  autoMatchResult: AutoMatchResult | null;
  showCreateStatementModal: boolean;
  setShowCreateStatementModal: (s: boolean) => void;
  newStatement: CreateBankStatementItemPayload;
  setNewStatement: React.Dispatch<React.SetStateAction<CreateBankStatementItemPayload>>;
  handleCreateStatement: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;
  showManualMatchModal: boolean;
  setShowManualMatchModal: (s: boolean) => void;
  manualMatchTargetStmtId: number | null;
  manualMatchPayload: ManualMatchPayload;
  setManualMatchPayload: React.Dispatch<React.SetStateAction<ManualMatchPayload>>;
  handleManualMatchSubmit: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;
  showCreateForecastModal: boolean;
  setShowCreateForecastModal: (s: boolean) => void;
  newForecast: CreateCashFlowForecastItemPayload;
  setNewForecast: React.Dispatch<React.SetStateAction<CreateCashFlowForecastItemPayload>>;
  handleCreateForecast: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;
}

export const BankReconciliationModals: React.FC<BankReconciliationModalsProps> = (props) => {
  return (
    <>
      <BankReconciliationRecordModals
        tokens={props.tokens}
        loading={props.loading}
        showCreateRecordModal={props.showCreateRecordModal}
        setShowCreateRecordModal={props.setShowCreateRecordModal}
        newRecord={props.newRecord}
        setNewRecord={props.setNewRecord}
        handleCreateRecord={props.handleCreateRecord}
        showDetailRecordModal={props.showDetailRecordModal}
        setShowDetailRecordModal={props.setShowDetailRecordModal}
        selectedRecord={props.selectedRecord}
        showCloseRecordModal={props.showCloseRecordModal}
        setShowCloseRecordModal={props.setShowCloseRecordModal}
        closePayload={props.closePayload}
        setClosePayload={props.setClosePayload}
        handleCloseRecord={props.handleCloseRecord}
      />

      <BankReconciliationMatchingModals
        tokens={props.tokens}
        loading={props.loading}
        showAutoMatchResultModal={props.showAutoMatchResultModal}
        setShowAutoMatchResultModal={props.setShowAutoMatchResultModal}
        autoMatchResult={props.autoMatchResult}
        showCreateStatementModal={props.showCreateStatementModal}
        setShowCreateStatementModal={props.setShowCreateStatementModal}
        newStatement={props.newStatement}
        setNewStatement={props.setNewStatement}
        handleCreateStatement={props.handleCreateStatement}
        showManualMatchModal={props.showManualMatchModal}
        setShowManualMatchModal={props.setShowManualMatchModal}
        selectedRecord={props.selectedRecord}
        manualMatchTargetStmtId={props.manualMatchTargetStmtId}
        manualMatchPayload={props.manualMatchPayload}
        setManualMatchPayload={props.setManualMatchPayload}
        handleManualMatchSubmit={props.handleManualMatchSubmit}
      />

      <BankReconciliationForecastModal
        tokens={props.tokens}
        loading={props.loading}
        showCreateForecastModal={props.showCreateForecastModal}
        setShowCreateForecastModal={props.setShowCreateForecastModal}
        newForecast={props.newForecast}
        setNewForecast={props.setNewForecast}
        handleCreateForecast={props.handleCreateForecast}
      />
    </>
  );
};
