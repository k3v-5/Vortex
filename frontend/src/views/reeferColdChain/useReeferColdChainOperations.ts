import { useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import { useReeferColdChainState } from './useReeferColdChainState';

interface UseReeferColdChainOperationsParams {
  selectedCompanyId: number;
  state: ReturnType<typeof useReeferColdChainState>;
}

export function useReeferColdChainOperations({
  selectedCompanyId,
  state,
}: UseReeferColdChainOperationsParams) {
  const {
    setLoading,
    setError,
    setSuccessMessage,
    setSummary,
    setTrips,
    setAssets,
    setTelemetry,
    setFuelVouchers,
    setPreCoolings,
    setIsTripModalOpen,
    setIsAssetModalOpen,
    setIsTelemetryModalOpen,
    setIsFuelModalOpen,
    setIsPreCoolModalOpen,
    newTrip,
    newAsset,
    newTelemetry,
    newFuelVoucher,
    newPreCooling,
  } = state;

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);

      const [summaryRes, tripsRes, assetsRes, fuelRes, precoolRes] = await Promise.all([
        api.getReeferDashboardSummary(selectedCompanyId),
        api.getColdChainTripOrders(selectedCompanyId, 1, 20),
        api.getReeferUnitAssets(selectedCompanyId, 1, 20),
        api.getReeferFuelVouchers(selectedCompanyId, 1, 20),
        api.getPreCoolingCertificates(selectedCompanyId, 1, 20),
      ]);

      setSummary(summaryRes);
      setTrips(tripsRes.items || []);
      setAssets(assetsRes.items || []);
      setFuelVouchers(fuelRes.items || []);
      setPreCoolings(precoolRes.items || []);

      if (tripsRes.items && tripsRes.items.length > 0) {
        const firstTripId = tripsRes.items[0].id;
        const telemetryRes = await api.getReeferTripTelemetryHistory(firstTripId, selectedCompanyId, 1, 30);
        setTelemetry(telemetryRes.items || []);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al conectar con los servicios de cadena de frío y telemetría.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, setLoading, setError, setSummary, setTrips, setAssets, setFuelVouchers, setPreCoolings, setTelemetry]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleCreateTrip = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createColdChainTripOrder(newTrip, selectedCompanyId);
      setSuccessMessage('Viaje refrigerado iniciado exitosamente.');
      setIsTripModalOpen(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al dar de alta el viaje con cadena de frío.');
    }
  };

  const handleCreateAsset = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createReeferUnitAsset(newAsset, selectedCompanyId);
      setSuccessMessage('Termógrafo reefer registrado en el catálogo.');
      setIsAssetModalOpen(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar el termógrafo.');
    }
  };

  const handleIngestTelemetry = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.ingestReeferTelemetry(newTelemetry, selectedCompanyId);
      setSuccessMessage('Telemetría IoT procesada y sondas térmicas actualizadas.');
      setIsTelemetryModalOpen(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al procesar telemetría.');
    }
  };

  const handleRegisterFuel = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerReeferFuelVoucher(newFuelVoucher, selectedCompanyId);
      setSuccessMessage('Vale de combustible thermo liquidado con análisis de rendimiento.');
      setIsFuelModalOpen(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al liquidar diésel thermo.');
    }
  };

  const handleCreatePreCooling = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createPreCoolingCertificate(newPreCooling, selectedCompanyId);
      setSuccessMessage('Certificado de pre-enfriado emitido y caja liberada para carga.');
      setIsPreCoolModalOpen(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al emitir certificado de pre-enfriado.');
    }
  };

  const handleCertifyTrip = async (tripId: number) => {
    try {
      await api.certifyTripPreCooling(tripId, selectedCompanyId, 'Inspector en Patio');
      setSuccessMessage('Pre-enfriado certificado directamente sobre el viaje.');
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al certificar pre-enfriado.');
    }
  };

  return {
    loadData,
    handleCreateTrip,
    handleCreateAsset,
    handleIngestTelemetry,
    handleRegisterFuel,
    handleCreatePreCooling,
    handleCertifyTrip,
  };
}
