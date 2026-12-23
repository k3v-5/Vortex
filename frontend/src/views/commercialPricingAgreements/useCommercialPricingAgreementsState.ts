import { useState, useMemo } from 'react';
import {
  CommercialCustomerAgreementDto,
  CommercialPricingParameterDto,
  CommercialPricingRateMatrixDto,
  CommercialCustomerIncidentDto,
  CommercialPricingAuthorizationDto,
  CommercialPricingSummaryDto,
  QuoteCalculationResultDto,
  CreateOrUpdateCommercialCustomerAgreementPayload,
  CreateOrUpdateCommercialPricingParameterPayload,
  CreateOrUpdateCommercialPricingRateMatrixPayload,
  AddVehicleCategoryRatePayload,
  RegisterCommercialCustomerIncidentPayload,
  ResolveCommercialCustomerIncidentPayload,
  ConfigureCommercialPricingAuthorizationPayload,
  QuoteCalculationRequestPayload,
} from '../../types/modular-engine';

export function useCommercialPricingAgreementsState(initialCompanyId: number) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [activeTab, setActiveTab] = useState<string>('agreements');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const [summary, setSummary] = useState<CommercialPricingSummaryDto | null>(null);
  const [agreements, setAgreements] = useState<CommercialCustomerAgreementDto[]>([]);
  const [parameters, setParameters] = useState<CommercialPricingParameterDto[]>([]);
  const [rateMatrices, setRateMatrices] = useState<CommercialPricingRateMatrixDto[]>([]);
  const [incidents, setIncidents] = useState<CommercialCustomerIncidentDto[]>([]);
  const [authorizations, setAuthorizations] = useState<CommercialPricingAuthorizationDto[]>([]);

  const [agreementSearch, setAgreementSearch] = useState<string>('');
  const [agreementStatusFilter, setAgreementStatusFilter] = useState<string>('ALL');
  const [paramSearch, setParamSearch] = useState<string>('');
  const [rateTravelFilter, setRateTravelFilter] = useState<string>('ALL');
  const [rateCargoFilter, setRateCargoFilter] = useState<string>('ALL');
  const [incidentStatusFilter, setIncidentStatusFilter] = useState<string>('ALL');
  const [browserSelection, setBrowserSelection] = useState<string>('brw-pricing-parameters-system');

  const [showAgreementModal, setShowAgreementModal] = useState<boolean>(false);
  const [showParamModal, setShowParamModal] = useState<boolean>(false);
  const [showRateMatrixModal, setShowRateMatrixModal] = useState<boolean>(false);
  const [showVehicleRateModal, setShowVehicleRateModal] = useState<boolean>(false);
  const [showIncidentModal, setShowIncidentModal] = useState<boolean>(false);
  const [showResolveIncidentModal, setShowResolveIncidentModal] = useState<boolean>(false);
  const [showAuthModal, setShowAuthModal] = useState<boolean>(false);

  const [selectedAgreement, setSelectedAgreement] = useState<CommercialCustomerAgreementDto | null>(null);
  const [selectedIncident, setSelectedIncident] = useState<CommercialCustomerIncidentDto | null>(null);

  const [agreementForm, setAgreementForm] = useState<CreateOrUpdateCommercialCustomerAgreementPayload>({
    folio: '',
    customerId: 0,
    customerName: '',
    agreementCategory: 'GENERAL',
    effectiveFrom: new Date().toISOString().split('T')[0],
    effectiveTo: new Date(Date.now() + 365 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
    paymentCreditDays: 30,
    baseTariffAmount: 0,
    fuelSurchargePercentage: 0,
    volumeDiscountPercentage: 0,
    status: 'VIGENTE',
    approvedBy: '',
    notes: '',
  });

  const [paramForm, setParamForm] = useState<CreateOrUpdateCommercialPricingParameterPayload>({
    code: '',
    name: '',
    description: '',
    unitOfMeasure: 'PZA',
    isMandatory: false,
    addLoadingCost: 0,
    addUnloadingCost: 0,
    divideRouteKm: 0,
    divideRouteHours: 0,
    isDefaultConfiguration: true,
    calculationRule: 'DIRECTO',
    currentValue: 1.0,
    effectiveStartDate: new Date().toISOString().split('T')[0],
  });

  const [rateMatrixForm, setRateMatrixForm] = useState<CreateOrUpdateCommercialPricingRateMatrixPayload>({
    travelType: 'FORANEO',
    cargoType: 'GENERAL',
    tripModality: 'SENCILLO',
    pricePerKm: 28.5,
    driverSalaryPerKm: 4.2,
    fixedBaseRate: 2500,
    targetProfitMarginPercentage: 20.0,
    minimumKmCharge: 150,
    currency: 'MXN',
  });

  const [vehicleRateForm, setVehicleRateForm] = useState<AddVehicleCategoryRatePayload>({
    customerAgreementId: 0,
    vehicleCategory: 'TRACTOCAMION_SENCILLO',
    modelYearMin: 2018,
    modelYearMax: 2026,
    surchargePerKm: 0,
    guaranteedPerformanceKmL: 2.45,
    emptyReturnDiscountPercentage: 15.0,
    requiresGpsTracking: true,
  });

  const [incidentForm, setIncidentForm] = useState<RegisterCommercialCustomerIncidentPayload>({
    incidentFolio: '',
    customerId: 0,
    customerName: '',
    travelFolio: '',
    incidentType: 'MERMA_O_DANO',
    severity: 'MEDIA',
    claimAmount: 0,
    description: '',
  });

  const [resolveForm, setResolveForm] = useState<ResolveCommercialCustomerIncidentPayload>({
    incidentId: 0,
    indemnificationAgreedAmount: 0,
    resolutionNotes: '',
    status: 'CONCILIADO',
  });

  const [authForm, setAuthForm] = useState<ConfigureCommercialPricingAuthorizationPayload>({
    userId: 0,
    userName: '',
    userRole: 'GERENTE_PRICING',
    maxDiscountPercentageAllowed: 10.0,
    minProfitMarginPercentageRequired: 18.0,
    maxCreditDaysAllowed: 45,
    requiresDualApproval: false,
    observations: '',
  });

  const [quotePayload, setQuotePayload] = useState<QuoteCalculationRequestPayload>({
    distanceKm: 0,
    travelType: 'FORANEO',
    cargoType: 'GENERAL',
    tripModality: 'SENCILLO',
    customPricePerKm: 0,
    loadingCost: 0,
    unloadingCost: 0,
    fuelSurchargePercentage: 0,
    requestedDiscountPercentage: 0,
    requestingUserId: 0,
  });
  const [quoteResult, setQuoteResult] = useState<QuoteCalculationResultDto | null>(null);
  const [calculatingQuote, setCalculatingQuote] = useState<boolean>(false);

  const filteredAgreements = useMemo(() => {
    return agreements.filter((a) => {
      const matchSearch =
        !agreementSearch ||
        a.folio.toLowerCase().includes(agreementSearch.toLowerCase()) ||
        a.customerName.toLowerCase().includes(agreementSearch.toLowerCase());
      const matchStatus = agreementStatusFilter === 'ALL' || a.status === agreementStatusFilter;
      return matchSearch && matchStatus;
    });
  }, [agreements, agreementSearch, agreementStatusFilter]);

  const filteredParameters = useMemo(() => {
    return parameters.filter((p) => {
      return (
        !paramSearch ||
        p.code.toLowerCase().includes(paramSearch.toLowerCase()) ||
        p.name.toLowerCase().includes(paramSearch.toLowerCase()) ||
        p.description.toLowerCase().includes(paramSearch.toLowerCase())
      );
    });
  }, [parameters, paramSearch]);

  const filteredRateMatrices = useMemo(() => {
    return rateMatrices.filter((r) => {
      const matchTravel = rateTravelFilter === 'ALL' || r.travelType === rateTravelFilter;
      const matchCargo = rateCargoFilter === 'ALL' || r.cargoType === rateCargoFilter;
      return matchTravel && matchCargo;
    });
  }, [rateMatrices, rateTravelFilter, rateCargoFilter]);

  const filteredIncidents = useMemo(() => {
    return incidents.filter((i) => {
      return incidentStatusFilter === 'ALL' || i.status === incidentStatusFilter;
    });
  }, [incidents, incidentStatusFilter]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    summary,
    setSummary,
    agreements,
    setAgreements,
    parameters,
    setParameters,
    rateMatrices,
    setRateMatrices,
    incidents,
    setIncidents,
    authorizations,
    setAuthorizations,
    agreementSearch,
    setAgreementSearch,
    agreementStatusFilter,
    setAgreementStatusFilter,
    paramSearch,
    setParamSearch,
    rateTravelFilter,
    setRateTravelFilter,
    rateCargoFilter,
    setRateCargoFilter,
    incidentStatusFilter,
    setIncidentStatusFilter,
    browserSelection,
    setBrowserSelection,
    showAgreementModal,
    setShowAgreementModal,
    showParamModal,
    setShowParamModal,
    showRateMatrixModal,
    setShowRateMatrixModal,
    showVehicleRateModal,
    setShowVehicleRateModal,
    showIncidentModal,
    setShowIncidentModal,
    showResolveIncidentModal,
    setShowResolveIncidentModal,
    showAuthModal,
    setShowAuthModal,
    selectedAgreement,
    setSelectedAgreement,
    selectedIncident,
    setSelectedIncident,
    agreementForm,
    setAgreementForm,
    paramForm,
    setParamForm,
    rateMatrixForm,
    setRateMatrixForm,
    vehicleRateForm,
    setVehicleRateForm,
    incidentForm,
    setIncidentForm,
    resolveForm,
    setResolveForm,
    authForm,
    setAuthForm,
    quotePayload,
    setQuotePayload,
    quoteResult,
    setQuoteResult,
    calculatingQuote,
    setCalculatingQuote,
    filteredAgreements,
    filteredParameters,
    filteredRateMatrices,
    filteredIncidents,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
  };
}
