import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  type ProcurementDashboardSummaryDto,
  type ProcurementOrderDto,
  type PurchaseRequisitionDto,
  type VendorQuotationDto,
  type CreatePurchaseRequisitionRequest,
  type CreateProcurementOrderRequest,
  type ApproveProcurementOrderRequest,
  type ConvertRequisitionToOrderRequest,
  type SelectVendorQuotationRequest,
  type FulfillRequisitionItemsRequest,
  RequisitionStatus,
} from './types';
import type { useProcurementForms } from './useProcurementForms';

interface UseProcurementOperationsProps {
  companyId: number;
  userName: string;
  forms: ReturnType<typeof useProcurementForms>;
}

export const useProcurementOperations = ({
  companyId,
  userName,
  forms,
}: UseProcurementOperationsProps) => {
  const [activeTab, setActiveTab] = useState<'orders' | 'requisitions' | 'quotations' | 'fulfillment' | 'policies'>('orders');
  const [kpis, setKpis] = useState<ProcurementDashboardSummaryDto | null>(null);
  const [orders, setOrders] = useState<ProcurementOrderDto[]>([]);
  const [requisitions, setRequisitions] = useState<PurchaseRequisitionDto[]>([]);
  const [quotations, setQuotations] = useState<VendorQuotationDto[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [message, setMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [kpiRes, ordersRes, reqsRes] = await Promise.all([
        api.getProcurementDashboardSummary(companyId),
        api.getProcurementOrders(companyId),
        api.getProcurementRequisitions(companyId),
      ]);
      setKpis(kpiRes);
      setOrders(ordersRes);
      setRequisitions(reqsRes);

      if (reqsRes.length > 0) {
        const quotesPromises = reqsRes.slice(0, 5).map((r) => api.getProcurementQuotationsByRequisition(r.id));
        const quotesArrays = await Promise.all(quotesPromises);
        setQuotations(quotesArrays.flat());
      } else {
        setQuotations([]);
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar datos del módulo de compras.';
      setMessage({ type: 'error', text: msg });
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [companyId, loadData]);

  const handleCreateRequisition = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreatePurchaseRequisitionRequest = {
        companyId,
        requestedByEmployeeId: forms.reqEmployeeId,
        requestedByEmployeeName: forms.reqEmployeeName,
        department: forms.reqDepartment,
        destinationType: forms.reqDestinationType,
        targetUnitNumber: forms.reqTargetUnit,
        costCenterCode: forms.reqCostCenter,
        requiredDateUtc: new Date(Date.now() + 5 * 24 * 60 * 60 * 1000).toISOString(),
        justification: forms.reqJustification,
        items: [
          {
            itemCode: forms.reqItemCode,
            description: forms.reqItemDesc,
            quantityRequested: forms.reqItemQty,
            unitOfMeasure: 'PZA',
            estimatedUnitPrice: forms.reqItemPrice,
            notes: '',
          },
        ],
      };

      await api.createProcurementRequisition(payload, companyId);
      setMessage({ type: 'success', text: 'Requisición de compra creada exitosamente.' });
      forms.setShowNewRequisitionModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ type: 'error', text: msg || 'Error al crear requisición.' });
    }
  };

  const handleCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const promisedDate = new Date(Date.now() + forms.orderDeliveryDays * 24 * 60 * 60 * 1000).toISOString();
      const payload: CreateProcurementOrderRequest = {
        companyId,
        vendorId: forms.orderVendorId,
        vendorName: forms.orderVendorName,
        vendorRfc: forms.orderVendorRfc,
        vendorEmail: forms.orderVendorEmail,
        vendorPhone: forms.orderVendorPhone,
        promisedDeliveryDateUtc: promisedDate,
        destinationType: forms.orderDestinationType,
        targetUnitNumber: forms.orderTargetUnit,
        costCenterCode: forms.orderCostCenter,
        currency: 'MXN',
        exchangeRate: 1.0,
        paymentTerms: forms.orderTerms,
        observations: forms.orderObservations,
        items: [
          {
            itemCode: forms.orderItemCode,
            description: forms.orderItemDesc,
            quantityOrdered: forms.orderItemQty,
            unitOfMeasure: forms.orderItemUnit,
            unitPrice: forms.orderItemPrice,
            discountPercent: 0,
            taxPercent: 16,
            warehouseId: forms.orderItemWarehouseId,
            notes: '',
          },
        ],
      };

      await api.createProcurementOrder(payload, companyId);
      setMessage({ type: 'success', text: 'Orden de Compra generada correctamente en estatus Por Autorizar.' });
      forms.setShowNewOrderModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ type: 'error', text: msg || 'Error al crear orden de compra.' });
    }
  };

  const handleApproveOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedOrder) return;
    try {
      const payload: ApproveProcurementOrderRequest = {
        orderId: forms.selectedOrder.id,
        approvedByUser: forms.authorizerUser.trim() || userName,
        isSecondApproval: forms.isSecondApproval,
        notes: forms.approvalNotes,
      };

      const res = await api.approveProcurementOrder(payload);
      setMessage({
        type: 'success',
        text: `Orden ${res.folio} autorizada exitosamente. ${
          res.approvalDigestSha256
            ? `Sellada digitalmente con Control (${res.approvalDigestSha256.substring(0, 16)}...).`
            : 'Pendiente de segunda firma.'
        }`,
      });
      forms.setShowApproveOrderModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ type: 'error', text: msg || 'Error al autorizar orden de compra.' });
    }
  };

  const handleConvertRequisition = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedRequisition) return;
    try {
      const payload: ConvertRequisitionToOrderRequest = {
        requisitionId: forms.selectedRequisition.id,
        vendorId: forms.convertVendorId,
        vendorName: forms.convertVendorName,
        vendorRfc: forms.convertVendorRfc,
        vendorEmail: forms.convertVendorEmail,
        vendorPhone: forms.convertVendorPhone,
        promisedDeliveryDateUtc: new Date(Date.now() + 3 * 24 * 60 * 60 * 1000).toISOString(),
        paymentTerms: forms.convertPaymentTerms,
        observations: `Conversión directa desde ${forms.selectedRequisition.folio}`,
        createdBy: userName,
      };

      await api.convertRequisitionToOrder(payload);
      setMessage({
        type: 'success',
        text: `Requisición ${forms.selectedRequisition.folio} convertida a Orden de Compra exitosamente.`,
      });
      forms.setShowConvertModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ type: 'error', text: msg || 'Error al convertir requisición.' });
    }
  };

  const handleSelectQuotation = async (quotationId: number) => {
    const selectionNotes = window.prompt('Justificación de la adjudicación:');
    if (!selectionNotes) return;
    try {
      const payload: SelectVendorQuotationRequest = {
        quotationId,
        selectedByUser: userName,
        selectionNotes,
      };

      await api.selectProcurementQuotation(payload);
      setMessage({
        type: 'success',
        text: 'Cotización seleccionada como ganadora. Las cotizaciones competidoras fueron descalificadas.',
      });
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ type: 'error', text: msg || 'Error al seleccionar cotización.' });
    }
  };

  const handleFulfillRequisition = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedRequisition || forms.selectedRequisition.items.length === 0) return;
    try {
      const firstItem = forms.selectedRequisition.items[0];
      const payload: FulfillRequisitionItemsRequest = {
        requisitionId: forms.selectedRequisition.id,
        items: [
          {
            requisitionItemId: firstItem.id,
            quantityToFulfill: forms.fulfillQty,
          },
        ],
        warehouseUser: forms.warehouseUser,
      };

      const res = await api.fulfillProcurementRequisition(payload);
      setMessage({
        type: 'success',
        text: `Surtido registrado. Requisición ${res.folio} actualizada a ${RequisitionStatus[res.status]}.`,
      });
      forms.setShowFulfillModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ type: 'error', text: msg || 'Error al surtir requisición.' });
    }
  };

  return {
    activeTab,
    setActiveTab,
    kpis,
    orders,
    requisitions,
    quotations,
    loading,
    message,
    setMessage,
    loadData,
    handleCreateRequisition,
    handleCreateOrder,
    handleApproveOrder,
    handleConvertRequisition,
    handleSelectQuotation,
    handleFulfillRequisition,
  };
};
