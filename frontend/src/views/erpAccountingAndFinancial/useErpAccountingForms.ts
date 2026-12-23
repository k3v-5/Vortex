import { useState } from 'react';

export function useErpAccountingForms() {
  const [conceptCode, setConceptCode] = useState<string>('');
  const [conceptName, setConceptName] = useState<string>('');
  const [sapAccountCode, setSapAccountCode] = useState<string>('');
  const [accountType, setAccountType] = useState<string>('ACTIVO');
  const [costCenterSapCode, setCostCenterSapCode] = useState<string>('');
  const [taxIndicatorSap, setTaxIndicatorSap] = useState<string>('IVA_16');
  const [conceptDescription, setConceptDescription] = useState<string>('');

  const [periodYear, setPeriodYear] = useState<number>(2026);
  const [periodMonth, setPeriodMonth] = useState<number>(11);
  const [periodName, setPeriodName] = useState<string>('');
  const [periodStartDate, setPeriodStartDate] = useState<string>('');
  const [periodEndDate, setPeriodEndDate] = useState<string>('');
  const [periodAllowAdjustments, setPeriodAllowAdjustments] = useState<boolean>(true);
  const [closePeriodUser, setClosePeriodUser] = useState<string>('');

  const [voucherFolio, setVoucherFolio] = useState<string>('');
  const [voucherType, setVoucherType] = useState<string>('DIARIO');
  const [voucherPeriodId, setVoucherPeriodId] = useState<number>(1);
  const [voucherDate, setVoucherDate] = useState<string>('');
  const [voucherConcept, setVoucherConcept] = useState<string>('');
  const [voucherDebit, setVoucherDebit] = useState<number>(0);
  const [voucherCredit, setVoucherCredit] = useState<number>(0);
  const [voucherCreator, setVoucherCreator] = useState<string>('');
  const [postVoucherApprover, setPostVoucherApprover] = useState<string>('');

  const [budgetYear, setBudgetYear] = useState<number>(2026);
  const budgetIdAccount = 101;
  const [budgetAccountCode, setBudgetAccountCode] = useState<string>('');
  const [budgetCostCenter, setBudgetCostCenter] = useState<string>('');
  const [budgetAllocated, setBudgetAllocated] = useState<number>(0);
  const [budgetNotes, setBudgetNotes] = useState<string>('');

  const [transferFolio, setTransferFolio] = useState<string>('');
  const srcBankId = 1;
  const [srcAccNumber, setSrcAccNumber] = useState<string>('');
  const dstBankId = 2;
  const [dstAccNumber, setDstAccNumber] = useState<string>('');
  const [transferAmount, setTransferAmount] = useState<number>(0);
  const [transferRef, setTransferRef] = useState<string>('');
  const [transferAuthUser, setTransferAuthUser] = useState<string>('');
  const [transferRemarks, setTransferRemarks] = useState<string>('');

  const [cutoffFolio, setCutoffFolio] = useState<string>('');
  const [cutoffType, setCutoffType] = useState<string>('SEMANAL');
  const cutoffYear = 2026;
  const [cutoffOrdersCount, setCutoffOrdersCount] = useState<number>(0);
  const [cutoffBilled, setCutoffBilled] = useState<number>(0);
  const [cutoffCollected, setCutoffCollected] = useState<number>(0);
  const [cutoffApprover, setCutoffApprover] = useState<string>('');

  const agingClientId = 102;
  const [agingClientName, setAgingClientName] = useState<string>('');
  const agingInvoiceId = 9901;
  const [agingInvoiceFolio, setAgingInvoiceFolio] = useState<string>('');
  const [agingUuid, setAgingUuid] = useState<string>('');
  const [agingInvoiceDate, setAgingInvoiceDate] = useState<string>('');
  const [agingDueDate, setAgingDueDate] = useState<string>('');
  const [agingTotalAmount, setAgingTotalAmount] = useState<number>(0);
  const [agingCurrentBalance, setAgingCurrentBalance] = useState<number>(0);

  const [cardNumberMasked, setCardNumberMasked] = useState<string>('');
  const [cardVendor, setCardVendor] = useState<string>("Lowe's México");
  const [cardType, setCardType] = useState<string>('COMPRAS_MANTENIMIENTO');
  const [cardCreditLimit, setCardCreditLimit] = useState<number>(0);
  const [cardExpirationDate, setCardExpirationDate] = useState<string>('');

  const [assignEmployeeId, setAssignEmployeeId] = useState<number>(75);
  const [assignEmployeeName, setAssignEmployeeName] = useState<string>('');
  const [assignBy, setAssignBy] = useState<string>('');
  const [assignDailyLimit, setAssignDailyLimit] = useState<number>(0);
  const [assignNotes, setAssignNotes] = useState<string>('');

  return {
    conceptCode, setConceptCode,
    conceptName, setConceptName,
    sapAccountCode, setSapAccountCode,
    accountType, setAccountType,
    costCenterSapCode, setCostCenterSapCode,
    taxIndicatorSap, setTaxIndicatorSap,
    conceptDescription, setConceptDescription,

    periodYear, setPeriodYear,
    periodMonth, setPeriodMonth,
    periodName, setPeriodName,
    periodStartDate, setPeriodStartDate,
    periodEndDate, setPeriodEndDate,
    periodAllowAdjustments, setPeriodAllowAdjustments,
    closePeriodUser, setClosePeriodUser,

    voucherFolio, setVoucherFolio,
    voucherType, setVoucherType,
    voucherPeriodId, setVoucherPeriodId,
    voucherDate, setVoucherDate,
    voucherConcept, setVoucherConcept,
    voucherDebit, setVoucherDebit,
    voucherCredit, setVoucherCredit,
    voucherCreator, setVoucherCreator,
    postVoucherApprover, setPostVoucherApprover,

    budgetYear, setBudgetYear,
    budgetIdAccount,
    budgetAccountCode, setBudgetAccountCode,
    budgetCostCenter, setBudgetCostCenter,
    budgetAllocated, setBudgetAllocated,
    budgetNotes, setBudgetNotes,

    transferFolio, setTransferFolio,
    srcBankId,
    srcAccNumber, setSrcAccNumber,
    dstBankId,
    dstAccNumber, setDstAccNumber,
    transferAmount, setTransferAmount,
    transferRef, setTransferRef,
    transferAuthUser, setTransferAuthUser,
    transferRemarks, setTransferRemarks,

    cutoffFolio, setCutoffFolio,
    cutoffType, setCutoffType,
    cutoffYear,
    cutoffOrdersCount, setCutoffOrdersCount,
    cutoffBilled, setCutoffBilled,
    cutoffCollected, setCutoffCollected,
    cutoffApprover, setCutoffApprover,

    agingClientId,
    agingClientName, setAgingClientName,
    agingInvoiceId,
    agingInvoiceFolio, setAgingInvoiceFolio,
    agingUuid, setAgingUuid,
    agingInvoiceDate, setAgingInvoiceDate,
    agingDueDate, setAgingDueDate,
    agingTotalAmount, setAgingTotalAmount,
    agingCurrentBalance, setAgingCurrentBalance,

    cardNumberMasked, setCardNumberMasked,
    cardVendor, setCardVendor,
    cardType, setCardType,
    cardCreditLimit, setCardCreditLimit,
    cardExpirationDate, setCardExpirationDate,

    assignEmployeeId, setAssignEmployeeId,
    assignEmployeeName, setAssignEmployeeName,
    assignBy, setAssignBy,
    assignDailyLimit, setAssignDailyLimit,
    assignNotes, setAssignNotes,
  };
}
