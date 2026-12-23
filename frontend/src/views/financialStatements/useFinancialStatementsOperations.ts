import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  FinancialStatementConfigurationDto,
  FinancialStatementReportResultDto,
  TrialBalanceReportResultDto,
  AccountingPeriodControlDto,
  CompanyAccountingParameterDto,
  AccountingAuxiliaryLedgerResultDto,
  FinancialStatementKpisDto,
  NewConfigState,
  ClosePeriodState,
  TransferDataState,
} from './types';

export const useFinancialStatementsOperations = (companyId: number) => {
  const [loading, setLoading] = useState<boolean>(true);
  const [feedback, setFeedback] = useState<{ type: 'ok' | 'err'; text: string } | null>(null);

  const [kpis, setKpis] = useState<FinancialStatementKpisDto | null>(null);
  const [configurations, setConfigurations] = useState<FinancialStatementConfigurationDto[]>([]);
  const [incomeReport, setIncomeReport] = useState<FinancialStatementReportResultDto | null>(null);
  const [balanceReport, setBalanceReport] = useState<FinancialStatementReportResultDto | null>(null);
  const [trialBalance, setTrialBalance] = useState<TrialBalanceReportResultDto | null>(null);
  const [periods, setPeriods] = useState<AccountingPeriodControlDto[]>([]);
  const [parameters, setParameters] = useState<CompanyAccountingParameterDto[]>([]);
  const [auxiliaryLedger, setAuxiliaryLedger] = useState<AccountingAuxiliaryLedgerResultDto | null>(null);

  const [isNewConfigModalOpen, setIsNewConfigModalOpen] = useState<boolean>(false);
  const [isClosePeriodModalOpen, setIsClosePeriodModalOpen] = useState<boolean>(false);
  const [isTransferModalOpen, setIsTransferModalOpen] = useState<boolean>(false);
  const [isParamModalOpen, setIsParamModalOpen] = useState<boolean>(false);

  const [newConfig, setNewConfig] = useState<NewConfigState>({
    name: '',
    statementType: 'EstadoResultados',
    accountantName: '',
    professionalLicense: '',
    authorizerName: '',
    authorizerPosition: '',
    reportLegend: 'Expresado en pesos mexicanos conforme a NIF B-3.',
    compareAgainstBudget: true,
  });

  const [closePeriodData, setClosePeriodData] = useState<ClosePeriodState>({
    fiscalYear: new Date().getFullYear(),
    fiscalMonth: new Date().getMonth() + 1,
    authorizationTokenHmac: '',
  });

  const [transferData, setTransferData] = useState<TransferDataState>({
    sourceMovementId: 0,
    sourceAccountCode: '',
    targetAccountCode: '',
    amountMxn: '',
    reclassificationReason: '',
    authorizationTokenHmac: '',
  });

  const [selectedParam, setSelectedParam] = useState<CompanyAccountingParameterDto | null>(null);
  const [paramValue, setParamValue] = useState<string>('');

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [kpiRes, confRes, perRes, parRes] = await Promise.all([
        api.financialStatements.getKpis({ companyId, year: 2026, month: 10 }),
        api.financialStatements.getConfigurations({ companyId }),
        api.financialStatements.getPeriods({ companyId, fiscalYear: 2026 }),
        api.financialStatements.getParameters({ companyId }),
      ]);

      setKpis(kpiRes);
      setConfigurations(confRes);
      setPeriods(perRes);
      setParameters(parRes);

      const incomeConf = confRes.find((c) => c.statementType === 'EstadoResultados');
      if (incomeConf) {
        const rep = await api.financialStatements.generateIncomeStatementReport(
          {
            configurationId: incomeConf.id,
            fiscalYear: 2026,
            fiscalMonth: 10,
            includeComparisonWithBudget: true,
            approvalTokenHmac: closePeriodData.authorizationTokenHmac || undefined,
          },
          companyId
        );
        setIncomeReport(rep);
      }

      const balanceConf = confRes.find((c) => c.statementType === 'BalanceGeneral');
      if (balanceConf) {
        const bRep = await api.financialStatements.generateBalanceSheetReport(
          {
            configurationId: balanceConf.id,
            fiscalYear: 2026,
            fiscalMonth: 10,
            includeComparisonWithBudget: false,
            approvalTokenHmac: closePeriodData.authorizationTokenHmac || undefined,
          },
          companyId
        );
        setBalanceReport(bRep);
      }

      const tb = await api.financialStatements.generateTrialBalanceReport(
        {
          fiscalYear: 2026,
          fiscalMonth: 10,
          onlyAccountsWithMovements: false,
        },
        companyId
      );
      setTrialBalance(tb);

      const aux = await api.financialStatements.getAuxiliaryLedger(
        {
          startAccountCode: '4101-001',
          endAccountCode: '6101-999',
          startDateUtc: new Date(2026, 9, 1).toISOString(),
          endDateUtc: new Date(2026, 9, 31).toISOString(),
          onlyFiscal: true,
        },
        companyId
      );
      setAuxiliaryLedger(aux);
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al cargar estados financieros' });
    } finally {
      setLoading(false);
    }
  }, [companyId, closePeriodData.authorizationTokenHmac]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleCreateConfig = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.financialStatements.createConfiguration(newConfig, companyId);
      setFeedback({ type: 'ok', text: `Configuración "${newConfig.name}" guardada con éxito.` });
      setIsNewConfigModalOpen(false);
      loadData();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al guardar configuración' });
    }
  };

  const handleClosePeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.financialStatements.closePeriod(
        {
          fiscalYear: closePeriodData.fiscalYear,
          fiscalMonth: closePeriodData.fiscalMonth,
          authorizationTokenHmac: closePeriodData.authorizationTokenHmac || undefined,
        },
        companyId
      );
      setFeedback({
        type: 'ok',
        text: `Periodo ${closePeriodData.fiscalMonth}/${closePeriodData.fiscalYear} cerrado con firma digital auditada.`,
      });
      setIsClosePeriodModalOpen(false);
      loadData();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al cerrar periodo contable' });
    }
  };

  const handleTransferMovement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.financialStatements.transferMovement(
        {
          sourceMovementId: transferData.sourceMovementId,
          sourceAccountCode: transferData.sourceAccountCode,
          targetAccountCode: transferData.targetAccountCode,
          amountMxn: parseFloat(transferData.amountMxn),
          reclassificationReason: transferData.reclassificationReason,
          authorizationTokenHmac: transferData.authorizationTokenHmac || undefined,
        },
        companyId
      );
      setFeedback({
        type: 'ok',
        text: `Movimiento contable reclasificado exitosamente a la cuenta ${transferData.targetAccountCode}.`,
      });
      setIsTransferModalOpen(false);
      loadData();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al reclasificar movimiento' });
    }
  };

  const handleUpdateParam = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedParam) return;
    try {
      await api.financialStatements.updateParameter(selectedParam.id, {
        parameterValue: paramValue,
        accountId: selectedParam.accountId,
        accountCode: selectedParam.accountCode,
        accountName: selectedParam.accountName,
        status: selectedParam.status,
      });
      setFeedback({ type: 'ok', text: `Parámetro "${selectedParam.parameterKey}" actualizado a "${paramValue}".` });
      setIsParamModalOpen(false);
      loadData();
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al actualizar parámetro' });
    }
  };

  return {
    loading,
    feedback,
    setFeedback,
    kpis,
    configurations,
    incomeReport,
    balanceReport,
    trialBalance,
    periods,
    parameters,
    auxiliaryLedger,
    isNewConfigModalOpen,
    setIsNewConfigModalOpen,
    isClosePeriodModalOpen,
    setIsClosePeriodModalOpen,
    isTransferModalOpen,
    setIsTransferModalOpen,
    isParamModalOpen,
    setIsParamModalOpen,
    newConfig,
    setNewConfig,
    closePeriodData,
    setClosePeriodData,
    transferData,
    setTransferData,
    selectedParam,
    setSelectedParam,
    paramValue,
    setParamValue,
    loadData,
    handleCreateConfig,
    handleClosePeriod,
    handleTransferMovement,
    handleUpdateParam,
  };
};
