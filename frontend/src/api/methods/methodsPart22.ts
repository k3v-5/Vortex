// Vortex ERP - API methodsPart22
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { ApproveCateringSettlementDto, CateringVendorSettlementResponseDto, CourseCertificationDto, CourseEnrollmentDto, CreateCourseEnrollmentRequest, CreateEmployeeTrainingProfileRequest, CreateTrainingCourseRequest, CreateTrainingModuleSessionRequest, CreateUniformIssuanceOrderRequest, CreateUniformPpeItemRequest, CreateUniformReturnRecordRequest, EmployeeTrainingProfileDto, EmployeeUniformProfileDto, IssueDc3CertificateRequest, RecordCourseAttendanceAndScoreRequest, ReleaseEmployeeToRouteRequest, SaveEmployeeUniformProfileRequest, TrainingCourseDto, TrainingMetricsSummaryDto, TrainingModuleSessionDto, UniformInventoryItemDto, UniformIssuanceOrderDto, UniformMetricsSummaryDto, UniformPayrollChargeReportDto, UniformPpeItemDto, UniformReturnRecordDto, UpdateTrainingCourseRequest, UpdateUniformPpeItemRequest } from '../../types/modular-engine';

export const methodsPart22 = {
approveCateringSettlement: async (id: number, payload: ApproveCateringSettlementDto, companyId?: number): Promise<CateringVendorSettlementResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CateringVendorSettlementResponseDto>(`/employee-dining/settlements/${id}/approve${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getCateringSettlements: async (companyId?: number, year?: number): Promise<CateringVendorSettlementResponseDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (year) params.append('year', year.toString());
    const qs = params.toString();
    return request<CateringVendorSettlementResponseDto[]>(`/employee-dining/settlements${qs ? `?${qs}` : ''}`);
  },

getUniformMetrics: async (companyId?: number): Promise<UniformMetricsSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<UniformMetricsSummaryDto>(`/employee-uniforms/metrics${q}`);
  },

getUniformPpeItems: async (companyId?: number, category?: string, activeOnly: boolean = false): Promise<UniformPpeItemDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (category) params.append('category', category);
    if (activeOnly) params.append('activeOnly', 'true');
    const qs = params.toString();
    return request<UniformPpeItemDto[]>(`/employee-uniforms/items${qs ? `?${qs}` : ''}`);
  },

createUniformPpeItem: async (payload: CreateUniformPpeItemRequest): Promise<UniformPpeItemDto> => {
    return request<UniformPpeItemDto>('/employee-uniforms/items', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateUniformPpeItem: async (id: number, payload: UpdateUniformPpeItemRequest, companyId?: number): Promise<UniformPpeItemDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<UniformPpeItemDto>(`/employee-uniforms/items/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

deleteUniformPpeItem: async (id: number, companyId?: number): Promise<boolean> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<boolean>(`/employee-uniforms/items/${id}${q}`, {
      method: 'DELETE',
    });
  },

getEmployeeUniformProfiles: async (companyId?: number, department?: string): Promise<EmployeeUniformProfileDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (department) params.append('department', department);
    const qs = params.toString();
    return request<EmployeeUniformProfileDto[]>(`/employee-uniforms/profiles${qs ? `?${qs}` : ''}`);
  },

getEmployeeUniformProfileByEmployeeId: async (employeeId: number, companyId?: number): Promise<EmployeeUniformProfileDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeUniformProfileDto>(`/employee-uniforms/profiles/employee/${employeeId}${q}`);
  },

saveEmployeeUniformProfile: async (payload: SaveEmployeeUniformProfileRequest): Promise<EmployeeUniformProfileDto> => {
    return request<EmployeeUniformProfileDto>('/employee-uniforms/profiles', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getUniformIssuanceOrders: async (companyId?: number, employeeId?: number, status?: string): Promise<UniformIssuanceOrderDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (employeeId) params.append('employeeId', employeeId.toString());
    if (status) params.append('status', status);
    const qs = params.toString();
    return request<UniformIssuanceOrderDto[]>(`/employee-uniforms/orders${qs ? `?${qs}` : ''}`);
  },

getUniformIssuanceOrderById: async (id: number, companyId?: number): Promise<UniformIssuanceOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<UniformIssuanceOrderDto>(`/employee-uniforms/orders/${id}${q}`);
  },

createUniformIssuanceOrder: async (payload: CreateUniformIssuanceOrderRequest): Promise<UniformIssuanceOrderDto> => {
    return request<UniformIssuanceOrderDto>('/employee-uniforms/orders', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getUniformReturnRecords: async (companyId?: number, employeeId?: number): Promise<UniformReturnRecordDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (employeeId) params.append('employeeId', employeeId.toString());
    const qs = params.toString();
    return request<UniformReturnRecordDto[]>(`/employee-uniforms/returns${qs ? `?${qs}` : ''}`);
  },

createUniformReturnRecord: async (payload: CreateUniformReturnRecordRequest): Promise<UniformReturnRecordDto> => {
    return request<UniformReturnRecordDto>('/employee-uniforms/returns', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getUniformInventory: async (companyId?: number, onlyLowStock: boolean = false): Promise<UniformInventoryItemDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (onlyLowStock) params.append('onlyLowStock', 'true');
    const qs = params.toString();
    return request<UniformInventoryItemDto[]>(`/employee-uniforms/inventory${qs ? `?${qs}` : ''}`);
  },

getUniformPayrollCharges: async (companyId?: number): Promise<UniformPayrollChargeReportDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<UniformPayrollChargeReportDto[]>(`/employee-uniforms/payroll-charges${q}`);
  },

getTrainingMetrics: async (companyId?: number): Promise<TrainingMetricsSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TrainingMetricsSummaryDto>(`/employee-training/metrics${q}`);
  },

getTrainingCourses: async (companyId?: number, status?: string): Promise<TrainingCourseDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (status) params.append('status', status);
    const qs = params.toString();
    return request<TrainingCourseDto[]>(`/employee-training/courses${qs ? `?${qs}` : ''}`);
  },

getTrainingCourseById: async (id: number, companyId?: number): Promise<TrainingCourseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TrainingCourseDto>(`/employee-training/courses/${id}${q}`);
  },

createTrainingCourse: async (payload: CreateTrainingCourseRequest): Promise<TrainingCourseDto> => {
    return request<TrainingCourseDto>('/employee-training/courses', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateTrainingCourse: async (id: number, payload: UpdateTrainingCourseRequest, companyId?: number): Promise<TrainingCourseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TrainingCourseDto>(`/employee-training/courses/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

deleteTrainingCourse: async (id: number, companyId?: number): Promise<boolean> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<boolean>(`/employee-training/courses/${id}${q}`, {
      method: 'DELETE',
    });
  },

getCourseSessions: async (courseId: number, companyId?: number): Promise<TrainingModuleSessionDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TrainingModuleSessionDto[]>(`/employee-training/courses/${courseId}/sessions${q}`);
  },

addCourseSession: async (payload: CreateTrainingModuleSessionRequest): Promise<TrainingModuleSessionDto> => {
    return request<TrainingModuleSessionDto>(`/employee-training/courses/${payload.trainingCourseId}/sessions`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCourseEnrollments: async (courseId: number, companyId?: number): Promise<CourseEnrollmentDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CourseEnrollmentDto[]>(`/employee-training/courses/${courseId}/enrollments${q}`);
  },

getEnrollmentsByEmployee: async (employeeId: number, companyId?: number): Promise<CourseEnrollmentDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CourseEnrollmentDto[]>(`/employee-training/enrollments/employee/${employeeId}${q}`);
  },

enrollEmployee: async (payload: CreateCourseEnrollmentRequest): Promise<CourseEnrollmentDto> => {
    return request<CourseEnrollmentDto>('/employee-training/enrollments', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

recordCourseAttendanceAndScore: async (payload: RecordCourseAttendanceAndScoreRequest, companyId?: number): Promise<CourseEnrollmentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CourseEnrollmentDto>(`/employee-training/enrollments/${payload.enrollmentId}/attendance-score${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getCourseCertifications: async (companyId?: number, employeeId?: number): Promise<CourseCertificationDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (employeeId) params.append('employeeId', employeeId.toString());
    const qs = params.toString();
    return request<CourseCertificationDto[]>(`/employee-training/certificaciones${qs ? `?${qs}` : ''}`);
  },

issueDc3Certificate: async (payload: IssueDc3CertificateRequest): Promise<CourseCertificationDto> => {
    return request<CourseCertificationDto>('/employee-training/certificaciones/issue-dc3', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTrainingProfiles: async (companyId?: number, programType?: string): Promise<EmployeeTrainingProfileDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (programType) params.append('programType', programType);
    const qs = params.toString();
    return request<EmployeeTrainingProfileDto[]>(`/employee-training/profiles${qs ? `?${qs}` : ''}`);
  },

getTrainingProfileByEmployeeId: async (employeeId: number, companyId?: number): Promise<EmployeeTrainingProfileDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeTrainingProfileDto>(`/employee-training/profiles/employee/${employeeId}${q}`);
  },

saveTrainingProfile: async (payload: CreateEmployeeTrainingProfileRequest): Promise<EmployeeTrainingProfileDto> => {
    return request<EmployeeTrainingProfileDto>('/employee-training/profiles', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

releaseEmployeeToRoute: async (payload: ReleaseEmployeeToRouteRequest, companyId?: number): Promise<EmployeeTrainingProfileDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeTrainingProfileDto>(`/employee-training/profiles/${payload.employeeTrainingProfileId}/release-to-route${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
