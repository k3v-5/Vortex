import React from 'react';
import { api, getActiveCompanyId } from '../../api/client';
import { CollectionsAndAgingState } from './useCollectionsAndAgingState';

export function useCollectionsAndAgingOperations(state: CollectionsAndAgingState) {
  const {
    setLoading,
    bucketFilter,
    onlyOutstanding,
    setDashboard,
    setAgingSummary,
    setInvoices,
    setForecasts,
    setBillingRules,
    setFeedbackMessage,
    newInvoiceForm,
    setShowNewInvoiceModal,
    newForecastForm,
    setShowNewForecastModal,
    selectedInvoice,
    forecasts,
    reconcileForm,
    setShowReconcileModal,
    addendaForm,
    setShowAddendaModal,
    selectedForecast,
    closeForecastForm,
    setShowCloseForecastModal,
  } = state;

  const loadData = async () => {
    setLoading(true);
    try {
      const [dashRes, agingRes, invRes, foreRes, rulesRes] = await Promise.all([
        api.collections.getDashboardSummary(),
        api.collections.getAgingSummary(),
        api.collections.getInvoices({
          bucket: bucketFilter || undefined,
          onlyOutstanding: onlyOutstanding,
        }),
        api.collections.getForecasts(),
        api.collections.getBillingRules(),
      ]);

      setDashboard(dashRes);
      setAgingSummary(agingRes);
      setInvoices(invRes || []);
      setForecasts(foreRes || []);
      setBillingRules(rulesRes || []);
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: err?.message || 'Error al conectar con la API de cobranza y aging. Verifica que los servicios estén activos.',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateInvoice = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    const activeCompanyId = getActiveCompanyId() || 1;
    try {
      await api.collections.createInvoice({
        companyId: activeCompanyId,
        invoiceFolio: newInvoiceForm.invoiceFolio,
        fiscalUuid: newInvoiceForm.fiscalUuid,
        customerId: Number(newInvoiceForm.customerId),
        customerCode: newInvoiceForm.customerCode,
        customerName: newInvoiceForm.customerName,
        assignmentOrderFolio: newInvoiceForm.assignmentOrderFolio,
        podFolio: newInvoiceForm.podFolio,
        issuedAtUtc: new Date().toISOString(),
        creditDaysAllowed: Number(newInvoiceForm.creditDaysAllowed),
        totalAmount: Number(newInvoiceForm.totalAmount),
        currencyCode: newInvoiceForm.currencyCode,
        notes: newInvoiceForm.notes,
      });

      setFeedbackMessage({ type: 'success', text: 'Factura registrada con éxito y clasificada en Aging AR.' });
      setShowNewInvoiceModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: `Error al crear factura: ${err.message}` });
    }
  };

  const handleCreateForecast = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    const activeCompanyId = getActiveCompanyId() || 1;
    try {
      await api.collections.createForecast({
        companyId: activeCompanyId,
        periodDescription: newForecastForm.periodDescription,
        cutoffDateUtc: new Date(newForecastForm.cutoffDateUtc).toISOString(),
        projectedPaymentDateUtc: new Date(newForecastForm.projectedPaymentDateUtc).toISOString(),
        notes: newForecastForm.notes,
        createdByUsername: 'planificador_financiero',
        initialInvoiceIds: newForecastForm.selectedInvoiceIds,
      });

      setFeedbackMessage({ type: 'success', text: 'Pronóstico de flujo de efectivo generado correctamente.' });
      setShowNewForecastModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: `Error al generar pronóstico: ${err.message}` });
    }
  };

  const handleReconcilePayment = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedInvoice) return;
    try {
      const forecastWithDetail = forecasts.flatMap((f) => f.details).find((d) => d.accountsReceivableInvoiceId === selectedInvoice.id);
      if (!forecastWithDetail) {
        setFeedbackMessage({
          type: 'error',
          text: 'Para conciliar con clave SPEI, la factura debe estar agregada en un corte de pronóstico de flujo.',
        });
        return;
      }

      await api.collections.reconcileForecast({
        forecastDetailId: forecastWithDetail.id,
        actualCollectedAmount: Number(reconcileForm.actualCollectedAmount),
        bankReferenceTrackingKey: reconcileForm.bankReferenceTrackingKey,
        reconciledByUsername: reconcileForm.reconciledByUsername,
        channel: reconcileForm.channel,
        notes: reconcileForm.notes,
      });

      setFeedbackMessage({ type: 'success', text: 'Abono conciliado con clave de rastreo SPEI y saldo actualizado.' });
      setShowReconcileModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: `Error al conciliar abono: ${err.message}` });
    }
  };

  const handleAttachAddenda = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedInvoice) return;
    try {
      await api.collections.attachAddenda({
        accountsReceivableInvoiceId: selectedInvoice.id,
        addendaType: addendaForm.addendaType,
        purchaseOrderNumber: addendaForm.purchaseOrderNumber,
        vendorGlnNumber: addendaForm.vendorGlnNumber,
        deliveryStoreOrCedisCode: addendaForm.deliveryStoreOrCedisCode,
        dockAppointmentNumber: addendaForm.dockAppointmentNumber,
        injectedXmlSnippet: `<addenda type="${addendaForm.addendaType}"><po>${addendaForm.purchaseOrderNumber}</po></addenda>`,
        customFields: {
          NumeroDepartamento: addendaForm.deptNumber,
          InstruccionesEspeciales: addendaForm.extraNotes,
        },
      });

      setFeedbackMessage({ type: 'success', text: `Addenda ${addendaForm.addendaType} validada e inyectada con éxito.` });
      setShowAddendaModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: `Error al adjuntar addenda: ${err.message}` });
    }
  };

  const handleCloseForecast = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedForecast) return;
    try {
      const res = await api.collections.closeForecast({
        forecastId: selectedForecast.id,
        closedByUsername: closeForecastForm.closedByUsername,
        closingNotes: closeForecastForm.closingNotes,
      });

      setFeedbackMessage({
        type: 'success',
        text: `Corte ${res.forecastFolio} cerrado exitosamente. Folio de Control generado: ${res.digitalSealSha256?.substring(0, 16)}...`,
      });
      setShowCloseForecastModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: `Error al cerrar corte: ${err.message}` });
    }
  };

  const handleRecalculateAging = async () => {
    try {
      const updatedCount = await api.collections.recalculateAging();
      setFeedbackMessage({
        type: 'success',
        text: `Antigüedad de saldos recalculada exitosamente para ${updatedCount} facturas.`,
      });
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: `Error al recalcular: ${err.message}` });
    }
  };

  return {
    loadData,
    handleCreateInvoice,
    handleCreateForecast,
    handleReconcilePayment,
    handleAttachAddenda,
    handleCloseForecast,
    handleRecalculateAging,
  };
}
