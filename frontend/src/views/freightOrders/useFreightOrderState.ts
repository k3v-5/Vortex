import { useState } from 'react';
import { getActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  FreightOrderSummaryDto,
  CustomerFreightOrderDto,
  FreightOrderCloningLogDto,
  CreateFreightOrderDto,
  AssignFreightOrderToDispatchDto,
  MarkFreightOrderDeliveredDto,
  InvoiceFreightOrderDto,
  CloneFreightOrderDto,
  AddFreightOrderProductDto,
  AddFreightOrderChargeDto,
  AddFreightOrderAttachmentDto,
} from '../../types/modular-engine';

export function useFreightOrderState(initialCompanyId?: number) {
  const { user } = useAuth();
  const [activeCompanyId, setActiveCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId() || 1);
  const [activeTab, setActiveTab] = useState<'pedidos' | 'asignacion' | 'despacho' | 'facturacion' | 'clonacion' | 'detalle'>('pedidos');
  const [loading, setLoading] = useState<boolean>(false);
  const [message, setMessage] = useState<{ text: string; type: 'success' | 'error' } | null>(null);

  const [summary, setSummary] = useState<FreightOrderSummaryDto | null>(null);
  const [orders, setOrders] = useState<CustomerFreightOrderDto[]>([]);
  const [pendingAssignmentOrders, setPendingAssignmentOrders] = useState<CustomerFreightOrderDto[]>([]);
  const [pendingDispatchOrders, setPendingDispatchOrders] = useState<CustomerFreightOrderDto[]>([]);
  const [pendingInvoicingOrders, setPendingInvoicingOrders] = useState<CustomerFreightOrderDto[]>([]);
  const [cloningLogs, setCloningLogs] = useState<FreightOrderCloningLogDto[]>([]);
  const [selectedOrder, setSelectedOrder] = useState<CustomerFreightOrderDto | null>(null);

  const [filterText, setFilterText] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('Todos');

  // Modals
  const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
  const [showConfirmModal, setShowConfirmModal] = useState<boolean>(false);
  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [showDeliverModal, setShowDeliverModal] = useState<boolean>(false);
  const [showInvoiceModal, setShowInvoiceModal] = useState<boolean>(false);
  const [showCloneModal, setShowCloneModal] = useState<boolean>(false);
  const [showAddProductModal, setShowAddProductModal] = useState<boolean>(false);
  const [showAddChargeModal, setShowAddChargeModal] = useState<boolean>(false);
  const [showAddAttachmentModal, setShowAddAttachmentModal] = useState<boolean>(false);

  // Forms
  const [createOrderForm, setCreateOrderForm] = useState<CreateFreightOrderDto>({
    companyId: activeCompanyId,
    bookingReference: '',
    customerId: 0,
    customerName: '',
    customerPurchaseOrder: '',
    commercialAgreementCode: '',
    commercialAgreementName: '',
    cargoType: 'GeneralSeca',
    scheduledLoadingDateUtc: new Date(Date.now() + 86400000).toISOString().split('T')[0] + 'T08:00:00Z',
    estimatedDeliveryDateUtc: new Date(Date.now() + 86400000 * 3).toISOString().split('T')[0] + 'T18:00:00Z',
    originLocationName: '',
    originAddress: '',
    destinationLocationName: '',
    destinationAddress: '',
    totalWeightKg: 0,
    totalPieces: 0,
    estimatedKm: 0,
    isFullTrip: true,
    containerNumber: '',
    containerType: '',
    freightRateAmount: 0,
    currency: 'MXN',
    notes: '',
  });

  const [confirmUserName, setConfirmUserName] = useState<string>('');

  const [assignForm, setAssignForm] = useState<AssignFreightOrderToDispatchDto>({
    id: 0,
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    assignedTractorCode: '',
    assignedTrailerCode: '',
    assignedDriverFullName: '',
  });

  const [deliverForm, setDeliverForm] = useState<MarkFreightOrderDeliveredDto>({
    id: 0,
    deliveryDateUtc: new Date().toISOString(),
    receivedByPerson: '',
    notes: '',
  });

  const [invoiceForm, setInvoiceForm] = useState<InvoiceFreightOrderDto>({
    id: 0,
    invoiceUuid: '',
    invoiceFolio: '',
    invoiceDateUtc: new Date().toISOString(),
  });

  const [cloneForm, setCloneForm] = useState<CloneFreightOrderDto>({
    sourceFreightOrderId: 0,
    targetScheduledLoadingDateUtc: new Date(Date.now() + 86400000 * 7).toISOString().split('T')[0] + 'T08:00:00Z',
    targetEstimatedDeliveryDateUtc: new Date(Date.now() + 86400000 * 9).toISOString().split('T')[0] + 'T18:00:00Z',
    clonedByUser: user?.fullName || user?.username || '',
    customerPurchaseOrder: '',
    notes: '',
  });

  const [productForm, setProductForm] = useState<AddFreightOrderProductDto>({
    freightOrderId: 0,
    satProductServiceCode: '24111503',
    description: '',
    quantity: 0,
    unitOfMeasure: 'Piezas',
    satUnitCode: 'H87',
    weightKg: 0,
    volumeM3: 42.5,
    packagingType: 'TarimaPallet',
    satPackagingCode: '',
    isHazardousMaterial: false,
    hazMatCode: '',
    customsPedimentoNumber: '',
    estimatedValueMxn: 0,
    notes: '',
  });

  const [chargeForm, setChargeForm] = useState<AddFreightOrderChargeDto>({
    freightOrderId: 0,
    conceptCode: '',
    conceptDescription: '',
    subtotal: 0,
    vatPercentage: 0,
    vatRetentionPercentage: 0,
    currency: 'MXN',
    billableToCustomer: true,
  });

  const [attachmentForm, setAttachmentForm] = useState<AddFreightOrderAttachmentDto>({
    freightOrderId: 0,
    documentTypeName: '',
    fileName: '',
    fileExtension: '',
    fileSizeBytes: 0,
    storageUrl: '',
    mimeType: '',
    uploadedByUser: user?.fullName || user?.username || '',
  });

  return {
    activeCompanyId,
    setActiveCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    message,
    setMessage,
    summary,
    setSummary,
    orders,
    setOrders,
    pendingAssignmentOrders,
    setPendingAssignmentOrders,
    pendingDispatchOrders,
    setPendingDispatchOrders,
    pendingInvoicingOrders,
    setPendingInvoicingOrders,
    cloningLogs,
    setCloningLogs,
    selectedOrder,
    setSelectedOrder,
    filterText,
    setFilterText,
    statusFilter,
    setStatusFilter,

    // Modals
    showCreateModal,
    setShowCreateModal,
    showConfirmModal,
    setShowConfirmModal,
    showAssignModal,
    setShowAssignModal,
    showDeliverModal,
    setShowDeliverModal,
    showInvoiceModal,
    setShowInvoiceModal,
    showCloneModal,
    setShowCloneModal,
    showAddProductModal,
    setShowAddProductModal,
    showAddChargeModal,
    setShowAddChargeModal,
    showAddAttachmentModal,
    setShowAddAttachmentModal,

    // Forms
    createOrderForm,
    setCreateOrderForm,
    confirmUserName,
    setConfirmUserName,
    assignForm,
    setAssignForm,
    deliverForm,
    setDeliverForm,
    invoiceForm,
    setInvoiceForm,
    cloneForm,
    setCloneForm,
    productForm,
    setProductForm,
    chargeForm,
    setChargeForm,
    attachmentForm,
    setAttachmentForm,
  };
}

export type FreightOrderState = ReturnType<typeof useFreightOrderState>;
