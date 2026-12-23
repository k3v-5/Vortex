import type {
  ElectronicAccountDto,
  ElectronicJournalVoucherDto,
  ElectronicAccountingPeriodDto,
  ElectronicTrialBalanceReportDto,
  ElectronicSatXmlBatchDto,
  ElectronicAccountingSummaryDto,
  CreateElectronicAccountPayload,
  CreateElectronicJournalVoucherPayload,
  GenerateElectronicSatXmlPayload,
} from '../../types/modular-engine';

export interface ElectronicAccountingViewProps {
  companyId?: number;
}

export type ElectronicAccountingTabType =
  | 'chart-of-accounts'
  | 'journal-vouchers'
  | 'trial-balance'
  | 'accounting-periods'
  | 'sat-xml'
  | 'browsers-lookups';

export interface VoucherItemFormState {
  lineNumber: number;
  accountId: number;
  accountNumber: string;
  accountName: string;
  movementType: 'CARGO' | 'ABONO';
  amount: number;
  concept: string;
  reference: string;
  fiscalUuid: string;
}

export interface VoucherFormState {
  voucherType: string;
  series: string;
  folio: number;
  concept: string;
  beneficiary: string;
  beneficiaryType: string;
  items: VoucherItemFormState[];
}

export type {
  ElectronicAccountDto,
  ElectronicJournalVoucherDto,
  ElectronicAccountingPeriodDto,
  ElectronicTrialBalanceReportDto,
  ElectronicSatXmlBatchDto,
  ElectronicAccountingSummaryDto,
  CreateElectronicAccountPayload,
  CreateElectronicJournalVoucherPayload,
  GenerateElectronicSatXmlPayload,
};
