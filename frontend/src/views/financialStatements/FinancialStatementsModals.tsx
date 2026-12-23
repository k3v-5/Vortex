import React from 'react';
import { NewConfigModal } from './NewConfigModal';
import { ClosePeriodModal } from './ClosePeriodModal';
import { TransferMovementModal } from './TransferMovementModal';
import { ParamEditModal } from './ParamEditModal';
import {
  NewConfigState,
  ClosePeriodState,
  TransferDataState,
  CompanyAccountingParameterDto,
} from './types';

interface FinancialStatementsModalsProps {
  isNewConfigModalOpen: boolean;
  setIsNewConfigModalOpen: (open: boolean) => void;
  newConfig: NewConfigState;
  setNewConfig: React.Dispatch<React.SetStateAction<NewConfigState>>;
  handleCreateConfig: (e: React.FormEvent) => void;

  isClosePeriodModalOpen: boolean;
  setIsClosePeriodModalOpen: (open: boolean) => void;
  closePeriodData: ClosePeriodState;
  setClosePeriodData: React.Dispatch<React.SetStateAction<ClosePeriodState>>;
  handleClosePeriod: (e: React.FormEvent) => void;

  isTransferModalOpen: boolean;
  setIsTransferModalOpen: (open: boolean) => void;
  transferData: TransferDataState;
  setTransferData: React.Dispatch<React.SetStateAction<TransferDataState>>;
  handleTransferMovement: (e: React.FormEvent) => void;

  isParamModalOpen: boolean;
  setIsParamModalOpen: (open: boolean) => void;
  selectedParam: CompanyAccountingParameterDto | null;
  paramValue: string;
  setParamValue: (val: string) => void;
  handleUpdateParam: (e: React.FormEvent) => void;
}

export const FinancialStatementsModals: React.FC<FinancialStatementsModalsProps> = ({
  isNewConfigModalOpen,
  setIsNewConfigModalOpen,
  newConfig,
  setNewConfig,
  handleCreateConfig,

  isClosePeriodModalOpen,
  setIsClosePeriodModalOpen,
  closePeriodData,
  setClosePeriodData,
  handleClosePeriod,

  isTransferModalOpen,
  setIsTransferModalOpen,
  transferData,
  setTransferData,
  handleTransferMovement,

  isParamModalOpen,
  setIsParamModalOpen,
  selectedParam,
  paramValue,
  setParamValue,
  handleUpdateParam,
}) => {
  return (
    <>
      <NewConfigModal
        isOpen={isNewConfigModalOpen}
        onClose={() => setIsNewConfigModalOpen(false)}
        newConfig={newConfig}
        setNewConfig={setNewConfig}
        onSubmit={handleCreateConfig}
      />

      <ClosePeriodModal
        isOpen={isClosePeriodModalOpen}
        onClose={() => setIsClosePeriodModalOpen(false)}
        closePeriodData={closePeriodData}
        setClosePeriodData={setClosePeriodData}
        onSubmit={handleClosePeriod}
      />

      <TransferMovementModal
        isOpen={isTransferModalOpen}
        onClose={() => setIsTransferModalOpen(false)}
        transferData={transferData}
        setTransferData={setTransferData}
        onSubmit={handleTransferMovement}
      />

      <ParamEditModal
        isOpen={isParamModalOpen}
        onClose={() => setIsParamModalOpen(false)}
        selectedParam={selectedParam}
        paramValue={paramValue}
        setParamValue={setParamValue}
        onSubmit={handleUpdateParam}
      />
    </>
  );
};
