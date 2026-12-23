// Vortex ERP - API domainsPart48
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart48 = {
yardControl: {
    getSummary: async (yardLocationId?: number) => {
      const q = yardLocationId ? `?yardLocationId=${yardLocationId}` : '';
      return request<import('../../types/modular-engine').YardControlSummaryDto>(`/yard-control/summary${q}`);
    },
    getLocations: async () => {
      return request<import('../../types/modular-engine').YardDockFacilityDto[]>('/yard-control/locations');
    },
    createLocation: async (payload: import('../../types/modular-engine').CreateYardDockFacilityPayload) => {
      return request<import('../../types/modular-engine').YardDockFacilityDto>('/yard-control/locations', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getDockBays: async (yardLocationId: number) => {
      return request<import('../../types/modular-engine').DockBayDto[]>(`/yard-control/docks/${yardLocationId}`);
    },
    configureDockBay: async (payload: import('../../types/modular-engine').ConfigureDockBayPayload) => {
      return request<import('../../types/modular-engine').DockBayDto>('/yard-control/docks', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getGateAccessLogs: async (yardLocationId?: number, limit = 50) => {
      const params = new URLSearchParams();
      if (yardLocationId) params.append('yardLocationId', yardLocationId.toString());
      params.append('limit', limit.toString());
      return request<import('../../types/modular-engine').GateAccessLogDto[]>(`/yard-control/gate/access?${params.toString()}`);
    },
    registerGateAccess: async (payload: import('../../types/modular-engine').RegisterGateAccessPayload) => {
      return request<import('../../types/modular-engine').GateAccessLogDto>('/yard-control/gate/access', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getSecuritySeals: async (gateAccessLogId?: number) => {
      const q = gateAccessLogId ? `?gateAccessLogId=${gateAccessLogId}` : '';
      return request<import('../../types/modular-engine').SecuritySealInspectionDto[]>(`/yard-control/seals${q}`);
    },
    registerSecuritySeal: async (payload: import('../../types/modular-engine').RegisterSecuritySealInspectionPayload) => {
      return request<import('../../types/modular-engine').SecuritySealInspectionDto>('/yard-control/seals', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    auditSecuritySeal: async (sealId: number, auditReq: import('../../types/modular-engine').AuditSealRequest) => {
      return request<import('../../types/modular-engine').SecuritySealInspectionDto>(`/yard-control/seals/${sealId}/audit`, {
        method: 'POST',
        body: JSON.stringify(auditReq)
      });
    },
    getYardManeuvers: async (yardLocationId?: number) => {
      const q = yardLocationId ? `?yardLocationId=${yardLocationId}` : '';
      return request<import('../../types/modular-engine').YardManeuverDto[]>(`/yard-control/maneuvers${q}`);
    },
    createYardManeuver: async (payload: import('../../types/modular-engine').CreateYardManeuverPayload) => {
      return request<import('../../types/modular-engine').YardManeuverDto>('/yard-control/maneuvers', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateManeuverStatus: async (maneuverId: number, payload: import('../../types/modular-engine').UpdateManeuverStatusPayload) => {
      return request<import('../../types/modular-engine').YardManeuverDto>(`/yard-control/maneuvers/${maneuverId}/status`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    getDockDemurrage: async (yardDockBayId?: number) => {
      const q = yardDockBayId ? `?yardDockBayId=${yardDockBayId}` : '';
      return request<import('../../types/modular-engine').DockDemurrageDto[]>(`/yard-control/demurrage${q}`);
    },
    recordDockDemurrage: async (payload: import('../../types/modular-engine').RecordDockDemurragePayload) => {
      return request<import('../../types/modular-engine').DockDemurrageDto>('/yard-control/demurrage', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getToolInspections: async (unitEconomicNumber?: string) => {
      const q = unitEconomicNumber ? `?unitEconomicNumber=${encodeURIComponent(unitEconomicNumber)}` : '';
      return request<import('../../types/modular-engine').EquipmentToolInspectionDto[]>(`/yard-control/tool-inspections${q}`);
    },
    registerToolInspection: async (payload: import('../../types/modular-engine').RegisterEquipmentToolInspectionPayload) => {
      return request<import('../../types/modular-engine').EquipmentToolInspectionDto>('/yard-control/tool-inspections', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
  },

podDocuments: {
    getSummary: async () => {
      return request<import('../../types/modular-engine').PodDocumentSummaryDto>('/pod-documents/summary');
    },
    getPackages: async (status?: string, clientId?: number) => {
      const q = new URLSearchParams();
      if (status) q.set('status', status);
      if (clientId) q.set('clientId', String(clientId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').TripDocumentPackageDto[]>(`/pod-documents/packages${query}`);
    },
    getPackageDetail: async (id: number) => {
      return request<import('../../types/modular-engine').TripDocumentPackageDetailDto>(`/pod-documents/packages/${id}`);
    },
    createOrUpdatePackage: async (payload: import('../../types/modular-engine').CreateOrUpdatePackagePayload) => {
      return request<import('../../types/modular-engine').TripDocumentPackageDto>('/pod-documents/packages', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    uploadProofDocument: async (packageId: number, payload: import('../../types/modular-engine').UploadProofDocumentPayload) => {
      return request<import('../../types/modular-engine').DeliveryProofDocumentDto>(`/pod-documents/packages/${packageId}/proofs`, {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    validateProofDocument: async (proofId: number, payload: import('../../types/modular-engine').ValidateProofDocumentPayload) => {
      return request<import('../../types/modular-engine').DeliveryProofDocumentDto>(`/pod-documents/proofs/${proofId}/validate`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    releasePackageForBilling: async (packageId: number, payload: import('../../types/modular-engine').ReleasePackageForBillingPayload) => {
      return request<import('../../types/modular-engine').TripDocumentPackageDto>(`/pod-documents/packages/${packageId}/release-billing`, {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getClientRequirements: async (clientId?: number) => {
      const q = clientId ? `?clientId=${clientId}` : '';
      return request<import('../../types/modular-engine').ClientDocumentRequirementDto[]>(`/pod-documents/client-requirements${q}`);
    },
    configureClientRequirement: async (payload: import('../../types/modular-engine').ConfigureClientRequirementPayload) => {
      return request<import('../../types/modular-engine').ClientDocumentRequirementDto>('/pod-documents/client-requirements', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getAttachmentGroups: async () => {
      return request<import('../../types/modular-engine').DocumentAttachmentGroupDto[]>('/pod-documents/attachment-groups');
    },
    manageAttachmentGroup: async (payload: import('../../types/modular-engine').ManageAttachmentGroupPayload) => {
      return request<import('../../types/modular-engine').DocumentAttachmentGroupDto>('/pod-documents/attachment-groups', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
  },

distributionNetwork: {
    getSummary: async () => {
      return request<import('../../types/modular-engine').DistributionSummaryDto>('/distribution-network/summary');
    },
    getCenters: async (facilityType?: number, zone?: string, isActive?: boolean) => {
      const q = new URLSearchParams();
      if (facilityType !== undefined) q.set('facilityType', String(facilityType));
      if (zone) q.set('zone', zone);
      if (isActive !== undefined) q.set('isActive', String(isActive));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').DistributionCenterDto[]>(`/distribution-network/centers${query}`);
    },
    getCenterDetail: async (id: number) => {
      return request<import('../../types/modular-engine').DistributionFacilityDetailDto>(`/distribution-network/centers/${id}`);
    },
    createCenter: async (payload: import('../../types/modular-engine').CreateOrUpdateDistributionCenterPayload) => {
      return request<import('../../types/modular-engine').DistributionCenterDto>('/distribution-network/centers', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateCenter: async (id: number, payload: import('../../types/modular-engine').CreateOrUpdateDistributionCenterPayload) => {
      return request<import('../../types/modular-engine').DistributionCenterDto>(`/distribution-network/centers/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    configureAddress: async (centerId: number, payload: import('../../types/modular-engine').ConfigureFacilityAddressPayload) => {
      return request<import('../../types/modular-engine').DistributionFacilityAddressDto>(`/distribution-network/centers/${centerId}/address`, {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    configureOperatingSchedule: async (centerId: number, payload: import('../../types/modular-engine').ConfigureOperatingSchedulePayload) => {
      return request<import('../../types/modular-engine').DistributionOperatingScheduleDto>(`/distribution-network/centers/${centerId}/schedule`, {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    assignClient: async (centerId: number, payload: import('../../types/modular-engine').AssignClientPayload) => {
      return request<import('../../types/modular-engine').DistributionClientAssignmentDto>(`/distribution-network/centers/${centerId}/clients`, {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    configureSla: async (centerId: number, payload: import('../../types/modular-engine').ConfigureSlaAgreementPayload) => {
      return request<import('../../types/modular-engine').DistributionSlaAgreementDto>(`/distribution-network/centers/${centerId}/sla`, {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    registerPortalUser: async (centerId: number, payload: import('../../types/modular-engine').RegisterPortalUserPayload) => {
      return request<import('../../types/modular-engine').DistributionPortalUserDto>(`/distribution-network/centers/${centerId}/portal-users`, {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    validateProximity: async (payload: import('../../types/modular-engine').ProximityValidationRequest) => {
      return request<import('../../types/modular-engine').ProximityValidationResult>('/distribution-network/validate-proximity', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
  },
};
