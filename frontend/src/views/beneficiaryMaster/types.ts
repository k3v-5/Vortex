export type BeneficiaryMasterTab = 'padron' | 'cuentas' | 'expediente' | 'browsers' | 'lookups';

export interface BeneficiaryMasterViewProps {
  companyId?: number;
}

export interface BeneficiaryKpis {
  total: number;
  active: number;
  carriers: number;
  verifiedAccounts: number;
  satCompliant: number;
}
