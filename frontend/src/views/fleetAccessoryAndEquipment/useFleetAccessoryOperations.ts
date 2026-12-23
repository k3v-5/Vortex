import React from 'react';
import { api } from '../../api/client';
import { FleetAccessoryState } from './useFleetAccessoryState';

export function useFleetAccessoryOperations(state: FleetAccessoryState, companyId: number) {
  const {
    setLoading,
    setError,
    setSuccessMessage,
    setKpis,
    setCatalog,
    setAssignments,
    setInspections,
    setTransfers,
    newAccessory,
    setShowCreateCatalogModal,
    newAssignment,
    setShowAssignModal,
    transferForm,
    setShowTransferModal,
    returnForm,
    setShowReturnModal,
    newInspection,
    setShowInspectionModal,
    checkUnitId,
    checkIsRefrigerated,
    checkIsHazardous,
    checkIsCrossBorder,
    setDispatchResult,
    setCheckingDispatch,
  } = state;

  const loadAllData = async () => {
    try {
      setLoading(true);
      setError(null);

      const [kpiRes, catRes, asgRes, inspRes, trfRes] = await Promise.all([
        api.fleetAccessories.getKpis(companyId),
        api.fleetAccessories.getCatalog({ companyId, pageSize: 50 }),
        api.fleetAccessories.getAssignments({ companyId, pageSize: 50 }),
        api.fleetAccessories.getInspections({ companyId, pageSize: 50 }),
        api.fleetAccessories.getTransfers({ companyId, pageSize: 50 }),
      ]);

      setKpis(kpiRes);
      setCatalog(catRes.items || []);
      setAssignments(asgRes.items || []);
      setInspections(inspRes.items || []);
      setTransfers(trfRes.items || []);
    } catch (err: any) {
      setError(err?.message || 'Error al sincronizar datos de accesorios y equipamiento.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateAccessory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.fleetAccessories.createCatalogItem(newAccessory, companyId);
      setSuccessMessage('Accesorio registrado satisfactoriamente en el catálogo maestro.');
      setShowCreateCatalogModal(false);
      loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar accesorio.');
    }
  };

  const handleAssignAccessory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.fleetAccessories.assignAccessory(newAssignment, companyId);
      setSuccessMessage('Equipamiento asignado y resguardado correctamente.');
      setShowAssignModal(false);
      loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al asignar equipamiento.');
    }
  };

  const handleTransferAccessory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.fleetAccessories.transferAccessory(transferForm, companyId);
      setSuccessMessage('Traspaso de accesorio registrado y auditado con éxito.');
      setShowTransferModal(false);
      loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al procesar el traspaso.');
    }
  };

  const handleReturnAccessory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.fleetAccessories.returnAccessory(returnForm, companyId);
      setSuccessMessage('Accesorio ingresado a almacén en devolución.');
      setShowReturnModal(false);
      loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar devolución a almacén.');
    }
  };

  const handleRecordInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.fleetAccessories.recordInspection(newInspection, companyId);
      setSuccessMessage('Inspección normativa registrada correctamente.');
      setShowInspectionModal(false);
      loadAllData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar inspección normativa.');
    }
  };

  const handleRunDispatchCheck = async () => {
    try {
      setCheckingDispatch(true);
      setError(null);
      const res = await api.fleetAccessories.dispatchCheck(checkUnitId, {
        companyId,
        isRefrigerated: checkIsRefrigerated,
        isHazardous: checkIsHazardous,
        isCrossBorderCtpat: checkIsCrossBorder,
      });
      setDispatchResult(res);
    } catch (err: any) {
      setError(err?.message || 'Error al ejecutar verificación de despacho.');
    } finally {
      setCheckingDispatch(false);
    }
  };

  return {
    loadAllData,
    handleCreateAccessory,
    handleAssignAccessory,
    handleTransferAccessory,
    handleReturnAccessory,
    handleRecordInspection,
    handleRunDispatchCheck,
  };
}

export type FleetAccessoryOperations = ReturnType<typeof useFleetAccessoryOperations>;
