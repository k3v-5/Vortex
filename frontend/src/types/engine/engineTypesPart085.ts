// Vortex ERP - Modular Engine Types Part 85
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CargoItemDto, CreateCargoItemRequest, EdiTransactionDto, VehicleAssignmentDto } from './engineTypesPart084';

export interface IngestEdi204Request {
  partnerCode: string;
  controlNumber: string;
  rawEdiPayload: string;
  customerName: string;
  originLocation: string;
  destinationLocation: string;
  scheduledLoadingDate: string;
  scheduledDeliveryDate: string;
  totalWeightKg: number;
  bookingReference?: string;
  containerNumber?: string;
}

export interface RespondEdi990Request {
  acknowledgementCode: string;
  reasonNotes?: string;
}

export interface DocumentAttachmentDto {
  id: number;
  shippingOrderId: number;
  documentCategory: string;
  fileName: string;
  originalFileName: string;
  fileExtension: string;
  fileSizeBytes: number;
  storagePath: string;
  contentType: string;
  digitalSignatureSha256?: string;
  description?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface UploadDocumentAttachmentRequest {
  documentCategory: string;
  originalFileName: string;
  fileContentBase64: string;
  contentType: string;
  description?: string;
}

export interface MachinerySpecDto {
  id: number;
  shippingOrderId: number;
  machineryType: string;
  brand: string;
  model: string;
  serialNumber: string;
  operatingWeightTons: number;
  lengthMeters: number;
  widthMeters: number;
  heightMeters: number;
  requiresOverweightPermit: boolean;
  overweightPermitFolio?: string;
  requiresEscortVehicle: boolean;
  escortFolio?: string;
  specialTiedownRequirements: string;
}

export interface UpsertMachinerySpecRequest {
  machineryType: string;
  brand: string;
  model: string;
  serialNumber: string;
  operatingWeightTons: number;
  lengthMeters: number;
  widthMeters: number;
  heightMeters: number;
  requiresOverweightPermit: boolean;
  overweightPermitFolio?: string;
  requiresEscortVehicle: boolean;
  escortFolio?: string;
  specialTiedownRequirements: string;
}

export interface ShippingOrderListDto {
  id: number;
  folio: string;
  customerId: number;
  customerName: string;
  routeDescription: string;
  scheduledLoadingDate: string;
  scheduledDeliveryDate: string;
  totalWeightKg: number;
  cargoClassification: string;
  isFullLoad: boolean;
  status: string;
  bookingReference: string;
  containerNumber: string;
  tractorEconomicNumber: string;
  trailerEconomicNumber: string;
  driverFullName: string;
  requiresUsaCommercialInvoice: boolean;
  usaCommercialInvoiceFolio?: string;
  isExternalEdi: boolean;
  hasDigitalSeal: boolean;
  companyId: number;
}

export interface ShippingOrderDto {
  id: number;
  folio: string;
  customerId: number;
  customerName: string;
  commercialAgreementId?: number;
  agreementFolio: string;
  originLocationId?: number;
  originLocationName: string;
  destinationLocationId?: number;
  destinationLocationName: string;
  routeId?: number;
  routeDescription: string;
  orderDate: string;
  scheduledLoadingDate: string;
  scheduledDeliveryDate: string;
  actualLoadingDate?: string;
  actualDeliveryDate?: string;
  totalWeightKg: number;
  totalVolumeM3: number;
  totalDeclaredValue: number;
  currency: string;
  cargoClassification: string;
  isFullLoad: boolean;
  palletCount: number;
  boxCount: number;
  bookingReference: string;
  containerNumber: string;
  sealNumbers: string;
  clientInternalFolio: string;
  purchaseOrderNumber: string;
  specialTransportConditions: string;
  status: string;
  isBillable: boolean;
  isBilled: boolean;
  invoiceSeriesFolio?: string;
  freightRateAmount: number;
  maneuversAmount: number;
  otherChargesAmount: number;
  freightRateUsd: number;
  maneuversUsd: number;
  otherChargesUsd: number;
  taxRateVat: number;
  retentionRateVat: number;
  requiresUsaCommercialInvoice: boolean;
  usaCommercialInvoiceFolio?: string;
  usaCommercialInvoiceDate?: string;
  isExternalEdi: boolean;
  ediTransactionType?: string;
  externalPartnerEdiId?: string;
  externalSystemFolio?: string;
  isHeavyMachinery: boolean;
  dispatchDigitalSealSha256?: string;
  companyId: number;
  createdAtUtc: string;
  createdBy: string;
  cargoItems: CargoItemDto[];
  vehicleAssignments: VehicleAssignmentDto[];
  documentAttachments: DocumentAttachmentDto[];
  ediTransactions: EdiTransactionDto[];
  machinerySpec?: MachinerySpecDto;
}

export interface CreateShippingOrderRequest {
  customerId: number;
  customerName: string;
  commercialAgreementId?: number;
  agreementFolio?: string;
  originLocationId?: number;
  originLocationName: string;
  destinationLocationId?: number;
  destinationLocationName: string;
  routeId?: number;
  routeDescription: string;
  scheduledLoadingDate: string;
  scheduledDeliveryDate: string;
  totalWeightKg: number;
  totalVolumeM3: number;
  totalDeclaredValue: number;
  currency: string;
  cargoClassification: string;
  isFullLoad: boolean;
  palletCount: number;
  boxCount: number;
  bookingReference?: string;
  containerNumber?: string;
  sealNumbers?: string;
  clientInternalFolio?: string;
  purchaseOrderNumber?: string;
  specialTransportConditions?: string;
  freightRateAmount: number;
  maneuversAmount: number;
  otherChargesAmount: number;
  freightRateUsd: number;
  maneuversUsd: number;
  otherChargesUsd: number;
  requiresUsaCommercialInvoice: boolean;
  usaCommercialInvoiceFolio?: string;
  isHeavyMachinery: boolean;
  initialCargoItems?: CreateCargoItemRequest[];
  machinerySpec?: UpsertMachinerySpecRequest;
}

export interface UpdateShippingOrderRequest {
  originLocationName: string;
  destinationLocationName: string;
  routeDescription: string;
  scheduledLoadingDate: string;
  scheduledDeliveryDate: string;
  totalWeightKg: number;
  totalVolumeM3: number;
  totalDeclaredValue: number;
  cargoClassification: string;
  isFullLoad: boolean;
  palletCount: number;
  boxCount: number;
  bookingReference?: string;
  containerNumber?: string;
  sealNumbers?: string;
  clientInternalFolio?: string;
  purchaseOrderNumber?: string;
  specialTransportConditions?: string;
  freightRateAmount: number;
  maneuversAmount: number;
  otherChargesAmount: number;
  freightRateUsd: number;
  maneuversUsd: number;
  otherChargesUsd: number;
  requiresUsaCommercialInvoice: boolean;
  usaCommercialInvoiceFolio?: string;
  status: string;
}
