import {
  ErpAccountingKpisDto,
  SapAccountConceptDto,
  AccountingPeriodDto,
  InProcessAccountingVoucherDto,
  CorporateBudgetPlanningDto,
  InterAccountFundTransferDto,
  FinancialBillingCutoffDto,
  LogisticsAgingBalanceItemDto,
  CorporateExpenseCardDto,
} from '../../types/modular-engine';

export interface ErpAccountingState {
  loading: boolean;
  kpis: ErpAccountingKpisDto | null;
  sapConcepts: SapAccountConceptDto[];
  periods: AccountingPeriodDto[];
  vouchers: InProcessAccountingVoucherDto[];
  budgets: CorporateBudgetPlanningDto[];
  transfers: InterAccountFundTransferDto[];
  cutoffs: FinancialBillingCutoffDto[];
  agingBalances: LogisticsAgingBalanceItemDto[];
  expenseCards: CorporateExpenseCardDto[];
}

export interface ErpAccountingModalsState {
  isSapModalOpen: boolean;
  setIsSapModalOpen: (open: boolean) => void;
  isPeriodModalOpen: boolean;
  setIsPeriodModalOpen: (open: boolean) => void;
  isClosePeriodModalOpen: boolean;
  setIsClosePeriodModalOpen: (open: boolean) => void;
  isVoucherModalOpen: boolean;
  setIsVoucherModalOpen: (open: boolean) => void;
  isPostVoucherModalOpen: boolean;
  setIsPostVoucherModalOpen: (open: boolean) => void;
  isBudgetModalOpen: boolean;
  setIsBudgetModalOpen: (open: boolean) => void;
  isTransferModalOpen: boolean;
  setIsTransferModalOpen: (open: boolean) => void;
  isCutoffModalOpen: boolean;
  setIsCutoffModalOpen: (open: boolean) => void;
  isAgingModalOpen: boolean;
  setIsAgingModalOpen: (open: boolean) => void;
  isCardModalOpen: boolean;
  setIsCardModalOpen: (open: boolean) => void;
  isAssignCardModalOpen: boolean;
  setIsAssignCardModalOpen: (open: boolean) => void;
  selectedPeriod: AccountingPeriodDto | null;
  setSelectedPeriod: (p: AccountingPeriodDto | null) => void;
  selectedVoucher: InProcessAccountingVoucherDto | null;
  setSelectedVoucher: (v: InProcessAccountingVoucherDto | null) => void;
  selectedCard: CorporateExpenseCardDto | null;
  setSelectedCard: (c: CorporateExpenseCardDto | null) => void;
}
