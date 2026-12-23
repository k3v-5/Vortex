// Vortex ERP - Modular Engine Types Part 158
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface RegisterTerminalOperationExpenseRequest {
  yardSpottingMovementId: number;
  expenseType: string;
  amount: number;
  currency: string;
  authorizedBy?: string | null;
  receiptOrTicketNumber?: string | null;
  expenseDescription?: string | null;
}

export type CommercialAccountType = 'Client' | 'Vendor' | 'Both' | number;

export type CommercialHomologationStatus = 'Pending' | 'InReview' | 'Approved' | 'Rejected' | number;

export type PortalUserRole = 'Admin' | 'Billing' | 'Logistics' | 'Finance' | number;

export type IncidentSeverity = 'Low' | 'Medium' | 'High' | 'Critical' | number;

export type CommercialIncidentStatus = 'Open' | 'UnderReview' | 'Resolved' | 'Rejected' | number;

export type EvidenceType = 'SignedPod' | 'ScaleTicket' | 'DeliveryPhoto' | 'CustomsClearance' | 'VendorInvoiceXml' | number;

export interface CommercialPortalSummaryKpisDto {
  totalActiveAccountsCount: number;
  totalPortalUsersCount: number;
  totalEvidencesRegisteredCount: number;
  openIncidentsCount: number;
  totalReceivablesBalance: number;
  totalOverdueBalance: number;
  overdueAccountsCount: number;
}

export interface CommercialAccountDto {
  id: number;
  companyId: number;
  accountCode: string;
  legalBusinessName: string;
  commercialTradeName: string;
  taxIdRfc: string;
  fiscalRegimeCode: string;
  postalCode: string;
  fiscalAddress: string;
  accountType: CommercialAccountType;
  homologationStatus: CommercialHomologationStatus;
  creditLimitAmount: number;
  creditDaysAllowed: number;
  currentBalanceDue: number;
  isCreditBlocked: boolean;
  creditBlockReason?: string | null;
  hasPortalAccessEnabled: boolean;
  primaryContactName: string;
  primaryEmail: string;
  primaryPhone: string;
  defaultCurrency?: string | null;
  notes?: string | null;
  createdAtUtc: string;
}

export interface PortalUserAccessDto {
  id: number;
  companyId: number;
  commercialAccountId: number;
  commercialAccountName: string;
  username: string;
  fullName: string;
  email: string;
  userRole: PortalUserRole;
  isActive: boolean;
  isMfaRequired: boolean;
  lastLoginAtUtc?: string | null;
  assignedExecutiveEmployeeName?: string | null;
  phoneNumber?: string | null;
  createdAtUtc: string;
}

export interface DeliveryEvidenceDto {
  id: number;
  companyId: number;
  commercialAccountId: number;
  commercialAccountName: string;
  evidenceFolio: string;
  shippingOrderFolio: string;
  invoiceFolio?: string | null;
  evidenceType: EvidenceType;
  fileName: string;
  storageUrl: string;
  fileSha256Hash: string;
  deliveryTimestampUtc: string;
  receiverPersonName: string;
  deliveryLocationAddress?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  isVerified: boolean;
  verifiedBy?: string | null;
  notes?: string | null;
  createdAtUtc: string;
}

export interface CommercialIncidentDto {
  id: number;
  companyId: number;
  commercialAccountId: number;
  commercialAccountName: string;
  folio: string;
  title: string;
  incidentCategory: string;
  severity: IncidentSeverity;
  status: CommercialIncidentStatus;
  associatedOrderOrInvoiceFolio?: string | null;
  reportedBy: string;
  incidentDescription: string;
  assignedRepresentativeName?: string | null;
  resolutionNotes?: string | null;
  resolvedAtUtc?: string | null;
  financialImpactAmount?: number | null;
  createdAtUtc: string;
}

export interface ClientBillingRequirementDto {
  id: number;
  companyId: number;
  commercialAccountId: number;
  commercialAccountName: string;
  requiresPurchaseOrderRef: boolean;
  requiresDeliveryProofPod: boolean;
  requiresXmlAddenda: boolean;
  addendaIdentifier?: string | null;
  defaultCfdiUsageCode: string;
  defaultPaymentMethodCode: string;
  defaultPaymentTypeCode: string;
  requiresAdvanceCopyByEmail: boolean;
  notificationEmails: string;
  specificBillingInstructions?: string | null;
  createdAtUtc: string;
}

export interface CommercialStatementItemDto {
  id: number;
  companyId: number;
  commercialAccountId: number;
  commercialAccountName: string;
  invoiceFolio: string;
  fiscalUuid: string;
  issueDateUtc: string;
  dueDateUtc: string;
  currency: string;
  totalAmount: number;
  paidAmount: number;
  outstandingBalance: number;
  daysOverdue: number;
  status: string;
  lastPaymentDateUtc?: string | null;
}

export interface CreateCommercialAccountRequest {
  accountCode: string;
  legalBusinessName: string;
  commercialTradeName: string;
  taxIdRfc: string;
  fiscalRegimeCode: string;
  postalCode: string;
  fiscalAddress: string;
  accountType: CommercialAccountType;
  creditLimitAmount: number;
  creditDaysAllowed: number;
  primaryContactName: string;
  primaryEmail: string;
  primaryPhone: string;
  defaultCurrency?: string | null;
  notes?: string | null;
}

export interface UpdateCommercialAccountCreditRequest {
  accountId: number;
  creditLimitAmount: number;
  creditDaysAllowed: number;
  isCreditBlocked: boolean;
  creditBlockReason?: string | null;
}

export interface RegisterPortalUserAccessRequest {
  commercialAccountId: number;
  username: string;
  fullName: string;
  email: string;
  initialPassword?: string | null;
  userRole: PortalUserRole;
  isMfaRequired: boolean;
  assignedExecutiveEmployeeName?: string | null;
  phoneNumber?: string | null;
}

export interface UploadDeliveryEvidenceRequest {
  commercialAccountId: number;
  shippingOrderFolio: string;
  invoiceFolio?: string | null;
  evidenceType: EvidenceType;
  fileName: string;
  storageUrl: string;
  receiverPersonName: string;
  deliveryLocationAddress?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  notes?: string | null;
}

export interface ReportCommercialIncidentRequest {
  commercialAccountId: number;
  title: string;
  incidentCategory: string;
  severity: IncidentSeverity;
  associatedOrderOrInvoiceFolio?: string | null;
  reportedBy: string;
  incidentDescription: string;
  financialImpactAmount?: number | null;
}

export interface ResolveCommercialIncidentRequest {
  incidentId: number;
  resolutionNotes: string;
  finalStatus: CommercialIncidentStatus;
}

export interface SetClientBillingRequirementRequest {
  commercialAccountId: number;
  requiresPurchaseOrderRef: boolean;
  requiresDeliveryProofPod: boolean;
  requiresXmlAddenda: boolean;
  addendaIdentifier?: string | null;
  defaultCfdiUsageCode: string;
  defaultPaymentMethodCode: string;
  defaultPaymentTypeCode: string;
  requiresAdvanceCopyByEmail: boolean;
  notificationEmails: string;
  specificBillingInstructions?: string | null;
}

export type EdiBatchStatus = 1 | 2 | 3 | 4;

export type EdiTransactionType = 204 | 214 | 210 | 990 | 900;

export type FreightOrderPlanStatus = 1 | 2 | 3 | 4;

export type AdditionalChargeStatus = 1 | 2 | 3 | 4;
