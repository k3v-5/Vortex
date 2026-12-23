import { useState } from 'react';
import type {
  CreatePartItemPayload,
  CreateWarehouseRequisitionPayload,
  RegisterStockMovementPayload,
  RegisterMaterialRecoveryPayload,
  CreateInterTransferPayload,
  CreateConsignmentReconciliationPayload,
} from './types';

export const initialPartForm: CreatePartItemPayload = {
  warehouseId: 0,
  warehouseCode: '',
  partNumber: '',
  description: '',
  category: 'FRENOS',
  currentStock: 0,
  minimumStock: 0,
  maximumStock: 0,
  reorderPoint: 0,
  averageUnitCost: 0,
  lastPurchasePrice: 0,
  currency: 'MXN',
  binLocation: '',
  unitOfMeasure: 'PZA',
  isConsignment: false,
  requiresSerialNumberTracking: false,
};

export const initialRequisitionForm: CreateWarehouseRequisitionPayload = {
  warehouseId: 0,
  workOrderId: 0,
  workOrderFolio: '',
  unitEconomicNumber: '',
  requestedBy: '',
  priority: 'ALTA',
  notes: '',
  items: [
    {
      partItemId: 0,
      partNumber: '',
      description: '',
      requestedQuantity: 0,
      unitCost: 0,
    },
  ],
};

export const initialMovementForm: RegisterStockMovementPayload = {
  warehouseId: 0,
  movementType: 'SALIDA_A_ORDEN_MANTENIMIENTO',
  partItemId: 0,
  partNumber: '',
  description: '',
  quantity: 0,
  unitCost: 0,
  referenceFolio: '',
  serialNumber: '',
  recipientPerson: '',
  notes: '',
};

export const initialRecoveryForm: RegisterMaterialRecoveryPayload = {
  warehouseId: 0,
  originalPartNumber: '',
  recoveredDescription: '',
  originWorkOrderId: 0,
  originUnitEconomicNumber: '',
  recoveryCondition: '',
  assignedValuationAmount: 0,
  inspectionTechnician: '',
  notes: '',
};

export const initialTransferForm: CreateInterTransferPayload = {
  sourceWarehouseId: 0,
  sourceWarehouseName: '',
  destinationWarehouseId: 0,
  destinationWarehouseName: '',
  carrierPersonOrUnit: '',
  totalItemsCount: 0,
  totalTransferCost: 0,
  notes: '',
};

export const initialConsignmentForm: CreateConsignmentReconciliationPayload = {
  warehouseId: 0,
  vendorId: 0,
  vendorName: '',
  vendorInvoiceId: 0,
  vendorInvoiceFolio: '',
  periodStartDateUtc: new Date(Date.now() - 30 * 86400000).toISOString().split('T')[0],
  periodEndDateUtc: new Date().toISOString().split('T')[0],
  totalPartsConsumed: 0,
  totalAmountPayable: 0,
  notes: '',
};

export function useWarehousePartsForms() {
  const [isNewPartModalOpen, setIsNewPartModalOpen] = useState(false);
  const [isNewRequisitionModalOpen, setIsNewRequisitionModalOpen] = useState(false);
  const [isNewMovementModalOpen, setIsNewMovementModalOpen] = useState(false);
  const [isNewRecoveryModalOpen, setIsNewRecoveryModalOpen] = useState(false);
  const [isNewTransferModalOpen, setIsNewTransferModalOpen] = useState(false);
  const [isNewConsignmentModalOpen, setIsNewConsignmentModalOpen] = useState(false);
  const [detailModalItem, setDetailModalItem] = useState<{ title: string; data: Record<string, any> } | null>(null);

  const [newPartForm, setNewPartForm] = useState<CreatePartItemPayload>(initialPartForm);
  const [newRequisitionForm, setNewRequisitionForm] = useState<CreateWarehouseRequisitionPayload>(initialRequisitionForm);
  const [newMovementForm, setNewMovementForm] = useState<RegisterStockMovementPayload>(initialMovementForm);
  const [newRecoveryForm, setNewRecoveryForm] = useState<RegisterMaterialRecoveryPayload>(initialRecoveryForm);
  const [newTransferForm, setNewTransferForm] = useState<CreateInterTransferPayload>(initialTransferForm);
  const [newConsignmentForm, setNewConsignmentForm] = useState<CreateConsignmentReconciliationPayload>(initialConsignmentForm);

  return {
    isNewPartModalOpen,
    setIsNewPartModalOpen,
    isNewRequisitionModalOpen,
    setIsNewRequisitionModalOpen,
    isNewMovementModalOpen,
    setIsNewMovementModalOpen,
    isNewRecoveryModalOpen,
    setIsNewRecoveryModalOpen,
    isNewTransferModalOpen,
    setIsNewTransferModalOpen,
    isNewConsignmentModalOpen,
    setIsNewConsignmentModalOpen,
    detailModalItem,
    setDetailModalItem,
    newPartForm,
    setNewPartForm,
    newRequisitionForm,
    setNewRequisitionForm,
    newMovementForm,
    setNewMovementForm,
    newRecoveryForm,
    setNewRecoveryForm,
    newTransferForm,
    setNewTransferForm,
    newConsignmentForm,
    setNewConsignmentForm,
  };
}
