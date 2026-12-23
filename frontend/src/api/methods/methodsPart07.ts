// Vortex ERP - API methodsPart07
// Clean Code & SOLID modularity (< 400 lines)

import { request, fetchWithAuth } from '../baseClient';
import type { AccountingFiscalPeriodDto, AccountingVoucherDto, AuditVendorPayload, ChartOfAccountDto, ClosePeriodPayload, ControlTowerAlertDto, CreateAccountingVoucherPayload, CreateChartOfAccountPayload, CreateKpiTargetPayload, CreateSatDownloadRequestPayload, CreateWeightDimensionAuditRequest, ExecutiveBiSummaryDto, ExecutiveFinancialHealthDto, ExecutiveKpiSnapshotDto, ExecutiveKpiTargetDto, FiscalReconciliationDto, FiscalRiskAssessmentDto, FleetUtilizationSummaryDto, GenerateTrialBalancePayload, ImportMetadataPackagePayload, NormativeComplianceSummaryDto, PeriodClosureValidationResultDto, RegisterBlacklistRecordPayload, ReopenPeriodPayload, ResolveControlTowerAlertPayload, RunFiscalReconciliationPayload, SatBlacklistRecordDto, SatDownloadRequestDto, SatMetadataRecordDto, TrialBalanceDto, TrialBalanceEvaluationResultDto, VehicleWeightAndDimensionAuditDto, VendorPortalDashboardSummaryDto, VoucherValidationResultDto } from '../../types/modular-engine';

export const methodsPart07 = {
getVendorPortalDashboardSummary: async (companyId?: number): Promise<VendorPortalDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorPortalDashboardSummaryDto>(`/vendor-portal/dashboard-summary${q}`);
  },

getAccountingAccounts: async (): Promise<ChartOfAccountDto[]> => {
    return request<ChartOfAccountDto[]>('/accounting/accounts');
  },

createAccountingAccount: async (payload: CreateChartOfAccountPayload): Promise<ChartOfAccountDto> => {
    return request<ChartOfAccountDto>('/accounting/accounts', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSatAccountsCatalogXml: async (): Promise<string> => {
    const res = await fetchWithAuth('/accounting/accounts/sat-xml');
    return res.text();
  },

generateTrialBalance: async (payload: GenerateTrialBalancePayload): Promise<TrialBalanceDto> => {
    return request<TrialBalanceDto>('/accounting/trial-balance/generate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTrialBalanceById: async (id: number): Promise<TrialBalanceDto> => {
    return request<TrialBalanceDto>(`/accounting/trial-balance/${id}`);
  },

evaluateTrialBalance: async (id: number): Promise<TrialBalanceEvaluationResultDto> => {
    return request<TrialBalanceEvaluationResultDto>(`/accounting/trial-balance/${id}/evaluate`);
  },

getSatTrialBalanceXml: async (id: number): Promise<string> => {
    const res = await fetchWithAuth(`/accounting/trial-balance/${id}/sat-xml`);
    return res.text();
  },

createAccountingVoucher: async (payload: CreateAccountingVoucherPayload): Promise<AccountingVoucherDto> => {
    return request<AccountingVoucherDto>('/accounting/vouchers', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getAccountingVoucherById: async (id: number): Promise<AccountingVoucherDto> => {
    return request<AccountingVoucherDto>(`/accounting/vouchers/${id}`);
  },

getVouchersByPeriod: async (year: number, month: number): Promise<AccountingVoucherDto[]> => {
    return request<AccountingVoucherDto[]>(`/accounting/vouchers/period?year=${year}&month=${month}`);
  },

auditAccountingVoucher: async (id: number): Promise<VoucherValidationResultDto> => {
    return request<VoucherValidationResultDto>(`/accounting/vouchers/${id}/audit`, {
      method: 'POST',
    });
  },

getSatVouchersXml: async (year: number, month: number): Promise<string> => {
    const res = await fetchWithAuth(`/accounting/vouchers/sat-xml?year=${year}&month=${month}`);
    return res.text();
  },

getFiscalPeriods: async (year: number): Promise<AccountingFiscalPeriodDto[]> => {
    return request<AccountingFiscalPeriodDto[]>(`/accounting/fiscal-periods?year=${year}`);
  },

closeFiscalPeriod: async (payload: ClosePeriodPayload): Promise<PeriodClosureValidationResultDto> => {
    return request<PeriodClosureValidationResultDto>('/accounting/fiscal-periods/close', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reopenFiscalPeriod: async (payload: ReopenPeriodPayload, role?: string): Promise<AccountingFiscalPeriodDto> => {
    const q = role ? `?role=${encodeURIComponent(role)}` : '';
    return request<AccountingFiscalPeriodDto>(`/accounting/fiscal-periods/reopen${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSatDownloadRequests: async (companyId?: number): Promise<SatDownloadRequestDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SatDownloadRequestDto[]>(`/fiscal-audit/download-requests${q}`);
  },

createSatDownloadRequest: async (payload: CreateSatDownloadRequestPayload): Promise<SatDownloadRequestDto> => {
    return request<SatDownloadRequestDto>('/fiscal-audit/download-requests', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSatMetadata: async (params?: { companyId?: number; year?: number; month?: number; rfc?: string; satStatus?: string }): Promise<SatMetadataRecordDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.year) q.set('year', String(params.year));
    if (params?.month) q.set('month', String(params.month));
    if (params?.rfc) q.set('rfc', params.rfc);
    if (params?.satStatus) q.set('satStatus', params.satStatus);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<SatMetadataRecordDto[]>(`/fiscal-audit/metadata${query}`);
  },

importSatMetadata: async (payload: ImportMetadataPackagePayload): Promise<number> => {
    return request<number>('/fiscal-audit/metadata/import', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

runFiscalReconciliation: async (payload: RunFiscalReconciliationPayload): Promise<FiscalReconciliationDto> => {
    return request<FiscalReconciliationDto>('/fiscal-audit/reconciliations/run', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getFiscalReconciliations: async (companyId?: number): Promise<FiscalReconciliationDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FiscalReconciliationDto[]>(`/fiscal-audit/reconciliations${q}`);
  },

getFiscalReconciliationById: async (id: number): Promise<FiscalReconciliationDto> => {
    return request<FiscalReconciliationDto>(`/fiscal-audit/reconciliations/${id}`);
  },

evaluateFiscalReconciliation: async (id: number): Promise<FiscalReconciliationDto> => {
    return request<FiscalReconciliationDto>(`/fiscal-audit/reconciliations/${id}/evaluate`, {
      method: 'POST',
    });
  },

getSatBlacklist: async (params?: { rfc?: string; listType?: string; taxpayerSituation?: string }): Promise<SatBlacklistRecordDto[]> => {
    const q = new URLSearchParams();
    if (params?.rfc) q.set('rfc', params.rfc);
    if (params?.listType) q.set('listType', params.listType);
    if (params?.taxpayerSituation) q.set('taxpayerSituation', params.taxpayerSituation);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<SatBlacklistRecordDto[]>(`/fiscal-audit/blacklist${query}`);
  },

checkSatBlacklistRfc: async (rfc: string): Promise<SatBlacklistRecordDto | null> => {
    return request<SatBlacklistRecordDto | null>(`/fiscal-audit/blacklist/check/${encodeURIComponent(rfc)}`);
  },

registerSatBlacklist: async (payload: RegisterBlacklistRecordPayload): Promise<SatBlacklistRecordDto> => {
    return request<SatBlacklistRecordDto>('/fiscal-audit/blacklist', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

auditVendorRisk: async (payload: AuditVendorPayload): Promise<FiscalRiskAssessmentDto> => {
    return request<FiscalRiskAssessmentDto>('/fiscal-audit/audit-vendor', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getExecutiveBiSummary: async (companyId?: number): Promise<ExecutiveBiSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ExecutiveBiSummaryDto>(`/executive-bi/summary${q}`);
  },

getKpiTargets: async (params?: { companyId?: number; year?: number }): Promise<ExecutiveKpiTargetDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.year) q.set('year', String(params.year));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<ExecutiveKpiTargetDto[]>(`/executive-bi/kpi-targets${query}`);
  },

createKpiTarget: async (payload: CreateKpiTargetPayload, companyId?: number): Promise<ExecutiveKpiTargetDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ExecutiveKpiTargetDto>(`/executive-bi/kpi-targets${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getControlTowerAlerts: async (params?: { companyId?: number; onlyActive?: boolean }): Promise<ControlTowerAlertDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.onlyActive !== undefined) q.set('onlyActive', String(params.onlyActive));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<ControlTowerAlertDto[]>(`/executive-bi/control-tower/alerts${query}`);
  },

resolveControlTowerAlert: async (id: number, payload: ResolveControlTowerAlertPayload, companyId?: number): Promise<ControlTowerAlertDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ControlTowerAlertDto>(`/executive-bi/control-tower/alerts/${id}/resolve${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getExecutiveFinancialHealth: async (params?: { companyId?: number; year?: number; month?: number }): Promise<ExecutiveFinancialHealthDto> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.year) q.set('year', String(params.year));
    if (params?.month) q.set('month', String(params.month));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<ExecutiveFinancialHealthDto>(`/executive-bi/financial-health${query}`);
  },

getExecutiveFleetUtilization: async (companyId?: number): Promise<FleetUtilizationSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FleetUtilizationSummaryDto>(`/executive-bi/fleet-utilization${q}`);
  },

calculatePeriodSnapshots: async (params?: { companyId?: number; year?: number; month?: number }): Promise<ExecutiveKpiSnapshotDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.year) q.set('year', String(params.year));
    if (params?.month) q.set('month', String(params.month));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<ExecutiveKpiSnapshotDto[]>(`/executive-bi/snapshots/calculate${query}`, {
      method: 'POST',
    });
  },

getNormativeComplianceSummary: async (): Promise<NormativeComplianceSummaryDto> => {
    return request<NormativeComplianceSummaryDto>('/normative-compliance/summary');
  },

getWeightDimensionAudits: async (params?: { roadClassification?: string; complianceStatus?: string }): Promise<VehicleWeightAndDimensionAuditDto[]> => {
    const q = new URLSearchParams();
    if (params?.roadClassification) q.set('roadClassification', params.roadClassification);
    if (params?.complianceStatus) q.set('complianceStatus', params.complianceStatus);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<VehicleWeightAndDimensionAuditDto[]>(`/normative-compliance/weight-dimension-audits${query}`);
  },

createWeightDimensionAudit: async (payload: CreateWeightDimensionAuditRequest): Promise<VehicleWeightAndDimensionAuditDto> => {
    return request<VehicleWeightAndDimensionAuditDto>('/normative-compliance/weight-dimension-audits', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
