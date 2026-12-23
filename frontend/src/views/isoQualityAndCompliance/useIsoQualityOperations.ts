import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  CreateArchiveLocationPayload,
  IssueUncontrolledCopyPayload,
  GrantDocumentPermissionPayload,
  EstimateDeliveryDatePayload,
  CreateVolumetricParameterPayload,
  CreateDeliveryLocationQualityPayload,
} from '../../types/modular-engine';

export function useIsoQualityOperations(selectedCompanyId: number, onRefresh: () => Promise<void>) {
  const [actionError, setActionError] = useState<string | null>(null);
  const [showNewVaultModal, setShowNewVaultModal] = useState<boolean>(false);
  const [vaultForm, setVaultForm] = useState<CreateArchiveLocationPayload>({
    companyId: selectedCompanyId,
    locationCode: '',
    locationName: '',
    description: '',
    physicalBuilding: '',
    rackOrVaultShelf: '',
    isCloudStorage: false,
    storageBucketUrl: '',
  });

  const [showIssueCopyModal, setShowIssueCopyModal] = useState<boolean>(false);
  const [copyForm, setCopyForm] = useState<IssueUncontrolledCopyPayload>({
    companyId: selectedCompanyId,
    isoDocumentId: 0,
    documentCode: '',
    documentTitle: '',
    requesterName: '',
    departmentName: '',
    purposeReason: '',
    copiesIssued: 1,
  });

  const [showGrantPermModal, setShowGrantPermModal] = useState<boolean>(false);
  const [permForm, setPermForm] = useState<GrantDocumentPermissionPayload>({
    companyId: selectedCompanyId,
    documentId: null,
    documentCode: '',
    departmentId: null,
    departmentName: '',
    userId: 0,
    userLogin: '',
    userFullName: '',
    canRead: true,
    canDownloadPdf: false,
    canRequestPrintedCopy: false,
    canApproveOrReview: false,
    hasPricingAccess: false,
  });

  const [showEstimateModal, setShowEstimateModal] = useState<boolean>(false);
  const [estimateForm, setEstimateForm] = useState<EstimateDeliveryDatePayload>({
    companyId: selectedCompanyId,
    orderId: 0,
    orderFolio: '',
    clientName: '',
    contractualScheduledDate: new Date(Date.now() + 86400000).toISOString().slice(0, 16),
    estimatedDeliveryDateUtc: new Date(Date.now() + 82800000).toISOString().slice(0, 16),
    calculationMethod: 'GPS_AI_TRANSIT_ESTIMATE',
    confidencePercentage: 95,
    qualityAssuranceNotes: '',
  });

  const [showVolumetricModal, setShowVolumetricModal] = useState<boolean>(false);
  const [volumetricForm, setVolumetricForm] = useState<CreateVolumetricParameterPayload>({
    companyId: selectedCompanyId,
    parameterCode: '',
    tankEquipmentType: '',
    fluidType: '',
    maxGrossCapacityLiters: 0,
    expansionTolerancePercentage: 0,
    vaporRecoverySystemRequired: true,
    calibrationFrequencyMonths: 0,
    lastCalibrationDate: '',
    calibrationCertificateFolio: '',
    accreditedLabName: '',
  });

  const [showLocationModal, setShowLocationModal] = useState<boolean>(false);
  const [locationForm, setLocationForm] = useState<CreateDeliveryLocationQualityPayload>({
    companyId: selectedCompanyId,
    locationCode: '',
    locationName: '',
    fullAddress: '',
    latitude: 0,
    longitude: 0,
    geofenceRadiusMeters: 0,
    standardUnloadingTimeMinutesSla: 0,
    requiresSafetyPpeGear: false,
    specialEntryProtocols: 'Calzado dieléctrico, chaleco reflejante y verificación de sellos de seguridad.',
  });

  useEffect(() => {
    setVaultForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setCopyForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setPermForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setEstimateForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setVolumetricForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setLocationForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const handleCreateVault = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!vaultForm.locationCode || !vaultForm.locationName) return;

    try {
      setActionError(null);
      await api.isoQualityCompliance.createArchiveLocation(vaultForm, selectedCompanyId);
      setShowNewVaultModal(false);
      setVaultForm({
        companyId: selectedCompanyId,
        locationCode: '',
        locationName: '',
        description: '',
        physicalBuilding: 'Edificio Central SGC',
        rackOrVaultShelf: 'Rack A-01',
        isCloudStorage: false,
        storageBucketUrl: '',
      });
      await onRefresh();
    } catch (err: any) {
      setActionError(`Error al registrar ubicación de archivo: ${err?.message || 'Error inesperado'}`);
    }
  }, [vaultForm, selectedCompanyId, onRefresh]);

  const handleIssueCopy = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!copyForm.requesterName || !copyForm.documentTitle) return;

    try {
      setActionError(null);
      await api.isoQualityCompliance.issueUncontrolledCopy(copyForm, selectedCompanyId);
      setShowIssueCopyModal(false);
      setCopyForm({
        companyId: selectedCompanyId,
        isoDocumentId: 0,
        documentCode: '',
        documentTitle: '',
        requesterName: '',
        departmentName: '',
        purposeReason: '',
        copiesIssued: 1,
      });
      await onRefresh();
    } catch (err: any) {
      setActionError(`Error al emitir copia impresa: ${err?.message || 'Error inesperado'}`);
    }
  }, [copyForm, selectedCompanyId, onRefresh]);

  const handleGrantPermission = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!permForm.userLogin || !permForm.userFullName) return;

    try {
      setActionError(null);
      await api.isoQualityCompliance.grantPermission(permForm, selectedCompanyId);
      setShowGrantPermModal(false);
      setPermForm({
        companyId: selectedCompanyId,
        documentId: null,
        documentCode: '',
        departmentId: null,
        departmentName: '',
        userId: 0,
        userLogin: '',
        userFullName: '',
        canRead: true,
        canDownloadPdf: false,
        canRequestPrintedCopy: false,
        canApproveOrReview: false,
        hasPricingAccess: false,
      });
      await onRefresh();
    } catch (err: any) {
      setActionError(`Error al otorgar permisos: ${err?.message || 'Error inesperado'}`);
    }
  }, [permForm, selectedCompanyId, onRefresh]);

  const handleEstimateDelivery = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!estimateForm.orderFolio || !estimateForm.clientName) return;

    try {
      setActionError(null);
      await api.isoQualityCompliance.estimateDeliveryDate(estimateForm, selectedCompanyId);
      setShowEstimateModal(false);
      setEstimateForm({
        companyId: selectedCompanyId,
        orderId: 0,
        orderFolio: '',
        clientName: '',
        contractualScheduledDate: new Date(Date.now() + 86400000).toISOString().slice(0, 16),
        estimatedDeliveryDateUtc: new Date(Date.now() + 82800000).toISOString().slice(0, 16),
        calculationMethod: 'GPS_AI_TRANSIT_ESTIMATE',
        confidencePercentage: 95,
        qualityAssuranceNotes: '',
      });
      await onRefresh();
    } catch (err: any) {
      setActionError(`Error al registrar estimación SLA: ${err?.message || 'Error inesperado'}`);
    }
  }, [estimateForm, selectedCompanyId, onRefresh]);

  const handleCreateVolumetricParam = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!volumetricForm.parameterCode || !volumetricForm.calibrationCertificateFolio) return;

    try {
      setActionError(null);
      await api.isoQualityCompliance.createVolumetricParameter(volumetricForm, selectedCompanyId);
      setShowVolumetricModal(false);
      setVolumetricForm({
        companyId: selectedCompanyId,
        parameterCode: '',
        tankEquipmentType: '',
        fluidType: '',
        maxGrossCapacityLiters: 0,
        expansionTolerancePercentage: 0,
        vaporRecoverySystemRequired: false,
        calibrationFrequencyMonths: 0,
        lastCalibrationDate: '',
        calibrationCertificateFolio: '',
        accreditedLabName: '',
      });
      await onRefresh();
    } catch (err: any) {
      setActionError(`Error al registrar parámetro volumétrico: ${err?.message || 'Error inesperado'}`);
    }
  }, [volumetricForm, selectedCompanyId, onRefresh]);

  const handleCreateLocation = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!locationForm.locationCode || !locationForm.locationName) return;

    try {
      setActionError(null);
      await api.isoQualityCompliance.createDeliveryLocation(locationForm, selectedCompanyId);
      setShowLocationModal(false);
      setLocationForm({
        companyId: selectedCompanyId,
        locationCode: '',
        locationName: '',
        fullAddress: '',
        latitude: 0,
        longitude: 0,
        geofenceRadiusMeters: 0,
        standardUnloadingTimeMinutesSla: 0,
        requiresSafetyPpeGear: false,
        specialEntryProtocols: 'Calzado dieléctrico, chaleco reflejante y verificación de sellos de seguridad.',
      });
      await onRefresh();
    } catch (err: any) {
      setActionError(`Error al registrar localidad: ${err?.message || 'Error inesperado'}`);
    }
  }, [locationForm, selectedCompanyId, onRefresh]);

  return {
    actionError,
    setActionError,
    showNewVaultModal,
    setShowNewVaultModal,
    vaultForm,
    setVaultForm,
    handleCreateVault,
    showIssueCopyModal,
    setShowIssueCopyModal,
    copyForm,
    setCopyForm,
    handleIssueCopy,
    showGrantPermModal,
    setShowGrantPermModal,
    permForm,
    setPermForm,
    handleGrantPermission,
    showEstimateModal,
    setShowEstimateModal,
    estimateForm,
    setEstimateForm,
    handleEstimateDelivery,
    showVolumetricModal,
    setShowVolumetricModal,
    volumetricForm,
    setVolumetricForm,
    handleCreateVolumetricParam,
    showLocationModal,
    setShowLocationModal,
    locationForm,
    setLocationForm,
    handleCreateLocation,
  };
}
