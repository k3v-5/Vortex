import React, { useState } from 'react';
import { api } from '../../api/client';
import { FreightPricingSimulationDto } from '../../types/modular-engine';
import {
  QuoteFormState,
  SimulationFormState,
  AgreementFormState,
  RouteFormState,
  ApprovalFormState,
  EmailFormState,
} from './types';

export function useCommercialPricingOperations(
  actorName: string,
  loadData: () => Promise<void>,
  setError?: (err: string | null) => void,
) {
  const [simulationResult, setSimulationResult] = useState<FreightPricingSimulationDto | null>(null);

  const [isQuoteModalOpen, setIsQuoteModalOpen] = useState<boolean>(false);
  const [isSimulationModalOpen, setIsSimulationModalOpen] = useState<boolean>(false);
  const [isAgreementModalOpen, setIsAgreementModalOpen] = useState<boolean>(false);
  const [isRouteModalOpen, setIsRouteModalOpen] = useState<boolean>(false);
  const [isApprovalModalOpen, setIsApprovalModalOpen] = useState<boolean>(false);
  const [isEmailModalOpen, setIsEmailModalOpen] = useState<boolean>(false);

  const [selectedAgreementId, setSelectedAgreementId] = useState<number | null>(null);
  const [selectedQuoteId, setSelectedQuoteId] = useState<number | null>(null);

  const [quoteForm, setQuoteForm] = useState<QuoteFormState>({
    customerId: 0,
    customerName: '',
    contactName: '',
    contactEmail: '',
    contactPhone: '',
    validityDays: 15,
    originAddress: '',
    destinationAddress: '',
    estimatedDistanceKm: 0,
    vehicleType: 'TRACTO_SENCILLO',
    cargoDescription: '',
    cargoWeightTons: 0,
    baseRateAmount: 0,
    fuelSurchargeAmount: 0,
    tollsAmount: 0,
    manueversAmount: 0,
    insuranceFeeAmount: 0,
    currency: 'MXN',
  });

  const [simulationForm, setSimulationForm] = useState<SimulationFormState>({
    totalKmRoundTrip: 0,
    emptyKmPercent: 0,
    dieselCostPerLiter: 0,
    fuelEfficiencyKmPerLiter: 0,
    estimatedTollsCost: 0,
    driverWagesEstimated: 0,
    targetProfitMarginPercentage: 0,
  });

  const [agreementForm, setAgreementForm] = useState<AgreementFormState>({
    customerId: 0,
    customerName: '',
    agreementName: '',
    agreementType: 'VENTA_DIRECTA',
    startDateUtc: new Date().toISOString().split('T')[0],
    endDateUtc: new Date(Date.now() + 365 * 86400000).toISOString().split('T')[0],
    currency: 'MXN',
    fuelSurchargeBasePercentage: 0,
    tollsIncluded: true,
    manueversIncluded: false,
    minimumMonthlyBillingAmount: 0,
    paymentCreditTermsDays: '30_DIAS',
  });

  const [routeForm, setRouteForm] = useState<RouteFormState>({
    routeCode: '',
    originCity: '',
    originState: '',
    destinationCity: '',
    destinationState: '',
    distanceKm: 0,
    vehicleType: 'TRACTO_SENCILLO',
    agreedBaseRate: 0,
    ratePerKm: 0,
    emptyKmRate: 0,
    loadingHoursFree: 0,
    unloadingHoursFree: 0,
    demurrageRatePerHour: 0,
  });

  const [approvalForm, setApprovalForm] = useState<ApprovalFormState>({
    approvalLevel: 'NIVEL_2_FINANZAS',
    approverUser: '',
    decision: 'APROBADO',
    decisionNotes: '',
  });

  const [emailForm, setEmailForm] = useState<EmailFormState>({
    recipientEmail: '',
    subject: 'Cotización Formal de Servicio de Fletes',
    bodyNote: 'Adjunto enviamos cotización formal con desglose tarifario y condiciones comerciales.',
  });

  const handleCreateQuote = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.commercialAgreementsPricing.createQuote(quoteForm);
      setIsQuoteModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar cotización comercial');
    }
  };

  const handleRunSimulation = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      const res = await api.commercialAgreementsPricing.runSimulation(simulationForm);
      setSimulationResult(res);
      setIsSimulationModalOpen(false);
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al ejecutar simulación de margen');
    }
  };

  const handleCreateAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.commercialAgreementsPricing.createAgreement(agreementForm);
      setIsAgreementModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar convenio comercial');
    }
  };

  const handleAddRoute = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAgreementId) return;
    setError?.(null);
    try {
      await api.commercialAgreementsPricing.addAgreementRoute(selectedAgreementId, {
        commercialFreightAgreementId: selectedAgreementId,
        ...routeForm,
      });
      setIsRouteModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al agregar ruta tarifaria al convenio');
    }
  };

  const handleProcessApproval = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAgreementId) return;
    setError?.(null);
    try {
      await api.commercialAgreementsPricing.processApproval(selectedAgreementId, {
        commercialFreightAgreementId: selectedAgreementId,
        ...approvalForm,
      });
      setIsApprovalModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al procesar autorización de convenio');
    }
  };

  const handleSendEmail = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedQuoteId) return;
    setError?.(null);
    try {
      await api.commercialAgreementsPricing.sendQuoteEmail({
        freightPricingQuoteId: selectedQuoteId,
        recipientEmail: emailForm.recipientEmail,
        subject: emailForm.subject,
        bodyNote: emailForm.bodyNote,
      });
      setIsEmailModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al enviar cotización formal por correo');
    }
  };

  const handleAcceptQuote = async (quoteId: number) => {
    setError?.(null);
    try {
      await api.commercialAgreementsPricing.acceptQuote(quoteId, actorName);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al aceptar cotización comercial');
    }
  };

  const handleRejectQuote = async (quoteId: number) => {
    const reason = window.prompt('Motivo del rechazo de la cotización:');
    if (!reason) return;
    setError?.(null);
    try {
      await api.commercialAgreementsPricing.rejectQuote(quoteId, reason, actorName);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al rechazar cotización comercial');
    }
  };

  return {
    simulationResult,
    setSimulationResult,
    isQuoteModalOpen,
    setIsQuoteModalOpen,
    isSimulationModalOpen,
    setIsSimulationModalOpen,
    isAgreementModalOpen,
    setIsAgreementModalOpen,
    isRouteModalOpen,
    setIsRouteModalOpen,
    isApprovalModalOpen,
    setIsApprovalModalOpen,
    isEmailModalOpen,
    setIsEmailModalOpen,
    selectedAgreementId,
    setSelectedAgreementId,
    selectedQuoteId,
    setSelectedQuoteId,
    quoteForm,
    setQuoteForm,
    simulationForm,
    setSimulationForm,
    agreementForm,
    setAgreementForm,
    routeForm,
    setRouteForm,
    approvalForm,
    setApprovalForm,
    emailForm,
    setEmailForm,
    handleCreateQuote,
    handleRunSimulation,
    handleCreateAgreement,
    handleAddRoute,
    handleProcessApproval,
    handleSendEmail,
    handleAcceptQuote,
    handleRejectQuote,
  };
}
