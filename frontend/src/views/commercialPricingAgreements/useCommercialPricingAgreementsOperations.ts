import React from 'react';
import { api } from '../../api/client';
import { useCommercialPricingAgreementsState } from './useCommercialPricingAgreementsState';

type PricingState = ReturnType<typeof useCommercialPricingAgreementsState>;

export function useCommercialPricingAgreementsOperations(state: PricingState) {
  const {
    setLoading,
    setError,
    setSummary,
    setAgreements,
    setParameters,
    setRateMatrices,
    setIncidents,
    setAuthorizations,
    setShowAgreementModal,
    setShowParamModal,
    setShowRateMatrixModal,
    setShowVehicleRateModal,
    setShowIncidentModal,
    setShowResolveIncidentModal,
    setShowAuthModal,
    agreementForm,
    paramForm,
    rateMatrixForm,
    vehicleRateForm,
    incidentForm,
    resolveForm,
    authForm,
    quotePayload,
    setQuoteResult,
    setCalculatingQuote,
    setActionError,
    setActionSuccess,
  } = state;

  const loadData = async () => {
    setLoading(true);
    setError(null);
    setActionError(null);
    try {
      const [sumRes, agrRes, parRes, ratRes, incRes, autRes] = await Promise.all([
        api.pricingAgreements.getSummary(),
        api.pricingAgreements.getAgreements(),
        api.pricingAgreements.getParameters(),
        api.pricingAgreements.getRateMatrices(),
        api.pricingAgreements.getIncidents(),
        api.pricingAgreements.getAuthorizations(),
      ]);
      setSummary(sumRes);
      setAgreements(agrRes);
      setParameters(parRes);
      setRateMatrices(ratRes);
      setIncidents(incRes);
      setAuthorizations(autRes);
    } catch (err: any) {
      setError(err?.message || 'Error al sincronizar datos de la matriz de cotizaciones y convenios');
    } finally {
      setLoading(false);
    }
  };

  const handleSaveAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.pricingAgreements.saveAgreement(agreementForm);
      setActionSuccess('Convenio comercial guardado exitosamente.');
      setShowAgreementModal(false);
      await loadData();
    } catch (err: any) {
      setActionError('Error guardando convenio: ' + (err?.message || ''));
    }
  };

  const handleSaveParameter = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.pricingAgreements.saveParameter(paramForm);
      setActionSuccess('Parámetro operativo guardado exitosamente.');
      setShowParamModal(false);
      await loadData();
    } catch (err: any) {
      setActionError('Error guardando parámetro: ' + (err?.message || ''));
    }
  };

  const handleSaveRateMatrix = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.pricingAgreements.saveRateMatrix(rateMatrixForm);
      setActionSuccess('Matriz tarifaria guardada exitosamente.');
      setShowRateMatrixModal(false);
      await loadData();
    } catch (err: any) {
      setActionError('Error guardando matriz tarifaria: ' + (err?.message || ''));
    }
  };

  const handleAddVehicleRate = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.pricingAgreements.addVehicleRate(vehicleRateForm);
      setActionSuccess('Tarifa por categoría de vehículo guardada exitosamente.');
      setShowVehicleRateModal(false);
      await loadData();
    } catch (err: any) {
      setActionError('Error agregando tarifa por categoría: ' + (err?.message || ''));
    }
  };

  const handleRegisterIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.pricingAgreements.registerIncident(incidentForm);
      setActionSuccess('Incidencia comercial registrada exitosamente.');
      setShowIncidentModal(false);
      await loadData();
    } catch (err: any) {
      setActionError('Error registrando incidencia: ' + (err?.message || ''));
    }
  };

  const handleResolveIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.pricingAgreements.resolveIncident(resolveForm);
      setActionSuccess('Incidencia comercial resuelta exitosamente.');
      setShowResolveIncidentModal(false);
      await loadData();
    } catch (err: any) {
      setActionError('Error resolviendo incidencia: ' + (err?.message || ''));
    }
  };

  const handleSaveAuth = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.pricingAgreements.configureAuthorization(authForm);
      setActionSuccess('Permisos de gobernanza configurados exitosamente.');
      setShowAuthModal(false);
      await loadData();
    } catch (err: any) {
      setActionError('Error configurando permisos: ' + (err?.message || ''));
    }
  };

  const handleCalculateQuote = async () => {
    setCalculatingQuote(true);
    try {
      const res = await api.pricingAgreements.calculateQuote(quotePayload);
      setQuoteResult(res);
    } catch (err: any) {
      setActionError('Error en simulación de cotización: ' + (err?.message || ''));
    } finally {
      setCalculatingQuote(false);
    }
  };

  return {
    loadData,
    handleSaveAgreement,
    handleSaveParameter,
    handleSaveRateMatrix,
    handleAddVehicleRate,
    handleRegisterIncident,
    handleResolveIncident,
    handleSaveAuth,
    handleCalculateQuote,
  };
}
