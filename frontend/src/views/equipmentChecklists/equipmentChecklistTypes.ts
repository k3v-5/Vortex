import {
  EquipmentChecklistKpisDto,
  EquipmentChecklistTemplateDto,
  EquipmentChecklistExecutionDto,
  EquipmentActionPlanDto,
  WorkshopTaskMasterDto,
  TaskClassificationDto,
  PreventativeClassificationDto,
  ScheduledTaskAssignmentDto,
  WorkshopToolItemDto,
  YardContainerInventoryDto,
  ServiceRequestTicketDto,
  AssemblyPreparationBundleDto
} from '../../types/modular-engine';

export type {
  EquipmentChecklistKpisDto,
  EquipmentChecklistTemplateDto,
  EquipmentChecklistExecutionDto,
  EquipmentActionPlanDto,
  WorkshopTaskMasterDto,
  TaskClassificationDto,
  PreventativeClassificationDto,
  ScheduledTaskAssignmentDto,
  WorkshopToolItemDto,
  YardContainerInventoryDto,
  ServiceRequestTicketDto,
  AssemblyPreparationBundleDto
};

export interface EquipmentChecklistsViewProps {
  companyId?: number;
}

export interface ExecutionFormState {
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

export interface ApproveFormState {
  approvedBy: string;
  supervisorDigitalSignature: string;
  notes: string;
}

export interface TemplateFormState {
  code: string;
  title: string;
  equipmentType: string;
  category: string;
  description: string;
  sectionsJson: string;
  requiresSupervisorSign: boolean;
  estimatedDurationMinutes: number;
}

export interface ActionPlanFormState {
  executionId: number;
  equipmentEconomicNumber: string;
  severity: string;
  rootCause: string;
  correctiveAction: string;
  assignedToTechnician: string;
  targetCompletionDateUtc: string;
  linkedWorkOrderId: number | null;
}

export interface ResolvePlanFormState {
  resolutionNotes: string;
  technicianName: string;
}

export interface TaskMasterFormState {
  taskCode: string;
  name: string;
  targetEquipmentType: string;
  taskClassificationId: number | null;
  preventativeClassificationId: number | null;
  standardHours: number;
  estimatedLaborCostMxn: number;
  requiresCertification: boolean;
  blocksVehicleDispatch: boolean;
  standardOperatingProcedure: string;
}

export interface ScheduleTaskFormState {
  taskMasterId: number;
  equipmentEconomicNumber: string;
  workOrderId: number | null;
  assignedTechnician: string;
  scheduledDateUtc: string;
  technicianNotes: string;
}

export interface ToolFormState {
  toolCode: string;
  name: string;
  serialNumber: string;
  brand: string;
  model: string;
  toolType: string;
  acquisitionCostMxn: number;
  requiresCalibration: boolean;
  lastCalibrationUtc: string;
  currentLocationOrBay: string;
}

export interface AssignToolFormState {
  assignedToTechnician: string;
  expectedReturnDateUtc: string;
  handoverCondition: string;
  supervisedBy: string;
}

export interface ReturnToolFormState {
  assignmentId: number;
  returnCondition: string;
  supervisedBy: string;
}

export interface ContainerFormState {
  containerNumber: string;
  containerType: string;
  shippingLineOwner: string;
  entryCondition: string;
  hasStructuralDamage: boolean;
  damageDescription: string;
  yardBayLocation: string;
  inspectedBy: string;
}

export interface ServiceRequestFormState {
  equipmentEconomicNumber: string;
  serviceCategory: string;
  failureDescription: string;
  reportedBy: string;
  priority: string;
  currentLocationOrKm: string;
}

export interface AssemblyBundleFormState {
  bundleCode: string;
  name: string;
  componentType: string;
  totalCostMxn: number;
  piecesCount: number;
  preparedByTechnician: string;
  technicalSpecifications: string;
}
