import { useCallback } from 'react';
import { api, getActiveCompanyId } from '../../api/client';
import type {
  StampFreightInvoiceCommand,
  CancelFreightInvoiceCommand,
  InjectAddendaCommand,
  CreateFreightInvoiceCommand,
  UpdateFreightBillingConfigCommand,
  FreightInvoiceStatus,
} from '../../types/modular-engine';
import type { FreightBillingState } from './useFreightBillingState';

export const useFreightBillingOperations = (state: FreightBillingState, companyId?: number) => {
  const activeCompanyId = companyId ?? getActiveCompanyId();

  const loadData = useCallback(async () => {
    state.setLoading(true);
    try {
      const [invRes, tripsRes, addendasRes, configRes, statsRes, customersRes] = await Promise.all([
        api.getFreightInvoices(
          activeCompanyId,
          1,
          50,
          state.searchTerm,
          state.statusFilter !== 'TODOS' ? (state.statusFilter as FreightInvoiceStatus) : undefined
        ),
        api.getPendingTripsToBill(activeCompanyId),
        api.getAddendaDefinitions(activeCompanyId),
        api.getFreightBillingConfig(activeCompanyId),
        api.getFreightBillingStats(activeCompanyId),
        api.getCreditCustomers({ companyId: activeCompanyId }),
      ]);

      state.setInvoices(invRes.items || []);
      state.setPendingTrips(tripsRes || []);
      state.setAddendaDefs(addendasRes || []);
      state.setConfig(configRes);
      state.setStats(statsRes);
      state.setCustomers(customersRes || []);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error desconocido';
      state.setActionMessage({ text: `Error al cargar datos: ${message}`, type: 'error' });
    } finally {
      state.setLoading(false);
    }
  }, [activeCompanyId, state.searchTerm, state.statusFilter]);

  const handleStampInvoice = async () => {
    if (!state.stampModalInvoice) return;
    state.setLoading(true);
    try {
      const cmd: StampFreightInvoiceCommand = {
        invoiceId: state.stampModalInvoice.id,
        requestedByUser: 'USER_FACTURACION',
        forceFailoverPac: state.forceFailover,
      };

      const res = await api.stampFreightInvoice(state.stampModalInvoice.id, cmd);
      state.setActionMessage({
        text: `¡Factura ${state.stampModalInvoice.folio} timbrada exitosamente! UUID: ${res.fiscalUuid} via PAC ${res.pacUsed} ${res.wasFailover ? '(Failover Contingencia)' : ''}`,
        type: 'success',
      });
      state.setStampModalInvoice(null);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error de PAC';
      state.setActionMessage({ text: `Error al timbrar con PAC: ${message}`, type: 'error' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleCancelInvoice = async () => {
    if (!state.cancelModalInvoice) return;
    state.setLoading(true);
    try {
      const cmd: CancelFreightInvoiceCommand = {
        invoiceId: state.cancelModalInvoice.id,
        reasonCode: state.cancelForm.reasonCode,
        substituteUuid: state.cancelForm.substituteUuid,
        reasonDescription: state.cancelForm.reasonDescription,
        requestedByUser: 'ADMIN_FACTURAS',
        hasCounterReceipt: state.cancelForm.hasCounterReceipt,
        isTripSettled: state.cancelForm.isTripSettled,
      };

      const res = await api.cancelFreightInvoice(state.cancelModalInvoice.id, cmd);
      state.setActionMessage({
        text: `Factura ${state.cancelModalInvoice.folio} cancelada formalmente ante el SAT. Acuse Fiscal: ${res.acuseXmlSha256.substring(0, 16)}...`,
        type: 'info',
      });
      state.setCancelModalInvoice(null);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error SAT';
      state.setActionMessage({ text: `Cancelación rechazada: ${message}`, type: 'error' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleInjectAddenda = async () => {
    if (!state.addendaModalInvoice) return;
    state.setLoading(true);
    try {
      const cmd: InjectAddendaCommand = {
        invoiceId: state.addendaModalInvoice.id,
        purchaseOrderNumber: state.addendaForm.poNumber,
        deliveryNoteNumber: state.addendaForm.deliveryNote,
        cedisStoreCode: state.addendaForm.storeCedis,
      };

      const res = await api.injectAddenda(state.addendaModalInvoice.id, cmd);
      state.setActionMessage({
        text: `Addenda tipo ${res.addendaType} inyectada exitosamente con O.C. ${res.purchaseOrderNumber}.`,
        type: 'success',
      });
      state.setAddendaModalInvoice(null);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error en validación';
      state.setActionMessage({ text: `Error al generar Addenda: ${message}`, type: 'error' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleCreateMassInvoice = async () => {
    if (state.selectedTripIds.length === 0) {
      state.setActionMessage({ text: 'Debe seleccionar al menos un viaje para emitir la factura de flete.', type: 'error' });
      return;
    }

    state.setLoading(true);
    try {
      const cmd: CreateFreightInvoiceCommand = {
        companyId: activeCompanyId,
        customerId: state.newInvoiceForm.customerId,
        customerName: state.newInvoiceForm.customerName,
        customerRfc: state.newInvoiceForm.customerRfc,
        customerTaxRegime: state.newInvoiceForm.taxRegime,
        customerZipCode: state.newInvoiceForm.customerZipCode,
        cfdiUse: state.newInvoiceForm.cfdiUse,
        paymentMethod: state.newInvoiceForm.paymentMethod,
        paymentForm: state.newInvoiceForm.paymentForm,
        isBorderZone: state.newInvoiceForm.isBorderZone,
        applyVatRetention: state.newInvoiceForm.applyVatRetention,
        hasAddenda: state.newInvoiceForm.hasAddenda,
        addendaType: state.newInvoiceForm.addendaType,
        hasCartaPorteComplement: state.newInvoiceForm.hasCartaPorte,
        selectedTripIds: state.selectedTripIds,
      };

      const res = await api.createFreightInvoice(cmd);
      state.setActionMessage({
        text: `Factura ${res.folio} generada con ${state.selectedTripIds.length} viajes. Total: $${res.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN.`,
        type: 'success',
      });
      state.setSelectedTripIds([]);
      state.setNewInvoiceModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error en emisión';
      state.setActionMessage({ text: `Error al crear factura: ${message}`, type: 'error' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleViewDetail = async (id: number) => {
    state.setLoading(true);
    try {
      const detail = await api.getFreightInvoiceById(id);
      state.setDetailModalInvoice(detail);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error desconocido';
      state.setActionMessage({ text: `Error al consultar detalle: ${message}`, type: 'error' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleSaveConfig = async () => {
    if (!state.config) return;
    state.setLoading(true);
    try {
      const cmd: UpdateFreightBillingConfigCommand = {
        companyId: activeCompanyId,
        defaultSeries: state.config.defaultSeries,
        primaryPacProvider: state.config.primaryPacProvider,
        primaryPacUrl: state.config.primaryPacUrl,
        secondaryPacProvider: state.config.secondaryPacProvider,
        secondaryPacUrl: state.config.secondaryPacUrl,
        enableAutomaticFailover: state.config.enableAutomaticFailover,
        pacTimeoutSeconds: state.config.pacTimeoutSeconds,
        defaultPaymentMethod: state.config.defaultPaymentMethod,
        defaultPaymentForm: state.config.defaultPaymentForm,
        requiresAddendaStrictValidation: state.config.requiresAddendaStrictValidation,
        enforceNoCancelWithReceiptRule: state.config.enforceNoCancelWithReceiptRule,
      };
      await api.updateFreightBillingConfig(cmd);
      state.setActionMessage({ text: 'Configuración fiscal actualizada exitosamente.', type: 'success' });
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error desconocido';
      state.setActionMessage({ text: `Error al actualizar: ${message}`, type: 'error' });
    } finally {
      state.setLoading(false);
    }
  };

  return {
    activeCompanyId,
    loadData,
    handleStampInvoice,
    handleCancelInvoice,
    handleInjectAddenda,
    handleCreateMassInvoice,
    handleViewDetail,
    handleSaveConfig,
  };
};

export type FreightBillingOperations = ReturnType<typeof useFreightBillingOperations>;
