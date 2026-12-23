// Vortex ERP - API methodsPart15
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AdvancedTireDashboardSummaryDto, CalculateTripCarbonFootprintDto, CleanTransportationSmartWayAssessmentDto, CreateEnvironmentalInsuranceOffsetDto, CreateEnvironmentalVerificationDto, CreateSmartWayAssessmentDto, CreateTireAxleWearAnalysisDto, CreateTireBrandModelCatalogDto, CreateTireCasingRetreadEvaluationDto, CreateTireConditionCatalogDto, CreateTireDamageTypeCatalogDto, CreateTireDismountRecordDto, CreateTireRfidPairingDto, CreateTireSizeSpecificationCatalogDto, CreateTripOperationalIncidentDto, EnvironmentalEmissionsSummaryDto, EnvironmentalInsuranceAndCarbonOffsetDto, RecordRfidScanDto, ResolveTripOperationalIncidentDto, TireAxleWearAnalysisDto, TireBrandModelCatalogDto, TireCasingRetreadEvaluationDto, TireConditionCatalogDto, TireDamageTypeCatalogDto, TireDismountRecordDto, TireRfidPairingDto, TireSizeSpecificationCatalogDto, TripCarbonFootprintEmissionDto, TripIncidentsDashboardSummaryDto, TripOperationalIncidentDto, UpdateTripOperationalIncidentStatusDto, VehicleEnvironmentalVerificationDto } from '../../types/modular-engine';

export const methodsPart15 = {
getEnvironmentalEmissionsSummary: async (companyId?: number): Promise<EnvironmentalEmissionsSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EnvironmentalEmissionsSummaryDto>(`/environmental-emissions/dashboard-summary${q}`);
  },

getEnvironmentalVerifications: async (params?: {
    companyId?: number;
    vehicleId?: number;
    period?: string;
  }): Promise<VehicleEnvironmentalVerificationDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.vehicleId) q.set('vehicleId', String(params.vehicleId));
    if (params?.period) q.set('period', params.period);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<VehicleEnvironmentalVerificationDto[]>(`/environmental-emissions/verifications${query}`);
  },

createEnvironmentalVerification: async (payload: CreateEnvironmentalVerificationDto, companyId?: number): Promise<VehicleEnvironmentalVerificationDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VehicleEnvironmentalVerificationDto>(`/environmental-emissions/verifications${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSmartWayAssessments: async (params?: {
    companyId?: number;
    year?: number;
  }): Promise<CleanTransportationSmartWayAssessmentDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.year) q.set('year', String(params.year));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<CleanTransportationSmartWayAssessmentDto[]>(`/environmental-emissions/smartway-assessments${query}`);
  },

createSmartWayAssessment: async (payload: CreateSmartWayAssessmentDto, companyId?: number): Promise<CleanTransportationSmartWayAssessmentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CleanTransportationSmartWayAssessmentDto>(`/environmental-emissions/smartway-assessments${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTripCarbonFootprints: async (params?: {
    companyId?: number;
    vehicleId?: number;
  }): Promise<TripCarbonFootprintEmissionDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.vehicleId) q.set('vehicleId', String(params.vehicleId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<TripCarbonFootprintEmissionDto[]>(`/environmental-emissions/carbon-footprint${query}`);
  },

calculateTripCarbonFootprint: async (payload: CalculateTripCarbonFootprintDto, companyId?: number): Promise<TripCarbonFootprintEmissionDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripCarbonFootprintEmissionDto>(`/environmental-emissions/carbon-footprint/calculate${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getEnvironmentalInsuranceAndOffsets: async (companyId?: number): Promise<EnvironmentalInsuranceAndCarbonOffsetDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EnvironmentalInsuranceAndCarbonOffsetDto[]>(`/environmental-emissions/insurance-offsets${q}`);
  },

createEnvironmentalInsuranceAndOffset: async (payload: CreateEnvironmentalInsuranceOffsetDto, companyId?: number): Promise<EnvironmentalInsuranceAndCarbonOffsetDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EnvironmentalInsuranceAndCarbonOffsetDto>(`/environmental-emissions/insurance-offsets${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getAdvancedTiresDashboardSummary: async (companyId?: number): Promise<AdvancedTireDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AdvancedTireDashboardSummaryDto>(`/advanced-tires/dashboard-summary${q}`);
  },

getAdvancedTireRfidPairings: async (companyId?: number): Promise<TireRfidPairingDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireRfidPairingDto[]>(`/advanced-tires/rfid-pairings${q}`);
  },

pairTireRfidTag: async (payload: CreateTireRfidPairingDto, companyId?: number): Promise<TireRfidPairingDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireRfidPairingDto>(`/advanced-tires/rfid-pairings${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

recordTireRfidGateScan: async (payload: RecordRfidScanDto, companyId?: number): Promise<TireRfidPairingDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireRfidPairingDto>(`/advanced-tires/rfid-pairings/scan${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireDismountRecords: async (companyId?: number): Promise<TireDismountRecordDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireDismountRecordDto[]>(`/advanced-tires/dismounts${q}`);
  },

registerTireDismountRecord: async (payload: CreateTireDismountRecordDto, companyId?: number): Promise<TireDismountRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireDismountRecordDto>(`/advanced-tires/dismounts${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireAxleWearAnalyses: async (companyId?: number): Promise<TireAxleWearAnalysisDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireAxleWearAnalysisDto[]>(`/advanced-tires/axle-wear${q}`);
  },

performTireAxleWearAnalysis: async (payload: CreateTireAxleWearAnalysisDto, companyId?: number): Promise<TireAxleWearAnalysisDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireAxleWearAnalysisDto>(`/advanced-tires/axle-wear${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireCasingEvaluations: async (companyId?: number): Promise<TireCasingRetreadEvaluationDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireCasingRetreadEvaluationDto[]>(`/advanced-tires/casing-evaluations${q}`);
  },

evaluateTireCasing: async (payload: CreateTireCasingRetreadEvaluationDto, companyId?: number): Promise<TireCasingRetreadEvaluationDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireCasingRetreadEvaluationDto>(`/advanced-tires/casing-evaluations${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireConditionsCatalog: async (companyId?: number): Promise<TireConditionCatalogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireConditionCatalogDto[]>(`/advanced-tires/catalogs/conditions${q}`);
  },

createTireConditionCatalog: async (payload: CreateTireConditionCatalogDto, companyId?: number): Promise<TireConditionCatalogDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireConditionCatalogDto>(`/advanced-tires/catalogs/conditions${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireSizesCatalog: async (companyId?: number): Promise<TireSizeSpecificationCatalogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireSizeSpecificationCatalogDto[]>(`/advanced-tires/catalogs/sizes${q}`);
  },

createTireSizeCatalog: async (payload: CreateTireSizeSpecificationCatalogDto, companyId?: number): Promise<TireSizeSpecificationCatalogDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireSizeSpecificationCatalogDto>(`/advanced-tires/catalogs/sizes${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireDamageTypesCatalog: async (companyId?: number): Promise<TireDamageTypeCatalogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireDamageTypeCatalogDto[]>(`/advanced-tires/catalogs/damage-types${q}`);
  },

createTireDamageTypeCatalog: async (payload: CreateTireDamageTypeCatalogDto, companyId?: number): Promise<TireDamageTypeCatalogDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireDamageTypeCatalogDto>(`/advanced-tires/catalogs/damage-types${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireBrandsCatalog: async (companyId?: number): Promise<TireBrandModelCatalogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireBrandModelCatalogDto[]>(`/advanced-tires/catalogs/brands${q}`);
  },

createTireBrandCatalog: async (payload: CreateTireBrandModelCatalogDto, companyId?: number): Promise<TireBrandModelCatalogDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TireBrandModelCatalogDto>(`/advanced-tires/catalogs/brands${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTripIncidentsDashboardSummary: async (companyId?: number): Promise<TripIncidentsDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripIncidentsDashboardSummaryDto>(`/trip-incidents/dashboard-summary${q}`);
  },

getTripOperationalIncidents: async (params?: { companyId?: number; status?: string; severity?: string; customerId?: number }): Promise<TripOperationalIncidentDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    if (params?.severity) q.set('severity', params.severity);
    if (params?.customerId) q.set('customerId', String(params.customerId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<TripOperationalIncidentDto[]>(`/trip-incidents/incidents${query}`);
  },

getTripOperationalIncidentById: async (id: number, companyId?: number): Promise<TripOperationalIncidentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripOperationalIncidentDto>(`/trip-incidents/incidents/${id}${q}`);
  },

createTripOperationalIncident: async (payload: CreateTripOperationalIncidentDto, companyId?: number): Promise<TripOperationalIncidentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripOperationalIncidentDto>(`/trip-incidents/incidents${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateTripIncidentStatus: async (payload: UpdateTripOperationalIncidentStatusDto, companyId?: number): Promise<TripOperationalIncidentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripOperationalIncidentDto>(`/trip-incidents/incidents/status${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

resolveTripOperationalIncident: async (payload: ResolveTripOperationalIncidentDto, companyId?: number): Promise<TripOperationalIncidentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripOperationalIncidentDto>(`/trip-incidents/incidents/resolve${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
