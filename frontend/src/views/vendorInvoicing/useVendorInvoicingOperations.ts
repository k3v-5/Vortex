import { useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import { VendorInvoicingState } from './useVendorInvoicingState';

export const useVendorInvoicingOperations = (
  state: VendorInvoicingState,
  companyId: number
) => {
  const {
    setLoading,
    setFeedbackMessage,
    setDashboard,
    setInvoices,
    categoryFilter,
    satStatusFilter,
    newInvoiceForm,
    setShowNewInvoiceModal,
    selectedInvoice,
    validateSatForm,
    setShowValidateSatModal,
    approvalForm,
    setShowApprovalModal,
    selectedInvoiceIds,
    batchPostForm,
    setBatchPostResult,
    setSelectedInvoiceIds,
    setShowBatchPostModal,
    carrierComplementForm,
    setShowCarrierComplementModal,
    cancellationForm,
    setShowCancellationModal,
    setNewInvoiceForm,
    setBatchPostForm,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [dashRes, invRes] = await Promise.all([
        api.vendorInvoicing.getDashboardSummary(),
        api.vendorInvoicing.getInvoices({
          category: categoryFilter || undefined,
          status: satStatusFilter || undefined,
        }),
      ]);
      setDashboard(dashRes);
      setInvoices(invRes);
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: `Error al cargar información de Bóveda Fiscal CXP: ${err.message || 'Error de conexión'}`,
      });
    } finally {
      setLoading(false);
    }
  }, [categoryFilter, satStatusFilter, setDashboard, setFeedbackMessage, setInvoices, setLoading]);

  useEffect(() => {
    loadData();
    setNewInvoiceForm((prev) => ({ ...prev, companyId }));
    setBatchPostForm((prev) => ({ ...prev, companyId }));
  }, [loadData, companyId, setNewInvoiceForm, setBatchPostForm]);

  const handleRegisterInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.vendorInvoicing.registerInvoice({
        ...newInvoiceForm,
        companyId,
      });
      setFeedbackMessage({
        type: 'success',
        text: `Factura ${newInvoiceForm.series}-${newInvoiceForm.invoiceFolio} registrada exitosamente en Bóveda Fiscal.`,
      });
      setShowNewInvoiceModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: `Error al registrar factura: ${err.message || 'Fallo de validación'}`,
      });
    } finally {
      setLoading(false);
    }
  };

  const handleValidateSat = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoice) return;
    setLoading(true);
    try {
      await api.vendorInvoicing.validateSat({
        ...validateSatForm,
        invoiceId: selectedInvoice.id,
      });
      setFeedbackMessage({
        type: 'success',
        text: `Validación SAT y Lista Negra completada para la factura ${selectedInvoice.internalFolio}.`,
      });
      setShowValidateSatModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: `Fallo en validación SAT: ${err.message || 'Error en servicio'}`,
      });
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorizeInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoice) return;
    setLoading(true);
    try {
      const updated = await api.vendorInvoicing.authorizeInvoice({
        ...approvalForm,
        invoiceId: selectedInvoice.id,
      });
      setFeedbackMessage({
        type: 'success',
        text: `Factura ${selectedInvoice.internalFolio} autorizada con Sello Digital Criptográfico Control: ${updated.digitalSealSha256?.substring(0, 16)}...`,
      });
      setShowApprovalModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: `Error al autorizar factura: ${err.message || 'Rechazo de política'}`,
      });
    } finally {
      setLoading(false);
    }
  };

  const handleBatchPost = async (e: React.FormEvent) => {
    e.preventDefault();
    if (selectedInvoiceIds.length === 0) {
      setFeedbackMessage({
        type: 'error',
        text: 'Seleccione al menos una factura para contabilizar.',
      });
      return;
    }
    setLoading(true);
    try {
      const res = await api.vendorInvoicing.batchPost({
        ...batchPostForm,
        companyId,
        invoiceIds: selectedInvoiceIds,
      });
      setBatchPostResult(res);
      setFeedbackMessage({
        type: 'success',
        text: `Contabilización completada: ${res.totalSucceeded} facturas procesadas exitosamente en póliza CXP.`,
      });
      setSelectedInvoiceIds([]);
      setShowBatchPostModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: `Error en contabilización masiva: ${err.message || 'Error de póliza'}`,
      });
    } finally {
      setLoading(false);
    }
  };

  const handleAttachCarrierComplement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoice) return;
    setLoading(true);
    try {
      await api.vendorInvoicing.attachCarrierComplement({
        ...carrierComplementForm,
        invoiceId: selectedInvoice.id,
      });
      setFeedbackMessage({
        type: 'success',
        text: `Complemento Carta Porte de Transportista vinculado a factura ${selectedInvoice.internalFolio}.`,
      });
      setShowCarrierComplementModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: `Error al vincular Carta Porte: ${err.message || 'Validación rechazada'}`,
      });
    } finally {
      setLoading(false);
    }
  };

  const handleRecordCancellation = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoice) return;
    setLoading(true);
    try {
      await api.vendorInvoicing.recordCancellation({
        ...cancellationForm,
        invoiceId: selectedInvoice.id,
      });
      setFeedbackMessage({
        type: 'success',
        text: `Cancelación SAT de la factura ${selectedInvoice.internalFolio} registrada en bitácora fiscal.`,
      });
      setShowCancellationModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: `Error al cancelar factura: ${err.message || 'Rechazo de cancelación'}`,
      });
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleRegisterInvoice,
    handleValidateSat,
    handleAuthorizeInvoice,
    handleBatchPost,
    handleAttachCarrierComplement,
    handleRecordCancellation,
  };
};

export type VendorInvoicingOperations = ReturnType<typeof useVendorInvoicingOperations>;
