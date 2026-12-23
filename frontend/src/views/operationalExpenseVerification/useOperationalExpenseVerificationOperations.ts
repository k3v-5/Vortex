import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  OperationalExpenseVerificationSummaryDto,
  ExpenseToVerifyVoucherDto,
  VerifiedExpenseReceiptDto,
  CfdiAutoKeywordRuleDto,
  YardMovementExpenseTypeDto,
  EmployeeExpenseBalanceAgreementDto,
} from '../../types/modular-engine';
import type {
  NewVoucherFormState,
  NewReceiptFormState,
  NewKeywordFormState,
  NewAgreementFormState,
} from './types';

export function useOperationalExpenseVerificationOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isPlatformOwner ||
      user?.isSuperAdmin ||
      user?.roles?.some((r: string) => /admin|platformowner/i.test(r))
  );

  const [companyId, setCompanyId] = useState<number>(propCompanyId ?? getActiveCompanyId());

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId, companyId]);

  useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  const [activeTab, setActiveTab] = useState<string>('vouchers');
  const [loading, setLoading] = useState<boolean>(true);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [feedback, setFeedback] = useState<{ type: 'ok' | 'err'; text: string } | null>(null);
  const [modalError, setModalError] = useState<string | null>(null);
  const clearModalError = () => setModalError(null);

  const [summary, setSummary] = useState<OperationalExpenseVerificationSummaryDto | null>(null);
  const [vouchers, setVouchers] = useState<ExpenseToVerifyVoucherDto[]>([]);
  const [receipts, setReceipts] = useState<VerifiedExpenseReceiptDto[]>([]);
  const [keywords, setKeywords] = useState<CfdiAutoKeywordRuleDto[]>([]);
  const [yardTypes, setYardTypes] = useState<YardMovementExpenseTypeDto[]>([]);
  const [agreements, setAgreements] = useState<EmployeeExpenseBalanceAgreementDto[]>([]);

  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('brw-conciliacion-cfdi-gastos');
  const [activeLookupKey, setActiveLookupKey] = useState<string>('');

  const [isVoucherModalOpen, setIsVoucherModalOpenState] = useState<boolean>(false);
  const [isReceiptModalOpen, setIsReceiptModalOpenState] = useState<boolean>(false);
  const [isKeywordModalOpen, setIsKeywordModalOpenState] = useState<boolean>(false);
  const [isAgreementModalOpen, setIsAgreementModalOpenState] = useState<boolean>(false);

  const setIsVoucherModalOpen = (open: boolean) => { setModalError(null); setIsVoucherModalOpenState(open); };
  const setIsReceiptModalOpen = (open: boolean) => { setModalError(null); setIsReceiptModalOpenState(open); };
  const setIsKeywordModalOpen = (open: boolean) => { setModalError(null); setIsKeywordModalOpenState(open); };
  const setIsAgreementModalOpen = (open: boolean) => { setModalError(null); setIsAgreementModalOpenState(open); };

  const [newVoucher, setNewVoucher] = useState<NewVoucherFormState>({
    employeeId: '',
    employeeCode: '',
    employeeName: '',
    driverClassificationB1: 'CARRETERA_FULL',
    assignmentOrderFolio: '',
    unitEcoNumber: '',
    depositReferenceFolio: '',
    expenseCategory: 'GASTO_CARRETERA',
    currencyCodeB1: 'MXN',
    advancedAmount: '',
    efsInvoiceNumber: '',
    observations: '',
  });

  const [newReceipt, setNewReceipt] = useState<NewReceiptFormState>({
    voucherId: '',
    vendorRfc: '',
    vendorName: '',
    documentType: 'CFDI_FACTURA',
    documentFolio: '',
    cfdiUuid: '',
    conceptDescription: '',
    subtotalAmount: '',
    vatRatePercent: '16',
    authorizationTokenHmac: '',
  });

  const [newKeyword, setNewKeyword] = useState<NewKeywordFormState>({
    ruleCode: '',
    keywordPattern: '',
    expenseTypeClassification: 'REPARACION_EMERGENCIA_LLANTAS',
    ledgerAccountCode: '',
    ledgerAccountName: '',
    maxAutoApproveAmountMxn: '',
  });

  const [newAgreement, setNewAgreement] = useState<NewAgreementFormState>({
    voucherId: '',
    deductionFrequency: 'SEMANAL',
    totalInstallmentsCount: '4',
    authorizedByUser: user?.email || user?.username || '',
    authorizationTokenHmac: '',
    comments: '',
  });

  const loadAllData = useCallback(async () => {
    setLoading(true);
    try {
      const [sumData, vchData, rcpData, kwData, yrdData, agrData] = await Promise.all([
        api.operationalExpenseVerification.getSummary(companyId),
        api.operationalExpenseVerification.getVouchers(companyId),
        api.operationalExpenseVerification.getReceipts(companyId),
        api.operationalExpenseVerification.getKeywords(companyId),
        api.operationalExpenseVerification.getYardTypes(companyId),
        api.operationalExpenseVerification.getAgreements(companyId),
      ]);
      setSummary(sumData);
      setVouchers(vchData);
      setReceipts(rcpData);
      setKeywords(kwData);
      setYardTypes(yrdData);
      setAgreements(agrData);
      if (vchData.length > 0 && !newReceipt.voucherId) {
        setNewReceipt((prev) => ({ ...prev, voucherId: vchData[0].id }));
        setNewAgreement((prev) => ({ ...prev, voucherId: vchData[0].id }));
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al sincronizar datos de comprobaciones';
      setFeedback({ type: 'err', text: msg });
    } finally {
      setLoading(false);
    }
  }, [companyId, newReceipt.voucherId]);

  useEffect(() => {
    loadAllData();
  }, [loadAllData]);

  const handleCreateVoucher = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationalExpenseVerification.createVoucher({
        companyId,
        employeeId: newVoucher.employeeId,
        employeeCode: newVoucher.employeeCode,
        employeeName: newVoucher.employeeName,
        driverClassificationB1: newVoucher.driverClassificationB1,
        assignmentOrderFolio: newVoucher.assignmentOrderFolio || undefined,
        unitEcoNumber: newVoucher.unitEcoNumber || undefined,
        depositReferenceFolio: newVoucher.depositReferenceFolio,
        expenseCategory: newVoucher.expenseCategory,
        isHighwayExpenseB1: newVoucher.expenseCategory === 'GASTO_CARRETERA',
        isYardExpense: newVoucher.expenseCategory === 'GASTO_PATIO',
        isTransferB1: newVoucher.driverClassificationB1.includes('B1'),
        currencyCodeB1: newVoucher.currencyCodeB1,
        paymentMethodB1: 'SPEI_OPERADOR',
        advancedAmount: Number(newVoucher.advancedAmount) || 0,
        requiresFiscalCfdi: true,
        efsInvoiceNumber: newVoucher.efsInvoiceNumber || undefined,
        observations: newVoucher.observations,
      });
      setIsVoucherModalOpenState(false);
      setFeedback({ type: 'ok', text: 'Vale de gasto por comprobar emitido correctamente.' });
      await loadAllData();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al crear vale.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRegisterReceipt = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationalExpenseVerification.registerReceipt({
        companyId,
        expenseToVerifyVoucherId: newReceipt.voucherId || vouchers[0]?.id || '',
        vendorRfc: newReceipt.vendorRfc,
        vendorName: newReceipt.vendorName,
        documentType: newReceipt.documentType,
        documentFolio: newReceipt.documentFolio,
        cfdiUuid: newReceipt.cfdiUuid || undefined,
        conceptDescription: newReceipt.conceptDescription,
        subtotalAmount: Number(newReceipt.subtotalAmount) || 0,
        vatRatePercent: Number(newReceipt.vatRatePercent) || 16,
        retainedVatAmount: 0,
        iepsOrOtherTaxAmount: 0,
        isTaxExempt: false,
        isFiscalDeductible: true,
        currencyCodeB1: 'MXN',
        submittedFromMobileApp: true,
        authorizationTokenHmac: newReceipt.authorizationTokenHmac || undefined,
        observations: newReceipt.conceptDescription,
      });
      setIsReceiptModalOpenState(false);
      setFeedback({
        type: 'ok',
        text: 'Comprobante CFDI registrado y evaluado por el motor de palabras clave.',
      });
      await loadAllData();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al registrar comprobante.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleUpsertKeyword = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationalExpenseVerification.upsertKeyword({
        companyId,
        ruleCode: newKeyword.ruleCode,
        keywordPattern: newKeyword.keywordPattern,
        expenseTypeClassification: newKeyword.expenseTypeClassification,
        ledgerAccountCode: newKeyword.ledgerAccountCode,
        ledgerAccountName: newKeyword.ledgerAccountName,
        defaultVatRatePercent: 16,
        maxAutoApproveAmountMxn: Number(newKeyword.maxAutoApproveAmountMxn) || 0,
        requiresXmlUuidMatch: true,
        isActive: true,
        systemComments: 'Regla configurada desde consola Vortex Nordic Authority',
      });
      setIsKeywordModalOpenState(false);
      setFeedback({
        type: 'ok',
        text: `Regla de palabra clave ${newKeyword.ruleCode} actualizada.`,
      });
      await loadAllData();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al guardar palabra clave.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleConvertAgreement = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.operationalExpenseVerification.convertBalanceToAgreement({
        companyId,
        expenseToVerifyVoucherId: newAgreement.voucherId || vouchers[0]?.id || '',
        deductionFrequency: newAgreement.deductionFrequency,
        totalInstallmentsCount: Number(newAgreement.totalInstallmentsCount) || 0,
        applyVat: false,
        chargeToDriverFlag: true,
        authorizedByUser: newAgreement.authorizedByUser,
        authorizationTokenHmac: newAgreement.authorizationTokenHmac || undefined,
        comments: newAgreement.comments,
      });
      setIsAgreementModalOpenState(false);
      setFeedback({
        type: 'ok',
        text: 'Saldo no comprobado documentado en convenio de descuento por nómina.',
      });
      await loadAllData();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al generar convenio.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handlePayInstallment = async (agreementId: string) => {
    try {
      await api.operationalExpenseVerification.payAgreementInstallment(agreementId, companyId);
      setFeedback({ type: 'ok', text: 'Parcialidad descontada y aplicada al convenio.' });
      await loadAllData();
    } catch (err: unknown) {
      setFeedback({
        type: 'err',
        text: err instanceof Error ? err.message : 'Error al aplicar parcialidad.',
      });
    }
  };

  return {
    companyId,
    availableCompanies,
    isPlatformOwner,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    isSubmitting,
    feedback,
    setFeedback,
    modalError,
    clearModalError,
    summary,
    vouchers,
    receipts,
    keywords,
    yardTypes,
    agreements,
    activeBrowserKey,
    setActiveBrowserKey,
    activeLookupKey,
    setActiveLookupKey,
    isVoucherModalOpen,
    setIsVoucherModalOpen,
    isReceiptModalOpen,
    setIsReceiptModalOpen,
    isKeywordModalOpen,
    setIsKeywordModalOpen,
    isAgreementModalOpen,
    setIsAgreementModalOpen,
    newVoucher,
    setNewVoucher,
    newReceipt,
    setNewReceipt,
    newKeyword,
    setNewKeyword,
    newAgreement,
    setNewAgreement,
    loadAllData,
    handleCreateVoucher,
    handleRegisterReceipt,
    handleUpsertKeyword,
    handleConvertAgreement,
    handlePayInstallment,
  };
}
