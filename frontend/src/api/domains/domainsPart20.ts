// Vortex ERP - API domainsPart20
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AirBrakeInspectionDto, CreateAirBrakeInspectionRequest, CreateNom068CertificationRequest, CreatePneumaticValveConfigRequest, CreateSuspensionCalibrationRequest, CreateTrailerBrakeOrderRequest, PneumaticValveConfigDto, SuspensionCalibrationDto, TrailerAirBrakeKpisSummaryDto, TrailerBrakeAuditLogDto, TrailerBrakeOrderDto, TrailerNom068CertificationDto } from '../../types/modular-engine';

export const domainsPart20 = {
trailerAirBrakesAndSuspension: {
    getKpis: async (companyId: number): Promise<TrailerAirBrakeKpisSummaryDto> => {
      return request<TrailerAirBrakeKpisSummaryDto>(`/trailer-air-brakes-suspension/kpis?companyId=${companyId}`);
    },

    getOrders: async (companyId: number, status?: string, trailerNumber?: string): Promise<TrailerBrakeOrderDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (status) q.set('status', status);
      if (trailerNumber) q.set('trailerNumber', trailerNumber);
      return request<TrailerBrakeOrderDto[]>(`/trailer-air-brakes-suspension/orders?${q.toString()}`);
    },

    getOrderById: async (id: number): Promise<TrailerBrakeOrderDto> => {
      return request<TrailerBrakeOrderDto>(`/trailer-air-brakes-suspension/orders/${id}`);
    },

    createOrder: async (payload: CreateTrailerBrakeOrderRequest): Promise<TrailerBrakeOrderDto> => {
      return request<TrailerBrakeOrderDto>('/trailer-air-brakes-suspension/orders', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    completeOrder: async (id: number, totalCost: number): Promise<TrailerBrakeOrderDto> => {
      return request<TrailerBrakeOrderDto>(`/trailer-air-brakes-suspension/orders/${id}/complete?totalCost=${totalCost}`, {
        method: 'POST',
      });
    },

    getBrakeInspections: async (companyId: number, trailerNumber?: string): Promise<AirBrakeInspectionDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (trailerNumber) q.set('trailerNumber', trailerNumber);
      return request<AirBrakeInspectionDto[]>(`/trailer-air-brakes-suspension/brakes?${q.toString()}`);
    },

    getBrakeInspectionById: async (id: number): Promise<AirBrakeInspectionDto> => {
      return request<AirBrakeInspectionDto>(`/trailer-air-brakes-suspension/brakes/${id}`);
    },

    createBrakeInspection: async (payload: CreateAirBrakeInspectionRequest): Promise<AirBrakeInspectionDto> => {
      return request<AirBrakeInspectionDto>('/trailer-air-brakes-suspension/brakes', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSuspensionCalibrations: async (companyId: number, trailerNumber?: string): Promise<SuspensionCalibrationDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (trailerNumber) q.set('trailerNumber', trailerNumber);
      return request<SuspensionCalibrationDto[]>(`/trailer-air-brakes-suspension/suspensions?${q.toString()}`);
    },

    getSuspensionCalibrationById: async (id: number): Promise<SuspensionCalibrationDto> => {
      return request<SuspensionCalibrationDto>(`/trailer-air-brakes-suspension/suspensions/${id}`);
    },

    createSuspensionCalibration: async (payload: CreateSuspensionCalibrationRequest): Promise<SuspensionCalibrationDto> => {
      return request<SuspensionCalibrationDto>('/trailer-air-brakes-suspension/suspensions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getPneumaticValves: async (companyId: number, valveType?: string): Promise<PneumaticValveConfigDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (valveType) q.set('valveType', valveType);
      return request<PneumaticValveConfigDto[]>(`/trailer-air-brakes-suspension/valves?${q.toString()}`);
    },

    createPneumaticValve: async (payload: CreatePneumaticValveConfigRequest): Promise<PneumaticValveConfigDto> => {
      return request<PneumaticValveConfigDto>('/trailer-air-brakes-suspension/valves', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getNom068Certifications: async (companyId: number, trailerNumber?: string): Promise<TrailerNom068CertificationDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (trailerNumber) q.set('trailerNumber', trailerNumber);
      return request<TrailerNom068CertificationDto[]>(`/trailer-air-brakes-suspension/certifications?${q.toString()}`);
    },

    createNom068Certification: async (payload: CreateNom068CertificationRequest): Promise<TrailerNom068CertificationDto> => {
      return request<TrailerNom068CertificationDto>('/trailer-air-brakes-suspension/certifications', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAuditLogs: async (companyId: number, trailerNumber?: string): Promise<TrailerBrakeAuditLogDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (trailerNumber) q.set('trailerNumber', trailerNumber);
      return request<TrailerBrakeAuditLogDto[]>(`/trailer-air-brakes-suspension/audit-logs?${q.toString()}`);
    },
  },
};
