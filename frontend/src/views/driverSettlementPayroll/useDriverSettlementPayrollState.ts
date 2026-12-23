import { useState, useMemo } from 'react';
import {
  DriverPayrollSettlementDto,
  CreateDriverPayrollSettlementDto,
  AddSettlementBonusDto,
  AddSettlementExpenseDto,
  AuditSettlementDocumentDto,
  DriverSettlementBankBatchDto,
  GenerateBankBatchDto,
  DriverSettlementSummaryKpiDto,
} from '../../types/modular-engine';
import {
  BonusWithSettlement,
  ExpenseWithSettlement,
  AuditWithSettlement,
} from './driverSettlementPayrollColumns';

export type DriverSettlementPayrollTab =
  | 'settlements'
  | 'bonuses'
  | 'expenses'
  | 'pod_audit'
  | 'bank_spei'
  | 'fiscal_cfdi';

export function useDriverSettlementPayrollState(companyId: number, userFullName: string) {
  const [activeTab, setActiveTab] = useState<DriverSettlementPayrollTab>('settlements');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedback, setFeedback] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [summary, setSummary] = useState<DriverSettlementSummaryKpiDto | null>(null);
  const [settlements, setSettlements] = useState<DriverPayrollSettlementDto[]>([]);
  const [bankBatches, setBankBatches] = useState<DriverSettlementBankBatchDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('ALL');
  const [selectedSettlementId, setSelectedSettlementId] = useState<number | null>(null);

  const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
  const [showAuthorizeModal, setShowAuthorizeModal] = useState<boolean>(false);
  const [showRevokeModal, setShowRevokeModal] = useState<boolean>(false);
  const [showCancelModal, setShowCancelModal] = useState<boolean>(false);
  const [showAddBonusModal, setShowAddBonusModal] = useState<boolean>(false);
  const [showAddExpenseModal, setShowAddExpenseModal] = useState<boolean>(false);
  const [showAuditDocModal, setShowAuditDocModal] = useState<boolean>(false);
  const [showBankBatchModal, setShowBankBatchModal] = useState<boolean>(false);

  const [createForm, setCreateForm] = useState<CreateDriverPayrollSettlementDto>({
    companyId,
    periodNumber: 42,
    periodStartDateUtc: new Date(Date.now() - 7 * 86400000).toISOString().split('T')[0],
    periodEndDateUtc: new Date().toISOString().split('T')[0],
    driverEmployeeId: 0,
    driverFullName: '',
    driverRfc: '',
    tractorUnitCode: '',
    tripsCount: 0,
    totalLoadedKm: 0,
    totalEmptyKm: 0,
    initialOdometer: 0,
    finalOdometer: 0,
    actualDieselLiters: 0,
    expectedDieselLiters: 0,
    targetYieldKmPerLiter: 0,
    freightTotalBilled: 0,
    tripBaseSalary: 0,
    mileageCommissions: 0,
    advanceAmortizations: 0,
    dieselExcessDeductions: 0,
    tollDiscrepancyDeductions: 0,
    yardAndDamageDeductions: 0,
    personalLoanDeductions: 0,
    savingsFundDeductions: 0,
    taxWithholdings: 0,
    notes: ''
  });

  const [authForm, setAuthForm] = useState({
    authorizedByUser: userFullName,
    isSecondLevelApproval: false,
    notes: ''
  });

  const [revokeForm, setRevokeForm] = useState({
    revokedByUser: userFullName,
    revocationReason: ''
  });

  const [cancelForm, setCancelForm] = useState({
    user: userFullName,
    cancellationReason: ''
  });

  const [bonusForm, setBonusForm] = useState<AddSettlementBonusDto>({
    companyId,
    driverPayrollSettlementId: 0,
    bonusType: 'DieselEfficiency',
    bonusDescription: '',
    targetMetricValue: 0,
    actualMetricValue: 0,
    bonusAmount: 0,
    approvedByUser: userFullName,
    isFiscalExempt: false,
    notes: ''
  });

  const [expenseForm, setExpenseForm] = useState<AddSettlementExpenseDto>({
    companyId,
    driverPayrollSettlementId: 0,
    expenseCategory: 'TollHighway',
    ticketInvoiceNumber: '',
    stationOrVendorName: '',
    expenseAmount: 0,
    isReimbursable: true,
    voucherFolio: '',
    approvedByUser: '',
    justification: ''
  });

  const [auditDocForm, setAuditDocForm] = useState<AuditSettlementDocumentDto>({
    companyId,
    driverPayrollSettlementId: 0,
    tripFolio: '',
    documentType: '',
    isPhysicallyReceived: false,
    digitalFileHash: '',
    auditedByUser: userFullName,
    isApprovedForSettlement: false,
    observations: ''
  });

  const [bankBatchForm, setBankBatchForm] = useState<GenerateBankBatchDto>({
    companyId,
    bankCode: 'BBVA',
    sourceAccount: '',
    settlementIds: [],
    dispersedByUser: userFullName
  });

  const activeSettlement = useMemo(() => {
    return settlements.find(s => s.id === selectedSettlementId) || settlements[0] || null;
  }, [settlements, selectedSettlementId]);

  const filteredSettlements = useMemo(() => {
    return settlements.filter(s => {
      const matchesSearch =
        s.settlementFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        s.driverFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        s.tractorUnitCode.toLowerCase().includes(searchTerm.toLowerCase());
      const matchesStatus = statusFilter === 'ALL' || s.status === statusFilter;
      return matchesSearch && matchesStatus;
    });
  }, [settlements, searchTerm, statusFilter]);

  const allBonuses = useMemo(() => {
    const list: BonusWithSettlement[] = [];
    settlements.forEach(s => {
      (s.bonuses || []).forEach(b => {
        list.push({ ...b, settlementFolio: s.settlementFolio, driverName: s.driverFullName });
      });
    });
    return list;
  }, [settlements]);

  const allExpenses = useMemo(() => {
    const list: ExpenseWithSettlement[] = [];
    settlements.forEach(s => {
      (s.expenses || []).forEach(e => {
        list.push({ ...e, settlementFolio: s.settlementFolio, driverName: s.driverFullName });
      });
    });
    return list;
  }, [settlements]);

  const allAudits = useMemo(() => {
    const list: AuditWithSettlement[] = [];
    settlements.forEach(s => {
      (s.documentAudits || []).forEach(d => {
        list.push({ ...d, settlementFolio: s.settlementFolio, driverName: s.driverFullName });
      });
    });
    return list;
  }, [settlements]);

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedback,
    setFeedback,
    summary,
    setSummary,
    settlements,
    setSettlements,
    bankBatches,
    setBankBatches,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    selectedSettlementId,
    setSelectedSettlementId,
    showCreateModal,
    setShowCreateModal,
    showAuthorizeModal,
    setShowAuthorizeModal,
    showRevokeModal,
    setShowRevokeModal,
    showCancelModal,
    setShowCancelModal,
    showAddBonusModal,
    setShowAddBonusModal,
    showAddExpenseModal,
    setShowAddExpenseModal,
    showAuditDocModal,
    setShowAuditDocModal,
    showBankBatchModal,
    setShowBankBatchModal,
    createForm,
    setCreateForm,
    authForm,
    setAuthForm,
    revokeForm,
    setRevokeForm,
    cancelForm,
    setCancelForm,
    bonusForm,
    setBonusForm,
    expenseForm,
    setExpenseForm,
    auditDocForm,
    setAuditDocForm,
    bankBatchForm,
    setBankBatchForm,
    activeSettlement,
    filteredSettlements,
    allBonuses,
    allExpenses,
    allAudits,
  };
}
