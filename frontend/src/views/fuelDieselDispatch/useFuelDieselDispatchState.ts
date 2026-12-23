import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import type {
  FuelDieselSummaryKpisDto,
  FuelDispatchVoucherDto,
  CreateFuelDispatchVoucherRequest,
  AuthorizeFuelVoucherRequest,
  FuelLoadingEventDto,
  RegisterFuelLoadingEventRequest,
  FuelGasStationDispensaryDto,
  CreateGasStationRequest,
  FuelPriceAgreementDto,
  CreatePriceAgreementRequest,
  FuelInvoiceConciliationMatchDto,
  ConciliateFuelInvoiceRequest,
  FuelTelemetryEcmComparisonDto,
  RegisterEcmTelemetryComparisonRequest,
} from '../../types/modular-engine';

export type FuelDieselDispatchTab =
  | 'vouchers'
  | 'loadings'
  | 'stations'
  | 'conciliation'
  | 'telemetryEcm';

export interface FuelDieselDispatchState {
  selectedCompanyId: number;
  setSelectedCompanyId: (id: number) => void;
  isLoading: boolean;
  setIsLoading: (val: boolean) => void;
  errorMessage: string | null;
  setErrorMessage: (msg: string | null) => void;
  successMessage: string | null;
  setSuccessMessage: (msg: string | null) => void;

  kpis: FuelDieselSummaryKpisDto | null;
  setKpis: (kpis: FuelDieselSummaryKpisDto | null) => void;
  vouchers: FuelDispatchVoucherDto[];
  setVouchers: React.Dispatch<React.SetStateAction<FuelDispatchVoucherDto[]>>;
  loadings: FuelLoadingEventDto[];
  setLoadings: React.Dispatch<React.SetStateAction<FuelLoadingEventDto[]>>;
  stations: FuelGasStationDispensaryDto[];
  setStations: React.Dispatch<React.SetStateAction<FuelGasStationDispensaryDto[]>>;
  agreements: FuelPriceAgreementDto[];
  setAgreements: React.Dispatch<React.SetStateAction<FuelPriceAgreementDto[]>>;
  conciliations: FuelInvoiceConciliationMatchDto[];
  setConciliations: React.Dispatch<React.SetStateAction<FuelInvoiceConciliationMatchDto[]>>;
  telemetries: FuelTelemetryEcmComparisonDto[];
  setTelemetries: React.Dispatch<React.SetStateAction<FuelTelemetryEcmComparisonDto[]>>;

  activeTab: FuelDieselDispatchTab;
  setActiveTab: (tab: FuelDieselDispatchTab) => void;
  searchFilter: string;
  setSearchFilter: (term: string) => void;
  statusFilter: string;
  setStatusFilter: (status: string) => void;

  isNewVoucherModalOpen: boolean;
  setIsNewVoucherModalOpen: (open: boolean) => void;
  isAuthVoucherModalOpen: boolean;
  setIsAuthVoucherModalOpen: (open: boolean) => void;
  selectedVoucherForAuth: FuelDispatchVoucherDto | null;
  setSelectedVoucherForAuth: (voucher: FuelDispatchVoucherDto | null) => void;
  isNewLoadingModalOpen: boolean;
  setIsNewLoadingModalOpen: (open: boolean) => void;
  isNewStationModalOpen: boolean;
  setIsNewStationModalOpen: (open: boolean) => void;
  isNewAgreementModalOpen: boolean;
  setIsNewAgreementModalOpen: (open: boolean) => void;
  isConciliateModalOpen: boolean;
  setIsConciliateModalOpen: (open: boolean) => void;
  selectedLoadingForConciliation: FuelLoadingEventDto | null;
  setSelectedLoadingForConciliation: (loading: FuelLoadingEventDto | null) => void;
  isNewEcmModalOpen: boolean;
  setIsNewEcmModalOpen: (open: boolean) => void;

  voucherForm: CreateFuelDispatchVoucherRequest;
  setVoucherForm: React.Dispatch<React.SetStateAction<CreateFuelDispatchVoucherRequest>>;
  authVoucherForm: AuthorizeFuelVoucherRequest;
  setAuthVoucherForm: React.Dispatch<React.SetStateAction<AuthorizeFuelVoucherRequest>>;
  loadingForm: RegisterFuelLoadingEventRequest;
  setLoadingForm: React.Dispatch<React.SetStateAction<RegisterFuelLoadingEventRequest>>;
  stationForm: CreateGasStationRequest;
  setStationForm: React.Dispatch<React.SetStateAction<CreateGasStationRequest>>;
  agreementForm: CreatePriceAgreementRequest;
  setAgreementForm: React.Dispatch<React.SetStateAction<CreatePriceAgreementRequest>>;
  conciliationForm: ConciliateFuelInvoiceRequest;
  setConciliationForm: React.Dispatch<React.SetStateAction<ConciliateFuelInvoiceRequest>>;
  ecmForm: RegisterEcmTelemetryComparisonRequest;
  setEcmForm: React.Dispatch<React.SetStateAction<RegisterEcmTelemetryComparisonRequest>>;
}

export const useFuelDieselDispatchState = (
  initialCompanyId?: number
): FuelDieselDispatchState => {
  const [selectedCompanyId, setSelectedCompanyIdState] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );

  const setSelectedCompanyId = (id: number) => {
    setSelectedCompanyIdState(id);
    setActiveCompanyId(id);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyIdState(initialCompanyId);
      setActiveCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [kpis, setKpis] = useState<FuelDieselSummaryKpisDto | null>(null);
  const [vouchers, setVouchers] = useState<FuelDispatchVoucherDto[]>([]);
  const [loadings, setLoadings] = useState<FuelLoadingEventDto[]>([]);
  const [stations, setStations] = useState<FuelGasStationDispensaryDto[]>([]);
  const [agreements, setAgreements] = useState<FuelPriceAgreementDto[]>([]);
  const [conciliations, setConciliations] = useState<FuelInvoiceConciliationMatchDto[]>([]);
  const [telemetries, setTelemetries] = useState<FuelTelemetryEcmComparisonDto[]>([]);

  const [activeTab, setActiveTab] = useState<FuelDieselDispatchTab>('vouchers');
  const [searchFilter, setSearchFilter] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');

  const [isNewVoucherModalOpen, setIsNewVoucherModalOpen] = useState<boolean>(false);
  const [isAuthVoucherModalOpen, setIsAuthVoucherModalOpen] = useState<boolean>(false);
  const [selectedVoucherForAuth, setSelectedVoucherForAuth] = useState<FuelDispatchVoucherDto | null>(null);
  const [isNewLoadingModalOpen, setIsNewLoadingModalOpen] = useState<boolean>(false);
  const [isNewStationModalOpen, setIsNewStationModalOpen] = useState<boolean>(false);
  const [isNewAgreementModalOpen, setIsNewAgreementModalOpen] = useState<boolean>(false);
  const [isConciliateModalOpen, setIsConciliateModalOpen] = useState<boolean>(false);
  const [selectedLoadingForConciliation, setSelectedLoadingForConciliation] = useState<FuelLoadingEventDto | null>(null);
  const [isNewEcmModalOpen, setIsNewEcmModalOpen] = useState<boolean>(false);

  const [voucherForm, setVoucherForm] = useState<CreateFuelDispatchVoucherRequest>({
    vehicleCode: '',
    driverId: 0,
    driverFullName: '',
    tripFolio: '',
    gasStationId: 0,
    gasStationName: '',
    fuelType: 'DIESEL',
    requestedLiters: 0,
    unitPrice: 0,
    odometerReading: 0,
    odometerEcm: 0,
    isExternalPermit: false,
    externalCarrierName: '',
    notes: '',
  });

  const [authVoucherForm, setAuthVoucherForm] = useState<AuthorizeFuelVoucherRequest>({
    voucherId: 0,
    approvedLiters: 0,
    authorizedBy: '',
    notes: '',
  });

  const [loadingForm, setLoadingForm] = useState<RegisterFuelLoadingEventRequest>({
    voucherId: undefined,
    vehicleCode: '',
    driverId: 0,
    driverFullName: '',
    tripFolio: '',
    fuelCardNumber: '',
    ticketNumber: '',
    authorizationCode: '',
    gasStationId: 0,
    gasStationName: '',
    fuelDateUtc: new Date().toISOString(),
    litersLoaded: 0,
    costPerLiter: 0,
    odometerAtLoading: 0,
    previousOdometer: undefined,
    isFullTank: true,
    notes: '',
  });

  const [stationForm, setStationForm] = useState<CreateGasStationRequest>({
    stationCode: '',
    stationName: '',
    supplierRfc: '',
    supplierCommercialName: '',
    crePermitNumber: '',
    highwayLocation: '',
    state: '',
    latitude: 0,
    longitude: 0,
    hasDirectCreditAgreement: false,
    acceptsElectronicCard: true,
    acceptsVoucherPaper: true,
    contactPhone: '',
    contactEmail: '',
  });

  const [agreementForm, setAgreementForm] = useState<CreatePriceAgreementRequest>({
    gasStationId: 0,
    agreementCode: '',
    fuelType: 'DIESEL',
    contractedPricePerLiter: 0,
    wholesaleDiscountPerLiter: 0,
    effectiveStartDateUtc: '',
    effectiveEndDateUtc: '',
    notes: '',
  });

  const [conciliationForm, setConciliationForm] = useState<ConciliateFuelInvoiceRequest>({
    fuelLoadingEventId: 0,
    supplierInvoiceFolio: '',
    fiscalUuid: '',
    supplierRfc: '',
    invoiceDateUtc: new Date().toISOString(),
    invoicedLiters: 0,
    invoicedAmount: 0,
    conciliatedBy: '',
    observations: '',
  });

  const [ecmForm, setEcmForm] = useState<RegisterEcmTelemetryComparisonRequest>({
    vehicleCode: '',
    tripFolio: '',
    driverId: 0,
    driverFullName: '',
    ecmFuelConsumedLiters: 0,
    actualPumpLoadedLiters: 0,
    ecmEfficiencyKmL: 0,
    diagnosticNotes: '',
  });

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    isLoading,
    setIsLoading,
    errorMessage,
    setErrorMessage,
    successMessage,
    setSuccessMessage,
    kpis,
    setKpis,
    vouchers,
    setVouchers,
    loadings,
    setLoadings,
    stations,
    setStations,
    agreements,
    setAgreements,
    conciliations,
    setConciliations,
    telemetries,
    setTelemetries,
    activeTab,
    setActiveTab,
    searchFilter,
    setSearchFilter,
    statusFilter,
    setStatusFilter,
    isNewVoucherModalOpen,
    setIsNewVoucherModalOpen,
    isAuthVoucherModalOpen,
    setIsAuthVoucherModalOpen,
    selectedVoucherForAuth,
    setSelectedVoucherForAuth,
    isNewLoadingModalOpen,
    setIsNewLoadingModalOpen,
    isNewStationModalOpen,
    setIsNewStationModalOpen,
    isNewAgreementModalOpen,
    setIsNewAgreementModalOpen,
    isConciliateModalOpen,
    setIsConciliateModalOpen,
    selectedLoadingForConciliation,
    setSelectedLoadingForConciliation,
    isNewEcmModalOpen,
    setIsNewEcmModalOpen,
    voucherForm,
    setVoucherForm,
    authVoucherForm,
    setAuthVoucherForm,
    loadingForm,
    setLoadingForm,
    stationForm,
    setStationForm,
    agreementForm,
    setAgreementForm,
    conciliationForm,
    setConciliationForm,
    ecmForm,
    setEcmForm,
  };
};
