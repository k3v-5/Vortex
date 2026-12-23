import { useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import { CommercialPricingState } from './useCommercialPricingState';

export const useCommercialPricingOperations = (state: CommercialPricingState) => {
  const {
    selectedCompanyId,
    setLoading,
    setErrorMessage,
    setSuccessMessage,
    setSummary,
    setQuotations,
    setRateConfigs,
    setManeuverRates,
    setClauses,
    setCalcForm,
    setNewQuoteForm,
    calcForm,
    setCalcResult,
    setIsCalculating,
    newQuoteForm,
    setShowNewQuoteModal,
    selectedQuotation,
    actorName,
    isSecondLevel,
    authNotes,
    setShowAuthModal,
    rejectReason,
    setShowRejectModal,
    setShowConvertModal,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setErrorMessage(null);
    try {
      const [sumRes, quotRes, ratesRes, maneuversRes, clausesRes] = await Promise.all([
        api.getCommercialPricingSummary(selectedCompanyId),
        api.getCommercialQuotations({ companyId: selectedCompanyId }),
        api.getPricingRateConfigs(selectedCompanyId, false),
        api.getCommercialManeuverRates(selectedCompanyId, false),
        api.getCommercialQuotationClauses(selectedCompanyId),
      ]);

      setSummary(sumRes);
      setQuotations(quotRes);
      setRateConfigs(ratesRes);
      setManeuverRates(maneuversRes);
      setClauses(clausesRes);
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al cargar información del módulo de Pricing.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, setLoading, setErrorMessage, setSummary, setQuotations, setRateConfigs, setManeuverRates, setClauses]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
    setCalcForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setNewQuoteForm((prev) => ({
      ...prev,
      companyId: selectedCompanyId,
    }));
  }, [selectedCompanyId, loadData, setCalcForm, setNewQuoteForm]);

  const handleCalculateRouteQuote = async () => {
    setIsCalculating(true);
    try {
      const res = await api.calculateRouteQuote({ ...calcForm, companyId: selectedCompanyId });
      setCalcResult(res);
      setSuccessMessage('Cálculo de ruta y margen completado.');
    } catch (err: any) {
      setErrorMessage(err.message || 'Error en cálculo interactivo de cotización.');
    } finally {
      setIsCalculating(false);
    }
  };

  const handleCreateQuotation = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMessage(null);
    try {
      const created = await api.createCommercialQuotation({ ...newQuoteForm, companyId: selectedCompanyId });
      setSuccessMessage(`Cotización ${created.quotationFolio} generada exitosamente con Folio de Control.`);
      setShowNewQuoteModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al emitir cotización.');
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorize = async () => {
    if (!selectedQuotation) return;
    setLoading(true);
    try {
      const res = await api.authorizeQuotation({
        quotationId: selectedQuotation.id,
        authorizedByUser: actorName,
        isSecondLevelApproval: isSecondLevel,
        authorizationNotes: authNotes,
      });
      setSuccessMessage(`Cotización ${res.quotationFolio} autorizada con éxito.`);
      setShowAuthModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Fallo al autorizar margen.');
    } finally {
      setLoading(false);
    }
  };

  const handleReject = async () => {
    if (!selectedQuotation) return;
    setLoading(true);
    try {
      const res = await api.rejectQuotation({
        quotationId: selectedQuotation.id,
        rejectedByUser: actorName,
        rejectionReason: rejectReason,
      });
      setSuccessMessage(`Cotización ${res.quotationFolio} ha sido rechazada.`);
      setShowRejectModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Fallo al rechazar cotización.');
    } finally {
      setLoading(false);
    }
  };

  const handleConvertToAgreement = async () => {
    if (!selectedQuotation) return;
    setLoading(true);
    try {
      const res = await api.convertToAgreement({
        quotationId: selectedQuotation.id,
        authorizedByUser: actorName,
      });
      setSuccessMessage(`Cotización ${res.quotationFolio} convertida exitosamente a convenio ${res.convertedToAgreementCode}.`);
      setShowConvertModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Fallo al convertir cotización en convenio.');
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleCalculateRouteQuote,
    handleCreateQuotation,
    handleAuthorize,
    handleReject,
    handleConvertToAgreement,
  };
};
