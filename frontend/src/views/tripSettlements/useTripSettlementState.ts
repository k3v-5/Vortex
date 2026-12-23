import { useState, useMemo } from 'react';
import { getActiveCompanyId } from '../../api/client';
import type {
  PartnerTripSettlementDto,
  CargoLasherReceiptDto,
  TreasurySettlementBankLayoutDto,
  CreatePartnerTripSettlementRequest,
  AuthorizePartnerTripSettlementRequest,
  CreateCargoLasherReceiptRequest,
  GroupCargoLasherReceiptsRequest,
  GenerateTreasuryLayoutRequest,
} from '../../types/modular-engine';

export function useTripSettlementState(initialCompanyId?: number) {
  const companyId = initialCompanyId || getActiveCompanyId() || 1;
  const [activeTab, setActiveTab] = useState<'settlements' | 'lashers' | 'treasury' | 'browsers' | 'lookups'>('settlements');

  const [settlements, setSettlements] = useState<PartnerTripSettlementDto[]>([]);
  const [lasherReceipts, setLasherReceipts] = useState<CargoLasherReceiptDto[]>([]);
  const [treasuryLayouts, setTreasuryLayouts] = useState<TreasurySettlementBankLayoutDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [statusFilter, setStatusFilter] = useState('');
  const [searchFilter, setSearchFilter] = useState('');

  const [isNewSettlementModalOpen, setIsNewSettlementModalOpen] = useState(false);
  const [isDetailModalOpen, setIsDetailModalOpen] = useState(false);
  const [isAuthModalOpen, setIsAuthModalOpen] = useState(false);
  const [isCancelModalOpen, setIsCancelModalOpen] = useState(false);
  const [isNewLasherReceiptModalOpen, setIsNewLasherReceiptModalOpen] = useState(false);
  const [isGroupLashersModalOpen, setIsGroupLashersModalOpen] = useState(false);
  const [isNewLayoutModalOpen, setIsNewLayoutModalOpen] = useState(false);

  const [selectedSettlement, setSelectedSettlement] = useState<PartnerTripSettlementDto | null>(null);
  const [actionLoading, setActionLoading] = useState(false);
  const [cancelReason, setCancelReason] = useState('');

  const [selectedBrowserKey, setSelectedBrowserKey] = useState('brw-liquidaciones-socios');
  const [selectedLookupKey, setSelectedLookupKey] = useState('pick-liquidaciones-socios');
  const [selectedLookupItem, setSelectedLookupItem] = useState<{ id: string | number; description: string } | null>(null);

  const [newSettlementForm, setNewSettlementForm] = useState<CreatePartnerTripSettlementRequest>({
    partnerId: 0,
    partnerName: '',
    partnerTaxId: '',
    settlementType: '',
    bankAccountClabe: '',
    remarks: '',
    companyId,
    trips: [
      {
        tripId: 0,
        assignmentOrderFolio: '',
        waybillFolio: '',
        tripDate: new Date().toISOString().substring(0, 10),
        economicNumber: '',
        operatorName: '',
        routeOrigin: '',
        routeDestination: '',
        freightAmount: 0,
        maneuverCharges: 0,
        operatorSalaryDeduction: 0,
        partnerCommissionRate: 0,
      },
    ],
    deductions: [
      {
        expenseConceptId: 0,
        expenseConceptName: '',
        expenseCategory: 'Combustible',
        voucherFolio: '',
        amount: 0,
        isDeductible: true,
        taxVoucherUuid: '',
        supplierTaxId: '',
        supplierName: '',
      },
    ],
  });

  const [authForm, setAuthForm] = useState<AuthorizePartnerTripSettlementRequest>({
    settlementId: 0,
    userId: 0,
    userName: '',
    userRole: 'DIRECCION',
    decision: 'AUTORIZADA',
    reason: '',
    companyId,
  });

  const [newLasherReceiptForm, setNewLasherReceiptForm] = useState<CreateCargoLasherReceiptRequest>({
    lasherWorkerId: 0,
    lasherWorkerName: '',
    lasherWorkerTaxId: '',
    yardLocationId: 0,
    yardLocationName: '',
    operationType: 'AMARRE',
    vehiclePlates: '',
    economicNumber: '',
    waybillFolio: '',
    grossPayAmount: 0,
    companyId,
  });

  const [groupLashersForm, setGroupLashersForm] = useState<GroupCargoLasherReceiptsRequest>({
    periodStartDate: new Date(Date.now() - 7 * 86400000).toISOString().substring(0, 10),
    periodEndDate: new Date().toISOString().substring(0, 10),
    receiptIds: [],
    companyId,
  });

  const [newLayoutForm, setNewLayoutForm] = useState<GenerateTreasuryLayoutRequest>({
    bankEntity: 'BBVA',
    settlementType: 'SOCIOS',
    sourceIds: [],
    companyId,
  });

  const filteredSettlements = useMemo(() => {
    return settlements.filter((s) => {
      const matchesSearch =
        searchFilter === '' ||
        s.folio.toLowerCase().includes(searchFilter.toLowerCase()) ||
        s.partnerName.toLowerCase().includes(searchFilter.toLowerCase()) ||
        s.partnerTaxId.toLowerCase().includes(searchFilter.toLowerCase());
      return matchesSearch;
    });
  }, [settlements, searchFilter]);

  const metrics = useMemo(() => {
    const totalDispersible = settlements
      .filter((s) => s.status === 'AUTORIZADA')
      .reduce((sum, s) => sum + s.netPayableAmount, 0);

    const pendingReviewCount = settlements.filter((s) => s.status === 'BORRADOR').length;
    const lashersReceiptsCount = lasherReceipts.length;
    const treasuryLayoutsCount = treasuryLayouts.length;

    return {
      totalDispersible,
      pendingReviewCount,
      lashersReceiptsCount,
      treasuryLayoutsCount,
    };
  }, [settlements, lasherReceipts, treasuryLayouts]);

  return {
    companyId,
    activeTab,
    setActiveTab,
    settlements,
    setSettlements,
    lasherReceipts,
    setLasherReceipts,
    treasuryLayouts,
    setTreasuryLayouts,
    loading,
    setLoading,
    error,
    setError,
    statusFilter,
    setStatusFilter,
    searchFilter,
    setSearchFilter,
    isNewSettlementModalOpen,
    setIsNewSettlementModalOpen,
    isDetailModalOpen,
    setIsDetailModalOpen,
    isAuthModalOpen,
    setIsAuthModalOpen,
    isCancelModalOpen,
    setIsCancelModalOpen,
    isNewLasherReceiptModalOpen,
    setIsNewLasherReceiptModalOpen,
    isGroupLashersModalOpen,
    setIsGroupLashersModalOpen,
    isNewLayoutModalOpen,
    setIsNewLayoutModalOpen,
    selectedSettlement,
    setSelectedSettlement,
    actionLoading,
    setActionLoading,
    cancelReason,
    setCancelReason,
    selectedBrowserKey,
    setSelectedBrowserKey,
    selectedLookupKey,
    setSelectedLookupKey,
    selectedLookupItem,
    setSelectedLookupItem,
    newSettlementForm,
    setNewSettlementForm,
    authForm,
    setAuthForm,
    newLasherReceiptForm,
    setNewLasherReceiptForm,
    groupLashersForm,
    setGroupLashersForm,
    newLayoutForm,
    setNewLayoutForm,
    filteredSettlements,
    metrics,
  };
}

export type TripSettlementState = ReturnType<typeof useTripSettlementState>;
