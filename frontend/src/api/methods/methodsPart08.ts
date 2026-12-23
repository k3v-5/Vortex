// Vortex ERP - API methodsPart08
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AcknowledgeDriverLogAlertRequest, ConfirmRouteFuelVoucherRequest, CreateDiagnosticTroubleCodeRequest, CreateFuelStorageTankRequest, CreateInspectionRequest, CreateMaintenanceWorkshopRequest, CreateManeuverVoucherRequest, CreateRouteFuelVoucherRequest, CreateTollBoothRequest, CreateYardTankRefillRequest, DiagnosticTroubleCodeDto, DispenseFuelTransactionRequest, DriverElectronicLogRecordDto, EcmTelematicsIngestionDto, FuelDispenserTransactionDto, FuelInvoiceReconciliationDto, FuelManagementSummaryDto, FuelStorageTankDto, LoadingUnloadingManeuverVoucherDto, MaintenanceWorkshopDto, PhysicalMechanicalInspectionDto, PredictiveMaintenanceSummaryDto, RecordEcmTelematicsRequest, RecordTollCrossingRequest, RegisterDriverDutyStatusRequest, RegisterSctPermitRequest, RegisterVehicleTollTagRequest, RouteFuelVoucherDto, RunFuelReconciliationRequest, RunTollInvoiceReconciliationRequest, SctRegulatoryPermitDto, TollAndManeuverSummaryDto, TollBoothDto, TollCrossingTransactionDto, TollInvoiceReconciliationDto, UpdateTankTelemetryRequest, VehicleTollTagDto, YardTankRefillDto } from '../../types/modular-engine';

export const methodsPart08 = {
getNormativeInspections: async (params?: { inspectionType?: string; overallResult?: string; isOutOfService?: boolean }): Promise<PhysicalMechanicalInspectionDto[]> => {
    const q = new URLSearchParams();
    if (params?.inspectionType) q.set('inspectionType', params.inspectionType);
    if (params?.overallResult) q.set('overallResult', params.overallResult);
    if (params?.isOutOfService !== undefined) q.set('isOutOfService', String(params.isOutOfService));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PhysicalMechanicalInspectionDto[]>(`/normative-compliance/inspections${query}`);
  },

getNormativeInspectionById: async (id: number): Promise<PhysicalMechanicalInspectionDto> => {
    return request<PhysicalMechanicalInspectionDto>(`/normative-compliance/inspections/${id}`);
  },

createNormativeInspection: async (payload: CreateInspectionRequest): Promise<PhysicalMechanicalInspectionDto> => {
    return request<PhysicalMechanicalInspectionDto>('/normative-compliance/inspections', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getDriverElectronicLogs: async (params?: { operatorId?: number; onlyAlerts?: boolean }): Promise<DriverElectronicLogRecordDto[]> => {
    const q = new URLSearchParams();
    if (params?.operatorId) q.set('operatorId', String(params.operatorId));
    if (params?.onlyAlerts !== undefined) q.set('onlyAlerts', String(params.onlyAlerts));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<DriverElectronicLogRecordDto[]>(`/normative-compliance/electronic-logs${query}`);
  },

getCurrentOperatorDutyStatus: async (operatorId: number): Promise<DriverElectronicLogRecordDto> => {
    return request<DriverElectronicLogRecordDto>(`/normative-compliance/electronic-logs/operator/${operatorId}/current-status`);
  },

registerDriverDutyStatus: async (payload: RegisterDriverDutyStatusRequest): Promise<DriverElectronicLogRecordDto> => {
    return request<DriverElectronicLogRecordDto>('/normative-compliance/electronic-logs', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

acknowledgeDriverLogAlert: async (id: number, payload: AcknowledgeDriverLogAlertRequest): Promise<DriverElectronicLogRecordDto> => {
    return request<DriverElectronicLogRecordDto>(`/normative-compliance/electronic-logs/${id}/acknowledge`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSctPermits: async (params?: { permitType?: string; status?: string }): Promise<SctRegulatoryPermitDto[]> => {
    const q = new URLSearchParams();
    if (params?.permitType) q.set('permitType', params.permitType);
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<SctRegulatoryPermitDto[]>(`/normative-compliance/permits${query}`);
  },

registerSctPermit: async (payload: RegisterSctPermitRequest): Promise<SctRegulatoryPermitDto> => {
    return request<SctRegulatoryPermitDto>('/normative-compliance/permits', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getFuelManagementSummary: async (): Promise<FuelManagementSummaryDto> => {
    return request<FuelManagementSummaryDto>('/fuel-management/summary');
  },

getFuelStorageTanks: async (): Promise<FuelStorageTankDto[]> => {
    return request<FuelStorageTankDto[]>('/fuel-management/tanks');
  },

getFuelStorageTankById: async (id: number): Promise<FuelStorageTankDto> => {
    return request<FuelStorageTankDto>(`/fuel-management/tanks/${id}`);
  },

createFuelStorageTank: async (payload: CreateFuelStorageTankRequest): Promise<FuelStorageTankDto> => {
    return request<FuelStorageTankDto>('/fuel-management/tanks', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateTankTelemetry: async (id: number, payload: UpdateTankTelemetryRequest): Promise<FuelStorageTankDto> => {
    return request<FuelStorageTankDto>(`/fuel-management/tanks/${id}/telemetry`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getYardTankRefills: async (): Promise<YardTankRefillDto[]> => {
    return request<YardTankRefillDto[]>('/fuel-management/refills');
  },

createYardTankRefill: async (payload: CreateYardTankRefillRequest): Promise<YardTankRefillDto> => {
    return request<YardTankRefillDto>('/fuel-management/refills', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getFuelDispenserTransactions: async (unitId?: number): Promise<FuelDispenserTransactionDto[]> => {
    const q = unitId ? `?unitId=${unitId}` : '';
    return request<FuelDispenserTransactionDto[]>(`/fuel-management/dispensers/transactions${q}`);
  },

dispenseFuelTransaction: async (payload: DispenseFuelTransactionRequest): Promise<FuelDispenserTransactionDto> => {
    return request<FuelDispenserTransactionDto>('/fuel-management/dispensers/dispense', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getRouteFuelVouchers: async (status?: string): Promise<RouteFuelVoucherDto[]> => {
    const q = status ? `?status=${encodeURIComponent(status)}` : '';
    return request<RouteFuelVoucherDto[]>(`/fuel-management/vouchers${q}`);
  },

createRouteFuelVoucher: async (payload: CreateRouteFuelVoucherRequest): Promise<RouteFuelVoucherDto> => {
    return request<RouteFuelVoucherDto>('/fuel-management/vouchers', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

confirmRouteFuelVoucher: async (id: number, payload: ConfirmRouteFuelVoucherRequest): Promise<RouteFuelVoucherDto> => {
    return request<RouteFuelVoucherDto>(`/fuel-management/vouchers/${id}/confirm`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getFuelReconciliations: async (): Promise<FuelInvoiceReconciliationDto[]> => {
    return request<FuelInvoiceReconciliationDto[]>('/fuel-management/reconciliations');
  },

runFuelReconciliation: async (payload: RunFuelReconciliationRequest): Promise<FuelInvoiceReconciliationDto> => {
    return request<FuelInvoiceReconciliationDto>('/fuel-management/reconciliations/run', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTollsSummary: async (): Promise<TollAndManeuverSummaryDto> => {
    return request<TollAndManeuverSummaryDto>('/tolls-and-maneuvers/summary');
  },

getTollBooths: async (): Promise<TollBoothDto[]> => {
    return request<TollBoothDto[]>('/tolls-and-maneuvers/booths');
  },

getTollBoothById: async (id: number): Promise<TollBoothDto> => {
    return request<TollBoothDto>(`/tolls-and-maneuvers/booths/${id}`);
  },

createTollBooth: async (payload: CreateTollBoothRequest): Promise<TollBoothDto> => {
    return request<TollBoothDto>('/tolls-and-maneuvers/booths', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getVehicleTollTags: async (unitId?: number): Promise<VehicleTollTagDto[]> => {
    const q = unitId ? `?unitId=${unitId}` : '';
    return request<VehicleTollTagDto[]>(`/tolls-and-maneuvers/tags${q}`);
  },

registerVehicleTollTag: async (payload: RegisterVehicleTollTagRequest): Promise<VehicleTollTagDto> => {
    return request<VehicleTollTagDto>('/tolls-and-maneuvers/tags', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTollCrossings: async (unitId?: number, auditStatus?: string): Promise<TollCrossingTransactionDto[]> => {
    const params = new URLSearchParams();
    if (unitId) params.append('unitId', unitId.toString());
    if (auditStatus) params.append('auditStatus', auditStatus);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<TollCrossingTransactionDto[]>(`/tolls-and-maneuvers/crossings${q}`);
  },

recordTollCrossing: async (payload: RecordTollCrossingRequest): Promise<TollCrossingTransactionDto> => {
    return request<TollCrossingTransactionDto>('/tolls-and-maneuvers/crossings', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getManeuverVouchers: async (status?: string): Promise<LoadingUnloadingManeuverVoucherDto[]> => {
    const q = status ? `?status=${encodeURIComponent(status)}` : '';
    return request<LoadingUnloadingManeuverVoucherDto[]>(`/tolls-and-maneuvers/maneuvers${q}`);
  },

createManeuverVoucher: async (payload: CreateManeuverVoucherRequest): Promise<LoadingUnloadingManeuverVoucherDto> => {
    return request<LoadingUnloadingManeuverVoucherDto>('/tolls-and-maneuvers/maneuvers', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeManeuverVoucher: async (id: number): Promise<LoadingUnloadingManeuverVoucherDto> => {
    return request<LoadingUnloadingManeuverVoucherDto>(`/tolls-and-maneuvers/maneuvers/${id}/authorize`, {
      method: 'POST',
    });
  },

getTollReconciliations: async (): Promise<TollInvoiceReconciliationDto[]> => {
    return request<TollInvoiceReconciliationDto[]>('/tolls-and-maneuvers/reconciliations');
  },

runTollInvoiceReconciliation: async (payload: RunTollInvoiceReconciliationRequest): Promise<TollInvoiceReconciliationDto> => {
    return request<TollInvoiceReconciliationDto>('/tolls-and-maneuvers/reconciliations/run', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPredictiveMaintenanceSummary: async (): Promise<PredictiveMaintenanceSummaryDto> => {
    return request<PredictiveMaintenanceSummaryDto>('/predictive-maintenance/summary');
  },

getMaintenanceWorkshops: async (): Promise<MaintenanceWorkshopDto[]> => {
    return request<MaintenanceWorkshopDto[]>('/predictive-maintenance/workshops');
  },

createMaintenanceWorkshop: async (payload: CreateMaintenanceWorkshopRequest): Promise<MaintenanceWorkshopDto> => {
    return request<MaintenanceWorkshopDto>('/predictive-maintenance/workshops', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getDiagnosticTroubleCodes: async (systemCategory?: string): Promise<DiagnosticTroubleCodeDto[]> => {
    const q = systemCategory ? `?systemCategory=${encodeURIComponent(systemCategory)}` : '';
    return request<DiagnosticTroubleCodeDto[]>(`/predictive-maintenance/dtcs${q}`);
  },

createDiagnosticTroubleCode: async (payload: CreateDiagnosticTroubleCodeRequest): Promise<DiagnosticTroubleCodeDto> => {
    return request<DiagnosticTroubleCodeDto>('/predictive-maintenance/dtcs', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

recordEcmTelematics: async (payload: RecordEcmTelematicsRequest): Promise<EcmTelematicsIngestionDto> => {
    return request<EcmTelematicsIngestionDto>('/predictive-maintenance/telematics', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
