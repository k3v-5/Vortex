import { useState } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VehiclePositionFixItem,
  CreateGeofencePayload,
  INITIAL_GEOFENCE_PAYLOAD,
  StatusMessage,
} from './types';

interface UseTelemetryOperationsParams {
  selectedCompanyId: number;
  selectedUnit: VehiclePositionFixItem | null;
  loadData: () => Promise<void>;
  setLoading: (loading: boolean) => void;
  setStatusMessage: (msg: StatusMessage | null) => void;
}

export const useTelemetryOperations = ({
  selectedCompanyId,
  selectedUnit,
  loadData,
  setLoading,
  setStatusMessage,
}: UseTelemetryOperationsParams) => {
  const { user } = useAuth();
  const [showGeofenceModal, setShowGeofenceModal] = useState(false);
  const [newGeofence, setNewGeofence] = useState<CreateGeofencePayload>(INITIAL_GEOFENCE_PAYLOAD);

  const handleSimulatePulse = async (deltaSpeed: number, triggerPanic: boolean = false) => {
    if (!selectedUnit) return;
    try {
      setLoading(true);
      await api.simulateTelemetryPulse({
        unitId: selectedUnit.unitId,
        companyId: selectedCompanyId,
        deltaSpeed,
        triggerPanic,
      });

      setStatusMessage({
        text: triggerPanic
          ? `🚨 Botón de pánico transmitido exitosamente para unidad ${selectedUnit.unitEconomicNumber}.`
          : `Pulso IoT transmitido para unidad ${selectedUnit.unitEconomicNumber} (Variación: ${deltaSpeed > 0 ? '+' : ''}${deltaSpeed} km/h).`,
        type: triggerPanic ? 'error' : 'success',
      });
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error en la transmisión de telemetría simulada.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleAcknowledgeAlert = async (alertId: number) => {
    try {
      await api.acknowledgeAlert({
        alertId,
        acknowledgedBy: user?.fullName || user?.username || '',
      }, selectedCompanyId);

      setStatusMessage({ text: 'Alerta atendida y confirmada en bitácora.', type: 'success' });
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al atender la alerta.',
        type: 'error',
      });
    }
  };

  const handleCreateGeofence = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.createGeofence(newGeofence, selectedCompanyId);
      setShowGeofenceModal(false);
      setNewGeofence(INITIAL_GEOFENCE_PAYLOAD);
      setStatusMessage({ text: 'Geofence successfully registered and activated.', type: 'success' });
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error registering geofence.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  return {
    showGeofenceModal,
    setShowGeofenceModal,
    newGeofence,
    setNewGeofence,
    handleSimulatePulse,
    handleAcknowledgeAlert,
    handleCreateGeofence,
  };
};
