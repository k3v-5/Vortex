import { useState } from 'react';
import { useAuth } from '../../contexts/AuthContext';
import { getActiveCompanyId } from '../../api/client';
import {
  YardDashboardKpisDto,
  YardTerminalDto,
  CreateYardTerminalRequest,
  YardParkingBaySlotDto,
  AssignBaySlotRequest,
  YardVehicleStayRecordDto,
  RegisterVehicleEntryRequest,
  RegisterVehicleExitRequest,
  YardInternalMoveOrderDto,
  CreateInternalMoveOrderRequest,
  YardManeuverVoucherDto,
  CreateYardManeuverVoucherRequest,
  YardManeuverInvoiceReconciliationDto,
  ReconcileManeuverInvoiceRequest,
} from '../../types/modular-engine';

export const useYardManagementState = () => {
  const { user } = useAuth();
  const activeCompanyId = user?.activeCompanyId ?? getActiveCompanyId() ?? 1;
  const [activeTab, setActiveTab] = useState<string>('terminals');

  const [kpis, setKpis] = useState<YardDashboardKpisDto | null>(null);
  const [terminals, setTerminals] = useState<YardTerminalDto[]>([]);
  const [selectedTerminalId, setSelectedTerminalId] = useState<number>(0);
  const [baySlots, setBaySlots] = useState<YardParkingBaySlotDto[]>([]);
  const [vehicleStays, setVehicleStays] = useState<YardVehicleStayRecordDto[]>([]);
  const [moveOrders, setMoveOrders] = useState<YardInternalMoveOrderDto[]>([]);
  const [vouchers, setVouchers] = useState<YardManeuverVoucherDto[]>([]);
  const [reconciliations, setReconciliations] = useState<YardManeuverInvoiceReconciliationDto[]>([]);

  const [isLoadingKpis, setIsLoadingKpis] = useState<boolean>(false);
  const [isLoadingData, setIsLoadingData] = useState<boolean>(false);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [modalError, setModalError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);
  const clearModalError = () => setModalError(null);

  const [isTerminalModalOpen, setIsTerminalModalOpenState] = useState<boolean>(false);
  const [isAssignSlotModalOpen, setIsAssignSlotModalOpenState] = useState<boolean>(false);
  const [isEntryModalOpen, setIsEntryModalOpenState] = useState<boolean>(false);

  const setIsTerminalModalOpen = (open: boolean) => { setModalError(null); setIsTerminalModalOpenState(open); };
  const setIsAssignSlotModalOpen = (open: boolean) => { setModalError(null); setIsAssignSlotModalOpenState(open); };
  const setIsEntryModalOpen = (open: boolean) => { setModalError(null); setIsEntryModalOpenState(open); };
  const [isExitModalOpen, setIsExitModalOpen] = useState<boolean>(false);
  const [isMoveModalOpen, setIsMoveModalOpen] = useState<boolean>(false);
  const [isVoucherModalOpen, setIsVoucherModalOpen] = useState<boolean>(false);
  const [isReconcileModalOpen, setIsReconcileModalOpen] = useState<boolean>(false);

  const [selectedSlotForAssign, setSelectedSlotForAssign] = useState<YardParkingBaySlotDto | null>(null);
  const [selectedStayForExit, setSelectedStayForExit] = useState<YardVehicleStayRecordDto | null>(null);
  const [selectedVoucherForRecon, setSelectedVoucherForRecon] = useState<YardManeuverVoucherDto | null>(null);
  const [activeBrowserKey, setActiveBrowserKey] = useState<string | null>(null);

  const [terminalForm, setTerminalForm] = useState<CreateYardTerminalRequest>({
    terminalCode: '',
    name: '',
    address: '',
    city: '',
    state: '',
    latitude: 25.80,
    longitude: -100.30,
    totalTractorCapacity: 0,
    totalTrailerCapacity: 0,
    totalReeferSlots: 0,
    surfaceSquareMeters: 0,
    hasGateSecurity: true,
    hasScaleWim: true,
    remarks: '',
  });

  const [assignForm, setAssignForm] = useState<AssignBaySlotRequest>({
    slotId: 0,
    economicNumber: '',
    vin: '',
    vehicleType: 'TRAILER_53',
  });

  const [entryForm, setEntryForm] = useState<RegisterVehicleEntryRequest>({
    terminalId: 0,
    vehicleType: 'TRACTOR',
    economicNumber: '',
    licensePlates: '',
    vin: '',
    operatorName: '',
    carrierName: '',
    entryReason: '',
    assignedSlotId: undefined,
    securitySealNumberIn: '',
    fuelLevelPercentageIn: 0,
    odometerReadingIn: 0,
    remarks: '',
  });

  const [exitForm, setExitForm] = useState<RegisterVehicleExitRequest>({
    stayRecordId: 0,
    securitySealNumberOut: '',
    fuelLevelPercentageOut: 0,
    odometerReadingOut: 0,
    remarks: '',
  });

  const [moveForm, setMoveForm] = useState<CreateInternalMoveOrderRequest>({
    stayRecordId: 0,
    targetSlotNumber: '',
    yardDriverEmployeeName: '',
    moveReason: '',
    priority: 'NORMAL',
    remarks: '',
  });

  const [voucherForm, setVoucherForm] = useState<CreateYardManeuverVoucherRequest>({
    terminalId: 0,
    relatedOrderFolio: '',
    maneuverProviderName: '',
    maneuverType: 'CARGA',
    laborPersonnelCount: 0,
    agreedAmount: 0,
    currency: 'MXN',
    authorizedByUserName: '',
    remarks: '',
  });

  const [reconForm, setReconForm] = useState<ReconcileManeuverInvoiceRequest>({
    maneuverVoucherId: 0,
    vendorTaxIdRfc: '',
    vendorLegalName: '',
    invoiceUuid: '',
    invoiceSeriesFolio: '',
    invoicedAmount: 0,
    reconciledByUserName: '',
  });

  return {
    activeCompanyId,
    activeTab,
    setActiveTab,
    kpis,
    setKpis,
    terminals,
    setTerminals,
    selectedTerminalId,
    setSelectedTerminalId,
    baySlots,
    setBaySlots,
    vehicleStays,
    setVehicleStays,
    moveOrders,
    setMoveOrders,
    vouchers,
    setVouchers,
    reconciliations,
    setReconciliations,
    isLoadingKpis,
    setIsLoadingKpis,
    isLoadingData,
    setIsLoadingData,
    isSubmitting,
    setIsSubmitting,
    errorMessage,
    setErrorMessage,
    modalError,
    setModalError,
    clearModalError,
    successMessage,
    setSuccessMessage,
    isTerminalModalOpen,
    setIsTerminalModalOpen,
    isAssignSlotModalOpen,
    setIsAssignSlotModalOpen,
    isEntryModalOpen,
    setIsEntryModalOpen,
    isExitModalOpen,
    setIsExitModalOpen,
    isMoveModalOpen,
    setIsMoveModalOpen,
    isVoucherModalOpen,
    setIsVoucherModalOpen,
    isReconcileModalOpen,
    setIsReconcileModalOpen,
    selectedSlotForAssign,
    setSelectedSlotForAssign,
    selectedStayForExit,
    setSelectedStayForExit,
    selectedVoucherForRecon,
    setSelectedVoucherForRecon,
    activeBrowserKey,
    setActiveBrowserKey,
    terminalForm,
    setTerminalForm,
    assignForm,
    setAssignForm,
    entryForm,
    setEntryForm,
    exitForm,
    setExitForm,
    moveForm,
    setMoveForm,
    voucherForm,
    setVoucherForm,
    reconForm,
    setReconForm,
  };
};

export type YardManagementState = ReturnType<typeof useYardManagementState>;
