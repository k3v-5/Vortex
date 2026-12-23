import type {
  ToolEquipmentCategoryDto,
  CreateToolEquipmentCategoryRequest,
  ToolEquipmentItemDto,
  CreateToolEquipmentItemRequest,
  ToolEquipmentAssignmentDto,
  ToolEquipmentAssignmentItemDto,
  CreateToolEquipmentAssignmentRequest,
  ReturnToolEquipmentAssignmentRequest,
  TransferCustodyRequest,
  CustodyTransferHistoryDto,
  VehicleAccessoryAuditRecordDto,
  CreateVehicleAccessoryAuditRequest,
  ToolEquipmentSummaryKpisDto,
} from '../../types/modular-engine';

export type {
  ToolEquipmentCategoryDto,
  CreateToolEquipmentCategoryRequest,
  ToolEquipmentItemDto,
  CreateToolEquipmentItemRequest,
  ToolEquipmentAssignmentDto,
  ToolEquipmentAssignmentItemDto,
  CreateToolEquipmentAssignmentRequest,
  ReturnToolEquipmentAssignmentRequest,
  TransferCustodyRequest,
  CustodyTransferHistoryDto,
  VehicleAccessoryAuditRecordDto,
  CreateVehicleAccessoryAuditRequest,
  ToolEquipmentSummaryKpisDto,
};

export type ToolAssignmentTabType = 'assignments' | 'items' | 'categories' | 'audits' | 'report';

export interface EmployeeToolAssignmentViewProps {
  companyId?: number;
}

export interface AssignmentItemRowState {
  toolEquipmentItemId: number;
  quantity: number;
  unitCost: number;
  condition: number;
  obs: string;
}

export interface AssignmentFormState {
  assignmentType: number;
  employeeId: number;
  employeeFullName: string;
  employeePosition: string;
  unitId: number;
  unitPlateOrEco: string;
  notes: string;
  responsibleSignerName: string;
  selectedItems: AssignmentItemRowState[];
}

export interface StatusNotification {
  type: 'success' | 'error';
  text: string;
}
