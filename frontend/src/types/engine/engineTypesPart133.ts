// Vortex ERP - Modular Engine Types Part 133
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { BeneficiaryBranchDto, BeneficiaryCommercialTermDto, BeneficiaryContactDto, BeneficiaryDisbursementAccountDto, BeneficiaryDistributorRelationDto, BeneficiaryDocumentAttachmentDto, BeneficiaryExpenseConceptMappingDto, BeneficiaryTaxAndFiscalProfileDto, BeneficiaryUserAccountPermissionDto } from './engineTypesPart132';

export interface BeneficiaryMasterDto {
  id: number;
  beneficiaryCode: string;
  legalName: string;
  commercialName: string;
  taxId: string;
  curp?: string | null;
  foreignTaxId?: string | null;
  personType: string;
  nationality: string;
  isVendor: boolean;
  isCustomer: boolean;
  isCreditor: boolean;
  isCarrierPartner: boolean;
  status: string;
  statusReason?: string | null;
  companyId: number;
  fiscalProfile?: BeneficiaryTaxAndFiscalProfileDto | null;
  commercialTerm?: BeneficiaryCommercialTermDto | null;
  branches: BeneficiaryBranchDto[];
  bankAccounts: BeneficiaryDisbursementAccountDto[];
  contacts: BeneficiaryContactDto[];
  documents: BeneficiaryDocumentAttachmentDto[];
  distributors: BeneficiaryDistributorRelationDto[];
  expenseConcepts: BeneficiaryExpenseConceptMappingDto[];
  userPermissions: BeneficiaryUserAccountPermissionDto[];
}

export interface PagedBeneficiariesDto {
  items: BeneficiaryMasterDto[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface CreateBeneficiaryMasterRequest {
  beneficiaryCode?: string;
  legalName: string;
  commercialName?: string;
  taxId: string;
  curp?: string;
  foreignTaxId?: string;
  personType?: string;
  nationality?: string;
  isVendor?: boolean;
  isCustomer?: boolean;
  isCreditor?: boolean;
  isCarrierPartner?: boolean;
  companyId: number;
  fiscalRegimeSat?: string;
  cfdiUsageDefault?: string;
  postalCode?: string;
  state?: string;
  municipality?: string;
  neighborhood?: string;
  street?: string;
  externalNumber?: string;
  internalNumber?: string;
  creditDays?: number;
  creditLimitAmount?: number;
  supplierCategory?: string;
  initialBankName?: string;
  initialBankCodeSat?: string;
  initialClabeNumber?: string;
}

export interface CreateBeneficiaryBankAccountRequest {
  beneficiaryId: number;
  branchId?: number | null;
  bankName: string;
  bankCodeSat: string;
  clabeNumber: string;
  accountNumber?: string | null;
  cardNumber?: string | null;
  currency?: string;
  isDefault?: boolean;
  accountHolderName: string;
  authorizedByUserId?: number;
  companyId: number;
}

export interface VerifyBeneficiaryBankAccountRequest {
  accountId: number;
  decision: string;
  rejectionReason?: string;
  authorizedByUserId: number;
  companyId: number;
}

export interface CreateBeneficiaryContactRequest {
  beneficiaryId: number;
  fullName: string;
  jobTitle: string;
  email: string;
  phone: string;
  mobilePhone?: string;
  department?: string;
  isLegalRepresentative?: boolean;
  receivesPaymentNotifications?: boolean;
  companyId: number;
}

export interface CreateBeneficiaryDocumentRequest {
  beneficiaryId: number;
  documentType: string;
  documentFolio: string;
  fileName: string;
  filePath: string;
  validUntilUtc?: string;
  remarks?: string;
  companyId: number;
}

export interface VendorPayableInvoiceDto {
  id: number;
  companyId: number;
  beneficiaryId: number;
  vendorRfc: string;
  vendorName: string;
  invoiceSeries: string;
  invoiceFolio: string;
  uuidFiscal?: string;
  issueDate: string;
  dueDate: string;
  receptionDate: string;
  approvalDate?: string;
  paymentDate?: string;
  currency: string;
  exchangeRate: number;
  subtotal: number;
  taxIva: number;
  taxRetIva: number;
  taxRetIsr: number;
  totalAmount: number;
  currentBalance: number;
  paidAmount: number;
  status: string;
  expenseConceptId?: number;
  expenseConceptName?: string;
  hasXml: boolean;
  hasPdf: boolean;
  xmlStoragePath?: string;
  pdfStoragePath?: string;
  isWithoutXml: boolean;
  isConsignment: boolean;
  isLeasing: boolean;
  isExternalMaintenance: boolean;
  paymentMethodSat?: string;
  paymentFormSat?: string;
  notes?: string;
  approvalNotes?: string;
  authorizedBy?: string;
  linkedTripsCount: number;
  matchedOrdersCount: number;
}

export interface VendorPayableTripAssociationDto {
  id: number;
  companyId: number;
  vendorPayableInvoiceId: number;
  tripId: number;
  tripFolio: string;
  operatorName?: string;
  tractorUnitCode?: string;
  allocatedAmount: number;
  currency: string;
  associationType: string;
  status: string;
  validatedBy?: string;
  validatedAtUtc?: string;
  validationNotes?: string;
}

export interface VendorPayablePurchaseOrderMatchDto {
  id: number;
  companyId: number;
  vendorPayableInvoiceId: number;
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  warehouseReceptionId?: number;
  warehouseReceptionFolio?: string;
  matchedAmount: number;
  varianceAmount: number;
  tolerancePercentage: number;
  matchStatus: string;
  discrepancyReason?: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
}

export interface VendorPayablePaymentApplicationDto {
  id: number;
  companyId: number;
  vendorPayableInvoiceId: number;
  disbursementAccountId?: number;
  paymentReference: string;
  paymentDate: string;
  appliedAmount: number;
  exchangeRate: number;
  appliedAmountMxn: number;
  paymentType: string;
  bankLayoutId?: number;
  treasuryTransactionFolio?: string;
  paymentComplementUuid?: string;
  status: string;
  appliedBy?: string;
  notes?: string;
}

export interface VendorPayableCustomerNettingDto {
  id: number;
  companyId: number;
  vendorPayableInvoiceId: number;
  customerReceivableInvoiceId: number;
  customerFolio: string;
  customerRfc: string;
  customerName: string;
  nettingFolio: string;
  nettingDate: string;
  nettingAmount: number;
  currency: string;
  exchangeRate: number;
  accountingPolicyNumber?: string;
  status: string;
  requestedBy?: string;
  approvedBy?: string;
  cancellationReason?: string;
  notes?: string;
}
