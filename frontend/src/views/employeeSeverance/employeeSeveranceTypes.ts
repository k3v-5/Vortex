import {
  EmployeeSeveranceSettlementDto,
  SeveranceSeparationCauseCatalogDto,
  SeveranceDashboardSummaryDto,
} from '../../types/modular-engine';

export type {
  EmployeeSeveranceSettlementDto,
  CalculateSeveranceSettlementDto,
  DisburseSeveranceSettlementDto,
  AddSeveranceDeductionDto,
  ScheduleCfcrlAgreementDto,
  SeveranceSeparationCauseCatalogDto,
  SeveranceDashboardSummaryDto,
} from '../../types/modular-engine';

export type EmployeeSeveranceActiveTab =
  | 'settlements'
  | 'calculator'
  | 'approvals'
  | 'agreements'
  | 'causes';

export interface EmployeeSeveranceDataState {
  loading: boolean;
  notification: { message: string; type: 'success' | 'error' } | null;
  summary: SeveranceDashboardSummaryDto | null;
  settlements: EmployeeSeveranceSettlementDto[];
  separationCauses: SeveranceSeparationCauseCatalogDto[];
  loadData: () => Promise<void>;
  showNotification: (message: string, type: 'success' | 'error') => void;
}
