import { api } from '../../api/client';
import type {
  CreateCreditNoteCommand,
  AuthorizeCreditNoteCommand,
  StampCreditNoteCommand,
  ApplyCreditNoteToInvoiceCommand,
  CreatePaymentReceiptCommand,
  StampPaymentReceiptCommand,
} from '../../types/modular-engine';
import { useCreditNoteAndRep } from './useCreditNoteAndRep';

type State = ReturnType<typeof useCreditNoteAndRep>;

export function useCreditNoteAndRepOperations(state: State) {
  const {
    selectedCompanyId,
    user,
    setLoading,
    setActionMessage,
    newNoteForm,
    setNewNoteModalOpen,
    authorizeModalNote,
    authorizeForm,
    setAuthorizeModalNote,
    stampNoteModal,
    setStampNoteModal,
    forceFailover,
    setForceFailover,
    applyModalNote,
    applyForm,
    setApplyModalNote,
    newReceiptForm,
    setNewReceiptModalOpen,
    stampReceiptModal,
    setStampReceiptModal,
    setDetailNoteModal,
    setDetailReceiptModal,
    loadData,
  } = state;

  const handleCreateNote = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const cmd: CreateCreditNoteCommand = {
        companyId: selectedCompanyId,
        customerId: newNoteForm.customerId,
        customerName: newNoteForm.customerName,
        customerRfc: newNoteForm.customerRfc,
        customerTaxRegime: newNoteForm.customerTaxRegime,
        customerZipCode: newNoteForm.customerZipCode,
        currency: newNoteForm.currency,
        exchangeRate: newNoteForm.exchangeRate,
        conceptType: newNoteForm.conceptType,
        reasonNotes: newNoteForm.reasonNotes,
        vatRate: newNoteForm.vatRate,
        applyRetention: newNoteForm.applyRetention,
        items: [
          {
            satProductCode: '84111506',
            satUnitCode: 'ACT',
            description: newNoteForm.itemDescription,
            quantity: 1,
            unitPrice: newNoteForm.itemUnitPrice,
            relatedFreightInvoiceId: newNoteForm.relatedFreightInvoiceId || undefined,
            relatedInvoiceFolio: newNoteForm.relatedInvoiceFolio || undefined,
          },
        ],
      };

      const result = await api.createCreditNote(cmd);
      setActionMessage({
        text: `Nota de Crédito ${result.note.folio} registrada exitosamente. Monto: $${result.note.totalAmount.toLocaleString()} MXN.`,
        type: 'success',
      });
      setNewNoteModalOpen(false);
      await loadData();
    } catch (err: any) {
      setActionMessage({
        text: `Error al crear nota de crédito: ${err.message || 'Error en validación'}`,
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorizeNote = async () => {
    if (!authorizeModalNote) return;
    setLoading(true);
    try {
      const cmd: AuthorizeCreditNoteCommand = {
        creditNoteId: authorizeModalNote.id,
        approvedByUser: authorizeForm.approvedByUser || user?.fullName || user?.username || '',
        approvalComments: authorizeForm.approvalComments,
      };

      await api.authorizeCreditNote(authorizeModalNote.id, cmd);
      setActionMessage({
        text: `Nota de Crédito ${authorizeModalNote.folio} autorizada con éxito por ${cmd.approvedByUser}.`,
        type: 'success',
      });
      setAuthorizeModalNote(null);
      await loadData();
    } catch (err: any) {
      setActionMessage({
        text: `Error al autorizar: ${err.message || 'No autorizado'}`,
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleStampNote = async () => {
    if (!stampNoteModal) return;
    setLoading(true);
    try {
      const cmd: StampCreditNoteCommand = {
        creditNoteId: stampNoteModal.id,
        forceFailoverPac: forceFailover,
        requestedByUser: user?.fullName || user?.username || '',
      };

      const result = await api.stampCreditNote(stampNoteModal.id, cmd);
      setActionMessage({
        text: `Nota de Crédito timbrada exitosamente con UUID: ${result.fiscalUuid} vía PAC ${result.pacUsed} ${result.wasFailover ? '(CONMUTACIÓN FAILOVER)' : ''}.`,
        type: 'success',
      });
      setStampNoteModal(null);
      setForceFailover(false);
      await loadData();
    } catch (err: any) {
      setActionMessage({
        text: `Error en timbrado PAC: ${err.message || 'Rechazo PAC'}`,
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleApplyNote = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!applyModalNote) return;
    setLoading(true);
    try {
      const cmd: ApplyCreditNoteToInvoiceCommand = {
        creditNoteId: applyModalNote.id,
        freightInvoiceId: applyForm.freightInvoiceId,
        amountToApply: applyForm.amountToApply,
        appliedByUser: applyForm.appliedByUser || user?.fullName || user?.username || '',
        applicationNotes: applyForm.applicationNotes,
      };

      const result = await api.applyCreditNoteToInvoice(applyModalNote.id, cmd);
      setActionMessage({
        text: `Aplicación exitosa: Se aplicaron $${result.appliedAmount.toLocaleString()} a Factura ${result.invoiceFolio}. Saldo remanente nota: $${result.newAvailableBalance.toLocaleString()} MXN.`,
        type: 'success',
      });
      setApplyModalNote(null);
      await loadData();
    } catch (err: any) {
      setActionMessage({
        text: `Error al aplicar saldo: ${err.message || 'Rechazo en política de aplicación'}`,
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateReceipt = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const cmd: CreatePaymentReceiptCommand = {
        companyId: selectedCompanyId,
        customerId: newReceiptForm.customerId,
        customerName: newReceiptForm.customerName,
        customerRfc: newReceiptForm.customerRfc,
        customerTaxRegime: newReceiptForm.customerTaxRegime,
        customerZipCode: newReceiptForm.customerZipCode,
        paymentDateUtc: newReceiptForm.paymentDateUtc,
        paymentFormSat: newReceiptForm.paymentFormSat,
        currency: newReceiptForm.currency,
        exchangeRate: newReceiptForm.exchangeRate,
        totalAmountPaid: newReceiptForm.totalAmountPaid,
        operationReference: newReceiptForm.operationReference || undefined,
        senderBankName: newReceiptForm.senderBankName || undefined,
        senderAccountOrClabe: newReceiptForm.senderAccountOrClabe || undefined,
        receiverBankName: newReceiptForm.receiverBankName || undefined,
        receiverAccountOrClabe: newReceiptForm.receiverAccountOrClabe || undefined,
        relatedDocuments: [
          {
            freightInvoiceId: newReceiptForm.freightInvoiceId,
            invoiceFiscalUuid: newReceiptForm.invoiceFiscalUuid,
            invoiceSerie: newReceiptForm.invoiceSerie,
            invoiceFolio: newReceiptForm.invoiceFolio,
            previousBalanceAmount: newReceiptForm.previousBalanceAmount,
            paidAmount: newReceiptForm.paidAmount,
            installmentNumber: newReceiptForm.installmentNumber,
          },
        ],
      };

      const result = await api.createPaymentReceipt(cmd);
      setActionMessage({
        text: `Recibo Electrónico de Pago ${result.receipt.folio} registrado por $${result.receipt.totalAmountPaid.toLocaleString()} MXN.`,
        type: 'success',
      });
      setNewReceiptModalOpen(false);
      await loadData();
    } catch (err: any) {
      setActionMessage({
        text: `Error al crear REP 2.0: ${err.message || 'Error en validación'}`,
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleStampReceipt = async () => {
    if (!stampReceiptModal) return;
    setLoading(true);
    try {
      const cmd: StampPaymentReceiptCommand = {
        paymentReceiptId: stampReceiptModal.id,
        forceFailoverPac: forceFailover,
        requestedByUser: user?.fullName || user?.username || '',
      };

      const result = await api.stampPaymentReceipt(stampReceiptModal.id, cmd);
      setActionMessage({
        text: `Complemento REP 2.0 timbrado con éxito. UUID: ${result.fiscalUuid} vía PAC ${result.pacUsed} ${result.wasFailover ? '(FAILOVER)' : ''}.`,
        type: 'success',
      });
      setStampReceiptModal(null);
      setForceFailover(false);
      await loadData();
    } catch (err: any) {
      setActionMessage({
        text: `Error al timbrar REP 2.0: ${err.message || 'Rechazo PAC'}`,
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleOpenDetailNote = async (id: number) => {
    try {
      const detail = await api.getCreditNoteById(id);
      setDetailNoteModal(detail);
    } catch {
      setActionMessage({ text: 'Error al consultar detalle de nota de crédito', type: 'error' });
    }
  };

  const handleOpenDetailReceipt = async (id: number) => {
    try {
      const detail = await api.getPaymentReceiptById(id);
      setDetailReceiptModal(detail);
    } catch {
      setActionMessage({ text: 'Error al consultar detalle del recibo de pago', type: 'error' });
    }
  };

  return {
    handleCreateNote,
    handleAuthorizeNote,
    handleStampNote,
    handleApplyNote,
    handleCreateReceipt,
    handleStampReceipt,
    handleOpenDetailNote,
    handleOpenDetailReceipt,
  };
}
