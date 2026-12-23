// Vortex ERP - Modular Engine Types Part 72
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { ExternalWorkOrderStatus, MaintenanceType, PurchaseDestinationType, RequisitionStatus, WorkshopAppointmentStatus, WorkshopTaskStatus } from './engineCoreTypes';
import type { CreateWorkshopTaskSparePartRequirementRequest, WorkshopStandardTaskDto } from './engineTypesPart071';

export interface CreateWorkshopStandardTaskRequest {
  maintenanceRoutinePlanId?: number;
  taskCode: string;
  taskName: string;
  specialtyCategory: string;
  description: string;
  standardMinutes: number;
  standardLaborRatePerHour: number;
  requiresSpareParts: boolean;
  isMandatorySecurityPoint: boolean;
  requiredParts?: CreateWorkshopTaskSparePartRequirementRequest[];
}

export interface MaintenanceRoutinePlanDto {
  id: number;
  companyId: number;
  routineCode: string;
  routineName: string;
  vehicleTargetType: string;
  everyKilometers: number;
  everyEngineHours: number;
  everyDays: number;
  warningNoticeKm1: number;
  warningNoticeKm2: number;
  estimatedStandardCost: number;
  estimatedDurationMinutes: number;
  blocksVehicleOnOverdue: boolean;
  notes: string;
  isActive: boolean;
  tasks: WorkshopStandardTaskDto[];
}

export interface CreateMaintenanceRoutinePlanRequest {
  routineCode: string;
  routineName: string;
  vehicleTargetType: string;
  everyKilometers: number;
  everyEngineHours: number;
  everyDays: number;
  warningNoticeKm1: number;
  warningNoticeKm2: number;
  estimatedStandardCost: number;
  estimatedDurationMinutes: number;
  blocksVehicleOnOverdue: boolean;
  notes: string;
}

export interface CreateWorkshopAppointmentRequest {
  unitId: number;
  economicNumber: string;
  vehicleType: string;
  workshopFacilityId: number;
  workshopName: string;
  scheduledDateTimeUtc: string;
  serviceType: MaintenanceType;
  routinePlanId?: number;
  bayAssigned: string;
  operatorName: string;
  reasonForVisit: string;
  notes: string;
}

export interface UpdateWorkshopAppointmentStatusRequest {
  status: WorkshopAppointmentStatus;
  generatedWorkOrderId?: number;
  notes?: string;
}

export interface ExternalWorkshopOrderDto {
  id: number;
  companyId: number;
  externalOrderFolio: string;
  unitId: number;
  economicNumber: string;
  currentOdometerKm: number;
  vendorSupplierId: number;
  vendorSupplierName: string;
  vendorRfc: string;
  vendorContactPhone: string;
  breakdownLocation: string;
  failureDescription: string;
  quotedAmount: number;
  authorizedAmount: number;
  serviceDateUtc: string;
  promisedDeliveryDateUtc?: string;
  actualReceivedDateUtc?: string;
  receivingTechnician: string;
  authorizedByUser: string;
  secondAuthorizedByUser?: string;
  authorizationDigitalSealSha256: string;
  status: ExternalWorkOrderStatus;
  associatedCxPInvoiceUuid?: string;
  invoicedAmountFinal: number;
  inspectionChecklistResult: string;
  notes: string;
}

export interface CreateExternalWorkshopOrderRequest {
  unitId: number;
  economicNumber: string;
  currentOdometerKm: number;
  vendorSupplierId: number;
  vendorSupplierName: string;
  vendorRfc: string;
  vendorContactPhone: string;
  breakdownLocation: string;
  failureDescription: string;
  quotedAmount: number;
  serviceDateUtc: string;
  promisedDeliveryDateUtc?: string;
  notes: string;
}

export interface AuthorizeExternalWorkshopOrderRequest {
  authorizedAmount: number;
  authorizedByUser: string;
  secondAuthorizedByUser?: string;
}

export interface ReceiveExternalWorkshopOrderRequest {
  actualReceivedDateUtc: string;
  receivingTechnician: string;
  invoicedAmountFinal: number;
  associatedCxPInvoiceUuid?: string;
  inspectionChecklistResult: string;
  notes: string;
}

export interface WorkshopMechanicTimeLogDto {
  id: number;
  companyId: number;
  workOrderId: number;
  workOrderFolio: string;
  workshopStandardTaskId: number;
  taskName: string;
  mechanicEmployeeId: number;
  mechanicEmployeeNumber: string;
  mechanicName: string;
  assistantMechanicName?: string;
  startDateTimeUtc: string;
  endDateTimeUtc?: string;
  actualMinutesElapsed: number;
  standardMinutesAllocated: number;
  efficiencyPercentage: number;
  taskStatus: WorkshopTaskStatus;
  diagnosticNotes: string;
}

export interface StartWorkshopTaskTimeLogRequest {
  workOrderId: number;
  workOrderFolio: string;
  workshopStandardTaskId: number;
  mechanicEmployeeId: number;
  mechanicEmployeeNumber: string;
  mechanicName: string;
  assistantMechanicName?: string;
  diagnosticNotes: string;
}

export interface FinishWorkshopTaskTimeLogRequest {
  taskStatus: WorkshopTaskStatus;
  diagnosticNotes: string;
}

export interface WorkshopDashboardSummaryDto {
  companyId: number;
  openWorkOrdersCount: number;
  scheduledAppointmentsCount: number;
  activeExternalOrdersCount: number;
  activeMechanicsInServiceCount: number;
  totalMaintenanceCostMonth: number;
  overduePreventiveVehiclesCount: number;
}

export interface PurchaseRequisitionItemDto {
  id: number;
  purchaseRequisitionId: number;
  itemCode: string;
  description: string;
  partNumber: string;
  quantityRequested: number;
  quantityApproved: number;
  quantityFilled: number;
  unitOfMeasure: string;
  estimatedUnitPrice: number;
  estimatedTotal: number;
  notes: string;
}

export interface PurchaseRequisitionDto {
  id: number;
  companyId: number;
  folio: string;
  requestedByEmployeeId: number;
  requestedByEmployeeName: string;
  department: string;
  destinationType: PurchaseDestinationType;
  targetUnitNumber: string;
  costCenterCode: string;
  requestDateUtc: string;
  requiredDateUtc: string;
  justification: string;
  status: RequisitionStatus;
  authorizedByUser?: string;
  authorizedAtUtc?: string;
  estimatedSubtotal: number;
  estimatedTax: number;
  estimatedTotal: number;
  items: PurchaseRequisitionItemDto[];
}

export interface CreatePurchaseRequisitionItemRequest {
  itemCode: string;
  description: string;
  partNumber?: string;
  quantityRequested: number;
  unitOfMeasure?: string;
  estimatedUnitPrice: number;
  notes?: string;
}

export interface CreatePurchaseRequisitionRequest {
  companyId: number;
  requestedByEmployeeId: number;
  requestedByEmployeeName: string;
  department: string;
  destinationType: PurchaseDestinationType;
  targetUnitNumber: string;
  costCenterCode: string;
  requiredDateUtc: string;
  justification: string;
  items: CreatePurchaseRequisitionItemRequest[];
}
