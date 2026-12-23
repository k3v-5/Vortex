// Vortex ERP - Modular Engine Types Part 6
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { PaymentComplementItem, PaymentComplementStampInfo } from './engineTypesPart005';

export interface PaymentComplementSummary {
  id: number;
  companyId: number;
  folio: string;
  series: string;
  paymentDateUtc: string;
  paymentForm: string;
  currency: string;
  totalAmountPaid: number;
  status: 'BORRADOR' | 'TIMBRADO' | 'CANCELADO';
  clientRfc: string;
  clientBusinessName: string;
  satUuid?: string;
  stampedAtUtc?: string;
  relatedDocumentsCount: number;
  createdAtUtc: string;
}

export interface PaymentComplementDetails extends PaymentComplementSummary {
  bankMovementId?: number;
  clientId: number;
  clientTaxRegime: string;
  clientPostalCode: string;
  stamp?: PaymentComplementStampInfo;
  relatedDocuments: PaymentComplementItem[];
  createdBy: string;
}

export interface CreatePaymentComplementDocItem {
  relatedInvoiceId: number;
  installmentNumber: number;
  previousBalanceAmount: number;
  paidAmount: number;
}

export interface CreatePaymentComplementPayload {
  companyId: number;
  clientId: number;
  clientRfc: string;
  clientBusinessName: string;
  paymentForm?: string;
  currency?: string;
  bankMovementId?: number;
  paymentDateUtc?: string;
  relatedDocuments?: CreatePaymentComplementDocItem[];
}

export interface TreasuryHealthResult {
  isHealthy: boolean;
  unreconciledAmount: number;
  pendingMovementsCount: number;
  status: string;
  message: string;
}

export interface CustomerCreditProfileInfo {
  id: number;
  customerId: number;
  creditLimit: number;
  creditDays: number;
  currentBalance: number;
  availableCredit: number;
  isCreditBlocked: boolean;
  creditBlockReason?: string;
  allowGraceDays: number;
  requiresCollectionReceipt: boolean;
  notes?: string;
}

export interface CustomerTaxProfileInfo {
  id: number;
  customerId: number;
  rfc: string;
  fiscalRegime: string;
  fiscalPostalCode: string;
  defaultCfdiUsage: string;
  streetAddress: string;
  city: string;
  state: string;
  country: string;
}

export interface CustomerSummary {
  id: number;
  companyId: number;
  customerCode: string;
  legalName: string;
  tradeName: string;
  contactEmail: string;
  contactPhone: string;
  customerType: string;
  isActive: boolean;
  creditProfile?: CustomerCreditProfileInfo;
  taxProfile?: CustomerTaxProfileInfo;
}

export interface CreateCustomerPayload {
  companyId: number;
  customerCode: string;
  legalName: string;
  tradeName: string;
  contactEmail: string;
  contactPhone: string;
  customerType: string;
  creditLimit: number;
  creditDays: number;
  rfc: string;
  fiscalRegime: string;
  fiscalPostalCode: string;
  defaultCfdiUsage: string;
  streetAddress: string;
  city: string;
  state: string;
  country?: string;
}

export interface UpdateCreditProfilePayload {
  creditLimit: number;
  creditDays: number;
  allowGraceDays: number;
  requiresCollectionReceipt: boolean;
  notes?: string;
}

export interface ToggleCreditBlockPayload {
  isBlocked: boolean;
  reason: string;
}

export interface CustomerAgingReportItem {
  customerId: number;
  customerCode: string;
  customerName: string;
  rfc: string;
  totalBalance: number;
  currentAmount: number;
  amount1To30: number;
  amount31To60: number;
  amount61To90: number;
  amountOver90: number;
  totalInvoicesCount: number;
  overdueInvoicesCount: number;
  riskLevel: 'BAJO' | 'MEDIO' | 'ALTO' | 'CRITICO' | string;
  policyRecommendation: string;
}

export interface AgingSummaryKpis {
  totalPortfolioBalance: number;
  totalCurrentAmount: number;
  totalOverdueAmount: number;
  total1To30: number;
  total31To60: number;
  total61To90: number;
  totalOver90: number;
  totalCustomersCount: number;
  blockedCustomersCount: number;
  totalOverdueInvoicesCount: number;
}

export interface PendingCustomerInvoice {
  invoiceId: number;
  folio: string;
  serie: string;
  issueDateUtc: string;
  total: number;
  pendingBalance: number;
  daysElapsed: number;
  daysOverdue: number;
  isOverdue: boolean;
  status: string;
}

export interface ApplyCustomerPaymentPayload {
  companyId: number;
  customerId: number;
  invoiceId: number;
  amountToApply: number;
  paymentDateUtc: string;
  paymentMethodSat: string;
  referenceOrTrackingKey: string;
  bankMovementId?: number;
  exchangeRate?: number;
  notes?: string;
}

export interface CustomerPaymentApplicationItem {
  id: number;
  companyId: number;
  customerId: number;
  customerName: string;
  invoiceId: number;
  invoiceFolio: string;
  applicationFolio: string;
  paymentDateUtc: string;
  previousBalance: number;
  amountApplied: number;
  remainingBalance: number;
  installmentNumber: number;
  paymentMethodSat: string;
  referenceOrTrackingKey: string;
  status: string;
  notes?: string;
}

export interface CreditAvailabilityCheckResult {
  isApproved: boolean;
  currentBalance: number;
  creditLimit: number;
  availableCredit: number;
  requestedAmount: number;
  overdueInvoicesCount: number;
  overdueAmount: number;
  decision: string;
  message: string;
  blockingReasons: string[];
}

export interface VehicleEngineTelemetryItem {
  id: number;
  vehiclePositionFixId: number;
  odometerKm: number;
  fuelLevelPercent: number;
  fuelLevelLiters: number;
  engineRpm: number;
  coolantTemperatureCelsius: number;
  batteryVoltage: number;
  engineHours: number;
}
