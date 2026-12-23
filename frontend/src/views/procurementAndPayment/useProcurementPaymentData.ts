import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  ProcurementPaymentKpisDto,
  PurchaseOrderAuthorizationDto,
  PurchaseOrderLineItemDto,
  InvoicePurchaseOrderLinkDto,
  InvoicePartRelationshipDto,
  PaymentSchedulingBatchDto,
  PaymentSchedulingItemDto,
  MassivePaymentDisbursementDto,
  WarehousePurchaseRequisitionDto,
  GoodsReceiptConfirmationDto,
} from './procurementPaymentTypes';

export function useProcurementPaymentData(companyId: number) {
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<ProcurementPaymentKpisDto | null>(null);
  const [authorizations, setAuthorizations] = useState<PurchaseOrderAuthorizationDto[]>([]);
  const [selectedPoId, setSelectedPoId] = useState<number>(0);
  const [lineItems, setLineItems] = useState<PurchaseOrderLineItemDto[]>([]);
  const [selectedInvoiceId, setSelectedInvoiceId] = useState<number>(0);
  const [invoiceParts, setInvoiceParts] = useState<InvoicePartRelationshipDto[]>([]);
  const [invoiceLinks, setInvoiceLinks] = useState<InvoicePurchaseOrderLinkDto[]>([]);
  const [paymentBatches, setPaymentBatches] = useState<PaymentSchedulingBatchDto[]>([]);
  const [selectedBatchId, setSelectedBatchId] = useState<number | null>(null);
  const [batchItems, setBatchItems] = useState<PaymentSchedulingItemDto[]>([]);
  const [disbursements, setDisbursements] = useState<MassivePaymentDisbursementDto[]>([]);
  const [requisitions, setRequisitions] = useState<WarehousePurchaseRequisitionDto[]>([]);
  const [goodsReceipts, setGoodsReceipts] = useState<GoodsReceiptConfirmationDto[]>([]);

  const loadData = useCallback(async () => {
    setError(null);
    setLoading(true);
    try {
      const [kpiRes, authRes, linkRes, batchRes, disbRes, reqRes, rcpRes] = await Promise.all([
        api.procurementPayments.getKpis(companyId),
        api.procurementPayments.getAuthorizations(companyId),
        api.procurementPayments.getInvoiceLinks(companyId),
        api.procurementPayments.getPaymentBatches(companyId),
        api.procurementPayments.getDisbursements(companyId),
        api.procurementPayments.getRequisitions(companyId),
        api.procurementPayments.getGoodsReceipts(companyId),
      ]);
      setKpis(kpiRes);
      setAuthorizations(authRes);
      setInvoiceLinks(linkRes);
      setPaymentBatches(batchRes);
      setDisbursements(disbRes);
      setRequisitions(reqRes);
      setGoodsReceipts(rcpRes);

      if (authRes.length > 0) {
        const firstPo = authRes[0].purchaseOrderId;
        setSelectedPoId(firstPo);
        const items = await api.procurementPayments.getLineItems(firstPo, companyId);
        setLineItems(items);
      }
      if (linkRes.length > 0) {
        const firstInv = linkRes[0].supplierInvoiceId;
        setSelectedInvoiceId(firstInv);
        const parts = await api.procurementPayments.getInvoiceParts(firstInv, companyId);
        setInvoiceParts(parts);
      }
      if (batchRes.length > 0) {
        const firstBatch = batchRes[0].id;
        setSelectedBatchId(firstBatch);
        const bItems = await api.procurementPayments.getBatchItems(firstBatch, companyId);
        setBatchItems(bItems);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando cuentas por pagar');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleSelectPo = async (poId: number) => {
    setSelectedPoId(poId);
    try {
      const items = await api.procurementPayments.getLineItems(poId, companyId);
      setLineItems(items);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al consultar partidas de OC');
    }
  };

  const handleSelectInvoice = async (invId: number) => {
    setSelectedInvoiceId(invId);
    try {
      const parts = await api.procurementPayments.getInvoiceParts(invId, companyId);
      setInvoiceParts(parts);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al consultar refacciones de factura');
    }
  };

  const handleSelectBatch = async (bId: number) => {
    setSelectedBatchId(bId);
    try {
      const bItems = await api.procurementPayments.getBatchItems(bId, companyId);
      setBatchItems(bItems);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al consultar partidas del lote de pago');
    }
  };

  return {
    loading,
    error,
    setError,
    kpis,
    authorizations,
    selectedPoId,
    lineItems,
    selectedInvoiceId,
    invoiceParts,
    invoiceLinks,
    paymentBatches,
    selectedBatchId,
    batchItems,
    disbursements,
    requisitions,
    goodsReceipts,
    loadData,
    handleSelectPo,
    handleSelectInvoice,
    handleSelectBatch,
  };
}
