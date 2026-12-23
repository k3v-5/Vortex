import { useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import { YardManagementState } from './useYardManagementState';

export const useYardManagementOperations = (state: YardManagementState) => {
  const {
    activeTab,
    selectedTerminalId,
    setSelectedTerminalId,
    terminals,
    setTerminals,
    setKpis,
    setBaySlots,
    setVehicleStays,
    setMoveOrders,
    setVouchers,
    setReconciliations,
    setIsLoadingKpis,
    setIsLoadingData,
    setIsSubmitting,
    setErrorMessage,
    setModalError,
    setSuccessMessage,
    setIsTerminalModalOpen,
    setIsAssignSlotModalOpen,
    setIsEntryModalOpen,
    setIsExitModalOpen,
    setIsMoveModalOpen,
    setIsVoucherModalOpen,
    setIsReconcileModalOpen,
    terminalForm,
    assignForm,
    entryForm,
    exitForm,
    moveForm,
    voucherForm,
    reconForm,
  } = state;

  const loadKpis = useCallback(async () => {
    setIsLoadingKpis(true);
    try {
      const resp = await api.yardManagement.getDashboardKpis(selectedTerminalId > 0 ? selectedTerminalId : undefined);
      if (resp) {
        setKpis(resp);
      }
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al cargar KPIs de patio');
    } finally {
      setIsLoadingKpis(false);
    }
  }, [selectedTerminalId, setIsLoadingKpis, setKpis, setErrorMessage]);

  const loadData = useCallback(async () => {
    setIsLoadingData(true);
    setErrorMessage(null);
    try {
      if (activeTab === 'terminals') {
        const resp = await api.yardManagement.getTerminals();
        if (resp) {
          setTerminals(resp);
          if (resp.length > 0 && selectedTerminalId === 0) {
            setSelectedTerminalId(resp[0].id);
          }
        }
      } else if (activeTab === 'bays') {
        const termId = selectedTerminalId > 0 ? selectedTerminalId : (terminals[0]?.id || 1);
        const resp = await api.yardManagement.getParkingBaySlots(termId);
        if (resp) {
          setBaySlots(resp);
        }
      } else if (activeTab === 'stays') {
        const resp = await api.yardManagement.getVehicleStays(selectedTerminalId > 0 ? selectedTerminalId : undefined);
        if (resp) {
          setVehicleStays(resp);
        }
      } else if (activeTab === 'moves') {
        const resp = await api.yardManagement.getInternalMoveOrders(selectedTerminalId > 0 ? selectedTerminalId : undefined);
        if (resp) {
          setMoveOrders(resp);
        }
      } else if (activeTab === 'maneuvers') {
        const [vResp, rResp] = await Promise.all([
          api.yardManagement.getManeuverVouchers(selectedTerminalId > 0 ? selectedTerminalId : undefined),
          api.yardManagement.getManeuverInvoiceReconciliations(),
        ]);
        if (vResp) setVouchers(vResp);
        if (rResp) setReconciliations(rResp);
      }
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al sincronizar datos del servidor.');
    } finally {
      setIsLoadingData(false);
    }
  }, [
    activeTab,
    selectedTerminalId,
    terminals,
    setIsLoadingData,
    setErrorMessage,
    setTerminals,
    setSelectedTerminalId,
    setBaySlots,
    setVehicleStays,
    setMoveOrders,
    setVouchers,
    setReconciliations,
  ]);

  useEffect(() => {
    loadKpis();
  }, [loadKpis]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleCreateTerminal = async () => {
    if (!terminalForm.terminalCode || !terminalForm.name) {
      setModalError('El código y nombre de la terminal son obligatorios.');
      return;
    }
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.yardManagement.createTerminal(terminalForm);
      setSuccessMessage(`Terminal ${terminalForm.terminalCode} creada correctamente.`);
      setIsTerminalModalOpen(false);
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error inesperado al crear terminal.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleAssignSlot = async () => {
    if (!assignForm.economicNumber) {
      setModalError('Debe indicar el número económico de la unidad.');
      return;
    }
    setIsSubmitting(true);
    setModalError(null);
    try {
      const resp = await api.yardManagement.assignBaySlot(assignForm);
      setSuccessMessage(`Cajón ${resp.slotNumber} asignado exitosamente.`);
      setIsAssignSlotModalOpen(false);
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al asignar bahía.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleReleaseSlot = async (slotId: number) => {
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      await api.yardManagement.releaseBaySlot(slotId);
      setSuccessMessage('Bahía liberada correctamente.');
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al liberar bahía.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRegisterEntry = async () => {
    if (!entryForm.economicNumber || !entryForm.licensePlates) {
      setModalError('Económico y placas son obligatorios para el ingreso.');
      return;
    }
    setIsSubmitting(true);
    setModalError(null);
    try {
      const resp = await api.yardManagement.registerVehicleEntry(entryForm);
      setSuccessMessage(`Entrada registrada con folio ${resp.stayFolio}.`);
      setIsEntryModalOpen(false);
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al procesar ingreso.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRegisterExit = async () => {
    if (!exitForm.securitySealNumberOut) {
      setErrorMessage('El sello fiscal/seguridad de salida es obligatorio.');
      return;
    }
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      const resp = await api.yardManagement.registerVehicleExit(exitForm);
      setSuccessMessage(`Salida registrada. Folio: ${resp.stayFolio}.`);
      setIsExitModalOpen(false);
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al autorizar salida.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateMove = async () => {
    if (!moveForm.targetSlotNumber || !moveForm.yardDriverEmployeeName) {
      setErrorMessage('Cajón de destino y operador de maniobras son requeridos.');
      return;
    }
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      const resp = await api.yardManagement.createInternalMoveOrder(moveForm);
      setSuccessMessage(`Orden de reubicación ${resp.moveFolio} creada.`);
      setIsMoveModalOpen(false);
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al solicitar movimiento interno.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCompleteMove = async (moveId: number) => {
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      const resp = await api.yardManagement.completeInternalMoveOrder({
        moveOrderId: moveId,
        remarks: 'Movimiento concluido por maniobrista en patio.',
      });
      setSuccessMessage(`Movimiento ${resp.moveFolio} completado.`);
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al cerrar orden de movimiento.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateVoucher = async () => {
    if (!voucherForm.maneuverProviderName || voucherForm.agreedAmount <= 0) {
      setErrorMessage('Proveedor e importe convenido son obligatorios.');
      return;
    }
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      const resp = await api.yardManagement.createManeuverVoucher(voucherForm);
      setSuccessMessage(`Vale ${resp.voucherFolio} emitido por $${resp.totalAmount.toFixed(2)} MXN.`);
      setIsVoucherModalOpen(false);
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al emitir vale.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleReconcileInvoice = async () => {
    if (!reconForm.vendorTaxIdRfc || reconForm.invoiceUuid.length !== 36) {
      setErrorMessage('El RFC es obligatorio y el UUID SAT debe tener exactamente 36 caracteres.');
      return;
    }
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      const resp = await api.yardManagement.reconcileManeuverInvoice(reconForm);
      setSuccessMessage(`Factura SAT conciliada exitosamente con estatus: ${resp.reconciliationStatus}.`);
      setIsReconcileModalOpen(false);
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al procesar conciliación.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return {
    loadKpis,
    loadData,
    handleCreateTerminal,
    handleAssignSlot,
    handleReleaseSlot,
    handleRegisterEntry,
    handleRegisterExit,
    handleCreateMove,
    handleCompleteMove,
    handleCreateVoucher,
    handleReconcileInvoice,
  };
};

export type YardManagementOperations = ReturnType<typeof useYardManagementOperations>;
