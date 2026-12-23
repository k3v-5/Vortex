import React from 'react';
import { api } from '../../api/client';
import {
  CreateSapAccountConceptRequest,
  CreateAccountingPeriodRequest,
  CloseAccountingPeriodRequest,
  CreateInProcessVoucherRequest,
  PostAccountingVoucherRequest,
  CreateCorporateBudgetRequest,
  ExecuteInterAccountTransferRequest,
  CreateFinancialBillingCutoffRequest,
  RegisterLogisticsAgingBalanceRequest,
  CreateCorporateExpenseCardRequest,
  AssignExpenseCardRequest,
} from '../../types/modular-engine';
import { ErpAccountingModalsState } from './erpAccountingTypes';
import { useErpAccountingForms } from './useErpAccountingForms';

export function useErpAccountingOperations(
  companyId: number,
  modals: ErpAccountingModalsState,
  forms: ReturnType<typeof useErpAccountingForms>,
  loadData: () => Promise<void>,
  onError?: (msg: string) => void
) {
  const handleCreateSapConcept = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateSapAccountConceptRequest = {
        conceptCode: forms.conceptCode,
        conceptName: forms.conceptName,
        sapAccountCode: forms.sapAccountCode,
        accountType: forms.accountType,
        costCenterSapCode: forms.costCenterSapCode,
        taxIndicatorSap: forms.taxIndicatorSap,
        description: forms.conceptDescription,
      };
      await api.erpAccounting.createSapConcept(payload, companyId);
      modals.setIsSapModalOpen(false);
      await loadData();
    } catch (err: any) {
      const msg = `Error al registrar concepto SAP: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreatePeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateAccountingPeriodRequest = {
        fiscalYear: Number(forms.periodYear),
        periodMonth: Number(forms.periodMonth),
        periodName: forms.periodName,
        startDateUtc: new Date(forms.periodStartDate).toISOString(),
        endDateUtc: new Date(forms.periodEndDate).toISOString(),
        allowAdjustmentEntries: forms.periodAllowAdjustments,
      };
      await api.erpAccounting.createAccountingPeriod(payload, companyId);
      modals.setIsPeriodModalOpen(false);
      await loadData();
    } catch (err: any) {
      const msg = `Error al crear período contable: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleClosePeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!modals.selectedPeriod) return;
    try {
      const payload: CloseAccountingPeriodRequest = {
        periodId: modals.selectedPeriod.id,
        closedBy: forms.closePeriodUser,
      };
      await api.erpAccounting.closeAccountingPeriod(payload, companyId);
      modals.setIsClosePeriodModalOpen(false);
      modals.setSelectedPeriod(null);
      await loadData();
    } catch (err: any) {
      const msg = `Error al cerrar período contable: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateInProcessVoucherRequest = {
        voucherFolio: forms.voucherFolio,
        voucherType: forms.voucherType,
        periodId: Number(forms.voucherPeriodId),
        voucherDateUtc: new Date(forms.voucherDate).toISOString(),
        conceptDescription: forms.voucherConcept,
        totalDebitMxn: Number(forms.voucherDebit),
        totalCreditMxn: Number(forms.voucherCredit),
        createdBy: forms.voucherCreator,
      };
      await api.erpAccounting.createInProcessVoucher(payload, companyId);
      modals.setIsVoucherModalOpen(false);
      await loadData();
    } catch (err: any) {
      const msg = `Error al crear póliza contable: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handlePostVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!modals.selectedVoucher) return;
    try {
      const payload: PostAccountingVoucherRequest = {
        voucherId: modals.selectedVoucher.id,
        approvedBy: forms.postVoucherApprover,
      };
      await api.erpAccounting.postVoucher(payload, companyId);
      modals.setIsPostVoucherModalOpen(false);
      modals.setSelectedVoucher(null);
      await loadData();
    } catch (err: any) {
      const msg = `Error al contabilizar póliza: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateBudget = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateCorporateBudgetRequest = {
        fiscalYear: Number(forms.budgetYear),
        accountId: Number(forms.budgetIdAccount),
        accountCode: forms.budgetAccountCode,
        costCenterCode: forms.budgetCostCenter,
        allocatedBudgetMxn: Number(forms.budgetAllocated),
        notes: forms.budgetNotes,
      };
      await api.erpAccounting.createCorporateBudget(payload, companyId);
      modals.setIsBudgetModalOpen(false);
      await loadData();
    } catch (err: any) {
      const msg = `Error al registrar presupuesto corporativo: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleExecuteTransfer = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: ExecuteInterAccountTransferRequest = {
        transferFolio: forms.transferFolio,
        sourceBankAccountId: Number(forms.srcBankId),
        sourceAccountNumber: forms.srcAccNumber,
        destinationBankAccountId: Number(forms.dstBankId),
        destinationAccountNumber: forms.dstAccNumber,
        transferAmountMxn: Number(forms.transferAmount),
        currencyCode: 'MXN',
        bankingReference: forms.transferRef,
        authorizationUser: forms.transferAuthUser,
        remarks: forms.transferRemarks,
      };
      await api.erpAccounting.executeInterAccountTransfer(payload, companyId);
      modals.setIsTransferModalOpen(false);
      await loadData();
    } catch (err: any) {
      const msg = `Error al ejecutar transferencia: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateCutoff = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateFinancialBillingCutoffRequest = {
        cutoffFolio: forms.cutoffFolio,
        cutoffDateUtc: new Date().toISOString(),
        cutoffType: forms.cutoffType,
        periodYear: Number(forms.cutoffYear),
        totalOrdersCount: Number(forms.cutoffOrdersCount),
        totalBilledMxn: Number(forms.cutoffBilled),
        totalCollectedMxn: Number(forms.cutoffCollected),
        approvedBy: forms.cutoffApprover,
      };
      await api.erpAccounting.createFinancialCutoff(payload, companyId);
      modals.setIsCutoffModalOpen(false);
      await loadData();
    } catch (err: any) {
      const msg = `Error al registrar corte financiero: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleRegisterAging = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: RegisterLogisticsAgingBalanceRequest = {
        clientId: Number(forms.agingClientId),
        clientName: forms.agingClientName,
        invoiceId: Number(forms.agingInvoiceId),
        invoiceFolio: forms.agingInvoiceFolio,
        fiscalUuid: forms.agingUuid,
        invoiceDateUtc: new Date(forms.agingInvoiceDate).toISOString(),
        dueDateUtc: new Date(forms.agingDueDate).toISOString(),
        totalAmountMxn: Number(forms.agingTotalAmount),
        currentBalanceMxn: Number(forms.agingCurrentBalance),
      };
      await api.erpAccounting.registerLogisticsAgingBalance(payload, companyId);
      modals.setIsAgingModalOpen(false);
      await loadData();
    } catch (err: any) {
      const msg = `Error al registrar saldo en cartera: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateCard = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateCorporateExpenseCardRequest = {
        cardNumberMasked: forms.cardNumberMasked,
        bankOrVendorName: forms.cardVendor,
        cardType: forms.cardType,
        creditLimitMxn: Number(forms.cardCreditLimit),
        expirationDateUtc: new Date(forms.cardExpirationDate).toISOString(),
      };
      await api.erpAccounting.createExpenseCard(payload, companyId);
      modals.setIsCardModalOpen(false);
      await loadData();
    } catch (err: any) {
      const msg = `Error al registrar tarjeta corporativa: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleAssignCard = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!modals.selectedCard) return;
    try {
      const payload: AssignExpenseCardRequest = {
        cardId: modals.selectedCard.id,
        employeeId: Number(forms.assignEmployeeId),
        employeeName: forms.assignEmployeeName,
        assignedBy: forms.assignBy,
        dailySpendingLimitMxn: Number(forms.assignDailyLimit),
        notes: forms.assignNotes,
      };
      await api.erpAccounting.assignExpenseCard(payload, companyId);
      modals.setIsAssignCardModalOpen(false);
      modals.setSelectedCard(null);
      await loadData();
    } catch (err: any) {
      const msg = `Error al asignar tarjeta corporativa: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  return {
    handleCreateSapConcept,
    handleCreatePeriod,
    handleClosePeriod,
    handleCreateVoucher,
    handlePostVoucher,
    handleCreateBudget,
    handleExecuteTransfer,
    handleCreateCutoff,
    handleRegisterAging,
    handleCreateCard,
    handleAssignCard,
  };
}
