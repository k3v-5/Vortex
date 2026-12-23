// Vortex ERP - Modular Engine Types Part 178
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateEquipmentChecklistExecutionRequest {
  templateId: number;
  equipmentEconomicNumber: string;
  equipmentType: string;
  inspectorName: string;
  locationYardOrBase: string;
  answersJson: string;
  scorePercentage: number;
  totalItemsChecked: number;
  totalDefectsFound: number;
  inspectorDigitalSignature: string;
  generalNotes: string;
}

export interface ApproveEquipmentChecklistRequest {
  id: number;
  approvedBy: string;
  supervisorDigitalSignature: string;
  notes: string;
}

export interface EquipmentActionPlanDto {
  id: number;
  companyId: number;
  folio: string;
  executionId: number;
  equipmentEconomicNumber: string;
  severity: string;
  rootCause: string;
  correctiveAction: string;
  assignedToTechnician: string;
  targetCompletionDateUtc: string;
  actualCompletionDateUtc?: string | null;
  status: string;
  resolutionNotes: string;
  linkedWorkOrderId?: number | null;
}

export interface CreateEquipmentActionPlanRequest {
  executionId: number;
  equipmentEconomicNumber: string;
  severity: string;
  rootCause: string;
  correctiveAction: string;
  assignedToTechnician: string;
  targetCompletionDateUtc: string;
  linkedWorkOrderId?: number | null;
}

export interface ResolveEquipmentActionPlanRequest {
  id: number;
  resolutionNotes: string;
  technicianName: string;
}

export interface WorkshopTaskMasterDto {
  id: number;
  companyId: number;
  taskCode: string;
  name: string;
  targetEquipmentType: string;
  taskClassificationId?: number | null;
  preventativeClassificationId?: number | null;
  standardHours: number;
  estimatedLaborCostMxn: number;
  requiresCertification: boolean;
  blocksVehicleDispatch: boolean;
  isActive: boolean;
  standardOperatingProcedure: string;
}

export interface CreateWorkshopTaskMasterRequest {
  taskCode: string;
  name: string;
  targetEquipmentType: string;
  taskClassificationId?: number | null;
  preventativeClassificationId?: number | null;
  standardHours: number;
  estimatedLaborCostMxn: number;
  requiresCertification: boolean;
  blocksVehicleDispatch: boolean;
  standardOperatingProcedure: string;
}

export interface TaskClassificationDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  vehicleSystem: string;
  description: string;
  isActive: boolean;
}

export interface PreventativeClassificationDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  intervalKilometers: number;
  intervalDays: number;
  severityLevel: string;
  scopeDescription: string;
  isActive: boolean;
}

export interface ScheduledTaskAssignmentDto {
  id: number;
  companyId: number;
  assignmentFolio: string;
  taskMasterId: number;
  equipmentEconomicNumber: string;
  workOrderId?: number | null;
  assignedTechnician: string;
  scheduledDateUtc: string;
  startedAtUtc?: string | null;
  completedAtUtc?: string | null;
  status: string;
  actualLaborHours: number;
  technicianNotes: string;
}

export interface CreateScheduledTaskAssignmentRequest {
  taskMasterId: number;
  equipmentEconomicNumber: string;
  workOrderId?: number | null;
  assignedTechnician: string;
  scheduledDateUtc: string;
  technicianNotes: string;
}

export interface WorkshopToolItemDto {
  id: number;
  companyId: number;
  toolCode: string;
  name: string;
  serialNumber: string;
  brand: string;
  model: string;
  toolType: string;
  acquisitionCostMxn: number;
  requiresCalibration: boolean;
  lastCalibrationUtc?: string | null;
  nextCalibrationDueUtc?: string | null;
  status: string;
  currentLocationOrBay: string;
}

export interface CreateWorkshopToolItemRequest {
  toolCode: string;
  name: string;
  serialNumber: string;
  brand: string;
  model: string;
  toolType: string;
  acquisitionCostMxn: number;
  requiresCalibration: boolean;
  lastCalibrationUtc?: string | null;
  currentLocationOrBay: string;
}

export interface ToolAssignmentRecordDto {
  id: number;
  companyId: number;
  toolId: number;
  assignedToTechnician: string;
  handoverDateUtc: string;
  expectedReturnDateUtc: string;
  actualReturnDateUtc?: string | null;
  status: string;
  handoverCondition: string;
  returnCondition: string;
  supervisedBy: string;
}

export interface AssignToolRequest {
  toolId: number;
  assignedToTechnician: string;
  expectedReturnDateUtc: string;
  handoverCondition: string;
  supervisedBy: string;
}

export interface ReturnToolRequest {
  assignmentId: number;
  returnCondition: string;
  supervisedBy: string;
}

export interface YardContainerInventoryDto {
  id: number;
  companyId: number;
  containerNumber: string;
  containerType: string;
  shippingLineOwner: string;
  entryDateUtc: string;
  entryCondition: string;
  hasStructuralDamage: boolean;
  damageDescription: string;
  yardBayLocation: string;
  status: string;
  inspectedBy: string;
}

export interface CreateYardContainerInventoryRequest {
  containerNumber: string;
  containerType: string;
  shippingLineOwner: string;
  entryCondition: string;
  hasStructuralDamage: boolean;
  damageDescription: string;
  yardBayLocation: string;
  inspectedBy: string;
}

export interface ServiceRequestTicketDto {
  id: number;
  companyId: number;
  folio: string;
  equipmentEconomicNumber: string;
  serviceCategory: string;
  failureDescription: string;
  reportedBy: string;
  requestDateUtc: string;
  priority: string;
  status: string;
  currentLocationOrKm: string;
  linkedWorkOrderId?: number | null;
}

export interface CreateServiceRequestTicketRequest {
  equipmentEconomicNumber: string;
  serviceCategory: string;
  failureDescription: string;
  reportedBy: string;
  priority: string;
  currentLocationOrKm: string;
}
