// Vortex ERP - API domainsPart21
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { CreateDigitalAttachmentRequest, CreateIsoQualityDocumentRequest, CreatePersonnelChecklistRequest, CreateRetentionPolicyRequest, CreateTripDocumentRequest, DigitalAttachmentDto, DispatchAuditEvaluationDto, IsoDocumentTypeDto, IsoHierarchyDto, IsoQualityDocumentDto, IsoQualityKpisDto, IsoRetentionPolicyDto, IsoUncontrolledCopyDto, IssueUncontrolledCopyRequest, PersonnelChecklistDto, PersonnelChecklistItemDto, TripDocumentDto, ValidateTripDocumentRequest } from '../../types/modular-engine';

export const domainsPart21 = {
qualityDocuments: {
    getKpis: async (companyId?: number): Promise<IsoQualityKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<IsoQualityKpisDto>(`/quality-documents/kpis${q}`);
    },

    getDocuments: async (companyId?: number, status?: string, search?: string): Promise<IsoQualityDocumentDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (status) q.set('status', status);
      if (search) q.set('search', search);
      const queryStr = q.toString() ? `?${q.toString()}` : '';
      return request<IsoQualityDocumentDto[]>(`/quality-documents/documents${queryStr}`);
    },

    getDocumentById: async (id: number): Promise<IsoQualityDocumentDto> => {
      return request<IsoQualityDocumentDto>(`/quality-documents/documents/${id}`);
    },

    createDocument: async (payload: CreateIsoQualityDocumentRequest, companyId: number): Promise<IsoQualityDocumentDto> => {
      return request<IsoQualityDocumentDto>(`/quality-documents/documents?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reviseDocument: async (id: number, newRevision: number): Promise<IsoQualityDocumentDto> => {
      return request<IsoQualityDocumentDto>(`/quality-documents/documents/${id}/revise?newRevision=${newRevision}`, {
        method: 'POST',
      });
    },

    getRetentionPolicies: async (companyId?: number): Promise<IsoRetentionPolicyDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<IsoRetentionPolicyDto[]>(`/quality-documents/retention-policies${q}`);
    },

    createRetentionPolicy: async (payload: CreateRetentionPolicyRequest, companyId: number): Promise<IsoRetentionPolicyDto> => {
      return request<IsoRetentionPolicyDto>(`/quality-documents/retention-policies?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDocumentTypes: async (companyId?: number): Promise<IsoDocumentTypeDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<IsoDocumentTypeDto[]>(`/quality-documents/document-types${q}`);
    },

    getHierarchies: async (companyId?: number): Promise<IsoHierarchyDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<IsoHierarchyDto[]>(`/quality-documents/hierarchies${q}`);
    },

    getUncontrolledCopies: async (companyId?: number, isoDocumentId?: number): Promise<IsoUncontrolledCopyDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (isoDocumentId) q.set('isoDocumentId', String(isoDocumentId));
      const queryStr = q.toString() ? `?${q.toString()}` : '';
      return request<IsoUncontrolledCopyDto[]>(`/quality-documents/uncontrolled-copies${queryStr}`);
    },

    issueUncontrolledCopy: async (payload: IssueUncontrolledCopyRequest, companyId: number): Promise<IsoUncontrolledCopyDto> => {
      return request<IsoUncontrolledCopyDto>(`/quality-documents/uncontrolled-copies?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getChecklists: async (companyId?: number): Promise<PersonnelChecklistDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<PersonnelChecklistDto[]>(`/quality-documents/checklists${q}`);
    },

    createChecklist: async (payload: CreatePersonnelChecklistRequest, companyId: number): Promise<PersonnelChecklistDto> => {
      return request<PersonnelChecklistDto>(`/quality-documents/checklists?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getChecklistItems: async (companyId?: number, sectionId?: number): Promise<PersonnelChecklistItemDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (sectionId) q.set('sectionId', String(sectionId));
      const queryStr = q.toString() ? `?${q.toString()}` : '';
      return request<PersonnelChecklistItemDto[]>(`/quality-documents/checklist-items${queryStr}`);
    },

    getAttachments: async (entityType?: string, entityId?: string, companyId?: number): Promise<DigitalAttachmentDto[]> => {
      const q = new URLSearchParams();
      if (entityType) q.set('entityType', entityType);
      if (entityId) q.set('entityId', entityId);
      if (companyId) q.set('companyId', String(companyId));
      const queryStr = q.toString() ? `?${q.toString()}` : '';
      return request<DigitalAttachmentDto[]>(`/quality-documents/attachments${queryStr}`);
    },

    createAttachment: async (payload: CreateDigitalAttachmentRequest, companyId: number): Promise<DigitalAttachmentDto> => {
      return request<DigitalAttachmentDto>(`/quality-documents/attachments?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTripDocuments: async (tripId?: number, companyId?: number): Promise<TripDocumentDto[]> => {
      const q = new URLSearchParams();
      if (tripId) q.set('tripId', String(tripId));
      if (companyId) q.set('companyId', String(companyId));
      const queryStr = q.toString() ? `?${q.toString()}` : '';
      return request<TripDocumentDto[]>(`/quality-documents/trip-documents${queryStr}`);
    },

    createTripDocument: async (payload: CreateTripDocumentRequest, companyId: number): Promise<TripDocumentDto> => {
      return request<TripDocumentDto>(`/quality-documents/trip-documents?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    validateTripDocument: async (payload: ValidateTripDocumentRequest, companyId: number): Promise<TripDocumentDto> => {
      return request<TripDocumentDto>(`/quality-documents/trip-documents/validate?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    evaluateDispatchCompliance: async (tripId: number, isInternational: boolean, companyId: number): Promise<DispatchAuditEvaluationDto> => {
      return request<DispatchAuditEvaluationDto>(`/quality-documents/dispatch-compliance?tripId=${tripId}&isInternational=${isInternational}&companyId=${companyId}`);
    },
  },
};
