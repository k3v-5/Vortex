import {
  IntermodalContainerDto,
  ForeignUnitInterchangeDto,
  ForeignBoxMovementDto,
  TeamDriverCrewDto,
  DollyTrailerLinkDto,
  IntermodalDashboardSummaryDto,
  CreateOrUpdateContainerPayload,
  CreateOrUpdateForeignUnitPayload,
  RegisterForeignBoxMovementPayload,
  CreateOrUpdateTeamCrewPayload,
  CreateOrUpdateDollyLinkPayload,
  LookupItem
} from '../../types/modular-engine';

export interface IntermodalAndTeamDriversViewProps {
  companyId?: number;
}

export type IntermodalTabId =
  | 'containers'
  | 'foreign-units'
  | 'movements'
  | 'team-crews'
  | 'dolly-full'
  | 'browsers';

export type {
  IntermodalContainerDto,
  ForeignUnitInterchangeDto,
  ForeignBoxMovementDto,
  TeamDriverCrewDto,
  DollyTrailerLinkDto,
  IntermodalDashboardSummaryDto,
  CreateOrUpdateContainerPayload,
  CreateOrUpdateForeignUnitPayload,
  RegisterForeignBoxMovementPayload,
  CreateOrUpdateTeamCrewPayload,
  CreateOrUpdateDollyLinkPayload,
  LookupItem
};
