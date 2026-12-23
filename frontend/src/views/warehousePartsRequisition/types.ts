import type {
  WarehouseLocationItem,
  WarehousePartCatalogItem,
  WarehouseRequisitionItem,
  WarehouseStockMovementItem,
  WarehouseMaterialRecoveryItem,
  WarehouseInterTransferItem,
  WarehouseConsignmentReconciliationItem,
  WarehousePartsKpiSummary,
  CreatePartItemPayload,
  CreateWarehouseRequisitionPayload,
  RegisterStockMovementPayload,
  RegisterMaterialRecoveryPayload,
  CreateInterTransferPayload,
  CreateConsignmentReconciliationPayload,
  LookupItem,
} from '../../types/modular-engine';

export type WarehousePartsTab =
  | 'parts-catalog'
  | 'requisitions'
  | 'movements'
  | 'recoveries-transfers'
  | 'consignments'
  | 'browsers'
  | 'lookups';

export interface WarehousePartsRequisitionViewProps {
  companyId?: number;
}

export type {
  WarehouseLocationItem,
  WarehousePartCatalogItem,
  WarehouseRequisitionItem,
  WarehouseStockMovementItem,
  WarehouseMaterialRecoveryItem,
  WarehouseInterTransferItem,
  WarehouseConsignmentReconciliationItem,
  WarehousePartsKpiSummary,
  CreatePartItemPayload,
  CreateWarehouseRequisitionPayload,
  RegisterStockMovementPayload,
  RegisterMaterialRecoveryPayload,
  CreateInterTransferPayload,
  CreateConsignmentReconciliationPayload,
  LookupItem,
};
