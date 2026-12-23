import { useState, useEffect, useMemo } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CommercialPricingQuotationDto,
  PricingRatePerKilometerConfigDto,
  CommercialManeuverRateDto,
  CommercialQuotationTemplateClauseDto,
  CommercialPricingSummaryKpiDto,
  CreateCommercialPricingQuotationDto,
  CalculateRoutePricingQuoteDto,
  RoutePricingCalculationResultDto,
} from '../../types/modular-engine';

export const useCommercialPricingState = (initialCompanyId?: number) => {
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || 'USUARIO_ACTIVO';
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<string>('quotations');
  const [loading, setLoading] = useState<boolean>(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<CommercialPricingSummaryKpiDto | null>(null);
  const [quotations, setQuotations] = useState<CommercialPricingQuotationDto[]>([]);
  const [rateConfigs, setRateConfigs] = useState<PricingRatePerKilometerConfigDto[]>([]);
  const [maneuverRates, setManeuverRates] = useState<CommercialManeuverRateDto[]>([]);
  const [clauses, setClauses] = useState<CommercialQuotationTemplateClauseDto[]>([]);

  const [searchFilter, setSearchFilter] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [selectedQuotation, setSelectedQuotation] = useState<CommercialPricingQuotationDto | null>(null);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);
  const [showAuthModal, setShowAuthModal] = useState<boolean>(false);
  const [showRejectModal, setShowRejectModal] = useState<boolean>(false);
  const [showConvertModal, setShowConvertModal] = useState<boolean>(false);
  const [showNewQuoteModal, setShowNewQuoteModal] = useState<boolean>(false);

  const [authNotes, setAuthNotes] = useState<string>('');
  const [isSecondLevel, setIsSecondLevel] = useState<boolean>(false);
  const [rejectReason, setRejectReason] = useState<string>('');

  const [calcForm, setCalcForm] = useState<CalculateRoutePricingQuoteDto>({
    companyId: selectedCompanyId,
    distanceKm: 0,
    vehicleConfig: 'TractorSingleTrailer',
    cargoType: 'GENERAL',
    originState: '',
    destinationState: '',
    currentFuelPricePerLiter: 0,
    includeReturnEmptyKm: false,
    additionalManeuversCount: 0,
  });
  const [calcResult, setCalcResult] = useState<RoutePricingCalculationResultDto | null>(null);
  const [isCalculating, setIsCalculating] = useState<boolean>(false);

  const [newQuoteForm, setNewQuoteForm] = useState<CreateCommercialPricingQuotationDto>({
    companyId: selectedCompanyId,
    customerCode: '',
    customerName: '',
    customerContactEmail: '',
    customerContactPhone: '',
    originLocationName: '',
    originState: '',
    destinationLocationName: '',
    destinationState: '',
    distanceKm: 0,
    vehicleConfigurationType: 'TractorSingleTrailer',
    cargoType: 'GENERAL',
    weightTons: 0,
    baseFreightPrice: 0,
    fuelSurchargeAmount: 0,
    tollEstimateAmount: 0,
    maneuversAmount: 0,
    additionalServicesAmount: 0,
    estimatedTotalCost: 0,
    targetMarginPercent: 15,
    currency: 'MXN',
    exchangeRate: 1.0,
    validityDays: 30,
    termsAndConditionsNotes: '',
    salesRepresentativeUser: actorName,
  });

  const filteredQuotations = useMemo(() => {
    return quotations.filter((q) => {
      const matchesSearch =
        q.quotationFolio.toLowerCase().includes(searchFilter.toLowerCase()) ||
        q.customerName.toLowerCase().includes(searchFilter.toLowerCase()) ||
        q.originLocationName.toLowerCase().includes(searchFilter.toLowerCase()) ||
        q.destinationLocationName.toLowerCase().includes(searchFilter.toLowerCase());

      const matchesStatus = !statusFilter || q.status === statusFilter;
      return matchesSearch && matchesStatus;
    });
  }, [quotations, searchFilter, statusFilter]);

  return {
    actorName,
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    errorMessage,
    setErrorMessage,
    successMessage,
    setSuccessMessage,
    summary,
    setSummary,
    quotations,
    setQuotations,
    rateConfigs,
    setRateConfigs,
    maneuverRates,
    setManeuverRates,
    clauses,
    setClauses,
    searchFilter,
    setSearchFilter,
    statusFilter,
    setStatusFilter,
    selectedQuotation,
    setSelectedQuotation,
    showDetailModal,
    setShowDetailModal,
    showAuthModal,
    setShowAuthModal,
    showRejectModal,
    setShowRejectModal,
    showConvertModal,
    setShowConvertModal,
    showNewQuoteModal,
    setShowNewQuoteModal,
    authNotes,
    setAuthNotes,
    isSecondLevel,
    setIsSecondLevel,
    rejectReason,
    setRejectReason,
    calcForm,
    setCalcForm,
    calcResult,
    setCalcResult,
    isCalculating,
    setIsCalculating,
    newQuoteForm,
    setNewQuoteForm,
    filteredQuotations,
  };
};

export type CommercialPricingState = ReturnType<typeof useCommercialPricingState>;
