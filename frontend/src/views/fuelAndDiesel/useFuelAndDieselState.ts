import { useState, useMemo } from 'react';
import { getActiveCompanyId } from '../../api/client';
import type {
  FuelVoucherDto,
  CreateFuelVoucherDto,
  AuthorizeFuelVoucherDto,
  CancelFuelVoucherDto,
  FuelChargeDto,
  RegisterFuelChargeDto,
  FuelLayoutImportBatchDto,
  ImportFuelLayoutBatchDto,
  FuelVoucherChargeReconciliationDto,
  ReconcileFuelChargeDto,
  DisperseFuelToSettlementDto,
  FuelStationConvenioDto,
  CreateFuelStationDto,
  FuelSummaryKpiDto,
} from '../../types/modular-engine';

export type FuelAndDieselTab = 'vouchers' | 'charges' | 'reconciliation' | 'layouts' | 'dispersion' | 'stations';

export const useFuelAndDieselState = (companyId?: number) => {
  const activeCompanyId = companyId ?? getActiveCompanyId();

  const [activeTab, setActiveTab] = useState<FuelAndDieselTab>('vouchers');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [summary, setSummary] = useState<FuelSummaryKpiDto | null>(null);
  const [vouchers, setVouchers] = useState<FuelVoucherDto[]>([]);
  const [charges, setCharges] = useState<FuelChargeDto[]>([]);
  const [reconciliations, setReconciliations] = useState<FuelVoucherChargeReconciliationDto[]>([]);
  const [layoutBatches, setLayoutBatches] = useState<FuelLayoutImportBatchDto[]>([]);
  const [stations, setStations] = useState<FuelStationConvenioDto[]>([]);

  const [showCreateVoucherModal, setShowCreateVoucherModal] = useState<boolean>(false);
  const [showAuthorizeVoucherModal, setShowAuthorizeVoucherModal] = useState<boolean>(false);
  const [showCancelVoucherModal, setShowCancelVoucherModal] = useState<boolean>(false);
  const [showRegisterChargeModal, setShowRegisterChargeModal] = useState<boolean>(false);
  const [showReconcileModal, setShowReconcileModal] = useState<boolean>(false);
  const [showImportLayoutModal, setShowImportLayoutModal] = useState<boolean>(false);
  const [showStationModal, setShowStationModal] = useState<boolean>(false);
  const [showDisperseModal, setShowDisperseModal] = useState<boolean>(false);

  const [selectedVoucher, setSelectedVoucher] = useState<FuelVoucherDto | null>(null);
  const [selectedChargesForDispersion, setSelectedChargesForDispersion] = useState<number[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [voucherStatusFilter, setVoucherStatusFilter] = useState<string>('ALL');
  const [chargeStatusFilter, setChargeStatusFilter] = useState<string>('ALL');

  const [createVoucherForm, setCreateVoucherForm] = useState<CreateFuelVoucherDto>({
    companyId: activeCompanyId,
    unitId: 0,
    unitCode: '',
    driverId: 0,
    driverFullName: '',
    tripId: 0,
    tripFolio: '',
    stationId: 0,
    stationName: '',
    fuelType: '',
    authorizedLiters: 0,
    unitPrice: 0,
    odometer: 0,
    isFullTankAllowed: false,
    notes: '',
  });

  const [authVoucherForm, setAuthVoucherForm] = useState<AuthorizeFuelVoucherDto>({
    voucherId: 0,
    approved: true,
    authorizedBy: '',
    reason: '',
  });

  const [cancelVoucherForm, setCancelVoucherForm] = useState<CancelFuelVoucherDto>({
    voucherId: 0,
    cancellationReason: '',
    user: '',
  });

  const [registerChargeForm, setRegisterChargeForm] = useState<RegisterFuelChargeDto>({
    companyId: activeCompanyId,
    fuelVoucherId: undefined,
    unitId: 0,
    unitCode: '',
    driverId: 0,
    driverFullName: '',
    tripId: 0,
    tripFolio: '',
    stationId: 0,
    stationName: '',
    ticketNumber: '',
    cardNumber: '',
    fuelType: '',
    litersCharged: 0,
    unitPrice: 0,
    odometer: 0,
    dispatchedAtUtc: new Date().toISOString(),
    notes: '',
  });

  const [reconcileForm, setReconcileForm] = useState<ReconcileFuelChargeDto>({
    companyId: activeCompanyId,
    fuelVoucherId: 0,
    fuelChargeId: 0,
    chargeExcessToDriver: false,
    discrepancyReason: '',
    evaluatedBy: '',
  });

  const [importLayoutForm, setImportLayoutForm] = useState<ImportFuelLayoutBatchDto>({
    companyId: activeCompanyId,
    providerType: 1,
    originalFileName: '',
    records: [],
    processedBy: '',
  });

  const [dispersionForm, setDispersionForm] = useState<DisperseFuelToSettlementDto>({
    companyId: activeCompanyId,
    fuelChargeIds: [],
    settlementFolio: '',
    dispersedBy: '',
  });

  const [stationForm, setStationForm] = useState<CreateFuelStationDto>({
    companyId: activeCompanyId,
    stationCode: '',
    name: '',
    providerType: 4,
    corporateName: '',
    taxIdRfc: '',
    address: '',
    city: '',
    state: '',
    contactPhone: '',
    contactEmail: '',
    agreedDieselPrice: 0,
    agreedUreaPrice: 0,
    corporateDiscountPerLiter: 0,
    latitude: 25.789123,
    longitude: -100.198456,
    operatingHours: '',
    notes: '',
  });

  const filteredVouchers = useMemo(() => {
    return vouchers.filter((v) => {
      const matchSearch =
        v.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        v.unitCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
        v.driverFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        v.stationName.toLowerCase().includes(searchTerm.toLowerCase());
      const matchStatus = voucherStatusFilter === 'ALL' || String(v.status) === voucherStatusFilter;
      return matchSearch && matchStatus;
    });
  }, [vouchers, searchTerm, voucherStatusFilter]);

  const filteredCharges = useMemo(() => {
    return charges.filter((c) => {
      const matchSearch =
        c.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        c.ticketNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
        c.unitCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
        c.driverFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        c.stationName.toLowerCase().includes(searchTerm.toLowerCase());
      const matchStatus = chargeStatusFilter === 'ALL' || String(c.status) === chargeStatusFilter;
      return matchSearch && matchStatus;
    });
  }, [charges, searchTerm, chargeStatusFilter]);

  return {
    activeCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedbackMessage,
    setFeedbackMessage,
    summary,
    setSummary,
    vouchers,
    setVouchers,
    charges,
    setCharges,
    reconciliations,
    setReconciliations,
    layoutBatches,
    setLayoutBatches,
    stations,
    setStations,
    showCreateVoucherModal,
    setShowCreateVoucherModal,
    showAuthorizeVoucherModal,
    setShowAuthorizeVoucherModal,
    showCancelVoucherModal,
    setShowCancelVoucherModal,
    showRegisterChargeModal,
    setShowRegisterChargeModal,
    showReconcileModal,
    setShowReconcileModal,
    showImportLayoutModal,
    setShowImportLayoutModal,
    showStationModal,
    setShowStationModal,
    showDisperseModal,
    setShowDisperseModal,
    selectedVoucher,
    setSelectedVoucher,
    selectedChargesForDispersion,
    setSelectedChargesForDispersion,
    searchTerm,
    setSearchTerm,
    voucherStatusFilter,
    setVoucherStatusFilter,
    chargeStatusFilter,
    setChargeStatusFilter,
    createVoucherForm,
    setCreateVoucherForm,
    authVoucherForm,
    setAuthVoucherForm,
    cancelVoucherForm,
    setCancelVoucherForm,
    registerChargeForm,
    setRegisterChargeForm,
    reconcileForm,
    setReconcileForm,
    importLayoutForm,
    setImportLayoutForm,
    dispersionForm,
    setDispersionForm,
    stationForm,
    setStationForm,
    filteredVouchers,
    filteredCharges,
  };
};

export type FuelAndDieselState = ReturnType<typeof useFuelAndDieselState>;
