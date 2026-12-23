// Vortex ERP - Modular Engine Types Part 187
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { LabelThermalFieldDto } from './engineTypesPart188';

export interface AutomaticReplenishmentMovementDto {
  id: number;
  companyId: number;
  replenishmentFolio: string;
  cashFundId: number;
  cashFundName: string;
  custodianEmployeeId: number;
  custodianFullName: string;
  requestedAmountMxn: number;
  approvedAmountMxn: number;
  status: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  disapprovedBy?: string;
  disapprovedAtUtc?: string;
  disapprovalReason?: string;
  notes?: string;
}

export interface CreateAutomaticReplenishmentMovementRequest {
  companyId: number;
  cashFundId: number;
  cashFundName: string;
  custodianEmployeeId: number;
  custodianFullName: string;
  requestedAmountMxn: number;
  notes?: string;
}

export interface DisapproveReplenishmentRequest {
  replenishmentId: number;
  disapprovedByUser: string;
  disapprovalReason: string;
}

export interface IndustrialFormulaDto {
  id: number;
  folio: string;
  code: string;
  name: string;
  outputProductId: number;
  outputProductName: string;
  quantity: number;
  measurementUnitId: number;
  measurementUnitCode: string;
  totalAmount: number;
  totalWeightKg: number;
  averageCost: number;
  status: string;
  statusFormula: string;
  companyId: number;
  createdAtUtc: string;
  createdBy: string;
  details: IndustrialFormulaDetailDto[];
}

export interface IndustrialFormulaDetailDto {
  id: number;
  formulaId: number;
  ingredientProductId: number;
  ingredientCode: string;
  ingredientName: string;
  requiredQuantity: number;
  unitPrice: number;
  totalPrice: number;
  measurementUnitId: number;
  measurementUnitCode: string;
  conversionFactor: number;
  scrapTolerancePercentage: number;
  status: string;
}

export interface CreateIndustrialFormulaRequest {
  code: string;
  name: string;
  outputProductId: number;
  outputProductName: string;
  quantity: number;
  measurementUnitId: number;
  measurementUnitCode: string;
  totalWeightKg: number;
  details: CreateIndustrialFormulaDetailItem[];
}

export interface CreateIndustrialFormulaDetailItem {
  ingredientProductId: number;
  ingredientCode: string;
  ingredientName: string;
  requiredQuantity: number;
  unitPrice: number;
  measurementUnitId: number;
  measurementUnitCode: string;
  conversionFactor: number;
  scrapTolerancePercentage: number;
}

export interface ProductionBatchMixDto {
  id: number;
  folio: number;
  formulaId: number;
  formulaFolio: string;
  targetProductId: number;
  targetProductName: string;
  warehouseId: number;
  warehouseName: string;
  scheduledQuantity: number;
  confirmedQuantity: number;
  measurementUnitId: number;
  measurementUnitName: string;
  preparationDate: string;
  status: string;
  preparationStatus: string;
  responsibleUserId?: number;
  responsibleUserName?: string;
  finalizedAtUtc?: string;
  finalizedBy?: string;
  companyId: number;
  createdAtUtc: string;
  details: ProductionBatchMixDetailDto[];
}

export interface ProductionBatchMixDetailDto {
  id: number;
  mixId: number;
  formulaId: number;
  ingredientProductId: number;
  ingredientCode: string;
  ingredientName: string;
  plannedQuantity: number;
  finalActualQuantity: number;
  unitPrice: number;
  totalPrice: number;
  measurementUnitId: number;
  measurementUnitName: string;
  status: string;
}

export interface CreateProductionBatchMixRequest {
  formulaId: number;
  targetProductId: number;
  targetProductName: string;
  warehouseId: number;
  warehouseName: string;
  scheduledQuantity: number;
  measurementUnitId: number;
  measurementUnitName: string;
  preparationDate: string;
  responsibleUserId?: number;
  responsibleUserName?: string;
}

export interface ConfirmMixPreparationRequest {
  confirmedQuantity: number;
  comments?: string;
  supervisorAuthorizationCode?: string;
}

export interface ProductKitMasterDto {
  id: number;
  kitCode: string;
  name: string;
  description: string;
  estimatedTotalCost: number;
  status: string;
  companyId: number;
  createdAtUtc: string;
  items: ProductKitItemDto[];
}

export interface ProductKitItemDto {
  id: number;
  kitId: number;
  productId: number;
  productCode: string;
  productName: string;
  quantity: number;
  measurementUnitId: number;
  measurementUnitCode: string;
  unitCost: number;
  isRequired: boolean;
  status: string;
}

export interface CreateProductKitMasterRequest {
  kitCode: string;
  name: string;
  description: string;
  items: CreateProductKitItemRequest[];
}

export interface CreateProductKitItemRequest {
  productId: number;
  productCode: string;
  productName: string;
  quantity: number;
  measurementUnitId: number;
  measurementUnitCode: string;
  unitCost: number;
  isRequired: boolean;
}

export interface WarrantyCardCgiDto {
  id: number;
  cardNumber: string;
  activationDate: string;
  expirationDate?: string;
  associatedProductId?: number;
  associatedProductCode: string;
  associatedProductName: string;
  supplierOrVendor: string;
  comments: string;
  status: string;
  companyId: number;
  createdAtUtc: string;
}

export interface CreateWarrantyCardCgiRequest {
  cardNumber: string;
  activationDate: string;
  associatedProductId?: number;
  associatedProductCode?: string;
  associatedProductName?: string;
  supplierOrVendor: string;
  comments?: string;
}

export interface LabelThermalTemplateDto {
  id: number;
  templateName: string;
  labelType: string;
  widthMm: number;
  heightMm: number;
  isDefault: boolean;
  status: string;
  companyId: number;
  createdAtUtc: string;
  fields: LabelThermalFieldDto[];
}
