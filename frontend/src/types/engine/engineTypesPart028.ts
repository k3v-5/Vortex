// Vortex ERP - Modular Engine Types Part 28
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CartaPorteCfdiType, CartaPorteStatus, CorporateAddendaType } from './engineTypesPart027';

export interface AddCargoItemDto {
  cartaPorteDocumentId: number;
  satProductServiceCode: string;
  stccCode?: string;
  description: string;
  quantity: number;
  satUnitCode: string;
  unitMeasurementDescription: string;
  weightInKg: number;
  isHazardousMaterial: boolean;
  hazardousMaterialKey?: string;
  packagingTypeKey?: string;
  customsTariffFraction?: string;
  foreignTradeUuid?: string;
  currency: string;
  estimatedCommercialValue: number;
  dimensionsDimensionsCm?: string;
  logisticsBatchNumber?: string;
}

export interface AddLocationStopDto {
  cartaPorteDocumentId: number;
  locationType: string;
  sequenceOrder: number;
  locationIdSat: string;
  senderReceiverRfc: string;
  senderReceiverName: string;
  estimatedDepartureArrivalUtc: string;
  distanceCoveredKm: number;
  streetAddress: string;
  exteriorNumber: string;
  neighborhoodColonia: string;
  postalCode: string;
  municipalityCity: string;
  stateCodeSat: string;
  countryCodeSat: string;
}

export interface AttachCorporateAddendaDto {
  cartaPorteDocumentId: number;
  addendaType: CorporateAddendaType;
  customerIdentifier: string;
  vendorNumber: string;
  purchaseOrderNumber: string;
  deliveryRemisionNumber?: string;
  distributionCenterCedis?: string;
  destinationStoreCode?: string;
  customXmlPayload?: string;
}

export interface StampCartaPorteDto {
  cartaPorteDocumentId: number;
  pacProvider: string;
}

export interface CancelCartaPorteDto {
  cartaPorteDocumentId: number;
  cancellationReasonCode: string;
  replacementUuid?: string;
  cancelledBy: string;
}

export interface ValidateThirdPartyCartaPorteDto {
  companyId: number;
  thirdPartyCarrierId?: number;
  providerRfc: string;
  providerBusinessName: string;
  satUuid: string;
  idCCP?: string;
  stampedDate: string;
  subtotalFreight: number;
  vatTransferred16: number;
  vatRetained4: number;
}

export interface CartaPorteDashboardSummaryDto {
  totalCartaPorteIssued: number;
  totalCartaPorteStamped: number;
  totalCartaPorteCancelled: number;
  totalCartaPorteDrafts: number;
  totalFreightBilled: number;
  totalTonnageTransportedKg: number;
  totalHazMatShipments: number;
  totalAddendasInjected: number;
  totalThirdPartyValidated: number;
  totalThirdPartyApprovedAmount: number;
}

export interface MassDownloadRequestDto {
  companyId: number;
  startDateUtc: string;
  endDateUtc: string;
  status?: CartaPorteStatus;
  cfdiType?: CartaPorteCfdiType;
  customerRfc?: string;
}

export interface MassDownloadPackageDto {
  downloadId: string;
  totalDocumentsFound: number;
  zipArchiveFileName: string;
  xmlCount: number;
  pdfCount: number;
  acusesSatCount: number;
  generatedAtUtc: string;
  downloadUrl: string;
}

export type WarehouseStoreType =
  | 'General'
  | 'WorkshopSpareParts'
  | 'DieselFuelTank'
  | 'UreaAdBlue'
  | 'TiresAndRims'
  | 'InTransitTransfer'
  | 'ConsignmentSupplier'
  | 'ScrapAndObsolete';

export type WarehouseInboundStatus =
  | 'PendingInspection'
  | 'QualityInspected'
  | 'ReceivedAndStocked'
  | 'DiscrepancyHeld'
  | 'Rejected';

export type WarehouseDispatchType =
  | 'WorkshopWorkOrder'
  | 'InterWarehouseTransfer'
  | 'DirectVehicleAssignment'
  | 'ExternalSale'
  | 'ShrinkageWasteAdjustment'
  | 'WarrantyReturnToVendor';

export type WarehouseDispatchStatus =
  | 'Draft'
  | 'Authorized'
  | 'Dispatched'
  | 'TransitToWarehouse'
  | 'DeliveredAndClosed'
  | 'Cancelled';

export type PhysicalAuditType =
  | 'CyclicHighValueSku'
  | 'FullAnnualWallToWall'
  | 'RandomSampling'
  | 'LossPreventionInvestigation';

export type PhysicalAuditStatus =
  | 'Scheduled'
  | 'CountingInProgress'
  | 'PendingSupervisorAuthorization'
  | 'ReconciledAndAdjusted'
  | 'Cancelled';

export type KardexMovementType =
  | 'InitialInventory'
  | 'SupplierPurchaseReceipt'
  | 'WorkOrderDispatch'
  | 'InterWarehouseOutbound'
  | 'InterWarehouseInbound'
  | 'CycleAuditPositiveAdjustment'
  | 'CycleAuditNegativeAdjustment'
  | 'VendorReturn'
  | 'ScrapDecommission';

export interface WarehouseStoreDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  warehouseType: WarehouseStoreType;
  streetAddress: string;
  city: string;
  state: string;
  telephone: string;
  managerEmployeeId?: number;
  managerName: string;
  storageCapacityM3: number;
  isDefault: boolean;
  isActive: boolean;
  accountingAccountCode: string;
  notes: string;
  totalActiveSkusCount: number;
  totalValuationAmount: number;
}

export interface CreateWarehouseStoreDto {
  companyId: number;
  code: string;
  name: string;
  warehouseType: WarehouseStoreType;
  streetAddress: string;
  city: string;
  state: string;
  telephone: string;
  managerEmployeeId?: number;
  managerName: string;
  storageCapacityM3: number;
  isDefault: boolean;
  accountingAccountCode: string;
  notes?: string;
}

export interface CreateWarehouseStockItemDto {
  companyId: number;
  warehouseStoreId: number;
  productCode: string;
  description: string;
  productCategory: string;
  unitOfMeasure: string;
  initialStock: number;
  minimumStock: number;
  maximumStock: number;
  reorderPoint: number;
  aisle: string;
  rack: string;
  shelf: string;
  binLocation: string;
  unitCost: number;
}

export interface WarehouseInboundItemDto {
  id: number;
  warehouseInboundReceiptId: number;
  productCode: string;
  description: string;
  unitOfMeasure: string;
  quantityReceived: number;
  unitCost: number;
  totalCost: number;
  batchNumber: string;
  serialNumber: string;
  targetShelfLocation: string;
}
