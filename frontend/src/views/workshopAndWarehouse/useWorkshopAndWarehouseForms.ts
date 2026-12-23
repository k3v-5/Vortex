import { useState } from 'react';
import type {
  WorkshopTabKey,
  WorkshopWorkOrderDto,
  CreateWorkshopWorkOrderPayload,
  CreatePartRequisitionPayload,
  CreateMechanicLaborActionPayload,
  CreateWarehouseStorageLocationPayload,
  CreateCatalogPartProductPayload,
  CreateMaintenanceKitPayload,
} from './types';

export const useWorkshopAndWarehouseForms = () => {
  const [activeTab, setActiveTab] = useState<WorkshopTabKey>('ordenes');
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [showOrderModal, setShowOrderModal] = useState<boolean>(false);
  const [orderForm, setOrderForm] = useState<CreateWorkshopWorkOrderPayload>({
    unitCode: '',
    trailerCode: '',
    workOrderType: 'Preventivo',
    priority: 'Media',
    odometerReading: 0,
    estimatedCompletionUtc: null,
    diagnosticNotes: '',
    createdByMechanic: '',
  });

  const [showCompleteModal, setShowCompleteModal] = useState<boolean>(false);
  const [selectedOrderToComplete, setSelectedOrderToComplete] = useState<WorkshopWorkOrderDto | null>(null);
  const [resolutionNotes, setResolutionNotes] = useState<string>('');

  const [selectedWorkOrderId, setSelectedWorkOrderId] = useState<number>(0);
  const [showRequisitionModal, setShowRequisitionModal] = useState<boolean>(false);
  const [requisitionForm, setRequisitionForm] = useState<CreatePartRequisitionPayload>({
    workOrderId: 0,
    productPartId: 0,
    productCode: '',
    partDescription: '',
    quantityRequested: 0,
    unitCost: 0,
    warehouseLocationCode: '',
  });

  const [showLaborModal, setShowLaborModal] = useState<boolean>(false);
  const [laborForm, setLaborForm] = useState<CreateMechanicLaborActionPayload>({
    workOrderId: 0,
    mechanicEmployeeId: 0,
    mechanicName: '',
    actionDescription: '',
    category: 'Mecanica',
    hoursSpent: 0,
    hourlyRate: 0,
  });

  const [showLocationModal, setShowLocationModal] = useState<boolean>(false);
  const [locationForm, setLocationForm] = useState<CreateWarehouseStorageLocationPayload>({
    warehouseCode: '',
    warehouseName: '',
    aisle: '',
    rack: '',
    shelf: '',
    bin: '',
    capacityVolumeM3: 0,
    isHazardousMaterialStorage: false,
    responsiblePerson: '',
  });

  const [showProductModal, setShowProductModal] = useState<boolean>(false);
  const [productForm, setProductForm] = useState<CreateCatalogPartProductPayload>({
    partCode: '',
    partName: '',
    brandName: '',
    satProductServiceCode: '25171700',
    satUnitCode: 'H87',
    barcodeSku: '',
    currentStock: 0,
    minimumStock: 0,
    reorderPoint: 0,
    unitCost: 0,
    salePrice: 0,
    isKit: false,
  });

  const [showKitModal, setShowKitModal] = useState<boolean>(false);
  const [kitForm, setKitForm] = useState<CreateMaintenanceKitPayload>({
    kitCode: '',
    kitName: '',
    maintenanceServiceType: 'AfinacionMayor',
    estimatedLaborHours: 0,
    standardKitCost: 0,
    includedItemsSummary: '',
  });

  return {
    activeTab,
    setActiveTab,
    searchTerm,
    setSearchTerm,
    showOrderModal,
    setShowOrderModal,
    orderForm,
    setOrderForm,
    showCompleteModal,
    setShowCompleteModal,
    selectedOrderToComplete,
    setSelectedOrderToComplete,
    resolutionNotes,
    setResolutionNotes,
    selectedWorkOrderId,
    setSelectedWorkOrderId,
    showRequisitionModal,
    setShowRequisitionModal,
    requisitionForm,
    setRequisitionForm,
    showLaborModal,
    setShowLaborModal,
    laborForm,
    setLaborForm,
    showLocationModal,
    setShowLocationModal,
    locationForm,
    setLocationForm,
    showProductModal,
    setShowProductModal,
    productForm,
    setProductForm,
    showKitModal,
    setShowKitModal,
    kitForm,
    setKitForm,
  };
};

export type WorkshopAndWarehouseFormsReturn = ReturnType<typeof useWorkshopAndWarehouseForms>;
