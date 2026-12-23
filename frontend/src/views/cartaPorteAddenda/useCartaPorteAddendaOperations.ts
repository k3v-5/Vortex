import { useState, useEffect } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import {
  CartaPorteDocumentDto,
  CreateCartaPorteDocumentDto,
  AddCargoItemDto,
  AddLocationStopDto,
  AttachCorporateAddendaDto,
  CancelCartaPorteDto,
  ValidateThirdPartyCartaPorteDto,
  MassDownloadRequestDto,
  MassDownloadPackageDto,
} from '../../types/modular-engine';

interface UseCartaPorteAddendaOperationsProps {
  companyId: number;
  selectedDocument: CartaPorteDocumentDto | null;
  setSelectedDocument: (doc: CartaPorteDocumentDto | null) => void;
  loadData: () => Promise<void>;
  userName?: string;
}

export const useCartaPorteAddendaOperations = ({
  companyId,
  selectedDocument,
  setSelectedDocument,
  loadData,
  userName = '',
}: UseCartaPorteAddendaOperationsProps) => {
  const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
  const [showAddCargoModal, setShowAddCargoModal] = useState<boolean>(false);
  const [showAddStopModal, setShowAddStopModal] = useState<boolean>(false);
  const [showAddendaModal, setShowAddendaModal] = useState<boolean>(false);
  const [showCancelModal, setShowCancelModal] = useState<boolean>(false);
  const [showValidateModal, setShowValidateModal] = useState<boolean>(false);
  const [showDownloadModal, setShowDownloadModal] = useState<boolean>(false);
  const [downloadResult, setDownloadResult] = useState<MassDownloadPackageDto | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [newDocForm, setNewDocForm] = useState<CreateCartaPorteDocumentDto>({
    companyId,
    series: 'CP',
    folio: '',
    cfdiType: 'Ingreso',
    isInternationalTransport: false,
    totalDistanceCoveredKm: 0,
    vehicleConfigurationCode: 'T3S2',
    vehicleLicensePlate: '',
    trailerLicensePlate: '',
    driverFullName: '',
    driverRfc: '',
    driverLicenseNumber: '',
    customerBusinessName: '',
    customerRfc: '',
    totalFreightAmount: 0,
    notes: '',
  });

  const [newCargoForm, setNewCargoForm] = useState<AddCargoItemDto>({
    cartaPorteDocumentId: 0,
    satProductServiceCode: '30101704',
    stccCode: '',
    description: '',
    quantity: 0,
    satUnitCode: 'KGM',
    unitMeasurementDescription: '',
    weightInKg: 0,
    isHazardousMaterial: false,
    hazardousMaterialKey: '',
    packagingTypeKey: '',
    customsTariffFraction: '',
    currency: 'MXN',
    estimatedCommercialValue: 0,
  });

  const [newStopForm, setNewStopForm] = useState<AddLocationStopDto>({
    cartaPorteDocumentId: 0,
    locationType: '',
    sequenceOrder: 1,
    locationIdSat: 'OR000001',
    senderReceiverRfc: '',
    senderReceiverName: '',
    estimatedDepartureArrivalUtc: new Date().toISOString(),
    distanceCoveredKm: 0,
    streetAddress: '',
    exteriorNumber: '',
    neighborhoodColonia: '',
    postalCode: '',
    municipalityCity: '',
    stateCodeSat: 'NLE',
    countryCodeSat: 'MEX',
  });

  const [addendaForm, setAddendaForm] = useState<AttachCorporateAddendaDto>({
    cartaPorteDocumentId: 0,
    addendaType: 'TerniumSteel',
    customerIdentifier: '',
    vendorNumber: '',
    purchaseOrderNumber: '',
    deliveryRemisionNumber: '',
    distributionCenterCedis: '',
    destinationStoreCode: '',
  });

  const [cancelForm, setCancelForm] = useState<CancelCartaPorteDto>({
    cartaPorteDocumentId: 0,
    cancellationReasonCode: '',
    replacementUuid: '',
    cancelledBy: '',
  });

  const [thirdPartyForm, setThirdPartyForm] = useState<ValidateThirdPartyCartaPorteDto>({
    companyId,
    providerRfc: '',
    providerBusinessName: '',
    satUuid: '',
    idCCP: '',
    stampedDate: new Date().toISOString(),
    subtotalFreight: 0,
    vatTransferred16: 0,
    vatRetained4: 0,
  });

  const [downloadForm, setDownloadForm] = useState<MassDownloadRequestDto>({
    companyId,
    startDateUtc: new Date(new Date().setDate(new Date().getDate() - 30)).toISOString(),
    endDateUtc: new Date().toISOString(),
  });

  useEffect(() => {
    setNewDocForm((prev) => ({ ...prev, companyId }));
    setThirdPartyForm((prev) => ({ ...prev, companyId }));
    setDownloadForm((prev) => ({ ...prev, companyId }));
  }, [companyId]);

  const handleCreateDocument = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      const created = await api.createCartaPorteDocument({
        ...newDocForm,
        companyId,
      });
      setShowCreateModal(false);
      setSelectedDocument(created);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al generar Carta Porte: ${err.message || 'Datos incompletos'}`);
    }
  };

  const handleAddCargo = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedDocument) return;
    try {
      await api.addCartaPorteCargoItem(selectedDocument.id, {
        ...newCargoForm,
        cartaPorteDocumentId: selectedDocument.id,
      });
      setShowAddCargoModal(false);
      const updated = await api.getCartaPorteById(selectedDocument.id);
      setSelectedDocument(updated);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al agregar mercancía: ${err.message}`);
    }
  };

  const handleAddStop = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedDocument) return;
    try {
      await api.addCartaPorteLocationStop(selectedDocument.id, {
        ...newStopForm,
        cartaPorteDocumentId: selectedDocument.id,
      });
      setShowAddStopModal(false);
      const updated = await api.getCartaPorteById(selectedDocument.id);
      setSelectedDocument(updated);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al registrar ubicación: ${err.message}`);
    }
  };

  const handleAttachAddenda = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedDocument) return;
    try {
      await api.attachCorporateAddenda(selectedDocument.id, {
        ...addendaForm,
        cartaPorteDocumentId: selectedDocument.id,
      });
      setShowAddendaModal(false);
      const updated = await api.getCartaPorteById(selectedDocument.id);
      setSelectedDocument(updated);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al inyectar addenda: ${err.message}`);
    }
  };

  const handleStamp = async (docId: number) => {
    if (!(await vortexConfirm('¿Confirma el timbrado fiscal ante el PAC EDICOM con Complemento Carta Porte 3.1?'))) return;
    try {
      const stamped = await api.stampCartaPorte(docId, {
        cartaPorteDocumentId: docId,
        pacProvider: 'EDICOM / SAT PAC',
      });
      setSelectedDocument(stamped);
      await loadData();
      setSuccessMessage(`¡Timbrado exitoso! UUID SAT: ${stamped.satUuid}`);
    } catch (err: any) {
      setActionError(`Fallo de timbrado: ${err.message}`);
    }
  };

  const handleCancel = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedDocument) return;
    try {
      const cancelled = await api.cancelCartaPorte(selectedDocument.id, {
        ...cancelForm,
        cartaPorteDocumentId: selectedDocument.id,
      });
      setShowCancelModal(false);
      setSelectedDocument(cancelled);
      await loadData();
      setSuccessMessage('Carta Porte cancelada exitosamente ante el SAT.');
    } catch (err: any) {
      setActionError(`Error de cancelación: ${err.message}`);
    }
  };

  const handleValidateThirdParty = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      await api.validateThirdPartyCartaPorte({
        ...thirdPartyForm,
        companyId,
      });
      setShowValidateModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al validar Carta Porte de proveedor: ${err.message}`);
    }
  };

  const handleApproveThirdParty = async (valId: number) => {
    try {
      await api.approveThirdPartyCartaPorte(valId, userName);
      await loadData();
      setSuccessMessage('Carta Porte autorizada para pago en CxP.');
    } catch (err: any) {
      setActionError(`Error: ${err.message}`);
    }
  };

  const handleMassDownload = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      const res = await api.generateMassDownloadPackage({
        ...downloadForm,
        companyId,
      });
      setDownloadResult(res);
    } catch (err: any) {
      setActionError(`Error al generar paquete de descarga: ${err.message}`);
    }
  };

  return {
    actionError,
    setActionError,
    successMessage,
    setSuccessMessage,
    showCreateModal,
    setShowCreateModal,
    showAddCargoModal,
    setShowAddCargoModal,
    showAddStopModal,
    setShowAddStopModal,
    showAddendaModal,
    setShowAddendaModal,
    showCancelModal,
    setShowCancelModal,
    showValidateModal,
    setShowValidateModal,
    showDownloadModal,
    setShowDownloadModal,
    downloadResult,
    setDownloadResult,
    newDocForm,
    setNewDocForm,
    newCargoForm,
    setNewCargoForm,
    newStopForm,
    setNewStopForm,
    addendaForm,
    setAddendaForm,
    cancelForm,
    setCancelForm,
    thirdPartyForm,
    setThirdPartyForm,
    downloadForm,
    setDownloadForm,
    handleCreateDocument,
    handleAddCargo,
    handleAddStop,
    handleAttachAddenda,
    handleStamp,
    handleCancel,
    handleValidateThirdParty,
    handleApproveThirdParty,
    handleMassDownload,
  };
};
