export interface SpecializedOperationsPayrollViewProps {
  companyId?: number;
}

export type SpecializedPayrollTabId =
  | 'escuelita'
  | 'amarradores'
  | 'bonuses'
  | 'benefits_deductions'
  | 'extraordinary';

export const positionCategoryOptions = [
  { value: 'OPERATOR_FIFTH_WHEEL', label: 'Operador Quinta Rueda' },
  { value: 'OPERATOR_FULL', label: 'Operador Full' },
  { value: 'OPERATOR_ROAD', label: 'Operador Carretera' },
  { value: 'MECHANIC', label: 'Mecánico de Taller' },
  { value: 'YARD_MAN', label: 'Personal de Patio' },
];

export const frequencyOptions = [
  { value: 'WEEKLY', label: 'Semanal' },
  { value: 'BIWEEKLY', label: 'Quincenal' },
  { value: 'MONTHLY', label: 'Mensual' },
];
