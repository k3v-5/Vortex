import {
  BankAccountSummary,
  BankAccountDetails,
  CreateBankAccountPayload,
  BankMovementSummary,
  BankMovementDetails,
  CreateBankMovementPayload,
  ReconcileBankMovementPayload,
  PaymentComplementSummary,
  PaymentComplementDetails,
  PaymentComplementItem,
  CreatePaymentComplementPayload,
  TreasuryHealthResult,
} from '../../types/modular-engine';

export type TreasuryTab = 'accounts' | 'movements' | 'complements';

export interface TreasuryAndPaymentComplementViewProps {
  companyId?: number;
}

export type {
  BankAccountSummary,
  BankAccountDetails,
  CreateBankAccountPayload,
  BankMovementSummary,
  BankMovementDetails,
  CreateBankMovementPayload,
  ReconcileBankMovementPayload,
  PaymentComplementSummary,
  PaymentComplementDetails,
  PaymentComplementItem,
  CreatePaymentComplementPayload,
  TreasuryHealthResult,
};
