import {
  ImssIdseSummaryKpiDto,
  ImssAfiliatoryMovementDto,
  RegisterAfiliatoryMovementPayload,
  ImssIdseBatchResultDto,
  AppUserDto,
  CreateOrUpdateAppUserPayload,
  UserAutomaticReportScheduleDto,
  CreateReportSchedulePayload,
  UserOperationalKpiMetricDto,
  MonthlyCollectionCutoffDto,
  GenericReportExecutionDto,
} from '../../types/modular-engine';

export type ImssIdseTab = 'altas' | 'bajas' | 'modificaciones' | 'lotes' | 'usuarios' | 'reportes';

export interface ImssIdseAndUserSecurityViewProps {
  companyId?: number;
}

export type {
  ImssIdseSummaryKpiDto,
  ImssAfiliatoryMovementDto,
  RegisterAfiliatoryMovementPayload,
  ImssIdseBatchResultDto,
  AppUserDto,
  CreateOrUpdateAppUserPayload,
  UserAutomaticReportScheduleDto,
  CreateReportSchedulePayload,
  UserOperationalKpiMetricDto,
  MonthlyCollectionCutoffDto,
  GenericReportExecutionDto,
};
