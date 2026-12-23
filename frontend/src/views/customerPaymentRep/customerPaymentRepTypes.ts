import {
  CustomerBankDepositDto,
  CustomerPaymentApplicationDto,
  CfdiPaymentComplementRepDto,
  DepositDocumentAttachmentDto,
  PendingInvoiceForPaymentDto,
  CustomerPaymentKpisDto,
  RegisterCustomerBankDepositRequest,
  ReconcileDepositSpeiRequest,
} from '../../types/modular-engine';

export type CustomerPaymentRepTab = 'depositos' | 'aplicaciones' | 'complements' | 'expedientes';

export interface CustomerPaymentRepState {
  selectedCompanyId: number;
  setSelectedCompanyId: (id: number) => void;
  handleCompanyChange: (id: number) => void;
  activeTab: CustomerPaymentRepTab;
  setActiveTab: (tab: CustomerPaymentRepTab) => void;
  loading: boolean;
  kpis: CustomerPaymentKpisDto | null;
  deposits: CustomerBankDepositDto[];
  applications: CustomerPaymentApplicationDto[];
  complements: CfdiPaymentComplementRepDto[];
  pendingInvoices: PendingInvoiceForPaymentDto[];
  setPendingInvoices: React.Dispatch<React.SetStateAction<PendingInvoiceForPaymentDto[]>>;
  depositDocs: DepositDocumentAttachmentDto[];
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  statusFilter: string;
  setStatusFilter: (filter: string) => void;
  selectedDepositId: number | null;
  setSelectedDepositId: (id: number | null) => void;
  handleSelectDeposit: (depId: number) => Promise<void>;
  actionError: string | null;
  setActionError: (msg: string | null) => void;
  actionSuccess: string | null;
  setActionSuccess: (msg: string | null) => void;
  loadData: () => Promise<void>;
}

export interface CustomerPaymentRepOperations {
  showNewDepositModal: boolean;
  setShowNewDepositModal: (show: boolean) => void;
  showNewAppModal: boolean;
  setShowNewAppModal: (show: boolean) => void;
  showReconcileModal: boolean;
  setShowReconcileModal: (show: boolean) => void;
  showStampModal: boolean;
  setShowStampModal: (show: boolean) => void;
  showCancelCompModal: boolean;
  setShowCancelCompModal: (show: boolean) => void;
  newDeposit: RegisterCustomerBankDepositRequest;
  setNewDeposit: React.Dispatch<React.SetStateAction<RegisterCustomerBankDepositRequest>>;
  reconcileData: ReconcileDepositSpeiRequest;
  setReconcileData: React.Dispatch<React.SetStateAction<ReconcileDepositSpeiRequest>>;
  appDepositId: number;
  appClientName: string;
  appClientId: number;
  appliedAmounts: Record<number, number>;
  totalToApply: number;
  handleAmountChange: (facturaId: number, val: string) => void;
  stampAppId: number;
  stampSerie: string;
  setStampSerie: (serie: string) => void;
  stampFormaPago: string;
  setStampFormaPago: (forma: string) => void;
  cancelCompId: number;
  cancelMotivo: string;
  setCancelMotivo: (motivo: string) => void;
  cancelUuidSustitucion: string;
  setCancelUuidSustitucion: (uuid: string) => void;
  handleCreateDeposit: (e: React.FormEvent) => Promise<void>;
  handleOpenReconcile: (dep: CustomerBankDepositDto) => void;
  handleReconcileSpei: (e: React.FormEvent) => Promise<void>;
  handleOpenNewApplication: (dep: CustomerBankDepositDto) => Promise<void>;
  handleCreateApplication: (e: React.FormEvent) => Promise<void>;
  handleCancelApplication: (appId: number) => Promise<void>;
  handleOpenStamp: (appItem: CustomerPaymentApplicationDto) => void;
  handleGenerateStamp: (e: React.FormEvent) => Promise<void>;
  handleOpenCancelComp: (compId: number) => void;
  handleCancelComplement: (e: React.FormEvent) => Promise<void>;
}
