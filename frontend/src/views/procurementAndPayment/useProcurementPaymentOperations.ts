import React from 'react';
import { api } from '../../api/client';
import type {
  CreatePurchaseOrderAuthorizationRequest,
  DecidePurchaseOrderAuthorizationRequest,
  CreatePurchaseOrderLineItemRequest,
  LinkInvoicePurchaseOrderRequest,
  CreateInvoicePartRelationshipRequest,
  CreatePaymentSchedulingBatchRequest,
  AddPaymentSchedulingItemRequest,
  ExecuteMassivePaymentDisbursementRequest,
  CreateWarehousePurchaseRequisitionRequest,
  CreateGoodsReceiptConfirmationRequest,
} from './procurementPaymentTypes';
import type { useProcurementPaymentForms } from './useProcurementPaymentForms';

type FormsType = ReturnType<typeof useProcurementPaymentForms>;

export function useProcurementPaymentOperations(
  companyId: number,
  loadData: () => Promise<void>,
  handleSelectPo: (poId: number) => Promise<void>,
  handleSelectInvoice: (invId: number) => Promise<void>,
  handleSelectBatch: (bId: number) => Promise<void>,
  selectedBatchId: number | null,
  forms: FormsType,
  onError?: (msg: string) => void
) {
  const handleCreateAuth = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreatePurchaseOrderAuthorizationRequest = {
        purchaseOrderId: Number(forms.authPoId),
        purchaseOrderFolio: forms.authPoFolio,
        supplierId: Number(forms.authSupplierId),
        supplierName: forms.authSupplierName,
        totalAmountMxn: Number(forms.authTotalAmount),
        operationalBaseCode: forms.authBaseCode,
      };
      await api.procurementPayments.createAuthorization(payload, companyId);
      forms.setIsAuthModalOpen(false);
      loadData();
    } catch (err: any) {
      const msg = `Error creando autorización de OC: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleDecideAuth = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedAuth) return;
    try {
      const payload: DecidePurchaseOrderAuthorizationRequest = {
        authorizationId: forms.selectedAuth.id,
        isApproved: forms.decideIsApproved,
        authorizedBy: forms.decideAuthorizer,
        rejectionReason: forms.decideIsApproved ? '' : forms.decideReason,
      };
      await api.procurementPayments.decideAuthorization(payload, companyId);
      forms.setIsDecideModalOpen(false);
      forms.setSelectedAuth(null);
      loadData();
    } catch (err: any) {
      const msg = `Error resolviendo autorización: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateLineItem = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreatePurchaseOrderLineItemRequest = {
        purchaseOrderId: Number(forms.itemPoId),
        purchaseOrderFolio: forms.itemPoFolio,
        lineItemNumber: Number(forms.itemNumber),
        productCode: forms.itemCode,
        description: forms.itemDesc,
        quantity: Number(forms.itemQty),
        unitPriceMxn: Number(forms.itemPrice),
        vatRatePercentage: Number(forms.itemVatRate),
        unitOfMeasure: forms.itemUom,
        partCategory: forms.itemCategory,
      };
      await api.procurementPayments.createLineItem(payload, companyId);
      forms.setIsLineItemModalOpen(false);
      handleSelectPo(forms.itemPoId);
    } catch (err: any) {
      const msg = `Error agregando partida a OC: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleLinkInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: LinkInvoicePurchaseOrderRequest = {
        supplierInvoiceId: Number(forms.linkInvoiceId),
        supplierInvoiceFolio: forms.linkInvoiceFolio,
        fiscalUuid: forms.linkFiscalUuid,
        purchaseOrderId: Number(forms.linkPoId),
        purchaseOrderFolio: forms.linkPoFolio,
        linkedAmountMxn: Number(forms.linkAmount),
        invoiceTotalMxn: Number(forms.linkInvoiceTotal),
        notes: forms.linkNotes,
      };
      await api.procurementPayments.linkInvoice(payload, companyId);
      forms.setIsInvoiceLinkModalOpen(false);
      loadData();
    } catch (err: any) {
      const msg = `Error vinculando factura con OC: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateInvoicePart = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateInvoicePartRelationshipRequest = {
        supplierInvoiceId: Number(forms.partInvoiceId),
        supplierInvoiceFolio: forms.partInvoiceFolio,
        partCode: forms.partCode,
        partName: forms.partName,
        workOrderId: forms.partWoId ? Number(forms.partWoId) : undefined,
        quantity: Number(forms.partQty),
        unitCostMxn: Number(forms.partUnitCost),
        isInventoryItem: forms.partIsInventory,
        warehouseCode: forms.partWarehouse,
      };
      await api.procurementPayments.createInvoicePart(payload, companyId);
      forms.setIsInvoicePartModalOpen(false);
      handleSelectInvoice(forms.partInvoiceId);
    } catch (err: any) {
      const msg = `Error registrando refacción a factura: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreatePaymentSchedulingBatchRequest = {
        batchFolio: forms.batchFolio,
        scheduledPaymentDateUtc: new Date(forms.batchDate).toISOString(),
        bankAccountId: Number(forms.batchBankId),
        bankAccountNumber: forms.batchAccountNum,
        currencyCode: forms.batchCurrency,
        approvedBy: forms.batchApprover,
        remarks: forms.batchRemarks,
      };
      await api.procurementPayments.createPaymentBatch(payload, companyId);
      forms.setIsBatchModalOpen(false);
      loadData();
    } catch (err: any) {
      const msg = `Error creando lote de pagos: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleAddBatchItem = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: AddPaymentSchedulingItemRequest = {
        batchId: Number(forms.itemBatchId),
        supplierInvoiceId: Number(forms.itemInvId),
        supplierInvoiceFolio: forms.itemInvFolio,
        supplierId: Number(forms.itemSupplierId),
        supplierName: forms.itemSupplierName,
        scheduledAmountMxn: Number(forms.itemSchedAmount),
        remainingBalanceMxn: Number(forms.itemRemBalance),
        commissionPercentage: Number(forms.itemCommissionPct),
        paymentMethodCode: forms.itemPayMethod,
      };
      await api.procurementPayments.addBatchItem(payload, companyId);
      forms.setIsBatchItemModalOpen(false);
      if (selectedBatchId) {
        handleSelectBatch(selectedBatchId);
      }
    } catch (err: any) {
      const msg = `Error agregando partida al lote de pago: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleExecuteDisbursement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: ExecuteMassivePaymentDisbursementRequest = {
        batchId: Number(forms.disbBatchId),
        disbursementFolio: forms.disbFolio,
        accountingVoucherId: forms.disbVoucherId ? Number(forms.disbVoucherId) : undefined,
        bankingReference: forms.disbBankRef,
        totalDisbursedMxn: Number(forms.disbTotal),
        executedBy: forms.disbExecutor,
        bankConfirmationSlip: forms.disbSlip,
        executionNotes: forms.disbNotes,
      };
      await api.procurementPayments.executeDisbursement(payload, companyId);
      forms.setIsDisbursementModalOpen(false);
      loadData();
    } catch (err: any) {
      const msg = `Error ejecutando dispersión masiva: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateRequisition = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateWarehousePurchaseRequisitionRequest = {
        requisitionFolio: forms.reqFolio,
        departmentCode: forms.reqDept,
        requestedBy: forms.reqBy,
        requiredDateUtc: new Date(forms.reqDate).toISOString(),
        estimatedCostMxn: Number(forms.reqCost),
        justification: forms.reqJust,
      };
      await api.procurementPayments.createRequisition(payload, companyId);
      forms.setIsRequisitionModalOpen(false);
      loadData();
    } catch (err: any) {
      const msg = `Error registrando requisición de almacén: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateReceipt = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateGoodsReceiptConfirmationRequest = {
        receiptFolio: forms.rcpFolio,
        purchaseOrderId: Number(forms.rcpPoId),
        purchaseOrderFolio: forms.rcpPoFolio,
        warehouseId: Number(forms.rcpWhId),
        warehouseName: forms.rcpWhName,
        receiverName: forms.rcpReceiver,
        hasDiscrepancy: forms.rcpHasDiscrepancy,
        discrepancyNotes: forms.rcpDiscrepancyNotes,
      };
      await api.procurementPayments.createGoodsReceipt(payload, companyId);
      forms.setIsReceiptModalOpen(false);
      loadData();
    } catch (err: any) {
      const msg = `Error confirmando recepción de mercancía: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleLiberateReceipt = async (receiptId: number) => {
    try {
      await api.procurementPayments.liberateGoodsReceipt(receiptId, companyId);
      loadData();
    } catch (err: any) {
      const msg = `Error liberando recepción de mercancía: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  return {
    handleCreateAuth,
    handleDecideAuth,
    handleCreateLineItem,
    handleLinkInvoice,
    handleCreateInvoicePart,
    handleCreateBatch,
    handleAddBatchItem,
    handleExecuteDisbursement,
    handleCreateRequisition,
    handleCreateReceipt,
    handleLiberateReceipt,
  };
}
