import { useState } from 'react';
import {
  FuelStorageTankDto,
  CreateFuelStorageTankRequest,
  UpdateTankTelemetryRequest,
  YardTankRefillDto,
  CreateYardTankRefillRequest,
  FuelDispenserTransactionDto,
  DispenseFuelTransactionRequest,
  RouteFuelVoucherDto,
  CreateRouteFuelVoucherRequest,
  ConfirmRouteFuelVoucherRequest,
  FuelInvoiceReconciliationDto,
  RunFuelReconciliationRequest,
  FuelManagementSummaryDto
} from '../../types/modular-engine';

export function useFuelManagementState() {
  const [activeTab, setActiveTab] = useState<'tanks' | 'refills' | 'dispensers' | 'vouchers'>('tanks');
  const [summary, setSummary] = useState<FuelManagementSummaryDto | null>(null);
  const [tanks, setTanks] = useState<FuelStorageTankDto[]>([]);
  const [refills, setRefills] = useState<YardTankRefillDto[]>([]);
  const [transactions, setTransactions] = useState<FuelDispenserTransactionDto[]>([]);
  const [vouchers, setVouchers] = useState<RouteFuelVoucherDto[]>([]);
  const [reconciliations, setReconciliations] = useState<FuelInvoiceReconciliationDto[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [showTankModal, setShowTankModal] = useState<boolean>(false);
  const [showTelemetryModal, setShowTelemetryModal] = useState<boolean>(false);
  const [selectedTank, setSelectedTank] = useState<FuelStorageTankDto | null>(null);
  const [showRefillModal, setShowRefillModal] = useState<boolean>(false);
  const [showDispenseModal, setShowDispenseModal] = useState<boolean>(false);
  const [showVoucherModal, setShowVoucherModal] = useState<boolean>(false);
  const [showConfirmVoucherModal, setShowConfirmVoucherModal] = useState<boolean>(false);
  const [selectedVoucher, setSelectedVoucher] = useState<RouteFuelVoucherDto | null>(null);
  const [showReconciliationModal, setShowReconciliationModal] = useState<boolean>(false);

  const [tankForm, setTankForm] = useState<CreateFuelStorageTankRequest>({
    tankCode: '',
    tankName: '',
    yardLocationId: 0,
    yardLocationName: '',
    fuelType: '',
    totalCapacityLiters: 0,
    safetyMinimumLiters: 0,
    probeTelemetryModel: '',
    profecoCalibrationCertificateFolio: '',
  });

  const [telemetryForm, setTelemetryForm] = useState<UpdateTankTelemetryRequest>({
    currentVolumeLiters: 0,
    currentTemperatureCelsius: 22.0,
    waterHeightMm: 0,
  });

  const [refillForm, setRefillForm] = useState<CreateYardTankRefillRequest>({
    tankId: 0,
    vendorId: 0,
    vendorName: '',
    vendorRfc: '',
    invoiceFolio: '',
    deliveryPipaPlate: '',
    grossWeightKg: 0,
    tareWeightKg: 0,
    litersInvoiced: 0,
    litersBeforeRefill: 0,
    litersAfterRefill: 0,
    unitPriceNet: 0,
    subtotal: 0,
    iepsAmount: 0,
    ivaAmount: 0,
    totalAmount: 0,
    observationNotes: '',
  });

  const [dispenseForm, setDispenseForm] = useState<DispenseFuelTransactionRequest>({
    tankId: 0,
    dispenserHoseCode: '',
    unitId: 0,
    economicNumber: '',
    operatorId: 0,
    operatorName: '',
    rfidCardNumber: '',
    odometerKm: 0,
    ecmOdometerKm: 0,
    litersDispensed: 0,
    unitCostPrice: 0,
    previousOdometerKm: 0,
  });

  const [voucherForm, setVoucherForm] = useState<CreateRouteFuelVoucherRequest>({
    tripAssignmentFolio: '',
    unitId: 0,
    economicNumber: '',
    operatorId: 0,
    operatorName: '',
    externalStationId: 0,
    stationName: '',
    stationBrandCode: '',
    locationDescription: '',
    authorizedLiters: 0,
    maxAuthorizedAmount: 0,
    fuelType: 'DIESEL_UBA',
    cardFolio: '',
  });

  const [confirmVoucherForm, setConfirmVoucherForm] = useState<ConfirmRouteFuelVoucherRequest>({
    confirmedLiters: 0,
    confirmedUnitPrice: 0,
    confirmedTotalAmount: 0,
    confirmedInvoiceFolio: '',
    confirmedInvoiceUuid: '',
  });

  const [reconciliationForm, setReconciliationForm] = useState<RunFuelReconciliationRequest>({
    vendorId: 0,
    vendorName: '',
    periodStartDateUtc: new Date(Date.now() - 30 * 86400000).toISOString(),
    periodEndDateUtc: new Date().toISOString(),
    totalInvoicedLiters: 0,
    totalInvoicedAmount: 0,
    resolutionNotes: '',
  });

  return {
    activeTab,
    setActiveTab,
    summary,
    setSummary,
    tanks,
    setTanks,
    refills,
    setRefills,
    transactions,
    setTransactions,
    vouchers,
    setVouchers,
    reconciliations,
    setReconciliations,
    loading,
    setLoading,
    error,
    setError,
    actionError,
    setActionError,
    searchTerm,
    setSearchTerm,
    showTankModal,
    setShowTankModal,
    showTelemetryModal,
    setShowTelemetryModal,
    selectedTank,
    setSelectedTank,
    showRefillModal,
    setShowRefillModal,
    showDispenseModal,
    setShowDispenseModal,
    showVoucherModal,
    setShowVoucherModal,
    showConfirmVoucherModal,
    setShowConfirmVoucherModal,
    selectedVoucher,
    setSelectedVoucher,
    showReconciliationModal,
    setShowReconciliationModal,
    tankForm,
    setTankForm,
    telemetryForm,
    setTelemetryForm,
    refillForm,
    setRefillForm,
    dispenseForm,
    setDispenseForm,
    voucherForm,
    setVoucherForm,
    confirmVoucherForm,
    setConfirmVoucherForm,
    reconciliationForm,
    setReconciliationForm,
  };
}
