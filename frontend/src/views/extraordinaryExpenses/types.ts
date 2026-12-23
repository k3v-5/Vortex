export type {
  ExtraordinaryExpenseDto,
  CreateExtraordinaryExpenseDto,
  AuthorizeExtraordinaryExpenseDto,
  BatchAuthorizeExpensesDto,
  ManeuverVoucherDto,
  CreateManeuverVoucherDto,
  AuthorizeExtraordinaryManeuverVoucherDto,
  ExpenseSettlementReceiptDto,
  GenerateExpenseReceiptDto,
  ManeuverInvoiceReconciliationDto,
  CreateManeuverReconciliationDto,
  ExpenseConceptCatalogDto,
  ExtraordinaryExpensesSummaryDto,
} from '../../types/modular-engine';

export interface ExtraordinaryExpensesViewProps {
  companyId?: number;
}
