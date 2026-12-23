// Vortex ERP - Modular Engine Types Part 135
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface OrderPickupStopData {
  id: number;
  companyId: number;
  shippingOrderId: number;
  sequenceNumber: number;
  facilityName: string;
  address: string;
  postalCode: string;
  city: string;
  state: string;
  scheduledPickupDateUtc: string;
  actualPickupDateUtc?: string;
  contactPerson: string;
  contactPhone: string;
  stopStatus: string;
  notes: string;
  pickedUpProducts: OrderPickupProductItemData[];
}

export interface OrderPickupProductItemData {
  id: number;
  pickupStopId: number;
  productId: number;
  pickedUpQuantity: number;
  pickedUpWeightKg: number;
  sealNumber: string;
  receptionEvidenceFolio: string;
}

export interface PendingInvoicingOrderSummaryData {
  shippingOrderId: number;
  orderFolio: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  routeName: string;
  dispatchDateUtc: string;
  totalPendingInvoicingAmount: number;
  currency: string;
  pricingItemsCount: number;
  productsCount: number;
  operationalStatus: string;
  hasSpecialB1Tariff: boolean;
}

export interface ShippingOrderPricingKpiSummaryData {
  totalPendingInvoicingAmount: number;
  totalPendingOrdersCount: number;
  specializedCofeprisOrdersCount: number;
  internationalBondedOrdersCount: number;
  chemicalTankerOrdersCount: number;
  modifiedPricingItemsCount: number;
}

export interface UpdateOrderPricingPayload {
  shippingOrderId: number;
  orderFolio: string;
  chargeConceptId: number;
  chargeConceptCode: string;
  chargeConceptDescription: string;
  newSubtotal: number;
  taxIvaPercentage: number;
  taxRetIvaPercentage: number;
  currency: string;
  modificationReason: string;
  isSpecialB1Tariff: boolean;
  authorizedBy: string;
}

export interface AddSpecializedProductPayload {
  shippingOrderId: number;
  productName: string;
  satProductCode: string;
  tariffFraction: string;
  quantity: number;
  unitOfMeasure: string;
  grossWeightKg: number;
  netWeightKg: number;
  packagingType: string;
  isHazardousMaterial: boolean;
  hazardousMaterialCode: string;
  cargoSector: string;
}

export interface RegisterCofeprisDetailPayload {
  shippingOrderId: number;
  productId: number;
  sanitaryRegistrationNumber: string;
  batchNumber: string;
  expirationDate: string;
  requiredTemperatureMinC: number;
  requiredTemperatureMaxC: number;
  pharmaceuticalForm: string;
  issuingLaboratory: string;
  requiresArmedEscort: boolean;
}

export interface RegisterInternationalCargoPayload {
  shippingOrderId: number;
  productId: number;
  customsDeclarationNumber: string;
  customsOfficeCode: string;
  customsBrokerPatent: string;
  customsRegimeCode: string;
  countryOfOrigin: string;
  declaredCustomsValueUsd: number;
  usCustomsManifestUuid: string;
}

export interface RegisterTankerDetailPayload {
  shippingOrderId: number;
  productId: number;
  tankerType: string;
  compartmentCount: number;
  vaporPressurePsi: number;
  washCertificateFolio: string;
  washCertificateDateUtc: string;
  washingStationName: string;
  domeSecuritySeal1: string;
  dischargeValveSecuritySeal: string;
  isFoodGradeCertified: boolean;
}

export interface AddPickupStopPayload {
  shippingOrderId: number;
  sequenceNumber: number;
  facilityName: string;
  address: string;
  postalCode: string;
  city: string;
  state: string;
  scheduledPickupDateUtc: string;
  contactPerson: string;
  contactPhone: string;
  notes: string;
}

export interface WarehouseLocationItem {
  id: number;
  companyId: number;
  warehouseCode: string;
  warehouseName: string;
  warehouseType: string;
  address: string;
  city: string;
  state: string;
  isWorkshop: boolean;
  isConsignment: boolean;
  isTransitTransfer: boolean;
  isDieselDispenser: boolean;
  isUreaDispenser: boolean;
  status: string;
}

export interface WarehousePartCatalogItem {
  id: number;
  companyId: number;
  warehouseId: number;
  warehouseCode: string;
  partNumber: string;
  description: string;
  category: string;
  currentStock: number;
  minimumStock: number;
  maximumStock: number;
  reorderPoint: number;
  averageUnitCost: number;
  lastPurchasePrice: number;
  currency: string;
  binLocation: string;
  unitOfMeasure: string;
  isConsignment: boolean;
  consignmentVendorId?: number;
  consignmentVendorName?: string;
  requiresSerialNumberTracking: boolean;
  isBelowMinimumAlert: boolean;
}

export interface WarehouseRequisitionItemDto {
  id: number;
  requisitionId: number;
  partItemId: number;
  partNumber: string;
  description: string;
  requestedQuantity: number;
  dispatchedQuantity: number;
  unitCost: number;
  lineTotal: number;
  itemStatus: string;
}

export interface WarehouseRequisitionItem {
  id: number;
  companyId: number;
  requisitionFolio: string;
  warehouseId: number;
  workOrderId?: number;
  workOrderFolio?: string;
  unitEconomicNumber?: string;
  requestedBy: string;
  priority: string;
  requisitionStatus: string;
  totalEstimatedCost: number;
  notes: string;
  authorizedBy?: string;
  authorizationDateUtc?: string;
  createdAtUtc: string;
  items: WarehouseRequisitionItemDto[];
}

export interface WarehouseStockMovementItem {
  id: number;
  companyId: number;
  movementFolio: string;
  warehouseId: number;
  movementType: string;
  partItemId: number;
  partNumber: string;
  description: string;
  quantity: number;
  unitCost: number;
  totalAmount: number;
  referenceFolio: string;
  serialNumber?: string;
  recipientPerson: string;
  movementDateUtc: string;
  notes: string;
}

export interface WarehouseMaterialRecoveryItem {
  id: number;
  companyId: number;
  recoveryFolio: string;
  warehouseId: number;
  originalPartNumber: string;
  recoveredDescription: string;
  originWorkOrderId?: number;
  originUnitEconomicNumber?: string;
  recoveryCondition: string;
  assignedValuationAmount: number;
  status: string;
  inspectionTechnician?: string;
  notes: string;
}
