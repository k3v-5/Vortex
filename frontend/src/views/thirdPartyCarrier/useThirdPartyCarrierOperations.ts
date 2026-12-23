import { useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  ThirdPartyCarrierDto,
  CarrierAssignedEquipmentDto,
} from '../../types/modular-engine';
import { ThirdPartyCarrierState } from './useThirdPartyCarrierState';

export const useThirdPartyCarrierOperations = (
  state: ThirdPartyCarrierState,
  companyId: number
) => {
  const { user } = useAuth();
  const {
    activeTab,
    carrierSearch,
    tripStatusFilter,
    settleStatusFilter,
    carriers,
    newCarrier,
    selectedCarrierForBank,
    newBank,
    selectedCarrierForEquip,
    newEquip,
    newTrip,
    newSettle,
    newInvoice,
    setLoading,
    setError,
    setSuccessMsg,
    setSummary,
    setCarriers,
    setEquipmentList,
    setTrips,
    setSettlements,
    setInvoices,
    setShowCarrierModal,
    setSelectedCarrierForBank,
    setBankAccounts,
    setShowBankModal,
    setNewBank,
    setSelectedCarrierForEquip,
    setShowEquipModal,
    setNewEquip,
    setShowTripModal,
    setShowSettleModal,
    setShowInvoiceModal,
  } = state;

  const loadDashboard = useCallback(async () => {
    try {
      const data = await api.getThirdPartyCarrierDashboardSummary();
      setSummary(data);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar dashboard de permisionarios.');
    }
  }, [setSummary, setError]);

  const loadCarriers = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const res = await api.getThirdPartyCarriers({ searchTerm: carrierSearch, pageSize: 20 });
      setCarriers(res.items);
    } catch (err: any) {
      setError(err.message || 'Error al consultar directorio de permisionarios.');
    } finally {
      setLoading(false);
    }
  }, [carrierSearch, setLoading, setError, setCarriers]);

  const loadAllEquipment = useCallback(async () => {
    try {
      setLoading(true);
      const all: CarrierAssignedEquipmentDto[] = [];
      for (const c of carriers) {
        const eq = await api.getCarrierEquipmentList(c.id);
        all.push(...eq);
      }
      setEquipmentList(all);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar inventario de equipo asignado.');
    } finally {
      setLoading(false);
    }
  }, [carriers, setLoading, setEquipmentList, setError]);

  const loadTrips = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const res = await api.getSubcontractedTripAssignments({ status: tripStatusFilter, pageSize: 20 });
      setTrips(res.items);
    } catch (err: any) {
      setError(err.message || 'Error al consultar viajes subcontratados.');
    } finally {
      setLoading(false);
    }
  }, [tripStatusFilter, setLoading, setError, setTrips]);

  const loadSettlements = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const res = await api.getCarrierFreightSettlements({ status: settleStatusFilter, pageSize: 20 });
      setSettlements(res.items);
    } catch (err: any) {
      setError(err.message || 'Error al consultar liquidaciones de flete.');
    } finally {
      setLoading(false);
    }
  }, [settleStatusFilter, setLoading, setError, setSettlements]);

  const loadInvoices = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const res = await api.getCarrierInvoiceReconciliations({ pageSize: 20 });
      setInvoices(res.items);
    } catch (err: any) {
      setError(err.message || 'Error al consultar conciliaciones de facturas.');
    } finally {
      setLoading(false);
    }
  }, [setLoading, setError, setInvoices]);

  const loadAll = useCallback(() => {
    loadDashboard();
    if (activeTab === 'carriers') loadCarriers();
    if (activeTab === 'trips') loadTrips();
    if (activeTab === 'equipment' && carriers.length > 0) loadAllEquipment();
    if (activeTab === 'settlements') loadSettlements();
    if (activeTab === 'invoices') loadInvoices();
  }, [activeTab, carriers.length, loadDashboard, loadCarriers, loadTrips, loadAllEquipment, loadSettlements, loadInvoices]);

  useEffect(() => {
    setActiveCompanyId(companyId);
    loadDashboard();
    loadCarriers();
  }, [companyId, loadDashboard, loadCarriers]);

  useEffect(() => {
    if (activeTab === 'carriers') loadCarriers();
    if (activeTab === 'equipment' && carriers.length > 0) loadAllEquipment();
    if (activeTab === 'trips') loadTrips();
    if (activeTab === 'settlements') loadSettlements();
    if (activeTab === 'invoices') loadInvoices();
  }, [activeTab, loadCarriers, carriers.length, loadAllEquipment, loadTrips, loadSettlements, loadInvoices]);

  const handleCreateCarrier = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.createThirdPartyCarrier(newCarrier);
      setSuccessMsg('Transportista permisionario registrado exitosamente.');
      setShowCarrierModal(false);
      loadCarriers();
      loadDashboard();
    } catch (err: any) {
      setError(err.message || 'Error al registrar permisionario.');
    } finally {
      setLoading(false);
    }
  };

  const openBankModal = async (carrier: ThirdPartyCarrierDto) => {
    setSelectedCarrierForBank(carrier);
    setNewBank((prev) => ({ ...prev, thirdPartyCarrierId: carrier.id, accountHolder: carrier.businessName }));
    try {
      const accs = await api.getCarrierBankAccounts(carrier.id);
      setBankAccounts(accs);
      setShowBankModal(true);
    } catch (err: any) {
      setError(err.message);
    }
  };

  const handleAddBankAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCarrierForBank) return;
    try {
      setLoading(true);
      await api.addCarrierBankAccount(selectedCarrierForBank.id, newBank);
      setSuccessMsg('Cuenta bancaria CLABE agregada correctamente.');
      const accs = await api.getCarrierBankAccounts(selectedCarrierForBank.id);
      setBankAccounts(accs);
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const openEquipModal = (carrier: ThirdPartyCarrierDto) => {
    setSelectedCarrierForEquip(carrier);
    setNewEquip((prev) => ({ ...prev, thirdPartyCarrierId: carrier.id }));
    setShowEquipModal(true);
  };

  const handleAddEquipment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCarrierForEquip) return;
    try {
      setLoading(true);
      await api.addCarrierEquipment(selectedCarrierForEquip.id, newEquip);
      setSuccessMsg('Equipo vehicular y operador registrados exitosamente.');
      setShowEquipModal(false);
      loadAllEquipment();
      loadDashboard();
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleAssignTrip = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.assignSubcontractedTrip(newTrip);
      setSuccessMsg('Viaje subcontratado asignado y despachado con éxito.');
      setShowTripModal(false);
      loadTrips();
      loadDashboard();
    } catch (err: any) {
      setError(err.message || 'Error al asignar viaje.');
    } finally {
      setLoading(false);
    }
  };

  const handleCompleteDelivery = async (tripId: number) => {
    try {
      setLoading(true);
      await api.completeSubcontractedTripDelivery(tripId);
      setSuccessMsg('Entrega confirmada. El equipo vuelve a estar disponible.');
      loadTrips();
      loadDashboard();
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.createCarrierFreightSettlement(newSettle);
      setSuccessMsg('Liquidación generada con retención del 4% de IVA (LIVA Art. 1-A).');
      setShowSettleModal(false);
      loadSettlements();
      loadDashboard();
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorizeSettlement = async (id: number) => {
    try {
      setLoading(true);
      await api.authorizeCarrierSettlement(id, { authorizedBy: user?.fullName || user?.username || '' });
      setSuccessMsg('Liquidación de flete autorizada para programación de pago.');
      loadSettlements();
      loadDashboard();
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleDisburseSettlement = async (id: number) => {
    const ref = prompt('Ingrese la referencia bancaria SPEI:', `SPEI-${Date.now().toString().slice(-6)}`);
    if (!ref) return;
    try {
      setLoading(true);
      await api.disburseCarrierSettlement(id, { paymentReferenceSpei: ref });
      setSuccessMsg('Pago SPEI aplicado exitosamente al permisionario.');
      loadSettlements();
      loadDashboard();
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleReconcileInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.reconcileCarrierInvoice(newInvoice);
      setSuccessMsg('Factura CFDI del permisionario validada y conciliada contra liquidación.');
      setShowInvoiceModal(false);
      loadInvoices();
      loadDashboard();
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return {
    loadDashboard,
    loadCarriers,
    loadAllEquipment,
    loadTrips,
    loadSettlements,
    loadInvoices,
    loadAll,
    handleCreateCarrier,
    openBankModal,
    handleAddBankAccount,
    openEquipModal,
    handleAddEquipment,
    handleAssignTrip,
    handleCompleteDelivery,
    handleCreateSettlement,
    handleAuthorizeSettlement,
    handleDisburseSettlement,
    handleReconcileInvoice,
  };
};

export type ThirdPartyCarrierOperations = ReturnType<typeof useThirdPartyCarrierOperations>;
