import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateAccountingAnnualBudgetDto,
  CreateOrUpdatePeriodBalanceDto,
  GenerateSatElectronicXmlDto,
  ExecutePolicyRegenerationBatchDto,
  CreateEmployerContributionMappingDto,
  SatElectronicAccountingXmlSubmissionDto
} from '../../types/modular-engine';

export function useAccountingBudgetOperations(
  selectedCompanyId: number,
  onSuccess: () => void,
  onError?: (msg: string) => void
) {
  const [showBudgetModal, setShowBudgetModal] = useState<boolean>(false);
  const [showPeriodModal, setShowPeriodModal] = useState<boolean>(false);
  const [showXmlModal, setShowXmlModal] = useState<boolean>(false);
  const [showBatchModal, setShowBatchModal] = useState<boolean>(false);
  const [showMappingModal, setShowMappingModal] = useState<boolean>(false);
  const [selectedXmlPreview, setSelectedXmlPreview] = useState<SatElectronicAccountingXmlSubmissionDto | null>(null);

  const [budgetForm, setBudgetForm] = useState<CreateAccountingAnnualBudgetDto>({
    companyId: selectedCompanyId,
    fiscalYear: 2026,
    accountId: 0,
    accountCode: '',
    accountName: '',
    costCenterCode: '',
    monthlyBaseBudget: 0,
    executedAmountYtd: 0,
    notes: ''
  });

  const [periodForm, setPeriodForm] = useState<CreateOrUpdatePeriodBalanceDto>({
    companyId: selectedCompanyId,
    fiscalYear: 2026,
    fiscalMonth: 10,
    accountId: 0,
    accountCode: '',
    accountName: '',
    satGroupCode: '',
    openingBalance: 0,
    totalDebits: 0,
    totalCredits: 0,
    periodLockStatus: 'ABIERTO',
    lockedModulesList: '',
    authorizedBySupervisor: ''
  });

  const [xmlForm, setXmlForm] = useState<GenerateSatElectronicXmlDto>({
    companyId: selectedCompanyId,
    rfc: '',
    fiscalYear: 2026,
    fiscalMonth: 9,
    documentType: '',
    sendType: 'N',
    requestType: 'NA',
    orderNumber: '',
    procedureNumber: '',
    totalAccountsOrPolicies: 0
  });

  const [batchForm, setBatchForm] = useState<ExecutePolicyRegenerationBatchDto>({
    companyId: selectedCompanyId,
    operationType: '',
    sourceModule: 'FACTURACION',
    fiscalYear: 2026,
    fiscalMonth: 10,
    totalPoliciesProcessed: 0,
    totalDebitsAmount: 0,
    totalCreditsAmount: 0,
    executionNotes: ''
  });

  const [mappingForm, setMappingForm] = useState<CreateEmployerContributionMappingDto>({
    companyId: selectedCompanyId,
    payrollConceptCode: '',
    contributionName: '',
    debitAccountCode: '',
    creditAccountCode: '',
    contributionRatePercentage: 0,
    notes: ''
  });

  const handleCreateBudget = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.accountingBudgetAndXmlLedger.createAnnualBudget({
        ...budgetForm,
        companyId: selectedCompanyId
      });
      setShowBudgetModal(false);
      onSuccess();
    } catch (err: any) {
      const msg = `Error al registrar presupuesto anual: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleUpsertPeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.accountingBudgetAndXmlLedger.upsertPeriodBalance({
        ...periodForm,
        companyId: selectedCompanyId
      });
      setShowPeriodModal(false);
      onSuccess();
    } catch (err: any) {
      const msg = `Error al actualizar saldo/periodo: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleGenerateXml = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.accountingBudgetAndXmlLedger.generateSatXmlSubmission({
        ...xmlForm,
        companyId: selectedCompanyId
      });
      setShowXmlModal(false);
      onSuccess();
    } catch (err: any) {
      const msg = `Error al emitir archivo XML 1.3 SAT: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleExecuteBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.accountingBudgetAndXmlLedger.executePolicyRegenerationBatch({
        ...batchForm,
        companyId: selectedCompanyId
      });
      setShowBatchModal(false);
      onSuccess();
    } catch (err: any) {
      const msg = `Error al procesar lote de pólizas: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  const handleCreateMapping = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.accountingBudgetAndXmlLedger.createContributionMapping({
        ...mappingForm,
        companyId: selectedCompanyId
      });
      setShowMappingModal(false);
      onSuccess();
    } catch (err: any) {
      const msg = `Error al guardar mapeo patronal: ${err?.message || 'Error'}`;
      onError?.(msg);
    }
  };

  return {
    showBudgetModal,
    setShowBudgetModal,
    showPeriodModal,
    setShowPeriodModal,
    showXmlModal,
    setShowXmlModal,
    showBatchModal,
    setShowBatchModal,
    showMappingModal,
    setShowMappingModal,
    selectedXmlPreview,
    setSelectedXmlPreview,
    budgetForm,
    setBudgetForm,
    periodForm,
    setPeriodForm,
    xmlForm,
    setXmlForm,
    batchForm,
    setBatchForm,
    mappingForm,
    setMappingForm,
    handleCreateBudget,
    handleUpsertPeriod,
    handleGenerateXml,
    handleExecuteBatch,
    handleCreateMapping,
  };
}
