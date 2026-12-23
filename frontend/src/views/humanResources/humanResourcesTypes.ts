import {
  HumanResourcesDashboardSummaryDto,
  EmployeeVacationBalanceResponseDto,
  CreateEmployeeVacationBalanceDto,
  EmployeeVacationRequestResponseDto,
  SubmitVacationRequestDto,
  EmployeeLaborIncidentResponseDto,
  RegisterLaborIncidentDto,
  EmployeeMedicalDisabilityResponseDto,
  RegisterMedicalDisabilityDto,
  AnnualBonusResponseDto,
  CalculateAnnualBonusDto,
  ProfitSharingDistributionResponseDto,
  CalculateProfitSharingDto
} from '../../types/modular-engine';

export type HumanResourcesTab = 'vacations' | 'requests' | 'incidents' | 'disabilities' | 'benefits';

export interface HumanResourcesViewProps {
  companyId?: number;
}

export type {
  HumanResourcesDashboardSummaryDto,
  EmployeeVacationBalanceResponseDto,
  CreateEmployeeVacationBalanceDto,
  EmployeeVacationRequestResponseDto,
  SubmitVacationRequestDto,
  EmployeeLaborIncidentResponseDto,
  RegisterLaborIncidentDto,
  EmployeeMedicalDisabilityResponseDto,
  RegisterMedicalDisabilityDto,
  AnnualBonusResponseDto,
  CalculateAnnualBonusDto,
  ProfitSharingDistributionResponseDto,
  CalculateProfitSharingDto
};
