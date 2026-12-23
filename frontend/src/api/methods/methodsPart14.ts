// Vortex ERP - API methodsPart14
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddMedicalExamCriterionDto, AuthorizeDisabilityDto, CancelFirstMilePickupDto, CompletePickupOrderDto, CreateConsultationPrescriptionDto, CreateCrossDockHubConsolidationDto, CreateDriverMedicalExamDto, CreateDrugAlcoholTestDto, CreateFatigueAssessmentDto, CreateFirstMilePickupOrderDto, CreateOccupationalDisabilityDto, CreatePickupZoneTariffAgreementDto, CrossDockHubConsolidationDto, DisabilityStatus, DriverFatigueAssessmentNOM087Dto, DriverMedicalExamDto, DrugAlcoholTestRecordDto, DrugTestResultStatus, FirstMilePickupOrderDto, MedicalFitnessStatus, Nom087FatigueStatus, OccupationalConsultationPrescriptionDto, OccupationalDisabilityRecordDto, OccupationalHealthSummaryDto, PagedResult, PickupDeliveryIncidentRecordDto, PickupZoneTariffAgreementDto, ReportPickupIncidentDto, UpdateCrossDockStatusDto } from '../../types/modular-engine';

export const methodsPart14 = {
getFirstMilePickupOrders: async (params?: {
    companyId?: number;
    status?: string;
    search?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<FirstMilePickupOrderDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    if (params?.search) q.set('search', params.search);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<FirstMilePickupOrderDto>>(`/first-mile-pickups/orders${query}`);
  },

getFirstMilePickupOrderById: async (id: number, companyId?: number): Promise<FirstMilePickupOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FirstMilePickupOrderDto>(`/first-mile-pickups/orders/${id}${q}`);
  },

createFirstMilePickupOrder: async (payload: CreateFirstMilePickupOrderDto): Promise<FirstMilePickupOrderDto> => {
    return request<FirstMilePickupOrderDto>('/first-mile-pickups/orders', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

scanPackageAtPickup: async (packageId: number, companyId?: number, scannedByUser?: string): Promise<FirstMilePickupOrderDto> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (scannedByUser) q.set('scannedByUser', scannedByUser);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<FirstMilePickupOrderDto>(`/first-mile-pickups/packages/${packageId}/scan${query}`, {
      method: 'POST',
    });
  },

completeFirstMilePickupOrder: async (id: number, payload: CompletePickupOrderDto, companyId?: number): Promise<FirstMilePickupOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FirstMilePickupOrderDto>(`/first-mile-pickups/orders/${id}/complete${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

cancelFirstMilePickupOrder: async (id: number, payload: CancelFirstMilePickupDto, companyId?: number): Promise<FirstMilePickupOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FirstMilePickupOrderDto>(`/first-mile-pickups/orders/${id}/cancel${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCrossDockManifests: async (params?: {
    companyId?: number;
    status?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<CrossDockHubConsolidationDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<CrossDockHubConsolidationDto>>(`/first-mile-pickups/cross-dock-manifests${query}`);
  },

createCrossDockManifest: async (payload: CreateCrossDockHubConsolidationDto): Promise<CrossDockHubConsolidationDto> => {
    return request<CrossDockHubConsolidationDto>('/first-mile-pickups/cross-dock-manifests', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateCrossDockStatus: async (id: number, payload: UpdateCrossDockStatusDto, companyId?: number): Promise<CrossDockHubConsolidationDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CrossDockHubConsolidationDto>(`/first-mile-pickups/cross-dock-manifests/${id}/update-status${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reportPickupIncident: async (payload: ReportPickupIncidentDto, companyId?: number): Promise<PickupDeliveryIncidentRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PickupDeliveryIncidentRecordDto>(`/first-mile-pickups/incidents${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPickupTariffAgreements: async (params?: {
    companyId?: number;
    search?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<PickupZoneTariffAgreementDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.search) q.set('search', params.search);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<PickupZoneTariffAgreementDto>>(`/first-mile-pickups/tariff-agreements${query}`);
  },

createPickupTariffAgreement: async (payload: CreatePickupZoneTariffAgreementDto): Promise<PickupZoneTariffAgreementDto> => {
    return request<PickupZoneTariffAgreementDto>('/first-mile-pickups/tariff-agreements', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getOccupationalHealthSummary: async (companyId?: number): Promise<OccupationalHealthSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<OccupationalHealthSummaryDto>(`/occupational-health/summary${q}`);
  },

getDriverMedicalExams: async (params?: {
    companyId?: number;
    filter?: string;
    status?: MedicalFitnessStatus;
  }): Promise<DriverMedicalExamDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.filter) q.set('filter', params.filter);
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<DriverMedicalExamDto[]>(`/occupational-health/medical-exams${query}`);
  },

getDriverMedicalExamById: async (id: number): Promise<DriverMedicalExamDto> => {
    return request<DriverMedicalExamDto>(`/occupational-health/medical-exams/${id}`);
  },

createDriverMedicalExam: async (payload: CreateDriverMedicalExamDto): Promise<DriverMedicalExamDto> => {
    return request<DriverMedicalExamDto>('/occupational-health/medical-exams', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addMedicalExamCriterion: async (examId: number, payload: AddMedicalExamCriterionDto): Promise<DriverMedicalExamDto> => {
    return request<DriverMedicalExamDto>(`/occupational-health/medical-exams/${examId}/criteria`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getDrugAlcoholTests: async (params?: {
    companyId?: number;
    filter?: string;
    status?: DrugTestResultStatus;
  }): Promise<DrugAlcoholTestRecordDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.filter) q.set('filter', params.filter);
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<DrugAlcoholTestRecordDto[]>(`/occupational-health/drug-alcohol-tests${query}`);
  },

createDrugAlcoholTest: async (payload: CreateDrugAlcoholTestDto): Promise<DrugAlcoholTestRecordDto> => {
    return request<DrugAlcoholTestRecordDto>('/occupational-health/drug-alcohol-tests', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getOccupationalDisabilities: async (params?: {
    companyId?: number;
    filter?: string;
    status?: DisabilityStatus;
  }): Promise<OccupationalDisabilityRecordDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.filter) q.set('filter', params.filter);
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<OccupationalDisabilityRecordDto[]>(`/occupational-health/disabilities${query}`);
  },

createOccupationalDisability: async (payload: CreateOccupationalDisabilityDto): Promise<OccupationalDisabilityRecordDto> => {
    return request<OccupationalDisabilityRecordDto>('/occupational-health/disabilities', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeOccupationalDisability: async (id: number, payload: AuthorizeDisabilityDto): Promise<OccupationalDisabilityRecordDto> => {
    return request<OccupationalDisabilityRecordDto>(`/occupational-health/disabilities/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getFatigueAssessments: async (params?: {
    companyId?: number;
    filter?: string;
    status?: Nom087FatigueStatus;
  }): Promise<DriverFatigueAssessmentNOM087Dto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.filter) q.set('filter', params.filter);
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<DriverFatigueAssessmentNOM087Dto[]>(`/occupational-health/fatigue-assessments${query}`);
  },

createFatigueAssessment: async (payload: CreateFatigueAssessmentDto): Promise<DriverFatigueAssessmentNOM087Dto> => {
    return request<DriverFatigueAssessmentNOM087Dto>('/occupational-health/fatigue-assessments', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getOccupationalPrescriptions: async (params?: {
    companyId?: number;
    filter?: string;
  }): Promise<OccupationalConsultationPrescriptionDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.filter) q.set('filter', params.filter);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<OccupationalConsultationPrescriptionDto[]>(`/occupational-health/prescriptions${query}`);
  },

createOccupationalPrescription: async (payload: CreateConsultationPrescriptionDto): Promise<OccupationalConsultationPrescriptionDto> => {
    return request<OccupationalConsultationPrescriptionDto>('/occupational-health/prescriptions', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
