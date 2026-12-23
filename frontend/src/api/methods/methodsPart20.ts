// Vortex ERP - API methodsPart20
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { ApproveVacationRequestDto, AuthorizeLaborIncidentDto, AuthorizePettyCashTransactionDto, CreateEmployeeVacationBalanceDto, CreatePettyCashExpenseCategoryDto, DisbursePettyCashReplenishmentDto, EmployeeLaborIncidentResponseDto, EmployeeMedicalDisabilityResponseDto, EmployeeVacationBalanceResponseDto, EmployeeVacationRequestResponseDto, ExecutePettyCashAuditCountDto, GeneratePettyCashBankLayoutDto, HumanResourcesDashboardSummaryDto, LaborIncidentFilterDto, PettyCashAccountStatementDto, PettyCashAuditCountResponseDto, PettyCashBankLayoutResultDto, PettyCashEvidenceAttachmentDto, PettyCashExpenseCategoryResponseDto, PettyCashFundResponseDto, PettyCashReplenishmentResponseDto, PettyCashTransactionFilterDto, PettyCashTransactionResponseDto, RegisterLaborIncidentDto, RegisterMedicalDisabilityDto, RegisterPettyCashTransactionDto, RequestPettyCashReplenishmentDto, ReviewComprobacionDto, SubmitVacationRequestDto, UpdatePettyCashFundDto, UploadPettyCashEvidenceDto, VacationRequestFilterDto, VerifyExpenseProofDto } from '../../types/modular-engine';

export const methodsPart20 = {
updatePettyCashFund: async (id: number, payload: UpdatePettyCashFundDto, companyId?: number): Promise<PettyCashFundResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashFundResponseDto>(`/petty-cash/funds/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getPettyCashTransactions: async (filter: PettyCashTransactionFilterDto): Promise<{ items: PettyCashTransactionResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (filter.companyId) q.append('companyId', filter.companyId.toString());
    if (filter.pettyCashFundId) q.append('fundId', filter.pettyCashFundId.toString());
    if (filter.status) q.append('status', filter.status);
    if (filter.transactionType) q.append('transactionType', filter.transactionType);
    if (filter.searchTerm) q.append('searchTerm', filter.searchTerm);
    if (filter.startDate) q.append('startDate', filter.startDate);
    if (filter.endDate) q.append('endDate', filter.endDate);
    if (filter.page) q.append('page', filter.page.toString());
    if (filter.pageSize) q.append('pageSize', filter.pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: PettyCashTransactionResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/petty-cash/transactions${query}`);
  },

getPettyCashTransactionById: async (id: number, companyId?: number): Promise<PettyCashTransactionResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashTransactionResponseDto>(`/petty-cash/transactions/${id}${q}`);
  },

registerPettyCashTransaction: async (payload: RegisterPettyCashTransactionDto): Promise<PettyCashTransactionResponseDto> => {
    return request<PettyCashTransactionResponseDto>('/petty-cash/transactions', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizePettyCashTransaction: async (id: number, payload: AuthorizePettyCashTransactionDto, companyId?: number): Promise<PettyCashTransactionResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashTransactionResponseDto>(`/petty-cash/transactions/${id}/authorize${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPettyCashReplenishments: async (companyId?: number, page?: number, pageSize?: number): Promise<{ items: PettyCashReplenishmentResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (companyId) q.append('companyId', companyId.toString());
    if (page) q.append('page', page.toString());
    if (pageSize) q.append('pageSize', pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: PettyCashReplenishmentResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/petty-cash/replenishments${query}`);
  },

requestPettyCashReplenishment: async (payload: RequestPettyCashReplenishmentDto): Promise<PettyCashReplenishmentResponseDto> => {
    return request<PettyCashReplenishmentResponseDto>('/petty-cash/replenishments', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

disbursePettyCashReplenishment: async (id: number, payload: DisbursePettyCashReplenishmentDto, companyId?: number): Promise<PettyCashReplenishmentResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashReplenishmentResponseDto>(`/petty-cash/replenishments/${id}/disburse${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPettyCashExpenseCategories: async (companyId?: number): Promise<PettyCashExpenseCategoryResponseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashExpenseCategoryResponseDto[]>(`/petty-cash/expense-categories${q}`);
  },

createPettyCashExpenseCategory: async (payload: CreatePettyCashExpenseCategoryDto): Promise<PettyCashExpenseCategoryResponseDto> => {
    return request<PettyCashExpenseCategoryResponseDto>('/petty-cash/expense-categories', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPettyCashAudits: async (companyId?: number, page?: number, pageSize?: number): Promise<{ items: PettyCashAuditCountResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (companyId) q.append('companyId', companyId.toString());
    if (page) q.append('page', page.toString());
    if (pageSize) q.append('pageSize', pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: PettyCashAuditCountResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/petty-cash/audits${query}`);
  },

executePettyCashAudit: async (payload: ExecutePettyCashAuditCountDto): Promise<PettyCashAuditCountResponseDto> => {
    return request<PettyCashAuditCountResponseDto>('/petty-cash/audits', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

verifyExpenseProof: async (id: number, payload: VerifyExpenseProofDto): Promise<PettyCashTransactionResponseDto> => {
    return request<PettyCashTransactionResponseDto>(`/petty-cash/transactions/${id}/verify`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reviewComprobacion: async (id: number, payload: ReviewComprobacionDto): Promise<PettyCashTransactionResponseDto> => {
    return request<PettyCashTransactionResponseDto>(`/petty-cash/transactions/${id}/review`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

generatePettyCashBankLayout: async (id: number, payload: GeneratePettyCashBankLayoutDto): Promise<PettyCashBankLayoutResultDto> => {
    return request<PettyCashBankLayoutResultDto>(`/petty-cash/replenishments/${id}/generate-layout`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPettyCashAccountStatement: async (fundId: number, companyId?: number): Promise<PettyCashAccountStatementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashAccountStatementDto>(`/petty-cash/funds/${fundId}/statement${q}`);
  },

uploadPettyCashEvidence: async (transactionId: number, payload: UploadPettyCashEvidenceDto): Promise<PettyCashEvidenceAttachmentDto> => {
    return request<PettyCashEvidenceAttachmentDto>(`/petty-cash/transactions/${transactionId}/evidences`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPettyCashEvidences: async (transactionId: number, companyId?: number): Promise<PettyCashEvidenceAttachmentDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashEvidenceAttachmentDto[]>(`/petty-cash/transactions/${transactionId}/evidences${q}`);
  },

getPendingReplenishments: async (companyId?: number): Promise<PettyCashReplenishmentResponseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashReplenishmentResponseDto[]>(`/petty-cash/replenishments/pending-authorization${q}`);
  },

getHumanResourcesSummary: async (companyId?: number): Promise<HumanResourcesDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<HumanResourcesDashboardSummaryDto>(`/human-resources/summary${q}`);
  },

getVacationBalances: async (companyId?: number, page?: number, pageSize?: number): Promise<{ items: EmployeeVacationBalanceResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (companyId) q.append('companyId', companyId.toString());
    if (page) q.append('page', page.toString());
    if (pageSize) q.append('pageSize', pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: EmployeeVacationBalanceResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/human-resources/vacation-balances${query}`);
  },

getVacationBalanceById: async (id: number, companyId?: number): Promise<EmployeeVacationBalanceResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeVacationBalanceResponseDto>(`/human-resources/vacation-balances/${id}${q}`);
  },

createOrUpdateVacationBalance: async (payload: CreateEmployeeVacationBalanceDto): Promise<EmployeeVacationBalanceResponseDto> => {
    return request<EmployeeVacationBalanceResponseDto>('/human-resources/vacation-balances', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getVacationRequests: async (filter: VacationRequestFilterDto): Promise<{ items: EmployeeVacationRequestResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (filter.companyId) q.append('companyId', filter.companyId.toString());
    if (filter.employeeId) q.append('employeeId', filter.employeeId.toString());
    if (filter.status) q.append('status', filter.status);
    if (filter.searchTerm) q.append('searchTerm', filter.searchTerm);
    if (filter.page) q.append('page', filter.page.toString());
    if (filter.pageSize) q.append('pageSize', filter.pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: EmployeeVacationRequestResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/human-resources/vacation-requests${query}`);
  },

submitVacationRequest: async (payload: SubmitVacationRequestDto): Promise<EmployeeVacationRequestResponseDto> => {
    return request<EmployeeVacationRequestResponseDto>('/human-resources/vacation-requests', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

approveVacationRequest: async (payload: ApproveVacationRequestDto, companyId?: number): Promise<EmployeeVacationRequestResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeVacationRequestResponseDto>(`/human-resources/vacation-requests/${payload.requestId}/approve${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getLaborIncidents: async (filter: LaborIncidentFilterDto): Promise<{ items: EmployeeLaborIncidentResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (filter.companyId) q.append('companyId', filter.companyId.toString());
    if (filter.employeeId) q.append('employeeId', filter.employeeId.toString());
    if (filter.incidentType) q.append('incidentType', filter.incidentType);
    if (filter.status) q.append('status', filter.status);
    if (filter.searchTerm) q.append('searchTerm', filter.searchTerm);
    if (filter.startDate) q.append('startDate', filter.startDate);
    if (filter.endDate) q.append('endDate', filter.endDate);
    if (filter.page) q.append('page', filter.page.toString());
    if (filter.pageSize) q.append('pageSize', filter.pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: EmployeeLaborIncidentResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/human-resources/labor-incidents${query}`);
  },

registerLaborIncident: async (payload: RegisterLaborIncidentDto): Promise<EmployeeLaborIncidentResponseDto> => {
    return request<EmployeeLaborIncidentResponseDto>('/human-resources/labor-incidents', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeLaborIncident: async (payload: AuthorizeLaborIncidentDto, companyId?: number): Promise<EmployeeLaborIncidentResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeLaborIncidentResponseDto>(`/human-resources/labor-incidents/${payload.incidentId}/authorize${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getMedicalDisabilities: async (companyId?: number, page?: number, pageSize?: number): Promise<{ items: EmployeeMedicalDisabilityResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (companyId) q.append('companyId', companyId.toString());
    if (page) q.append('page', page.toString());
    if (pageSize) q.append('pageSize', pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: EmployeeMedicalDisabilityResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/human-resources/medical-disabilities${query}`);
  },

registerMedicalDisability: async (payload: RegisterMedicalDisabilityDto): Promise<EmployeeMedicalDisabilityResponseDto> => {
    return request<EmployeeMedicalDisabilityResponseDto>('/human-resources/medical-disabilities', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
