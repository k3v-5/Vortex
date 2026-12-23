import {
  CreateWageScalePayload,
  CreateMatrixRulePayload,
  RegisterSuaMovementPayload,
  RegisterOperatorDebtPayload,
} from '../../types/modular-engine';

export const createInitialScaleForm = (companyId: number): CreateWageScalePayload => ({
  companyId,
  code: '',
  name: '',
  description: '',
  scaleType: 'KILOMETER',
  effectiveDate: new Date().toISOString().split('T')[0],
});

export const createInitialRuleForm = (companyId: number): CreateMatrixRulePayload => ({
  companyId,
  wageScaleId: 0,
  wageCategoryId: undefined,
  ruleName: '',
  minKilometers: 0,
  maxKilometers: 500,
  loadedRatePerKmPrimaryOperator: 0,
  emptyRatePerKmPrimaryOperator: 0,
  loadedRatePerKmSecondaryOperator: 0,
  emptyRatePerKmSecondaryOperator: 0,
  hazMatLoadedSurchargePerKm: 0,
  fullDoubleTrailerSurchargePerKm: 0,
  borderTransferFixedBonus: 800.0,
  effectiveFrom: new Date().toISOString().split('T')[0],
});

export const createInitialSuaForm = (companyId: number): RegisterSuaMovementPayload => ({
  companyId,
  employeeId: 0,
  employeeNumber: '',
  fullName: '',
  socialSecurityNumber: '',
  curp: '',
  movementType: 'WAGE_MODIFICATION',
  previousContributionWageSbc: 0,
  newContributionWageSbc: 0,
  movementDate: new Date().toISOString().split('T')[0],
  notes: '',
});

export const createInitialDebtForm = (companyId: number): RegisterOperatorDebtPayload => ({
  companyId,
  employeeId: 0,
  employeeNumber: '',
  debtType: 'DIESEL_DEFICIT',
  folioReference: '',
  amount: 0,
  maxDeductionPerSettlement: 800.0,
  isRestructured: false,
  settlementHoldReason: '',
});
