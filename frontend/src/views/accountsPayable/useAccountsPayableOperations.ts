import React, { useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import { AccountsPayableState } from './useAccountsPayableState';

export function useAccountsPayableOperations(
  state: AccountsPayableState,
  companyId: number
) {
  const {
    setLoading,
    setStatusMessage,
    setDashboardSummary,
    setInvoices,
    setContrarecibos,
    setSchedules,
    setBankAccounts,
    statusFilter,
    newInvoice,
    newContraRecibo,
    authContraReciboForm,
    newSchedule,
    selectedContraReciboForAuth,
    setShowInvoiceModal,
    setShowContraReciboModal,
    setShowAuthorizeModal,
    setShowScheduleModal,
    setSelectedContraReciboForAuth,
    resetNewInvoice,
    resetNewContraRecibo,
    resetNewSchedule,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setStatusMessage(null);
    try {
      const summary = await api.getAccountsPayableDashboardSummary(companyId);
      setDashboardSummary(summary);

      const invList = await api.getVendorInvoices(companyId, statusFilter === 'ALL' ? undefined : statusFilter);
      setInvoices(invList);

      const crList = await api.getContraRecibos(companyId);
      setContrarecibos(crList);

      const schList = await api.getPaymentSchedules(companyId);
      setSchedules(schList);

      const accounts = await api.getBankAccounts(companyId);
      setBankAccounts(accounts);
    } catch {
      setStatusMessage({
        text: 'Error connecting to Accounts Payable service.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  }, [companyId, statusFilter, setLoading, setStatusMessage, setDashboardSummary, setInvoices, setContrarecibos, setSchedules, setBankAccounts]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleCreateInvoice = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    setLoading(true);
    try {
      await api.createVendorInvoice(newInvoice, companyId);
      setStatusMessage({
        text: `Invoice ${newInvoice.series}-${newInvoice.folio} recorded and validated successfully.`,
        type: 'success',
      });
      setShowInvoiceModal(false);
      resetNewInvoice();
      loadData();
    } catch {
      setStatusMessage({
        text: 'Unable to register invoice. Verify tax fields or three-way matching variance.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateContraRecibo = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    if (newContraRecibo.invoiceIds.length === 0) {
      setStatusMessage({ text: 'Select at least one invoice to generate a contra-receipt.', type: 'error' });
      return;
    }
    setLoading(true);
    try {
      const created = await api.createContraRecibo(newContraRecibo, companyId);
      setStatusMessage({
        text: `Contra-receipt ${created.folio} issued successfully for $${created.totalAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })} MXN.`,
        type: 'success',
      });
      setShowContraReciboModal(false);
      resetNewContraRecibo();
      loadData();
    } catch {
      setStatusMessage({ text: 'Error generating contra-receipt voucher.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorizeContraRecibo = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    if (!selectedContraReciboForAuth) return;
    setLoading(true);
    try {
      await api.authorizeContraRecibo(selectedContraReciboForAuth.id, authContraReciboForm, companyId);
      setStatusMessage({
        text: `Contra-receipt ${selectedContraReciboForAuth.folio} authorized for treasury payout.`,
        type: 'success',
      });
      setShowAuthorizeModal(false);
      setSelectedContraReciboForAuth(null);
      loadData();
    } catch {
      setStatusMessage({ text: 'Error authorizing contra-receipt.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSchedule = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    if (newSchedule.contraReciboIds.length === 0) {
      setStatusMessage({ text: 'Select at least one authorized contra-receipt for the disbursement batch.', type: 'error' });
      return;
    }
    setLoading(true);
    try {
      const created = await api.createPaymentSchedule(newSchedule, companyId);
      setStatusMessage({
        text: `Disbursement batch ${created.batchFolio} scheduled for $${created.totalDisbursementAmountMxn.toLocaleString('en-US', { minimumFractionDigits: 2 })} MXN.`,
        type: 'success',
      });
      setShowScheduleModal(false);
      resetNewSchedule();
      loadData();
    } catch {
      setStatusMessage({ text: 'Error generating disbursement batch schedule.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleCreateInvoice,
    handleCreateContraRecibo,
    handleAuthorizeContraRecibo,
    handleCreateSchedule,
  };
}

export type AccountsPayableOperations = ReturnType<typeof useAccountsPayableOperations>;
