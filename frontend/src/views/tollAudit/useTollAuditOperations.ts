import React from 'react';
import { api } from '../../api/client';
import { TollAuditState } from './useTollAuditState';
import {
  UpdateTollBoothCommand,
  ImportTollCrossingsCommand,
  ReconcileStatementWithInvoiceCommand,
  TollCrossingStatus,
} from '../../types/modular-engine';

export const useTollAuditOperations = (state: TollAuditState) => {
  const {
    setLoading,
    setErrorMsg,
    setSuccessMsg,
    setKpis,
    setBooths,
    setTags,
    setAssignments,
    setCrossings,
    setDiscrepancies,
    setStatements,
    filterCrossingStatus,
    filterEconomicNumber,
    editingBooth,
    setEditingBooth,
    setShowBoothModal,
    setShowTagModal,
    setShowAssignModal,
    setShowImportModal,
    setShowReconcileCrossingModal,
    setReconcilingCrossing,
    setShowResolveDiscrepancyModal,
    setResolvingDiscrepancy,
    setShowStatementModal,
    setShowReconcileStatementModal,
    reconcilingStatement,
    setReconcilingStatement,
    boothForm,
    tagForm,
    setTagForm,
    assignForm,
    importJsonText,
    reconcileCrossingForm,
    resolveDiscrepancyForm,
    statementForm,
    reconcileStatementForm,
    crossings,
  } = state;

  const loadAllData = async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const [kpisRes, boothsRes, tagsRes, assignmentsRes, crossingsRes, discrepanciesRes, statementsRes] =
        await Promise.all([
          api.getTollAuditKpis(),
          api.getElectronicTollBooths(),
          api.getTollAuditTags(),
          api.getVehicleTagAssignments(),
          api.getElectronicTollCrossings(
            filterCrossingStatus ? (filterCrossingStatus as TollCrossingStatus) : undefined,
            filterEconomicNumber || undefined
          ),
          api.getTollDiscrepancies(),
          api.getTollStatements(),
        ]);

      setKpis(kpisRes);
      setBooths(boothsRes);
      setTags(tagsRes);
      setAssignments(assignmentsRes);
      setCrossings(crossingsRes);
      setDiscrepancies(discrepanciesRes);
      setStatements(statementsRes);
    } catch (err: unknown) {
      const msg =
        err instanceof Error
          ? err.message
          : 'Error desconocido al cargar datos de auditoría de peajes';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateOrUpdateBooth = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      if (editingBooth) {
        const updateCmd: UpdateTollBoothCommand = {
          id: editingBooth.id,
          name: boothForm.name,
          sctName: boothForm.sctName,
          concessionaireProviderId: boothForm.concessionaireProviderId,
          providerName: boothForm.providerName,
          routeType: boothForm.routeType,
          standardAxleClass: boothForm.standardAxleClass,
          rate2Axles: boothForm.rate2Axles,
          rate3Axles: boothForm.rate3Axles,
          rate4Axles: boothForm.rate4Axles,
          rate5Axles: boothForm.rate5Axles,
          rate6Axles: boothForm.rate6Axles,
          rate7Axles: boothForm.rate7Axles,
          rate8Axles: boothForm.rate8Axles,
          rate9Axles: boothForm.rate9Axles,
          taxRate: boothForm.taxRate,
          isActive: true,
          latitude: boothForm.latitude,
          longitude: boothForm.longitude,
          comments: boothForm.comments,
        };
        await api.updateElectronicTollBooth(editingBooth.id, updateCmd);
        setSuccessMsg('Caseta de peaje actualizada exitosamente.');
      } else {
        await api.createElectronicTollBooth(boothForm);
        setSuccessMsg('Nueva caseta de peaje registrada con matriz de tarifas.');
      }
      setShowBoothModal(false);
      setEditingBooth(null);
      await loadAllData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al guardar caseta');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterTag = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.registerTollAuditTag(tagForm);
      setSuccessMsg(`Dispositivo TAG ${tagForm.tagNumber} registrado exitosamente.`);
      setShowTagModal(false);
      setTagForm({
        tagNumber: '',
        provider: 'IAVE',
        serialNumber: '',
        initialBalance: 5000.0,
        comments: '',
      });
      await loadAllData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al registrar TAG');
    } finally {
      setLoading(false);
    }
  };

  const handleAssignTag = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.assignTagToVehicle(assignForm);
      setSuccessMsg(
        `TAG ${assignForm.tagNumber} asignado exitosamente a la unidad ${assignForm.economicNumber}.`
      );
      setShowAssignModal(false);
      await loadAllData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al asignar TAG');
    } finally {
      setLoading(false);
    }
  };

  const handleImportCrossings = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      const parsedCrossings = JSON.parse(importJsonText);
      const cmd: ImportTollCrossingsCommand = {
        verificationSource: 'Layout Concesionaria EDI',
        crossings: parsedCrossings,
      };
      const result = await api.importTollCrossings(cmd);
      setSuccessMsg(
        `Lote de cruces importado con éxito: ${result.length} eventos procesados y auditados.`
      );
      setShowImportModal(false);
      await loadAllData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al procesar el layout de cruces');
    } finally {
      setLoading(false);
    }
  };

  const handleReconcileCrossing = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.reconcileElectronicTollCrossing(reconcileCrossingForm);
      setSuccessMsg(`Cruce de caseta conciliado contra el viaje ${reconcileCrossingForm.tripFolio}.`);
      setShowReconcileCrossingModal(false);
      setReconcilingCrossing(null);
      await loadAllData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al conciliar cruce');
    } finally {
      setLoading(false);
    }
  };

  const handleResolveDiscrepancy = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.resolveTollDiscrepancy(resolveDiscrepancyForm);
      setSuccessMsg(
        `Discrepancia resuelta exitosamente con resolución: ${resolveDiscrepancyForm.resolution}.`
      );
      setShowResolveDiscrepancyModal(false);
      setResolvingDiscrepancy(null);
      await loadAllData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al resolver discrepancia');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateStatement = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.createTollStatement(statementForm);
      setSuccessMsg(`Estado de cuenta ${statementForm.statementFolio} registrado correctamente.`);
      setShowStatementModal(false);
      await loadAllData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al registrar estado de cuenta');
    } finally {
      setLoading(false);
    }
  };

  const handleReconcileStatement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!reconcilingStatement) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      const crossingIds = crossings.map((c) => c.id);
      const cmd: ReconcileStatementWithInvoiceCommand = {
        statementId: reconcilingStatement.id,
        invoiceUuid: reconcileStatementForm.invoiceUuid,
        crossingEventIds: crossingIds,
        notes: reconcileStatementForm.notes,
      };
      await api.reconcileTollStatement(cmd);
      setSuccessMsg(
        `Estado de cuenta conciliado contra CFDI SAT ${reconcileStatementForm.invoiceUuid}.`
      );
      setShowReconcileStatementModal(false);
      setReconcilingStatement(null);
      await loadAllData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al conciliar estado de cuenta');
    } finally {
      setLoading(false);
    }
  };

  return {
    loadAllData,
    handleCreateOrUpdateBooth,
    handleRegisterTag,
    handleAssignTag,
    handleImportCrossings,
    handleReconcileCrossing,
    handleResolveDiscrepancy,
    handleCreateStatement,
    handleReconcileStatement,
  };
};
