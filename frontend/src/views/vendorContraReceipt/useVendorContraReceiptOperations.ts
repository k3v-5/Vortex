import React from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import {
  CreateVendorContraReceiptDto,
  RegisterVendorTaxInvoiceDto,
  CreateDisbursementPaymentBeneficiaryDto,
  GenerateDiotBatchFileDto,
} from '../../types/modular-engine';
import { VendorContraReceiptState } from './useVendorContraReceiptState';

export const useVendorContraReceiptOperations = (
  selectedCompanyId: number,
  state: VendorContraReceiptState,
  userFullName: string
) => {
  const loadData = async () => {
    try {
      state.setLoading(true);
      state.setError(null);
      state.setActionError(null);
      const [sumRes, crRes, invRes, diotRes, benRes] = await Promise.all([
        api.getVendorContraReceiptsSummary(selectedCompanyId),
        api.getContraReceipts({
          companyId: selectedCompanyId,
          search: state.searchTerm || undefined,
          status: state.statusFilter || undefined,
          pageSize: 50,
        }),
        api.getVendorTaxInvoices({
          companyId: selectedCompanyId,
          search: state.searchTerm || undefined,
          pageSize: 50,
        }),
        api.getDiotRecords({
          companyId: selectedCompanyId,
          year: state.diotYear,
          month: state.diotMonth,
          pageSize: 50,
        }),
        api.getDisbursementBeneficiaries({
          companyId: selectedCompanyId,
          search: state.searchTerm || undefined,
          pageSize: 50,
        }),
      ]);

      state.setDashboard(sumRes);
      state.setContraReceipts(crRes.items || []);
      state.setTaxInvoices(invRes.items || []);
      state.setDiotRecords(diotRes.items || []);
      state.setBeneficiaries(benRes.items || []);
    } catch (err: any) {
      state.setError(err instanceof Error ? err.message : String(err));
    } finally {
      state.setLoading(false);
    }
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    loadData();
  };

  const handleApproveContraReceipt = async (id: number) => {
    if (!(await vortexConfirm('¿Confirma la autorización de este contra-recibo para programación de pago en tesorería?'))) return;
    try {
      await api.approveContraReceipt(id, userFullName, selectedCompanyId);
      await loadData();
      if (state.selectedContraReceipt && state.selectedContraReceipt.id === id) {
        const updated = await api.getContraReceiptById(id, selectedCompanyId);
        state.setSelectedContraReceipt(updated);
      }
    } catch (err: any) {
      state.setActionError(`Error al aprobar contra-recibo: ${err.message || err}`);
    }
  };

  const handleCancelContraReceipt = async (id: number) => {
    const reason = window.prompt('Ingrese el motivo de cancelación del contra-recibo:');
    if (!reason) return;
    try {
      await api.cancelContraReceipt(id, userFullName, reason, selectedCompanyId);
      await loadData();
      if (state.selectedContraReceipt && state.selectedContraReceipt.id === id) {
        const updated = await api.getContraReceiptById(id, selectedCompanyId);
        state.setSelectedContraReceipt(updated);
      }
    } catch (err: any) {
      state.setActionError(`Error al cancelar contra-recibo: ${err.message || err}`);
    }
  };

  const handleValidateTaxInvoice = async (id: number) => {
    try {
      await api.validateTaxInvoiceSatEfos(id, selectedCompanyId);
      state.setActionSuccess('Validación SAT y cotejo de Lista Negra 69-B completada con éxito.');
      await loadData();
    } catch (err: any) {
      state.setActionError(`Error al validar CFDI: ${err.message || err}`);
    }
  };

  const handleCreateContraReceipt = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateVendorContraReceiptDto = {
        companyId: selectedCompanyId,
        contraReceiptFolio: state.newCrFolio,
        vendorId: Number(state.newCrVendorId),
        vendorRfc: state.newCrVendorRfc,
        vendorBusinessName: state.newCrVendorName,
        scheduledPaymentDateUtc: new Date(state.newCrScheduledDate).toISOString(),
        currency: state.newCrCurrency,
        exchangeRate: 1.0,
        paymentMethodPreferred: state.newCrPaymentMethod,
        paymentTermsNotes: state.newCrPaymentTerms,
        receptionNotes: state.newCrReceptionNotes,
        receivedByEmployeeName: state.newCrReceivedBy,
        invoices: state.newCrInvoices,
      };

      await api.createContraReceipt(payload);
      state.setActionSuccess('Contra-recibo emitido exitosamente.');
      state.setShowNewContraReceiptModal(false);
      await loadData();
    } catch (err: any) {
      state.setActionError(`Error al emitir contra-recibo: ${err.message || err}`);
    }
  };

  const handleRegisterTaxInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const total =
        Number(state.newInvoiceSubtotal) +
        Number(state.newInvoiceVat16) -
        Number(state.newInvoiceVatRetained) -
        Number(state.newInvoiceIsrRetained);

      const payload: RegisterVendorTaxInvoiceDto = {
        companyId: selectedCompanyId,
        satUuid: state.newInvoiceUuid,
        series: state.newInvoiceSeries,
        folio: state.newInvoiceFolio,
        stampedDateUtc: new Date().toISOString(),
        issuerRfc: state.newInvoiceIssuerRfc,
        issuerBusinessName: state.newInvoiceIssuerName,
        receiverRfc: state.newInvoiceReceiverRfc,
        cfdiType: 'I',
        currency: 'MXN',
        exchangeRate: 1.0,
        subtotal: Number(state.newInvoiceSubtotal),
        vatTransferred16: Number(state.newInvoiceVat16),
        vatTransferred8: 0,
        vatRetained: Number(state.newInvoiceVatRetained),
        isrRetained: Number(state.newInvoiceIsrRetained),
        total,
        paymentMethod: state.newInvoicePaymentMethod,
        paymentForm: state.newInvoicePaymentForm,
      };

      await api.registerVendorTaxInvoice(payload);
      state.setActionSuccess('Factura CFDI 4.0 registrada y validada en bóveda fiscal.');
      state.setShowNewTaxInvoiceModal(false);
      await loadData();
    } catch (err: any) {
      state.setActionError(`Error al registrar factura fiscal: ${err.message || err}`);
    }
  };

  const handleCreateBeneficiary = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateDisbursementPaymentBeneficiaryDto = {
        companyId: selectedCompanyId,
        beneficiaryCode: state.newBenCode,
        rfc: state.newBenRfc,
        businessName: state.newBenName,
        bankName: state.newBenBank,
        bankClabe: state.newBenClabe,
        currency: 'MXN',
        creditDaysDefault: Number(state.newBenCreditDays),
        creditLimitAmount: Number(state.newBenCreditLimit),
        defaultAccountingAccountCode: state.newBenAccountCode,
      };

      await api.createDisbursementBeneficiary(payload);
      state.setActionSuccess('Beneficiario registrado exitosamente.');
      state.setShowNewBeneficiaryModal(false);
      await loadData();
    } catch (err: any) {
      state.setActionError(`Error al registrar beneficiario: ${err.message || err}`);
    }
  };

  const handleGenerateDiotBatch = async () => {
    try {
      const payload: GenerateDiotBatchFileDto = {
        companyId: selectedCompanyId,
        fiscalYear: state.diotYear,
        fiscalMonth: state.diotMonth,
        generatedByUser: userFullName,
      };

      const result = await api.generateDiotBatchFile(payload);
      state.setGeneratedBatch(result);
      state.setShowDiotBatchModal(true);
      await loadData();
    } catch (err: any) {
      state.setActionError(`Error al generar lote DIOT SAT: ${err.message || err}`);
    }
  };

  const downloadDiotTxtFile = () => {
    if (!state.generatedBatch) return;
    const blob = new Blob([state.generatedBatch.officialTxtContent], { type: 'text/plain;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = state.generatedBatch.downloadFileName || `DIOT_${state.diotYear}_${state.diotMonth}.txt`;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  };

  return {
    loadData,
    handleSearch,
    handleApproveContraReceipt,
    handleCancelContraReceipt,
    handleValidateTaxInvoice,
    handleCreateContraReceipt,
    handleRegisterTaxInvoice,
    handleCreateBeneficiary,
    handleGenerateDiotBatch,
    downloadDiotTxtFile,
  };
};

export type VendorContraReceiptOperations = ReturnType<typeof useVendorContraReceiptOperations>;
