import { useState } from 'react';
import { api } from '../../api/client';
import type {
  CreateCreditDebitNotePayload,
  CreateBillingConceptPayload,
  CreateSatPaymentMethodTermPayload,
  CreateClientBillingSchedulePolicyPayload,
  CreateFiscalCancellationNoticePayload,
  CreateInvoiceComplementAttachmentPayload,
} from '../../types/modular-engine';

export function useBillingAndSatPaymentOperations(
  selectedCompanyId: number,
  onRefresh: () => Promise<void>,
  setError?: (err: string | null) => void
) {
  // Notes
  const [showNoteModal, setShowNewNoteModal] = useState<boolean>(false);
  const [noteForm, setNoteForm] = useState<CreateCreditDebitNotePayload>({
    noteType: 'NotaCredito',
    customerId: 0,
    customerRfc: '',
    customerBusinessName: '',
    relatedInvoiceUuid: '',
    relatedInvoiceFolio: '',
    cfdiRelationType: '01',
    currency: 'MXN',
    exchangeRate: 1.0,
    subtotal: 0,
    taxVatAmount: 0,
    taxRetentionAmount: 0,
    totalAmount: 0,
    conceptReason: '',
  });

  const handleCreateNote = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingSat.createCreditDebitNote(noteForm, selectedCompanyId);
      setShowNewNoteModal(false);
      await onRefresh();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar nota fiscal';
      setError?.(msg);
    }
  };

  const handleStampNote = async (noteId: number) => {
    try {
      await api.billingSat.stampCreditDebitNote(noteId, selectedCompanyId);
      await onRefresh();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al timbrar nota fiscal';
      setError?.(msg);
    }
  };

  // Concepts
  const [showConceptModal, setShowConceptModal] = useState<boolean>(false);
  const [conceptForm, setConceptForm] = useState<CreateBillingConceptPayload>({
    conceptCode: '',
    conceptName: '',
    conceptGroupName: '',
    satProductServiceCode: '78101802',
    satUnitCode: 'E48',
    defaultUnitPrice: 0,
    vatRate: 0,
    vatRetentionRate: 0,
    isCashBillable: false,
  });

  const handleCreateConcept = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingSat.createBillingConcept(conceptForm, selectedCompanyId);
      setShowConceptModal(false);
      await onRefresh();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar concepto';
      setError?.(msg);
    }
  };

  // Payment Terms
  const [showPaymentTermModal, setShowPaymentTermModal] = useState<boolean>(false);
  const [paymentTermForm, setPaymentTermForm] = useState<CreateSatPaymentMethodTermPayload>({
    code: '',
    description: '',
    termType: 'FormaPago',
    isElectronic: true,
    requiresVoucher: false,
    defaultDays: 0,
  });

  const handleCreatePaymentTerm = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingSat.createPaymentTerm(paymentTermForm, selectedCompanyId);
      setShowPaymentTermModal(false);
      await onRefresh();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar término de pago';
      setError?.(msg);
    }
  };

  // Client Policies
  const [showClientPolicyModal, setShowClientPolicyModal] = useState<boolean>(false);
  const [clientPolicyForm, setClientPolicyForm] = useState<CreateClientBillingSchedulePolicyPayload>({
    customerId: 0,
    customerRfc: '',
    customerName: '',
    billingFrequency: 'PorViaje',
    enforceStampBeforeDispatch: false,
    enforceCartaPorteXml: false,
    paymentTermsDays: 30,
  });

  const handleCreateClientPolicy = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingSat.createClientPolicy(clientPolicyForm, selectedCompanyId);
      setShowClientPolicyModal(false);
      await onRefresh();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar política de cliente';
      setError?.(msg);
    }
  };

  // Cancellations
  const [showCancellationModal, setShowCancellationModal] = useState<boolean>(false);
  const [cancellationForm, setCancellationForm] = useState<CreateFiscalCancellationNoticePayload>({
    documentUuid: '',
    documentFolio: '',
    documentType: 'Factura',
    cancellationReasonSatCode: '',
    replacementUuid: '',
    requestedBy: '',
  });

  const handleCreateCancellation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingSat.createCancellation(cancellationForm, selectedCompanyId);
      setShowCancellationModal(false);
      await onRefresh();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al solicitar cancelación fiscal';
      setError?.(msg);
    }
  };

  // Complements
  const [showComplementModal, setShowComplementModal] = useState<boolean>(false);
  const [complementForm, setComplementForm] = useState<CreateInvoiceComplementAttachmentPayload>({
    invoiceUuid: '',
    invoiceFolio: '',
    relatedContraReceiptFolio: '',
    complementType: '',
    complementUuid: '',
    amountApplied: 0,
    currency: 'MXN',
    attachedBy: '',
  });

  const handleCreateComplement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingSat.createComplement(complementForm, selectedCompanyId);
      setShowComplementModal(false);
      await onRefresh();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al asociar complemento';
      setError?.(msg);
    }
  };

  return {
    // Modals visibility
    showNoteModal,
    setShowNewNoteModal,
    showConceptModal,
    setShowConceptModal,
    showPaymentTermModal,
    setShowPaymentTermModal,
    showClientPolicyModal,
    setShowClientPolicyModal,
    showCancellationModal,
    setShowCancellationModal,
    showComplementModal,
    setShowComplementModal,

    // Note form
    noteForm,
    setNoteForm,
    handleCreateNote,
    handleStampNote,

    // Concept form
    conceptForm,
    setConceptForm,
    handleCreateConcept,

    // Payment Term form
    paymentTermForm,
    setPaymentTermForm,
    handleCreatePaymentTerm,

    // Client Policy form
    clientPolicyForm,
    setClientPolicyForm,
    handleCreateClientPolicy,

    // Cancellation form
    cancellationForm,
    setCancellationForm,
    handleCreateCancellation,

    // Complement form
    complementForm,
    setComplementForm,
    handleCreateComplement,
  };
}
