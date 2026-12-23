import React from 'react';
import type {
  CreateBillingInvoiceRequest,
  CancelInvoiceSatRequest,
  UploadVaultDocumentRequest,
  CreateConceptGroupRequest,
  SetClientFrequencyRequest,
} from '../../types/modular-engine';
import { AdvancedBillingInvoiceAndOrderModals } from './AdvancedBillingInvoiceAndOrderModals';
import { AdvancedBillingVaultAndConfigModals } from './AdvancedBillingVaultAndConfigModals';

interface AdvancedBillingModalsProps {
  isNewInvoiceModalOpen: boolean;
  setIsNewInvoiceModalOpen: (open: boolean) => void;
  invoiceForm: CreateBillingInvoiceRequest;
  setInvoiceForm: React.Dispatch<React.SetStateAction<CreateBillingInvoiceRequest>>;
  handleCreateInvoice: (e: React.FormEvent) => Promise<void>;
  isCancelModalOpen: boolean;
  setIsCancelModalOpen: (open: boolean) => void;
  cancelForm: CancelInvoiceSatRequest;
  setCancelForm: React.Dispatch<React.SetStateAction<CancelInvoiceSatRequest>>;
  handleCancelInvoice: (e: React.FormEvent) => Promise<void>;
  isAddOrdersModalOpen: boolean;
  setIsAddOrdersModalOpen: (open: boolean) => void;
  orderIdsToAdd: string;
  setOrderIdsToAdd: (val: string) => void;
  handleAddOrders: (e: React.FormEvent) => Promise<void>;
  isUploadVaultModalOpen: boolean;
  setIsUploadVaultModalOpen: (open: boolean) => void;
  vaultForm: UploadVaultDocumentRequest;
  setVaultForm: React.Dispatch<React.SetStateAction<UploadVaultDocumentRequest>>;
  handleUploadVault: (e: React.FormEvent) => Promise<void>;
  isNewGroupModalOpen: boolean;
  setIsNewGroupModalOpen: (open: boolean) => void;
  groupForm: CreateConceptGroupRequest;
  setGroupForm: React.Dispatch<React.SetStateAction<CreateConceptGroupRequest>>;
  handleCreateGroup: (e: React.FormEvent) => Promise<void>;
  isNewFrequencyModalOpen: boolean;
  setIsNewFrequencyModalOpen: (open: boolean) => void;
  frequencyForm: SetClientFrequencyRequest;
  setFrequencyForm: React.Dispatch<React.SetStateAction<SetClientFrequencyRequest>>;
  handleSetFrequency: (e: React.FormEvent) => Promise<void>;
}

export const AdvancedBillingModals: React.FC<AdvancedBillingModalsProps> = (props) => {
  return (
    <>
      <AdvancedBillingInvoiceAndOrderModals
        isNewInvoiceModalOpen={props.isNewInvoiceModalOpen}
        setIsNewInvoiceModalOpen={props.setIsNewInvoiceModalOpen}
        invoiceForm={props.invoiceForm}
        setInvoiceForm={props.setInvoiceForm}
        handleCreateInvoice={props.handleCreateInvoice}
        isCancelModalOpen={props.isCancelModalOpen}
        setIsCancelModalOpen={props.setIsCancelModalOpen}
        cancelForm={props.cancelForm}
        setCancelForm={props.setCancelForm}
        handleCancelInvoice={props.handleCancelInvoice}
        isAddOrdersModalOpen={props.isAddOrdersModalOpen}
        setIsAddOrdersModalOpen={props.setIsAddOrdersModalOpen}
        orderIdsToAdd={props.orderIdsToAdd}
        setOrderIdsToAdd={props.setOrderIdsToAdd}
        handleAddOrders={props.handleAddOrders}
      />
      <AdvancedBillingVaultAndConfigModals
        isUploadVaultModalOpen={props.isUploadVaultModalOpen}
        setIsUploadVaultModalOpen={props.setIsUploadVaultModalOpen}
        vaultForm={props.vaultForm}
        setVaultForm={props.setVaultForm}
        handleUploadVault={props.handleUploadVault}
        isNewGroupModalOpen={props.isNewGroupModalOpen}
        setIsNewGroupModalOpen={props.setIsNewGroupModalOpen}
        groupForm={props.groupForm}
        setGroupForm={props.setGroupForm}
        handleCreateGroup={props.handleCreateGroup}
        isNewFrequencyModalOpen={props.isNewFrequencyModalOpen}
        setIsNewFrequencyModalOpen={props.setIsNewFrequencyModalOpen}
        frequencyForm={props.frequencyForm}
        setFrequencyForm={props.setFrequencyForm}
        handleSetFrequency={props.handleSetFrequency}
      />
    </>
  );
};
