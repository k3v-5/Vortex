import type {
  SavingsPeriodDto,
  CreateOrUpdateSavingsPeriodRequest,
  SavingsWorkerAccountDto,
  EnrollWorkerSavingsRequest,
  SavingsAndLoansContributionDto,
  RegisterSavingsContributionRequest,
  SavingsAndLoansLoanDto,
  ApplySavingsLoanRequest,
  AuthorizeSavingsLoanRequest,
  SavingsAndLoansPaymentDto,
  RegisterLoanPaymentRequest,
  OperatorEconomicSupportDto,
  CreateEconomicSupportRequest,
  SupplierCommercialAgreementDto,
  CreateOrUpdateSupplierAgreementRequest,
  AgreementVehicleRateDto,
  CreateOrUpdateVehicleRateRequest,
  SavingsAndLoansSummaryDto,
} from '../../types/modular-engine';

export type SavingsAndLoansTab = 'accounts' | 'contributions' | 'loans' | 'supports' | 'agreements';

export interface SavingsAndLoansManagementViewProps {
  companyId?: number;
}

export const PAYMENT_METHOD_OPTIONS = [
  { value: 'DESCUENTO_NOMINA', label: 'Descuento Vía Nómina' },
  { value: 'TRANSFERENCIA_SPEI', label: 'Transferencia SPEI Directa' },
  { value: 'DEPOSITO_VENTANILLA', label: 'Depósito en Ventanilla' },
  { value: 'LIQUIDACION_ANTICIPADA', label: 'Liquidación Total Anticipada' },
];

export const CONTRIBUTION_TYPE_OPTIONS = [
  { value: 'ORDINARIA_QUINCENAL', label: 'Ordinaria Quincenal' },
  { value: 'EXTRAORDINARIA', label: 'Extraordinaria Directa' },
  { value: 'APORTACION_PATRONAL', label: 'Aportación Patronal / Empresa' },
];

export const LOAN_TYPE_OPTIONS = [
  { value: 'ORDINARIO', label: 'Ordinario (Interés Preferencial)' },
  { value: 'EXTRAORDINARIO', label: 'Extraordinario / Urgente' },
  { value: 'EMERGENCIAS_MEDICAS', label: 'Emergencias Médicas (Tasa 0%)' },
];

export const RESOLUTION_OPTIONS = [
  { value: 'SI', label: 'AUTORIZAR PRÉSTAMO' },
  { value: 'NO', label: 'RECHAZAR SOLICITUD' },
];

export const SUPPORT_TYPE_OPTIONS = [
  { value: 'FONDO_SINDICAL', label: 'Fondo de Solidaridad Sindical' },
  { value: 'CONTINGENCIA_OPERATIVA', label: 'Contingencia en Ruta' },
  { value: 'GASTOS_MEDICOS_OPERADOR', label: 'Gastos Médicos y Salud' },
  { value: 'APOYO_ESCOLAR', label: 'Beca y Apoyo Escolar' },
];

export const CATEGORY_OPTIONS = [
  { value: 'REFACCIONES_LLANTAS', label: 'Refacciones y Llantas' },
  { value: 'COMBUSTIBLE_DIESEL', label: 'Combustible y Diésel' },
  { value: 'MANTENIMIENTO_MECANICO', label: 'Taller y Mantenimiento Mecánico' },
  { value: 'GRUA_RESCATE', label: 'Grúas y Rescate Carretero' },
  { value: 'HOSPEDAJE_COMEDOR', label: 'Hospedaje y Comedores para Operadores' },
];

export const CURRENCY_OPTIONS = [
  { value: 'MXN', label: 'MXN (Pesos)' },
  { value: 'USD', label: 'USD (Dólares)' },
];

export type {
  SavingsPeriodDto,
  CreateOrUpdateSavingsPeriodRequest,
  SavingsWorkerAccountDto,
  EnrollWorkerSavingsRequest,
  SavingsAndLoansContributionDto,
  RegisterSavingsContributionRequest,
  SavingsAndLoansLoanDto,
  ApplySavingsLoanRequest,
  AuthorizeSavingsLoanRequest,
  SavingsAndLoansPaymentDto,
  RegisterLoanPaymentRequest,
  OperatorEconomicSupportDto,
  CreateEconomicSupportRequest,
  SupplierCommercialAgreementDto,
  CreateOrUpdateSupplierAgreementRequest,
  AgreementVehicleRateDto,
  CreateOrUpdateVehicleRateRequest,
  SavingsAndLoansSummaryDto,
};
