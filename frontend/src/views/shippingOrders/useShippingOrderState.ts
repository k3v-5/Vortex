import { useState } from 'react';
import { getActiveCompanyId } from '../../api/client';
import {
  ShippingOrderDto,
  ShippingOrderListDto,
  ShippingOrderKpiSummaryDto,
  CreateShippingOrderRequest,
  AssignVehicleRequest,
  CreateCargoItemRequest,
  UpsertMachinerySpecRequest,
  IngestEdi204Request,
} from '../../types/modular-engine';

export function useShippingOrderState(initialCompanyId?: number) {
  const [activeCompany, setActiveCompany] = useState<number>(initialCompanyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<'orders' | 'matching' | 'machinery' | 'documents' | 'edi'>('orders');
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [kpis, setKpis] = useState<ShippingOrderKpiSummaryDto | null>(null);
  const [orders, setOrders] = useState<ShippingOrderListDto[]>([]);
  const [pendingOrders, setPendingOrders] = useState<ShippingOrderListDto[]>([]);
  const [selectedOrder, setSelectedOrder] = useState<ShippingOrderDto | null>(null);
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [showItemModal, setShowItemModal] = useState<boolean>(false);
  const [showMachineryModal, setShowMachineryModal] = useState<boolean>(false);
  const [showDocumentModal, setShowDocumentModal] = useState<boolean>(false);
  const [showEdiModal, setShowEdiModal] = useState<boolean>(false);
  const [showSealModal, setShowSealModal] = useState<boolean>(false);

  const [newOrderForm, setNewOrderForm] = useState<CreateShippingOrderRequest>({
    customerId: 0,
    customerName: '',
    commercialAgreementId: undefined,
    agreementFolio: '',
    originLocationId: 0,
    originLocationName: '',
    destinationLocationId: 0,
    destinationLocationName: '',
    routeId: 0,
    routeDescription: '',
    scheduledLoadingDate: new Date(Date.now() + 24 * 3600 * 1000).toISOString().slice(0, 16),
    scheduledDeliveryDate: new Date(Date.now() + 48 * 3600 * 1000).toISOString().slice(0, 16),
    totalWeightKg: 0,
    totalVolumeM3: 0,
    totalDeclaredValue: 0,
    currency: 'MXN',
    cargoClassification: 'General',
    isFullLoad: true,
    palletCount: 0,
    boxCount: 0,
    bookingReference: '',
    containerNumber: '',
    sealNumbers: '',
    clientInternalFolio: '',
    purchaseOrderNumber: '',
    specialTransportConditions: '',
    freightRateAmount: 0,
    maneuversAmount: 0,
    otherChargesAmount: 0,
    freightRateUsd: 0,
    maneuversUsd: 0,
    otherChargesUsd: 0,
    requiresUsaCommercialInvoice: false,
    usaCommercialInvoiceFolio: '',
    isHeavyMachinery: false,
  });

  const [assignForm, setAssignForm] = useState<AssignVehicleRequest>({
    tractorUnitId: 0,
    tractorEconomicNumber: '',
    tractorPlateNumber: '',
    tractorHasActiveGps: true,
    tractorIsCtpatCertified: true,
    trailerUnitId: 0,
    trailerEconomicNumber: '',
    trailerPlateNumber: '',
    trailerType: '',
    trailerIsCtpatCertified: true,
    secondaryTrailerUnitId: undefined,
    secondaryTrailerEconomicNumber: '',
    dollyUnitId: undefined,
    dollyEconomicNumber: '',
    driverEmployeeId: 0,
    driverFullName: '',
    driverLicenseNumber: '',
    driverIsCtpatCertified: true,
    releaseNotes: '',
  });

  const [cargoItemForm, setCargoItemForm] = useState<CreateCargoItemRequest>({
    productName: '',
    quantity: 0,
    unitOfMeasure: 'C62',
    weightKg: 0,
    declaredValue: 0,
    satProductServiceCode: '78101802',
    satPackagingCode: '',
    satUnitCode: 'KGM',
    packagingDescription: '',
    isHazardousMaterial: false,
    hazardousMaterialCode: '',
    tariffFraction: '',
    customsPedimento: '',
    isCofeprisRegulated: false,
  });

  const [machineryForm, setMachineryForm] = useState<UpsertMachinerySpecRequest>({
    machineryType: '',
    brand: 'Caterpillar',
    model: '',
    serialNumber: '',
    operatingWeightTons: 0,
    lengthMeters: 9.53,
    widthMeters: 2.98,
    heightMeters: 0,
    requiresOverweightPermit: true,
    overweightPermitFolio: '',
    requiresEscortVehicle: true,
    escortFolio: '',
    specialTiedownRequirements: '',
  });

  const [uploadDocForm, setUploadDocForm] = useState<{
    category: string;
    fileName: string;
    description: string;
    fileContentBase64: string;
    contentType: string;
  }>({
    category: 'UsaCommercialInvoice',
    fileName: '',
    description: '',
    fileContentBase64: '',
    contentType: '',
  });

  const [ediForm, setEdiForm] = useState<IngestEdi204Request>({
    partnerCode: '',
    controlNumber: '',
    rawEdiPayload: '',
    customerName: '',
    originLocation: '',
    destinationLocation: '',
    scheduledLoadingDate: new Date(Date.now() + 18 * 3600 * 1000).toISOString().slice(0, 16),
    scheduledDeliveryDate: new Date(Date.now() + 42 * 3600 * 1000).toISOString().slice(0, 16),
    totalWeightKg: 0,
    bookingReference: '',
    containerNumber: '',
  });

  return {
    activeCompany,
    setActiveCompany,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    successMsg,
    setSuccessMsg,
    kpis,
    setKpis,
    orders,
    setOrders,
    pendingOrders,
    setPendingOrders,
    selectedOrder,
    setSelectedOrder,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showCreateModal,
    setShowCreateModal,
    showAssignModal,
    setShowAssignModal,
    showItemModal,
    setShowItemModal,
    showMachineryModal,
    setShowMachineryModal,
    showDocumentModal,
    setShowDocumentModal,
    showEdiModal,
    setShowEdiModal,
    showSealModal,
    setShowSealModal,
    newOrderForm,
    setNewOrderForm,
    assignForm,
    setAssignForm,
    cargoItemForm,
    setCargoItemForm,
    machineryForm,
    setMachineryForm,
    uploadDocForm,
    setUploadDocForm,
    ediForm,
    setEdiForm,
  };
}

export type ShippingOrderState = ReturnType<typeof useShippingOrderState>;
