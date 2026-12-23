import React from 'react';
import { api } from '../../api/client';
import { parseCsvRecords } from '../../utils/csv';
import { ImportIaveTagTransactionRequest } from '../../types/modular-engine';
import { useTollBoothAndIaveState } from './useTollBoothAndIaveState';

interface UseTollBoothAndIaveOperationsProps {
  state: ReturnType<typeof useTollBoothAndIaveState>;
  companyId: number;
}

export const useTollBoothAndIaveOperations = ({
  state,
  companyId,
}: UseTollBoothAndIaveOperationsProps) => {
  const {
    setLoading,
    setError,
    setSuccessMessage,
    setMetrics,
    setBooths,
    setTransactions,
    setReconciliations,
    setDisputes,
    setTripAssignments,
    setAuditLogs,
    boothSearch,
    concessionaireFilter,
    transactionStatusFilter,
    selectedTripFilter,
    newBooth,
    setNewBooth,
    setShowCreateBoothModal,
    batchImportFile,
    setBatchImportFile,
    setBatchImportError,
    setShowImportBatchModal,
    selectedTransactionForAuth,
    authPayload,
    setShowAuthorizeModal,
    setSelectedTransactionForAuth,
    cfdiPayload,
    setShowReconcileCfdiModal,
    setSelectedTransactionForCfdi,
    disputePayload,
    setShowDisputeModal,
    setSelectedTransactionForDispute,
    selectedDisputeForResolve,
    resolveDisputePayload,
    setShowResolveDisputeModal,
    setSelectedDisputeForResolve,
    assignLiquidationPayload,
    setShowAssignLiquidationModal,
    setSelectedTransactionForLiquidation,
  } = state;

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);

      const [dash, boothList, txList, reconList, dispList, tripList, auditList] = await Promise.all([
        api.tollBoothsAndIave.getDashboard(companyId),
        api.tollBoothsAndIave.getBooths(boothSearch, concessionaireFilter, companyId),
        api.tollBoothsAndIave.getTransactions({ status: transactionStatusFilter, companyId }),
        api.tollBoothsAndIave.getCfdiReconciliations(undefined, companyId),
        api.tollBoothsAndIave.getDisputes(undefined, companyId),
        api.tollBoothsAndIave.getTripAssignments(selectedTripFilter, companyId),
        api.tollBoothsAndIave.getAuditLogs(companyId)
      ]);

      if (dash) setMetrics(dash);
      setBooths(boothList || []);
      setTransactions(txList || []);
      setReconciliations(reconList || []);
      setDisputes(dispList || []);
      setTripAssignments(tripList || []);
      setAuditLogs(auditList || []);
    } catch (err: any) {
      setError(err?.message || 'Error al conectar con la API de Casetas de Peaje.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateBooth = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.tollBoothsAndIave.createBooth(newBooth, companyId);
      setSuccessMessage(`Caseta ${newBooth.boothCode} registrada correctamente.`);
      setShowCreateBoothModal(false);
      setNewBooth({
        boothCode: '',
        name: '',
        concessionaire: 'CAPUFE',
        highwaySection: '',
        state: 'Estado de México',
        municipality: '',
        rate2Axles: 95.0,
        rate3Axles: 140.0,
        rate4Axles: 180.0,
        rate5Axles: 245.0,
        rate6Axles: 290.0,
        rate7Axles: 330.0,
        rate8Axles: 370.0,
        rate9Axles: 420.0,
        iaveCode: '',
        requiresCfdi: true
      });
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar la caseta.');
    } finally {
      setLoading(false);
    }
  };

  const handleBatchImport = async (e: React.FormEvent) => {
    e.preventDefault();
    setBatchImportError('');
    if (!batchImportFile) {
      setBatchImportError('Seleccione el archivo EDI/CSV de telepeaje.');
      return;
    }
    try {
      setLoading(true);
      const records = parseCsvRecords(await batchImportFile.text());
      if (records.length === 0) {
        setBatchImportError('El archivo no contiene transacciones.');
        return;
      }
      const transactions: ImportIaveTagTransactionRequest[] = records.map((record) => ({
        tagNumber: record.tagNumber || '',
        vehicleUnitNumber: record.vehicleUnitNumber || '',
        tripAssignmentId: record.tripAssignmentId ? Number(record.tripAssignmentId) : undefined,
        tollBoothMasterId: record.tollBoothMasterId ? Number(record.tollBoothMasterId) : undefined,
        tollBoothName: record.tollBoothName || '',
        laneNumber: record.laneNumber || undefined,
        crossingDateTimeUtc: record.crossingDateTimeUtc || '',
        debitedAmount: Number(record.debitedAmount || 0),
        axlesDetected: Number(record.axlesDetected || 0),
        tagProvider: record.tagProvider || '',
        operatorName: record.operatorName || undefined,
      }));
      const res = await api.tollBoothsAndIave.batchImportTransactions(transactions, companyId);
      setSuccessMessage(`Se importaron ${res.importedCount} transacciones de telepeaje.`);
      setShowImportBatchModal(false);
      setBatchImportFile(null);
      await loadData();
    } catch (err: any) {
      setBatchImportError(err?.message || 'Error al importar lote de telepeaje.');
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorize = async () => {
    if (!selectedTransactionForAuth) return;
    try {
      setLoading(true);
      await api.tollBoothsAndIave.authorizeTransaction(selectedTransactionForAuth.id, authPayload, companyId);
      setSuccessMessage(`Transacción ${selectedTransactionForAuth.tagNumber} autorizada con éxito.`);
      setShowAuthorizeModal(false);
      setSelectedTransactionForAuth(null);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al autorizar transacción.');
    } finally {
      setLoading(false);
    }
  };

  const handleReconcileCfdi = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.tollBoothsAndIave.reconcileCfdi(cfdiPayload, companyId);
      setSuccessMessage(`Conciliación con CFDI ${cfdiPayload.cfdiUuid} realizada.`);
      setShowReconcileCfdiModal(false);
      setSelectedTransactionForCfdi(null);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al conciliar con CFDI.');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterDispute = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      const res = await api.tollBoothsAndIave.registerDispute(disputePayload, companyId);
      setSuccessMessage(`Aclaración ${res.disputeFolio} registrada con éxito.`);
      setShowDisputeModal(false);
      setSelectedTransactionForDispute(null);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar aclaración.');
    } finally {
      setLoading(false);
    }
  };

  const handleResolveDispute = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDisputeForResolve) return;
    try {
      setLoading(true);
      await api.tollBoothsAndIave.resolveDispute(selectedDisputeForResolve.id, resolveDisputePayload, companyId);
      setSuccessMessage(`Aclaración ${selectedDisputeForResolve.disputeFolio} resuelta con éxito.`);
      setShowResolveDisputeModal(false);
      setSelectedDisputeForResolve(null);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al resolver aclaración.');
    } finally {
      setLoading(false);
    }
  };

  const handleAssignLiquidation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.tollBoothsAndIave.assignToLiquidation(assignLiquidationPayload, companyId);
      setSuccessMessage(`Cruce asignado a la bitácora #${assignLiquidationPayload.tripAssignmentId}.`);
      setShowAssignLiquidationModal(false);
      setSelectedTransactionForLiquidation(null);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al asignar caseta a liquidación.');
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleCreateBooth,
    handleBatchImport,
    handleAuthorize,
    handleReconcileCfdi,
    handleRegisterDispute,
    handleResolveDispute,
    handleAssignLiquidation,
  };
};
