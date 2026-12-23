import { useState, useMemo } from 'react';
import {
  CommercialAccountDto,
  PortalUserAccessDto,
  DeliveryEvidenceDto,
  CommercialIncidentDto,
  ClientBillingRequirementDto,
  CommercialStatementItemDto,
  CommercialPortalSummaryKpisDto,
  CreateCommercialAccountRequest,
  UpdateCommercialAccountCreditRequest,
  RegisterPortalUserAccessRequest,
  UploadDeliveryEvidenceRequest,
  ReportCommercialIncidentRequest,
  ResolveCommercialIncidentRequest,
  SetClientBillingRequirementRequest,
} from '../../types/modular-engine';

export function useCommercialPortalState() {
  const [activeTab, setActiveTab] = useState<'accounts' | 'portalUsers' | 'evidences' | 'incidents' | 'billing'>('accounts');
  const [loading, setLoading] = useState(false);
  const [refreshing, setRefreshing] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [kpis, setKpis] = useState<CommercialPortalSummaryKpisDto | null>(null);
  const [accounts, setAccounts] = useState<CommercialAccountDto[]>([]);
  const [selectedAccountId, setSelectedAccountId] = useState<number | undefined>(undefined);

  const [portalUsers, setPortalUsers] = useState<PortalUserAccessDto[]>([]);
  const [evidences, setEvidences] = useState<DeliveryEvidenceDto[]>([]);
  const [incidents, setIncidents] = useState<CommercialIncidentDto[]>([]);
  const [billingRequirement, setBillingRequirement] = useState<ClientBillingRequirementDto | null>(null);
  const [statements, setStatements] = useState<CommercialStatementItemDto[]>([]);

  const [searchTerm, setSearchTerm] = useState('');
  const [selectedAccountTypeFilter, setSelectedAccountTypeFilter] = useState<string>('ALL');
  const [selectedIncidentStatusFilter, setSelectedIncidentStatusFilter] = useState<string>('ALL');

  const [showAccountModal, setShowAccountModal] = useState(false);
  const [showCreditModal, setShowCreditModal] = useState(false);
  const [showUserModal, setShowUserModal] = useState(false);
  const [showEvidenceModal, setShowEvidenceModal] = useState(false);
  const [showIncidentModal, setShowIncidentModal] = useState(false);
  const [showResolveModal, setShowResolveModal] = useState(false);
  const [showBillingModal, setShowBillingModal] = useState(false);

  const [selectedAccountForCredit, setSelectedAccountForCredit] = useState<CommercialAccountDto | null>(null);
  const [selectedIncidentForResolve, setSelectedIncidentForResolve] = useState<CommercialIncidentDto | null>(null);

  const [accountForm, setAccountForm] = useState<CreateCommercialAccountRequest>({
    accountCode: '',
    legalBusinessName: '',
    commercialTradeName: '',
    taxIdRfc: '',
    fiscalRegimeCode: '601',
    postalCode: '',
    fiscalAddress: '',
    accountType: 'Client',
    creditLimitAmount: 0,
    creditDaysAllowed: 0,
    primaryContactName: '',
    primaryEmail: '',
    primaryPhone: '',
    defaultCurrency: 'MXN',
    notes: '',
  });

  const [creditForm, setCreditForm] = useState<UpdateCommercialAccountCreditRequest>({
    accountId: 0,
    creditLimitAmount: 0,
    creditDaysAllowed: 0,
    isCreditBlocked: false,
    creditBlockReason: '',
  });

  const [userForm, setUserForm] = useState<RegisterPortalUserAccessRequest>({
    commercialAccountId: 0,
    username: '',
    fullName: '',
    email: '',
    initialPassword: '',
    userRole: 'Billing',
    isMfaRequired: false,
    assignedExecutiveEmployeeName: '',
    phoneNumber: '',
  });

  const [evidenceForm, setEvidenceForm] = useState<UploadDeliveryEvidenceRequest>({
    commercialAccountId: 0,
    shippingOrderFolio: '',
    invoiceFolio: '',
    evidenceType: 'SignedPod',
    fileName: '',
    storageUrl: '',
    receiverPersonName: '',
    deliveryLocationAddress: '',
    latitude: 0,
    longitude: 0,
    notes: '',
  });

  const [incidentForm, setIncidentForm] = useState<ReportCommercialIncidentRequest>({
    commercialAccountId: 0,
    title: '',
    incidentCategory: 'LOGISTICA',
    severity: 'Medium',
    associatedOrderOrInvoiceFolio: '',
    reportedBy: '',
    incidentDescription: '',
    financialImpactAmount: 0,
  });

  const [resolveForm, setResolveForm] = useState<ResolveCommercialIncidentRequest>({
    incidentId: 0,
    resolutionNotes: '',
    finalStatus: 'Resolved',
  });

  const [billingForm, setBillingForm] = useState<SetClientBillingRequirementRequest>({
    commercialAccountId: 0,
    requiresPurchaseOrderRef: true,
    requiresDeliveryProofPod: true,
    requiresXmlAddenda: false,
    addendaIdentifier: '',
    defaultCfdiUsageCode: 'G03',
    defaultPaymentMethodCode: 'PPD',
    defaultPaymentTypeCode: '03',
    requiresAdvanceCopyByEmail: true,
    notificationEmails: '',
    specificBillingInstructions: '',
  });

  const filteredAccounts = useMemo(() => {
    return accounts.filter(acc => {
      const matchSearch =
        acc.legalBusinessName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        acc.accountCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
        acc.taxIdRfc.toLowerCase().includes(searchTerm.toLowerCase());

      const typeStr = typeof acc.accountType === 'string'
        ? acc.accountType
        : (acc.accountType === 1 ? 'Client' : acc.accountType === 2 ? 'Vendor' : 'Both');
      const matchType = selectedAccountTypeFilter === 'ALL' || typeStr.toUpperCase() === selectedAccountTypeFilter.toUpperCase();

      return matchSearch && matchType;
    });
  }, [accounts, searchTerm, selectedAccountTypeFilter]);

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    refreshing,
    setRefreshing,
    error,
    setError,
    kpis,
    setKpis,
    accounts,
    setAccounts,
    selectedAccountId,
    setSelectedAccountId,
    portalUsers,
    setPortalUsers,
    evidences,
    setEvidences,
    incidents,
    setIncidents,
    billingRequirement,
    setBillingRequirement,
    statements,
    setStatements,
    searchTerm,
    setSearchTerm,
    selectedAccountTypeFilter,
    setSelectedAccountTypeFilter,
    selectedIncidentStatusFilter,
    setSelectedIncidentStatusFilter,
    showAccountModal,
    setShowAccountModal,
    showCreditModal,
    setShowCreditModal,
    showUserModal,
    setShowUserModal,
    showEvidenceModal,
    setShowEvidenceModal,
    showIncidentModal,
    setShowIncidentModal,
    showResolveModal,
    setShowResolveModal,
    showBillingModal,
    setShowBillingModal,
    selectedAccountForCredit,
    setSelectedAccountForCredit,
    selectedIncidentForResolve,
    setSelectedIncidentForResolve,
    accountForm,
    setAccountForm,
    creditForm,
    setCreditForm,
    userForm,
    setUserForm,
    evidenceForm,
    setEvidenceForm,
    incidentForm,
    setIncidentForm,
    resolveForm,
    setResolveForm,
    billingForm,
    setBillingForm,
    filteredAccounts,
  };
}
