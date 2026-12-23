// Vortex ERP - API methodsPart21
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddSeveranceDeductionDto, AnnualBonusResponseDto, ApproveSeveranceSettlementDto, CalculateAnnualBonusDto, CalculateProfitSharingDto, CalculateSeveranceSettlementDto, CateringVendorSettlementResponseDto, CreateIndustrialDiningFacilityDto, CreateMealServiceShiftDto, DiningDashboardSummaryDto, DisburseAnnualBonusDto, DisburseProfitSharingDto, DisburseSeveranceSettlementDto, EmployeeMealVoucherResponseDto, EmployeeMedicalDisabilityResponseDto, EmployeeSeveranceSettlementDto, GenerateCateringSettlementDto, IndustrialDiningFacilityResponseDto, IssueMealVoucherDto, MealConsumptionFilterDto, MealConsumptionRecordResponseDto, MealServiceShiftResponseDto, PagedResult, ProfitSharingDistributionResponseDto, RedeemMealVoucherDto, RegisterMealConsumptionDto, ScheduleCfcrlAgreementDto, SeveranceConciliationAgreementDto, SeveranceDashboardSummaryDto, SeveranceSeparationCauseCatalogDto, SeveranceSettlementFilterDto, UpdateCfcrlAgreementStatusDto, ValidateMedicalDisabilityDto } from '../../types/modular-engine';

export const methodsPart21 = {
validateMedicalDisability: async (payload: ValidateMedicalDisabilityDto, companyId?: number): Promise<EmployeeMedicalDisabilityResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeMedicalDisabilityResponseDto>(`/human-resources/medical-disabilities/${payload.disabilityId}/validate${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getAnnualBonuses: async (companyId?: number, fiscalYear?: number): Promise<AnnualBonusResponseDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.append('companyId', companyId.toString());
    if (fiscalYear) q.append('fiscalYear', fiscalYear.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<AnnualBonusResponseDto[]>(`/human-resources/annual-bonuses${query}`);
  },

calculateAnnualBonus: async (payload: CalculateAnnualBonusDto): Promise<AnnualBonusResponseDto> => {
    return request<AnnualBonusResponseDto>('/human-resources/annual-bonuses/calculate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

disburseAnnualBonus: async (payload: DisburseAnnualBonusDto, companyId?: number): Promise<AnnualBonusResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AnnualBonusResponseDto>(`/human-resources/annual-bonuses/${payload.bonusId}/disburse${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getProfitSharingDistributions: async (companyId?: number, fiscalYear?: number): Promise<ProfitSharingDistributionResponseDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.append('companyId', companyId.toString());
    if (fiscalYear) q.append('fiscalYear', fiscalYear.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<ProfitSharingDistributionResponseDto[]>(`/human-resources/profit-sharing${query}`);
  },

calculateProfitSharing: async (payload: CalculateProfitSharingDto): Promise<ProfitSharingDistributionResponseDto> => {
    return request<ProfitSharingDistributionResponseDto>('/human-resources/profit-sharing/calculate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

disburseProfitSharing: async (payload: DisburseProfitSharingDto, companyId?: number): Promise<ProfitSharingDistributionResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ProfitSharingDistributionResponseDto>(`/human-resources/profit-sharing/${payload.ptuId}/disburse${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSeveranceSummary: async (companyId?: number): Promise<SeveranceDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SeveranceDashboardSummaryDto>(`/employee-severance/summary${q}`);
  },

getSeveranceSettlements: async (filter: SeveranceSettlementFilterDto = {}): Promise<PagedResult<EmployeeSeveranceSettlementDto>> => {
    const q = new URLSearchParams();
    if (filter.companyId) q.append('companyId', filter.companyId.toString());
    if (filter.employeeId) q.append('employeeId', filter.employeeId.toString());
    if (filter.department) q.append('department', filter.department);
    if (filter.terminationType) q.append('terminationType', filter.terminationType.toString());
    if (filter.status) q.append('status', filter.status.toString());
    if (filter.startDateUtc) q.append('startDateUtc', filter.startDateUtc);
    if (filter.endDateUtc) q.append('endDateUtc', filter.endDateUtc);
    if (filter.page) q.append('page', filter.page.toString());
    if (filter.pageSize) q.append('pageSize', filter.pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<EmployeeSeveranceSettlementDto>>(`/employee-severance/settlements${query}`);
  },

getSeveranceSettlementById: async (id: number, companyId?: number): Promise<EmployeeSeveranceSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSeveranceSettlementDto>(`/employee-severance/settlements/${id}${q}`);
  },

calculateSeveranceSettlement: async (payload: CalculateSeveranceSettlementDto): Promise<EmployeeSeveranceSettlementDto> => {
    return request<EmployeeSeveranceSettlementDto>('/employee-severance/settlements/calculate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

simulateSeveranceSettlement: async (payload: CalculateSeveranceSettlementDto): Promise<EmployeeSeveranceSettlementDto> => {
    return request<EmployeeSeveranceSettlementDto>('/employee-severance/settlements/simulate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

approveSeveranceSettlement: async (id: number, payload: ApproveSeveranceSettlementDto, companyId?: number): Promise<EmployeeSeveranceSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSeveranceSettlementDto>(`/employee-severance/settlements/${id}/approve${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

disburseSeveranceSettlement: async (id: number, payload: DisburseSeveranceSettlementDto, companyId?: number): Promise<EmployeeSeveranceSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSeveranceSettlementDto>(`/employee-severance/settlements/${id}/disburse${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addSeveranceDeduction: async (id: number, payload: AddSeveranceDeductionDto, companyId?: number): Promise<EmployeeSeveranceSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSeveranceSettlementDto>(`/employee-severance/settlements/${id}/deductions${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

removeSeveranceDeduction: async (id: number, deductionId: number, companyId?: number): Promise<EmployeeSeveranceSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSeveranceSettlementDto>(`/employee-severance/settlements/${id}/deductions/${deductionId}${q}`, {
      method: 'DELETE',
    });
  },

scheduleCfcrlAgreement: async (payload: ScheduleCfcrlAgreementDto, companyId?: number): Promise<SeveranceConciliationAgreementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SeveranceConciliationAgreementDto>(`/employee-severance/agreements/schedule${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateCfcrlAgreementStatus: async (id: number, payload: UpdateCfcrlAgreementStatusDto, companyId?: number): Promise<SeveranceConciliationAgreementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SeveranceConciliationAgreementDto>(`/employee-severance/agreements/${id}/status${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getSeveranceSeparationCauses: async (companyId?: number): Promise<SeveranceSeparationCauseCatalogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SeveranceSeparationCauseCatalogDto[]>(`/employee-severance/separation-causes${q}`);
  },

getDiningDashboard: async (companyId?: number): Promise<DiningDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DiningDashboardSummaryDto>(`/employee-dining/dashboard${q}`);
  },

getDiningFacilities: async (companyId?: number): Promise<IndustrialDiningFacilityResponseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<IndustrialDiningFacilityResponseDto[]>(`/employee-dining/facilities${q}`);
  },

getDiningFacilityById: async (id: number, companyId?: number): Promise<IndustrialDiningFacilityResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<IndustrialDiningFacilityResponseDto>(`/employee-dining/facilities/${id}${q}`);
  },

createDiningFacility: async (payload: CreateIndustrialDiningFacilityDto): Promise<IndustrialDiningFacilityResponseDto> => {
    return request<IndustrialDiningFacilityResponseDto>('/employee-dining/facilities', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getDiningFacilityShifts: async (facilityId: number, companyId?: number): Promise<MealServiceShiftResponseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MealServiceShiftResponseDto[]>(`/employee-dining/facilities/${facilityId}/shifts${q}`);
  },

createDiningShift: async (payload: CreateMealServiceShiftDto, companyId?: number): Promise<MealServiceShiftResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MealServiceShiftResponseDto>(`/employee-dining/shifts${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

issueDiningVoucher: async (payload: IssueMealVoucherDto): Promise<EmployeeMealVoucherResponseDto> => {
    return request<EmployeeMealVoucherResponseDto>('/employee-dining/vouchers/issue', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

redeemDiningVoucher: async (payload: RedeemMealVoucherDto, companyId?: number): Promise<MealConsumptionRecordResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MealConsumptionRecordResponseDto>(`/employee-dining/vouchers/redeem${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getDiningVouchersByEmployee: async (employeeId: number, companyId?: number): Promise<EmployeeMealVoucherResponseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeMealVoucherResponseDto[]>(`/employee-dining/vouchers/employee/${employeeId}${q}`);
  },

getActiveDiningVouchers: async (companyId?: number): Promise<EmployeeMealVoucherResponseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeMealVoucherResponseDto[]>(`/employee-dining/vouchers/active${q}`);
  },

registerMealConsumption: async (payload: RegisterMealConsumptionDto): Promise<MealConsumptionRecordResponseDto> => {
    return request<MealConsumptionRecordResponseDto>('/employee-dining/consumptions', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getMealConsumptionsPaged: async (filter: MealConsumptionFilterDto): Promise<PagedResult<MealConsumptionRecordResponseDto>> => {
    const params = new URLSearchParams();
    if (filter.companyId) params.append('CompanyId', filter.companyId.toString());
    if (filter.diningFacilityId) params.append('DiningFacilityId', filter.diningFacilityId.toString());
    if (filter.employeeId) params.append('EmployeeId', filter.employeeId.toString());
    if (filter.serviceType) params.append('ServiceType', filter.serviceType.toString());
    if (filter.onlyFraudSuspects !== undefined) params.append('OnlyFraudSuspects', filter.onlyFraudSuspects.toString());
    if (filter.startDateUtc) params.append('StartDateUtc', filter.startDateUtc);
    if (filter.endDateUtc) params.append('EndDateUtc', filter.endDateUtc);
    if (filter.page) params.append('Page', filter.page.toString());
    if (filter.pageSize) params.append('PageSize', filter.pageSize.toString());

    const qs = params.toString();
    return request<PagedResult<MealConsumptionRecordResponseDto>>(`/employee-dining/consumptions${qs ? `?${qs}` : ''}`);
  },

getDiningFraudAlerts: async (companyId?: number): Promise<MealConsumptionRecordResponseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MealConsumptionRecordResponseDto[]>(`/employee-dining/fraud-alerts${q}`);
  },

generateCateringSettlement: async (payload: GenerateCateringSettlementDto): Promise<CateringVendorSettlementResponseDto> => {
    return request<CateringVendorSettlementResponseDto>('/employee-dining/settlements/generate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
