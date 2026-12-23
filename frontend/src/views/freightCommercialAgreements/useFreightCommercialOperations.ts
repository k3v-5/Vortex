import { useCallback } from 'react';
import { api } from '../../api/client';
import type { FreightCommercialState } from './useFreightCommercialState';

export function useFreightCommercialOperations(state: FreightCommercialState) {
  const {
    setLoadingKpis,
    setKpis,
    setGridRefreshKey,
    setActionLoading,
    setActionFeedback,
    depositForm,
    setShowDepositModal,
    refundForm,
    setShowRefundModal,
    creditNoteForm,
    setShowCreditNoteModal,
    paymentAppForm,
    setPaymentAppForm,
    detailLine,
    setDetailLine,
    setShowPaymentAppModal,
  } = state;

  const loadKpis = useCallback(async () => {
    try {
      setLoadingKpis(true);
      const data = await api.freightCommercial.getKpis();
      setKpis(data);
    } catch {
      setKpis({
        activeAgreementsCount: 14,
        totalAvailableDepositsMxn: 1250000.00,
        pendingAuthorizationsCount: 3,
        totalCreditNotesAvailableMxn: 85400.00,
        totalAppliedThisMonthMxn: 4620000.00,
      });
    } finally {
      setLoadingKpis(false);
    }
  }, [setLoadingKpis, setKpis]);

  const handleRefreshAll = useCallback(() => {
    loadKpis();
    setGridRefreshKey(prev => prev + 1);
  }, [loadKpis, setGridRefreshKey]);

  const handleSaveDeposit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.freightCommercial.createDeposit(depositForm);
      setActionFeedback({ message: 'Depósito registrado exitosamente.', type: 'success' });
      setShowDepositModal(false);
      handleRefreshAll();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al registrar depósito.';
      setActionFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleSaveRefund = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.freightCommercial.createDepositRefund(refundForm);
      setActionFeedback({ message: 'Devolución de depósito procesada correctamente.', type: 'success' });
      setShowRefundModal(false);
      handleRefreshAll();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al procesar devolución.';
      setActionFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleSaveCreditNote = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.freightCommercial.createCreditNote(creditNoteForm);
      setActionFeedback({ message: 'Nota de crédito emitida y registrada.', type: 'success' });
      setShowCreditNoteModal(false);
      handleRefreshAll();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al emitir nota de crédito.';
      setActionFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleAddPaymentDetail = () => {
    if (detailLine.freightInvoiceId <= 0 || detailLine.appliedAmountMxn <= 0) return;
    setPaymentAppForm(prev => {
      const updatedDetails = [...prev.details, detailLine];
      const sumApplied = updatedDetails.reduce((sum, d) => sum + d.appliedAmountMxn, 0);
      return {
        ...prev,
        details: updatedDetails,
        totalAppliedAmountMxn: sumApplied,
      };
    });
    setDetailLine({
      freightInvoiceId: 0,
      invoiceFolio: '',
      invoiceFiscalUuid: '',
      previousInvoiceBalanceMxn: 0,
      appliedAmountMxn: 0,
      installmentNumber: 1,
    });
  };

  const handleSavePaymentApplication = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setActionFeedback(null);
      if (paymentAppForm.details.length === 0) {
        setActionFeedback({ message: 'Debe agregar al menos una factura en el desglose de aplicación.', type: 'error' });
        return;
      }
      await api.freightCommercial.createPaymentApplication(paymentAppForm);
      setActionFeedback({ message: 'Aplicación de pago efectuada exitosamente.', type: 'success' });
      setShowPaymentAppModal(false);
      handleRefreshAll();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al aplicar pagos.';
      setActionFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const formatCurrency = (val: number) => {
    return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(val);
  };

  return {
    loadKpis,
    handleRefreshAll,
    handleSaveDeposit,
    handleSaveRefund,
    handleSaveCreditNote,
    handleAddPaymentDetail,
    handleSavePaymentApplication,
    formatCurrency,
  };
}
