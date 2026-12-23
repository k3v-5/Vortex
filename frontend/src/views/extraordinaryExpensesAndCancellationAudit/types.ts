import type {
  ExtraordinaryExpenseAuditKpis,
  CreateExtraordinaryExpenseReceiptRequest,
  CreateExtraordinaryExpenseReceiptDetailRequest,
  CreateOperationCancellationReasonRequest,
  CreateAutomaticReplenishmentMovementRequest,
  DisapproveReplenishmentRequest,
  CreateTripSettlementCommentRequest,
} from '../../types/modular-engine';

export type {
  ExtraordinaryExpenseAuditKpis,
  CreateExtraordinaryExpenseReceiptRequest,
  CreateExtraordinaryExpenseReceiptDetailRequest,
  CreateOperationCancellationReasonRequest,
  CreateAutomaticReplenishmentMovementRequest,
  DisapproveReplenishmentRequest,
  CreateTripSettlementCommentRequest,
};

export interface ExtraordinaryExpensesAndCancellationAuditViewProps {
  companyId?: number;
}

export interface ActionFeedback {
  message: string;
  type: 'success' | 'error';
}
