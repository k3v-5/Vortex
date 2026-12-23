// Vortex ERP - Modular Engine Types Part 132
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TreasuryBankLayoutBeneficiaryItemDto {
  id: number;
  layoutId: number;
  beneficiaryName: string;
  beneficiaryTaxId: string;
  clabeAccount: string;
  bankCode: string;
  dispersedAmount: number;
  conceptReference: string;
  paymentFolio: string;
  itemStatus: string;
}

export interface TreasurySettlementBankLayoutDto {
  id: number;
  layoutFolio: string;
  bankEntity: string;
  settlementType: string;
  generatedDateUtc: string;
  totalBeneficiariesCount: number;
  totalDispersedAmount: number;
  currency: string;
  fileHashMd5: string;
  downloadToken: string;
  layoutStatus: string;
  companyId: number;
  items: TreasuryBankLayoutBeneficiaryItemDto[];
}

export interface CreatePartnerTripSettlementRequest {
  partnerId: number;
  partnerName: string;
  partnerTaxId: string;
  settlementType: string;
  bankAccountClabe: string;
  remarks?: string;
  companyId: number;
  trips: {
    tripId: number;
    assignmentOrderFolio: string;
    waybillFolio: string;
    tripDate: string;
    economicNumber: string;
    operatorName: string;
    routeOrigin: string;
    routeDestination: string;
    freightAmount: number;
    maneuverCharges: number;
    operatorSalaryDeduction: number;
    partnerCommissionRate: number;
  }[];
  deductions: {
    expenseConceptId: number;
    expenseConceptName: string;
    expenseCategory: string;
    voucherFolio: string;
    amount: number;
    isDeductible: boolean;
    taxVoucherUuid?: string | null;
    supplierTaxId?: string | null;
    supplierName?: string | null;
  }[];
}

export interface AuthorizePartnerTripSettlementRequest {
  settlementId: number;
  userId: number;
  userName: string;
  userRole: string;
  decision: string;
  reason?: string;
  companyId: number;
}

export interface CreateCargoLasherReceiptRequest {
  lasherWorkerId: number;
  lasherWorkerName: string;
  lasherWorkerTaxId: string;
  yardLocationId: number;
  yardLocationName: string;
  operationType: string;
  vehiclePlates: string;
  economicNumber: string;
  waybillFolio: string;
  grossPayAmount: number;
  companyId: number;
}

export interface GroupCargoLasherReceiptsRequest {
  periodStartDate: string;
  periodEndDate: string;
  receiptIds: number[];
  companyId: number;
}

export interface GenerateTreasuryLayoutRequest {
  bankEntity: string;
  settlementType: string;
  sourceIds: number[];
  companyId: number;
}

export interface BeneficiaryTaxAndFiscalProfileDto {
  id: number;
  beneficiaryId: number;
  fiscalRegimeSat: string;
  cfdiUsageDefault: string;
  postalCode: string;
  state: string;
  municipality: string;
  neighborhood: string;
  street: string;
  externalNumber: string;
  internalNumber?: string | null;
  taxValidationStatus: string;
  lastSatValidationDateUtc?: string | null;
  constanciaSatUuid?: string | null;
  hasPositiveOpinion32D: boolean;
  opinion32DExpirationUtc?: string | null;
}

export interface BeneficiaryCommercialTermDto {
  id: number;
  beneficiaryId: number;
  creditDays: number;
  creditLimitAmount: number;
  paymentMethodDefault: string;
  currencyDefault: string;
  operationType: string;
  supplierCategory: string;
  discountRatePercent: number;
  requiresPurchaseOrder: boolean;
  accountingAccountVendor?: string | null;
  accountingAccountCustomer?: string | null;
}

export interface BeneficiaryBranchDto {
  id: number;
  beneficiaryId: number;
  branchCode: string;
  branchName: string;
  contactPhone: string;
  contactEmail: string;
  state: string;
  city: string;
  addressLine: string;
  isMainBranch: boolean;
}

export interface BeneficiaryDisbursementAccountDto {
  id: number;
  beneficiaryId: number;
  branchId?: number | null;
  branchName?: string | null;
  bankName: string;
  bankCodeSat: string;
  clabeNumber: string;
  accountNumber?: string | null;
  cardNumber?: string | null;
  currency: string;
  isDefault: boolean;
  accountHolderName: string;
  verificationStatus: string;
  rejectionReason?: string | null;
  authorizedByUserId: number;
  authorizedDateUtc?: string | null;
}

export interface BeneficiaryContactDto {
  id: number;
  beneficiaryId: number;
  fullName: string;
  jobTitle: string;
  email: string;
  phone: string;
  mobilePhone?: string | null;
  department: string;
  isLegalRepresentative: boolean;
  receivesPaymentNotifications: boolean;
}

export interface BeneficiaryDocumentAttachmentDto {
  id: number;
  beneficiaryId: number;
  documentType: string;
  documentFolio: string;
  fileName: string;
  filePath: string;
  fileHashSha256: string;
  validUntilUtc?: string | null;
  verificationStatus: string;
  remarks?: string | null;
}

export interface BeneficiaryDistributorRelationDto {
  id: number;
  beneficiaryId: number;
  distributorCode: string;
  commercialZone: string;
  commissionRatePercent: number;
  exclusiveDealerAgreement: boolean;
  activeSinceUtc: string;
}

export interface BeneficiaryExpenseConceptMappingDto {
  id: number;
  beneficiaryId: number;
  expenseConceptCode: string;
  expenseConceptName: string;
  satWithholdingRatePercent: number;
  accountingAccountCode: string;
  requiresTaxVoucherUuid: boolean;
}

export interface BeneficiaryUserAccountPermissionDto {
  id: number;
  beneficiaryId: number;
  userId: number;
  userName: string;
  canViewClabe: boolean;
  canDispersePayment: boolean;
  canEditBankData: boolean;
  authorizedAtUtc: string;
}
