import React, { useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import { VendorPortalState } from './useVendorPortalState';

export const useVendorPortalOperations = (
  state: VendorPortalState,
  companyId: number,
  currentUser: { fullName?: string; username?: string } | null
) => {
  const notify = useCallback(
    (type: 'success' | 'error' | 'info', message: string) => {
      state.setNotification({ type, message });
      setTimeout(() => state.setNotification(null), 7000);
    },
    [state]
  );

  const loadData = useCallback(async () => {
    state.setLoading(true);
    try {
      const [dash, dlist, pinv, comp] = await Promise.all([
        api.getVendorPortalDashboardSummary(companyId),
        api.getDockAppointments(companyId),
        api.getPreInvoices(companyId),
        api.checkVendorComplianceStatus(companyId, 1),
      ]);

      state.setDashboard(dash);
      state.setAppointments(dlist);
      state.setPreInvoices(pinv);
      state.setComplianceStatus(comp);
    } catch (err: any) {
      notify('error', `Error al cargar datos del portal de proveedores: ${err.message}`);
    } finally {
      state.setLoading(false);
    }
  }, [companyId, state, notify]);

  useEffect(() => {
    loadData();
  }, [companyId]);

  const handleScheduleAppointment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.scheduleDockAppointment({
        ...state.appointmentPayload,
        companyId,
      });
      notify('success', `Cita de muelle agendada con éxito: Folio ${res.folio}`);
      state.setShowAppointmentModal(false);
      loadData();
    } catch (err: any) {
      notify('error', `Error al agendar cita: ${err.message}`);
    }
  };

  const handleCheckInAppointment = async (appointmentId: number) => {
    try {
      const res = await api.checkInDockAppointment({
        appointmentId,
        actualArrivalUtc: new Date().toISOString(),
        checkInBy: 'Oficial Caseta Automática',
      });
      notify(
        res.status === 'CUARENTENA_PATIO' ? 'error' : 'success',
        `Check-in procesado: Estatus '${res.status}'. ${res.remarks}`
      );
      loadData();
    } catch (err: any) {
      notify('error', `Error en check-in de muelle: ${err.message}`);
    }
  };

  const handleSubmitPreInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.submitPreInvoice({
        ...state.preInvoicePayload,
        companyId,
      });
      notify(
        res.status === 'PRE_VALIDADA' ? 'success' : 'error',
        `Pre-factura ${res.folio}: Estatus '${res.status}'. ${res.validationMessage}`
      );
      state.setShowPreInvoiceModal(false);
      loadData();
    } catch (err: any) {
      notify('error', `Error al enviar pre-factura: ${err.message}`);
    }
  };

  const handleAuthorizePreInvoice = async (id: number) => {
    try {
      const userName = currentUser?.fullName || currentUser?.username || 'Auditor CxP';
      const res = await api.authorizePreInvoice(id, userName);
      notify('success', `Pre-factura ${res.folio} autorizada para programación de pago CxP.`);
      loadData();
    } catch (err: any) {
      notify('error', `Error al autorizar pre-factura: ${err.message}`);
    }
  };

  const handleAddObservation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.addPreInvoiceObservation(state.observationPayload);
      notify('success', 'Observación registrada exitosamente.');
      state.setSelectedSubmissionForObs(null);
      loadData();
    } catch (err: any) {
      notify('error', `Error al agregar observación: ${err.message}`);
    }
  };

  const handleUploadDocument = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.uploadVendorComplianceDocument({
        ...state.docPayload,
        companyId,
      });
      notify('success', `Documento ${res.documentType} subido con éxito.`);
      state.setShowUploadDocModal(false);
      loadData();
    } catch (err: any) {
      notify('error', `Error al subir documento: ${err.message}`);
    }
  };

  const handleCreateAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.createVendorPortalAccount({
        ...state.accountPayload,
        companyId,
      });
      notify('success', `Cuenta creada con éxito para '${res.userName}'.`);
      state.setShowAccountModal(false);
      loadData();
    } catch (err: any) {
      notify('error', `Error al crear cuenta: ${err.message}`);
    }
  };

  return {
    notify,
    loadData,
    handleScheduleAppointment,
    handleCheckInAppointment,
    handleSubmitPreInvoice,
    handleAuthorizePreInvoice,
    handleAddObservation,
    handleUploadDocument,
    handleCreateAccount,
  };
};

export type VendorPortalOperations = ReturnType<typeof useVendorPortalOperations>;
