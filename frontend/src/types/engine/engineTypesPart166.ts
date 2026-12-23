// Vortex ERP - Modular Engine Types Part 166
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateSatPaymentMethodTermPayload {
  code: string;
  description: string;
  termType: string;
  isElectronic: boolean;
  requiresVoucher: boolean;
  defaultDays: number;
}

export interface ClientBillingSchedulePolicyDto {
  id: number;
  companyId: number;
  customerId: number;
  customerRfc: string;
  customerName: string;
  billingFrequency: string;
  enforceStampBeforeDispatch: boolean;
  enforceCartaPorteXml: boolean;
  paymentTermsDays: number;
  invoiceCustomNotes?: string | null;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateClientBillingSchedulePolicyPayload {
  customerId: number;
  customerRfc: string;
  customerName: string;
  billingFrequency: string;
  enforceStampBeforeDispatch: boolean;
  enforceCartaPorteXml: boolean;
  paymentTermsDays: number;
  invoiceCustomNotes?: string | null;
}

export interface FiscalCancellationNoticeDto {
  id: number;
  companyId: number;
  documentUuid: string;
  documentFolio: string;
  documentType: string;
  cancellationReasonSatCode: string;
  replacementUuid?: string | null;
  cancellationStatus: string;
  requestedBy: string;
  requestedAtUtc: string;
  responseReceivedAtUtc?: string | null;
  digitalSignatureHash: string;
}

export interface CreateFiscalCancellationNoticePayload {
  documentUuid: string;
  documentFolio: string;
  documentType: string;
  cancellationReasonSatCode: string;
  replacementUuid?: string | null;
  requestedBy: string;
}

export interface InvoiceComplementAttachmentRecordDto {
  id: number;
  companyId: number;
  invoiceUuid: string;
  invoiceFolio: string;
  relatedContraReceiptFolio?: string | null;
  complementType: string;
  complementUuid?: string | null;
  amountApplied: number;
  currency: string;
  attachmentDateUtc: string;
  attachedBy: string;
  isActive: boolean;
}

export interface CreateInvoiceComplementAttachmentPayload {
  invoiceUuid: string;
  invoiceFolio: string;
  relatedContraReceiptFolio?: string | null;
  complementType: string;
  complementUuid?: string | null;
  amountApplied: number;
  currency: string;
  attachedBy: string;
}

export interface BillingAndSatKpiDto {
  activeCreditNotesCount: number;
  totalCreditNotesAmount: number;
  activeDebitNotesCount: number;
  totalDebitNotesAmount: number;
  pendingCancellationRequestsCount: number;
  activeBillingConceptsCount: number;
  clientsWithMandatoryStampCount: number;
  totalComplementsAmount: number;
}

export interface WorkshopWorkOrderDto {
  id: number;
  companyId: number;
  workOrderNumber: string;
  unitCode: string;
  trailerCode?: string | null;
  workOrderType: string;
  priority: string;
  status: string;
  odometerReading: number;
  entryDateUtc: string;
  estimatedCompletionUtc?: string | null;
  completedDateUtc?: string | null;
  totalLaborCost: number;
  totalPartsCost: number;
  totalCost: number;
  diagnosticNotes: string;
  resolutionNotes?: string | null;
  createdByMechanic: string;
  supervisorSignatureHash?: string | null;
  isDeleted: boolean;
  createdAtUtc: string;
}

export interface CreateWorkshopWorkOrderPayload {
  unitCode: string;
  trailerCode?: string | null;
  workOrderType: string;
  priority: string;
  odometerReading: number;
  estimatedCompletionUtc?: string | null;
  diagnosticNotes: string;
  createdByMechanic: string;
}

export interface WorkOrderPartRequisitionDto {
  id: number;
  companyId: number;
  workOrderId: number;
  productPartId: number;
  productCode: string;
  partDescription: string;
  quantityRequested: number;
  quantityDispatched: number;
  unitCost: number;
  totalCost: number;
  status: string;
  warehouseLocationCode: string;
  batchNumber?: string | null;
  requisitionDateUtc: string;
  dispatchedBy: string;
}

export interface CreatePartRequisitionPayload {
  workOrderId: number;
  productPartId: number;
  productCode: string;
  partDescription: string;
  quantityRequested: number;
  unitCost: number;
  warehouseLocationCode: string;
}

export interface MechanicLaborActionDto {
  id: number;
  companyId: number;
  workOrderId: number;
  mechanicEmployeeId: number;
  mechanicName: string;
  actionDescription: string;
  category: string;
  hoursSpent: number;
  hourlyRate: number;
  totalLaborAmount: number;
  actionDateUtc: string;
  isApprovedBySupervisor: boolean;
}

export interface CreateMechanicLaborActionPayload {
  workOrderId: number;
  mechanicEmployeeId: number;
  mechanicName: string;
  actionDescription: string;
  category: string;
  hoursSpent: number;
  hourlyRate?: number | null;
}

export interface WarehouseStorageLocationDto {
  id: number;
  companyId: number;
  warehouseCode: string;
  warehouseName: string;
  aisle: string;
  rack: string;
  shelf: string;
  bin: string;
  capacityVolumeM3: number;
  isHazardousMaterialStorage: boolean;
  isActive: boolean;
  responsiblePerson: string;
}

export interface CreateWarehouseStorageLocationPayload {
  warehouseCode: string;
  warehouseName: string;
  aisle: string;
  rack: string;
  shelf: string;
  bin: string;
  capacityVolumeM3: number;
  isHazardousMaterialStorage: boolean;
  responsiblePerson: string;
}

export interface CatalogPartProductItemDto {
  id: number;
  companyId: number;
  partCode: string;
  partName: string;
  brandName: string;
  satProductServiceCode: string;
  satUnitCode: string;
  barcodeSku: string;
  currentStock: number;
  minimumStock: number;
  reorderPoint: number;
  unitCost: number;
  salePrice: number;
  isKit: boolean;
  isActive: boolean;
}

export interface CreateCatalogPartProductPayload {
  partCode: string;
  partName: string;
  brandName: string;
  satProductServiceCode: string;
  satUnitCode: string;
  barcodeSku: string;
  currentStock: number;
  minimumStock: number;
  reorderPoint: number;
  unitCost: number;
  salePrice: number;
  isKit: boolean;
}
