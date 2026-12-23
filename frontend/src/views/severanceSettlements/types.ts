export interface SeveranceSettlementsViewProps {
  companyId?: number;
}

export const statusFilterOptions = [
  { value: 'ALL', label: 'Todos los estatus' },
  { value: 'Calculated', label: 'Calculado' },
  { value: 'Authorized', label: 'Autorizado' },
  { value: 'Disbursed', label: 'Dispersado' },
  { value: 'Stamped', label: 'Timbrado' },
];

export const severanceTypeOptions = [
  { value: 'ORDINARIO', label: 'Finiquito Ordinario' },
  { value: 'INDEMNIZATORIO', label: 'Liquidación Art. 48/50' },
];

export const disbursementTypeOptions = [
  { value: 'Fiscal', label: 'Fiscal (Cuenta Fiscal Nómina)' },
  { value: 'NonFiscal', label: 'No Fiscal (Compensaciones Extraordinarias)' },
  { value: 'Mixed', label: 'Mixto (Total Consolidado)' },
];

export interface AuthFormState {
  authorizedBy: string;
  hmacToken: string;
  laborConciliationFolio: string;
}
