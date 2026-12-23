import { useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import type { CreateVendorPayableInvoiceRequest } from '../../types/modular-engine';
import type { VendorAccountsPayableState } from './useVendorAccountsPayableState';

export const useVendorAccountsPayableOperations = (
  state: VendorAccountsPayableState,
  companyId: number
) => {
  const {
    searchTerm,
    statusFilter,
    setInvoices,
    setAgingSummary,
    setLoading,
    selectedInvoice,
    newInvoiceForm,
    paymentForm,
    nettingForm,
    linkTripForm,
    matchPoForm,
    validateNotes,
    setIsNewInvoiceOpen,
    setIsValidateModalOpen,
    setIsDetailOpen,
    setIsApplyPaymentOpen,
    setIsNettingOpen,
    setIsLinkTripOpen,
    setIsMatchPoOpen,
    setError,
    setActionError,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [invRes, agingRes] = await Promise.all([
        api.vendorPayableMatching.getInvoices({ companyId, vendorSearch: searchTerm, status: statusFilter }),
        api.vendorPayableMatching.getAgingSummary(companyId),
      ]);
      if (invRes?.items) {
        setInvoices(invRes.items);
      }
      if (agingRes) {
        setAgingSummary(agingRes);
      }
    } catch (err: any) {
      setError(err?.message || 'Error cargando cuentas por pagar');
    } finally {
      setLoading(false);
    }
  }, [companyId, searchTerm, statusFilter, setInvoices, setAgingSummary, setLoading, setError]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleCreateInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const calculatedTotal =
        Number(newInvoiceForm.subtotal) +
        Number(newInvoiceForm.taxIva) -
        Number(newInvoiceForm.taxRetIva) -
        Number(newInvoiceForm.taxRetIsr);

      const payload: CreateVendorPayableInvoiceRequest = {
        ...newInvoiceForm,
        subtotal: Number(newInvoiceForm.subtotal),
        taxIva: Number(newInvoiceForm.taxIva),
        taxRetIva: Number(newInvoiceForm.taxRetIva),
        taxRetIsr: Number(newInvoiceForm.taxRetIsr),
        totalAmount: calculatedTotal > 0 ? calculatedTotal : Number(newInvoiceForm.totalAmount),
        exchangeRate: Number(newInvoiceForm.exchangeRate) || 1.0,
      };

      await api.vendorPayableMatching.createInvoice(payload, companyId);
      setIsNewInvoiceOpen(false);
      loadData();
    } catch (err: unknown) {
      setActionError(`Error al registrar factura: ${err instanceof Error ? err.message : String(err)}`);
    }
  };

  const handleValidateInvoice = async (approved: boolean) => {
    if (!selectedInvoice) return;
    try {
      await api.vendorPayableMatching.validateInvoice(
        {
          invoiceId: selectedInvoice.id,
          isApproved: approved,
          approvalNotes: validateNotes,
        },
        companyId
      );
      setIsValidateModalOpen(false);
      setIsDetailOpen(false);
      loadData();
    } catch (err: unknown) {
      setActionError(`Error en validación: ${err instanceof Error ? err.message : String(err)}`);
    }
  };

  const handleApplyPayment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoice) return;
    try {
      await api.vendorPayableMatching.applyPayment(
        {
          ...paymentForm,
          invoiceId: selectedInvoice.id,
          appliedAmount: Number(paymentForm.appliedAmount),
        },
        companyId
      );
      setIsApplyPaymentOpen(false);
      setIsDetailOpen(false);
      loadData();
    } catch (err: unknown) {
      setActionError(`Error al aplicar pago: ${err instanceof Error ? err.message : String(err)}`);
    }
  };

  const handleApplyNetting = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoice) return;
    try {
      await api.vendorPayableMatching.createCustomerNetting(
        {
          ...nettingForm,
          vendorPayableInvoiceId: selectedInvoice.id,
          nettingAmount: Number(nettingForm.nettingAmount),
        },
        companyId
      );
      setIsNettingOpen(false);
      setIsDetailOpen(false);
      loadData();
    } catch (err: unknown) {
      setActionError(`Error al aplicar neteo: ${err instanceof Error ? err.message : String(err)}`);
    }
  };

  const handleLinkTrip = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoice) return;
    try {
      await api.vendorPayableMatching.linkTrip(
        {
          ...linkTripForm,
          invoiceId: selectedInvoice.id,
          allocatedAmount: Number(linkTripForm.allocatedAmount),
        },
        companyId
      );
      setIsLinkTripOpen(false);
      setIsDetailOpen(false);
      loadData();
    } catch (err: unknown) {
      setActionError(`Error al asociar viaje: ${err instanceof Error ? err.message : String(err)}`);
    }
  };

  const handleMatchPo = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoice) return;
    try {
      await api.vendorPayableMatching.matchPurchaseOrder(
        {
          ...matchPoForm,
          invoiceId: selectedInvoice.id,
          matchedAmount: Number(matchPoForm.matchedAmount),
        },
        companyId
      );
      setIsMatchPoOpen(false);
      setIsDetailOpen(false);
      loadData();
    } catch (err: unknown) {
      setActionError(`Error al conciliar con Orden de Compra: ${err instanceof Error ? err.message : String(err)}`);
    }
  };

  return {
    loadData,
    handleCreateInvoice,
    handleValidateInvoice,
    handleApplyPayment,
    handleApplyNetting,
    handleLinkTrip,
    handleMatchPo,
  };
};

export type VendorAccountsPayableOperations = ReturnType<typeof useVendorAccountsPayableOperations>;
