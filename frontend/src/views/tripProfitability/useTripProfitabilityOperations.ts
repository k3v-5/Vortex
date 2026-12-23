import React from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { useTripProfitabilityState } from './useTripProfitabilityState';

type State = ReturnType<typeof useTripProfitabilityState>;

export function useTripProfitabilityOperations(state: State) {
  const {
    selectedCompanyId,
    setLoading,
    setMessage,
    setSummary,
    setTrips,
    setPendingTariffTrips,
    setMatrices,
    setClosureTypes,
    setParameters,
    setParamsForm,
    setHistoricalLogs,
    calculateForm,
    setShowCalculateModal,
    closureForm,
    setShowClosureModal,
    auditForm,
    setShowAuditModal,
    paramsForm,
    matrixForm,
    setShowMatrixModal,
    closureTypeForm,
    setShowClosureTypeModal,
  } = state;

  const loadData = async () => {
    setLoading(true);
    try {
      const [sumRes, tripsRes, pendingRes, matRes, typesRes, paramRes, logsRes] = await Promise.all([
        api.getTripCostsSummary(selectedCompanyId),
        api.getAllTripsProfitability(selectedCompanyId),
        api.getPendingTariffTrips(selectedCompanyId),
        api.getTripCostMatrices(selectedCompanyId),
        api.getTripClosureTypes(selectedCompanyId),
        api.getTripCostParameters(selectedCompanyId),
        api.getTripHistoricalLogs(undefined, selectedCompanyId),
      ]);

      setSummary(sumRes);
      setTrips(tripsRes);
      setPendingTariffTrips(pendingRes);
      setMatrices(matRes);
      setClosureTypes(typesRes);
      setParameters(paramRes);
      if (paramRes) {
        setParamsForm({
          costDieselBase: paramRes.costDieselBase,
          costMaintenancePerKm: paramRes.costMaintenancePerKm,
          costInsurancePerKm: paramRes.costInsurancePerKm,
          administrativeExpensesPercentage: paramRes.administrativeExpensesPercentage,
          systemComments: paramRes.systemComments || '',
        });
      }
      setHistoricalLogs(logsRes);
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al cargar datos de rentabilidad', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCalculateTrip = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const result = await api.calculateTripProfitability(calculateForm, selectedCompanyId);
      setMessage({ text: `Análisis de rentabilidad calculado exitosamente para viaje ${result.tripFolio}`, type: 'success' });
      setShowCalculateModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al calcular rentabilidad de viaje', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterClosure = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!closureForm.tripProfitabilityId) return;
    setLoading(true);
    try {
      const result = await api.registerTripClosure(closureForm);
      setMessage({ text: `Cierre operativo formalizado con éxito para viaje ${result.tripFolio}`, type: 'success' });
      setShowClosureModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al formalizar cierre de viaje', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAuditFinancials = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!auditForm.tripProfitabilityId) return;
    setLoading(true);
    try {
      const result = await api.auditTripFinancials(auditForm);
      setMessage({ text: `Auditoría financiera concluida para viaje ${result.tripFolio}`, type: 'success' });
      setShowAuditModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error en auditoría financiera', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleSaveParameters = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.saveTripCostParameters(paramsForm, selectedCompanyId);
      setMessage({ text: 'Parámetros corporativos de costeo actualizados correctamente', type: 'success' });
      await loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al guardar parámetros', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleSaveMatrix = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.saveTripCostMatrix(matrixForm, selectedCompanyId);
      setMessage({ text: 'Matriz de tarifas por kilómetro guardada con éxito', type: 'success' });
      setShowMatrixModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al guardar matriz de tarifas', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteMatrix = async (id: number) => {
    if (!(await vortexConfirm('¿Está seguro de eliminar esta regla de la matriz de costos?', { tone: 'danger' }))) return;
    setLoading(true);
    try {
      await api.deleteTripCostMatrix(id);
      setMessage({ text: 'Regla de matriz eliminada', type: 'success' });
      await loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al eliminar regla', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleSaveClosureType = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.saveTripClosureType(closureTypeForm, selectedCompanyId);
      setMessage({ text: 'Tipo de cierre registrado exitosamente', type: 'success' });
      setShowClosureTypeModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: err.message || 'Error al guardar tipo de cierre', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleCalculateTrip,
    handleRegisterClosure,
    handleAuditFinancials,
    handleSaveParameters,
    handleSaveMatrix,
    handleDeleteMatrix,
    handleSaveClosureType,
  };
}
