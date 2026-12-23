import { useState, useEffect, useCallback, useMemo } from 'react';
import { api } from '../../api/client';
import type {
  ProfitSharingDashboardKpisDto,
  ProfitSharingReceiptDto,
  ProfitSharingMarbeteDto,
  PayrollProvisionDto,
  PayrollProvisionEntryDto,
  PayrollEmployerLiabilityDto,
} from '../../types/modular-engine';
import type { ProfitSharingForms } from './useProfitSharingForms';
import type { ProfitSharingTabId } from './types';

export const useProfitSharingOperations = (
  companyId: number,
  actorName: string,
  forms: ProfitSharingForms
) => {
  const [selectedFiscalYear, setSelectedFiscalYear] = useState<number>(2026);
  const [activeTab, setActiveTab] = useState<ProfitSharingTabId>('receipts');
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [kpis, setKpis] = useState<ProfitSharingDashboardKpisDto | null>(null);
  const [receipts, setReceipts] = useState<ProfitSharingReceiptDto[]>([]);
  const [marbetes, setMarbetes] = useState<ProfitSharingMarbeteDto[]>([]);
  const [provisions, setProvisions] = useState<PayrollProvisionDto[]>([]);
  const [provisionEntries, setProvisionEntries] = useState<PayrollProvisionEntryDto[]>([]);
  const [liabilities, setLiabilities] = useState<PayrollEmployerLiabilityDto[]>([]);

  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [isRefreshing, setIsRefreshing] = useState<boolean>(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    try {
      setIsRefreshing(true);
      setErrorMessage(null);
      setActionError(null);

      const [kpisRes, receiptsRes, marbetesRes, provRes, entriesRes, liabRes] = await Promise.all([
        api.profitSharing.getKpis(companyId, selectedFiscalYear),
        api.profitSharing.getReceipts(companyId, selectedFiscalYear),
        api.profitSharing.getMarbetes(companyId, selectedFiscalYear),
        api.profitSharing.getProvisions(companyId),
        api.profitSharing.getProvisionEntries(companyId, selectedFiscalYear),
        api.profitSharing.getEmployerLiabilities(companyId),
      ]);

      setKpis(kpisRes);
      setReceipts(receiptsRes);
      setMarbetes(marbetesRes);
      setProvisions(provRes);
      setProvisionEntries(entriesRes);
      setLiabilities(liabRes);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar datos del módulo de PTU';
      setErrorMessage(msg);
    } finally {
      setIsLoading(false);
      setIsRefreshing(false);
    }
  }, [companyId, selectedFiscalYear]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleRunSimulation = async () => {
    try {
      const res = await api.profitSharing.calculatePreview({
        companyId,
        fiscalYear: selectedFiscalYear,
        totalPtuPoolToDistribute: forms.simPoolTotal,
        totalDaysWorkedAllEmployees: forms.simTotalDays,
        totalSalariesEarnedAllEmployees: forms.simTotalSalaries,
        employeeId: forms.simEmployeeId,
        dailyWage: forms.simDailyWage,
        daysWorked: forms.simDaysWorked,
        salariesEarned: forms.simSalariesEarned,
        threeYearsAveragePtu: forms.simAvgPtu3Y,
        umaValue: forms.umaValue,
      });
      forms.setSimResult(res);
      setActionSuccess('Simulación de PTU calculada exitosamente.');
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al calcular simulación');
    }
  };

  const handleCreateReceipt = async () => {
    try {
      await api.profitSharing.createReceipt({
        companyId,
        fiscalYear: selectedFiscalYear,
        employeeId: forms.newEmpId,
        employeeNumber: forms.newEmpNumber,
        employeeFullName: forms.newEmpName,
        departmentName: forms.newEmpDept,
        jobPosition: forms.newEmpPos,
        hireDate: forms.newHireDate,
        dailyWage: forms.newDailyWage,
        daysWorkedInYear: forms.newDaysWorked,
        salariesEarnedInYear: forms.newSalariesEarned,
        threeYearsAveragePtu: forms.newAvg3Y,
        ptuByDaysFactor: 0.058,
        ptuBySalariesFactor: 0.075,
        umaValue: forms.umaValue,
      });
      setActionSuccess('Recibo de PTU generado exitosamente.');
      forms.setIsNewReceiptModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al crear recibo');
    }
  };

  const handleAuthorizeReceipt = async (receipt: ProfitSharingReceiptDto) => {
    const actFolio = prompt('Ingrese el folio del Acta de Comisión Mixta de PTU (opcional si aplica):');

    try {
      await api.profitSharing.authorizeReceipt(receipt.id, {
        receiptId: receipt.id,
        authorizedBy: actorName,
        notes: '',
        mixedCommissionActFolio: actFolio || undefined,
      });
      setActionSuccess('Recibo de PTU autorizado exitosamente.');
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al autorizar recibo');
    }
  };

  const handleStampReceipt = async (receiptId: number) => {
    try {
      await api.profitSharing.stampReceipt(receiptId);
      setActionSuccess('Recibo de PTU timbrado SAT exitosamente.');
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al timbrar recibo');
    }
  };

  const handleCancelReceipt = async (receiptId: number) => {
    const reason = prompt('Ingrese motivo de cancelación del recibo:');
    if (!reason) return;
    try {
      await api.profitSharing.cancelReceipt(receiptId, actorName, reason);
      setActionSuccess('Recibo de PTU cancelado exitosamente.');
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al cancelar recibo');
    }
  };

  const handleAddAdjustmentConcept = async () => {
    if (!forms.selectedReceipt) return;
    try {
      await api.profitSharing.editConcept(forms.selectedReceipt.id, {
        receiptId: forms.selectedReceipt.id,
        conceptCode: forms.adjConceptCode,
        conceptDescription: forms.adjConceptDesc,
        itemType: forms.adjType,
        amount: forms.adjAmount,
        adjustmentReason: forms.adjReason,
      });
      const updated = await api.profitSharing.getReceiptById(forms.selectedReceipt.id);
      forms.setSelectedReceipt(updated);
      forms.resetAdjustmentForm();
      setActionSuccess('Concepto de ajuste registrado exitosamente.');
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al ajustar concepto');
    }
  };

  const handleRegisterMarbete = async () => {
    try {
      await api.profitSharing.registerMarbete({
        companyId,
        fiscalYear: selectedFiscalYear,
        employeeId: forms.marbeteEmpId,
        employeeNumber: forms.marbeteEmpNum,
        employeeFullName: forms.marbeteEmpName,
        amountPaid: forms.marbeteAmount,
        paymentMethod: forms.marbeteMethod,
        physicalReceiptBatchCode: forms.marbeteBatch,
        boxArchiveLocation: forms.marbeteBox,
        signedByWitness: forms.marbeteWitness,
        notes: forms.marbeteNotes,
      });
      setActionSuccess('Marbete de pago registrado exitosamente.');
      forms.setIsMarbeteModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al registrar marbete');
    }
  };

  const handleDisperseLayout = async () => {
    try {
      const res = await api.profitSharing.disperseTreasuryLayout({
        companyId,
        fiscalYear: selectedFiscalYear,
        bankCode: forms.disperseBank,
        dispersedBy: 'TESORERIA_CORPORATIVA',
      });
      forms.setDisperseResultToken(res.hmacToken);
      setActionSuccess('Layout de dispersión generado exitosamente.');
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al dispersar layout');
    }
  };

  const handlePostMonthlyProvision = async () => {
    try {
      await api.profitSharing.postProvisionBatch({
        companyId,
        fiscalYear: selectedFiscalYear,
        month: new Date().getMonth() + 1,
        postedBy: 'CONTABILIDAD_GENERAL',
      });
      setActionSuccess('Provisión mensual de PTU generada exitosamente.');
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al generar provisión mensual');
    }
  };

  const filteredReceipts = useMemo(() => {
    if (!searchTerm.trim()) return receipts;
    const term = searchTerm.toLowerCase();
    return receipts.filter(
      (r) =>
        r.employeeNumber.toLowerCase().includes(term) ||
        r.employeeFullName.toLowerCase().includes(term) ||
        r.folioNumber.toLowerCase().includes(term)
    );
  }, [receipts, searchTerm]);

  return {
    selectedFiscalYear,
    setSelectedFiscalYear,
    activeTab,
    setActiveTab,
    searchTerm,
    setSearchTerm,
    kpis,
    receipts,
    marbetes,
    provisions,
    provisionEntries,
    liabilities,
    isLoading,
    isRefreshing,
    errorMessage,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    loadData,
    filteredReceipts,
    handleRunSimulation,
    handleCreateReceipt,
    handleAuthorizeReceipt,
    handleStampReceipt,
    handleCancelReceipt,
    handleAddAdjustmentConcept,
    handleRegisterMarbete,
    handleDisperseLayout,
    handlePostMonthlyProvision,
  };
};

export type ProfitSharingOperations = ReturnType<typeof useProfitSharingOperations>;
