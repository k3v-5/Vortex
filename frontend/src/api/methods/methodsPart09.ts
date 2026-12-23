// Vortex ERP - API methodsPart09
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AdvanceLiquidationBalanceDto, AuthorizeTripAdvanceRequestDto, CreatePredictiveMaintenancePlanRequest, CreateTripAdvancePresetRateDto, CreateTripAdvanceRequestDto, CreateVehicleTireAssetRequest, CreateVehicleTireRetreadOrderRequest, DismountVehicleTireRequest, EcmTelematicsIngestionDto, ElectronicDisbursementDto, IngestVehicleTpmsTelemetryRequest, MountVehicleTireRequest, PagedResult, PredictiveMaintenancePlanDto, PredictiveUnitServiceProjectionDto, ReceiveVehicleTireRetreadOrderRequest, RecordVehicleTireInspectionRequest, ReeferColdChainDashboardSummaryDto, RegisterElectronicDisbursementDto, RegisterExpenseVoucherDto, ReportWorkshopIncidentRequest, ResolveWorkshopIncidentRequest, ReviewExpenseVoucherDto, TripAdvanceDashboardSummaryDto, TripAdvancePresetRateDto, TripAdvanceRequestDto, TripExpenseVoucherExpenseDto, VehicleTireAssetDto, VehicleTireInspectionLogDto, VehicleTireManagementSummaryDto, VehicleTirePositionAssignmentDto, VehicleTireRetreadOrderDto, VehicleTireTpmsSensorTelemetryDto, WorkshopMaintenanceIncidentDto } from '../../types/modular-engine';

export const methodsPart09 = {
getLatestEcmTelematics: async (unitId?: number): Promise<EcmTelematicsIngestionDto[]> => {
    const q = unitId ? `?unitId=${unitId}` : '';
    return request<EcmTelematicsIngestionDto[]>(`/predictive-maintenance/telematics${q}`);
  },

getWorkshopIncidents: async (status?: string, onlyBlocked?: boolean): Promise<WorkshopMaintenanceIncidentDto[]> => {
    const params = new URLSearchParams();
    if (status) params.append('status', status);
    if (onlyBlocked) params.append('onlyBlocked', 'true');
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<WorkshopMaintenanceIncidentDto[]>(`/predictive-maintenance/incidents${q}`);
  },

reportWorkshopIncident: async (payload: ReportWorkshopIncidentRequest): Promise<WorkshopMaintenanceIncidentDto> => {
    return request<WorkshopMaintenanceIncidentDto>('/predictive-maintenance/incidents', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

resolveWorkshopIncident: async (id: number, payload: ResolveWorkshopIncidentRequest): Promise<WorkshopMaintenanceIncidentDto> => {
    return request<WorkshopMaintenanceIncidentDto>(`/predictive-maintenance/incidents/${id}/resolve`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPredictiveMaintenancePlans: async (): Promise<PredictiveMaintenancePlanDto[]> => {
    return request<PredictiveMaintenancePlanDto[]>('/predictive-maintenance/plans');
  },

createPredictiveMaintenancePlan: async (payload: CreatePredictiveMaintenancePlanRequest): Promise<PredictiveMaintenancePlanDto> => {
    return request<PredictiveMaintenancePlanDto>('/predictive-maintenance/plans', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getUnitServiceProjections: async (): Promise<PredictiveUnitServiceProjectionDto[]> => {
    return request<PredictiveUnitServiceProjectionDto[]>('/predictive-maintenance/service-projections');
  },

getTireManagementSummary: async (): Promise<VehicleTireManagementSummaryDto> => {
    return request<VehicleTireManagementSummaryDto>('/tires/summary');
  },

getTires: async (status?: string, axleType?: string): Promise<VehicleTireAssetDto[]> => {
    const params = new URLSearchParams();
    if (status) params.append('status', status);
    if (axleType) params.append('axleType', axleType);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<VehicleTireAssetDto[]>(`/tires${q}`);
  },

getTireById: async (id: number): Promise<VehicleTireAssetDto> => {
    return request<VehicleTireAssetDto>(`/tires/${id}`);
  },

createTire: async (payload: CreateVehicleTireAssetRequest): Promise<VehicleTireAssetDto> => {
    return request<VehicleTireAssetDto>('/tires', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

mountTire: async (payload: MountVehicleTireRequest): Promise<VehicleTirePositionAssignmentDto> => {
    return request<VehicleTirePositionAssignmentDto>('/tires/mount', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

dismountTire: async (tireId: number, payload: DismountVehicleTireRequest): Promise<VehicleTirePositionAssignmentDto> => {
    return request<VehicleTirePositionAssignmentDto>(`/tires/${tireId}/dismount`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireInspections: async (tireId?: number, unitId?: number): Promise<VehicleTireInspectionLogDto[]> => {
    const params = new URLSearchParams();
    if (tireId) params.append('tireId', tireId.toString());
    if (unitId) params.append('unitId', unitId.toString());
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<VehicleTireInspectionLogDto[]>(`/tires/inspections${q}`);
  },

recordTireInspection: async (payload: RecordVehicleTireInspectionRequest): Promise<VehicleTireInspectionLogDto> => {
    return request<VehicleTireInspectionLogDto>('/tires/inspections', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireRetreadOrders: async (status?: string): Promise<VehicleTireRetreadOrderDto[]> => {
    const q = status ? `?status=${status}` : '';
    return request<VehicleTireRetreadOrderDto[]>(`/tires/retreads${q}`);
  },

createTireRetreadOrder: async (payload: CreateVehicleTireRetreadOrderRequest): Promise<VehicleTireRetreadOrderDto> => {
    return request<VehicleTireRetreadOrderDto>('/tires/retreads', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

receiveTireRetreadOrder: async (orderId: number, payload: ReceiveVehicleTireRetreadOrderRequest): Promise<VehicleTireRetreadOrderDto> => {
    return request<VehicleTireRetreadOrderDto>(`/tires/retreads/${orderId}/receive`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTpmsTelemetry: async (unitId?: number): Promise<VehicleTireTpmsSensorTelemetryDto[]> => {
    const q = unitId ? `?unitId=${unitId}` : '';
    return request<VehicleTireTpmsSensorTelemetryDto[]>(`/tires/tpms/telemetry${q}`);
  },

ingestTpmsTelemetry: async (payload: IngestVehicleTpmsTelemetryRequest): Promise<VehicleTireTpmsSensorTelemetryDto> => {
    return request<VehicleTireTpmsSensorTelemetryDto>('/tires/tpms/telemetry', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTripAdvanceSummary: async (companyId?: number): Promise<TripAdvanceDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripAdvanceDashboardSummaryDto>(`/trip-advances/summary${q}`);
  },

getTripAdvanceRequests: async (companyId?: number, status?: string, page: number = 1, pageSize: number = 20): Promise<PagedResult<TripAdvanceRequestDto>> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (status) params.append('status', status);
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<TripAdvanceRequestDto>>(`/trip-advances/requests?${params.toString()}`);
  },

getTripAdvanceRequestById: async (id: number, companyId?: number): Promise<TripAdvanceRequestDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripAdvanceRequestDto>(`/trip-advances/requests/${id}${q}`);
  },

createTripAdvanceRequest: async (payload: CreateTripAdvanceRequestDto, companyId?: number, user?: string): Promise<TripAdvanceRequestDto> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (user) params.append('user', user);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<TripAdvanceRequestDto>(`/trip-advances/requests${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeTripAdvanceRequest: async (id: number, payload: AuthorizeTripAdvanceRequestDto, companyId?: number): Promise<TripAdvanceRequestDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripAdvanceRequestDto>(`/trip-advances/requests/${id}/authorize${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

disburseTripAdvance: async (payload: RegisterElectronicDisbursementDto, companyId?: number): Promise<ElectronicDisbursementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ElectronicDisbursementDto>(`/trip-advances/disbursements${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTripAdvancePresets: async (companyId?: number, vehicleConfig?: string, page: number = 1, pageSize: number = 20): Promise<PagedResult<TripAdvancePresetRateDto>> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (vehicleConfig) params.append('vehicleConfig', vehicleConfig);
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<TripAdvancePresetRateDto>>(`/trip-advances/presets?${params.toString()}`);
  },

createTripAdvancePreset: async (payload: CreateTripAdvancePresetRateDto, companyId?: number, user?: string): Promise<TripAdvancePresetRateDto> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (user) params.append('user', user);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<TripAdvancePresetRateDto>(`/trip-advances/presets${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTripExpenseVouchers: async (companyId?: number, advanceId?: number, reviewStatus?: string, page: number = 1, pageSize: number = 20): Promise<PagedResult<TripExpenseVoucherExpenseDto>> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (advanceId) params.append('advanceId', advanceId.toString());
    if (reviewStatus) params.append('reviewStatus', reviewStatus);
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<TripExpenseVoucherExpenseDto>>(`/trip-advances/vouchers?${params.toString()}`);
  },

registerTripExpenseVoucher: async (payload: RegisterExpenseVoucherDto, companyId?: number, user?: string): Promise<TripExpenseVoucherExpenseDto> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (user) params.append('user', user);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<TripExpenseVoucherExpenseDto>(`/trip-advances/vouchers${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reviewTripExpenseVoucher: async (id: number, payload: ReviewExpenseVoucherDto, companyId?: number): Promise<TripExpenseVoucherExpenseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripExpenseVoucherExpenseDto>(`/trip-advances/vouchers/${id}/review${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

liquidateTripAdvance: async (id: number, companyId?: number, settledBy?: string, action?: string, notes?: string): Promise<AdvanceLiquidationBalanceDto> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (settledBy) params.append('settledBy', settledBy);
    if (action) params.append('action', action);
    if (notes) params.append('notes', notes);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<AdvanceLiquidationBalanceDto>(`/trip-advances/requests/${id}/liquidate${q}`, {
      method: 'POST',
    });
  },

getTripAdvanceLiquidation: async (id: number, companyId?: number): Promise<AdvanceLiquidationBalanceDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AdvanceLiquidationBalanceDto>(`/trip-advances/requests/${id}/liquidation${q}`);
  },

getReeferDashboardSummary: async (companyId?: number): Promise<ReeferColdChainDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ReeferColdChainDashboardSummaryDto>(`/reefer-cold-chain/summary${q}`);
  },
};
