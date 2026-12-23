// Vortex ERP - API domainsPart61
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { PagedResult } from '../../types/modular-engine';

export const domainsPart61 = {
healthAndQuality: {
    getEvaluations: async (params?: { companyId?: number; workerId?: number; aptitudeStatus?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.workerId) q.set('workerId', params.workerId.toString());
      if (params?.aptitudeStatus) q.set('aptitudeStatus', params.aptitudeStatus.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<import('../../types/modular-engine').WorkerClinicalHistoryDto>>(`/occupational-health-quality/evaluations${query}`);
    },
    getEvaluationById: async (id: number) => {
      return request<import('../../types/modular-engine').WorkerClinicalHistoryDto>(`/occupational-health-quality/evaluations/${id}`);
    },
    registerEvaluation: async (payload: import('../../types/modular-engine').CreateWorkerClinicalHistoryPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerClinicalHistoryDto>(`/occupational-health-quality/evaluations${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPrescriptionsByHistoryId: async (id: number) => {
      return request<import('../../types/modular-engine').WorkerMedicalPrescriptionDto[]>(`/occupational-health-quality/evaluations/${id}/prescriptions`);
    },
    issuePrescription: async (payload: import('../../types/modular-engine').CreateWorkerPrescriptionPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerMedicalPrescriptionDto>(`/occupational-health-quality/prescriptions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCourses: async (params?: { companyId?: number; filter?: string; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.filter) q.set('filter', params.filter);
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<import('../../types/modular-engine').WorkerTrainingCourseDto>>(`/occupational-health-quality/courses${query}`);
    },
    getCourseById: async (id: number) => {
      return request<import('../../types/modular-engine').WorkerTrainingCourseDto>(`/occupational-health-quality/courses/${id}`);
    },
    createCourse: async (payload: import('../../types/modular-engine').CreateWorkforceTrainingCoursePayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerTrainingCourseDto>(`/occupational-health-quality/courses${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    enrollWorker: async (payload: import('../../types/modular-engine').EnrollWorkerInCoursePayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerTrainingEnrollmentDto>(`/occupational-health-quality/courses/enroll${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    gradeEnrollment: async (payload: import('../../types/modular-engine').GradeCourseEnrollmentPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerTrainingEnrollmentDto>(`/occupational-health-quality/courses/grade${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRequisitions: async (params?: { companyId?: number; status?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.status) q.set('status', params.status.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<import('../../types/modular-engine').WorkerStaffingRequisitionDto>>(`/occupational-health-quality/requisitions${query}`);
    },
    createRequisition: async (payload: import('../../types/modular-engine').CreateStaffingRequisitionPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerStaffingRequisitionDto>(`/occupational-health-quality/requisitions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAssignments: async (params?: { companyId?: number; areaType?: string; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.areaType) q.set('areaType', params.areaType);
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<import('../../types/modular-engine').WorkerStaffingAssignmentDto>>(`/occupational-health-quality/assignments${query}`);
    },
    assignWorker: async (payload: import('../../types/modular-engine').AssignWorkerToAreaPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerStaffingAssignmentDto>(`/occupational-health-quality/assignments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAgreements: async (params?: { companyId?: number; workerId?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.workerId) q.set('workerId', params.workerId.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<import('../../types/modular-engine').WorkerIncidentAgreementDto>>(`/occupational-health-quality/agreements${query}`);
    },
    registerAgreement: async (payload: import('../../types/modular-engine').RegisterIncidentAgreementPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerIncidentAgreementDto>(`/occupational-health-quality/agreements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLookups: async (categoryGroup: string, companyId?: number) => {
      const q = new URLSearchParams();
      q.set('categoryGroup', categoryGroup);
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').HealthAndQualityLookupItemDto[]>(`/occupational-health-quality/lookups?${q.toString()}`);
    },
    createLookup: async (payload: { companyId: number; categoryGroup: string; code: string; name: string; description: string; parentId?: number | null; isRevisionCheck: boolean }, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').HealthAndQualityLookupItemDto>(`/occupational-health-quality/lookups${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getKpiSummary: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').HealthAndQualityKpiSummaryDto>(`/occupational-health-quality/kpis${q}`);
    },
  },
};
