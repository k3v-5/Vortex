import { useState } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  ProcurementPurchaseOrderDto,
  CreateProcurementWorkflowOrderPayload,
  AuthorizePurchaseOrderPayload,
  RegisterProcurementInvoicePayload,
  RegisterPurchasePaymentPayload,
  CreateVendorPriceListPayload,
  RegisterWarrantyProviderPayload,
} from '../../types/modular-engine';
import {
  NewOrderFormState,
  NewInvoiceFormState,
  NewPaymentFormState,
  NewPriceListFormState,
  NewWarrantyFormState,
} from './types';

interface UseProcurementOperationsProps {
  selectedCompanyId: number;
  loadData: () => Promise<void>;
  setError?: (err: string | null) => void;
}

export const useProcurementWorkflowOperations = ({
  selectedCompanyId,
  loadData,
  setError,
}: UseProcurementOperationsProps) => {
  const { user } = useAuth();

  const [isOrderModalOpen, setIsOrderModalOpen] = useState(false);
  const [isApprovalModalOpen, setIsApprovalModalOpen] = useState(false);
  const [isInvoiceModalOpen, setIsInvoiceModalOpen] = useState(false);
  const [isPaymentModalOpen, setIsPaymentModalOpen] = useState(false);
  const [isPriceListModalOpen, setIsPriceListModalOpen] = useState(false);
  const [isWarrantyModalOpen, setIsWarrantyModalOpen] = useState(false);

  const [selectedOrder, setSelectedOrder] = useState<ProcurementPurchaseOrderDto | null>(null);

  const [newOrder, setNewOrder] = useState<NewOrderFormState>({
    vendorId: 0,
    vendorName: '',
    vendorRfc: '',
    destinationType: 'WORKSHOP',
    destinationName: '',
    promisedDeliveryDate: new Date(Date.now() + 5 * 86400000).toISOString().split('T')[0],
    currency: 'MXN',
    paymentTerms: '',
    notes: '',
    items: [
      {
        partNumber: '',
        description: '',
        quantity: 1,
        unitOfMeasure: '',
        unitPrice: 0,
        vatRate: 0.16,
        retentionRate: 0.00,
      },
    ],
  });

  const [approvalDecision, setApprovalDecision] = useState<'APPROVED' | 'REJECTED'>('APPROVED');
  const [approvalComments, setApprovalComments] = useState('');
  const [approverRole, setApproverRole] = useState('JEFE_COMPRAS');

  const [newInvoice, setNewInvoice] = useState<NewInvoiceFormState>({
    purchaseOrderId: 0,
    purchaseOrderFolio: '',
    vendorId: 0,
    vendorName: '',
    vendorRfc: '',
    invoiceSeries: '',
    invoiceFolio: '',
    fiscalUuid: '',
    issueDateUtc: new Date().toISOString().split('T')[0],
    dueDateUtc: new Date(Date.now() + 30 * 86400000).toISOString().split('T')[0],
    subtotal: 0,
    taxAmount: 0,
    retentionAmount: 0,
    totalAmount: 0,
    currency: 'MXN',
    notes: '',
  });

  const [newPayment, setNewPayment] = useState<NewPaymentFormState>({
    invoiceId: 0,
    invoiceFolio: '',
    paymentAmount: 0,
    paymentDateUtc: new Date(Date.now() + 7 * 86400000).toISOString().split('T')[0],
    paymentMethod: 'TRANSFER_SPEI',
    bankAccountId: 0,
    bankAccountName: '',
    bankReference: '',
    notes: '',
  });

  const [newPriceList, setNewPriceList] = useState<NewPriceListFormState>({
    vendorId: 0,
    vendorName: '',
    listCode: '',
    effectiveStartDate: new Date().toISOString().split('T')[0],
    effectiveEndDate: new Date(Date.now() + 365 * 86400000).toISOString().split('T')[0],
    notes: '',
    items: [
      {
        partNumber: '',
        description: '',
        unitPrice: 0,
        currency: 'MXN',
        minimumOrderQuantity: 1,
        leadTimeDays: 0,
      },
    ],
  });

  const [newWarranty, setNewWarranty] = useState<NewWarrantyFormState>({
    vendorId: 0,
    vendorName: '',
    warrantyPolicyFolio: '',
    coverageType: 'PARTS_AND_LABOR',
    effectiveUntil: new Date(Date.now() + 365 * 86400000).toISOString().split('T')[0],
    maxCoverageAmount: 0,
    contactPhone: '',
    contactEmail: '',
  });

  const handleCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newOrder.vendorName.trim() || newOrder.items.length === 0) return;

    try {
      const payload: CreateProcurementWorkflowOrderPayload = {
        vendorId: newOrder.vendorId,
        vendorName: newOrder.vendorName.trim(),
        vendorRfc: newOrder.vendorRfc.trim(),
        destinationType: newOrder.destinationType,
        destinationName: newOrder.destinationName.trim(),
        promisedDeliveryDateUtc: newOrder.promisedDeliveryDate
          ? new Date(newOrder.promisedDeliveryDate).toISOString()
          : undefined,
        currency: newOrder.currency,
        paymentTerms: newOrder.paymentTerms,
        notes: newOrder.notes.trim(),
        items: newOrder.items.map((i) => ({
          partNumber: i.partNumber,
          description: i.description,
          quantity: Number(i.quantity),
          unitOfMeasure: i.unitOfMeasure,
          unitPrice: Number(i.unitPrice),
          vatRate: Number(i.vatRate),
          retentionRate: Number(i.retentionRate),
        })),
      };

      await api.procurementWorkflow.createPurchaseOrder(payload, selectedCompanyId);
      setIsOrderModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al emitir orden de compra.');
    }
  };

  const handleAuthorizeOrReject = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrder) return;

    try {
      const payload: AuthorizePurchaseOrderPayload = {
        approverUserId: user?.id ?? 0,
        approverUserName: user?.fullName || user?.username || '',
        approverRole: approverRole,
        decision: approvalDecision,
        comments: approvalComments.trim(),
      };

      if (approvalDecision === 'APPROVED') {
        await api.procurementWorkflow.authorizePurchaseOrder(selectedOrder.id, payload, selectedCompanyId);
      } else {
        await api.procurementWorkflow.rejectPurchaseOrder(selectedOrder.id, payload, selectedCompanyId);
      }

      setIsApprovalModalOpen(false);
      setSelectedOrder(null);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error en proceso de autorización.');
    }
  };

  const handleRegisterInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newInvoice.invoiceFolio.trim()) return;

    try {
      const payload: RegisterProcurementInvoicePayload = {
        purchaseOrderId: newInvoice.purchaseOrderId > 0 ? newInvoice.purchaseOrderId : undefined,
        purchaseOrderFolio: newInvoice.purchaseOrderFolio || undefined,
        vendorId: newInvoice.vendorId,
        vendorName: newInvoice.vendorName.trim(),
        vendorRfc: newInvoice.vendorRfc.trim(),
        invoiceSeries: newInvoice.invoiceSeries.trim(),
        invoiceFolio: newInvoice.invoiceFolio.trim(),
        fiscalUuid: newInvoice.fiscalUuid.trim(),
        issueDateUtc: new Date(newInvoice.issueDateUtc).toISOString(),
        dueDateUtc: new Date(newInvoice.dueDateUtc).toISOString(),
        subtotal: Number(newInvoice.subtotal),
        taxAmount: Number(newInvoice.taxAmount),
        retentionAmount: Number(newInvoice.retentionAmount),
        totalAmount: Number(newInvoice.totalAmount),
        currency: newInvoice.currency,
        notes: newInvoice.notes.trim(),
      };

      await api.procurementWorkflow.registerVendorInvoice(payload, selectedCompanyId);
      setIsInvoiceModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar factura.');
    }
  };

  const handleRegisterPayment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (newPayment.invoiceId === 0 && !newPayment.invoiceFolio.trim()) return;

    try {
      const payload: RegisterPurchasePaymentPayload = {
        invoiceId: newPayment.invoiceId,
        invoiceFolio: newPayment.invoiceFolio.trim(),
        paymentAmount: Number(newPayment.paymentAmount),
        paymentDateUtc: new Date(newPayment.paymentDateUtc).toISOString(),
        paymentMethod: newPayment.paymentMethod,
        bankAccountId: newPayment.bankAccountId,
        bankAccountName: newPayment.bankAccountName,
        bankReference: newPayment.bankReference.trim(),
        notes: newPayment.notes.trim(),
      };

      await api.procurementWorkflow.registerPurchasePayment(payload, selectedCompanyId);
      setIsPaymentModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al programar pago.');
    }
  };

  const handleConfirmPayment = async (paymentId: number) => {
    try {
      await api.procurementWorkflow.confirmPurchasePayment(paymentId, 'tesoreria.corporativa', selectedCompanyId);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al confirmar pago.');
    }
  };

  const handleCreatePriceList = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newPriceList.listCode.trim() || newPriceList.items.length === 0) return;

    try {
      const payload: CreateVendorPriceListPayload = {
        vendorId: newPriceList.vendorId,
        vendorName: newPriceList.vendorName.trim(),
        listCode: newPriceList.listCode.trim(),
        effectiveStartDateUtc: new Date(newPriceList.effectiveStartDate).toISOString(),
        effectiveEndDateUtc: new Date(newPriceList.effectiveEndDate).toISOString(),
        notes: newPriceList.notes.trim(),
        items: newPriceList.items.map((i) => ({
          partNumber: i.partNumber,
          description: i.description,
          unitPrice: Number(i.unitPrice),
          currency: i.currency,
          minimumOrderQuantity: Number(i.minimumOrderQuantity),
          leadTimeDays: Number(i.leadTimeDays),
        })),
      };

      await api.procurementWorkflow.createVendorPriceList(payload, selectedCompanyId);
      setIsPriceListModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar lista de precios.');
    }
  };

  const handleRegisterWarranty = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newWarranty.warrantyPolicyFolio.trim()) return;

    try {
      const payload: RegisterWarrantyProviderPayload = {
        vendorId: newWarranty.vendorId,
        vendorName: newWarranty.vendorName.trim(),
        warrantyPolicyFolio: newWarranty.warrantyPolicyFolio.trim(),
        coverageType: newWarranty.coverageType,
        effectiveUntilUtc: new Date(newWarranty.effectiveUntil).toISOString(),
        maxCoverageAmount: Number(newWarranty.maxCoverageAmount),
        contactPhone: newWarranty.contactPhone.trim(),
        contactEmail: newWarranty.contactEmail.trim(),
      };

      await api.procurementWorkflow.registerWarrantyProvider(payload, selectedCompanyId);
      setIsWarrantyModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar póliza de garantía.');
    }
  };

  return {
    isOrderModalOpen,
    setIsOrderModalOpen,
    isApprovalModalOpen,
    setIsApprovalModalOpen,
    isInvoiceModalOpen,
    setIsInvoiceModalOpen,
    isPaymentModalOpen,
    setIsPaymentModalOpen,
    isPriceListModalOpen,
    setIsPriceListModalOpen,
    isWarrantyModalOpen,
    setIsWarrantyModalOpen,
    selectedOrder,
    setSelectedOrder,
    newOrder,
    setNewOrder,
    approvalDecision,
    setApprovalDecision,
    approvalComments,
    setApprovalComments,
    approverRole,
    setApproverRole,
    newInvoice,
    setNewInvoice,
    newPayment,
    setNewPayment,
    newPriceList,
    setNewPriceList,
    newWarranty,
    setNewWarranty,
    handleCreateOrder,
    handleAuthorizeOrReject,
    handleRegisterInvoice,
    handleRegisterPayment,
    handleConfirmPayment,
    handleCreatePriceList,
    handleRegisterWarranty,
  };
};
