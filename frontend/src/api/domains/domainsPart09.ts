// Vortex ERP - API domainsPart09
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddDamageEvidencePhotoRequest, AiagDamageEvidenceAttachmentDto, ApproveDamageClaimQualityRequest, AssessDriverDamageLiabilityRequest, AutomotiveAiagDamageClaimDto, BatchUpdateVinDealershipRequest, CarHaulerCarrierDto, CarHaulerLoadingAssignmentDto, CarHaulerStowagePositionDto, CompleteVinDeliveryRequest, CreateAiagDamageClaimRequest, CreateCarHaulerCarrierRequest, CreateCarHaulerLoadingAssignmentRequest, CreateVehicleVinMasterRequest, CreateVinDeliveryPreManifestRequest, FinishedVehicleKpisDto, PagedResult, StowVinInCarrierRequest, UnstowVinFromCarrierRequest, UpdateVinDealershipDestinationRequest, VehicleVinMasterDto, VinDeliveryPreManifestDto } from '../../types/modular-engine';

export const domainsPart09 = {
carHauler: {
    getCarriersPaged: async (params?: { page?: number; pageSize?: number; search?: string; status?: string }): Promise<PagedResult<CarHaulerCarrierDto>> => {
      const q = new URLSearchParams();
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.search) q.set('search', params.search);
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<CarHaulerCarrierDto>>(`/car-hauler/carriers${query}`);
    },

    getCarrierById: async (id: number): Promise<CarHaulerCarrierDto> => {
      return request<CarHaulerCarrierDto>(`/car-hauler/carriers/${id}`);
    },

    createCarrier: async (payload: CreateCarHaulerCarrierRequest): Promise<CarHaulerCarrierDto> => {
      return request<CarHaulerCarrierDto>('/car-hauler/carriers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getVinsPaged: async (params?: { page?: number; pageSize?: number; search?: string; status?: string; dealershipId?: number; pendingInvoice?: boolean }): Promise<PagedResult<VehicleVinMasterDto>> => {
      const q = new URLSearchParams();
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.search) q.set('search', params.search);
      if (params?.status) q.set('status', params.status);
      if (params?.dealershipId) q.set('dealershipId', String(params.dealershipId));
      if (params?.pendingInvoice !== undefined) q.set('pendingInvoice', String(params.pendingInvoice));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<VehicleVinMasterDto>>(`/car-hauler/vins${query}`);
    },

    getVinById: async (id: number): Promise<VehicleVinMasterDto> => {
      return request<VehicleVinMasterDto>(`/car-hauler/vins/${id}`);
    },

    getVinByVinString: async (vin: string): Promise<VehicleVinMasterDto> => {
      return request<VehicleVinMasterDto>(`/car-hauler/vins/by-vin/${encodeURIComponent(vin)}`);
    },

    createVin: async (payload: CreateVehicleVinMasterRequest): Promise<VehicleVinMasterDto> => {
      return request<VehicleVinMasterDto>('/car-hauler/vins', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateVinDealership: async (payload: UpdateVinDealershipDestinationRequest): Promise<VehicleVinMasterDto> => {
      return request<VehicleVinMasterDto>('/car-hauler/vins/update-dealership', {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    batchUpdateVinDealership: async (payload: BatchUpdateVinDealershipRequest): Promise<{ updatedCount: number }> => {
      return request<{ updatedCount: number }>('/car-hauler/vins/batch-update-dealership', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getLoadingAssignmentsPaged: async (params?: { page?: number; pageSize?: number; status?: string }): Promise<PagedResult<CarHaulerLoadingAssignmentDto>> => {
      const q = new URLSearchParams();
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<CarHaulerLoadingAssignmentDto>>(`/car-hauler/loading-assignments${query}`);
    },

    getLoadingAssignmentById: async (id: number): Promise<CarHaulerLoadingAssignmentDto> => {
      return request<CarHaulerLoadingAssignmentDto>(`/car-hauler/loading-assignments/${id}`);
    },

    createLoadingAssignment: async (payload: CreateCarHaulerLoadingAssignmentRequest): Promise<CarHaulerLoadingAssignmentDto> => {
      return request<CarHaulerLoadingAssignmentDto>('/car-hauler/loading-assignments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    stowVin: async (payload: StowVinInCarrierRequest): Promise<CarHaulerStowagePositionDto> => {
      return request<CarHaulerStowagePositionDto>('/car-hauler/loading-assignments/stow-vin', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    unstowVin: async (payload: UnstowVinFromCarrierRequest): Promise<CarHaulerStowagePositionDto> => {
      return request<CarHaulerStowagePositionDto>('/car-hauler/loading-assignments/unstow-vin', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDamageClaimsPaged: async (params?: { page?: number; pageSize?: number; vin?: string; status?: string }): Promise<PagedResult<AutomotiveAiagDamageClaimDto>> => {
      const q = new URLSearchParams();
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.vin) q.set('vin', params.vin);
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<AutomotiveAiagDamageClaimDto>>(`/car-hauler/damage-claims${query}`);
    },

    getDamageClaimById: async (id: number): Promise<AutomotiveAiagDamageClaimDto> => {
      return request<AutomotiveAiagDamageClaimDto>(`/car-hauler/damage-claims/${id}`);
    },

    createDamageClaim: async (payload: CreateAiagDamageClaimRequest): Promise<AutomotiveAiagDamageClaimDto> => {
      return request<AutomotiveAiagDamageClaimDto>('/car-hauler/damage-claims', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    approveQuality: async (payload: ApproveDamageClaimQualityRequest): Promise<AutomotiveAiagDamageClaimDto> => {
      return request<AutomotiveAiagDamageClaimDto>('/car-hauler/damage-claims/approve-quality', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    assessLiability: async (payload: AssessDriverDamageLiabilityRequest): Promise<AutomotiveAiagDamageClaimDto> => {
      return request<AutomotiveAiagDamageClaimDto>('/car-hauler/damage-claims/assess-liability', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    addDamagePhoto: async (payload: AddDamageEvidencePhotoRequest): Promise<AiagDamageEvidenceAttachmentDto> => {
      return request<AiagDamageEvidenceAttachmentDto>('/car-hauler/damage-claims/add-photo', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDeliveryPreManifestsPaged: async (params?: { page?: number; pageSize?: number }): Promise<PagedResult<VinDeliveryPreManifestDto>> => {
      const q = new URLSearchParams();
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<VinDeliveryPreManifestDto>>(`/car-hauler/delivery-pre-manifests${query}`);
    },

    createPreManifest: async (payload: CreateVinDeliveryPreManifestRequest): Promise<VinDeliveryPreManifestDto> => {
      return request<VinDeliveryPreManifestDto>('/car-hauler/delivery-pre-manifests', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    completeDelivery: async (payload: CompleteVinDeliveryRequest): Promise<VinDeliveryPreManifestDto> => {
      return request<VinDeliveryPreManifestDto>('/car-hauler/delivery-pre-manifests/complete-delivery', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getKpisSummary: async (companyId?: number): Promise<FinishedVehicleKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<FinishedVehicleKpisDto>(`/car-hauler/kpis-summary${q}`);
    },
  },
};
