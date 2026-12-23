import { useCallback } from 'react';
import { api } from '../../api/client';
import type { FuelDieselAuditState } from './useFuelDieselAuditState';

export interface FuelDieselAuditOperations {
  loadAllData: () => Promise<void>;
  handleCreateVoucher: (e: React.FormEvent) => Promise<void>;
  handleRegisterDispensation: (e: React.FormEvent) => Promise<void>;
  handleAuditEcm: (e: React.FormEvent) => Promise<void>;
  handleInvestigateAnomaly: (e: React.FormEvent) => Promise<void>;
  handleReconcileInvoice: (e: React.FormEvent) => Promise<void>;
  handleUpsertPricing: (e: React.FormEvent) => Promise<void>;
}

export const useFuelDieselAuditOperations = (
  state: FuelDieselAuditState
): FuelDieselAuditOperations => {
  const loadAllData = useCallback(async () => {
    state.setLoading(true);
    try {
      const [dash, vchs, disps, ecms, cards, prcs] = await Promise.all([
        api.fuelDieselAudit.getDashboardSummary(state.selectedCompanyId),
        api.fuelDieselAudit.getVouchers(state.selectedCompanyId, state.statusFilter || undefined),
        api.fuelDieselAudit.getDispensations(state.selectedCompanyId, state.statusFilter || undefined),
        api.fuelDieselAudit.getEcmAudits(state.selectedCompanyId, state.onlyAnomaliesFilter ? true : undefined),
        api.fuelDieselAudit.getExternalCards(state.selectedCompanyId),
        api.fuelDieselAudit.getTerminalPricings(state.selectedCompanyId),
      ]);
      state.setDashboard(dash);
      state.setVouchers(vchs);
      state.setDispensations(disps);
      state.setEcmAudits(ecms);
      state.setExternalCards(cards);
      state.setTerminalPricings(prcs);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar datos de combustible';
      state.setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      state.setLoading(false);
    }
  }, [state.selectedCompanyId, state.statusFilter, state.onlyAnomaliesFilter]);

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setLoading(true);
    state.setFeedbackMessage(null);
    try {
      const res = await api.fuelDieselAudit.createVoucher({
        ...state.voucherForm,
        companyId: state.selectedCompanyId,
      });
      state.setFeedbackMessage({
        type: 'success',
        text: `Vale de combustible ${res.voucherFolio} generado exitosamente (${res.status}).`,
      });
      state.setShowVoucherModal(false);
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al generar vale de diésel';
      state.setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      state.setLoading(false);
    }
  };

  const handleRegisterDispensation = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setLoading(true);
    state.setFeedbackMessage(null);
    try {
      const res = await api.fuelDieselAudit.registerDispensation({
        ...state.dispensationForm,
        companyId: state.selectedCompanyId,
        fuelVoucherId: state.selectedVoucherForDispense?.id || state.dispensationForm.fuelVoucherId,
      });
      state.setFeedbackMessage({
        type: 'success',
        text: `Despacho registrado con éxito. Ticket: ${res.dispensationTicketFolio}. Rendimiento calculado: ${res.calculatedKmPerLiter} km/L. Folio de Control verificado.`,
      });
      state.setShowDispensationModal(false);
      state.setSelectedVoucherForDispense(null);
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar despacho de combustible';
      state.setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      state.setLoading(false);
    }
  };

  const handleAuditEcm = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setLoading(true);
    state.setFeedbackMessage(null);
    try {
      const res = await api.fuelDieselAudit.auditEcmPerformance({
        ...state.ecmForm,
        companyId: state.selectedCompanyId,
      });
      state.setFeedbackMessage({
        type: res.anomalyDetected ? 'error' : 'success',
        text: `Auditoría ECM procesada. Clasificación: ${res.anomalyClassification}. Varianza: ${res.variancePercentage}%.`,
      });
      state.setShowEcmAuditModal(false);
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al procesar auditoría telemática ECM';
      state.setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      state.setLoading(false);
    }
  };

  const handleInvestigateAnomaly = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setLoading(true);
    state.setFeedbackMessage(null);
    try {
      const res = await api.fuelDieselAudit.investigateAnomaly(state.investigateForm);
      state.setFeedbackMessage({
        type: 'success',
        text: `Dictamen registrado para la unidad ${res.tractorEconomicNumber}. Estatus actualizado a ${res.anomalyClassification}.`,
      });
      state.setShowInvestigateModal(false);
      state.setSelectedAuditRecord(null);
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al dictaminar investigación';
      state.setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      state.setLoading(false);
    }
  };

  const handleReconcileInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setLoading(true);
    state.setFeedbackMessage(null);
    try {
      const res = await api.fuelDieselAudit.reconcileInvoice({
        ...state.reconcileForm,
        companyId: state.selectedCompanyId,
        fuelDispensationIds: state.selectedDispensationsForRecon,
      });
      state.setReconciliationResult(res);
      state.setFeedbackMessage({
        type: 'success',
        text: res.statusSummary,
      });
      state.setShowReconcileModal(false);
      state.setSelectedDispensationsForRecon([]);
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al conciliar combustible con CXP';
      state.setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      state.setLoading(false);
    }
  };

  const handleUpsertPricing = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setLoading(true);
    state.setFeedbackMessage(null);
    try {
      const res = await api.fuelDieselAudit.upsertTerminalPricing({
        ...state.pricingForm,
        companyId: state.selectedCompanyId,
      });
      state.setFeedbackMessage({
        type: 'success',
        text: `Precio oficial TAR ${res.terminalZoneCode} actualizado a $${res.finalPumpPriceWithTax.toFixed(2)} MXN con impuestos.`,
      });
      state.setShowPricingModal(false);
      await loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al actualizar precio TAR';
      state.setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      state.setLoading(false);
    }
  };

  return {
    loadAllData,
    handleCreateVoucher,
    handleRegisterDispensation,
    handleAuditEcm,
    handleInvestigateAnomaly,
    handleReconcileInvoice,
    handleUpsertPricing,
  };
};
