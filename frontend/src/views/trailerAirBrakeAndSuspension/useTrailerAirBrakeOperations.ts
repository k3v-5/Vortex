import { useEffect } from 'react';
import { api } from '../../api/client';
import { useTrailerAirBrakeState } from './useTrailerAirBrakeState';

type StateType = ReturnType<typeof useTrailerAirBrakeState>;

export function useTrailerAirBrakeOperations(state: StateType) {
  const {
    selectedCompanyId,
    setLoading,
    setFeedback,
    setKpis,
    setOrders,
    setInspections,
    setSuspensions,
    setValves,
    setCertifications,
    orderForm,
    inspectionForm,
    suspensionForm,
    valveForm,
    certForm,
    setShowOrderModal,
    setShowInspectionModal,
    setShowSuspensionModal,
    setShowValveModal,
    setShowCertModal,
  } = state;

  const loadData = async () => {
    setLoading(true);
    try {
      const [kpisRes, ordersRes, inspRes, suspRes, valvesRes, certsRes] = await Promise.all([
        api.trailerAirBrakesAndSuspension.getKpis(selectedCompanyId),
        api.trailerAirBrakesAndSuspension.getOrders(selectedCompanyId),
        api.trailerAirBrakesAndSuspension.getBrakeInspections(selectedCompanyId),
        api.trailerAirBrakesAndSuspension.getSuspensionCalibrations(selectedCompanyId),
        api.trailerAirBrakesAndSuspension.getPneumaticValves(selectedCompanyId),
        api.trailerAirBrakesAndSuspension.getNom068Certifications(selectedCompanyId),
      ]);

      setKpis(kpisRes);
      setOrders(ordersRes);
      setInspections(inspRes);
      setSuspensions(suspRes);
      setValves(valvesRes);
      setCertifications(certsRes);
    } catch {
      setFeedback({ message: 'Error al cargar los datos operativos de remolques y frenos.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [selectedCompanyId]);

  const handleCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.trailerAirBrakesAndSuspension.createOrder(orderForm);
      setFeedback({ message: 'Orden de mantenimiento creada con éxito.', type: 'success' });
      setShowOrderModal(false);
      loadData();
    } catch {
      setFeedback({ message: 'Error al registrar la orden de mantenimiento.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCompleteOrder = async (id: number) => {
    const cost = prompt('Ingrese el costo final liquidado en MXN:', '5000.00');
    if (!cost) return;
    setLoading(true);
    try {
      await api.trailerAirBrakesAndSuspension.completeOrder(id, parseFloat(cost));
      setFeedback({ message: `Orden #${id} completada exitosamente.`, type: 'success' });
      loadData();
    } catch {
      setFeedback({ message: 'Error al completar la orden.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.trailerAirBrakesAndSuspension.createBrakeInspection(inspectionForm);
      setFeedback({ message: 'Inspección de frenos evaluada y registrada bajo política.', type: 'success' });
      setShowInspectionModal(false);
      loadData();
    } catch {
      setFeedback({ message: 'Error al registrar la inspección de frenos.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSuspension = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.trailerAirBrakesAndSuspension.createSuspensionCalibration(suspensionForm);
      setFeedback({ message: 'Calibración de altura de suspensión guardada exitosamente.', type: 'success' });
      setShowSuspensionModal(false);
      loadData();
    } catch {
      setFeedback({ message: 'Error al guardar la calibración de suspensión.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateValve = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.trailerAirBrakesAndSuspension.createPneumaticValve(valveForm);
      setFeedback({ message: 'Válvula neumática registrada en inventario de taller.', type: 'success' });
      setShowValveModal(false);
      loadData();
    } catch {
      setFeedback({ message: 'Error al registrar la válvula neumática.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateCert = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.trailerAirBrakesAndSuspension.createNom068Certification(certForm);
      setFeedback({ message: 'Certificación físico-mecánica-SCT registrada.', type: 'success' });
      setShowCertModal(false);
      loadData();
    } catch {
      setFeedback({ message: 'Error al registrar la certificación Físico-Mecánica.', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleCreateOrder,
    handleCompleteOrder,
    handleCreateInspection,
    handleCreateSuspension,
    handleCreateValve,
    handleCreateCert,
  };
}
