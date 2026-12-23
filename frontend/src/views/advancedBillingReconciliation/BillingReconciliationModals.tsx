import React from 'react';
import { BillingReconciliationInvoiceModals } from './BillingReconciliationInvoiceModals';
import { BillingReconciliationSecondaryModals } from './BillingReconciliationSecondaryModals';
import {
  CreateMasterInvoiceCommand,
  StampMasterInvoiceCommand,
  CancelMasterInvoiceCommand,
  CreateXmlIngestionBatchCommand,
  ResolvePendingDocumentAlertCommand,
  CreatePaymentReconciliationCommand,
  CreateCustomerDebitNoteCommand,
  CreateBillingFrequencyCommand,
} from '../../types/modular-engine';

interface BillingReconciliationModalsProps {
  isInvoiceModalOpen: boolean;
  setIsInvoiceModalOpen: (open: boolean) => void;
  invoiceForm: CreateMasterInvoiceCommand;
  setInvoiceForm: React.Dispatch<React.SetStateAction<CreateMasterInvoiceCommand>>;
  handleCreateInvoice: () => Promise<void>;

  isStampModalOpen: boolean;
  setIsStampModalOpen: (open: boolean) => void;
  stampForm: StampMasterInvoiceCommand;
  setStampForm: React.Dispatch<React.SetStateAction<StampMasterInvoiceCommand>>;
  handleStampInvoice: () => Promise<void>;

  isCancelModalOpen: boolean;
  setIsCancelModalOpen: (open: boolean) => void;
  cancelForm: CancelMasterInvoiceCommand;
  setCancelForm: React.Dispatch<React.SetStateAction<CancelMasterInvoiceCommand>>;
  handleCancelInvoice: () => Promise<void>;

  isXmlBatchModalOpen: boolean;
  setIsXmlBatchModalOpen: (open: boolean) => void;
  xmlBatchForm: CreateXmlIngestionBatchCommand;
  setXmlBatchForm: React.Dispatch<React.SetStateAction<CreateXmlIngestionBatchCommand>>;
  handleCreateXmlBatch: () => Promise<void>;

  isResolveAlertModalOpen: boolean;
  setIsResolveAlertModalOpen: (open: boolean) => void;
  resolveAlertForm: ResolvePendingDocumentAlertCommand;
  setResolveAlertForm: React.Dispatch<React.SetStateAction<ResolvePendingDocumentAlertCommand>>;
  handleResolveAlert: () => Promise<void>;

  isReconciliationModalOpen: boolean;
  setIsReconciliationModalOpen: (open: boolean) => void;
  reconciliationForm: CreatePaymentReconciliationCommand;
  setReconciliationForm: React.Dispatch<React.SetStateAction<CreatePaymentReconciliationCommand>>;
  handleCreateReconciliation: () => Promise<void>;

  isDebitNoteModalOpen: boolean;
  setIsDebitNoteModalOpen: (open: boolean) => void;
  debitNoteForm: CreateCustomerDebitNoteCommand;
  setDebitNoteForm: React.Dispatch<React.SetStateAction<CreateCustomerDebitNoteCommand>>;
  handleCreateDebitNote: () => Promise<void>;

  isFrequencyModalOpen: boolean;
  setIsFrequencyModalOpen: (open: boolean) => void;
  frequencyForm: CreateBillingFrequencyCommand;
  setFrequencyForm: React.Dispatch<React.SetStateAction<CreateBillingFrequencyCommand>>;
  handleCreateFrequency: () => Promise<void>;
}

export const BillingReconciliationModals: React.FC<BillingReconciliationModalsProps> = (props) => {
  return (
    <>
      <BillingReconciliationInvoiceModals
        isInvoiceModalOpen={props.isInvoiceModalOpen}
        setIsInvoiceModalOpen={props.setIsInvoiceModalOpen}
        invoiceForm={props.invoiceForm}
        setInvoiceForm={props.setInvoiceForm}
        handleCreateInvoice={props.handleCreateInvoice}
        isStampModalOpen={props.isStampModalOpen}
        setIsStampModalOpen={props.setIsStampModalOpen}
        stampForm={props.stampForm}
        setStampForm={props.setStampForm}
        handleStampInvoice={props.handleStampInvoice}
        isCancelModalOpen={props.isCancelModalOpen}
        setIsCancelModalOpen={props.setIsCancelModalOpen}
        cancelForm={props.cancelForm}
        setCancelForm={props.setCancelForm}
        handleCancelInvoice={props.handleCancelInvoice}
      />
      <BillingReconciliationSecondaryModals
        isXmlBatchModalOpen={props.isXmlBatchModalOpen}
        setIsXmlBatchModalOpen={props.setIsXmlBatchModalOpen}
        xmlBatchForm={props.xmlBatchForm}
        setXmlBatchForm={props.setXmlBatchForm}
        handleCreateXmlBatch={props.handleCreateXmlBatch}
        isResolveAlertModalOpen={props.isResolveAlertModalOpen}
        setIsResolveAlertModalOpen={props.setIsResolveAlertModalOpen}
        resolveAlertForm={props.resolveAlertForm}
        setResolveAlertForm={props.setResolveAlertForm}
        handleResolveAlert={props.handleResolveAlert}
        isReconciliationModalOpen={props.isReconciliationModalOpen}
        setIsReconciliationModalOpen={props.setIsReconciliationModalOpen}
        reconciliationForm={props.reconciliationForm}
        setReconciliationForm={props.setReconciliationForm}
        handleCreateReconciliation={props.handleCreateReconciliation}
        isDebitNoteModalOpen={props.isDebitNoteModalOpen}
        setIsDebitNoteModalOpen={props.setIsDebitNoteModalOpen}
        debitNoteForm={props.debitNoteForm}
        setDebitNoteForm={props.setDebitNoteForm}
        handleCreateDebitNote={props.handleCreateDebitNote}
        isFrequencyModalOpen={props.isFrequencyModalOpen}
        setIsFrequencyModalOpen={props.setIsFrequencyModalOpen}
        frequencyForm={props.frequencyForm}
        setFrequencyForm={props.setFrequencyForm}
        handleCreateFrequency={props.handleCreateFrequency}
      />
    </>
  );
};
