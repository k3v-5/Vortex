import {
  WorkshopWorkOrderDto,
  CreateWorkshopWorkOrderPayload,
  WorkOrderPartRequisitionDto,
  CreatePartRequisitionPayload,
  MechanicLaborActionDto,
  CreateMechanicLaborActionPayload,
  WarehouseStorageLocationDto,
  CreateWarehouseStorageLocationPayload,
  CatalogPartProductItemDto,
  CreateCatalogPartProductPayload,
  PreconfiguredMaintenanceKitDto,
  CreateMaintenanceKitPayload,
  WorkshopAndWarehouseKpisDto,
} from '../../types/modular-engine';

export type WorkshopTabKey = 'ordenes' | 'refacciones' | 'operarios' | 'bodegas' | 'productos' | 'kits';

export interface WorkshopAndWarehouseViewProps {
  companyId?: number;
}

export type {
  WorkshopWorkOrderDto,
  CreateWorkshopWorkOrderPayload,
  WorkOrderPartRequisitionDto,
  CreatePartRequisitionPayload,
  MechanicLaborActionDto,
  CreateMechanicLaborActionPayload,
  WarehouseStorageLocationDto,
  CreateWarehouseStorageLocationPayload,
  CatalogPartProductItemDto,
  CreateCatalogPartProductPayload,
  PreconfiguredMaintenanceKitDto,
  CreateMaintenanceKitPayload,
  WorkshopAndWarehouseKpisDto,
};
