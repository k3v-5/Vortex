import React from 'react';
import type { VortexThemeTokens } from '../../components/vortex';
import { CfdiCartaPorteDocModals } from './CfdiCartaPorteDocModals';
import { CfdiCartaPorteSecondaryModals } from './CfdiCartaPorteSecondaryModals';
import type {
  CfdiCartaPorteDocumentDto,
  CartaPortePrintPayload,
  TransitDamageCatalogCodeDto,
  CreateCfdiCartaPorteRequest,
  CancelCartaPorteFiscalRequest,
  CreateInstructionLetterRequest,
  CreateTransitDamageRecordRequest,
} from '../../types/modular-engine';

interface ModalsProps {
  tokens: VortexThemeTokens;
  isNewDocModalOpen: boolean;
  setIsNewDocModalOpen: (open: boolean) => void;
  newDocForm: CreateCfdiCartaPorteRequest;
  setNewDocForm: React.Dispatch<React.SetStateAction<CreateCfdiCartaPorteRequest>>;
  handleCreateDocument: () => Promise<void>;
  isCancelModalOpen: boolean;
  setIsCancelModalOpen: (open: boolean) => void;
  cancelForm: CancelCartaPorteFiscalRequest;
  setCancelForm: React.Dispatch<React.SetStateAction<CancelCartaPorteFiscalRequest>>;
  selectedDoc: CfdiCartaPorteDocumentDto | null;
  handleConfirmCancel: () => Promise<void>;
  isPrintModalOpen: boolean;
  setIsPrintModalOpen: (open: boolean) => void;
  printPayload: CartaPortePrintPayload | null;
  isNewInstructionModalOpen: boolean;
  setIsNewInstructionModalOpen: (open: boolean) => void;
  newInstructionForm: CreateInstructionLetterRequest;
  setNewInstructionForm: React.Dispatch<React.SetStateAction<CreateInstructionLetterRequest>>;
  handleCreateInstruction: () => Promise<void>;
  isNewDamageModalOpen: boolean;
  setIsNewDamageModalOpen: (open: boolean) => void;
  newDamageForm: CreateTransitDamageRecordRequest;
  setNewDamageForm: React.Dispatch<React.SetStateAction<CreateTransitDamageRecordRequest>>;
  damageCodes: TransitDamageCatalogCodeDto[];
  handleCreateDamage: () => Promise<void>;
  actionLoading: boolean;
}

export const CfdiCartaPorteModals: React.FC<ModalsProps> = (props) => {
  return (
    <>
      <CfdiCartaPorteDocModals
        tokens={props.tokens}
        isNewDocModalOpen={props.isNewDocModalOpen}
        setIsNewDocModalOpen={props.setIsNewDocModalOpen}
        newDocForm={props.newDocForm}
        setNewDocForm={props.setNewDocForm}
        handleCreateDocument={props.handleCreateDocument}
        isCancelModalOpen={props.isCancelModalOpen}
        setIsCancelModalOpen={props.setIsCancelModalOpen}
        cancelForm={props.cancelForm}
        setCancelForm={props.setCancelForm}
        selectedDoc={props.selectedDoc}
        handleConfirmCancel={props.handleConfirmCancel}
        isPrintModalOpen={props.isPrintModalOpen}
        setIsPrintModalOpen={props.setIsPrintModalOpen}
        printPayload={props.printPayload}
        actionLoading={props.actionLoading}
      />
      <CfdiCartaPorteSecondaryModals
        tokens={props.tokens}
        isNewInstructionModalOpen={props.isNewInstructionModalOpen}
        setIsNewInstructionModalOpen={props.setIsNewInstructionModalOpen}
        newInstructionForm={props.newInstructionForm}
        setNewInstructionForm={props.setNewInstructionForm}
        handleCreateInstruction={props.handleCreateInstruction}
        isNewDamageModalOpen={props.isNewDamageModalOpen}
        setIsNewDamageModalOpen={props.setIsNewDamageModalOpen}
        newDamageForm={props.newDamageForm}
        setNewDamageForm={props.setNewDamageForm}
        damageCodes={props.damageCodes}
        handleCreateDamage={props.handleCreateDamage}
        actionLoading={props.actionLoading}
      />
    </>
  );
};
