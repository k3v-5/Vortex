import { useState } from 'react';
import { getActiveCompanyId } from '../../api/client';
import type {
  ElectronicFuelCardDto,
  DieselFuelVoucherDto,
  FuelDispensationReconciliationDto,
  ManeuverYardVoucherDto,
  FuelCardVoucherAuditLogDto,
  FuelCardsAndVouchersSummaryDto,
  CreateElectronicFuelCardRequest,
  AssignFuelCardRequest,
  CreateDieselFuelVoucherRequest,
  DispatchDieselFuelVoucherRequest,
  CreateFuelDispensationReconciliationRequest,
  CreateManeuverYardVoucherRequest,
} from '../../types/modular-engine';

export type FuelCardAndDieselTab = 'vouchers' | 'cards' | 'reconciliations' | 'maneuvers' | 'audit';

export interface FuelCardAndDieselVoucherState {
  selectedCompanyId: number;
  setSelectedCompanyId: (id: number) => void;
  activeTab: FuelCardAndDieselTab;
  setActiveTab: (tab: FuelCardAndDieselTab) => void;
  activeBrowserKey: string;
  setActiveBrowserKey: (key: string) => void;
  loading: boolean;
  setLoading: (loading: boolean) => void;
  error: string | null;
  setError: (err: string | null) => void;
  successMessage: string | null;
  setSuccessMessage: (msg: string | null) => void;

  summary: FuelCardsAndVouchersSummaryDto | null;
  setSummary: (s: FuelCardsAndVouchersSummaryDto | null) => void;
  vouchers: DieselFuelVoucherDto[];
  setVouchers: (v: DieselFuelVoucherDto[]) => void;
  cards: ElectronicFuelCardDto[];
  setCards: (c: ElectronicFuelCardDto[]) => void;
  reconciliations: FuelDispensationReconciliationDto[];
  setReconciliations: (r: FuelDispensationReconciliationDto[]) => void;
  maneuvers: ManeuverYardVoucherDto[];
  setManeuvers: (m: ManeuverYardVoucherDto[]) => void;
  auditLogs: FuelCardVoucherAuditLogDto[];
  setAuditLogs: (a: FuelCardVoucherAuditLogDto[]) => void;

  searchTerm: string;
  setSearchTerm: (s: string) => void;
  statusFilter: string;
  setStatusFilter: (s: string) => void;

  showCreateVoucherModal: boolean;
  setShowCreateVoucherModal: (show: boolean) => void;
  showDispatchVoucherModal: boolean;
  setShowDispatchVoucherModal: (show: boolean) => void;
  selectedVoucherForDispatch: DieselFuelVoucherDto | null;
  setSelectedVoucherForDispatch: (v: DieselFuelVoucherDto | null) => void;
  showCreateCardModal: boolean;
  setShowCreateCardModal: (show: boolean) => void;
  showAssignCardModal: boolean;
  setShowAssignCardModal: (show: boolean) => void;
  selectedCardForAssign: ElectronicFuelCardDto | null;
  setSelectedCardForAssign: (c: ElectronicFuelCardDto | null) => void;
  showCreateReconciliationModal: boolean;
  setShowCreateReconciliationModal: (show: boolean) => void;
  showCreateManeuverModal: boolean;
  setShowCreateManeuverModal: (show: boolean) => void;

  newVoucher: CreateDieselFuelVoucherRequest;
  setNewVoucher: React.Dispatch<React.SetStateAction<CreateDieselFuelVoucherRequest>>;
  dispatchData: DispatchDieselFuelVoucherRequest;
  setDispatchData: React.Dispatch<React.SetStateAction<DispatchDieselFuelVoucherRequest>>;
  newCard: CreateElectronicFuelCardRequest;
  setNewCard: React.Dispatch<React.SetStateAction<CreateElectronicFuelCardRequest>>;
  assignData: AssignFuelCardRequest;
  setAssignData: React.Dispatch<React.SetStateAction<AssignFuelCardRequest>>;
  newReconciliation: CreateFuelDispensationReconciliationRequest;
  setNewReconciliation: React.Dispatch<React.SetStateAction<CreateFuelDispensationReconciliationRequest>>;
  newManeuver: CreateManeuverYardVoucherRequest;
  setNewManeuver: React.Dispatch<React.SetStateAction<CreateManeuverYardVoucherRequest>>;
}

export const useFuelCardAndDieselVoucherState = (
  initialCompanyId?: number
): FuelCardAndDieselVoucherState => {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );
  const [activeTab, setActiveTab] = useState<FuelCardAndDieselTab>('vouchers');
  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('brw-reporte-vales-diesel');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<FuelCardsAndVouchersSummaryDto | null>(null);
  const [vouchers, setVouchers] = useState<DieselFuelVoucherDto[]>([]);
  const [cards, setCards] = useState<ElectronicFuelCardDto[]>([]);
  const [reconciliations, setReconciliations] = useState<FuelDispensationReconciliationDto[]>([]);
  const [maneuvers, setManeuvers] = useState<ManeuverYardVoucherDto[]>([]);
  const [auditLogs, setAuditLogs] = useState<FuelCardVoucherAuditLogDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [showCreateVoucherModal, setShowCreateVoucherModal] = useState<boolean>(false);
  const [showDispatchVoucherModal, setShowDispatchVoucherModal] = useState<boolean>(false);
  const [selectedVoucherForDispatch, setSelectedVoucherForDispatch] = useState<DieselFuelVoucherDto | null>(null);
  const [showCreateCardModal, setShowCreateCardModal] = useState<boolean>(false);
  const [showAssignCardModal, setShowAssignCardModal] = useState<boolean>(false);
  const [selectedCardForAssign, setSelectedCardForAssign] = useState<ElectronicFuelCardDto | null>(null);
  const [showCreateReconciliationModal, setShowCreateReconciliationModal] = useState<boolean>(false);
  const [showCreateManeuverModal, setShowCreateManeuverModal] = useState<boolean>(false);

  const [newVoucher, setNewVoucher] = useState<CreateDieselFuelVoucherRequest>({
    voucherType: '',
    tripAssignmentId: undefined,
    waybillNumber: '',
    operatorId: 0,
    operatorName: '',
    tractorUnitCode: '',
    reeferUnitCode: '',
    fuelType: 'DIESEL',
    authorizedLiters: 0,
    pricePerLiter: 0,
    currentOdometerKm: 0,
    previousOdometerKm: 0,
    fuelAgreementId: 0,
    stationOrVendorName: '',
    stationLocation: '',
    authorizationToken: '',
  });

  const [dispatchData, setDispatchData] = useState<DispatchDieselFuelVoucherRequest>({
    dispatchedLiters: 0,
    pricePerLiter: 0,
    stationOrVendorName: '',
    stationLocation: '',
  });

  const [newCard, setNewCard] = useState<CreateElectronicFuelCardRequest>({
    cardNumber: '',
    cardProvider: 'EDENRED',
    cardAlias: '',
    assignedOperatorId: undefined,
    assignedOperatorName: '',
    assignedUnitCode: '',
    dedicatedAccountName: '',
    creditLimit: 0,
    dailyLimit: 0,
    expirationDateUtc: '',
    cardNotes: '',
  });

  const [assignData, setAssignData] = useState<AssignFuelCardRequest>({
    assignedOperatorId: undefined,
    assignedOperatorName: '',
    assignedUnitCode: '',
    dedicatedAccountName: '',
  });

  const [newReconciliation, setNewReconciliation] = useState<CreateFuelDispensationReconciliationRequest>({
    dieselFuelVoucherId: 0,
    fuelInvoiceUuid: '',
    invoiceSeriesAndFolio: '',
    invoiceDateUtc: new Date().toISOString().substring(0, 10),
    vendorName: '',
    vendorRfc: '',
    invoicedLiters: 0,
    invoicedUnitPrice: 0,
    invoicedTotalAmount: 0,
  });

  const [newManeuver, setNewManeuver] = useState<CreateManeuverYardVoucherRequest>({
    tripAssignmentId: undefined,
    waybillNumber: '',
    yardOrStationLocation: '',
    operatorId: undefined,
    operatorName: '',
    crewLeaderName: '',
    maneuverCategory: 'CARGA_DESCARGA',
    description: '',
    rateAmount: 0,
    taxAmount: 0,
  });

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    activeBrowserKey,
    setActiveBrowserKey,
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    setSummary,
    vouchers,
    setVouchers,
    cards,
    setCards,
    reconciliations,
    setReconciliations,
    maneuvers,
    setManeuvers,
    auditLogs,
    setAuditLogs,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showCreateVoucherModal,
    setShowCreateVoucherModal,
    showDispatchVoucherModal,
    setShowDispatchVoucherModal,
    selectedVoucherForDispatch,
    setSelectedVoucherForDispatch,
    showCreateCardModal,
    setShowCreateCardModal,
    showAssignCardModal,
    setShowAssignCardModal,
    selectedCardForAssign,
    setSelectedCardForAssign,
    showCreateReconciliationModal,
    setShowCreateReconciliationModal,
    showCreateManeuverModal,
    setShowCreateManeuverModal,
    newVoucher,
    setNewVoucher,
    dispatchData,
    setDispatchData,
    newCard,
    setNewCard,
    assignData,
    setAssignData,
    newReconciliation,
    setNewReconciliation,
    newManeuver,
    setNewManeuver,
  };
};
