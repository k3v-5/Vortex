import {
  MaintenanceRoutinePlanDto,
  CreateMaintenanceRoutinePlanRequest,
  WorkshopStandardTaskDto,
  CreateWorkshopStandardTaskRequest,
  WorkshopAppointmentDto,
  CreateWorkshopAppointmentRequest,
  ExternalWorkshopOrderDto,
  CreateExternalWorkshopOrderRequest,
  AuthorizeExternalWorkshopOrderRequest,
  ReceiveExternalWorkshopOrderRequest,
  WorkshopMechanicTimeLogDto,
  StartWorkshopTaskTimeLogRequest,
  FinishWorkshopTaskTimeLogRequest,
  WorkshopDashboardSummaryDto,
  MaintenanceType,
  WorkshopTaskStatus,
  ExternalWorkOrderStatus,
  WorkshopAppointmentStatus
} from '../../types/modular-engine';

export interface WorkshopManagementViewProps {
  companyId?: number;
}

export const VEHICLE_TARGET_OPTIONS = [
  { value: 'Tractocamion', label: 'Tractocamión Quinta Rueda' },
  { value: 'Remolque', label: 'Remolque / Caja Seca / Refrigerada' },
  { value: 'Chasis', label: 'Chasis Portacontenedor' },
  { value: 'Utilitario', label: 'Vehículo Utilitario' },
];

export const SPECIALTY_OPTIONS = [
  { value: 'MecanicaGeneral', label: 'Mecánica General' },
  { value: 'SistemaFrenos', label: 'Sistema de Frenos' },
  { value: 'ElectricoMotor', label: 'Eléctrico y Motor' },
  { value: 'SuspensionDireccion', label: 'Suspensión y Dirección' },
  { value: 'LlantasAlineacion', label: 'Llantas y Alineación' },
];

export const SERVICE_TYPE_OPTIONS = [
  { value: String(MaintenanceType.Preventivo), label: 'Preventivo' },
  { value: String(MaintenanceType.Correctivo), label: 'Correctivo' },
  { value: String(MaintenanceType.Predictivo), label: 'Predictivo' },
  { value: String(MaintenanceType.EmergenciaRuta), label: 'Emergencia en Ruta' },
];

export const APPOINTMENT_STATUS_OPTIONS = [
  { value: String(WorkshopAppointmentStatus.Programada), label: 'Programada' },
  { value: String(WorkshopAppointmentStatus.Confirmada), label: 'Confirmada' },
  { value: String(WorkshopAppointmentStatus.UnidadEnPatio), label: 'Unidad en Patio' },
  { value: String(WorkshopAppointmentStatus.Cancelada), label: 'Cancelada' },
];

export const FINISH_STATUS_OPTIONS = [
  { value: String(WorkshopTaskStatus.Terminado), label: 'Terminado (100% Concluido)' },
  { value: String(WorkshopTaskStatus.Pausado), label: 'Pausado (Falta de Refacciones / Turno)' },
  { value: String(WorkshopTaskStatus.Cancelado), label: 'Cancelado' },
];

export type {
  MaintenanceRoutinePlanDto,
  CreateMaintenanceRoutinePlanRequest,
  WorkshopStandardTaskDto,
  CreateWorkshopStandardTaskRequest,
  WorkshopAppointmentDto,
  CreateWorkshopAppointmentRequest,
  ExternalWorkshopOrderDto,
  CreateExternalWorkshopOrderRequest,
  AuthorizeExternalWorkshopOrderRequest,
  ReceiveExternalWorkshopOrderRequest,
  WorkshopMechanicTimeLogDto,
  StartWorkshopTaskTimeLogRequest,
  FinishWorkshopTaskTimeLogRequest,
  WorkshopDashboardSummaryDto,
};

export {
  MaintenanceType,
  WorkshopTaskStatus,
  ExternalWorkOrderStatus,
  WorkshopAppointmentStatus
};
