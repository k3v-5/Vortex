import type {
  WorkOrderSummary,
  WorkOrderDetails,
  CreateWorkOrderPayload,
  AddWorkOrderTaskPayload,
  AddWorkOrderPartPayload,
  LookupItem,
} from '../../types/modular-engine';

export interface WorkOrdersViewProps {
  companyId?: number;
}

export type {
  WorkOrderSummary,
  WorkOrderDetails,
  CreateWorkOrderPayload,
  AddWorkOrderTaskPayload,
  AddWorkOrderPartPayload,
  LookupItem,
};
