import { useState } from 'react';
import type {
  CreateOrUpdateSupplierPriceListRequest,
  CreateOrUpdatePriceListItemRequest,
  CreateOrUpdateSupplyItemRequest,
  CreateSupplyRequisitionRequest,
  AuthorizeRequisitionRequest,
  DispenseRequisitionItemRequest,
  CreateDirectWarehouseReceiptRequest,
  MatchSupplierInvoiceRequest,
  UpdateInvoicePaymentStatusRequest,
} from '../../types/modular-engine';

export function useProcurementSupplierForms() {
  const [isPriceListModalOpen, setIsPriceListModalOpen] = useState<boolean>(false);
  const [isPriceListItemModalOpen, setIsPriceListItemModalOpen] = useState<boolean>(false);
  const [isSupplyItemModalOpen, setIsSupplyItemModalOpen] = useState<boolean>(false);
  const [isRequisitionModalOpen, setIsRequisitionModalOpen] = useState<boolean>(false);
  const [isAuthorizeModalOpen, setIsAuthorizeModalOpen] = useState<boolean>(false);
  const [isDispenseModalOpen, setIsDispenseModalOpen] = useState<boolean>(false);
  const [isReceiptModalOpen, setIsReceiptModalOpen] = useState<boolean>(false);
  const [isInvoiceMatchModalOpen, setIsInvoiceMatchModalOpen] = useState<boolean>(false);
  const [isPaymentStatusModalOpen, setIsPaymentStatusModalOpen] = useState<boolean>(false);

  const [priceListForm, setPriceListForm] = useState<CreateOrUpdateSupplierPriceListRequest>({
    id: null,
    listCode: `LP-${new Date().getFullYear()}-01`,
    supplierId: 0,
    supplierName: '',
    supplierRfc: '',
    startDate: `${new Date().getFullYear()}-01-01`,
    endDate: `${new Date().getFullYear()}-12-31`,
    currency: 'MXN',
    defaultDiscountPercent: 0,
    status: 'ACTIVO',
    notes: '',
  });

  const [priceListItemForm, setPriceListItemForm] = useState<CreateOrUpdatePriceListItemRequest>({
    id: null,
    priceListId: 0,
    supplyItemId: 0,
    supplyItemCode: '',
    supplyItemName: '',
    manufacturerPartNumber: '',
    baseListPrice: 0,
    discountPercent: 0,
    status: 'ACTIVO',
  });

  const [supplyItemForm, setSupplyItemForm] = useState<CreateOrUpdateSupplyItemRequest>({
    id: null,
    itemCode: '',
    name: '',
    category: 'Frenos y Aire',
    unitOfMeasure: 'JGO',
    averageCost: 0,
    lastPurchasePrice: 0,
    minStock: 0,
    maxStock: 0,
    currentStock: 0,
    hasWarrantyCoverage: true,
    warrantyDays: 0,
    status: 'ACTIVO',
  });

  const [requisitionForm, setRequisitionForm] = useState<CreateSupplyRequisitionRequest>({
    requisitionFolio: `REQ-${Date.now().toString().slice(-6)}`,
    requestedByWorkerId: 0,
    requestedByWorkerName: '',
    department: '',
    priority: 'NORMAL',
    targetUnitId: 0,
    targetUnitEconomicNumber: '',
    requiredDate: new Date(Date.now() + 86400000 * 3).toISOString().slice(0, 10),
    justification: '',
    items: [
      {
        supplyItemId: 0,
        supplyItemCode: '',
        supplyItemName: '',
        quantityRequested: 0,
        estimatedUnitPrice: 0,
        notes: '',
      },
    ],
  });

  const [authorizeForm, setAuthorizeForm] = useState<AuthorizeRequisitionRequest>({
    requisitionId: 0,
    approve: true,
    authorizedBy: '',
    justification: '',
  });

  const [dispenseForm, setDispenseForm] = useState<DispenseRequisitionItemRequest>({
    itemId: 0,
    quantityToDispense: 0,
    notes: '',
  });

  const [receiptForm, setReceiptForm] = useState<CreateDirectWarehouseReceiptRequest>({
    receiptFolio: `REC-DIR-${Date.now().toString().slice(-6)}`,
    supplierId: 0,
    supplierName: '',
    warehouseId: 0,
    warehouseName: '',
    referenceDocumentNumber: '',
    totalAmount: 0,
    reasonForDirectEntry: '',
    vehicleUnitId: 0,
    vehicleEconomicNumber: '',
    receivedByWorkerName: '',
    notes: '',
  });

  const [invoiceMatchForm, setInvoiceMatchForm] = useState<MatchSupplierInvoiceRequest>({
    fiscalUuid: '',
    invoiceSeriesFolio: '',
    supplierId: 0,
    supplierRfc: '',
    supplierName: '',
    purchaseOrderId: 0,
    purchaseOrderFolio: '',
    emissionDate: new Date().toISOString().slice(0, 10),
    subtotal: 0,
    taxAmount: 0,
    total: 0,
    currency: 'MXN',
    proofAttachmentFileName: '',
  });

  const [paymentStatusForm, setPaymentStatusForm] = useState<UpdateInvoicePaymentStatusRequest>({
    invoiceMatchId: 0,
    treasuryPaymentStatus: 'PAGADO',
    scheduledPaymentDate: new Date().toISOString().slice(0, 10),
  });

  return {
    isPriceListModalOpen,
    setIsPriceListModalOpen,
    isPriceListItemModalOpen,
    setIsPriceListItemModalOpen,
    isSupplyItemModalOpen,
    setIsSupplyItemModalOpen,
    isRequisitionModalOpen,
    setIsRequisitionModalOpen,
    isAuthorizeModalOpen,
    setIsAuthorizeModalOpen,
    isDispenseModalOpen,
    setIsDispenseModalOpen,
    isReceiptModalOpen,
    setIsReceiptModalOpen,
    isInvoiceMatchModalOpen,
    setIsInvoiceMatchModalOpen,
    isPaymentStatusModalOpen,
    setIsPaymentStatusModalOpen,
    priceListForm,
    setPriceListForm,
    priceListItemForm,
    setPriceListItemForm,
    supplyItemForm,
    setSupplyItemForm,
    requisitionForm,
    setRequisitionForm,
    authorizeForm,
    setAuthorizeForm,
    dispenseForm,
    setDispenseForm,
    receiptForm,
    setReceiptForm,
    invoiceMatchForm,
    setInvoiceMatchForm,
    paymentStatusForm,
    setPaymentStatusForm,
  };
}
