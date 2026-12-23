// Vortex ERP - Modular Engine Types Part 57
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { TripDispatchStatusEnum } from './engineCoreTypes';
import type { TripDispatchExceptionDto, TripRouteStretchLogDto } from './engineTypesPart058';

export interface ExtraordinaryExpenseDto {
  id: number;
  companyId: number;
  folio: string;
  receiptId?: number | null;
  conceptId: number;
  conceptName: string;
  driverEmployeeId: number;
  driverFullName: string;
  tractorUnitCode?: string | null;
  tripFolio?: string | null;
  amount: number;
  expenseDateUtc: string;
  notes: string;
  expenseType: number;
  status: number;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
  rejectionReason?: string | null;
  receiptGenerated: boolean;
  digitalSignatureSha256?: string | null;
  proofTicketReference?: string | null;
  proofInvoiceUuid?: string | null;
  createdAtUtc: string;
}

export interface CreateExtraordinaryExpenseDto {
  companyId: number;
  conceptId: number;
  conceptName: string;
  driverEmployeeId: number;
  driverFullName: string;
  tractorUnitCode?: string;
  tripFolio?: string;
  amount: number;
  expenseDateUtc: string;
  notes: string;
  expenseType?: number;
  proofTicketReference?: string;
  proofInvoiceUuid?: string;
}

export interface AuthorizeExtraordinaryExpenseDto {
  expenseId: number;
  authorizerUser: string;
  notes?: string;
  approved: boolean;
}

export interface BatchAuthorizeExpensesDto {
  expenseIds: number[];
  authorizerUser: string;
  notes?: string;
}

export interface ManeuverVoucherDto {
  id: number;
  companyId: number;
  folio: string;
  vendorId: number;
  vendorName: string;
  relatedToTrip: boolean;
  tripAssignmentOrderId?: number | null;
  tripFolio: string;
  tractorUnitId?: number | null;
  tractorUnitCode: string;
  driverEmployeeId: number;
  driverFullName: string;
  requestingDriverId?: number | null;
  requestingDriverFullName?: string | null;
  voucherDateUtc: string;
  amount: number;
  status: number;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
  comments: string;
  baseLocationCode: string;
  digitalSignatureSha256?: string | null;
  createdAtUtc: string;
}

export interface CreateManeuverVoucherDto {
  companyId: number;
  vendorId: number;
  vendorName: string;
  relatedToTrip: boolean;
  tripAssignmentOrderId?: number | null;
  tripFolio: string;
  tractorUnitId?: number | null;
  tractorUnitCode: string;
  driverEmployeeId: number;
  driverFullName: string;
  requestingDriverId?: number | null;
  requestingDriverFullName?: string | null;
  voucherDateUtc: string;
  amount: number;
  comments: string;
  baseLocationCode?: string;
}

export interface AuthorizeExtraordinaryManeuverVoucherDto {
  voucherId: number;
  authorizerUser: string;
  approved: boolean;
  comments?: string;
}

export interface ExpenseSettlementReceiptDto {
  id: number;
  companyId: number;
  receiptFolio: string;
  driverEmployeeId: number;
  driverFullName: string;
  settlementDateUtc: string;
  totalExpensesPerception: number;
  totalDeductions: number;
  netSettlementAmount: number;
  status: string;
  generatedByUser: string;
  receiptHashSha256?: string | null;
  comments?: string | null;
  expenseItems: ExtraordinaryExpenseDto[];
  createdAtUtc: string;
}

export interface GenerateExpenseReceiptDto {
  companyId: number;
  driverEmployeeId: number;
  driverFullName: string;
  expenseIds: number[];
  generatedByUser: string;
  comments?: string;
}

export interface ManeuverInvoiceReconciliationDto {
  id: number;
  companyId: number;
  vendorInvoiceId: number;
  invoiceFolio: string;
  invoiceFiscalUuid?: string | null;
  vendorId: number;
  vendorName: string;
  maneuverVoucherId: number;
  maneuverVoucherFolio: string;
  invoiceTotalAmount: number;
  voucherAmount: number;
  reconciledAmount: number;
  varianceAmount: number;
  reconciliationDateUtc: string;
  status: number;
  reconciledByUser: string;
  notes?: string | null;
  reconciliationHashSha256?: string | null;
  createdAtUtc: string;
}

export interface CreateManeuverReconciliationDto {
  companyId: number;
  vendorInvoiceId: number;
  invoiceFolio: string;
  invoiceFiscalUuid?: string;
  vendorId: number;
  vendorName: string;
  maneuverVoucherId: number;
  maneuverVoucherFolio: string;
  invoiceTotalAmount: number;
  voucherAmount: number;
  reconciledAmount: number;
  reconciledByUser: string;
  notes?: string;
}

export interface ExpenseConceptCatalogDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  category: string;
  requiresProofFile: boolean;
  defaultMaxLimit: number;
  isActive: boolean;
  createdAtUtc: string;
}

export interface SaveExpenseConceptCatalogDto {
  companyId: number;
  code: string;
  name: string;
  category: string;
  requiresProofFile: boolean;
  defaultMaxLimit: number;
  isActive: boolean;
}

export interface ExtraordinaryExpensesSummaryDto {
  totalExpensesCount: number;
  totalExpensesAmount: number;
  pendingApprovalCount: number;
  pendingApprovalAmount: number;
  maneuverVouchersCount: number;
  maneuverVouchersTotalAmount: number;
  reconciledInvoicesCount: number;
  reconciledAmount: number;
}

export interface TripDispatchAuthorizationDto {
  id: number;
  companyId: number;
  freightOrderId: number;
  freightOrderFolio: string;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  dispatchFolio: string;
  driverEmployeeId: number;
  driverFullName: string;
  tractorUnitCode: string;
  trailer1Code: string;
  trailer2Code?: string | null;
  routeOrigin: string;
  routeDestination: string;
  scheduledDepartureTimeUtc: string;
  actualDepartureTimeUtc?: string | null;
  status: TripDispatchStatusEnum;
  cartaPorteInvoiced: boolean;
  cartaPorteFiscalUuid?: string | null;
  securitySealNumber1?: string | null;
  securitySealNumber2?: string | null;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
  notes?: string | null;
  digitalSignatureSha256?: string | null;
  stretches?: TripRouteStretchLogDto[];
  exceptions?: TripDispatchExceptionDto[];
  createdAtUtc: string;
}
