// Vortex ERP - API methodsPart32
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AssignParkingSlotCommand, AuthorizePayrollEnginePeriodRequest, CalculateDemurrageResultDto, CalculatePayrollEngineReceiptRequest, CreateInspectionDamageEvidenceCommand, CreateMaintenanceRoutinePlanRequest, CreateNom068PhysicalInspectionCommand, CreatePayrollEngineDeductionRequest, CreatePayrollEnginePerceptionRequest, CreatePayrollEnginePeriodRequest, CreatePhysicalInspectionFormatCommand, CreatePreTripInspectionRecordCommand, InspectionDamageEvidenceDto, MaintenanceRoutinePlanDto, Nom068PhysicalInspectionDto, PagedResult, PayrollEngineDashboardSummaryDto, PayrollEngineDeductionCatalogDto, PayrollEngineGrossNetSimulationRequest, PayrollEngineGrossNetSimulationResponse, PayrollEnginePerceptionCatalogDto, PayrollEnginePeriodDto, PayrollEngineReceiptDto, PhysicalInspectionDashboardSummaryDto, PhysicalInspectionFormatDto, PreTripInspectionRecordDto, ReleaseParkingSlotCommand, SaveYardDemurrageTariffCommand, StampPayrollEngineReceiptResponse, VerifyTirePressureCommand, VerifyTirePressureResult, YardDemurrageTariffDto, YardManagementKpisDto, YardParkingSlotDto } from '../../types/modular-engine';

export const methodsPart32 = {
getYardParkingSlots: async (yardId: number): Promise<YardParkingSlotDto[]> => {
    return request<YardParkingSlotDto[]>(`/yard-management-system/parking-slots?yardId=${yardId}`);
  },

assignParkingSlot: async (command: AssignParkingSlotCommand): Promise<YardParkingSlotDto> => {
    return request<YardParkingSlotDto>('/yard-management-system/parking-slots/assign', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

releaseParkingSlot: async (command: ReleaseParkingSlotCommand): Promise<YardParkingSlotDto> => {
    return request<YardParkingSlotDto>('/yard-management-system/parking-slots/release', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getYardDemurrageTariffs: async (yardId?: number): Promise<YardDemurrageTariffDto[]> => {
    const q = yardId ? `?yardId=${yardId}` : '';
    return request<YardDemurrageTariffDto[]>(`/yard-management-system/demurrage-tariffs${q}`);
  },

saveYardDemurrageTariff: async (command: SaveYardDemurrageTariffCommand): Promise<YardDemurrageTariffDto> => {
    return request<YardDemurrageTariffDto>('/yard-management-system/demurrage-tariffs', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

calculateDemurrage: async (
    yardId: number,
    customerId: number,
    equipmentNumber: string,
    arrivalUtc: string,
    departureUtc: string
  ): Promise<CalculateDemurrageResultDto> => {
    const params = new URLSearchParams({
      yardId: yardId.toString(),
      customerId: customerId.toString(),
      equipmentNumber,
      arrivalUtc,
      departureUtc,
    });
    return request<CalculateDemurrageResultDto>(`/yard-management-system/demurrage/calculate?${params.toString()}`);
  },

getYardKpis: async (): Promise<YardManagementKpisDto> => {
    return request<YardManagementKpisDto>('/yard-management-system/kpis');
  },

getNom068Formats: async (companyId?: number): Promise<PhysicalInspectionFormatDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PhysicalInspectionFormatDto[]>(`/physical-mechanical-inspections/formats${q}`);
  },

createNom068Format: async (command: CreatePhysicalInspectionFormatCommand, companyId?: number): Promise<PhysicalInspectionFormatDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PhysicalInspectionFormatDto>(`/physical-mechanical-inspections/formats${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getNom068Inspections: async (companyId?: number, page = 1, pageSize = 10, searchTerm?: string): Promise<PagedResult<Nom068PhysicalInspectionDto>> => {
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (companyId) params.append('companyId', String(companyId));
    if (searchTerm) params.append('searchTerm', searchTerm);
    return request<PagedResult<Nom068PhysicalInspectionDto>>(`/physical-mechanical-inspections/inspections?${params.toString()}`);
  },

getNom068InspectionById: async (id: number, companyId?: number): Promise<Nom068PhysicalInspectionDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<Nom068PhysicalInspectionDto>(`/physical-mechanical-inspections/inspections/${id}${q}`);
  },

createNom068Inspection: async (command: CreateNom068PhysicalInspectionCommand, companyId?: number): Promise<Nom068PhysicalInspectionDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<Nom068PhysicalInspectionDto>(`/physical-mechanical-inspections/inspections${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getNom068PreTrips: async (companyId?: number, page = 1, pageSize = 10, searchTerm?: string): Promise<PagedResult<PreTripInspectionRecordDto>> => {
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (companyId) params.append('companyId', String(companyId));
    if (searchTerm) params.append('searchTerm', searchTerm);
    return request<PagedResult<PreTripInspectionRecordDto>>(`/physical-mechanical-inspections/pre-trips?${params.toString()}`);
  },

getNom068PreTripById: async (id: number, companyId?: number): Promise<PreTripInspectionRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PreTripInspectionRecordDto>(`/physical-mechanical-inspections/pre-trips/${id}${q}`);
  },

createNom068PreTrip: async (command: CreatePreTripInspectionRecordCommand, companyId?: number): Promise<PreTripInspectionRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PreTripInspectionRecordDto>(`/physical-mechanical-inspections/pre-trips${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

addNom068DamageEvidence: async (inspectionId: number, command: CreateInspectionDamageEvidenceCommand, companyId?: number): Promise<InspectionDamageEvidenceDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<InspectionDamageEvidenceDto>(`/physical-mechanical-inspections/inspections/${inspectionId}/evidences${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getNom068DamageEvidences: async (inspectionId: number, companyId?: number): Promise<InspectionDamageEvidenceDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<InspectionDamageEvidenceDto[]>(`/physical-mechanical-inspections/inspections/${inspectionId}/evidences${q}`);
  },

verifyNom068TirePressure: async (command: VerifyTirePressureCommand, companyId?: number): Promise<VerifyTirePressureResult> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VerifyTirePressureResult>(`/physical-mechanical-inspections/verify-tire-pressure${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getNom068DashboardSummary: async (companyId?: number): Promise<PhysicalInspectionDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PhysicalInspectionDashboardSummaryDto>(`/physical-mechanical-inspections/dashboard-summary${q}`);
  },

getPayrollEnginePeriods: async (fiscalYear?: number, companyId?: number): Promise<PayrollEnginePeriodDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (fiscalYear) params.append('fiscalYear', fiscalYear.toString());
    const query = params.toString() ? `?${params.toString()}` : '';
    return request<PayrollEnginePeriodDto[]>(`/payroll-engine/periods${query}`);
  },

createPayrollEnginePeriod: async (command: CreatePayrollEnginePeriodRequest, companyId?: number): Promise<PayrollEnginePeriodDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEnginePeriodDto>(`/payroll-engine/periods${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getPayrollEnginePeriodById: async (id: number, companyId?: number): Promise<PayrollEnginePeriodDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEnginePeriodDto>(`/payroll-engine/periods/${id}${q}`);
  },

authorizePayrollEnginePeriod: async (id: number, command: AuthorizePayrollEnginePeriodRequest, companyId?: number): Promise<PayrollEnginePeriodDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEnginePeriodDto>(`/payroll-engine/periods/${id}/authorize${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

stampAllPayrollEngineReceipts: async (periodId: number, companyId?: number): Promise<{ stampedReceiptsCount: number }> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<{ stampedReceiptsCount: number }>(`/payroll-engine/periods/${periodId}/stamp-all${q}`, {
      method: 'POST',
    });
  },

getPayrollEngineReceiptsByPeriod: async (periodId: number, companyId?: number): Promise<PayrollEngineReceiptDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEngineReceiptDto[]>(`/payroll-engine/periods/${periodId}/receipts${q}`);
  },

calculatePayrollEngineReceipt: async (command: CalculatePayrollEngineReceiptRequest, companyId?: number): Promise<PayrollEngineReceiptDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEngineReceiptDto>(`/payroll-engine/receipts/calculate${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getPayrollEngineReceiptById: async (id: number, companyId?: number): Promise<PayrollEngineReceiptDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEngineReceiptDto>(`/payroll-engine/receipts/${id}${q}`);
  },

stampPayrollEngineReceipt: async (id: number, companyId?: number): Promise<StampPayrollEngineReceiptResponse> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<StampPayrollEngineReceiptResponse>(`/payroll-engine/receipts/${id}/stamp${q}`, {
      method: 'POST',
    });
  },

getPayrollEnginePerceptions: async (companyId?: number): Promise<PayrollEnginePerceptionCatalogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEnginePerceptionCatalogDto[]>(`/payroll-engine/perceptions${q}`);
  },

createPayrollEnginePerception: async (command: CreatePayrollEnginePerceptionRequest, companyId?: number): Promise<PayrollEnginePerceptionCatalogDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEnginePerceptionCatalogDto>(`/payroll-engine/perceptions${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getPayrollEngineDeductions: async (companyId?: number): Promise<PayrollEngineDeductionCatalogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEngineDeductionCatalogDto[]>(`/payroll-engine/deductions${q}`);
  },

createPayrollEngineDeduction: async (command: CreatePayrollEngineDeductionRequest, companyId?: number): Promise<PayrollEngineDeductionCatalogDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEngineDeductionCatalogDto>(`/payroll-engine/deductions${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

simulatePayrollEngineGrossNet: async (command: PayrollEngineGrossNetSimulationRequest, companyId?: number): Promise<PayrollEngineGrossNetSimulationResponse> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEngineGrossNetSimulationResponse>(`/payroll-engine/simulate-gross-net${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getPayrollEngineDashboardSummary: async (companyId?: number): Promise<PayrollEngineDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollEngineDashboardSummaryDto>(`/payroll-engine/dashboard-summary${q}`);
  },

getWorkshopRoutines: async (companyId?: number): Promise<MaintenanceRoutinePlanDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MaintenanceRoutinePlanDto[]>(`/workshop/routines${q}`);
  },

createWorkshopRoutine: async (command: CreateMaintenanceRoutinePlanRequest, companyId?: number): Promise<MaintenanceRoutinePlanDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MaintenanceRoutinePlanDto>(`/workshop/routines${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },
};
