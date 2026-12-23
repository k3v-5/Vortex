import { useState, useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import {
  BankAccountSummary,
  FinancialFactoringContractDto,
  ClientBankDepositDto,
  FactoringAuditLogDto,
  FactoringSummaryMetricsDto,
  CreateFactoringContractRequest,
  CreateClientBankDepositRequest,
  ApplyPaymentToInvoicesRequest,
  AttachDepositDocumentRequest,
} from '../../types/modular-engine';
import {
  NewContractFormState,
  NewDepositFormState,
} from './types';

interface OperationsProps {
  companyId: number;
  username?: string;
  statusFilter?: string;
  searchTerm?: string;
}

export const useFinancialFactoringOperations = ({
  companyId,
  username,
  statusFilter,
  searchTerm,
}: OperationsProps) => {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [metrics, setMetrics] = useState<FactoringSummaryMetricsDto | null>(null);
  const [contracts, setContracts] = useState<FinancialFactoringContractDto[]>([]);
  const [deposits, setDeposits] = useState<ClientBankDepositDto[]>([]);
  const [auditLogs, setAuditLogs] = useState<FactoringAuditLogDto[]>([]);
  const [bankAccounts, setBankAccounts] = useState<BankAccountSummary[]>([]);

  const loadAllData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [metricsRes, contractsRes, depositsRes, auditRes, bankAccountsRes] = await Promise.all([
        api.financialFactoring.getMetrics(companyId),
        api.financialFactoring.getContracts(companyId, statusFilter || undefined, searchTerm || undefined),
        api.financialFactoring.getDeposits(companyId, undefined, undefined, searchTerm || undefined),
        api.financialFactoring.getAuditLogs(companyId),
        api.getBankAccounts(companyId),
      ]);
      setMetrics(metricsRes);
      setContracts(contractsRes);
      setDeposits(depositsRes);
      setAuditLogs(auditRes);
      setBankAccounts(bankAccountsRes);
    } catch (err: any) {
      setError(err?.message || 'Error de comunicación con el servicio de factoraje y conciliación.');
    } finally {
      setLoading(false);
    }
  }, [companyId, statusFilter, searchTerm]);

  useEffect(() => {
    loadAllData();
  }, [loadAllData]);

  const handleCreateContract = async (newContract: NewContractFormState, onSuccess: () => void) => {
    setLoading(true);
    setError(null);
    try {
      const payload: CreateFactoringContractRequest = {
        factoringInstitutionId: newContract.institutionId,
        factoringInstitutionName: newContract.institutionName,
        factoringInstitutionRfc: newContract.institutionRfc,
        factoringType: newContract.factoringType,
        contractNumber: newContract.contractNumber,
        discountRatePercentage: Number(newContract.discountRate),
        retentionReservePercentage: Number(newContract.retentionReserve),
        bankCommissionPercentage: Number(newContract.bankCommission),
        ownBankAccountId: Number(newContract.ownAccountId),
        ownBankAccountNumber: newContract.ownAccount,
        factoringBankAccountId: Number(newContract.factoringAccountId),
        factoringBankAccountNumber: newContract.factoringAccount,
        invoices: [
          {
            invoiceId: Number(newContract.invoiceId),
            invoiceSeries: newContract.invoiceSeries,
            invoiceFolio: newContract.invoiceFolio,
            invoiceUuid: newContract.invoiceUuid,
            customerId: Number(newContract.customerId),
            customerName: newContract.customerName,
            customerRfc: newContract.customerRfc,
            invoiceTotal: Number(newContract.invoiceTotal),
          },
        ],
      };

      await api.financialFactoring.createContract(payload, companyId, username);
      setSuccessMessage('Contrato de factoraje financiero creado exitosamente con sello digital Control.');
      onSuccess();
      await loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar contrato de factoraje.');
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorizeContract = async (contract: FinancialFactoringContractDto, onSuccess: () => void) => {
    setLoading(true);
    setError(null);
    try {
      await api.financialFactoring.authorizeContract(
        { contractId: contract.id, notes: 'Autorización formal comite de crédito y riesgos.' },
        companyId,
        username
      );
      setSuccessMessage(`Contrato ${contract.folio} autorizado formalmente.`);
      onSuccess();
      await loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al autorizar contrato.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateDeposit = async (newDeposit: NewDepositFormState, onSuccess: () => void) => {
    setLoading(true);
    setError(null);
    try {
      const payload: CreateClientBankDepositRequest = {
        bankMovementReference: newDeposit.reference,
        depositDate: newDeposit.depositDate,
        bankAccountId: newDeposit.bankAccountId,
        bankName: newDeposit.bankName,
        bankAccountNumber: newDeposit.accountNumber,
        customerId: newDeposit.customerId,
        customerName: newDeposit.customerName,
        customerRfc: newDeposit.customerRfc,
        totalDepositAmount: Number(newDeposit.totalAmount),
        depositType: newDeposit.depositType,
        currency: newDeposit.currency,
        exchangeRate: 1.0,
        notes: newDeposit.notes,
      };

      await api.financialFactoring.createDeposit(payload, companyId, username);
      setSuccessMessage('Depósito bancario recaudado registrado satisfactoriamente.');
      onSuccess();
      await loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar depósito bancario.');
    } finally {
      setLoading(false);
    }
  };

  const handleApplyPayment = async (
    payload: ApplyPaymentToInvoicesRequest,
    onSuccess: () => void
  ) => {
    setLoading(true);
    setError(null);
    try {
      await api.financialFactoring.applyPayment(payload, companyId, username);
      setSuccessMessage('Aplicación contable de pago procesada y saldo insoluto recalculado en línea.');
      onSuccess();
      await loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al aplicar pago a la factura.');
    } finally {
      setLoading(false);
    }
  };

  const handleAttachDocument = async (
    payload: AttachDepositDocumentRequest,
    depositFolio: string,
    onSuccess: () => void
  ) => {
    setLoading(true);
    setError(null);
    try {
      await api.financialFactoring.attachDocument(payload, companyId, username);
      setSuccessMessage(`Documento adjuntado exitosamente al depósito ${depositFolio}.`);
      onSuccess();
      await loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al adjuntar documento digitalizado.');
    } finally {
      setLoading(false);
    }
  };

  return {
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    metrics,
    contracts,
    deposits,
    auditLogs,
    bankAccounts,
    loadAllData,
    handleCreateContract,
    handleAuthorizeContract,
    handleCreateDeposit,
    handleApplyPayment,
    handleAttachDocument,
  };
};
