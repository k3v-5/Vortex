import { useState } from 'react';
import {
  WarehouseStoreDto,
  CreateWarehouseStoreDto,
  WarehouseStockItemDto,
  CreateWarehouseStockItemDto,
  WarehouseInboundReceiptDto,
  CreateWarehouseInboundReceiptDto,
  WarehouseOutboundDispatchDto,
  CreateWarehouseOutboundDispatchDto,
  PhysicalInventoryAuditDto,
  CreatePhysicalInventoryAuditDto,
  InventoryKardexMovementDto,
  WarehouseDashboardSummaryDto,
  WarehouseMovementSummaryDto,
  WarehouseCyclicAuditSummaryDto,
  WarehouseKpiSummaryDto,
} from '../../types/modular-engine';

export type WarehouseInventoryTab =
  | 'almacenes'
  | 'existencias'
  | 'salidas-express'
  | 'traspasos'
  | 'ciclicos-abc'
  | 'entradas'
  | 'salidas'
  | 'auditorias'
  | 'kardex';

export const useWarehouseInventoryState = (initialCompanyId: number) => {
  const [activeTab, setActiveTab] = useState<WarehouseInventoryTab>('salidas-express');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [dashboard, setDashboard] = useState<WarehouseDashboardSummaryDto | null>(null);
  const [kpi106, setKpi106] = useState<WarehouseKpiSummaryDto | null>(null);
  const [expressIssues, setExpressIssues] = useState<WarehouseMovementSummaryDto[]>([]);
  const [transfers, setTransfers] = useState<WarehouseMovementSummaryDto[]>([]);
  const [cyclicAudits106, setCyclicAudits106] = useState<WarehouseCyclicAuditSummaryDto[]>([]);

  const [stores, setStores] = useState<WarehouseStoreDto[]>([]);
  const [stockItems, setStockItems] = useState<WarehouseStockItemDto[]>([]);
  const [inbounds, setInbounds] = useState<WarehouseInboundReceiptDto[]>([]);
  const [outbounds, setOutbounds] = useState<WarehouseOutboundDispatchDto[]>([]);
  const [audits, setAudits] = useState<PhysicalInventoryAuditDto[]>([]);
  const [kardexMovements, setKardexMovements] = useState<InventoryKardexMovementDto[]>([]);

  const [selectedStoreId, setSelectedStoreId] = useState<number | undefined>(undefined);
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [showExpressIssueModal, setShowExpressIssueModal] = useState<boolean>(false);
  const [showTransferModal, setShowTransferModal] = useState<boolean>(false);
  const [showScheduleCyclicModal, setShowScheduleCyclicModal] = useState<boolean>(false);
  const [showConfirmTransferModal, setShowConfirmTransferModal] = useState<boolean>(false);
  const [selectedTransferForConfirm, setSelectedTransferForConfirm] = useState<WarehouseMovementSummaryDto | null>(null);
  const [confirmReceiverEmployeeId, setConfirmReceiverEmployeeId] = useState<number>(0);
  const [confirmReceiverName, setConfirmReceiverName] = useState<string>('');
  const [confirmNotes, setConfirmNotes] = useState<string>('');

  const [showCreateStoreModal, setShowCreateStoreModal] = useState<boolean>(false);
  const [showCreateStockModal, setShowCreateStockModal] = useState<boolean>(false);
  const [showCreateInboundModal, setShowCreateInboundModal] = useState<boolean>(false);
  const [showCreateOutboundModal, setShowCreateOutboundModal] = useState<boolean>(false);
  const [showCreateAuditModal, setShowCreateAuditModal] = useState<boolean>(false);
  const [showReconcileModal, setShowReconcileModal] = useState<boolean>(false);
  const [selectedAuditForReconcile, setSelectedAuditForReconcile] = useState<PhysicalInventoryAuditDto | null>(null);
  const [reconcileCounts, setReconcileCounts] = useState<{ [sku: string]: number }>({});
  const [reconcileSupervisor, setReconcileSupervisor] = useState<string>('');

  const [expressForm, setExpressForm] = useState({
    sourceWarehouseId: 0,
    vehicleUnitId: 0,
    vehicleEcoNumber: '',
    workOrderId: '' as string | number,
    requesterEmployeeId: 0,
    requesterName: '',
    dispatcherEmployeeId: 0,
    dispatcherName: '',
    notes: '',
    productId: 0,
    productCode: '',
    productName: '',
    quantity: 1,
    unitPrice: 0,
    storageBin: '',
  });

  const [transferForm, setTransferForm] = useState({
    sourceWarehouseId: 0,
    targetWarehouseId: 0,
    dispatcherEmployeeId: 0,
    dispatcherName: '',
    notes: '',
    productId: 0,
    productCode: '',
    productName: '',
    quantity: 1,
    unitPrice: 0,
  });

  const [scheduleAuditForm, setScheduleAuditForm] = useState({
    warehouseId: 0,
    abcClassification: 0,
    auditorEmployeeId: 0,
    auditorName: '',
  });

  const [newStoreForm, setNewStoreForm] = useState<CreateWarehouseStoreDto>({
    companyId: initialCompanyId,
    code: '',
    name: '',
    warehouseType: 'General',
    streetAddress: '',
    city: '',
    state: '',
    telephone: '',
    managerName: '',
    storageCapacityM3: 0,
    isDefault: false,
    accountingAccountCode: '',
    notes: '',
  });

  const [newStockForm, setNewStockForm] = useState<CreateWarehouseStockItemDto>({
    companyId: initialCompanyId,
    warehouseStoreId: 0,
    productCode: '',
    description: '',
    productCategory: '',
    unitOfMeasure: 'PZA',
    initialStock: 0,
    minimumStock: 0,
    maximumStock: 0,
    reorderPoint: 0,
    aisle: 'A',
    rack: '01',
    shelf: '01',
    binLocation: '',
    unitCost: 0,
  });

  const [newInboundForm, setNewInboundForm] = useState<CreateWarehouseInboundReceiptDto>({
    companyId: initialCompanyId,
    warehouseStoreId: 0,
    receiptFolio: '',
    purchaseOrderFolio: '',
    supplierRfc: '',
    supplierName: '',
    supplierInvoiceOrRemision: '',
    receivedByEmployeeName: '',
    currency: 'MXN',
    exchangeRate: 1.0,
    notes: '',
    items: [
      {
        productCode: '',
        description: '',
        unitOfMeasure: 'JGO',
        quantityReceived: 0,
        unitCost: 0,
        batchNumber: '',
        serialNumber: '',
        targetShelfLocation: '',
      },
    ],
  });

  const [newOutboundForm, setNewOutboundForm] = useState<CreateWarehouseOutboundDispatchDto>({
    companyId: initialCompanyId,
    warehouseStoreId: 0,
    dispatchFolio: '',
    dispatchType: 'WorkshopWorkOrder',
    workOrderId: 0,
    vehicleEconomicNumber: '',
    requestedByEmployeeName: '',
    dispatchedByEmployeeName: '',
    notes: '',
    items: [
      {
        productCode: '',
        quantityDispatched: 0,
      },
    ],
  });

  const [newAuditForm, setNewAuditForm] = useState<CreatePhysicalInventoryAuditDto>({
    companyId: initialCompanyId,
    warehouseStoreId: 0,
    auditFolio: '',
    auditType: 'CyclicHighValueSku',
    scheduledDateUtc: new Date().toISOString(),
    auditorEmployeeName: '',
    notes: '',
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    dashboard,
    setDashboard,
    kpi106,
    setKpi106,
    expressIssues,
    setExpressIssues,
    transfers,
    setTransfers,
    cyclicAudits106,
    setCyclicAudits106,
    stores,
    setStores,
    stockItems,
    setStockItems,
    inbounds,
    setInbounds,
    outbounds,
    setOutbounds,
    audits,
    setAudits,
    kardexMovements,
    setKardexMovements,
    selectedStoreId,
    setSelectedStoreId,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showExpressIssueModal,
    setShowExpressIssueModal,
    showTransferModal,
    setShowTransferModal,
    showScheduleCyclicModal,
    setShowScheduleCyclicModal,
    showConfirmTransferModal,
    setShowConfirmTransferModal,
    selectedTransferForConfirm,
    setSelectedTransferForConfirm,
    confirmReceiverEmployeeId,
    setConfirmReceiverEmployeeId,
    confirmReceiverName,
    setConfirmReceiverName,
    confirmNotes,
    setConfirmNotes,
    showCreateStoreModal,
    setShowCreateStoreModal,
    showCreateStockModal,
    setShowCreateStockModal,
    showCreateInboundModal,
    setShowCreateInboundModal,
    showCreateOutboundModal,
    setShowCreateOutboundModal,
    showCreateAuditModal,
    setShowCreateAuditModal,
    showReconcileModal,
    setShowReconcileModal,
    selectedAuditForReconcile,
    setSelectedAuditForReconcile,
    reconcileCounts,
    setReconcileCounts,
    reconcileSupervisor,
    setReconcileSupervisor,
    expressForm,
    setExpressForm,
    transferForm,
    setTransferForm,
    scheduleAuditForm,
    setScheduleAuditForm,
    newStoreForm,
    setNewStoreForm,
    newStockForm,
    setNewStockForm,
    newInboundForm,
    setNewInboundForm,
    newOutboundForm,
    setNewOutboundForm,
    newAuditForm,
    setNewAuditForm,
    error,
    setError,
    actionError,
    setActionError,
  };
};

export type WarehouseInventoryState = ReturnType<typeof useWarehouseInventoryState>;
