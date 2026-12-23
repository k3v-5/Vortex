// Vortex ERP - Modular Engine Types Part 54
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { FreightCargoType, FreightOrderPackagingType, FreightOrderStatus } from './engineTypesPart053';

export interface CustomerFreightOrderDto {
  id: number;
  companyId: number;
  folio: string;
  bookingReference: string;
  customerId: number;
  customerName: string;
  customerPurchaseOrder: string;
  commercialAgreementCode: string;
  commercialAgreementName: string;
  status: FreightOrderStatus | number | string;
  cargoType: FreightCargoType | number | string;
  orderDateUtc: string;
  scheduledLoadingDateUtc: string;
  estimatedDeliveryDateUtc: string;
  actualDeliveryDateUtc?: string | null;
  originLocationName: string;
  originAddress: string;
  destinationLocationName: string;
  destinationAddress: string;
  totalWeightKg: number;
  totalPieces: number;
  estimatedKm: number;
  isFullTrip: boolean;
  containerNumber: string;
  containerType: string;
  freightRateAmount: number;
  vatPercentage: number;
  vatAmount: number;
  vatRetentionPercentage: number;
  vatRetentionAmount: number;
  totalAmount: number;
  currency: string;
  assignmentOrderId?: number | null;
  assignmentOrderFolio: string;
  assignedTractorCode: string;
  assignedTrailerCode: string;
  assignedDriverFullName: string;
  invoiceUuid: string;
  invoiceFolio: string;
  invoiceDateUtc?: string | null;
  originalClonedOrderId?: number | null;
  cloningToken: string;
  notes: string;
  confirmationDigitalSealSha256: string;
  products: FreightOrderItemProductDto[];
  charges: FreightOrderCommercialChargeDto[];
  attachments: FreightOrderAttachmentDto[];
}

export interface FreightOrderItemProductDto {
  id: number;
  freightOrderId: number;
  satProductServiceCode: string;
  description: string;
  quantity: number;
  unitOfMeasure: string;
  satUnitCode: string;
  weightKg: number;
  volumeM3: number;
  packagingType: FreightOrderPackagingType | number | string;
  satPackagingCode: string;
  isHazardousMaterial: boolean;
  hazMatCode: string;
  customsPedimentoNumber: string;
  estimatedValueMxn: number;
  notes: string;
}

export interface FreightOrderCommercialChargeDto {
  id: number;
  freightOrderId: number;
  conceptCode: string;
  conceptDescription: string;
  subtotal: number;
  vatPercentage: number;
  vatAmount: number;
  vatRetentionPercentage: number;
  vatRetentionAmount: number;
  totalAmount: number;
  currency: string;
  billableToCustomer: boolean;
  isInvoiced: boolean;
  invoiceUuid: string;
}

export interface FreightOrderAttachmentDto {
  id: number;
  freightOrderId: number;
  documentTypeName: string;
  fileName: string;
  fileExtension: string;
  fileSizeBytes: number;
  storageUrl: string;
  mimeType: string;
  uploadedByUser: string;
  hashSha256: string;
  createdAtUtc: string;
}

export interface FreightOrderCloningLogDto {
  id: number;
  companyId: number;
  sourceFreightOrderId: number;
  sourceFolio: string;
  targetFreightOrderId: number;
  targetFolio: string;
  clonedByUser: string;
  clonedAtUtc: string;
  targetScheduledLoadingDateUtc: string;
  status: string;
  notes: string;
}

export interface CreateFreightOrderDto {
  companyId: number;
  bookingReference?: string | null;
  customerId: number;
  customerName: string;
  customerPurchaseOrder?: string | null;
  commercialAgreementCode?: string | null;
  commercialAgreementName?: string | null;
  cargoType: FreightCargoType | number;
  scheduledLoadingDateUtc: string;
  estimatedDeliveryDateUtc: string;
  originLocationName: string;
  originAddress?: string | null;
  destinationLocationName: string;
  destinationAddress?: string | null;
  totalWeightKg: number;
  totalPieces: number;
  estimatedKm: number;
  isFullTrip: boolean;
  containerNumber?: string | null;
  containerType?: string | null;
  freightRateAmount: number;
  currency?: string | null;
  notes?: string | null;
}

export interface UpdateFreightOrderStatusDto {
  id: number;
  newStatus: FreightOrderStatus | number;
  notes?: string | null;
  operatorOrSupervisorUser?: string | null;
}

export interface AssignFreightOrderToDispatchDto {
  id: number;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  assignedTractorCode: string;
  assignedTrailerCode?: string | null;
  assignedDriverFullName: string;
}

export interface MarkFreightOrderDeliveredDto {
  id: number;
  deliveryDateUtc: string;
  receivedByPerson: string;
  notes?: string | null;
}

export interface InvoiceFreightOrderDto {
  id: number;
  invoiceUuid: string;
  invoiceFolio: string;
  invoiceDateUtc: string;
}

export interface AddFreightOrderProductDto {
  freightOrderId: number;
  satProductServiceCode: string;
  description: string;
  quantity: number;
  unitOfMeasure: string;
  satUnitCode: string;
  weightKg: number;
  volumeM3: number;
  packagingType: FreightOrderPackagingType | number;
  satPackagingCode: string;
  isHazardousMaterial: boolean;
  hazMatCode?: string | null;
  customsPedimentoNumber?: string | null;
  estimatedValueMxn: number;
  notes?: string | null;
}

export interface AddFreightOrderChargeDto {
  freightOrderId: number;
  conceptCode: string;
  conceptDescription: string;
  subtotal: number;
  vatPercentage: number;
  vatRetentionPercentage: number;
  currency?: string | null;
  billableToCustomer: boolean;
}

export interface AddFreightOrderAttachmentDto {
  freightOrderId: number;
  documentTypeName: string;
  fileName: string;
  fileExtension: string;
  fileSizeBytes: number;
  storageUrl: string;
  mimeType: string;
  uploadedByUser: string;
}

export interface CloneFreightOrderDto {
  sourceFreightOrderId: number;
  targetScheduledLoadingDateUtc: string;
  targetEstimatedDeliveryDateUtc: string;
  clonedByUser: string;
  customerPurchaseOrder?: string | null;
  notes?: string | null;
}

export interface FreightOrderSummaryDto {
  totalOrders: number;
  draftOrders: number;
  pendingAssignmentOrders: number;
  assignedInDispatchOrders: number;
  inTransitOrders: number;
  deliveredPendingInvoicingOrders: number;
  invoicedOrders: number;
  totalWeightInTransitKg: number;
  totalPendingInvoicingAmountMxn: number;
}

export type CartaPorte31Status = 'Borrador' | 'ValidadoListoTimbrar' | 'TimbradoSat' | 'ErrorTimbrado' | 'Cancelado';

export type CartaPorteLocationType = 'Origen' | 'DestinoIntermedio' | 'DestinoFinal';
