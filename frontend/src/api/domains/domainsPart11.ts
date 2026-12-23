// Vortex ERP - API domainsPart11
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { ApplyBankDisbursementConfirmationRequest, ApproveDriverAbsenceIncidentPayload, AssignDriverToCellPayload, AuthorizeCashAdvanceRequest, AuthorizeVendorAdvanceRequest, CashAdvanceAuditLogDto, CreateDriverWeeklyShiftSchedulePayload, CreateOperationalWorkCellPayload, CreateTeamDriverAdvanceSettlementRequest, CreateTripCashAdvanceDisbursementRequest, CreateVendorSubcontractorAdvanceRequest, DriverAbsenceIncident, DriverAvailabilityKpis, DriverCellAssignment, DriverDailyAvailabilityRecord, DriverRestCycleNom087, DriverWeeklyShiftSchedule, EvaluateDriverRestCyclePayload, GenerateTreasuryLayoutBatchRequest, OperationalWorkCell, RegisterDriverAbsenceIncidentPayload, RegisterDriverDailyAvailabilityPayload, RouteFixedCashAdvancePolicyDto, TeamDriverAdvanceSettlementDto, TreasuryDisbursementBatchDto, TripCashAdvanceDisbursementDto, TripCashAdvanceKpisDto, UpsertRouteFixedCashAdvancePolicyRequest, VendorSubcontractorAdvanceDto } from '../../types/modular-engine';

export const domainsPart11 = {
driverAvailability: {
    getKpis: async (companyId?: number): Promise<DriverAvailabilityKpis> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<DriverAvailabilityKpis>(`/driver-availability/kpis${q}`);
    },

    getDailyRecords: async (params?: { companyId?: number; date?: string; status?: string; cellId?: number }): Promise<DriverDailyAvailabilityRecord[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.date) q.set('date', params.date);
      if (params?.status) q.set('status', params.status);
      if (params?.cellId) q.set('cellId', String(params.cellId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<DriverDailyAvailabilityRecord[]>(`/driver-availability/daily${query}`);
    },

    registerDailyRecord: async (payload: RegisterDriverDailyAvailabilityPayload): Promise<DriverDailyAvailabilityRecord> => {
      return request<DriverDailyAvailabilityRecord>('/driver-availability/daily', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getRestCycles: async (params?: { companyId?: number; driverId?: number; onlyViolations?: boolean }): Promise<DriverRestCycleNom087[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.driverId) q.set('driverId', String(params.driverId));
      if (params?.onlyViolations !== undefined) q.set('onlyViolations', String(params.onlyViolations));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<DriverRestCycleNom087[]>(`/driver-availability/rest-cycles${query}`);
    },

    evaluateRestCycle: async (payload: EvaluateDriverRestCyclePayload): Promise<DriverRestCycleNom087> => {
      return request<DriverRestCycleNom087>('/driver-availability/rest-cycles/evaluate', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAbsences: async (params?: { companyId?: number; status?: string; absenceType?: string }): Promise<DriverAbsenceIncident[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.status) q.set('status', params.status);
      if (params?.absenceType) q.set('absenceType', params.absenceType);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<DriverAbsenceIncident[]>(`/driver-availability/absences${query}`);
    },

    registerAbsence: async (payload: RegisterDriverAbsenceIncidentPayload): Promise<DriverAbsenceIncident> => {
      return request<DriverAbsenceIncident>('/driver-availability/absences', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    approveAbsence: async (payload: ApproveDriverAbsenceIncidentPayload): Promise<DriverAbsenceIncident> => {
      return request<DriverAbsenceIncident>('/driver-availability/absences/approve', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getCells: async (params?: { companyId?: number; onlyActive?: boolean }): Promise<OperationalWorkCell[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.onlyActive !== undefined) q.set('onlyActive', String(params.onlyActive));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<OperationalWorkCell[]>(`/driver-availability/cells${query}`);
    },

    createCell: async (payload: CreateOperationalWorkCellPayload): Promise<OperationalWorkCell> => {
      return request<OperationalWorkCell>('/driver-availability/cells', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getCellAssignments: async (cellId: number): Promise<DriverCellAssignment[]> => {
      return request<DriverCellAssignment[]>(`/driver-availability/cells/${cellId}/assignments`);
    },

    assignDriverToCell: async (payload: AssignDriverToCellPayload): Promise<DriverCellAssignment> => {
      return request<DriverCellAssignment>('/driver-availability/cells/assign', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSchedules: async (params?: { companyId?: number; year?: number; week?: number; driverId?: number }): Promise<DriverWeeklyShiftSchedule[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.year) q.set('year', String(params.year));
      if (params?.week) q.set('week', String(params.week));
      if (params?.driverId) q.set('driverId', String(params.driverId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<DriverWeeklyShiftSchedule[]>(`/driver-availability/schedules${query}`);
    },

    createSchedule: async (payload: CreateDriverWeeklyShiftSchedulePayload): Promise<DriverWeeklyShiftSchedule> => {
      return request<DriverWeeklyShiftSchedule>('/driver-availability/schedules', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

tripAdvances: {
    getPending: async (companyId?: number): Promise<TripCashAdvanceDisbursementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TripCashAdvanceDisbursementDto[]>(`/trip-advances/pending${q}`);
    },

    requestAdvance: async (payload: CreateTripCashAdvanceDisbursementRequest): Promise<TripCashAdvanceDisbursementDto> => {
      return request<TripCashAdvanceDisbursementDto>('/trip-advances/request', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeAdvance: async (payload: AuthorizeCashAdvanceRequest): Promise<TripCashAdvanceDisbursementDto> => {
      return request<TripCashAdvanceDisbursementDto>('/trip-advances/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getVoucher: async (advanceId: number): Promise<{ voucher: string }> => {
      return request<{ voucher: string }>(`/trip-advances/voucher/${advanceId}`);
    },

    getBatches: async (companyId?: number): Promise<TreasuryDisbursementBatchDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TreasuryDisbursementBatchDto[]>(`/trip-advances/batches${q}`);
    },

    generateBatch: async (payload: GenerateTreasuryLayoutBatchRequest): Promise<TreasuryDisbursementBatchDto> => {
      return request<TreasuryDisbursementBatchDto>('/trip-advances/batches/generate', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    confirmBankDisbursement: async (payload: ApplyBankDisbursementConfirmationRequest): Promise<TreasuryDisbursementBatchDto> => {
      return request<TreasuryDisbursementBatchDto>('/trip-advances/batches/confirm-bank', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getVendors: async (params?: { companyId?: number; status?: string }): Promise<VendorSubcontractorAdvanceDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<VendorSubcontractorAdvanceDto[]>(`/trip-advances/vendors${query}`);
    },

    requestVendorAdvance: async (payload: CreateVendorSubcontractorAdvanceRequest): Promise<VendorSubcontractorAdvanceDto> => {
      return request<VendorSubcontractorAdvanceDto>('/trip-advances/vendors/request', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeVendorAdvance: async (payload: AuthorizeVendorAdvanceRequest): Promise<VendorSubcontractorAdvanceDto> => {
      return request<VendorSubcontractorAdvanceDto>('/trip-advances/vendors/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTeamSettlements: async (companyId?: number): Promise<TeamDriverAdvanceSettlementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TeamDriverAdvanceSettlementDto[]>(`/trip-advances/team-settlements${q}`);
    },

    createTeamSettlement: async (payload: CreateTeamDriverAdvanceSettlementRequest): Promise<TeamDriverAdvanceSettlementDto> => {
      return request<TeamDriverAdvanceSettlementDto>('/trip-advances/team-settlements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    applyTeamSettlement: async (settlementId: number, settledBy: string): Promise<TeamDriverAdvanceSettlementDto> => {
      return request<TeamDriverAdvanceSettlementDto>(`/trip-advances/team-settlements/${settlementId}/apply?settledBy=${encodeURIComponent(settledBy)}`, {
        method: 'POST',
      });
    },

    getFixedPolicies: async (companyId?: number): Promise<RouteFixedCashAdvancePolicyDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<RouteFixedCashAdvancePolicyDto[]>(`/trip-advances/fixed-policies${q}`);
    },

    upsertFixedPolicy: async (payload: UpsertRouteFixedCashAdvancePolicyRequest): Promise<RouteFixedCashAdvancePolicyDto> => {
      return request<RouteFixedCashAdvancePolicyDto>('/trip-advances/fixed-policies', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getKpis: async (companyId?: number): Promise<TripCashAdvanceKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TripCashAdvanceKpisDto>(`/trip-advances/kpis${q}`);
    },

    getAuditLogs: async (params?: { companyId?: number; entityName?: string }): Promise<CashAdvanceAuditLogDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.entityName) q.set('entityName', params.entityName);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<CashAdvanceAuditLogDto[]>(`/trip-advances/audit-logs${query}`);
    },
  },
};
