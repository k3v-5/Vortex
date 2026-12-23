// Vortex ERP - Modular Engine Types Part 196
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateCustomerDebitNoteCommand {
  companyId: number;
  debitNoteFolio: string;
  customerId: number;
  customerName: string;
  relatedInvoiceId?: number;
  relatedInvoiceFolio: string;
  debitReasonCategory: string;
  debitAmount: number;
  taxAmount: number;
  justificationText?: string;
}

export interface ApproveCustomerDebitNoteCommand {
  id: number;
  approvedBy: string;
}

export interface BillingFrequencyScheduleDto {
  id: number;
  companyId: number;
  customerId: number;
  customerName: string;
  frequencyCode: string;
  frequencyDescription: string;
  cutoffDay: number;
  paymentTermsDays: number;
  preferredPaymentMethod: string;
  preferredPaymentForm: string;
  billingContactEmail: string;
  isActive: boolean;
}

export interface CreateBillingFrequencyCommand {
  companyId: number;
  customerId: number;
  customerName: string;
  frequencyCode: string;
  frequencyDescription: string;
  cutoffDay: number;
  paymentTermsDays: number;
  preferredPaymentMethod: string;
  preferredPaymentForm: string;
  billingContactEmail: string;
}

export interface PaymentTermsCategoryDto {
  id: number;
  companyId: number;
  termsCode: string;
  termsName: string;
  creditDays: number;
  defaultPaymentMethod: string;
  requiresCreditApproval: boolean;
  maxCreditLimit: number;
  isActive: boolean;
}

export interface VendorBillingObservationIncidentDto {
  id: number;
  companyId: number;
  vendorId: number;
  vendorRfc: string;
  vendorName: string;
  invoiceFolio: string;
  satUuid: string;
  observationCategory: string;
  observationDetails: string;
  discrepancyAmount: number;
  resolutionStatus: string;
  resolutionNotes?: string;
}

export interface CreateVendorObservationCommand {
  companyId: number;
  vendorId: number;
  vendorRfc: string;
  vendorName: string;
  invoiceFolio: string;
  satUuid: string;
  observationCategory: string;
  observationDetails: string;
  discrepancyAmount: number;
}

export interface WeighingScaleTicketDto {
  id: number;
  companyId: number;
  ticketFolio: string;
  weighingType: string;
  grossWeightKg: number;
  tareWeightKg: number;
  netWeightKg: number;
  pricePerTon: number;
  totalAmount: number;
  clientId?: number;
  clientBusinessName: string;
  vehiclePlates: string;
  driverName: string;
  productName: string;
  scaleTerminalCode: string;
  status: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateWeighingScaleTicketRequest {
  ticketFolio: string;
  weighingType: string;
  grossWeightKg: number;
  tareWeightKg: number;
  pricePerTon: number;
  clientId?: number;
  clientBusinessName: string;
  vehiclePlates: string;
  driverName: string;
  productName: string;
  scaleTerminalCode?: string;
  notes?: string;
}

export interface MaterialCollectionOrderDto {
  id: number;
  companyId: number;
  collectionFolio: string;
  shippingOrderId?: number;
  clientId: number;
  clientName: string;
  scheduledDate: string;
  collectionAddress: string;
  routeOrder: number;
  estimatedWeightKg: number;
  agreedAmount: number;
  status: string;
  assignedVehiclePlates?: string;
  driverName?: string;
  observation?: string;
  items: CollectionItemCargoManifestDto[];
  createdAtUtc: string;
}

export interface CreateMaterialCollectionOrderRequest {
  collectionFolio: string;
  shippingOrderId?: number;
  clientId: number;
  clientName: string;
  scheduledDate: string;
  collectionAddress: string;
  routeOrder: number;
  estimatedWeightKg: number;
  agreedAmount: number;
  assignedVehiclePlates?: string;
  driverName?: string;
  observation?: string;
  items?: CreateCollectionItemRequest[];
}

export interface CollectionItemCargoManifestDto {
  id: number;
  collectionOrderId: number;
  satProductCode: string;
  satUnitCode: string;
  productDescription: string;
  loadingQuantity: number;
  unloadingQuantity: number;
  unitOfMeasure: string;
  stccHazardousCode?: string;
  isHazardousMaterial: boolean;
  cofeprisSectorCode?: string;
  activeIngredientName?: string;
  chemicalName?: string;
  batchNumber?: string;
  expirationDate?: string;
  status: string;
}

export interface CreateCollectionItemRequest {
  satProductCode: string;
  satUnitCode: string;
  productDescription: string;
  loadingQuantity: number;
  unloadingQuantity: number;
  unitOfMeasure: string;
  stccHazardousCode?: string;
  isHazardousMaterial: boolean;
  cofeprisSectorCode?: string;
  activeIngredientName?: string;
  chemicalName?: string;
  batchNumber?: string;
  expirationDate?: string;
}

export interface IndustrialMachineryUnitDto {
  id: number;
  companyId: number;
  economicNumber: string;
  machineryType: string;
  brand: string;
  model: string;
  modelYear: number;
  serialVinNumber: string;
  currentHourMeter: number;
  operatingCapacityTons: number;
  assignedBaseLocation: string;
  status: string;
  hourlyRentalRate: number;
  notes?: string;
  createdAtUtc: string;
}

export interface RegisterMachineryUnitRequest {
  economicNumber: string;
  machineryType: string;
  brand: string;
  model: string;
  modelYear: number;
  serialVinNumber: string;
  currentHourMeter: number;
  operatingCapacityTons: number;
  assignedBaseLocation: string;
  hourlyRentalRate: number;
  notes?: string;
}

export interface MachineryWorkOrderTaskDto {
  id: number;
  companyId: number;
  machineryUnitId: number;
  shippingOrderId?: number;
  taskCode: string;
  taskDescription: string;
  workDate: string;
  initialHourMeter: number;
  finalHourMeter: number;
  totalHoursWorked: number;
  hourlyRate: number;
  subtotalAmount: number;
  operatorEmployeeId: number;
  operatorName: string;
  status: string;
  supervisorNotes?: string;
  createdAtUtc: string;
}
