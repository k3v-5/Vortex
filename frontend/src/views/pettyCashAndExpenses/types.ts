import {
  PettyCashFundDto,
  PettyCashMovementDto,
  PettyCashVoucherDetailDto,
  ExtraordinaryTripExpenseDto,
  PettyCashSummaryDto,
  CreateOrUpdatePettyCashFundPayload,
  CreatePettyCashMovementPayload,
  AddVoucherDetailPayload,
  RegisterExtraordinaryExpensePayload,
  InterFundTransferPayload,
  AuthorizeMovementOrExpensePayload
} from '../../types/modular-engine';

export type PettyCashTabType = 'funds' | 'movements' | 'extraordinary' | 'replenishments' | 'browsers';

export interface AuthTargetInfo {
  id: number;
  type: 'MOVEMENT' | 'EXTRAORDINARY_EXPENSE';
  description: string;
}

export interface PettyCashAndExpensesViewProps {
  companyId?: number;
}

export type {
  PettyCashFundDto,
  PettyCashMovementDto,
  PettyCashVoucherDetailDto,
  ExtraordinaryTripExpenseDto,
  PettyCashSummaryDto,
  CreateOrUpdatePettyCashFundPayload,
  CreatePettyCashMovementPayload,
  AddVoucherDetailPayload,
  RegisterExtraordinaryExpensePayload,
  InterFundTransferPayload,
  AuthorizeMovementOrExpensePayload
};
