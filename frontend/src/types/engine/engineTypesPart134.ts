// Vortex ERP - Modular Engine Types Part 134
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface VendorPayableExpenseConceptDto {
  id: number;
  companyId: number;
  conceptCode: string;
  conceptName: string;
  description?: string;
  accountingAccountCode?: string;
  isDeductible: boolean;
  requiresXmlValidation: boolean;
  requiresTripAssociation: boolean;
  isActive: boolean;
}

export interface VendorPayableSplitRecordDto {
  id: number;
  companyId: number;
  vendorPayableInvoiceId: number;
  splitSequence: number;
  splitAmount: number;
  splitDueDate: string;
  costCenterCode?: string;
  businessUnitCode?: string;
  status: string;
  notes?: string;
}

export interface AccountsPayableAgingSummaryDto {
  totalOutstandingBalance: number;
  currentNotDueAmount: number;
  overdue1To30Days: number;
  overdue31To60Days: number;
  overdue61To90Days: number;
  overdueMoreThan90Days: number;
  totalActiveInvoicesCount: number;
  pendingValidationInvoicesCount: number;
  authorizedInvoicesCount: number;
}

export interface CreateVendorPayableInvoiceRequest {
  beneficiaryId: number;
  vendorRfc: string;
  vendorName: string;
  invoiceSeries: string;
  invoiceFolio: string;
  uuidFiscal?: string;
  issueDate: string;
  dueDate: string;
  currency: string;
  exchangeRate: number;
  subtotal: number;
  taxIva: number;
  taxRetIva: number;
  taxRetIsr: number;
  totalAmount: number;
  expenseConceptId?: number;
  expenseConceptName?: string;
  hasXml: boolean;
  hasPdf: boolean;
  isWithoutXml: boolean;
  isConsignment: boolean;
  isLeasing: boolean;
  isExternalMaintenance: boolean;
  paymentMethodSat?: string;
  paymentFormSat?: string;
  notes?: string;
}

export interface ValidateVendorInvoiceRequest {
  invoiceId: number;
  isApproved: boolean;
  approvalNotes?: string;
}

export interface LinkTripToInvoiceRequest {
  invoiceId: number;
  tripId: number;
  tripFolio: string;
  operatorName?: string;
  tractorUnitCode?: string;
  allocatedAmount: number;
  currency: string;
  associationType: string;
}

export interface MatchPurchaseOrderRequest {
  invoiceId: number;
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  warehouseReceptionId?: number;
  warehouseReceptionFolio?: string;
  matchedAmount: number;
}

export interface ApplyPaymentToInvoiceRequest {
  invoiceId: number;
  disbursementAccountId?: number;
  paymentReference: string;
  paymentDate: string;
  appliedAmount: number;
  exchangeRate: number;
  paymentType: string;
  treasuryTransactionFolio?: string;
  notes?: string;
}

export interface CreateCustomerNettingRequest {
  vendorPayableInvoiceId: number;
  customerReceivableInvoiceId: number;
  customerFolio: string;
  customerRfc: string;
  customerName: string;
  nettingAmount: number;
  currency: string;
  exchangeRate: number;
  notes?: string;
}

export interface SplitInvoiceRequest {
  invoiceId: number;
  splits: {
    splitAmount: number;
    splitDueDate: string;
    costCenterCode?: string;
    businessUnitCode?: string;
    notes?: string;
  }[];
}

export interface ShippingOrderPricingItemData {
  id: number;
  companyId: number;
  shippingOrderId: number;
  orderFolio: string;
  chargeConceptId: number;
  chargeConceptCode: string;
  chargeConceptDescription: string;
  subtotal: number;
  taxIva: number;
  taxIvaPercentage: number;
  taxRetIva: number;
  taxRetIvaPercentage: number;
  totalAmount: number;
  currency: string;
  exchangeRate: number;
  pricingStatus: string;
  modificationReason: string;
  isSpecialB1Tariff: boolean;
  createdAtUtc: string;
}

export interface ShippingOrderPricingHistoryData {
  id: number;
  companyId: number;
  shippingOrderId: number;
  pricingItemId: number;
  previousSubtotal: number;
  newSubtotal: number;
  previousTotal: number;
  newTotal: number;
  deltaAmount: number;
  changeReason: string;
  authorizedBy: string;
  authorizationDateUtc: string;
  authorizationStatus: string;
}

export interface ShippingOrderSpecializedProductData {
  id: number;
  companyId: number;
  shippingOrderId: number;
  productName: string;
  satProductCode: string;
  tariffFraction: string;
  quantity: number;
  unitOfMeasure: string;
  grossWeightKg: number;
  netWeightKg: number;
  packagingType: string;
  isHazardousMaterial: boolean;
  hazardousMaterialCode: string;
  cargoSector: string;
  cofeprisDetail?: CofeprisSanitarySectorDetailData;
  internationalDetail?: InternationalBondedCargoDetailData;
  tankerDetail?: SpecializedTankerCargoDetailData;
}

export interface CofeprisSanitarySectorDetailData {
  id: number;
  companyId: number;
  shippingOrderId: number;
  productId: number;
  sanitaryRegistrationNumber: string;
  batchNumber: string;
  expirationDate: string;
  requiredTemperatureMinC: number;
  requiredTemperatureMaxC: number;
  pharmaceuticalForm: string;
  issuingLaboratory: string;
  requiresArmedEscort: boolean;
}

export interface InternationalBondedCargoDetailData {
  id: number;
  companyId: number;
  shippingOrderId: number;
  productId: number;
  customsDeclarationNumber: string;
  customsOfficeCode: string;
  customsBrokerPatent: string;
  customsRegimeCode: string;
  countryOfOrigin: string;
  declaredCustomsValueUsd: number;
  usCustomsManifestUuid: string;
}

export interface SpecializedTankerCargoDetailData {
  id: number;
  companyId: number;
  shippingOrderId: number;
  productId: number;
  tankerType: string;
  compartmentCount: number;
  vaporPressurePsi: number;
  washCertificateFolio: string;
  washCertificateDateUtc: string;
  washingStationName: string;
  domeSecuritySeal1: string;
  dischargeValveSecuritySeal: string;
  isFoodGradeCertified: boolean;
}
