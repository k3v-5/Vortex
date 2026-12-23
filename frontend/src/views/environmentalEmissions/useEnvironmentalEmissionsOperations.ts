import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  VehicleEnvironmentalVerificationDto,
  CreateEnvironmentalVerificationDto,
  CleanTransportationSmartWayAssessmentDto,
  CreateSmartWayAssessmentDto,
  TripCarbonFootprintEmissionDto,
  CalculateTripCarbonFootprintDto,
  EnvironmentalInsuranceAndCarbonOffsetDto,
  CreateEnvironmentalInsuranceOffsetDto,
  EnvironmentalEmissionsSummaryDto,
} from '../../types/modular-engine';

export const useEnvironmentalEmissionsOperations = (
  companyId: number,
  forms: {
    verifForm: CreateEnvironmentalVerificationDto;
    smartWayForm: CreateSmartWayAssessmentDto;
    carbonForm: CalculateTripCarbonFootprintDto;
    offsetForm: CreateEnvironmentalInsuranceOffsetDto;
    setShowCreateVerifModal: (show: boolean) => void;
    setShowCreateSmartWayModal: (show: boolean) => void;
    setShowCarbonModal: (show: boolean) => void;
    setShowOffsetModal: (show: boolean) => void;
  }
) => {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<EnvironmentalEmissionsSummaryDto | null>(null);
  const [verifications, setVerifications] = useState<VehicleEnvironmentalVerificationDto[]>([]);
  const [smartWayList, setSmartWayList] = useState<CleanTransportationSmartWayAssessmentDto[]>([]);
  const [carbonTrips, setCarbonTrips] = useState<TripCarbonFootprintEmissionDto[]>([]);
  const [offsets, setOffsets] = useState<EnvironmentalInsuranceAndCarbonOffsetDto[]>([]);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [sum, vList, swList, cList, oList] = await Promise.all([
        api.getEnvironmentalEmissionsSummary(companyId),
        api.getEnvironmentalVerifications({ companyId }),
        api.getSmartWayAssessments({ companyId }),
        api.getTripCarbonFootprints({ companyId }),
        api.getEnvironmentalInsuranceAndOffsets(companyId),
      ]);
      setSummary(sum);
      setVerifications(vList || []);
      setSmartWayList(swList || []);
      setCarbonTrips(cList || []);
      setOffsets(oList || []);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar módulo de emisiones ambientales';
      setError(msg);
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleCreateVerification = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createEnvironmentalVerification(forms.verifForm, companyId);
      setSuccessMessage('Verificación ambiental registrada exitosamente.');
      forms.setShowCreateVerifModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar verificación ambiental';
      setError(msg);
    }
  };

  const handleCreateSmartWay = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createSmartWayAssessment(forms.smartWayForm, companyId);
      setSuccessMessage('Evaluación Transporte Limpio / SmartWay guardada.');
      forms.setShowCreateSmartWayModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al guardar evaluación SmartWay';
      setError(msg);
    }
  };

  const handleCalculateCarbon = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.calculateTripCarbonFootprint(forms.carbonForm, companyId);
      setSuccessMessage('Huella de carbono calculada exitosamente.');
      forms.setShowCarbonModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al calcular huella de carbono';
      setError(msg);
    }
  };

  const handleCreateOffset = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createEnvironmentalInsuranceAndOffset(forms.offsetForm, companyId);
      setSuccessMessage('Póliza ecológica y bonos de carbono registrados.');
      forms.setShowOffsetModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar póliza ecológica';
      setError(msg);
    }
  };

  return {
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    verifications,
    smartWayList,
    carbonTrips,
    offsets,
    loadData,
    handleCreateVerification,
    handleCreateSmartWay,
    handleCalculateCarbon,
    handleCreateOffset,
  };
};
