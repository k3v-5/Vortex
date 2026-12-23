// Vortex ERP - Modular Engine Types Part 4
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateUnitPayload {
  companyId: number;
  economicNumber: string;
  vin: string;
  plate: string;
  brand: string;
  modelYear: number;
  unitType?: string;
  status?: string;
  engineBrand?: string;
  engineModel?: string;
  sctVehicleConfiguration?: string;
  grossVehicleWeightKg?: number;
  civilInsuranceCompany?: string;
  civilPolicyNumber?: string;
  civilPolicyExpiryDate?: string;
  cargoInsuranceCompany?: string;
  cargoPolicyNumber?: string;
  cargoPolicyExpiryDate?: string;
  environmentalInsuranceCompany?: string;
  environmentalPolicyNumber?: string;
  environmentalPolicyExpiryDate?: string;
  sctPermitNumber?: string;
  mechanicalInspectionExpiryDate?: string;
  gpsProvider?: string;
  gpsDeviceId?: string;
  currentOdometerKm?: number;
}

export interface UpdateUnitPayload {
  plate: string;
  brand: string;
  modelYear: number;
  status: string;
  currentOdometerKm: number;
}

export interface UnitTripReadiness {
  unitId: number;
  economicNumber: string;
  isReady: boolean;
  message: string;
  issues: string[];
}

export interface InsuranceAlert {
  unitId: number;
  economicNumber: string;
  plate: string;
  unitType: string;
  insuranceType: 'CIVIL' | 'CARGA' | 'MEDIO_AMBIENTE' | 'INSPECCION_SCT' | string;
  policyOrPermitNumber: string;
  expiryDate?: string;
  daysUntilExpiry: number;
  severity: 'CRITICO_VENCIDO' | 'ALERTA_15_DIAS' | 'PRECAUCION_30_DIAS' | 'VIGENTE' | string;
}

export interface CompanySummary {
  id: number;
  businessName: string;
  tradeName: string;
  rfc: string;
  companyCode: string;
  taxRegime: string;
  hasCsdInstalled: boolean;
  daysUntilCertificateExpiry: number;
  isActive: boolean;
  createdAtUtc: string;
  isDemo?: boolean;
  environmentType?: string;
}

export interface CompanyTaxProfile {
  taxRegime: string;
  fiscalStreet: string;
  exteriorNumber: string;
  interiorNumber?: string;
  colony: string;
  municipality: string;
  state: string;
  postalCode: string;
  country: string;
  imssEmployerRegistration?: string;
  canacarRegistrationNumber?: string;
  sctGeneralPermitNumber?: string;
}

export interface CompanyDigitalCertificate {
  certificateNumber: string;
  certificateExpirationDateUtc?: string;
  hasCsdInstalled: boolean;
  daysUntilCertificateExpiry: number;
  isCertificateValid: boolean;
}

export interface CompanyBillingConfig {
  invoiceSeries: string;
  cartaPorteSeries: string;
  nextInvoiceFolio: number;
  nextCartaPorteFolio: number;
  defaultCurrency: string;
  cfdiVersion: string;
  cartaPorteVersion: string;
  primaryContactEmail: string;
  primaryContactPhone: string;
  tollSystemProvider: string;
}

export interface CompanyDetails {
  id: number;
  businessName: string;
  tradeName: string;
  rfc: string;
  companyCode: string;
  isActive: boolean;
  taxProfile?: CompanyTaxProfile;
  digitalCertificate?: CompanyDigitalCertificate;
  billingConfig?: CompanyBillingConfig;
  createdAtUtc: string;
  createdBy: string;
  isDemo?: boolean;
  environmentType?: string;
}

export interface CreateCompanyPayload {
  businessName: string;
  tradeName: string;
  rfc: string;
  companyCode: string;
  taxRegime?: string;
  fiscalStreet?: string;
  exteriorNumber?: string;
  postalCode?: string;
  municipality?: string;
  state?: string;
  sctGeneralPermitNumber?: string;
  invoiceSeries?: string;
  cartaPorteSeries?: string;
  primaryContactEmail?: string;
  primaryContactPhone?: string;
  certificateExpirationDate?: string;
  isDemo?: boolean;
  environmentType?: string;
}

export interface ValidateCompanyCsdPayload {
  rfc: string;
  cerBase64: string;
  keyBase64: string;
  password: string;
}

export interface ValidateCompanyCsdResult {
  isValid: boolean;
  serialNumber: string;
  subject: string;
  validFromUtc: string;
  validToUtc: string;
  keyPairMatches: boolean;
  rfcMatchedInSubject: boolean;
  message: string;
}

export interface ProvisionCustomRulePayload {
  ruleKey: string;
  ruleValue: string;
  isActive?: boolean;
}

export interface ProvisionCompanyAdminPayload {
  createNewUser: boolean;
  existingUserId?: number;
  username?: string;
  email?: string;
  fullName?: string;
  password?: string;
  roleCode: string;
}

export interface ProvisionCompanyPayload {
  businessName: string;
  tradeName: string;
  rfc: string;
  companyCode: string;
  taxRegime: string;
  fiscalStreet: string;
  exteriorNumber: string;
  interiorNumber?: string;
  colony: string;
  municipality: string;
  state: string;
  postalCode: string;
  sctGeneralPermitNumber?: string;
  primaryContactEmail: string;
  primaryContactPhone: string;
  invoiceSeries: string;
  cartaPorteSeries: string;
  isDemo: boolean;
  environmentType: 'Production' | 'Sandbox' | 'Demo' | string;
  cerBase64?: string;
  keyBase64?: string;
  csdPassword?: string;
  operationalProfile: 'STANDARD' | 'STRICT' | 'CUSTOM' | string;
  customRules?: ProvisionCustomRulePayload[];
  seedOperationalCatalogs: boolean;
  initialAdmin?: ProvisionCompanyAdminPayload;
}

export interface CompanyProvisioningStepSummary {
  stepKey: string;
  title: string;
  completed: boolean;
  detail: string;
}

export interface CompanyProvisioningResult {
  company: CompanyDetails;
  csdInstalled: boolean;
  csdSerialNumber?: string;
  operationalProfile: string;
  rulesCreatedCount: number;
  catalogsSeeded: boolean;
  adminUserId?: number;
  adminUsername?: string;
  smokeTestPassed: boolean;
  steps: CompanyProvisioningStepSummary[];
}

export interface UpdateCompanyPayload {
  businessName: string;
  tradeName: string;
  primaryContactEmail?: string;
  primaryContactPhone?: string;
  isActive: boolean;
}

export interface CompanyCompliance {
  companyId: number;
  businessName: string;
  isCompliant: boolean;
  message: string;
  issues: string[];
}

export interface TripSettlementSummary {
  id: number;
  companyId: number;
  folio: string;
  assignmentOrderFolio: string;
  operatorName: string;
  unitEconomicNumber: string;
  settlementDateUtc: string;
  status: 'BORRADOR' | 'EN_REVISION' | 'AUTORIZADA' | 'PAGADA' | 'CANCELADA' | string;
  totalKmTraveled: number;
  baseFreightAmount: number;
  totalBonusesAmount: number;
  totalExpensesAmount: number;
  totalAdvancesAmount: number;
  fuelDeductionAmount: number;
  netAmountToPay: number;
  createdAtUtc: string;
}

export interface TripSettlementFuelSummaryDto {
  totalLitersLoaded: number;
  totalFuelCost: number;
  expectedLiters: number;
  litersVariance: number;
  actualEfficiencyKmPerLiter: number;
  targetEfficiencyKmPerLiter: number;
  efficiencyVariancePercent: number;
  fuelDeductionAmount: number;
  fuelBonusAmount: number;
  auditStatus: string;
}

export interface TripSettlementExpenseItem {
  id: number;
  expenseType: string;
  amount: number;
  voucherOrTicketNumber?: string;
  electronicTagOrUuid?: string;
  hasElectronicInvoice: boolean;
  isAuthorized: boolean;
  authorizedBy?: string;
  notes?: string;
}

export interface TripSettlementAdvanceItem {
  id: number;
  advanceDateUtc: string;
  amount: number;
  paymentMethod: string;
  referenceNumber: string;
  authorizedBy: string;
  comments?: string;
}

export interface TripSettlementDetails {
  id: number;
  companyId: number;
  folio: string;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  operatorId: number;
  operatorName: string;
  unitId: number;
  unitEconomicNumber: string;
  settlementDateUtc: string;
  status: string;
  initialOdometerKm: number;
  finalOdometerKm: number;
  totalKmTraveled: number;
  routeDescription: string;
  baseFreightAmount: number;
  totalBonusesAmount: number;
  totalExpensesAmount: number;
  totalAdvancesAmount: number;
  fuelDeductionAmount: number;
  otherDeductionsAmount: number;
  netAmountToPay: number;
  bankDepositReference?: string;
  paidAtUtc?: string;
  paidBy?: string;
  comments?: string;
  fuelSummary?: TripSettlementFuelSummaryDto;
  expenses: TripSettlementExpenseItem[];
  advances: TripSettlementAdvanceItem[];
  createdAtUtc: string;
  createdBy: string;
}
