import { useState } from 'react';
import { api } from '../../api/client';
import {
  FreightOrderPricingDto,
  CreateFreightOrderPricingRequest,
  ModifyFreightOrderPricingRequest,
  FreightOrderPricingHistoryDto,
  CreateCommercialAgreementPricingRequest,
  CreateDirectPaymentAgreementRequest,
  CreateLogisticsProjectRequest,
  CreateDistributionPlacementOrderRequest,
} from '../../types/modular-engine';

export function usePricingAgreementOperations(
  selectedCompanyId: number,
  loadData: () => Promise<void>,
  setError?: (err: string | null) => void
) {
  const [isPricingModalOpen, setIsPricingModalOpen] = useState<boolean>(false);
  const [isModifyPricingModalOpen, setIsModifyPricingModalOpen] = useState<boolean>(false);
  const [selectedPricing, setSelectedPricing] = useState<FreightOrderPricingDto | null>(null);
  const [isHistoriesModalOpen, setIsHistoriesModalOpen] = useState<boolean>(false);
  const [pricingHistories, setPricingHistories] = useState<FreightOrderPricingHistoryDto[]>([]);
  const [isAgreementModalOpen, setIsAgreementModalOpen] = useState<boolean>(false);
  const [isDirectPaymentModalOpen, setIsDirectPaymentModalOpen] = useState<boolean>(false);
  const [isProjectModalOpen, setIsProjectModalOpen] = useState<boolean>(false);
  const [isPlacementModalOpen, setIsPlacementModalOpen] = useState<boolean>(false);

  const [prcOrderId, setPrcOrderId] = useState<number>(600);
  const [prcOrderFolio, setPrcOrderFolio] = useState<string>('');
  const prcConceptId = 1;
  const prcConceptCode = 'FLETE-01';
  const [prcConceptName, setPrcConceptName] = useState<string>('');
  const [prcSubtotal, setPrcSubtotal] = useState<number>(0);
  const [prcVatPct, setPrcVatPct] = useState<number>(0);
  const [prcRetPct, setPrcRetPct] = useState<number>(4);
  const prcCurrency = 'MXN';
  const prcExchangeRate = 1;

  const [modNewSubtotal, setModNewSubtotal] = useState<number>(0);
  const [modNewVatPct, setModNewVatPct] = useState<number>(0);
  const [modNewRetPct, setModNewRetPct] = useState<number>(4);
  const [modAuthorizedBy, setModAuthorizedBy] = useState<string>('');
  const [modJustification, setModJustification] = useState<string>('');

  const [agrFolio, setAgrFolio] = useState<string>('');
  const [agrClientId, setAgrClientId] = useState<number>(101);
  const [agrClientName, setAgrClientName] = useState<string>('');
  const [agrRoute, setAgrRoute] = useState<string>('');
  const [agrScheme, setAgrScheme] = useState<string>('POR_VIAJE');
  const [agrRate, setAgrRate] = useState<number>(0);
  const [agrHasB1, setAgrHasB1] = useState<boolean>(true);
  const [agrB1Pct, setAgrB1Pct] = useState<number>(5);
  const [agrOverhead, setAgrOverhead] = useState<number>(0);
  const [agrTerms, setAgrTerms] = useState<string>('');

  const [dpFolio, setDpFolio] = useState<string>('');
  const dpClientId = 101;
  const [dpClientName, setDpClientName] = useState<string>('');
  const [dpPayorName, setDpPayorName] = useState<string>('');
  const [dpPayorRfc, setDpPayorRfc] = useState<string>('');
  const [dpTermsDays, setDpTermsDays] = useState<number>(45);
  const [dpCreditLimit, setDpCreditLimit] = useState<number>(0);
  const [dpNotes, setDpNotes] = useState<string>('');

  const [prjCode, setPrjCode] = useState<string>('');
  const [prjName, setPrjName] = useState<string>('');
  const prjClientId = 101;
  const [prjClientName, setPrjClientName] = useState<string>('');
  const [prjBudget, setPrjBudget] = useState<number>(0);
  const [prjManager, setPrjManager] = useState<string>('');
  const [prjDescription, setPrjDescription] = useState<string>('');

  const [plcDealerId, setPlcDealerId] = useState<number>(0);
  const plcOrderId = 501;
  const [plcOrderFolio, setPlcOrderFolio] = useState<string>('');
  const plcVehicleId = 1;
  const [plcVehiclePlate, setPlcVehiclePlate] = useState<string>('');
  const [plcDispatcher, setPlcDispatcher] = useState<string>('');
  const [plcNotes, setPlcNotes] = useState<string>('');

  const handleCreatePricing = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateFreightOrderPricingRequest = {
        orderId: prcOrderId,
        orderFolio: prcOrderFolio,
        billingConceptId: prcConceptId,
        billingConceptCode: prcConceptCode,
        billingConceptName: prcConceptName,
        subtotalMxn: prcSubtotal,
        vatPercentage: prcVatPct,
        retentionVatPercentage: prcRetPct,
        currencyCode: prcCurrency,
        exchangeRate: prcExchangeRate,
      };
      await api.dealerNetwork.createOrderPricing(payload, selectedCompanyId);
      setIsPricingModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error creando prefactura de pedido.');
    }
  };

  const handleModifyPricing = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedPricing) return;
    try {
      const payload: ModifyFreightOrderPricingRequest = {
        id: selectedPricing.id,
        newSubtotalMxn: modNewSubtotal,
        newVatPercentage: modNewVatPct,
        newRetentionVatPercentage: modNewRetPct,
        authorizedBy: modAuthorizedBy,
        modificationJustification: modJustification,
      };
      await api.dealerNetwork.modifyOrderPricing(payload, selectedCompanyId);
      setIsModifyPricingModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error modificando importe de pedido.');
    }
  };

  const handleOpenHistories = async (orderId: number) => {
    try {
      const histories = await api.dealerNetwork.getPricingHistories(orderId, selectedCompanyId);
      setPricingHistories(histories);
      setIsHistoriesModalOpen(true);
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error cargando historial de precios.');
    }
  };

  const handleCreateAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateCommercialAgreementPricingRequest = {
        agreementFolio: agrFolio,
        clientBeneficiaryId: agrClientId,
        clientName: agrClientName,
        routeDescription: agrRoute,
        pricingScheme: agrScheme,
        agreedBaseRateMxn: agrRate,
        hasB1Bonus: agrHasB1,
        b1BonusPercentage: agrB1Pct,
        authorizedOverheadExpensesMxn: agrOverhead,
        termsSummary: agrTerms,
      };
      await api.dealerNetwork.createAgreementPricing(payload, selectedCompanyId);
      setIsAgreementModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error creando convenio comercial.');
    }
  };

  const handleCreateDirectPayment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateDirectPaymentAgreementRequest = {
        agreementFolio: dpFolio,
        clientBeneficiaryId: dpClientId,
        clientName: dpClientName,
        payorEntityName: dpPayorName,
        payorRfc: dpPayorRfc,
        paymentTermsDays: dpTermsDays,
        authorizedCreditLimitMxn: dpCreditLimit,
        notes: dpNotes,
      };
      await api.dealerNetwork.createDirectPaymentAgreement(payload, selectedCompanyId);
      setIsDirectPaymentModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error creando convenio de pago directo.');
    }
  };

  const handleCreateProject = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateLogisticsProjectRequest = {
        projectCode: prjCode,
        name: prjName,
        clientBeneficiaryId: prjClientId,
        clientName: prjClientName,
        startDateUtc: new Date().toISOString(),
        targetCompletionDateUtc: new Date(Date.now() + 31536000000).toISOString(),
        allocatedBudgetMxn: prjBudget,
        projectManagerName: prjManager,
        description: prjDescription,
      };
      await api.dealerNetwork.createProject(payload, selectedCompanyId);
      setIsProjectModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error creando proyecto logístico.');
    }
  };

  const handleCreatePlacement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateDistributionPlacementOrderRequest = {
        dealerId: plcDealerId,
        orderId: plcOrderId,
        orderFolio: plcOrderFolio,
        vehicleId: plcVehicleId,
        vehiclePlate: plcVehiclePlate,
        assignedDispatcher: plcDispatcher,
        notes: plcNotes,
      };
      await api.dealerNetwork.createPlacement(payload, selectedCompanyId);
      setIsPlacementModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error registrando colocación.');
    }
  };

  return {
    isPricingModalOpen,
    setIsPricingModalOpen,
    isModifyPricingModalOpen,
    setIsModifyPricingModalOpen,
    selectedPricing,
    setSelectedPricing,
    isHistoriesModalOpen,
    setIsHistoriesModalOpen,
    pricingHistories,
    isAgreementModalOpen,
    setIsAgreementModalOpen,
    isDirectPaymentModalOpen,
    setIsDirectPaymentModalOpen,
    isProjectModalOpen,
    setIsProjectModalOpen,
    isPlacementModalOpen,
    setIsPlacementModalOpen,

    prcOrderId,
    setPrcOrderId,
    prcOrderFolio,
    setPrcOrderFolio,
    prcConceptId,
    prcConceptCode,
    prcConceptName,
    setPrcConceptName,
    prcSubtotal,
    setPrcSubtotal,
    prcVatPct,
    setPrcVatPct,
    prcRetPct,
    setPrcRetPct,
    prcCurrency,
    prcExchangeRate,

    modNewSubtotal,
    setModNewSubtotal,
    modNewVatPct,
    setModNewVatPct,
    modNewRetPct,
    setModNewRetPct,
    modAuthorizedBy,
    setModAuthorizedBy,
    modJustification,
    setModJustification,

    agrFolio,
    setAgrFolio,
    agrClientId,
    setAgrClientId,
    agrClientName,
    setAgrClientName,
    agrRoute,
    setAgrRoute,
    agrScheme,
    setAgrScheme,
    agrRate,
    setAgrRate,
    agrHasB1,
    setAgrHasB1,
    agrB1Pct,
    setAgrB1Pct,
    agrOverhead,
    setAgrOverhead,
    agrTerms,
    setAgrTerms,

    dpFolio,
    setDpFolio,
    dpClientId,
    dpClientName,
    setDpClientName,
    dpPayorName,
    setDpPayorName,
    dpPayorRfc,
    setDpPayorRfc,
    dpTermsDays,
    setDpTermsDays,
    dpCreditLimit,
    setDpCreditLimit,
    dpNotes,
    setDpNotes,

    prjCode,
    setPrjCode,
    prjName,
    setPrjName,
    prjClientId,
    prjClientName,
    setPrjClientName,
    prjBudget,
    setPrjBudget,
    prjManager,
    setPrjManager,
    prjDescription,
    setPrjDescription,

    plcDealerId,
    setPlcDealerId,
    plcOrderId,
    plcOrderFolio,
    setPlcOrderFolio,
    plcVehicleId,
    plcVehiclePlate,
    setPlcVehiclePlate,
    plcDispatcher,
    setPlcDispatcher,
    plcNotes,
    setPlcNotes,

    handleCreatePricing,
    handleModifyPricing,
    handleOpenHistories,
    handleCreateAgreement,
    handleCreateDirectPayment,
    handleCreateProject,
    handleCreatePlacement,
  };
}
