import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  DirectDepositRequestDto,
  RouteExpenseReimbursementDto,
  DepositReturnRecordDto,
  AdditionalViaticoDepositDto,
  PettyCashTreasuryDisbursementDto,
  BankDepositAgreementDto,
  DirectDepositSummaryDto,
  DirectDepositAuditLogDto,
  CreateDirectDepositRequestDto,
  CreateRouteExpenseReimbursementDto,
  CreateDepositReturnRecordDto,
  CreateAdditionalViaticoDepositDto,
  CreatePettyCashTreasuryDisbursementDto
} from '../../types/modular-engine';
import { DirectDepositTabType, DirectDepositReimbursementState } from './directDepositReimbursementTypes';

export function useDirectDepositReimbursementData(initialCompanyId?: number): DirectDepositReimbursementState {
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(() => initialCompanyId || getActiveCompanyId());

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const [activeTab, setActiveTab] = useState<DirectDepositTabType>('deposits');
  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('brw-depositos-directos-tesoreria-bancos');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [metrics, setMetrics] = useState<DirectDepositSummaryDto | null>(null);
  const [deposits, setDeposits] = useState<DirectDepositRequestDto[]>([]);
  const [reimbursements, setReimbursements] = useState<RouteExpenseReimbursementDto[]>([]);
  const [returns, setReturns] = useState<DepositReturnRecordDto[]>([]);
  const [additionalViaticos, setAdditionalViaticos] = useState<AdditionalViaticoDepositDto[]>([]);
  const [pettyCashItems, setPettyCashItems] = useState<PettyCashTreasuryDisbursementDto[]>([]);
  const [agreements, setAgreements] = useState<BankDepositAgreementDto[]>([]);
  const [auditLogs, setAuditLogs] = useState<DirectDepositAuditLogDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [showCreateDepositModal, setShowCreateDepositModal] = useState<boolean>(false);
  const [showCreateReimbursementModal, setShowCreateReimbursementModal] = useState<boolean>(false);
  const [showCreateReturnModal, setShowCreateReturnModal] = useState<boolean>(false);
  const [showCreateViaticoModal, setShowCreateViaticoModal] = useState<boolean>(false);
  const [showCreatePettyCashModal, setShowCreatePettyCashModal] = useState<boolean>(false);

  const [newDeposit, setNewDeposit] = useState<CreateDirectDepositRequestDto>({
    applicantUserId: 0,
    applicantName: '',
    beneficiaryId: 0,
    beneficiaryName: '',
    beneficiaryCategory: '',
    beneficiaryBankName: '',
    beneficiaryAccountNumber: '',
    beneficiaryClabe: '',
    beneficiaryRfc: '',
    beneficiaryAccountingAccount: '',
    amount: 0,
    currency: 'MXN',
    concept: '',
    paymentType: 'TRANSFERENCIA',
    tractorUnitCode: ''
  });

  const [newReimbursement, setNewReimbursement] = useState<CreateRouteExpenseReimbursementDto>({
    operatorId: 0,
    operatorName: '',
    operatorRfc: '',
    waybillFolio: '',
    unitCode: '',
    expenseDateUtc: new Date().toISOString().split('T')[0],
    reimbursementCategory: '',
    description: '',
    claimedAmount: 0,
    hasFiscalInvoice: false,
    invoiceFolioOrReceiptNumber: '',
    fiscalUuid: '',
    supplierName: '',
    supplierRfc: ''
  });

  const [newReturn, setNewReturn] = useState<CreateDepositReturnRecordDto>({
    entityType: 'CLIENTE',
    beneficiaryId: 0,
    beneficiaryName: '',
    originalDepositAmount: 0,
    returnedAmount: 0,
    returnReason: '',
    returnMethod: '',
    bankReference: ''
  });

  const [newViatico, setNewViatico] = useState<CreateAdditionalViaticoDepositDto>({
    tripAssignmentId: 0,
    waybillNumber: '',
    operatorId: 0,
    operatorName: '',
    tractorUnitCode: '',
    contingencyReason: '',
    justification: '',
    requestedAmount: 0
  });

  const [newPettyCash, setNewPettyCash] = useState<CreatePettyCashTreasuryDisbursementDto>({
    pettyCashBoxId: 0,
    pettyCashBoxName: '',
    custodianUserId: 0,
    custodianName: '',
    disbursementAmount: 0,
    paymentMethod: 'LAYOUT_BANCARIO',
    bankId: 0,
    bankName: '',
    bankAccountNumber: '',
    bankLayoutFormat: 'BBVA_MULTIPAGOS'
  });

  const loadAllData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [m, dep, reimb, ret, viat, pc, agr, logs] = await Promise.all([
        api.directDepositReimbursements.getMetrics(selectedCompanyId),
        api.directDepositReimbursements.getDirectDeposits(selectedCompanyId),
        api.directDepositReimbursements.getReimbursements(selectedCompanyId),
        api.directDepositReimbursements.getReturns(selectedCompanyId),
        api.directDepositReimbursements.getAdditionalViaticos(selectedCompanyId),
        api.directDepositReimbursements.getPettyCashDisbursements(selectedCompanyId),
        api.directDepositReimbursements.getAgreements(selectedCompanyId),
        api.directDepositReimbursements.getAuditLogs(selectedCompanyId),
      ]);
      setMetrics(m);
      setDeposits(dep);
      setReimbursements(reimb);
      setReturns(ret);
      setAdditionalViaticos(viat);
      setPettyCashItems(pc);
      setAgreements(agr);
      setAuditLogs(logs);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar información operativa.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadAllData();
  }, [selectedCompanyId, loadAllData]);

  const showNotification = useCallback((msg: string) => {
    setSuccessMessage(msg);
    setTimeout(() => setSuccessMessage(null), 4000);
  }, []);

  return {
    selectedCompanyId,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    activeBrowserKey,
    setActiveBrowserKey,
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    metrics,
    deposits,
    reimbursements,
    returns,
    additionalViaticos,
    pettyCashItems,
    agreements,
    auditLogs,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    loadAllData,
    showNotification,
    actorName,
    showCreateDepositModal,
    setShowCreateDepositModal,
    showCreateReimbursementModal,
    setShowCreateReimbursementModal,
    showCreateReturnModal,
    setShowCreateReturnModal,
    showCreateViaticoModal,
    setShowCreateViaticoModal,
    showCreatePettyCashModal,
    setShowCreatePettyCashModal,
    newDeposit,
    setNewDeposit,
    newReimbursement,
    setNewReimbursement,
    newReturn,
    setNewReturn,
    newViatico,
    setNewViatico,
    newPettyCash,
    setNewPettyCash,
  };
}
