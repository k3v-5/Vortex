// Vortex ERP - API methodsPart31
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { ApproveRouteCommand, AssignTagToVehicleCommand, ClientCommercialRouteDto, CompleteShuntMovementCommand, ConfigureRouteLegsSequenceCommand, CreateClientCommercialRouteCommand, CreateConcessionaireStatementCommand, CreateMasterRouteCommand, CreateRouteLegCommand, CreateShuntMovementCommand, CreateYardFacilityCommand, ImportTollCrossingsCommand, MasterRouteDto, ReconcileStatementWithInvoiceCommand, ReconcileTollCrossingCommand, RecordMovementTrackingCommand, RecordRouteLegExecutionCommand, RegisterGatePassCommand, RegisterTollTagCommand, ResolveDiscrepancyCommand, RouteLegDto, RouteLegExecutionLogDto, RouteLegSequenceDto, RouteOperationalParameterDto, RoutePlanningKpisDto, SaveRouteOperationalParametersCommand, TollAuditKpisDto, TollConcessionaireStatementDto, TollCrossingEventDto, TollCrossingStatus, TollDiscrepancyAuditDto, TollDiscrepancyResolution, TollTagDto, UpdateClientCommercialRouteCommand, UpdateMasterRouteCommand, UpdateRouteLegCommand, UpdateYardFacilityCommand, VehicleTagAssignmentDto, YardFacilityDto, YardMovementTrackingDto, YardShuntMovementDto, YardVehicleCheckInDto } from '../../types/modular-engine';

export const methodsPart31 = {
getTollAuditTags: async (): Promise<TollTagDto[]> => {
    return request<TollTagDto[]>('/toll-audit/tags');
  },

registerTollAuditTag: async (payload: RegisterTollTagCommand): Promise<TollTagDto> => {
    return request<TollTagDto>('/toll-audit/tags', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getVehicleTagAssignments: async (vehicleId?: number): Promise<VehicleTagAssignmentDto[]> => {
    const q = vehicleId !== undefined ? `?vehicleId=${vehicleId}` : '';
    return request<VehicleTagAssignmentDto[]>(`/toll-audit/vehicle-assignments${q}`);
  },

assignTagToVehicle: async (payload: AssignTagToVehicleCommand): Promise<VehicleTagAssignmentDto> => {
    return request<VehicleTagAssignmentDto>('/toll-audit/vehicle-assignments', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

importTollCrossings: async (payload: ImportTollCrossingsCommand): Promise<TollCrossingEventDto[]> => {
    return request<TollCrossingEventDto[]>('/toll-audit/crossings/import', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getElectronicTollCrossings: async (status?: TollCrossingStatus, economicNumber?: string): Promise<TollCrossingEventDto[]> => {
    const q = new URLSearchParams();
    if (status) q.set('status', status);
    if (economicNumber) q.set('economicNumber', economicNumber);
    const qs = q.toString() ? `?${q.toString()}` : '';
    return request<TollCrossingEventDto[]>(`/toll-audit/crossings${qs}`);
  },

reconcileElectronicTollCrossing: async (payload: ReconcileTollCrossingCommand): Promise<TollCrossingEventDto> => {
    return request<TollCrossingEventDto>('/toll-audit/crossings/reconcile', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTollDiscrepancies: async (resolution?: TollDiscrepancyResolution): Promise<TollDiscrepancyAuditDto[]> => {
    const q = resolution ? `?resolution=${resolution}` : '';
    return request<TollDiscrepancyAuditDto[]>(`/toll-audit/discrepancies${q}`);
  },

resolveTollDiscrepancy: async (payload: ResolveDiscrepancyCommand): Promise<TollDiscrepancyAuditDto> => {
    return request<TollDiscrepancyAuditDto>('/toll-audit/discrepancies/resolve', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTollStatements: async (): Promise<TollConcessionaireStatementDto[]> => {
    return request<TollConcessionaireStatementDto[]>('/toll-audit/statements');
  },

createTollStatement: async (payload: CreateConcessionaireStatementCommand): Promise<TollConcessionaireStatementDto> => {
    return request<TollConcessionaireStatementDto>('/toll-audit/statements', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reconcileTollStatement: async (payload: ReconcileStatementWithInvoiceCommand): Promise<TollConcessionaireStatementDto> => {
    return request<TollConcessionaireStatementDto>('/toll-audit/statements/reconcile', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTollAuditKpis: async (): Promise<TollAuditKpisDto> => {
    return request<TollAuditKpisDto>('/toll-audit/kpis');
  },

getPlannedMasterRoutes: async (): Promise<MasterRouteDto[]> => {
    return request<MasterRouteDto[]>('/route-planning/routes');
  },

getPlannedMasterRouteById: async (id: number): Promise<MasterRouteDto> => {
    return request<MasterRouteDto>(`/route-planning/routes/${id}`);
  },

createPlannedMasterRoute: async (payload: CreateMasterRouteCommand): Promise<MasterRouteDto> => {
    return request<MasterRouteDto>('/route-planning/routes', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updatePlannedMasterRoute: async (id: number, payload: UpdateMasterRouteCommand): Promise<MasterRouteDto> => {
    return request<MasterRouteDto>(`/route-planning/routes/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

approvePlannedMasterRoute: async (id: number, payload: ApproveRouteCommand): Promise<MasterRouteDto> => {
    return request<MasterRouteDto>(`/route-planning/routes/${id}/approve`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getRoutePlanningLegs: async (): Promise<RouteLegDto[]> => {
    return request<RouteLegDto[]>('/route-planning/legs');
  },

getRoutePlanningLegById: async (id: number): Promise<RouteLegDto> => {
    return request<RouteLegDto>(`/route-planning/legs/${id}`);
  },

createRoutePlanningLeg: async (payload: CreateRouteLegCommand): Promise<RouteLegDto> => {
    return request<RouteLegDto>('/route-planning/legs', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateRoutePlanningLeg: async (id: number, payload: UpdateRouteLegCommand): Promise<RouteLegDto> => {
    return request<RouteLegDto>(`/route-planning/legs/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getRouteLegsSequence: async (routeId: number): Promise<RouteLegSequenceDto[]> => {
    return request<RouteLegSequenceDto[]>(`/route-planning/routes/${routeId}/legs-sequence`);
  },

configureRouteLegsSequence: async (routeId: number, payload: ConfigureRouteLegsSequenceCommand): Promise<RouteLegSequenceDto[]> => {
    return request<RouteLegSequenceDto[]>(`/route-planning/routes/${routeId}/legs-sequence`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getClientCommercialRoutes: async (customerId?: number): Promise<ClientCommercialRouteDto[]> => {
    const q = customerId ? `?customerId=${customerId}` : '';
    return request<ClientCommercialRouteDto[]>(`/route-planning/client-commercial-routes${q}`);
  },

createClientCommercialRoute: async (payload: CreateClientCommercialRouteCommand): Promise<ClientCommercialRouteDto> => {
    return request<ClientCommercialRouteDto>('/route-planning/client-commercial-routes', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateClientCommercialRoute: async (id: number, payload: UpdateClientCommercialRouteCommand): Promise<ClientCommercialRouteDto> => {
    return request<ClientCommercialRouteDto>(`/route-planning/client-commercial-routes/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getRouteOperationalParameters: async (routeId: number): Promise<RouteOperationalParameterDto> => {
    return request<RouteOperationalParameterDto>(`/route-planning/routes/${routeId}/parameters`);
  },

saveRouteOperationalParameters: async (routeId: number, payload: SaveRouteOperationalParametersCommand): Promise<RouteOperationalParameterDto> => {
    return request<RouteOperationalParameterDto>(`/route-planning/routes/${routeId}/parameters`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getRouteLegExecutionLogs: async (tripAssignmentId?: number): Promise<RouteLegExecutionLogDto[]> => {
    const q = tripAssignmentId ? `?tripAssignmentId=${tripAssignmentId}` : '';
    return request<RouteLegExecutionLogDto[]>(`/route-planning/leg-execution-logs${q}`);
  },

recordRouteLegExecution: async (payload: RecordRouteLegExecutionCommand): Promise<RouteLegExecutionLogDto> => {
    return request<RouteLegExecutionLogDto>('/route-planning/leg-execution-logs', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getRoutePlanningKpis: async (): Promise<RoutePlanningKpisDto> => {
    return request<RoutePlanningKpisDto>('/route-planning/kpis');
  },

getYardFacilities: async (): Promise<YardFacilityDto[]> => {
    return request<YardFacilityDto[]>('/yard-management-system/yards');
  },

getYardFacilityById: async (id: number): Promise<YardFacilityDto> => {
    return request<YardFacilityDto>(`/yard-management-system/yards/${id}`);
  },

createYardFacility: async (command: CreateYardFacilityCommand): Promise<YardFacilityDto> => {
    return request<YardFacilityDto>('/yard-management-system/yards', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

updateYardFacility: async (id: number, command: UpdateYardFacilityCommand): Promise<YardFacilityDto> => {
    return request<YardFacilityDto>(`/yard-management-system/yards/${id}`, {
      method: 'PUT',
      body: JSON.stringify(command),
    });
  },

getYardCheckIns: async (yardId?: number): Promise<YardVehicleCheckInDto[]> => {
    const q = yardId ? `?yardId=${yardId}` : '';
    return request<YardVehicleCheckInDto[]>(`/yard-management-system/check-ins${q}`);
  },

registerGatePass: async (command: RegisterGatePassCommand): Promise<YardVehicleCheckInDto> => {
    return request<YardVehicleCheckInDto>('/yard-management-system/check-ins', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getYardShuntMovements: async (yardId?: number): Promise<YardShuntMovementDto[]> => {
    const q = yardId ? `?yardId=${yardId}` : '';
    return request<YardShuntMovementDto[]>(`/yard-management-system/shunt-movements${q}`);
  },

createShuntMovement: async (command: CreateShuntMovementCommand): Promise<YardShuntMovementDto> => {
    return request<YardShuntMovementDto>('/yard-management-system/shunt-movements', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

completeShuntMovement: async (id: number, command: CompleteShuntMovementCommand): Promise<YardShuntMovementDto> => {
    return request<YardShuntMovementDto>(`/yard-management-system/shunt-movements/${id}/complete`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getYardMovementTrackings: async (shuntMovementId?: number): Promise<YardMovementTrackingDto[]> => {
    const q = shuntMovementId ? `?shuntMovementId=${shuntMovementId}` : '';
    return request<YardMovementTrackingDto[]>(`/yard-management-system/movement-trackings${q}`);
  },

recordMovementTracking: async (command: RecordMovementTrackingCommand): Promise<YardMovementTrackingDto> => {
    return request<YardMovementTrackingDto>('/yard-management-system/movement-trackings', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },
};
