import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  CreateCommercialAgreementPayload,
  CreateRouteRateItemPayload,
  CommercialQuotationInputPayload,
  FreightQuotationResultDto,
} from '../../types/modular-engine';

interface UseCommercialAgreementsOperationsProps {
  selectedCompanyId: number;
  loadData: () => Promise<void>;
  setLoading: (val: boolean) => void;
  setErrorMsg: (msg: string | null) => void;
  setSuccessMsg: (msg: string | null) => void;
  activeTab: 'agreements' | 'routes' | 'quotations';
}

export function useCommercialAgreementsOperations({
  selectedCompanyId,
  loadData,
  setLoading,
  setErrorMsg,
  setSuccessMsg,
  activeTab,
}: UseCommercialAgreementsOperationsProps) {
  const [isAgreementModalOpen, setIsAgreementModalOpen] = useState(false);
  const [newAgreement, setNewAgreement] = useState<CreateCommercialAgreementPayload>({
    customerName: '',
    customerRfc: '',
    agreementType: 'DEDICADO',
    currency: 'MXN',
    agreedFixExchangeRate: 20.0,
    creditDays: 30,
    creditLimit: 0,
    effectiveStartDateUtc: new Date().toISOString().split('T')[0],
    effectiveEndDateUtc: new Date(Date.now() + 365 * 24 * 3600 * 1000).toISOString().split('T')[0],
    paymentTermCondition: '',
    appliesFuelSurcharge: true,
    baseDieselPrice: 0,
    freeGraceHoursLoading: 0,
    freeGraceHoursUnloading: 0,
    layoverHourlyRate: 0,
    notes: '',
  });

  const [isRouteModalOpen, setIsRouteModalOpen] = useState(false);
  const [newRoute, setNewRoute] = useState<CreateRouteRateItemPayload>({
    commercialAgreementId: 0,
    routeCode: '',
    originState: '',
    originCity: '',
    destinationState: '',
    destinationCity: '',
    distanceKm: 0,
    vehicleConfiguration: '',
    baseFreightRate: 0,
    currency: 'MXN',
    tollsAmount: 0,
    tollsIncludedInBaseRate: true,
    emptyMovementRate: 0,
    ratePerTonOrPallet: 0,
    targetProfitMarginPercentage: 0,
    estimatedCostAmount: 0,
    authorizationNotes: '',
  });

  const [quoteInput, setQuoteInput] = useState<CommercialQuotationInputPayload>({
    baseFreightRate: 0,
    distanceKm: 0,
    vehicleConfiguration: '',
    tollsAmount: 0,
    tollsIncludedInBaseRate: true,
    currentDieselPrice: 0,
    baseDieselPrice: 24.0,
    layoverHours: 0,
    requiresArmedEscort: false,
    corridorOrRoute: '',
    currency: 'MXN',
    exchangeRate: 20.0,
    estimatedOperatingCost: 0,
    additionalAccessorials: 0,
  });

  const [quoteResult, setQuoteResult] = useState<FreightQuotationResultDto | null>(null);
  const [calculatingQuote, setCalculatingQuote] = useState(false);

  const runQuoteCalculation = useCallback(async () => {
    try {
      setCalculatingQuote(true);
      const res = await api.calculateFreightQuote(quoteInput, selectedCompanyId);
      setQuoteResult(res);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al calcular cotización de flete.');
    } finally {
      setCalculatingQuote(false);
    }
  }, [quoteInput, selectedCompanyId, setErrorMsg]);

  useEffect(() => {
    if (activeTab === 'quotations') {
      runQuoteCalculation();
    }
  }, [activeTab, runQuoteCalculation]);

  const handleCreateAgreement = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      setErrorMsg(null);
      await api.createCommercialAgreement(newAgreement, selectedCompanyId);
      setSuccessMsg('Convenio comercial registrado exitosamente.');
      setIsAgreementModalOpen(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'No fue posible registrar el convenio.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateRoute = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      setErrorMsg(null);
      await api.createRouteRate(newRoute, selectedCompanyId);
      setSuccessMsg('Tarifa por ruta registrada exitosamente en el tarifario.');
      setIsRouteModalOpen(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'No fue posible registrar la ruta.');
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorizeRoute = async (id: number) => {
    try {
      setLoading(true);
      await api.authorizeRouteRate(id, 'Aprobación ejecutiva por volumen garantizado', selectedCompanyId);
      setSuccessMsg(`Tarifa #${id} autorizada exitosamente para operación.`);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'No fue posible autorizar la tarifa.');
    } finally {
      setLoading(false);
    }
  };

  return {
    isAgreementModalOpen,
    setIsAgreementModalOpen,
    newAgreement,
    setNewAgreement,
    handleCreateAgreement,
    isRouteModalOpen,
    setIsRouteModalOpen,
    newRoute,
    setNewRoute,
    handleCreateRoute,
    handleAuthorizeRoute,
    quoteInput,
    setQuoteInput,
    quoteResult,
    calculatingQuote,
    runQuoteCalculation,
  };
}
