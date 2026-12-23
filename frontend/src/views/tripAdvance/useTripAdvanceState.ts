import { useState } from 'react';
import {
  TripAdvanceRequestDto,
  CreateTripAdvanceRequestDto,
  AuthorizeTripAdvanceRequestDto,
  TripAdvancePresetRateDto,
  CreateTripAdvancePresetRateDto,
  RegisterElectronicDisbursementDto,
  TripExpenseVoucherExpenseDto,
  RegisterExpenseVoucherDto,
  ReviewExpenseVoucherDto,
  AdvanceLiquidationBalanceDto,
  TripAdvanceDashboardSummaryDto,
} from '../../types/modular-engine';

export function useTripAdvanceState() {
  const [activeTab, setActiveTab] = useState<'requests' | 'disbursements' | 'vouchers' | 'presets' | 'liquidation'>('requests');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<TripAdvanceDashboardSummaryDto | null>(null);
  const [requests, setRequests] = useState<TripAdvanceRequestDto[]>([]);
  const [presets, setPresets] = useState<TripAdvancePresetRateDto[]>([]);
  const [vouchers, setVouchers] = useState<TripExpenseVoucherExpenseDto[]>([]);
  const [selectedAdvance, setSelectedAdvance] = useState<TripAdvanceRequestDto | null>(null);
  const [liquidationBalance, setLiquidationBalance] = useState<AdvanceLiquidationBalanceDto | null>(null);

  const [showCreateRequestModal, setShowCreateRequestModal] = useState<boolean>(false);
  const [showAuthModal, setShowAuthModal] = useState<boolean>(false);
  const [showDisburseModal, setShowDisburseModal] = useState<boolean>(false);
  const [showCreateVoucherModal, setShowCreateVoucherModal] = useState<boolean>(false);
  const [showReviewVoucherModal, setShowReviewVoucherModal] = useState<boolean>(false);
  const [showCreatePresetModal, setShowCreatePresetModal] = useState<boolean>(false);
  const [selectedVoucherForReview, setSelectedVoucherForReview] = useState<TripExpenseVoucherExpenseDto | null>(null);

  const [newRequest, setNewRequest] = useState<CreateTripAdvanceRequestDto>({
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    operatorEmployeeId: 0,
    operatorName: '',
    unitEconomicNumber: '',
    routeName: '',
    currency: 'MXN',
    exchangeRate: 1.0,
    tollCashAmount: 0,
    emergencyFuelAmount: 0,
    mealsAndLodgingAmount: 0,
    minorManeuversAmount: 0,
    mechanicalTireRepairAmount: 0,
    cityTransitPermitsAmount: 0,
    observations: '',
  });

  const [authForm, setAuthForm] = useState<AuthorizeTripAdvanceRequestDto>({
    authorizedAmount: 0,
    authorizedBy: '',
    comments: '',
  });

  const [disburseForm, setDisburseForm] = useState<RegisterElectronicDisbursementDto>({
    tripAdvanceRequestId: 0,
    disbursementMethod: 'TARJETA_VIATICOS',
    providerOrBankName: '',
    recipientClabeOrCard: '',
    disbursedAmount: 0,
    currency: 'MXN',
    transactionTrackingFolio: '',
    disbursedBy: '',
  });

  const [voucherForm, setVoucherForm] = useState<RegisterExpenseVoucherDto>({
    tripAdvanceRequestId: 0,
    expenseCategory: 'ALIMENTOS',
    isFiscalCfdi: true,
    cfdiUuid: '',
    vendorRfc: '',
    vendorBusinessName: '',
    invoiceFolio: '',
    expenseDateUtc: new Date().toISOString().split('T')[0],
    subtotalAmount: 0,
    vatAmount: 0,
    iepsAmount: 0,
    retentionAmount: 0,
    totalAmount: 0,
    currency: 'MXN',
    exchangeRate: 1.0,
    isFacilidadesAdministrativasRmf: false,
    attachmentFileName: '',
    attachmentUrl: '',
    notes: '',
  });

  const [reviewForm, setReviewForm] = useState<ReviewExpenseVoucherDto>({
    reviewStatus: 'APROBADO_AUDITORIA',
    reviewedBy: '',
    objectionReason: '',
  });

  const [presetForm, setPresetForm] = useState<CreateTripAdvancePresetRateDto>({
    presetCode: '',
    routeOrigin: '',
    routeDestination: '',
    vehicleConfiguration: 'T3-S2',
    isLoadedTrip: true,
    suggestedTollsCash: 0,
    suggestedEmergencyFuel: 0,
    suggestedMealsAndLodging: 0,
    suggestedManeuversAndScale: 0,
    suggestedMiscellaneous: 0,
    notes: '',
  });

  const [settlementAction, setSettlementAction] = useState<string>('DESCUENTO_NOMINA');
  const [settlementNotes, setSettlementNotes] = useState<string>('');

  const resetNewRequest = () => {
    setNewRequest({
      assignmentOrderId: 0,
      assignmentOrderFolio: '',
      operatorEmployeeId: 0,
      operatorName: '',
      unitEconomicNumber: '',
      routeName: '',
      currency: 'MXN',
      exchangeRate: 1.0,
      tollCashAmount: 0,
      emergencyFuelAmount: 0,
      mealsAndLodgingAmount: 0,
      minorManeuversAmount: 0,
      mechanicalTireRepairAmount: 0,
      cityTransitPermitsAmount: 0,
      observations: '',
    });
  };

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    setSummary,
    requests,
    setRequests,
    presets,
    setPresets,
    vouchers,
    setVouchers,
    selectedAdvance,
    setSelectedAdvance,
    liquidationBalance,
    setLiquidationBalance,
    showCreateRequestModal,
    setShowCreateRequestModal,
    showAuthModal,
    setShowAuthModal,
    showDisburseModal,
    setShowDisburseModal,
    showCreateVoucherModal,
    setShowCreateVoucherModal,
    showReviewVoucherModal,
    setShowReviewVoucherModal,
    showCreatePresetModal,
    setShowCreatePresetModal,
    selectedVoucherForReview,
    setSelectedVoucherForReview,
    newRequest,
    setNewRequest,
    resetNewRequest,
    authForm,
    setAuthForm,
    disburseForm,
    setDisburseForm,
    voucherForm,
    setVoucherForm,
    reviewForm,
    setReviewForm,
    presetForm,
    setPresetForm,
    settlementAction,
    setSettlementAction,
    settlementNotes,
    setSettlementNotes,
  };
}

export type TripAdvanceState = ReturnType<typeof useTripAdvanceState>;
