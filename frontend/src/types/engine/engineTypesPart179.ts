// Vortex ERP - Modular Engine Types Part 179
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AssemblyPreparationBundleDto {
  id: number;
  companyId: number;
  bundleCode: string;
  name: string;
  componentType: string;
  totalCostMxn: number;
  piecesCount: number;
  status: string;
  preparedByTechnician: string;
  preparedDateUtc: string;
  technicalSpecifications: string;
}

export interface CreateAssemblyPreparationBundleRequest {
  bundleCode: string;
  name: string;
  componentType: string;
  totalCostMxn: number;
  piecesCount: number;
  preparedByTechnician: string;
  technicalSpecifications: string;
}

export interface FiscalAuditKpisDto {
  totalConfrontaBatches: number;
  openDiscrepanciesCount: number;
  pendingCedulasCount: number;
  annualTaxAdjustmentsCount: number;
  configuredLayoutsCount: number;
  auditedXmlsCount: number;
  totalCedulaAmountPayableMxn: number;
  totalIsrBalancesInFavorMxn: number;
}

export interface ImssConfrontaBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  fiscalYear: number;
  fiscalMonth: number;
  batchType: string;
  sourceFileName: string;
  totalRecordsProcessed: number;
  discrepanciesCount: number;
  totalErpSbcSumMxn: number;
  totalImssSbcSumMxn: number;
  totalVarianceMxn: number;
  status: string;
  processedBy: string;
  processedDateUtc: string;
  summaryNotes: string;
}

export interface CreateImssConfrontaBatchRequest {
  fiscalYear: number;
  fiscalMonth: number;
  batchType: string;
  sourceFileName: string;
  totalRecordsProcessed: number;
  discrepanciesCount: number;
  totalErpSbcSumMxn: number;
  totalImssSbcSumMxn: number;
  processedBy: string;
  summaryNotes: string;
}

export interface ImssConfrontaDiscrepancyDto {
  id: number;
  companyId: number;
  batchId: number;
  discrepancyFolio: string;
  employeeNumber: string;
  socialSecurityNumber: string;
  curp: string;
  employeeFullName: string;
  discrepancyType: string;
  erpValue: number;
  imssValue: number;
  varianceAmount: number;
  severity: string;
  status: string;
  resolutionNotes: string;
  resolvedBy?: string | null;
  resolvedAtUtc?: string | null;
}

export interface ResolveDiscrepancyRequest {
  id: number;
  resolutionNotes: string;
  resolvedBy: string;
}

export interface ImssDeterminationCedulaDto {
  id: number;
  companyId: number;
  cedulaFolio: string;
  fiscalYear: number;
  fiscalBimester: number;
  employerRegistrationNumber: string;
  activeWorkersCount: number;
  fixedPatronalQuotaMxn: number;
  excedentObreroQuotaMxn: number;
  cashBenefitsQuotaMxn: number;
  disabilityAndLifeQuotaMxn: number;
  severanceAndOldAgeQuotaMxn: number;
  daycareAndBenefitsQuotaMxn: number;
  occupationalRiskQuotaMxn: number;
  infonavitTotalAmortizationMxn: number;
  totalAmountPayableMxn: number;
  paymentStatus: string;
  paymentDueDateUtc?: string | null;
  actualPaymentDateUtc?: string | null;
  bankPaymentReference: string;
}

export interface CreateImssDeterminationCedulaRequest {
  fiscalYear: number;
  fiscalBimester: number;
  employerRegistrationNumber: string;
  activeWorkersCount: number;
  fixedPatronalQuotaMxn: number;
  excedentObreroQuotaMxn: number;
  cashBenefitsQuotaMxn: number;
  disabilityAndLifeQuotaMxn: number;
  severanceAndOldAgeQuotaMxn: number;
  daycareAndBenefitsQuotaMxn: number;
  occupationalRiskQuotaMxn: number;
  infonavitTotalAmortizationMxn: number;
  paymentDueDateUtc?: string | null;
}

export interface RegisterCedulaPaymentRequest {
  id: number;
  bankPaymentReference: string;
  actualPaymentDateUtc: string;
}

export interface AnnualTaxAdjustmentRecordDto {
  id: number;
  companyId: number;
  adjustmentFolio: string;
  fiscalYear: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  rfc: string;
  totalTaxableEarningsMxn: number;
  totalTaxExemptEarningsMxn: number;
  totalIsrWithheldDuringYearMxn: number;
  calculatedAnnualIsrMxn: number;
  balanceInFavorMxn: number;
  balancePayableMxn: number;
  employeePresentsOwnDeclaration: boolean;
  status: string;
  appliedInPayrollPeriod: string;
}

export interface CreateAnnualTaxAdjustmentRequest {
  fiscalYear: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  rfc: string;
  totalTaxableEarningsMxn: number;
  totalTaxExemptEarningsMxn: number;
  totalIsrWithheldDuringYearMxn: number;
  calculatedAnnualIsrMxn: number;
  employeePresentsOwnDeclaration: boolean;
  appliedInPayrollPeriod: string;
}

export interface GenericLayoutMasterDto {
  id: number;
  companyId: number;
  layoutCode: string;
  name: string;
  category: string;
  targetEntity: string;
  fileFormat: string;
  delimiter: string;
  hasHeaderRow: boolean;
  totalFieldsConfigured: number;
  isActive: boolean;
  description: string;
}

export interface CreateGenericLayoutMasterRequest {
  layoutCode: string;
  name: string;
  category: string;
  targetEntity: string;
  fileFormat: string;
  delimiter: string;
  hasHeaderRow: boolean;
  description: string;
}

export interface GenericLayoutFieldMappingDto {
  id: number;
  companyId: number;
  layoutMasterId: number;
  fieldName: string;
  targetColumnName: string;
  columnIndex: number;
  dataType: string;
  isRequired: boolean;
  defaultValue?: string | null;
  validationRegex?: string | null;
  transformationRule: string;
}

export interface CreateGenericLayoutFieldMappingRequest {
  layoutMasterId: number;
  fieldName: string;
  targetColumnName: string;
  columnIndex: number;
  dataType: string;
  isRequired: boolean;
  defaultValue?: string | null;
  validationRegex?: string | null;
  transformationRule: string;
}

export interface FiscalVoucherConceptDto {
  id: number;
  companyId: number;
  conceptCode: string;
  satClaveProdServ: string;
  satClaveUnidad: string;
  name: string;
  description: string;
  defaultUnitPriceMxn: number;
  defaultVatRate: number;
  defaultRetentionVatRate: number;
  defaultRetentionIsrRate: number;
  appliesToFreight: boolean;
  isActive: boolean;
}
