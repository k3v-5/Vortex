import {
  EmployeeSocialSecurityProfileDto,
  CreateEmployeeSocialSecurityProfileRequest,
  SocialSecurityMovementDto,
  CreateSocialSecurityMovementRequest,
  TransmitMovementIdseRequest,
  ImssMedicalDisabilityDto,
  CreateImssMedicalDisabilityRequest,
  InfonavitLoanRetentionDto,
  CreateInfonavitLoanRetentionRequest,
  FonacotRetentionCreditDto,
  CreateFonacotRetentionCreditRequest,
  SocialSecurityTaxReportDto,
  GenerateSocialSecurityTaxReportRequest,
  SocialSecurityMetricsSummaryDto,
} from '../../types/modular-engine';

export type EmployeeSocialSecurityTab = 'profiles' | 'movements' | 'disabilities' | 'retentions' | 'taxReports';
export type RetentionSubTab = 'infonavit' | 'fonacot';

export interface EmployeeSocialSecurityViewProps {
  companyId?: number;
}

export type {
  EmployeeSocialSecurityProfileDto,
  CreateEmployeeSocialSecurityProfileRequest,
  SocialSecurityMovementDto,
  CreateSocialSecurityMovementRequest,
  TransmitMovementIdseRequest,
  ImssMedicalDisabilityDto,
  CreateImssMedicalDisabilityRequest,
  InfonavitLoanRetentionDto,
  CreateInfonavitLoanRetentionRequest,
  FonacotRetentionCreditDto,
  CreateFonacotRetentionCreditRequest,
  SocialSecurityTaxReportDto,
  GenerateSocialSecurityTaxReportRequest,
  SocialSecurityMetricsSummaryDto,
};
