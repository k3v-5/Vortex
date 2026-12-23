// Vortex ERP - Modular Engine Types Part 74
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { DisbursementMethod, ExpenseDocumentType, TravelExpenseCategory, TravelExpenseStatus, VerificationStatus } from './engineCoreTypes';
import type { TravelExpenseDisbursementDto, VoucherTaxDetailDto } from './engineTypesPart073';

export interface TravelExpenseExpenseVoucherDto {
  id: number;
  companyId: number;
  travelExpenseAdvanceId: number;
  expenseConceptCode: string;
  expenseConceptName: string;
  category: TravelExpenseCategory;
  documentType: ExpenseDocumentType;
  documentFolio: string;
  vendorRfc: string;
  vendorName: string;
  expenseDateUtc: string;
  subtotalAmount: number;
  taxAmount: number;
  totalAmount: number;
  isDeductible: boolean;
  nonDeductibleReason: string;
  fiscalUuid: string;
  xmlVerificationStatus: string;
  operationalVerificationStatus: VerificationStatus;
  operationalVerifiedBy: string;
  operationalVerifiedAtUtc?: string;
  accountingVerificationStatus: VerificationStatus;
  accountingVerifiedBy: string;
  accountingVerifiedAtUtc?: string;
  notes: string;
  taxes: VoucherTaxDetailDto[];
}

export interface TravelExpenseAdvanceDto {
  id: number;
  companyId: number;
  folio: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  vehicleUnitCode: string;
  trailerNumber: string;
  tripAssignmentFolio: string;
  originCity: string;
  destinationCity: string;
  estimatedTripDays: number;
  requestedAmount: number;
  authorizedAmount: number;
  disbursedAmount: number;
  totalVoucherExpenses: number;
  totalDeductibleAmount: number;
  totalNonDeductibleAmount: number;
  balanceDifference: number;
  status: TravelExpenseStatus;
  departureDateUtc: string;
  estimatedReturnDateUtc: string;
  actualReturnDateUtc?: string;
  purpose: string;
  requiresDualAuthorization: boolean;
  firstAuthorizer: string;
  secondAuthorizer: string;
  authorizationTimestampUtc?: string;
  digitalSignatureSha256: string;
  notes: string;
  createdAtUtc: string;
  disbursements: TravelExpenseDisbursementDto[];
  expenseVouchers: TravelExpenseExpenseVoucherDto[];
}

export interface CreateTravelExpenseAdvanceRequest {
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  vehicleUnitCode: string;
  trailerNumber: string;
  tripAssignmentFolio: string;
  originCity: string;
  destinationCity: string;
  estimatedTripDays: number;
  requestedAmount: number;
  departureDateUtc: string;
  estimatedReturnDateUtc: string;
  purpose: string;
  notes?: string;
}

export interface AuthorizeTravelExpenseAdvanceRequest {
  authorizedAmount: number;
  firstAuthorizer: string;
  secondAuthorizer?: string;
  notes?: string;
}

export interface CreateTravelExpenseDisbursementRequest {
  paymentMethod: DisbursementMethod;
  bankKey: string;
  bankAccountNumber: string;
  disbursedAmount: number;
  transactionReference: string;
  disbursedBy: string;
  notes?: string;
}

export interface RegisterTravelExpenseVoucherRequest {
  expenseConceptCode: string;
  expenseConceptName: string;
  category: TravelExpenseCategory;
  documentType: ExpenseDocumentType;
  documentFolio: string;
  vendorRfc: string;
  vendorName: string;
  expenseDateUtc: string;
  subtotalAmount: number;
  taxAmount: number;
  totalAmount: number;
  isDeductible: boolean;
  nonDeductibleReason?: string;
  fiscalUuid?: string;
  notes?: string;
  taxes?: VoucherTaxDetailDto[];
}

export interface VerifyVoucherOperationalRequest {
  approved: boolean;
  verifiedBy: string;
  rejectionReason?: string;
}

export interface VerifyVoucherAccountingRequest {
  approved: boolean;
  verifiedBy: string;
  isDeductibleSat: boolean;
  nonDeductibleReason?: string;
}

export interface LiquidateTravelExpenseAdvanceRequest {
  actualReturnDateUtc: string;
  liquidatedBy: string;
  notes?: string;
}

export interface TravelExpenseConceptPolicyDto {
  id: number;
  companyId: number;
  conceptCode: string;
  conceptName: string;
  category: TravelExpenseCategory;
  dailyCapAmount: number;
  requiresFiscalInvoice: boolean;
  accountingAccountCode: string;
  isActive: boolean;
}

export interface TravelExpenseDashboardSummaryDto {
  totalAdvancesRequested: number;
  totalAdvancesAuthorized: number;
  totalAdvancesDisbursed: number;
  totalAdvancesInReconciliation: number;
  totalAdvancesLiquidated: number;
  totalAmountDisbursed: number;
  totalAmountVouchersSubmitted: number;
  totalAmountDeductible: number;
  totalAmountNonDeductible: number;
  totalOutstandingBalance: number;
  activePolicyName: string;
  dailyPerDiemCap: number;
  maxNonDeductiblePercentage: number;
}

export type TripSettlementStatus =
  | 'Borrador'
  | 'EnRevision'
  | 'PendienteAutorizacion'
  | 'Autorizada'
  | 'Dispersada'
  | 'Cancelada';

export type PartnerSettlementStatus =
  | 'Borrador'
  | 'EnAuditoria'
  | 'Autorizada'
  | 'PagadaCxP'
  | 'Cancelada';

export type SettlementExpenseCategory =
  | 'ExcesoCombustible'
  | 'FaltanteMercancia'
  | 'DanoUnidadOEquipo'
  | 'AnticipoViaticosAmortizacion'
  | 'PrestamoPersonalDescuento'
  | 'GastoRutaNoComprobado'
  | 'ManiobraNoAutorizada'
  | 'CuotaSindical';

export type PerformanceBonusType =
  | 'RendimientoDiesel'
  | 'PuntualidadEntrega'
  | 'CeroSiniestrosSeguridad'
  | 'DisponibilidadRuta'
  | 'BonoCuidadoTracto';

export interface TripSettlementExpenseDetailDto {
  id: number;
  category: SettlementExpenseCategory;
  description: string;
  amount: number;
  referenceDocument: string;
  isDeductibleFromPayroll: boolean;
  justification: string;
}

export interface TripSettlementBonusItemDto {
  id: number;
  bonusType: PerformanceBonusType;
  description: string;
  calculatedKpiValue: number;
  targetKpiValue: number;
  bonusAmount: number;
  isApproved: boolean;
}

export interface TripSettlementAuditModificationDto {
  id: number;
  tripSettlementMasterId: number;
  reasonForChange: string;
  previousNetPayable: number;
  newNetPayable: number;
  requestedByUsername: string;
  approvedByDirectorName: string;
  approvedAtUtc: string;
  isApproved: boolean;
}
