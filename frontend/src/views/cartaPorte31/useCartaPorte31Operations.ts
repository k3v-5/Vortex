import { useState } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import {
  CartaPorte31ComprobanteDto,
  CreateCartaPorteComprobanteDto,
  StampCartaPorte31Dto,
  CancelCartaPorte31Dto,
  AddCartaPorteLocationDto,
  AddCartaPorteStretchDto,
  AddCartaPorteGoodItemDto,
  CartaPorteLocationType,
  CartaPorteMessage,
} from './cartaPorte31Types';

interface UseCartaPorte31OperationsProps {
  activeCompanyId: number;
  selectedComprobante: CartaPorte31ComprobanteDto | null;
  setSelectedComprobante: (c: CartaPorte31ComprobanteDto | null) => void;
  loadData: () => Promise<void>;
  setMessage: (msg: CartaPorteMessage | null) => void;
  setLoading: (loading: boolean) => void;
  loading: boolean;
}

export function useCartaPorte31Operations({
  activeCompanyId,
  selectedComprobante,
  setSelectedComprobante,
  loadData,
  setMessage,
  setLoading,
  loading,
}: UseCartaPorte31OperationsProps) {
  const { user } = useAuth();

  const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
  const [showStampModal, setShowStampModal] = useState<boolean>(false);
  const [showCancelModal, setShowCancelModal] = useState<boolean>(false);
  const [showAddLocationModal, setShowAddLocationModal] = useState<boolean>(false);
  const [showAddStretchModal, setShowAddStretchModal] = useState<boolean>(false);
  const [showAddGoodModal, setShowAddGoodModal] = useState<boolean>(false);

  const [createForm, setCreateForm] = useState<CreateCartaPorteComprobanteDto>({
    companyId: activeCompanyId,
    tipoComprobante: 'I',
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    customerId: 0,
    customerRfc: '',
    customerLegalName: '',
    originLocationCode: '',
    originLocationName: '',
    destinationLocationCode: '',
    destinationLocationName: '',
    totalDistanceKm: 0,
    totalWeightKg: 0,
    totalGrossVehicleWeightKg: 0,
    isInternationalTransport: false,
    customsRegimeSat: null,
    hasReverseLogistics: false,
    tractorUnitId: 0,
    tractorUnitCode: '',
    tractorLicensePlate: '',
    sctPermitNumber: '',
    sctPermitType: '',
    vehicleConfigurationSat: 'T3S2',
    trailer1Id: 0,
    trailer1Code: '',
    trailer1LicensePlate: '',
    trailer1SubtypeSat: 'CTR001',
    trailer2Id: null,
    trailer2Code: null,
    trailer2LicensePlate: null,
    trailer2SubtypeSat: null,
    driverEmployeeId: 0,
    driverFullName: '',
    driverRfc: '',
    driverFederalLicense: '',
    civilLiabilityInsurer: '',
    civilLiabilityPolicyNumber: '',
    environmentalInsurer: null,
    environmentalPolicyNumber: null,
    cargoInsurer: '',
    cargoPolicyNumber: '',
    subtotal: 0,
    currency: 'MXN',
    notes: '',
    createdByUser: user?.fullName || user?.username || '',
  });

  const [stampForm, setStampForm] = useState<StampCartaPorte31Dto>({
    id: 0,
    pacUsernameOrApiKey: '',
    stampedByUser: user?.fullName || user?.username || '',
  });

  const [cancelForm, setCancelForm] = useState<CancelCartaPorte31Dto>({
    id: 0,
    cancellationReasonCode: '',
    replacementUuid: null,
    cancelledByUser: user?.fullName || user?.username || '',
    notes: '',
  });

  const [locationForm, setLocationForm] = useState<AddCartaPorteLocationDto>({
    cartaPorteComprobanteId: 0,
    locationType: 'DestinoIntermedio' as CartaPorteLocationType,
    sequenceNumber: 0,
    locationIdSat: 'DE000001',
    locationName: '',
    rfcRemitenteDestinatario: '',
    nombreRemitenteDestinatario: '',
    scheduledDateUtc: new Date(Date.now() + 86400000).toISOString(),
    postalCode: '',
    state: '',
    city: '',
    municipality: '',
    colony: '',
    streetAddress: '',
    distanceKmFromPrevious: 0,
    latitude: 22.1565,
    longitude: -100.9855,
  });

  const [stretchForm, setStretchForm] = useState<AddCartaPorteStretchDto>({
    cartaPorteComprobanteId: 0,
    stretchOrder: 1,
    originLocationName: '',
    destinationLocationName: '',
    distanceKm: 0,
    isFederalJurisdiction: true,
    highwayCode: '',
    estimatedTravelTimeMinutes: 0,
    isHazardousMaterialRoute: false,
    isCriticalSecurityRoute: false,
    hasTollBooths: true,
    tollsCount: 0,
    expectedTollCostMxn: 0,
  });

  const [goodForm, setGoodForm] = useState<AddCartaPorteGoodItemDto>({
    cartaPorteComprobanteId: 0,
    satProductServiceCode: '50202200',
    description: '',
    quantity: 0,
    satUnitCode: 'H87',
    unitOfMeasure: 'Pieza',
    weightKg: 0,
    volumeM3: 55,
    packagingTypeSat: 'PX',
    isHazardousMaterial: false,
    hazMatCode: null,
    hazMatPackagingGroup: null,
    estimatedValueMxn: 0,
    customsPedimentoNumber: null,
    sectorCofepris: null,
    originLocationIdSat: '',
    destinationLocationIdSat: '',
  });

  const handleCreateComprobante = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setLoading(true);
    try {
      const created = await api.createCartaPorte31Comprobante({
        ...createForm,
        companyId: activeCompanyId,
      });
      setMessage({ text: `Comprobante ${created.folio} creado exitosamente con IdCCP ${created.idCCP}`, type: 'success' });
      setShowCreateModal(false);
      await loadData();
      setSelectedComprobante(created);
    } catch (err: any) {
      setMessage({ text: `Error al crear comprobante: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleValidateForStamping = async (id: number) => {
    setLoading(true);
    try {
      const validated = await api.validateCartaPorte31ForStamping(id);
      setMessage({ text: `Comprobante ${validated.folio} validado exitosamente. Listo para timbrar con PAC.`, type: 'success' });
      await loadData();
    } catch (err: any) {
      setMessage({ text: `Fallo de validación SAT: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleStampWithPac = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setLoading(true);
    try {
      const stamped = await api.stampCartaPorte31WithPac(stampForm.id, stampForm);
      setMessage({ text: `Comprobante ${stamped.folio} timbrado con éxito. UUID: ${stamped.pacUuid}`, type: 'success' });
      setShowStampModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: `Error al timbrar con PAC: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCancelCartaPorte = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setLoading(true);
    try {
      const cancelled = await api.cancelCartaPorte31(cancelForm.id, cancelForm);
      setMessage({ text: `Comprobante ${cancelled.folio} cancelado exitosamente ante el SAT. Acuse Fiscal registrado.`, type: 'success' });
      setShowCancelModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: `Error al cancelar comprobante: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAddLocation = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedComprobante) return;
    setLoading(true);
    try {
      await api.addCartaPorte31Location(selectedComprobante.id, {
        ...locationForm,
        cartaPorteComprobanteId: selectedComprobante.id,
      });
      setMessage({ text: `Ubicación ${locationForm.locationName} agregada a la ruta exitosamente.`, type: 'success' });
      setShowAddLocationModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: `Error al agregar ubicación: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteLocation = async (locationId: number) => {
    if (!(await vortexConfirm('¿Desea eliminar esta ubicación de la ruta?', { tone: 'danger' }))) return;
    setLoading(true);
    try {
      await api.deleteCartaPorte31Location(locationId);
      setMessage({ text: 'Ubicación eliminada exitosamente.', type: 'success' });
      await loadData();
    } catch (err: any) {
      setMessage({ text: `Error al eliminar ubicación: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAddStretch = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedComprobante) return;
    setLoading(true);
    try {
      await api.addCartaPorte31Stretch(selectedComprobante.id, {
        ...stretchForm,
        cartaPorteComprobanteId: selectedComprobante.id,
      });
      setMessage({ text: `Tramo carretero agregado exitosamente (${stretchForm.distanceKm} km).`, type: 'success' });
      setShowAddStretchModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: `Error al agregar tramo: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteStretch = async (stretchId: number) => {
    if (!(await vortexConfirm('¿Desea eliminar este tramo de la ruta?', { tone: 'danger' }))) return;
    setLoading(true);
    try {
      await api.deleteCartaPorte31Stretch(stretchId);
      setMessage({ text: 'Tramo carretero eliminado.', type: 'success' });
      await loadData();
    } catch (err: any) {
      setMessage({ text: `Error al eliminar tramo: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAddGood = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedComprobante) return;
    setLoading(true);
    try {
      await api.addCartaPorte31GoodItem(selectedComprobante.id, {
        ...goodForm,
        cartaPorteComprobanteId: selectedComprobante.id,
      });
      setMessage({ text: `Mercancía ${goodForm.description} agregada al complemento SAT.`, type: 'success' });
      setShowAddGoodModal(false);
      await loadData();
    } catch (err: any) {
      setMessage({ text: `Error al agregar mercancía: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteGood = async (goodId: number) => {
    if (!(await vortexConfirm('¿Desea eliminar esta mercancía del comprobante?', { tone: 'danger' }))) return;
    setLoading(true);
    try {
      await api.deleteCartaPorte31GoodItem(goodId);
      setMessage({ text: 'Mercancía eliminada.', type: 'success' });
      await loadData();
    } catch (err: any) {
      setMessage({ text: `Error al eliminar mercancía: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  return {
    showCreateModal,
    setShowCreateModal,
    showStampModal,
    setShowStampModal,
    showCancelModal,
    setShowCancelModal,
    showAddLocationModal,
    setShowAddLocationModal,
    showAddStretchModal,
    setShowAddStretchModal,
    showAddGoodModal,
    setShowAddGoodModal,
    createForm,
    setCreateForm,
    stampForm,
    setStampForm,
    cancelForm,
    setCancelForm,
    locationForm,
    setLocationForm,
    stretchForm,
    setStretchForm,
    goodForm,
    setGoodForm,
    handleCreateComprobante,
    handleValidateForStamping,
    handleStampWithPac,
    handleCancelCartaPorte,
    handleAddLocation,
    handleDeleteLocation,
    handleAddStretch,
    handleDeleteStretch,
    handleAddGood,
    handleDeleteGood,
    loading,
  };
}
