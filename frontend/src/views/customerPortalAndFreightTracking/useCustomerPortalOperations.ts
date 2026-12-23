import { useState } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { SuatSecurityAlertDto } from '../../types/modular-engine';
import { CustomerPortalDataState, CustomerPortalOperations } from './customerPortalTypes';

export function useCustomerPortalOperations(state: CustomerPortalDataState): CustomerPortalOperations {
  const { user } = useAuth();
  const { selectedCompanyId, loadData, fetchKpis, setError } = state;

  const [isSubmitting, setIsSubmitting] = useState(false);
  const [modalError, setModalError] = useState<string | null>(null);
  const clearModalError = () => setModalError(null);

  const [isShipmentModalOpen, setIsShipmentModalOpenState] = useState(false);
  const [isGpsModalOpen, setIsGpsModalOpenState] = useState(false);
  const [isCheckpointModalOpen, setIsCheckpointModalOpenState] = useState(false);
  const [isEvidenceModalOpen, setIsEvidenceModalOpen] = useState(false);
  const [isAccountModalOpen, setIsAccountModalOpen] = useState(false);
  const [isResolveAlertModalOpen, setIsResolveAlertModalOpen] = useState(false);
  const [selectedAlert, setSelectedAlert] = useState<SuatSecurityAlertDto | null>(null);

  const setIsShipmentModalOpen = (open: boolean) => {
    setModalError(null);
    setIsShipmentModalOpenState(open);
  };
  const setIsGpsModalOpen = (open: boolean) => {
    setModalError(null);
    setIsGpsModalOpenState(open);
  };
  const setIsCheckpointModalOpen = (open: boolean) => {
    setModalError(null);
    setIsCheckpointModalOpenState(open);
  };

  const [shipmentForm, setShipmentForm] = useState({
    shipmentFolio: '',
    orderId: 0,
    customerId: 0,
    customerName: '',
    originCity: '',
    destinationCity: '',
    vehicleUnitEconomic: '',
    trailerEconomic: '',
    operatorName: '',
    totalDistanceKm: 0,
    isHazmat: false,
    isTemperatureControlled: false,
    destinationAddress: '',
  });

  const [gpsForm, setGpsForm] = useState({
    vehicleUnitEconomic: '',
    trailerEconomic: '',
    latitude: 0,
    longitude: 0,
    speedKmh: 0,
    headingDegrees: 0,
    nearestLocationName: '',
    geocodedAddress: '',
    telematicsProvider: 'AVL_TRANSTEK',
    batteryPercent: 0,
    ignitionOn: false,
  });

  const [checkpointForm, setCheckpointForm] = useState({
    shipmentId: 0,
    eventCode: 'CHECKPOINT_RUTA',
    eventDescription: '',
    locationName: '',
    recordedBy: user?.fullName || user?.username || '',
    comments: '',
    isDeviation: false,
  });

  const [evidenceForm, setEvidenceForm] = useState({
    shipmentId: 0,
    customerId: 0,
    documentType: 'POD_FIRMADO',
    originalFileName: '',
    storageRelativePath: '',
    fileSizeBytes: 0,
    fileSha256Hash: '',
    receivedByPersonName: '',
    receiverComments: '',
  });

  const [evidenceFile, setEvidenceFile] = useState<File | null>(null);

  const [accountForm, setAccountForm] = useState({
    username: '',
    email: '',
    password: '',
    customerId: 0,
    customerName: '',
    contactName: '',
    phoneNumber: '',
    allowedModules: 'TRACKING,POD,INVOICES',
    restrictToOwnBranches: true,
    allowedBranchCodes: '',
  });

  const [resolveForm, setResolveForm] = useState({
    resolutionNotes: '',
    resolvedBy: user?.fullName || user?.username || '',
  });

  const handleCreateShipment = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.customerPortalTracking.createShipment({
        ...shipmentForm,
        scheduledPickupUtc: new Date().toISOString(),
        estimatedDeliveryUtc: new Date(Date.now() + 86400000).toISOString(),
      });
      setIsShipmentModalOpenState(false);
      loadData();
      fetchKpis();
    } catch (err: unknown) {
      setModalError('Error registrando embarque: ' + (err instanceof Error ? err.message : String(err)));
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRecordGps = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.customerPortalTracking.recordGpsPosition(gpsForm);
      setIsGpsModalOpenState(false);
      loadData();
    } catch (err: unknown) {
      setModalError('Error registrando posición satelital: ' + (err instanceof Error ? err.message : String(err)));
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRecordCheckpoint = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.customerPortalTracking.recordCheckpoint({
        ...checkpointForm,
        recordedBy: checkpointForm.recordedBy || user?.fullName || user?.username || '',
      });
      setIsCheckpointModalOpenState(false);
      loadData();
    } catch (err: unknown) {
      setModalError('Error registrando checkpoint: ' + (err instanceof Error ? err.message : String(err)));
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleEvidenceFileChange = async (file: File | null) => {
    setEvidenceFile(file);
    if (!file) {
      setEvidenceForm((prev) => ({ ...prev, originalFileName: '', storageRelativePath: '', fileSizeBytes: 0, fileSha256Hash: '' }));
      return;
    }
    const buffer = await file.arrayBuffer();
    const digest = await crypto.subtle.digest('SHA-256', buffer);
    const hash = Array.from(new Uint8Array(digest)).map((b) => b.toString(16).padStart(2, '0')).join('');
    setEvidenceForm((prev) => ({
      ...prev,
      originalFileName: file.name,
      storageRelativePath: `pod/${file.name}`,
      fileSizeBytes: file.size,
      fileSha256Hash: hash,
    }));
  };

  const handleRegisterEvidence = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.customerPortalTracking.registerEvidence(evidenceForm);
      setEvidenceFile(null);
      setIsEvidenceModalOpen(false);
      loadData();
      fetchKpis();
    } catch (err: unknown) {
      setError('Error cargando evidencia POD: ' + (err instanceof Error ? err.message : String(err)));
    }
  };

  const handleCreateAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.customerPortalTracking.createPortalAccount(accountForm);
      setIsAccountModalOpen(false);
      loadData();
      fetchKpis();
    } catch (err: unknown) {
      setError('Error creando cuenta de portal: ' + (err instanceof Error ? err.message : String(err)));
    }
  };

  const handleResolveAlert = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAlert) return;
    try {
      setError(null);
      await api.customerPortalTracking.resolveAlert({
        alertId: selectedAlert.id,
        resolutionNotes: resolveForm.resolutionNotes,
        resolvedBy: resolveForm.resolvedBy,
      });
      setIsResolveAlertModalOpen(false);
      setSelectedAlert(null);
      loadData();
      fetchKpis();
    } catch (err: unknown) {
      setError('Error resolviendo alerta SUAT: ' + (err instanceof Error ? err.message : String(err)));
    }
  };

  return {
    selectedCompanyId,
    isSubmitting,
    modalError,
    clearModalError,
    isShipmentModalOpen,
    setIsShipmentModalOpen,
    isGpsModalOpen,
    setIsGpsModalOpen,
    isCheckpointModalOpen,
    setIsCheckpointModalOpen,
    isEvidenceModalOpen,
    setIsEvidenceModalOpen,
    isAccountModalOpen,
    setIsAccountModalOpen,
    isResolveAlertModalOpen,
    setIsResolveAlertModalOpen,
    selectedAlert,
    setSelectedAlert,
    shipmentForm,
    setShipmentForm,
    gpsForm,
    setGpsForm,
    checkpointForm,
    setCheckpointForm,
    evidenceForm,
    setEvidenceForm,
    evidenceFile,
    setEvidenceFile,
    handleEvidenceFileChange,
    accountForm,
    setAccountForm,
    resolveForm,
    setResolveForm,
    handleCreateShipment,
    handleRecordGps,
    handleRecordCheckpoint,
    handleRegisterEvidence,
    handleCreateAccount,
    handleResolveAlert,
  };
}
