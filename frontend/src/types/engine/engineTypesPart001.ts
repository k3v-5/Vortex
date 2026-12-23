// Vortex ERP - Modular Engine Types Part 1
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AssignmentOrderSummary {
  id: number;
  companyId: number;
  serie: string;
  folio: string;
  status: 'PROGRAMADO' | 'EN_RUTA' | 'ENTREGADO' | 'CANCELADO' | 'LIQUIDADO';
  tripType: 'SENCILLO' | 'FULL' | 'LOCAL';
  origin?: string;
  destination?: string;
  unitId?: number;
  unitEconomicNumber?: string;
  driverId?: number;
  driverFullName?: string;
  scheduledDepartureUtc?: string;
  scheduledArrivalUtc?: string;
  clientId?: number;
  clientName?: string;
}

export interface AssignmentOrderDetails extends AssignmentOrderSummary {
  trailer1Number?: string;
  trailer2Number?: string;
  actualDepartureUtc?: string;
  actualArrivalUtc?: string;
  cartaPorteFolio?: string;
  cartaPorteStatus?: string;
  evidencesStatus?: string;
  createdAtUtc: string;
  createdBy: string;
  updatedAtUtc?: string;
  updatedBy?: string;
}

export interface CreateAssignmentOrderPayload {
  companyId: number;
  serie: string;
  folio: string;
  tripType: 'SENCILLO' | 'FULL' | 'LOCAL';
  origin?: string;
  destination?: string;
  unitId?: number;
  driverId?: number;
  trailer1Number?: string;
  trailer2Number?: string;
  scheduledDepartureUtc?: string;
  scheduledArrivalUtc?: string;
  cartaPorteFolio?: string;
  clientId?: number;
  clientName?: string;
}

export interface WorkOrderSummary {
  id: number;
  companyId: number;
  folio: string;
  orderType: 'PREVENTIVO' | 'CORRECTIVO' | 'AUXILIO_VIAL' | string;
  status: 'ABIERTA' | 'EN_PROCESO' | 'PENDIENTE_AUTORIZACION' | 'COMPLETADA' | 'CANCELADA' | string;
  unitId: number;
  unitEconomicNumber: string;
  workshopId: number;
  workshopName: string;
  mileage: number;
  totalCost: number;
  requiresApproval: boolean;
  isApproved: boolean;
  scheduledDate: string;
  promisedDate?: string;
}

export interface WorkOrderTaskItem {
  id: number;
  taskId: number;
  taskName: string;
  mechanicId?: number;
  mechanicName?: string;
  estimatedHours: number;
  actualHours: number;
  status: string;
}

export interface WorkOrderPartItem {
  id: number;
  partCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  totalCost: number;
}

export interface WorkOrderDetails {
  id: number;
  companyId: number;
  folio: string;
  orderType: string;
  status: string;
  unitId: number;
  unitEconomicNumber: string;
  workshopId: number;
  workshopName: string;
  mileage: number;
  failureReported?: string;
  comments?: string;

  laborCost: number;
  partsCost: number;
  estimatedCost: number;
  totalCost: number;
  requiresApproval: boolean;
  isApproved: boolean;
  approvedBy?: string;
  approvedAtUtc?: string;

  scheduledDate: string;
  promisedDate?: string;
  closedDate?: string;

  tasks: WorkOrderTaskItem[];
  parts: WorkOrderPartItem[];

  createdAtUtc: string;
  createdBy: string;
  updatedAtUtc?: string;
  updatedBy?: string;
}

export interface CreateWorkOrderPayload {
  companyId: number;
  folio: string;
  orderType: string;
  unitId: number;
  unitEconomicNumber: string;
  workshopId: number;
  workshopName: string;
  mileage: number;
  failureReported?: string;
  comments?: string;
  scheduledDate?: string;
  promisedDate?: string;
}

export interface AddWorkOrderTaskPayload {
  taskId: number;
  taskName: string;
  mechanicId?: number;
  mechanicName?: string;
  estimatedHours: number;
}

export interface AddWorkOrderPartPayload {
  partCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
}

export interface PurchaseOrderSummary {
  id: number;
  companyId: number;
  folio: string;
  orderDateUtc: string;
  promisedDeliveryDateUtc?: string;
  status: 'BORRADOR' | 'PENDIENTE_AUTORIZACION' | 'AUTORIZADA' | 'PARCIAL' | 'RECIBIDA' | 'CANCELADA' | string;
  supplierId: number;
  supplierName: string;
  requesterId: number;
  requesterName: string;
  warehouseId: number;
  warehouseName: string;
  destination: string;
  currency: string;
  subtotal: number;
  tax: number;
  total: number;
  requiresApproval: boolean;
  isApproved: boolean;
  itemCount: number;
}

export interface PurchaseOrderItem {
  id: number;
  productId: number;
  productCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  taxPercentage: number;
  subtotal: number;
  tax: number;
  total: number;
  status: string;
}

export interface PurchaseOrderDetails extends PurchaseOrderSummary {
  exchangeRate: number;
  notes?: string;
  approvedBy?: string;
  approvedAtUtc?: string;
  approvalReason?: string;
  items: PurchaseOrderItem[];
  createdAtUtc: string;
  createdBy: string;
  updatedAtUtc?: string;
  updatedBy?: string;
}

export interface CreatePurchaseOrderPayload {
  companyId: number;
  folio: string;
  supplierId: number;
  supplierName: string;
  requesterId: number;
  requesterName: string;
  warehouseId: number;
  warehouseName: string;
  destination: string;
  currency: string;
  notes?: string;
  promisedDeliveryDate?: string;
}

export interface AddPurchaseOrderItemPayload {
  productId: number;
  productCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  taxPercentage: number;
}
