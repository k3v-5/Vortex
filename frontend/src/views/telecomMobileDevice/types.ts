export type {
  TelecomAccountDto,
  TelecomDataPlanDto,
  TelecomMobileDeviceDto,
  TelecomSimCardDto,
  TelecomAccessoryDto,
  TelecomAssignmentDto,
  TelecomBusinessLineDto,
  TelecomMobileAppAccessDto,
  TelecomSummaryDto,
  CreateOrUpdateTelecomAccountPayload,
  CreateOrUpdateTelecomDataPlanPayload,
  CreateOrUpdateTelecomMobileDevicePayload,
  CreateOrUpdateTelecomSimCardPayload,
  AssignTelecomTerminalPayload,
  ReturnTelecomTerminalPayload,
  ConfigureTelecomMobileAppAccessPayload,
} from '../../types/modular-engine';

export type TelecomTabKey =
  | 'assignments'
  | 'devices'
  | 'sims'
  | 'plans'
  | 'accessories'
  | 'app-access'
  | 'business-lines'
  | 'browsers';
