import { useState, useEffect } from 'react';
import { api } from '../../api/client';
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

interface UseBillingReconciliationOperationsProps {
  selectedCompanyId: number;
  userName?: string;
  setFeedbackMessage: (msg: string | null) => void;
  loadData: () => Promise<void>;
}

export const useBillingReconciliationOperations = ({
  selectedCompanyId,
  userName,
  setFeedbackMessage,
  loadData,
}: UseBillingReconciliationOperationsProps) => {
  const [isInvoiceModalOpen, setIsInvoiceModalOpen] = useState<boolean>(false);
  const [isStampModalOpen, setIsStampModalOpen] = useState<boolean>(false);
  const [isCancelModalOpen, setIsCancelModalOpen] = useState<boolean>(false);
  const [isXmlBatchModalOpen, setIsXmlBatchModalOpen] = useState<boolean>(false);
  const [isResolveAlertModalOpen, setIsResolveAlertModalOpen] = useState<boolean>(false);
  const [isReconciliationModalOpen, setIsReconciliationModalOpen] = useState<boolean>(false);
  const [isDebitNoteModalOpen, setIsDebitNoteModalOpen] = useState<boolean>(false);
  const [isFrequencyModalOpen, setIsFrequencyModalOpen] = useState<boolean>(false);

  const [selectedInvoiceId, setSelectedInvoiceId] = useState<number>(0);
  const [selectedAlertId, setSelectedAlertId] = useState<number>(0);

  const [invoiceForm, setInvoiceForm] = useState<CreateMasterInvoiceCommand>({
    companyId: selectedCompanyId,
    folio: '',
    series: 'F',
    satUuid: '',
    issuerRfc: '',
    receiverRfc: '',
    receiverBusinessName: '',
    invoiceDateUtc: new Date().toISOString().substring(0, 10),
    cfdiType: 'I',
    paymentMethod: 'PPD',
    paymentForm: '99',
    currency: 'MXN',
    exchangeRate: 1.0,
    subtotalAmount: 0,
    transferredIvaAmount: 0,
    retainedIvaAmount: 0,
    retainedIsrAmount: 0,
    totalAmount: 0,
    relatedUuid: '',
    relationType: '',
    billingFrequency: 'SEMANAL_VIERNES',
    internalNotes: '',
  });

  const [stampForm, setStampForm] = useState<StampMasterInvoiceCommand>({
    id: 0,
    satUuid: '',
  });

  const [cancelForm, setCancelForm] = useState<CancelMasterInvoiceCommand>({
    id: 0,
    cancellationReason: '',
  });

  const [xmlBatchForm, setXmlBatchForm] = useState<CreateXmlIngestionBatchCommand>({
    companyId: selectedCompanyId,
    batchFolio: '',
    batchType: 'INGRESO',
    packageFileName: '',
    totalFilesCount: 0,
    totalBatchAmount: 0,
    processingNotes: '',
  });

  const [resolveAlertForm, setResolveAlertForm] = useState<ResolvePendingDocumentAlertCommand>({
    id: 0,
    resolutionActionNotes: '',
  });

  const [reconciliationForm, setReconciliationForm] = useState<CreatePaymentReconciliationCommand>({
    companyId: selectedCompanyId,
    masterInvoiceId: 0,
    paymentComplementFolio: '',
    paymentUuid: '',
    installmentNumber: 1,
    previousBalanceAmount: 0,
    paidAmount: 0,
    paymentDateUtc: new Date().toISOString().substring(0, 10),
    paymentForm: '03',
  });

  const [debitNoteForm, setDebitNoteForm] = useState<CreateCustomerDebitNoteCommand>({
    companyId: selectedCompanyId,
    debitNoteFolio: '',
    customerId: 0,
    customerName: '',
    relatedInvoiceId: undefined,
    relatedInvoiceFolio: '',
    debitReasonCategory: '',
    debitAmount: 0,
    taxAmount: 0,
    justificationText: '',
  });

  const [frequencyForm, setFrequencyForm] = useState<CreateBillingFrequencyCommand>({
    companyId: selectedCompanyId,
    customerId: 0,
    customerName: '',
    frequencyCode: '',
    frequencyDescription: '',
    cutoffDay: 0,
    paymentTermsDays: 0,
    preferredPaymentMethod: 'PPD',
    preferredPaymentForm: '03',
    billingContactEmail: '',
  });

  useEffect(() => {
    setInvoiceForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setXmlBatchForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setReconciliationForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setDebitNoteForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setFrequencyForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const handleCreateInvoice = async () => {
    try {
      await api.advancedBillingReconciliation.createMasterInvoice(invoiceForm);
      setFeedbackMessage('Factura Master registrada exitosamente en el sistema.');
      setIsInvoiceModalOpen(false);
      await loadData();
    } catch {
      setFeedbackMessage('Error al registrar Factura Master.');
    }
  };

  const handleStampInvoice = async () => {
    try {
      await api.advancedBillingReconciliation.stampMasterInvoice(selectedInvoiceId, stampForm.satUuid);
      setFeedbackMessage('Factura Master timbrada ante el SAT correctamente.');
      setIsStampModalOpen(false);
      await loadData();
    } catch {
      setFeedbackMessage('Error al procesar timbrado SAT.');
    }
  };

  const handleCancelInvoice = async () => {
    try {
      await api.advancedBillingReconciliation.cancelMasterInvoice(selectedInvoiceId, cancelForm.cancellationReason);
      setFeedbackMessage('Factura Master cancelada en el sistema.');
      setIsCancelModalOpen(false);
      await loadData();
    } catch {
      setFeedbackMessage('Error al cancelar Factura Master.');
    }
  };

  const handleCreateXmlBatch = async () => {
    try {
      await api.advancedBillingReconciliation.createXmlBatch(xmlBatchForm);
      setFeedbackMessage('Lote de ingestión masiva XML procesado exitosamente.');
      setIsXmlBatchModalOpen(false);
      await loadData();
    } catch {
      setFeedbackMessage('Error al crear lote de comprobantes XML.');
    }
  };

  const handleResolveAlert = async () => {
    try {
      await api.advancedBillingReconciliation.resolvePendingDocumentAlert(selectedAlertId, resolveAlertForm.resolutionActionNotes);
      setFeedbackMessage('Alerta de documento pendiente solventada.');
      setIsResolveAlertModalOpen(false);
      await loadData();
    } catch {
      setFeedbackMessage('Error al solventar alerta.');
    }
  };

  const handleCreateReconciliation = async () => {
    try {
      await api.advancedBillingReconciliation.createPaymentReconciliation(reconciliationForm);
      setFeedbackMessage('Complemento de pago conciliado y aplicado a la factura.');
      setIsReconciliationModalOpen(false);
      await loadData();
    } catch {
      setFeedbackMessage('Error al registrar conciliación de pago.');
    }
  };

  const handleCreateDebitNote = async () => {
    try {
      await api.advancedBillingReconciliation.createDebitNote(debitNoteForm);
      setFeedbackMessage('Nota de cargo registrada en cartera de clientes.');
      setIsDebitNoteModalOpen(false);
      await loadData();
    } catch {
      setFeedbackMessage('Error al registrar nota de cargo.');
    }
  };

  const handleApproveDebitNote = async (id: number) => {
    try {
      await api.advancedBillingReconciliation.approveDebitNote(id, userName || '');
      setFeedbackMessage('Nota de cargo aprobada por gerencia de cobranza.');
      await loadData();
    } catch {
      setFeedbackMessage('Error al autorizar nota de cargo.');
    }
  };

  const handleCreateFrequency = async () => {
    try {
      await api.advancedBillingReconciliation.createFrequency(frequencyForm);
      setFeedbackMessage('Esquema de frecuencia de facturación configurado.');
      setIsFrequencyModalOpen(false);
      await loadData();
    } catch {
      setFeedbackMessage('Error al guardar frecuencia de facturación.');
    }
  };

  return {
    isInvoiceModalOpen,
    setIsInvoiceModalOpen,
    isStampModalOpen,
    setIsStampModalOpen,
    isCancelModalOpen,
    setIsCancelModalOpen,
    isXmlBatchModalOpen,
    setIsXmlBatchModalOpen,
    isResolveAlertModalOpen,
    setIsResolveAlertModalOpen,
    isReconciliationModalOpen,
    setIsReconciliationModalOpen,
    isDebitNoteModalOpen,
    setIsDebitNoteModalOpen,
    isFrequencyModalOpen,
    setIsFrequencyModalOpen,
    selectedInvoiceId,
    setSelectedInvoiceId,
    selectedAlertId,
    setSelectedAlertId,
    invoiceForm,
    setInvoiceForm,
    stampForm,
    setStampForm,
    cancelForm,
    setCancelForm,
    xmlBatchForm,
    setXmlBatchForm,
    resolveAlertForm,
    setResolveAlertForm,
    reconciliationForm,
    setReconciliationForm,
    debitNoteForm,
    setDebitNoteForm,
    frequencyForm,
    setFrequencyForm,
    handleCreateInvoice,
    handleStampInvoice,
    handleCancelInvoice,
    handleCreateXmlBatch,
    handleResolveAlert,
    handleCreateReconciliation,
    handleCreateDebitNote,
    handleApproveDebitNote,
    handleCreateFrequency,
  };
};
