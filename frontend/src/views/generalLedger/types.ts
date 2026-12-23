import type { JournalEntryType } from '../../types/modular-engine';

export type GeneralLedgerTabId =
  | 'entries'
  | 'trial-balance'
  | 'accounts'
  | 'diot'
  | 'periods';

export interface GeneralLedgerViewProps {
  companyId?: number;
}

export interface NewEntryFormState {
  series: string;
  entryType: JournalEntryType;
  entryDateUtc: string;
  concept: string;
  sourceModule: string;
  beneficiaryName: string;
  bankAccount: string;
  itemAccount1: string;
  itemName1: string;
  itemDebit1: number;
  itemCredit1: number;
  itemRef1: string;
  itemAccount2: string;
  itemName2: string;
  itemDebit2: number;
  itemCredit2: number;
  itemRef2: string;
  fiscalUuid: string;
  issuerRfc: string;
  receiverRfc: string;
  voucherAmount: number;
}

export interface NewAccountFormState {
  accountCode: string;
  accountName: string;
  parentAccountCode: string;
  level: number;
  nature: number;
  classification: number;
  isPostable: boolean;
  satGroupCode: string;
  satGroupDescription: string;
}

export interface ToastMessage {
  text: string;
  type: 'success' | 'error' | 'info';
}
