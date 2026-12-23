// Vortex ERP - Modular Engine Types Part 42
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { PettyCashTransactionItemDto } from './engineTypesPart041';

export interface PettyCashTransactionResponseDto {
  id: number;
  companyId: number;
  pettyCashFundId: number;
  fundCode: string;
  fundName: string;
  transactionFolio: string;
  transactionDateUtc: string;
  transactionType: 'VALE_PROVISIONAL' | 'GASTO_COMPROBADO' | 'REPOSICION_FONDO' | 'DEVOLUCION_EFECTIVO' | 'AJUSTE_ARQUEO' | string;
  expenseCategoryId?: number;
  expenseCategoryName?: string;
  beneficiaryEmployeeId?: number;
  beneficiaryName: string;
  supplierRfc?: string;
  supplierName?: string;
  conceptDescription: string;
  subtotal: number;
  taxAmount: number;
  retainedTaxAmount: number;
  totalAmount: number;
  status: 'PENDIENTE_COMPROBAR' | 'COMPROBADO' | 'AUTORIZADO' | 'EN_REPOSICION' | 'RECHAZADO' | 'CANCELADO' | string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  proofTicketFolio?: string;
  cfdiUuid?: string;
  replenishmentId?: number;
  requiresWorkOrder: boolean;
  workOrderId?: number;
  unitEconomicNumber?: string;
  notes?: string;
  items: PettyCashTransactionItemDto[];
}

export interface RegisterPettyCashTransactionDto {
  companyId: number;
  pettyCashFundId: number;
  transactionType: string;
  expenseCategoryId?: number;
  beneficiaryEmployeeId?: number;
  beneficiaryName: string;
  supplierRfc?: string;
  supplierName?: string;
  conceptDescription: string;
  subtotal: number;
  taxAmount: number;
  retainedTaxAmount: number;
  totalAmount: number;
  proofTicketFolio?: string;
  cfdiUuid?: string;
  requiresWorkOrder: boolean;
  workOrderId?: number;
  unitEconomicNumber?: string;
  notes?: string;
  items?: PettyCashTransactionItemDto[];
}

export interface AuthorizePettyCashTransactionDto {
  transactionId: number;
  authorizedBy: string;
  action: 'AUTORIZAR' | 'RECHAZAR';
  notes?: string;
}

export interface PettyCashReplenishmentResponseDto {
  id: number;
  companyId: number;
  pettyCashFundId: number;
  fundCode: string;
  fundName: string;
  replenishmentFolio: string;
  requestDateUtc: string;
  requestedBy: string;
  totalExpensesCount: number;
  totalReplenishmentAmount: number;
  status: 'SOLICITADA' | 'AUDITADA' | 'AUTORIZADA_TESORERIA' | 'DISPERSADA_BANCO' | 'RECHAZADA' | string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  disbursementDateUtc?: string;
  bankDisbursementReference?: string;
  bankLayoutToken?: string;
  accountingVoucherNumber?: string;
  notes?: string;
}

export interface RequestPettyCashReplenishmentDto {
  companyId: number;
  pettyCashFundId: number;
  requestedBy: string;
  transactionIdsToInclude: number[];
  notes?: string;
}

export interface DisbursePettyCashReplenishmentDto {
  replenishmentId: number;
  authorizedBy: string;
  bankDisbursementReference: string;
  accountingVoucherNumber?: string;
  notes?: string;
}

export interface PettyCashExpenseCategoryResponseDto {
  id: number;
  companyId: number;
  categoryCode: string;
  categoryName: string;
  generalLedgerAccount: string;
  requiresCfdiProof: boolean;
  requiresManagerAuthorization: boolean;
  maximumAmountAllowed: number;
  isActive: boolean;
}

export interface CreatePettyCashExpenseCategoryDto {
  companyId: number;
  categoryCode: string;
  categoryName: string;
  generalLedgerAccount: string;
  requiresCfdiProof: boolean;
  requiresManagerAuthorization: boolean;
  maximumAmountAllowed: number;
}

export interface PettyCashAuditCountResponseDto {
  id: number;
  companyId: number;
  pettyCashFundId: number;
  fundCode: string;
  fundName: string;
  auditFolio: string;
  auditDateUtc: string;
  auditorName: string;
  cashCountedAmount: number;
  pendingVouchersAmount: number;
  pendingInvoicesAmount: number;
  totalPhysicalBalance: number;
  bookBalance: number;
  differenceAmount: number;
  auditResult: 'CUADRADA' | 'SOBRANTE' | 'FALTANTE' | string;
  custodianSignatureToken?: string;
  auditorSignatureToken?: string;
  notes?: string;
}

export interface ExecutePettyCashAuditCountDto {
  companyId: number;
  pettyCashFundId: number;
  auditorName: string;
  cashCountedAmount: number;
  pendingVouchersAmount: number;
  pendingInvoicesAmount: number;
  custodianSignatureToken?: string;
  auditorSignatureToken?: string;
  notes?: string;
}

export interface PettyCashDashboardSummaryDto {
  totalActiveFunds: number;
  totalAssignedLimitFunds: number;
  totalCurrentPhysicalCash: number;
  totalPendingReplenishments: number;
  pendingVouchersCount: number;
  pendingVouchersAmount: number;
  totalMonthlyExpensesCount: number;
  totalMonthlyExpensesAmount: number;
  totalAuditsExecutedThisMonth: number;
  fundHealthIndexPercentage: number;
}

export interface PettyCashTransactionFilterDto {
  companyId?: number;
  pettyCashFundId?: number;
  status?: string;
  transactionType?: string;
  searchTerm?: string;
  startDate?: string;
  endDate?: string;
  page?: number;
  pageSize?: number;
}

export interface VerifyExpenseProofDto {
  transactionId: number;
  companyId: number;
  verifiedBy: string;
  cfdiUuid: string;
  supplierRfc: string;
  supplierName: string;
  subtotal: number;
  vatAmount: number;
  retainedVatAmount: number;
  retainedIsrAmount: number;
  totalAmount: number;
  returnedCashAmount: number;
  additionalCashGivenAmount: number;
  notes?: string;
  items?: PettyCashTransactionItemDto[];
}

export interface ReviewComprobacionDto {
  transactionId: number;
  companyId: number;
  reviewer: string;
  decision: 'ACEPTAR' | 'RECHAZAR';
  rejectionReason?: string;
  notes?: string;
}

export interface GeneratePettyCashBankLayoutDto {
  replenishmentId: number;
  companyId: number;
  bankCode: 'BANORTE' | 'BBVA' | 'SANTANDER';
  generatedBy: string;
  notes?: string;
}

export interface PettyCashBankLayoutResultDto {
  replenishmentId: number;
  layoutToken: string;
  bankCode: string;
  layoutContent: string;
  recordCount: number;
  totalDisbursed: number;
  generatedAtUtc: string;
}

export interface PettyCashAccountStatementDto {
  fundId: number;
  fundCode: string;
  fundName: string;
  custodianName: string;
  assignedLimit: number;
  currentBalance: number;
  pendingVouchersTotal: number;
  inReplenishmentTotal: number;
  availableToSpend: number;
  recentMovements: PettyCashTransactionResponseDto[];
}
