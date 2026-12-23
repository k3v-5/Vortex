import React, { useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import { PartnerSettlementState } from './usePartnerSettlementState';

export interface UsePartnerSettlementOperationsParams {
  state: PartnerSettlementState;
  companyId: number;
  actorName: string;
}

export const usePartnerSettlementOperations = ({
  state,
  companyId,
  actorName,
}: UsePartnerSettlementOperationsParams) => {
  const {
    setLoading,
    setFeedback,
    setKpis,
    setPartnerSettlements,
    setAllySettlements,
    setYardSettlements,
    setTieDownSettlements,
    setAuditLogs,
    partnerStatusFilter,
    selectedSettlement,
    setSelectedSettlement,
    deauthReason,
    setShowDeauthorizeModal,
    setDeauthReason,
    expenseForm,
    setShowExpenseModal,
    partnerForm,
    setShowCreatePartnerModal,
    selectedSettlementIds,
    setSelectedSettlementIds,
    bankCode,
    setTreasuryResult,
    treasuryResult,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setFeedback(null);
    try {
      const [kpiRes, partnersRes, alliesRes, yardRes, tieDownRes, auditRes] = await Promise.all([
        api.partnerSettlement.getSummary(companyId),
        api.partnerSettlement.getSettlements(companyId, partnerStatusFilter || undefined),
        api.partnerSettlement.getAllies(companyId),
        api.partnerSettlement.getYardMovements(companyId),
        api.partnerSettlement.getTieDownCrew(companyId),
        api.partnerSettlement.getAuditLogs(companyId),
      ]);
      setKpis(kpiRes);
      setPartnerSettlements(partnersRes);
      setAllySettlements(alliesRes);
      setYardSettlements(yardRes);
      setTieDownSettlements(tieDownRes);
      setAuditLogs(auditRes);
    } catch (err: any) {
      setFeedback({ message: err.message || 'Error al cargar información de liquidaciones.', type: 'error' });
    } finally {
      setLoading(false);
    }
  }, [companyId, partnerStatusFilter, setLoading, setFeedback, setKpis, setPartnerSettlements, setAllySettlements, setYardSettlements, setTieDownSettlements, setAuditLogs]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleAuthorize = async (settlementId: number) => {
    try {
      await api.partnerSettlement.authorizeSettlement({
        settlementId,
        approve: true,
        performedBy: actorName,
      });
      setFeedback({ message: `Liquidación #${settlementId} autorizada formalmente con firma Control.`, type: 'success' });
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err.message || 'Error al autorizar liquidación.', type: 'error' });
    }
  };

  const handleDeauthorize = async () => {
    if (!selectedSettlement || !deauthReason.trim()) return;
    try {
      await api.partnerSettlement.deauthorizeSettlement({
        settlementId: selectedSettlement.id,
        performedBy: actorName,
        deauthorizationReason: deauthReason,
      });
      setFeedback({ message: `Liquidación #${selectedSettlement.id} desautorizada. Regresada a revisión.`, type: 'success' });
      setShowDeauthorizeModal(false);
      setDeauthReason('');
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err.message || 'Error al desautorizar liquidación.', type: 'error' });
    }
  };

  const handleExcludeTrip = async (tripItemId: number) => {
    const reason = prompt('Ingrese el motivo de exclusión de la bitácora / Carta Porte:');
    if (!reason) return;
    try {
      await api.partnerSettlement.excludeTrip({
        tripItemId,
        excludedBy: actorName,
        exclusionReason: reason,
      });
      setFeedback({ message: 'Viaje excluido exitosamente. Totales recalculados.', type: 'success' });
      if (selectedSettlement) {
        const updated = await api.partnerSettlement.getSettlementById(selectedSettlement.id);
        setSelectedSettlement(updated);
      }
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err.message || 'Error al excluir viaje.', type: 'error' });
    }
  };

  const handleAddExpense = async () => {
    if (!selectedSettlement || expenseForm.amount <= 0) return;
    try {
      await api.partnerSettlement.addExpense({
        settlementId: selectedSettlement.id,
        expenseConceptCode: expenseForm.conceptCode,
        conceptDescription: expenseForm.description,
        expenseAmount: expenseForm.amount,
        deductionType: expenseForm.deductionType,
        receiptFolio: expenseForm.receipt,
        notes: '',
      }, actorName);
      setFeedback({ message: 'Gasto deducible registrado y saldo recalculado.', type: 'success' });
      setShowExpenseModal(false);
      const updated = await api.partnerSettlement.getSettlementById(selectedSettlement.id);
      setSelectedSettlement(updated);
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err.message || 'Error al agregar gasto.', type: 'error' });
    }
  };

  const handleCreatePartnerSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.partnerSettlement.createSettlement({
        companyId,
        partnerId: Number(partnerForm.partnerId),
        partnerName: partnerForm.partnerName,
        partnerRfc: partnerForm.partnerRfc,
        tractorId: Number(partnerForm.tractorId),
        tractorEconomicNumber: partnerForm.tractorEconomicNumber,
        periodStartUtc: new Date(partnerForm.periodStartUtc).toISOString(),
        periodEndUtc: new Date(partnerForm.periodEndUtc).toISOString(),
        totalFreightRevenue: Number(partnerForm.totalFreight),
        fuelDeductionsAmount: Number(partnerForm.fuelDeduction),
        tollDeductionsAmount: Number(partnerForm.tollDeduction),
        maintenanceDeductionsAmount: Number(partnerForm.maintenanceDeduction),
        otherExpensesAmount: Number(partnerForm.otherExpenses),
        trips: [
          {
            tripAssignmentId: 9001,
            waybillNumber: partnerForm.waybillNumber,
            routeName: partnerForm.routeName,
            tripCompletedDateUtc: new Date().toISOString(),
            totalDistanceKm: Number(partnerForm.distanceKm),
            freightAmount: Number(partnerForm.totalFreight),
            fuelExpenseAmount: Number(partnerForm.fuelDeduction),
            tollExpenseAmount: Number(partnerForm.tollDeduction),
            operatorWageAmount: Number(partnerForm.wage),
          },
        ],
      }, actorName || 'LiquidadorAdmin');
      setFeedback({ message: 'Liquidación de socio generada exitosamente.', type: 'success' });
      setShowCreatePartnerModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err.message || 'Error al crear liquidación.', type: 'error' });
    }
  };

  const handleGenerateTreasuryLayout = async () => {
    if (selectedSettlementIds.length === 0) {
      setFeedback({ message: 'Seleccione al menos una liquidación autorizada para generar el layout.', type: 'error' });
      return;
    }
    try {
      const res = await api.partnerSettlement.generateTreasuryLayout({
        companyId,
        settlementIds: selectedSettlementIds,
        bankCode,
        performedBy: actorName,
      });
      setTreasuryResult(res);
      setFeedback({ message: `Layout ${res.fileName} generado exitosamente (${res.totalRecords} registros).`, type: 'success' });
      setSelectedSettlementIds([]);
      await loadData();
    } catch (err: any) {
      setFeedback({ message: err.message || 'Error al generar layout bancario.', type: 'error' });
    }
  };

  const downloadLayoutFile = () => {
    if (!treasuryResult) return;
    const byteCharacters = atob(treasuryResult.layoutContentBase64);
    const byteNumbers = new Array(byteCharacters.length);
    for (let i = 0; i < byteCharacters.length; i++) {
      byteNumbers[i] = byteCharacters.charCodeAt(i);
    }
    const byteArray = new Uint8Array(byteNumbers);
    const blob = new Blob([byteArray], { type: 'text/plain;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = treasuryResult.fileName;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(url);
  };

  return {
    loadData,
    handleAuthorize,
    handleDeauthorize,
    handleExcludeTrip,
    handleAddExpense,
    handleCreatePartnerSettlement,
    handleGenerateTreasuryLayout,
    downloadLayoutFile,
  };
};
