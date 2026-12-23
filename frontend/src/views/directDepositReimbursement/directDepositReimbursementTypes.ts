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

export type DirectDepositTabType = 'deposits' | 'reimbursements' | 'returns' | 'pettyCash' | 'audit';

export interface DirectDepositReimbursementState {
  selectedCompanyId: number;
  handleCompanyChange: (id: number) => void;
  activeTab: DirectDepositTabType;
  setActiveTab: (tab: DirectDepositTabType) => void;
  activeBrowserKey: string;
  setActiveBrowserKey: (key: string) => void;
  loading: boolean;
  error: string | null;
  setError: (err: string | null) => void;
  successMessage: string | null;
  setSuccessMessage: (msg: string | null) => void;
  metrics: DirectDepositSummaryDto | null;
  deposits: DirectDepositRequestDto[];
  reimbursements: RouteExpenseReimbursementDto[];
  returns: DepositReturnRecordDto[];
  additionalViaticos: AdditionalViaticoDepositDto[];
  pettyCashItems: PettyCashTreasuryDisbursementDto[];
  agreements: BankDepositAgreementDto[];
  auditLogs: DirectDepositAuditLogDto[];
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  statusFilter: string;
  setStatusFilter: (filter: string) => void;
  loadAllData: () => Promise<void>;
  showNotification: (msg: string) => void;
  actorName: string;

  // Modal display states
  showCreateDepositModal: boolean;
  setShowCreateDepositModal: (show: boolean) => void;
  showCreateReimbursementModal: boolean;
  setShowCreateReimbursementModal: (show: boolean) => void;
  showCreateReturnModal: boolean;
  setShowCreateReturnModal: (show: boolean) => void;
  showCreateViaticoModal: boolean;
  setShowCreateViaticoModal: (show: boolean) => void;
  showCreatePettyCashModal: boolean;
  setShowCreatePettyCashModal: (show: boolean) => void;

  // Form states
  newDeposit: CreateDirectDepositRequestDto;
  setNewDeposit: React.Dispatch<React.SetStateAction<CreateDirectDepositRequestDto>>;
  newReimbursement: CreateRouteExpenseReimbursementDto;
  setNewReimbursement: React.Dispatch<React.SetStateAction<CreateRouteExpenseReimbursementDto>>;
  newReturn: CreateDepositReturnRecordDto;
  setNewReturn: React.Dispatch<React.SetStateAction<CreateDepositReturnRecordDto>>;
  newViatico: CreateAdditionalViaticoDepositDto;
  setNewViatico: React.Dispatch<React.SetStateAction<CreateAdditionalViaticoDepositDto>>;
  newPettyCash: CreatePettyCashTreasuryDisbursementDto;
  setNewPettyCash: React.Dispatch<React.SetStateAction<CreatePettyCashTreasuryDisbursementDto>>;
}
