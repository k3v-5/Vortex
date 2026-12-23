// Vortex ERP - API methodsPart23
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { CourseAttachmentEvidenceDto, CreateCourseAttachmentEvidenceRequest, CreateEmployeeSocialSecurityProfileRequest, CreateFonacotRetentionCreditRequest, CreateImssMedicalDisabilityRequest, CreateInfonavitLoanRetentionRequest, CreateSocialSecurityMovementRequest, CreateToolEquipmentAssignmentRequest, CreateToolEquipmentCategoryRequest, CreateToolEquipmentItemRequest, CustodyTransferHistoryDto, EmployeeSocialSecurityProfileDto, FonacotRetentionCreditDto, GenerateSocialSecurityTaxReportRequest, ImssMedicalDisabilityDto, InfonavitLoanRetentionDto, PagedResult, ReturnToolEquipmentAssignmentRequest, SocialSecurityMetricsSummaryDto, SocialSecurityMovementDto, SocialSecurityTaxReportDto, ToolEquipmentAssignmentDto, ToolEquipmentCategoryDto, ToolEquipmentItemDto, TransferCustodyRequest, TransmitMovementIdseRequest, UpdateEmployeeSocialSecurityProfileRequest, UpdateToolEquipmentCategoryRequest, UpdateToolEquipmentItemRequest } from '../../types/modular-engine';

export const methodsPart23 = {
getCourseAttachments: async (courseId?: number, companyId?: number): Promise<CourseAttachmentEvidenceDto[]> => {
    const params = new URLSearchParams();
    if (courseId) params.append('courseId', courseId.toString());
    if (companyId) params.append('companyId', companyId.toString());
    const qs = params.toString();
    return request<CourseAttachmentEvidenceDto[]>(`/employee-training/attachments${qs ? `?${qs}` : ''}`);
  },

addCourseAttachment: async (payload: CreateCourseAttachmentEvidenceRequest): Promise<CourseAttachmentEvidenceDto> => {
    const ext = payload.fileName?.includes('.') ? payload.fileName.split('.').pop() || 'pdf' : 'pdf';
    return request<CourseAttachmentEvidenceDto>(`/employee-training/courses/${payload.trainingCourseId}/attachments`, {
      method: 'POST',
      body: JSON.stringify({
        trainingCourseId: payload.trainingCourseId,
        employeeId: payload.employeeId ?? null,
        attachmentName: payload.documentTitle || payload.fileName,
        documentType: String(payload.evidenceType || 'DOCUMENTO'),
        fileExtension: ext,
        contentType: payload.contentType || 'application/pdf',
        storagePathOrBlobToken: payload.storageFilePath || payload.fileName,
        fileSizeBytes: payload.fileSizeBytes || 0,
        remarks: payload.uploadedByUserId || '',
        companyId: payload.companyId,
      }),
    });
  },

getSocialSecurityMetrics: async (companyId?: number): Promise<SocialSecurityMetricsSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SocialSecurityMetricsSummaryDto>(`/employee-social-security/metrics${q}`);
  },

getSocialSecurityProfiles: async (companyId?: number, status?: number): Promise<EmployeeSocialSecurityProfileDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (status !== undefined) params.append('status', status.toString());
    const qs = params.toString();
    return request<EmployeeSocialSecurityProfileDto[]>(`/employee-social-security/profiles${qs ? `?${qs}` : ''}`);
  },

getSocialSecurityProfileByEmployeeId: async (employeeId: number, companyId?: number): Promise<EmployeeSocialSecurityProfileDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSocialSecurityProfileDto>(`/employee-social-security/profiles/${employeeId}${q}`);
  },

createSocialSecurityProfile: async (payload: CreateEmployeeSocialSecurityProfileRequest): Promise<EmployeeSocialSecurityProfileDto> => {
    return request<EmployeeSocialSecurityProfileDto>('/employee-social-security/profiles', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateSocialSecurityProfile: async (id: number, payload: UpdateEmployeeSocialSecurityProfileRequest, companyId?: number): Promise<EmployeeSocialSecurityProfileDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSocialSecurityProfileDto>(`/employee-social-security/profiles/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getSocialSecurityMovements: async (companyId?: number, status?: number): Promise<SocialSecurityMovementDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (status !== undefined) params.append('status', status.toString());
    const qs = params.toString();
    return request<SocialSecurityMovementDto[]>(`/employee-social-security/movements${qs ? `?${qs}` : ''}`);
  },

registerSocialSecurityMovement: async (payload: CreateSocialSecurityMovementRequest): Promise<SocialSecurityMovementDto> => {
    return request<SocialSecurityMovementDto>('/employee-social-security/movements', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

transmitMovementIdse: async (id: number, payload: TransmitMovementIdseRequest, companyId?: number): Promise<SocialSecurityMovementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SocialSecurityMovementDto>(`/employee-social-security/movements/${id}/transmit-idse${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSocialSecurityDisabilities: async (companyId?: number, employeeId?: number): Promise<ImssMedicalDisabilityDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (employeeId) params.append('employeeId', employeeId.toString());
    const qs = params.toString();
    return request<ImssMedicalDisabilityDto[]>(`/employee-social-security/disabilities${qs ? `?${qs}` : ''}`);
  },

registerSocialSecurityDisability: async (payload: CreateImssMedicalDisabilityRequest): Promise<ImssMedicalDisabilityDto> => {
    return request<ImssMedicalDisabilityDto>('/employee-social-security/disabilities', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getInfonavitRetentions: async (companyId?: number, employeeId?: number): Promise<InfonavitLoanRetentionDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (employeeId) params.append('employeeId', employeeId.toString());
    const qs = params.toString();
    return request<InfonavitLoanRetentionDto[]>(`/employee-social-security/infonavit${qs ? `?${qs}` : ''}`);
  },

registerInfonavitRetention: async (payload: CreateInfonavitLoanRetentionRequest): Promise<InfonavitLoanRetentionDto> => {
    return request<InfonavitLoanRetentionDto>('/employee-social-security/infonavit', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getFonacotCredits: async (companyId?: number, employeeId?: number): Promise<FonacotRetentionCreditDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (employeeId) params.append('employeeId', employeeId.toString());
    const qs = params.toString();
    return request<FonacotRetentionCreditDto[]>(`/employee-social-security/fonacot${qs ? `?${qs}` : ''}`);
  },

registerFonacotCredit: async (payload: CreateFonacotRetentionCreditRequest): Promise<FonacotRetentionCreditDto> => {
    return request<FonacotRetentionCreditDto>('/employee-social-security/fonacot', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSocialSecurityTaxReports: async (companyId?: number, fiscalYear?: number): Promise<SocialSecurityTaxReportDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (fiscalYear) params.append('fiscalYear', fiscalYear.toString());
    const qs = params.toString();
    return request<SocialSecurityTaxReportDto[]>(`/employee-social-security/tax-reports${qs ? `?${qs}` : ''}`);
  },

generateSocialSecurityTaxReport: async (payload: GenerateSocialSecurityTaxReportRequest): Promise<SocialSecurityTaxReportDto> => {
    return request<SocialSecurityTaxReportDto>('/employee-social-security/tax-reports', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getToolEquipmentCategories: async (companyId: number): Promise<ToolEquipmentCategoryDto[]> => {
    return request<ToolEquipmentCategoryDto[]>(`/employee-tool-equipment/categories?companyId=${companyId}`);
  },

createToolEquipmentCategory: async (payload: CreateToolEquipmentCategoryRequest): Promise<ToolEquipmentCategoryDto> => {
    return request<ToolEquipmentCategoryDto>('/employee-tool-equipment/categories', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateToolEquipmentCategory: async (id: number, payload: UpdateToolEquipmentCategoryRequest): Promise<ToolEquipmentCategoryDto> => {
    return request<ToolEquipmentCategoryDto>(`/employee-tool-equipment/categories/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getToolEquipmentItems: async (
    companyId: number,
    categoryId?: number,
    status?: number,
    searchTerm?: string,
    pageNumber = 1,
    pageSize = 20
  ): Promise<PagedResult<ToolEquipmentItemDto>> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (categoryId) params.append('categoryId', categoryId.toString());
    if (status !== undefined) params.append('status', status.toString());
    if (searchTerm) params.append('searchTerm', searchTerm);
    params.append('pageNumber', pageNumber.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<ToolEquipmentItemDto>>(`/employee-tool-equipment/items?${params.toString()}`);
  },

createToolEquipmentItem: async (payload: CreateToolEquipmentItemRequest): Promise<ToolEquipmentItemDto> => {
    return request<ToolEquipmentItemDto>('/employee-tool-equipment/items', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateToolEquipmentItem: async (id: number, payload: UpdateToolEquipmentItemRequest): Promise<ToolEquipmentItemDto> => {
    return request<ToolEquipmentItemDto>(`/employee-tool-equipment/items/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getToolEquipmentAssignments: async (
    companyId: number,
    employeeId?: number,
    unitId?: number,
    status?: number,
    searchTerm?: string,
    pageNumber = 1,
    pageSize = 20
  ): Promise<PagedResult<ToolEquipmentAssignmentDto>> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (employeeId) params.append('employeeId', employeeId.toString());
    if (unitId) params.append('unitId', unitId.toString());
    if (status !== undefined) params.append('status', status.toString());
    if (searchTerm) params.append('searchTerm', searchTerm);
    params.append('pageNumber', pageNumber.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<ToolEquipmentAssignmentDto>>(`/employee-tool-equipment/assignments?${params.toString()}`);
  },

getToolEquipmentAssignmentById: async (id: number, companyId: number): Promise<ToolEquipmentAssignmentDto> => {
    return request<ToolEquipmentAssignmentDto>(`/employee-tool-equipment/assignments/${id}?companyId=${companyId}`);
  },

createToolEquipmentAssignment: async (payload: CreateToolEquipmentAssignmentRequest): Promise<ToolEquipmentAssignmentDto> => {
    return request<ToolEquipmentAssignmentDto>('/employee-tool-equipment/assignments', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

returnToolEquipmentAssignment: async (id: number, payload: ReturnToolEquipmentAssignmentRequest): Promise<ToolEquipmentAssignmentDto> => {
    return request<ToolEquipmentAssignmentDto>(`/employee-tool-equipment/assignments/${id}/return`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

transferCustody: async (id: number, payload: TransferCustodyRequest): Promise<ToolEquipmentAssignmentDto> => {
    return request<ToolEquipmentAssignmentDto>(`/employee-tool-equipment/assignments/${id}/transfer`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTransferHistory: async (id: number, companyId: number): Promise<CustodyTransferHistoryDto[]> => {
    return request<CustodyTransferHistoryDto[]>(`/employee-tool-equipment/assignments/${id}/history?companyId=${companyId}`);
  },
};
