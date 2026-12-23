import { useState, useMemo, useCallback } from 'react';
import { api } from '../../api/client';
import {
  ComputerAssetDto,
  CreateComputerAssetRequest,
  ComputerAccessoryDto,
  CreateComputerAccessoryRequest,
  ComputerAssignmentDto,
  AssignComputerAssetRequest,
  ReturnComputerAssetRequest,
  InstallVehicleTechAccessoryRequest,
  CreateAssetInvoiceRecordRequest,
  RegisterVaultFileRequest,
  SystemSecurityTokenDto,
  ComputerTypeDto,
} from '../../types/modular-engine';

interface UseItAssetsOperationsProps {
  selectedCompanyId: number;
  computers: ComputerAssetDto[];
  computerTypes: ComputerTypeDto[];
  accessories: ComputerAccessoryDto[];
  setLoading: (loading: boolean) => void;
  loadData: () => Promise<void>;
}

export function useItAssetsOperations({
  selectedCompanyId,
  computers,
  computerTypes,
  accessories,
  setLoading,
  loadData,
}: UseItAssetsOperationsProps) {
  // Search & Filters
  const [computerSearch, setComputerSearch] = useState<string>('');
  const [accessoryTypeFilter, setAccessoryTypeFilter] = useState<string>('');

  const filteredComputers = useMemo(() => {
    if (!computerSearch) return computers;
    const term = computerSearch.toLowerCase();
    return computers.filter(
      (c) =>
        c.serialNumber?.toLowerCase().includes(term) ||
        c.brand?.toLowerCase().includes(term) ||
        c.model?.toLowerCase().includes(term) ||
        c.hostname?.toLowerCase().includes(term)
    );
  }, [computers, computerSearch]);

  const filteredAccessories = useMemo(() => {
    if (!accessoryTypeFilter) return accessories;
    return accessories.filter((a) => a.accessoryType === accessoryTypeFilter);
  }, [accessories, accessoryTypeFilter]);

  // Modal Flags
  const [showComputerModal, setShowComputerModal] = useState<boolean>(false);
  const [showAccessoryModal, setShowAccessoryModal] = useState<boolean>(false);
  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [showReturnModal, setShowReturnModal] = useState<boolean>(false);
  const [showVehicleTechModal, setShowVehicleTechModal] = useState<boolean>(false);
  const [showInvoiceModal, setShowInvoiceModal] = useState<boolean>(false);
  const [showVaultModal, setShowVaultModal] = useState<boolean>(false);
  const [showTokenModal, setShowTokenModal] = useState<boolean>(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  // Forms
  const [computerForm, setComputerForm] = useState<CreateComputerAssetRequest>({
    serialNumber: '',
    brand: '',
    model: '',
    processor: '',
    ramGb: 0,
    commercialValue: 0,
    vendor: '',
    hostname: '',
    operatingSystem: '',
    computerTypeId: 0,
  });

  const [accessoryForm, setAccessoryForm] = useState<CreateComputerAccessoryRequest>({
    accessoryType: 'MONITOR',
    brand: '',
    model: '',
    serialNumber: '',
    commercialValue: 0,
  });

  const [selectedAssignmentToReturn, setSelectedAssignmentToReturn] = useState<ComputerAssignmentDto | null>(null);
  const [assignForm, setAssignForm] = useState<AssignComputerAssetRequest>({
    workerId: 0,
    workerName: '',
    computerAssetId: 0,
    observations: '',
    isAssignedToThirdParty: false,
    signedResponsibilityToken: '',
  });

  const [returnForm, setReturnForm] = useState<ReturnComputerAssetRequest>({
    returnConditionNotes: '',
    assetStatusAfterReturn: 'DISPONIBLE',
  });

  const [vehicleTechForm, setVehicleTechForm] = useState<InstallVehicleTechAccessoryRequest>({
    unitId: 0,
    unitCode: '',
    accessoryType: 'GPS_TRACKER',
    serialNumber: '',
    imeiOrMacAddress: '',
  });

  const [invoiceForm, setInvoiceForm] = useState<CreateAssetInvoiceRecordRequest>({
    invoiceFolio: '',
    satCfdiUuid: '',
    vendorRfc: '',
    vendorName: '',
    totalAmountMxn: 0,
    depreciationYears: 0,
    acquisitionDate: new Date().toISOString(),
  });

  const [vaultForm, setVaultForm] = useState<RegisterVaultFileRequest>({
    originalFileName: '',
    fileExtension: '',
    mimeType: '',
    fileSizeBytes: 0,
    sha256Checksum: '',
    documentPurpose: '',
    storagePathOrKey: '',
  });

  const [securityTokenResult, setSecurityTokenResult] = useState<SystemSecurityTokenDto | null>(null);
  const [tokenWorkerId, setTokenWorkerId] = useState<number>(0);
  const [tokenPurpose, setTokenPurpose] = useState<string>('AUTORIZACION_RESPONSIVA_EQUIPO');
  const [tokenValidateKey, setTokenValidateKey] = useState<string>('');
  const [tokenValidationStatus, setTokenValidationStatus] = useState<string | null>(null);

  // Operations
  const handleCreateComputer = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.itAssets.createComputer(computerForm, selectedCompanyId);
      setShowComputerModal(false);
      setComputerForm({
        serialNumber: '',
        brand: '',
        model: '',
        processor: '',
        ramGb: 0,
        commercialValue: 0,
        vendor: '',
        hostname: '',
        operatingSystem: '',
        computerTypeId: computerTypes[0]?.id || 0,
      });
      setActionSuccess('Equipo de cómputo registrado exitosamente.');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al registrar equipo: ${err?.message || err}`);
      setLoading(false);
    }
  }, [computerForm, computerTypes, loadData, selectedCompanyId, setLoading]);

  const handleCreateAccessory = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.itAssets.createAccessory(accessoryForm, selectedCompanyId);
      setShowAccessoryModal(false);
      setAccessoryForm({
        accessoryType: 'MONITOR',
        brand: '',
        model: '',
        serialNumber: '',
        commercialValue: 0,
      });
      setActionSuccess('Accesorio registrado exitosamente.');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al registrar accesorio: ${err?.message || err}`);
      setLoading(false);
    }
  }, [accessoryForm, loadData, selectedCompanyId, setLoading]);

  const handleAssignComputer = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.itAssets.assignComputer(assignForm, selectedCompanyId);
      setShowAssignModal(false);
      setAssignForm({
        workerId: 0,
        workerName: '',
        computerAssetId: computers[0]?.id || 0,
        observations: '',
        isAssignedToThirdParty: false,
        signedResponsibilityToken: '',
      });
      setActionSuccess('Equipo asignado exitosamente.');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al asignar equipo: ${err?.message || err}`);
      setLoading(false);
    }
  }, [assignForm, computers, loadData, selectedCompanyId, setLoading]);

  const handleReturnComputer = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAssignmentToReturn) return;
    try {
      setLoading(true);
      await api.itAssets.returnComputer(selectedAssignmentToReturn.id, returnForm, selectedCompanyId);
      setShowReturnModal(false);
      setSelectedAssignmentToReturn(null);
      setActionSuccess('Equipo devuelto exitosamente.');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al devolver equipo: ${err?.message || err}`);
      setLoading(false);
    }
  }, [loadData, returnForm, selectedAssignmentToReturn, selectedCompanyId, setLoading]);

  const handleInstallVehicleTech = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.itAssets.installVehicleTech(vehicleTechForm, selectedCompanyId);
      setShowVehicleTechModal(false);
      setVehicleTechForm({
        unitId: 0,
        unitCode: '',
        accessoryType: 'GPS_TRACKER',
        serialNumber: '',
        imeiOrMacAddress: '',
      });
      setActionSuccess('Accesorio telemático instalado exitosamente.');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al instalar accesorio telemático: ${err?.message || err}`);
      setLoading(false);
    }
  }, [loadData, selectedCompanyId, setLoading, vehicleTechForm]);

  const handleCreateInvoice = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.itAssets.createInvoice(invoiceForm, selectedCompanyId);
      setShowInvoiceModal(false);
      setInvoiceForm({
        invoiceFolio: '',
        satCfdiUuid: '',
        vendorRfc: '',
        vendorName: '',
        totalAmountMxn: 0,
        depreciationYears: 0,
        acquisitionDate: new Date().toISOString(),
      });
      setActionSuccess('Factura registrada exitosamente.');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al registrar factura: ${err?.message || err}`);
      setLoading(false);
    }
  }, [invoiceForm, loadData, selectedCompanyId, setLoading]);

  const handleRegisterVaultFile = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.itAssets.registerVaultFile(vaultForm, selectedCompanyId);
      setShowVaultModal(false);
      setVaultForm({
        originalFileName: '',
        fileExtension: '',
        mimeType: '',
        fileSizeBytes: 0,
        sha256Checksum: '',
        documentPurpose: '',
        storagePathOrKey: '',
      });
      setActionSuccess('Archivo en bóveda registrado exitosamente.');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al registrar archivo en bóveda: ${err?.message || err}`);
      setLoading(false);
    }
  }, [loadData, selectedCompanyId, setLoading, vaultForm]);

  const handleGenerateSecurityToken = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      const res = await api.itAssets.generateToken(
        { workerId: tokenWorkerId, purpose: tokenPurpose },
        selectedCompanyId
      );
      setSecurityTokenResult(res);
      setTokenValidateKey(res.tokenKey);
      setShowTokenModal(false);
      setActionSuccess('Token de seguridad generado exitosamente.');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al generar token: ${err?.message || err}`);
      setLoading(false);
    }
  }, [loadData, selectedCompanyId, setLoading, tokenPurpose, tokenWorkerId]);

  const handleValidateSecurityToken = useCallback(async () => {
    if (!tokenValidateKey) return;
    try {
      const res = await api.itAssets.validateToken(
        { tokenKey: tokenValidateKey, purpose: tokenPurpose },
        selectedCompanyId
      );
      setTokenValidationStatus(res.isValid ? 'VALID' : 'INVALID');
    } catch {
      setTokenValidationStatus('ERROR');
    }
  }, [selectedCompanyId, tokenPurpose, tokenValidateKey]);

  return {
    computerSearch,
    setComputerSearch,
    accessoryTypeFilter,
    setAccessoryTypeFilter,
    filteredComputers,
    filteredAccessories,
    showComputerModal,
    setShowComputerModal,
    showAccessoryModal,
    setShowAccessoryModal,
    showAssignModal,
    setShowAssignModal,
    showReturnModal,
    setShowReturnModal,
    showVehicleTechModal,
    setShowVehicleTechModal,
    showInvoiceModal,
    setShowInvoiceModal,
    showVaultModal,
    setShowVaultModal,
    showTokenModal,
    setShowTokenModal,
    computerForm,
    setComputerForm,
    accessoryForm,
    setAccessoryForm,
    selectedAssignmentToReturn,
    setSelectedAssignmentToReturn,
    assignForm,
    setAssignForm,
    returnForm,
    setReturnForm,
    vehicleTechForm,
    setVehicleTechForm,
    invoiceForm,
    setInvoiceForm,
    vaultForm,
    setVaultForm,
    securityTokenResult,
    tokenWorkerId,
    setTokenWorkerId,
    tokenPurpose,
    setTokenPurpose,
    tokenValidateKey,
    setTokenValidateKey,
    tokenValidationStatus,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    handleCreateComputer,
    handleCreateAccessory,
    handleAssignComputer,
    handleReturnComputer,
    handleInstallVehicleTech,
    handleCreateInvoice,
    handleRegisterVaultFile,
    handleGenerateSecurityToken,
    handleValidateSecurityToken,
  };
}
