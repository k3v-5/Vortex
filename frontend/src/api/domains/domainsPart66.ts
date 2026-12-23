// Vortex ERP - API domainsPart66
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart66 = {
trafficControl: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').TrafficControlKpiDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TrafficControlKpiDto>(`/traffic-control/kpis${q}`);
    },
    getTrackingLogs: async (params?: import('../../types/modular-engine').TripTrackingFilterDto): Promise<import('../../types/modular-engine').TripTrackingLogEntryDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.append('companyId', params.companyId.toString());
      if (params?.tripFolio) q.append('tripFolio', params.tripFolio);
      if (params?.unitCode) q.append('unitCode', params.unitCode);
      if (params?.eventType) q.append('eventType', params.eventType);
      if (params?.fromDate) q.append('fromDate', params.fromDate);
      if (params?.toDate) q.append('toDate', params.toDate);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').TripTrackingLogEntryDto[]>(`/traffic-control/tracking-logs${query}`);
    },
    recordTrackingLog: async (payload: import('../../types/modular-engine').RecordTripTrackingLogRequest, companyId?: number): Promise<import('../../types/modular-engine').TripTrackingLogEntryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripTrackingLogEntryDto>(`/traffic-control/tracking-logs${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMonitoringItems: async (params?: import('../../types/modular-engine').TrafficControlTowerFilterDto): Promise<import('../../types/modular-engine').MasterTrafficMonitoringItemDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.append('companyId', params.companyId.toString());
      if (params?.status) q.append('status', params.status);
      if (params?.customerName) q.append('customerName', params.customerName);
      if (params?.onlyLate !== undefined) q.append('onlyLate', String(params.onlyLate));
      if (params?.onlyAlerts !== undefined) q.append('onlyAlerts', String(params.onlyAlerts));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').MasterTrafficMonitoringItemDto[]>(`/traffic-control/monitoring${query}`);
    },
    updateMonitoringStatus: async (id: number, payload: import('../../types/modular-engine').UpdateTrafficMonitoringStatusRequest, companyId?: number): Promise<import('../../types/modular-engine').MasterTrafficMonitoringItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MasterTrafficMonitoringItemDto>(`/traffic-control/monitoring/${id}/status${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getReShipments: async (companyId?: number): Promise<import('../../types/modular-engine').TripReShipmentConfigurationDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripReShipmentConfigurationDto[]>(`/traffic-control/re-shipments${q}`);
    },
    createReShipment: async (payload: import('../../types/modular-engine').CreateTripReShipmentRequest, companyId?: number): Promise<import('../../types/modular-engine').TripReShipmentConfigurationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripReShipmentConfigurationDto>(`/traffic-control/re-shipments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    completeReShipment: async (id: number, payload: import('../../types/modular-engine').CompleteTripReShipmentRequest, companyId?: number): Promise<import('../../types/modular-engine').TripReShipmentConfigurationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripReShipmentConfigurationDto>(`/traffic-control/re-shipments/${id}/complete${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAlerts: async (params?: import('../../types/modular-engine').OperationalAlertFilterDto): Promise<import('../../types/modular-engine').TripOperationalAlertDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.append('companyId', params.companyId.toString());
      if (params?.alertCategory) q.append('alertCategory', params.alertCategory);
      if (params?.alertSeverity) q.append('alertSeverity', params.alertSeverity);
      if (params?.onlyUnresolved !== undefined) q.append('onlyUnresolved', String(params.onlyUnresolved));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').TripOperationalAlertDto[]>(`/traffic-control/alerts${query}`);
    },
    triggerAlert: async (payload: import('../../types/modular-engine').TriggerTripAlertRequest, companyId?: number): Promise<import('../../types/modular-engine').TripOperationalAlertDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripOperationalAlertDto>(`/traffic-control/alerts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    acknowledgeAlert: async (id: number, payload: import('../../types/modular-engine').AcknowledgeTrafficAlertRequest, companyId?: number): Promise<import('../../types/modular-engine').TripOperationalAlertDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripOperationalAlertDto>(`/traffic-control/alerts/${id}/acknowledge${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    resolveAlert: async (id: number, payload: import('../../types/modular-engine').ResolveTrafficAlertRequest, companyId?: number): Promise<import('../../types/modular-engine').TripOperationalAlertDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripOperationalAlertDto>(`/traffic-control/alerts/${id}/resolve${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEquipmentPlacements: async (companyId?: number): Promise<import('../../types/modular-engine').FleetEquipmentPlacementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetEquipmentPlacementDto[]>(`/traffic-control/equipment-placements${q}`);
    },
    createEquipmentPlacement: async (payload: import('../../types/modular-engine').CreateFleetEquipmentPlacementRequest, companyId?: number): Promise<import('../../types/modular-engine').FleetEquipmentPlacementDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetEquipmentPlacementDto>(`/traffic-control/equipment-placements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateEquipmentPlacementStatus: async (id: number, payload: import('../../types/modular-engine').UpdateEquipmentPlacementStatusRequest, companyId?: number): Promise<import('../../types/modular-engine').FleetEquipmentPlacementDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetEquipmentPlacementDto>(`/traffic-control/equipment-placements/${id}/status${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getProofOfDelivery: async (companyId?: number, tripFolio?: string): Promise<import('../../types/modular-engine').TripProofOfDeliveryDocumentDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (tripFolio) q.append('tripFolio', tripFolio);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').TripProofOfDeliveryDocumentDto[]>(`/traffic-control/proof-of-delivery${query}`);
    },
    submitProofOfDelivery: async (payload: import('../../types/modular-engine').SubmitTripProofOfDeliveryRequest, companyId?: number): Promise<import('../../types/modular-engine').TripProofOfDeliveryDocumentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripProofOfDeliveryDocumentDto>(`/traffic-control/proof-of-delivery${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    auditProofOfDelivery: async (id: number, payload: import('../../types/modular-engine').AuditProofOfDeliveryRequest, companyId?: number): Promise<import('../../types/modular-engine').TripProofOfDeliveryDocumentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripProofOfDeliveryDocumentDto>(`/traffic-control/proof-of-delivery/${id}/audit${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
