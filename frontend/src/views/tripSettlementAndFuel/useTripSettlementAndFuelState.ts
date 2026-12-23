import { useState } from 'react';
import {
  TripSettlementSummary,
  TripSettlementDetails,
  CreateTripSettlementPayload,
  AddSettlementExpensePayload,
  AddSettlementAdvancePayload,
  AuthorizeSettlementPayload,
  FuelLoadSummary,
  FuelLoadDetails,
  CreateFuelLoadPayload,
  SettlementFuelAuditResult,
} from '../../types/modular-engine';

export const useTripSettlementAndFuelState = (companyId: number) => {
  const [activeTab, setActiveTab] = useState<'settlements' | 'fuel' | 'audit'>('settlements');
  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [settlements, setSettlements] = useState<TripSettlementSummary[]>([]);
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');
  const [searchFilter, setSearchFilter] = useState<string>('');

  const [selectedSettlement, setSelectedSettlement] = useState<TripSettlementDetails | null>(null);
  const [showDetailModal, setShowDetailModal] = useState(false);

  const [showCreateSettlementModal, setShowCreateSettlementModal] = useState(false);
  const [newSettlement, setNewSettlement] = useState<CreateTripSettlementPayload>({
    companyId: companyId,
    assignmentOrderId: 0,
    unitId: 0,
    operatorId: 0,
    initialOdometerKm: 0,
    finalOdometerKm: 0,
    baseFreightAmount: 0,
    routeDescription: '',
  });

  const [activeSettlementId, setActiveSettlementId] = useState<number | null>(null);
  const [showAddExpenseModal, setShowAddExpenseModal] = useState(false);
  const [newExpense, setNewExpense] = useState<AddSettlementExpensePayload>({
    expenseType: 'CASETA_PEAJE',
    amount: 0,
    voucherOrTicketNumber: '',
    electronicTagOrUuid: '',
    notes: '',
  });

  const [showAddAdvanceModal, setShowAddAdvanceModal] = useState(false);
  const [newAdvance, setNewAdvance] = useState<AddSettlementAdvancePayload>({
    amount: 0,
    paymentMethod: 'TRANSFERENCIA',
    referenceNumber: '',
    comments: '',
  });

  const [showAuthorizeModal, setShowAuthorizeModal] = useState(false);
  const [authPayload, setAuthPayload] = useState<AuthorizeSettlementPayload>({
    bankDepositReference: '',
    comments: '',
  });

  const [showPayModal, setShowPayModal] = useState(false);
  const [payBankRef, setPayBankRef] = useState('SPEI-TRANS-001');

  const [fuelLoads, setFuelLoads] = useState<FuelLoadSummary[]>([]);
  const [sourceFilter, setSourceFilter] = useState<string>('TODOS');
  const [fuelSearch, setFuelSearch] = useState<string>('');
  const [showCreateFuelModal, setShowCreateFuelModal] = useState(false);
  const [newFuelLoad, setNewFuelLoad] = useState<CreateFuelLoadPayload>({
    companyId: companyId,
    unitId: 0,
    operatorId: 0,
    liters: 0,
    pricePerLiter: 0,
    odometerKm: 0,
    sourceType: '',
    stationName: '',
    stationCity: '',
    voucherNumber: '',
  });

  const [selectedFuelDetail, setSelectedFuelDetail] = useState<FuelLoadDetails | null>(null);
  const [showFuelDetailModal, setShowFuelDetailModal] = useState(false);

  const [auditFuelPrice, setAuditFuelPrice] = useState<number>(0);
  const [auditResult, setAuditResult] = useState<SettlementFuelAuditResult | null>(null);
  const [showAuditModal, setShowAuditModal] = useState(false);

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    settlements,
    setSettlements,
    statusFilter,
    setStatusFilter,
    searchFilter,
    setSearchFilter,
    selectedSettlement,
    setSelectedSettlement,
    showDetailModal,
    setShowDetailModal,
    showCreateSettlementModal,
    setShowCreateSettlementModal,
    newSettlement,
    setNewSettlement,
    activeSettlementId,
    setActiveSettlementId,
    showAddExpenseModal,
    setShowAddExpenseModal,
    newExpense,
    setNewExpense,
    showAddAdvanceModal,
    setShowAddAdvanceModal,
    newAdvance,
    setNewAdvance,
    showAuthorizeModal,
    setShowAuthorizeModal,
    authPayload,
    setAuthPayload,
    showPayModal,
    setShowPayModal,
    payBankRef,
    setPayBankRef,
    fuelLoads,
    setFuelLoads,
    sourceFilter,
    setSourceFilter,
    fuelSearch,
    setFuelSearch,
    showCreateFuelModal,
    setShowCreateFuelModal,
    newFuelLoad,
    setNewFuelLoad,
    selectedFuelDetail,
    setSelectedFuelDetail,
    showFuelDetailModal,
    setShowFuelDetailModal,
    auditFuelPrice,
    setAuditFuelPrice,
    auditResult,
    setAuditResult,
    showAuditModal,
    setShowAuditModal,
  };
};

export type TripSettlementAndFuelState = ReturnType<typeof useTripSettlementAndFuelState>;
