import { useState, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  TicketFormState,
  CollectionFormState,
  MachineryFormState,
  FerryFormState,
  LandfillFormState,
  CofeprisFormState,
} from './types';

const initialTicketForm: TicketFormState = {
  ticketFolio: '',
  weighingType: 'VENTA_BASCULA',
  grossWeightKg: '',
  tareWeightKg: '',
  pricePerTon: '',
  clientBusinessName: '',
  vehiclePlates: '',
  driverName: '',
  productName: '',
  notes: '',
};

const initialCollectionForm: CollectionFormState = {
  collectionFolio: '',
  clientId: '',
  clientName: '',
  scheduledDate: new Date().toISOString().split('T')[0],
  collectionAddress: '',
  routeOrder: '',
  estimatedWeightKg: '',
  agreedAmount: '',
  assignedVehiclePlates: '',
  driverName: '',
  observation: '',
};

const initialMachineryForm: MachineryFormState = {
  economicNumber: '',
  machineryType: 'EXCAVADORA',
  brand: '',
  model: '',
  modelYear: '',
  serialVinNumber: '',
  currentHourMeter: '0',
  operatingCapacityTons: '20',
  assignedBaseLocation: '',
  hourlyRentalRate: '',
  notes: '',
};

const initialFerryForm: FerryFormState = {
  crossingFolio: '',
  ferryShippingLine: 'BAJA_FERRIES',
  routePath: '',
  vesselName: '',
  departureScheduledUtc: new Date().toISOString().split('T')[0],
  tractorPlates: '',
  trailerPlates: '',
  crossingFareAmount: '',
  bookingConfirmationCode: '',
  driverName: '',
};

const initialLandfillForm: LandfillFormState = {
  economicNumber: '',
  vehiclePlates: '',
  environmentalPermitNumber: '',
  landfillFacilityName: '',
  authorizedVolumeCapacityM3: '',
  maxGrossPayloadTons: '',
  permitExpirationDate: '',
  authorizedWasteCategory: '',
};

const initialCofeprisForm: CofeprisFormState = {
  shippingOrderId: '1',
  sectorCofeprisCode: '01',
  sectorDescription: 'Medicamentos y Fármacos Especializados',
  activeIngredientName: '',
  chemicalFormalName: '',
  sanitaryRegistrationFolio: '',
  vucemImportPermitFolio: '',
  casChemicalAbstractNumber: '',
  requiresColdChainMonitoring: true,
  targetTemperatureCelsius: '4.0',
  maxTemperatureToleranceCelsius: '2.0',
};

export function useIndustrialMachineryWeighingOperations(
  onSuccess: () => Promise<void>,
  setError?: (err: string | null) => void
) {
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [modalError, setModalError] = useState<string | null>(null);
  const clearModalError = () => setModalError(null);

  const [isNewTicketModalOpen, setIsNewTicketModalOpenState] = useState(false);
  const [isNewCollectionModalOpen, setIsNewCollectionModalOpenState] = useState(false);
  const [isNewMachineryModalOpen, setIsNewMachineryModalOpenState] = useState(false);
  const [isNewFerryModalOpen, setIsNewFerryModalOpen] = useState(false);
  const [isNewLandfillModalOpen, setIsNewLandfillModalOpen] = useState(false);
  const [isCofeprisModalOpen, setIsCofeprisModalOpen] = useState(false);

  const setIsNewTicketModalOpen = (open: boolean) => {
    setModalError(null);
    setIsNewTicketModalOpenState(open);
  };
  const setIsNewCollectionModalOpen = (open: boolean) => {
    setModalError(null);
    setIsNewCollectionModalOpenState(open);
  };
  const setIsNewMachineryModalOpen = (open: boolean) => {
    setModalError(null);
    setIsNewMachineryModalOpenState(open);
  };

  const [ticketForm, setTicketForm] = useState<TicketFormState>(initialTicketForm);
  const [collectionForm, setCollectionForm] = useState<CollectionFormState>(initialCollectionForm);
  const [machineryForm, setMachineryForm] = useState<MachineryFormState>(initialMachineryForm);
  const [ferryForm, setFerryForm] = useState<FerryFormState>(initialFerryForm);
  const [landfillForm, setLandfillForm] = useState<LandfillFormState>(initialLandfillForm);
  const [cofeprisForm, setCofeprisForm] = useState<CofeprisFormState>(initialCofeprisForm);

  const handleCreateTicket = useCallback(async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      const gross = parseFloat(ticketForm.grossWeightKg) || 0;
      const tare = parseFloat(ticketForm.tareWeightKg) || 0;
      const price = parseFloat(ticketForm.pricePerTon) || 0;

      await api.industrialMachineryWeighing.createWeighingTicket({
        ticketFolio: ticketForm.ticketFolio || `TCK-${Date.now().toString().slice(-6)}`,
        weighingType: ticketForm.weighingType,
        grossWeightKg: gross,
        tareWeightKg: tare,
        pricePerTon: price,
        clientBusinessName: ticketForm.clientBusinessName,
        vehiclePlates: ticketForm.vehiclePlates,
        driverName: ticketForm.driverName,
        productName: ticketForm.productName,
        notes: ticketForm.notes,
      });
      setIsNewTicketModalOpenState(false);
      setTicketForm(initialTicketForm);
      await onSuccess();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al registrar ticket.');
    } finally {
      setIsSubmitting(false);
    }
  }, [ticketForm, onSuccess]);

  const handleCreateCollection = useCallback(async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.industrialMachineryWeighing.createCollectionOrder({
        collectionFolio: collectionForm.collectionFolio || `REC-${Date.now().toString().slice(-6)}`,
        clientId: parseInt(collectionForm.clientId, 10) || 0,
        clientName: collectionForm.clientName,
        scheduledDate: collectionForm.scheduledDate,
        collectionAddress: collectionForm.collectionAddress,
        routeOrder: parseInt(collectionForm.routeOrder, 10) || 0,
        estimatedWeightKg: parseFloat(collectionForm.estimatedWeightKg) || 0,
        agreedAmount: parseFloat(collectionForm.agreedAmount) || 0,
        assignedVehiclePlates: collectionForm.assignedVehiclePlates,
        driverName: collectionForm.driverName,
        observation: collectionForm.observation,
      });
      setIsNewCollectionModalOpenState(false);
      setCollectionForm(initialCollectionForm);
      await onSuccess();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al registrar orden de recolección.');
    } finally {
      setIsSubmitting(false);
    }
  }, [collectionForm, onSuccess]);

  const handleRegisterMachinery = useCallback(async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.industrialMachineryWeighing.registerMachineryUnit({
        economicNumber: machineryForm.economicNumber,
        machineryType: machineryForm.machineryType,
        brand: machineryForm.brand,
        model: machineryForm.model,
        modelYear: parseInt(machineryForm.modelYear, 10) || 0,
        serialVinNumber: machineryForm.serialVinNumber,
        currentHourMeter: parseFloat(machineryForm.currentHourMeter) || 0,
        operatingCapacityTons: parseFloat(machineryForm.operatingCapacityTons) || 0,
        assignedBaseLocation: machineryForm.assignedBaseLocation,
        hourlyRentalRate: parseFloat(machineryForm.hourlyRentalRate) || 0,
        notes: machineryForm.notes,
      });
      setIsNewMachineryModalOpenState(false);
      setMachineryForm(initialMachineryForm);
      await onSuccess();
    } catch (err) {
      setModalError(err instanceof Error ? err.message : 'Error al registrar maquinaria.');
    } finally {
      setIsSubmitting(false);
    }
  }, [machineryForm, onSuccess]);

  const handleRegisterFerry = useCallback(async () => {
    try {
      await api.industrialMachineryWeighing.registerFerryCrossing({
        crossingFolio: ferryForm.crossingFolio || `FRY-${Date.now().toString().slice(-6)}`,
        ferryShippingLine: ferryForm.ferryShippingLine,
        routePath: ferryForm.routePath,
        vesselName: ferryForm.vesselName,
        departureScheduledUtc: ferryForm.departureScheduledUtc,
        tractorPlates: ferryForm.tractorPlates,
        trailerPlates: ferryForm.trailerPlates,
        crossingFareAmount: parseFloat(ferryForm.crossingFareAmount) || 0,
        bookingConfirmationCode: ferryForm.bookingConfirmationCode || `RES-${Date.now().toString().slice(-5)}`,
        driverName: ferryForm.driverName,
      });
      setIsNewFerryModalOpen(false);
      setFerryForm(initialFerryForm);
      await onSuccess();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar cruce de ferri.');
    }
  }, [ferryForm, onSuccess, setError]);

  const handleRegisterLandfill = useCallback(async () => {
    try {
      await api.industrialMachineryWeighing.registerLandfillUnit({
        economicNumber: landfillForm.economicNumber,
        vehiclePlates: landfillForm.vehiclePlates,
        environmentalPermitNumber: landfillForm.environmentalPermitNumber,
        landfillFacilityName: landfillForm.landfillFacilityName,
        authorizedVolumeCapacityM3: parseFloat(landfillForm.authorizedVolumeCapacityM3) || 0,
        maxGrossPayloadTons: parseFloat(landfillForm.maxGrossPayloadTons) || 0,
        permitExpirationDate: landfillForm.permitExpirationDate,
        authorizedWasteCategory: landfillForm.authorizedWasteCategory,
        hasTarpCoverVerification: true,
      });
      setIsNewLandfillModalOpen(false);
      setLandfillForm(initialLandfillForm);
      await onSuccess();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar unidad de relleno.');
    }
  }, [landfillForm, onSuccess, setError]);

  const handleSetCofepris = useCallback(async () => {
    try {
      await api.industrialMachineryWeighing.setCofeprisProfile({
        shippingOrderId: parseInt(cofeprisForm.shippingOrderId, 10) || 0,
        sectorCofeprisCode: cofeprisForm.sectorCofeprisCode,
        sectorDescription: cofeprisForm.sectorDescription,
        activeIngredientName: cofeprisForm.activeIngredientName,
        chemicalFormalName: cofeprisForm.chemicalFormalName,
        sanitaryRegistrationFolio: cofeprisForm.sanitaryRegistrationFolio,
        vucemImportPermitFolio: cofeprisForm.vucemImportPermitFolio,
        casChemicalAbstractNumber: cofeprisForm.casChemicalAbstractNumber,
        requiresColdChainMonitoring: cofeprisForm.requiresColdChainMonitoring,
        targetTemperatureCelsius: parseFloat(cofeprisForm.targetTemperatureCelsius) || undefined,
        maxTemperatureToleranceCelsius: parseFloat(cofeprisForm.maxTemperatureToleranceCelsius) || undefined,
      });
      setIsCofeprisModalOpen(false);
      setCofeprisForm(initialCofeprisForm);
      await onSuccess();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar perfil COFEPRIS.');
    }
  }, [cofeprisForm, onSuccess, setError]);

  return {
    isSubmitting,
    modalError,
    clearModalError,
    isNewTicketModalOpen,
    setIsNewTicketModalOpen,
    isNewCollectionModalOpen,
    setIsNewCollectionModalOpen,
    isNewMachineryModalOpen,
    setIsNewMachineryModalOpen,
    isNewFerryModalOpen,
    setIsNewFerryModalOpen,
    isNewLandfillModalOpen,
    setIsNewLandfillModalOpen,
    isCofeprisModalOpen,
    setIsCofeprisModalOpen,
    ticketForm,
    setTicketForm,
    collectionForm,
    setCollectionForm,
    machineryForm,
    setMachineryForm,
    ferryForm,
    setFerryForm,
    landfillForm,
    setLandfillForm,
    cofeprisForm,
    setCofeprisForm,
    handleCreateTicket,
    handleCreateCollection,
    handleRegisterMachinery,
    handleRegisterFerry,
    handleRegisterLandfill,
    handleSetCofepris,
  };
}
