export interface ChannelFormState {
  channelCode: string;
  channelName: string;
  description: string;
  defaultCommissionRatePercent: string;
  requiresManagerApproval: boolean;
}

export interface ReturnFormState {
  returnTypeCode: string;
  returnTypeName: string;
  category: string;
  generatesCreditNote: boolean;
  requiresClaimInspection: boolean;
}

export interface ExecutiveFormState {
  executiveCode: string;
  executiveName: string;
  executiveEmail: string;
  clientId: string;
  clientBusinessName: string;
  commissionSplitPercent: string;
}

export interface AgentFormState {
  agentCode: string;
  agentFullName: string;
  taxIdRfc: string;
  bankClabe: string;
}

export interface RemittanceFormState {
  remittanceFolio: string;
  originTerminalName: string;
  destinationTerminalName: string;
  totalAmountMxn: string;
  courierTrackingReference: string;
}

export interface FuelCardFormState {
  cardNumberMasked: string;
  cardProviderName: string;
  assignedTractorPlates: string;
  assignedEconomicNumber: string;
  monthlySpendingLimitMxn: string;
  expirationDateUtc: string;
}

export interface KmFormState {
  tractorEconomicNumber: string;
  calendarWeekNumber: string;
  calendarYear: string;
  startOdometerKm: string;
  endOdometerKm: string;
  litersConsumedDiesel: string;
  routeCorridor: string;
}

export interface TraineePeriodFormState {
  periodCode: string;
  trainingProgramType: string;
  startDateUtc: string;
  endDateUtc: string;
  enrolledTraineesCount: string;
  totalDisbursedPayrollMxn: string;
  averageGraduationGrade: string;
}
