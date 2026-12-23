import { useCallback } from 'react';
import { api } from '../../api/client';
import type { FuelCardAndDieselVoucherState } from './useFuelCardAndDieselVoucherState';

export interface FuelCardAndDieselVoucherOperations {
  loadData: () => Promise<void>;
  handleCreateVoucher: (e: React.FormEvent) => Promise<void>;
  handleAuthorizeVoucher: (id: number) => Promise<void>;
  handleDispatchVoucher: (e: React.FormEvent) => Promise<void>;
  handleVoidVoucher: (id: number) => Promise<void>;
  handleCreateCard: (e: React.FormEvent) => Promise<void>;
  handleAssignCard: (e: React.FormEvent) => Promise<void>;
  handleCreateReconciliation: (e: React.FormEvent) => Promise<void>;
  handleCreateManeuver: (e: React.FormEvent) => Promise<void>;
  handleAuthorizeManeuver: (id: number) => Promise<void>;
}

export const useFuelCardAndDieselVoucherOperations = (
  state: FuelCardAndDieselVoucherState
): FuelCardAndDieselVoucherOperations => {
  const loadData = useCallback(async () => {
    try {
      state.setLoading(true);
      state.setError(null);

      const [summaryData, vouchersData, cardsData, reconciliationsData, maneuversData, auditData] =
        await Promise.all([
          api.fuelCardsAndVouchers.getSummary(),
          api.fuelCardsAndVouchers.getVouchers({ page: 1, pageSize: 50 }),
          api.fuelCardsAndVouchers.getCards({ page: 1, pageSize: 50 }),
          api.fuelCardsAndVouchers.getReconciliations({ page: 1, pageSize: 50 }),
          api.fuelCardsAndVouchers.getManeuverVouchers({ page: 1, pageSize: 50 }),
          api.fuelCardsAndVouchers.getAuditLogs({ page: 1, pageSize: 50 }),
        ]);

      if (summaryData) state.setSummary(summaryData);
      state.setVouchers(vouchersData.items || []);
      state.setCards(cardsData.items || []);
      state.setReconciliations(reconciliationsData.items || []);
      state.setManeuvers(maneuversData.items || []);
      state.setAuditLogs(auditData.items || []);
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error inesperado al cargar datos');
    } finally {
      state.setLoading(false);
    }
  }, [state]);

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      state.setLoading(true);
      await api.fuelCardsAndVouchers.createVoucher(state.newVoucher);
      state.setSuccessMessage('Vale de diésel registrado y validado criptográficamente.');
      state.setShowCreateVoucherModal(false);
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al crear vale de diésel');
    } finally {
      state.setLoading(false);
    }
  };

  const handleAuthorizeVoucher = async (id: number) => {
    try {
      state.setLoading(true);
      await api.fuelCardsAndVouchers.authorizeVoucher(id, { authorizationToken: `AUTH-${Date.now()}` });
      state.setSuccessMessage('Vale de combustible autorizado exitosamente.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al autorizar vale');
    } finally {
      state.setLoading(false);
    }
  };

  const handleDispatchVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedVoucherForDispatch) return;
    try {
      state.setLoading(true);
      await api.fuelCardsAndVouchers.dispatchVoucher(state.selectedVoucherForDispatch.id, state.dispatchData);
      state.setSuccessMessage('Despacho de combustible registrado con éxito.');
      state.setShowDispatchVoucherModal(false);
      state.setSelectedVoucherForDispatch(null);
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al despachar vale');
    } finally {
      state.setLoading(false);
    }
  };

  const handleVoidVoucher = async (id: number) => {
    const reason = window.prompt('Ingrese el motivo de cancelación del vale:');
    if (!reason) return;
    try {
      state.setLoading(true);
      await api.fuelCardsAndVouchers.voidVoucher(id, { voidReason: reason });
      state.setSuccessMessage('Vale de combustible cancelado.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al cancelar vale');
    } finally {
      state.setLoading(false);
    }
  };

  const handleCreateCard = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      state.setLoading(true);
      await api.fuelCardsAndVouchers.createCard(state.newCard);
      state.setSuccessMessage('Tarjeta electrónica registrada con token de seguridad.');
      state.setShowCreateCardModal(false);
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al registrar tarjeta');
    } finally {
      state.setLoading(false);
    }
  };

  const handleAssignCard = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedCardForAssign) return;
    try {
      state.setLoading(true);
      await api.fuelCardsAndVouchers.assignCard(state.selectedCardForAssign.id, state.assignData);
      state.setSuccessMessage('Tarjeta asignada correctamente a operador y unidad.');
      state.setShowAssignCardModal(false);
      state.setSelectedCardForAssign(null);
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al asignar tarjeta');
    } finally {
      state.setLoading(false);
    }
  };

  const handleCreateReconciliation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      state.setLoading(true);
      await api.fuelCardsAndVouchers.createReconciliation(state.newReconciliation);
      state.setSuccessMessage('Conciliación de combustible vs CFDI procesada exitosamente.');
      state.setShowCreateReconciliationModal(false);
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error en conciliación');
    } finally {
      state.setLoading(false);
    }
  };

  const handleCreateManeuver = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      state.setLoading(true);
      await api.fuelCardsAndVouchers.createManeuverVoucher(state.newManeuver);
      state.setSuccessMessage('Vale de maniobra emitido correctamente.');
      state.setShowCreateManeuverModal(false);
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al crear vale de maniobra');
    } finally {
      state.setLoading(false);
    }
  };

  const handleAuthorizeManeuver = async (id: number) => {
    try {
      state.setLoading(true);
      await api.fuelCardsAndVouchers.authorizeManeuverVoucher(id, { notes: 'Autorizado en patio' });
      state.setSuccessMessage('Vale de maniobra autorizado.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al autorizar maniobra');
    } finally {
      state.setLoading(false);
    }
  };

  return {
    loadData,
    handleCreateVoucher,
    handleAuthorizeVoucher,
    handleDispatchVoucher,
    handleVoidVoucher,
    handleCreateCard,
    handleAssignCard,
    handleCreateReconciliation,
    handleCreateManeuver,
    handleAuthorizeManeuver,
  };
};
