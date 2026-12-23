import {
  VacationLeaveBalanceDto,
  VacationLeaveRequestDto,
  VacationNonTakenSettlementDto,
  WorkIncidentTypeDto,
  EmployeeWorkIncidentDto,
  OfficialHolidayCalendarDto,
  VacationIncidentSummaryKpisDto,
  VacationLeaveStatus,
  CreateVacationLeaveRequestDto,
  CreateVacationNonTakenSettlementRequest,
  CreateEmployeeWorkIncidentRequest,
  CreateOfficialHolidayRequest,
  CreateOrUpdateVacationLeaveBalanceRequest,
} from '../../types/modular-engine';

export type EmployeeVacationTabId = 'requests' | 'balances' | 'settlements' | 'incidents' | 'holidays';

export interface EmployeeVacationViewProps {
  companyId?: number;
}

export type {
  VacationLeaveBalanceDto,
  VacationLeaveRequestDto,
  VacationNonTakenSettlementDto,
  WorkIncidentTypeDto,
  EmployeeWorkIncidentDto,
  OfficialHolidayCalendarDto,
  VacationIncidentSummaryKpisDto,
  VacationLeaveStatus,
  CreateVacationLeaveRequestDto,
  CreateVacationNonTakenSettlementRequest,
  CreateEmployeeWorkIncidentRequest,
  CreateOfficialHolidayRequest,
  CreateOrUpdateVacationLeaveBalanceRequest,
};
