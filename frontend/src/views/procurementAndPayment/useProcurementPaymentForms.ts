import { useState } from 'react';
import type { PurchaseOrderAuthorizationDto } from './procurementPaymentTypes';

export function useProcurementPaymentForms() {
  const [isAuthModalOpen, setIsAuthModalOpen] = useState<boolean>(false);
  const [isDecideModalOpen, setIsDecideModalOpen] = useState<boolean>(false);
  const [selectedAuth, setSelectedAuth] = useState<PurchaseOrderAuthorizationDto | null>(null);
  const [decideIsApproved, setDecideIsApproved] = useState<boolean>(true);
  const [decideReason, setDecideReason] = useState<string>('');
  const [decideAuthorizer, setDecideAuthorizer] = useState<string>('');

  const [isLineItemModalOpen, setIsLineItemModalOpen] = useState<boolean>(false);
  const [isInvoiceLinkModalOpen, setIsInvoiceLinkModalOpen] = useState<boolean>(false);
  const [isInvoicePartModalOpen, setIsInvoicePartModalOpen] = useState<boolean>(false);
  const [isBatchModalOpen, setIsBatchModalOpen] = useState<boolean>(false);
  const [isBatchItemModalOpen, setIsBatchItemModalOpen] = useState<boolean>(false);
  const [isDisbursementModalOpen, setIsDisbursementModalOpen] = useState<boolean>(false);
  const [isRequisitionModalOpen, setIsRequisitionModalOpen] = useState<boolean>(false);
  const [isReceiptModalOpen, setIsReceiptModalOpen] = useState<boolean>(false);

  const [authPoId, setAuthPoId] = useState<number>(0);
  const [authPoFolio, setAuthPoFolio] = useState<string>('');
  const [authSupplierId, setAuthSupplierId] = useState<number>(201);
  const [authSupplierName, setAuthSupplierName] = useState<string>('');
  const [authTotalAmount, setAuthTotalAmount] = useState<number>(0);
  const [authBaseCode, setAuthBaseCode] = useState<string>('');

  const [itemPoId, setItemPoId] = useState<number>(0);
  const [itemPoFolio, setItemPoFolio] = useState<string>('');
  const [itemNumber, setItemNumber] = useState<number>(2);
  const [itemCode, setItemCode] = useState<string>('');
  const [itemDesc, setItemDesc] = useState<string>('');
  const [itemQty, setItemQty] = useState<number>(10);
  const [itemPrice, setItemPrice] = useState<number>(0);
  const [itemVatRate, setItemVatRate] = useState<number>(0);
  const [itemUom, setItemUom] = useState<string>('PZA');
  const [itemCategory, setItemCategory] = useState<string>('REFACCIONES');

  const [linkInvoiceId, setLinkInvoiceId] = useState<number>(505);
  const [linkInvoiceFolio, setLinkInvoiceFolio] = useState<string>('');
  const [linkFiscalUuid, setLinkFiscalUuid] = useState<string>('');
  const [linkPoId, setLinkPoId] = useState<number>(0);
  const [linkPoFolio, setLinkPoFolio] = useState<string>('');
  const [linkAmount, setLinkAmount] = useState<number>(0);
  const [linkInvoiceTotal, setLinkInvoiceTotal] = useState<number>(0);
  const [linkNotes, setLinkNotes] = useState<string>('');

  const [partInvoiceId, setPartInvoiceId] = useState<number>(501);
  const [partInvoiceFolio, setPartInvoiceFolio] = useState<string>('');
  const [partCode, setPartCode] = useState<string>('');
  const [partName, setPartName] = useState<string>('');
  const [partWoId, setPartWoId] = useState<number | undefined>(undefined);
  const [partQty, setPartQty] = useState<number>(4);
  const [partUnitCost, setPartUnitCost] = useState<number>(0);
  const [partIsInventory, setPartIsInventory] = useState<boolean>(true);
  const [partWarehouse, setPartWarehouse] = useState<string>('');

  const [batchFolio, setBatchFolio] = useState<string>('');
  const [batchDate, setBatchDate] = useState<string>(new Date().toISOString().substring(0, 10));
  const [batchBankId, setBatchBankId] = useState<number>(1);
  const [batchAccountNum, setBatchAccountNum] = useState<string>('');
  const [batchCurrency, setBatchCurrency] = useState<string>('MXN');
  const [batchApprover, setBatchApprover] = useState<string>('');
  const [batchRemarks, setBatchRemarks] = useState<string>('');

  const [itemBatchId, setItemBatchId] = useState<number>(1);
  const [itemInvId, setItemInvId] = useState<number>(501);
  const [itemInvFolio, setItemInvFolio] = useState<string>('');
  const [itemSupplierId, setItemSupplierId] = useState<number>(201);
  const [itemSupplierName, setItemSupplierName] = useState<string>('');
  const [itemSchedAmount, setItemSchedAmount] = useState<number>(0);
  const [itemRemBalance, setItemRemBalance] = useState<number>(0);
  const [itemCommissionPct, setItemCommissionPct] = useState<number>(0);
  const [itemPayMethod, setItemPayMethod] = useState<string>('SPEI');

  const [disbBatchId, setDisbBatchId] = useState<number>(1);
  const [disbFolio, setDisbFolio] = useState<string>('');
  const [disbVoucherId, setDisbVoucherId] = useState<number | undefined>(undefined);
  const [disbBankRef, setDisbBankRef] = useState<string>('');
  const [disbTotal, setDisbTotal] = useState<number>(0);
  const [disbExecutor, setDisbExecutor] = useState<string>('');
  const [disbSlip, setDisbSlip] = useState<string>('');
  const [disbNotes, setDisbNotes] = useState<string>('');

  const [reqFolio, setReqFolio] = useState<string>('');
  const [reqDept, setReqDept] = useState<string>('MTTO');
  const [reqBy, setReqBy] = useState<string>('');
  const [reqDate, setReqDate] = useState<string>(new Date().toISOString().substring(0, 10));
  const [reqCost, setReqCost] = useState<number>(0);
  const [reqJust, setReqJust] = useState<string>('');

  const [rcpFolio, setRcpFolio] = useState<string>('');
  const [rcpPoId, setRcpPoId] = useState<number>(0);
  const [rcpPoFolio, setRcpPoFolio] = useState<string>('');
  const [rcpWhId, setRcpWhId] = useState<number>(1);
  const [rcpWhName, setRcpWhName] = useState<string>('');
  const [rcpReceiver, setRcpReceiver] = useState<string>('');
  const [rcpHasDiscrepancy, setRcpHasDiscrepancy] = useState<boolean>(false);
  const [rcpDiscrepancyNotes, setRcpDiscrepancyNotes] = useState<string>('');

  return {
    isAuthModalOpen, setIsAuthModalOpen,
    isDecideModalOpen, setIsDecideModalOpen,
    selectedAuth, setSelectedAuth,
    decideIsApproved, setDecideIsApproved,
    decideReason, setDecideReason,
    decideAuthorizer, setDecideAuthorizer,
    isLineItemModalOpen, setIsLineItemModalOpen,
    isInvoiceLinkModalOpen, setIsInvoiceLinkModalOpen,
    isInvoicePartModalOpen, setIsInvoicePartModalOpen,
    isBatchModalOpen, setIsBatchModalOpen,
    isBatchItemModalOpen, setIsBatchItemModalOpen,
    isDisbursementModalOpen, setIsDisbursementModalOpen,
    isRequisitionModalOpen, setIsRequisitionModalOpen,
    isReceiptModalOpen, setIsReceiptModalOpen,
    authPoId, setAuthPoId,
    authPoFolio, setAuthPoFolio,
    authSupplierId, setAuthSupplierId,
    authSupplierName, setAuthSupplierName,
    authTotalAmount, setAuthTotalAmount,
    authBaseCode, setAuthBaseCode,
    itemPoId, setItemPoId,
    itemPoFolio, setItemPoFolio,
    itemNumber, setItemNumber,
    itemCode, setItemCode,
    itemDesc, setItemDesc,
    itemQty, setItemQty,
    itemPrice, setItemPrice,
    itemVatRate, setItemVatRate,
    itemUom, setItemUom,
    itemCategory, setItemCategory,
    linkInvoiceId, setLinkInvoiceId,
    linkInvoiceFolio, setLinkInvoiceFolio,
    linkFiscalUuid, setLinkFiscalUuid,
    linkPoId, setLinkPoId,
    linkPoFolio, setLinkPoFolio,
    linkAmount, setLinkAmount,
    linkInvoiceTotal, setLinkInvoiceTotal,
    linkNotes, setLinkNotes,
    partInvoiceId, setPartInvoiceId,
    partInvoiceFolio, setPartInvoiceFolio,
    partCode, setPartCode,
    partName, setPartName,
    partWoId, setPartWoId,
    partQty, setPartQty,
    partUnitCost, setPartUnitCost,
    partIsInventory, setPartIsInventory,
    partWarehouse, setPartWarehouse,
    batchFolio, setBatchFolio,
    batchDate, setBatchDate,
    batchBankId, setBatchBankId,
    batchAccountNum, setBatchAccountNum,
    batchCurrency, setBatchCurrency,
    batchApprover, setBatchApprover,
    batchRemarks, setBatchRemarks,
    itemBatchId, setItemBatchId,
    itemInvId, setItemInvId,
    itemInvFolio, setItemInvFolio,
    itemSupplierId, setItemSupplierId,
    itemSupplierName, setItemSupplierName,
    itemSchedAmount, setItemSchedAmount,
    itemRemBalance, setItemRemBalance,
    itemCommissionPct, setItemCommissionPct,
    itemPayMethod, setItemPayMethod,
    disbBatchId, setDisbBatchId,
    disbFolio, setDisbFolio,
    disbVoucherId, setDisbVoucherId,
    disbBankRef, setDisbBankRef,
    disbTotal, setDisbTotal,
    disbExecutor, setDisbExecutor,
    disbSlip, setDisbSlip,
    disbNotes, setDisbNotes,
    reqFolio, setReqFolio,
    reqDept, setReqDept,
    reqBy, setReqBy,
    reqDate, setReqDate,
    reqCost, setReqCost,
    reqJust, setReqJust,
    rcpFolio, setRcpFolio,
    rcpPoId, setRcpPoId,
    rcpPoFolio, setRcpPoFolio,
    rcpWhId, setRcpWhId,
    rcpWhName, setRcpWhName,
    rcpReceiver, setRcpReceiver,
    rcpHasDiscrepancy, setRcpHasDiscrepancy,
    rcpDiscrepancyNotes, setRcpDiscrepancyNotes,
  };
}
