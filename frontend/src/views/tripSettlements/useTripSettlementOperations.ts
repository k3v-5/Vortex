import { useCallback } from 'react';
import { api } from '../../api/client';
import type { TripSettlementState } from './useTripSettlementState';

export function useTripSettlementOperations(state: TripSettlementState) {
  const {
    companyId,
    statusFilter,
    setLoading,
    setError,
    setSettlements,
    setLasherReceipts,
    setTreasuryLayouts,
    setActionLoading,
    newSettlementForm,
    setIsNewSettlementModalOpen,
    selectedSettlement,
    authForm,
    setIsAuthModalOpen,
    cancelReason,
    setIsCancelModalOpen,
    setCancelReason,
    newLasherReceiptForm,
    setIsNewLasherReceiptModalOpen,
    groupLashersForm,
    setIsGroupLashersModalOpen,
    newLayoutForm,
    setIsNewLayoutModalOpen,
    settlements,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [settlementsRes, lashersRes, layoutsRes] = await Promise.all([
        api.tripSettlements.getSettlements(companyId, statusFilter || undefined),
        api.tripSettlements.getLasherReceipts(companyId),
        api.tripSettlements.getTreasuryLayouts(companyId),
      ]);
      setSettlements(settlementsRes || []);
      setLasherReceipts(lashersRes || []);
      setTreasuryLayouts(layoutsRes || []);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de liquidaciones');
    } finally {
      setLoading(false);
    }
  }, [companyId, statusFilter, setLoading, setError, setSettlements, setLasherReceipts, setTreasuryLayouts]);

  const handleCreateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionLoading(true);
    setError(null);
    try {
      await api.tripSettlements.createSettlement({ ...newSettlementForm, companyId });
      setIsNewSettlementModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al generar la liquidación');
    } finally {
      setActionLoading(false);
    }
  };

  const handleAuthorizeSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSettlement) return;
    setActionLoading(true);
    setError(null);
    try {
      await api.tripSettlements.authorizeSettlement({
        ...authForm,
        settlementId: selectedSettlement.id,
        companyId,
      });
      setIsAuthModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error en la autorización de liquidación');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCancelSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSettlement) return;
    setActionLoading(true);
    setError(null);
    try {
      await api.tripSettlements.cancelSettlement(selectedSettlement.id, cancelReason, companyId);
      setIsCancelModalOpen(false);
      setCancelReason('');
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cancelar la liquidación');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateLasherReceipt = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionLoading(true);
    setError(null);
    try {
      await api.tripSettlements.createLasherReceipt({ ...newLasherReceiptForm, companyId });
      setIsNewLasherReceiptModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar el recibo del maniobrista');
    } finally {
      setActionLoading(false);
    }
  };

  const handleGroupLashers = async (e: React.FormEvent) => {
    e.preventDefault();
    if (groupLashersForm.receiptIds.length === 0) {
      setError('Debe seleccionar al menos un recibo para generar la agrupación de nómina.');
      return;
    }
    setActionLoading(true);
    setError(null);
    try {
      await api.tripSettlements.groupLasherReceipts({ ...groupLashersForm, companyId });
      setIsGroupLashersModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al procesar la agrupación de maniobras');
    } finally {
      setActionLoading(false);
    }
  };

  const handleGenerateLayout = async (e: React.FormEvent) => {
    e.preventDefault();
    const authorizedIds = settlements.filter((s) => s.status === 'AUTORIZADA').map((s) => s.id);
    if (authorizedIds.length === 0) {
      setError('No hay liquidaciones autorizadas para incluir en el layout bancario.');
      return;
    }
    setActionLoading(true);
    setError(null);
    try {
      await api.tripSettlements.generateTreasuryLayout({
        ...newLayoutForm,
        sourceIds: authorizedIds,
        companyId,
      });
      setIsNewLayoutModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al compilar y firmar el archivo de layout bancario');
    } finally {
      setActionLoading(false);
    }
  };

  return {
    loadData,
    handleCreateSettlement,
    handleAuthorizeSettlement,
    handleCancelSettlement,
    handleCreateLasherReceipt,
    handleGroupLashers,
    handleGenerateLayout,
  };
}
