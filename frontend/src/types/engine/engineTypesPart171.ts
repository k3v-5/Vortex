// Vortex ERP - Modular Engine Types Part 171
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CorporateFileRepositoryItemDto {
  id: number;
  companyId: number;
  fileCode: string;
  fileName: string;
  originalFileName: string;
  contentType: string;
  fileSizeBytes: number;
  storagePathUri: string;
  sha256Checksum: string;
  destinationEntity: string;
  destinationEntityId: number;
  category: string;
  isCompanyLogo: boolean;
  status: string;
  createdAtUtc: string;
}

export interface RegisterFileRepositoryItemRequest {
  companyId: number;
  fileCode: string;
  fileName: string;
  originalFileName?: string;
  contentType: string;
  fileSizeBytes: number;
  storagePathUri: string;
  sha256Checksum?: string;
  destinationEntity?: string;
  destinationEntityId: number;
  category: string;
  isCompanyLogo: boolean;
}

export interface FileRepositoryFilterRequest {
  companyId: number;
  searchText?: string;
  category?: string;
  destinationEntity?: string;
  destinationEntityId?: number;
}

export interface CompanyShareholderRecordDto {
  id: number;
  companyId: number;
  shareholderName: string;
  taxIdRfc: string;
  postalCode: string;
  nationality: string;
  participationPercentage: number;
  sharesCount: number;
  capitalContribution: number;
  isLegalRepresentative: boolean;
  status: string;
  createdAtUtc: string;
}

export interface CreateShareholderRecordRequest {
  companyId: number;
  shareholderName: string;
  taxIdRfc: string;
  postalCode?: string;
  nationality?: string;
  participationPercentage: number;
  sharesCount: number;
  capitalContribution: number;
  isLegalRepresentative: boolean;
}

export interface UpdateShareholderRecordRequest {
  id: number;
  shareholderName: string;
  taxIdRfc: string;
  postalCode?: string;
  nationality?: string;
  participationPercentage: number;
  sharesCount: number;
  capitalContribution: number;
  isLegalRepresentative: boolean;
  status: string;
  companyId: number;
}

export interface CorporateBranchBaseLocationDto {
  id: number;
  companyId: number;
  baseCode: string;
  baseName: string;
  operationalZone: string;
  streetAddress: string;
  city: string;
  state: string;
  country: string;
  postalCode: string;
  contactPhone: string;
  coordinatorName: string;
  displayOrder: number;
  status: string;
  createdAtUtc: string;
}

export interface CreateCorporateBranchBaseLocationRequest {
  companyId: number;
  baseCode: string;
  baseName: string;
  operationalZone: string;
  streetAddress?: string;
  city?: string;
  state?: string;
  country?: string;
  postalCode?: string;
  contactPhone?: string;
  coordinatorName?: string;
  displayOrder: number;
}

export interface UpdateCorporateBranchBaseLocationRequest {
  id: number;
  baseCode: string;
  baseName: string;
  operationalZone: string;
  streetAddress?: string;
  city?: string;
  state?: string;
  country?: string;
  postalCode?: string;
  contactPhone?: string;
  coordinatorName?: string;
  displayOrder: number;
  status: string;
  companyId: number;
}

export interface CorporateGroupCompanyDto {
  id: number;
  companyType: string;
  companyName: string;
  sharesData: boolean;
  description: string;
}

export interface StatusColorDefinitionDto {
  id: number;
  statusName: string;
  colorHex: string;
  category: string;
}

export interface CrossBorderForeignTradeKpiDto {
  totalPedimentosValidated: number;
  totalPedimentosValueUsd: number;
  activeTariffFractionsCount: number;
  stampedInvoicesCount: number;
  totalReceivablesBalanceUsd: number;
  pendingInterchangesCount: number;
  currentUsdExchangeRate: number;
  activeCustomsAgenciesCount: number;
}

export interface ForeignTradeCustomsDeclarationDto {
  id: number;
  companyId: number;
  declarationNumber: string;
  customsOfficeCode: string;
  customsBrokerPatent: string;
  operationType: string;
  customsRegimeCode: string;
  validationDateUtc: string;
  paymentDateUtc?: string;
  exchangeRate: number;
  totalCustomsValueMxn: number;
  totalUsdValue: number;
  totalDutiableValueMxn: number;
  totalVatMxn: number;
  status: string;
  rectificationDeclarationNumber: string;
  remarks: string;
  createdAtUtc: string;
}

export interface CreateCustomsDeclarationRequest {
  companyId: number;
  declarationNumber: string;
  customsOfficeCode: string;
  customsBrokerPatent: string;
  operationType: string;
  customsRegimeCode: string;
  exchangeRate: number;
  totalCustomsValueMxn: number;
  totalUsdValue: number;
  totalDutiableValueMxn: number;
  totalVatMxn: number;
  remarks?: string;
}

export interface UpdateCustomsDeclarationStatusRequest {
  id: number;
  companyId: number;
  newStatus: string;
  paymentDateUtc?: string;
  rectificationNumber?: string;
  remarks?: string;
}

export interface CrossBorderTariffClassificationItemDto {
  id: number;
  companyId: number;
  tariffFractionCode: string;
  nicoCode: string;
  satProductServiceCode: string;
  satUnitCode: string;
  commercialDescription: string;
  importDutyPercent: number;
  exportDutyPercent: number;
  isRegulated: boolean;
  effectiveFromDate: string;
  effectiveToDate?: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateTariffClassificationRequest {
  companyId: number;
  tariffFractionCode: string;
  nicoCode: string;
  satProductServiceCode: string;
  satUnitCode: string;
  commercialDescription: string;
  importDutyPercent: number;
  exportDutyPercent: number;
  isRegulated: boolean;
}
