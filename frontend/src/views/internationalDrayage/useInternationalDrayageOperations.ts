import { useState } from 'react';
import { api } from '../../api/client';
import type {
  DrayageTransferTripDto,
  CreateDrayageTransferTripDto,
  UpdateDrayageTransferTripStatusDto,
  CreateInterchangeContractTirDto,
  CreateCustomsPedimentoRegistrationDto,
  CreateCrossBorderBridgeTollRecordDto,
  GenerateInternationalInvoiceDto
} from '../../types/modular-engine';

export function useInternationalDrayageOperations(
  loadData: () => void,
  setError: (err: string | null) => void,
  setSuccessMessage: (msg: string | null) => void
) {
  const [isTripModalOpen, setIsTripModalOpen] = useState(false);
  const [isStatusModalOpen, setIsStatusModalOpen] = useState(false);
  const [isTirModalOpen, setIsTirModalOpen] = useState(false);
  const [isPedimentoModalOpen, setIsPedimentoModalOpen] = useState(false);
  const [isTollModalOpen, setIsTollModalOpen] = useState(false);
  const [isInvoiceModalOpen, setIsInvoiceModalOpen] = useState(false);

  const [selectedTrip, setSelectedTrip] = useState<DrayageTransferTripDto | null>(null);

  const [newTrip, setNewTrip] = useState<CreateDrayageTransferTripDto>({
    transferType: 'EXPORTACION',
    requestor: '',
    transferDateUtc: new Date().toISOString(),
    cargoType: 'CARGADA',
    trailerEconomicNumber: '',
    trailerLine: 'SWIFT',
    tractorEconomicNumber: '',
    driverFullName: '',
    isCompanyOwnedUnit: true,
    customerId: 0,
    customerName: '',
    originFacilityName: '',
    destinationFacilityName: '',
    customsBrokerName: '',
    customsBrokerPatent: '3450',
    customsPort: '',
    internationalBridgeName: '',
    rateAmount: 0,
    currency: 'USD',
    exchangeRate: 18.50,
    crossBorderBridgeTollAmountUsd: 0,
    dodaBarcodeSat: '',
    cbpAceManifestNumber: '',
    inBondNumber: '',
    notes: ''
  });

  const [statusUpdate, setStatusUpdate] = useState<UpdateDrayageTransferTripStatusDto>({
    newStatus: '',
    reason: '',
    dodaBarcodeSat: '',
    cbpAceManifestNumber: ''
  });

  const [newTir, setNewTir] = useState<CreateInterchangeContractTirDto>({
    interchangeType: 'RECEPCION',
    boxOwnerName: '',
    trailerEconomicNumber: '',
    boxType: 'SECA_53',
    tractorEconomicNumber: '',
    driverFullName: '',
    interchangeDateTimeUtc: new Date().toISOString(),
    interchangeYardLocation: '',
    ctpatSecuritySealNumber1: '',
    physicalConditionAssessment: 'BUENO',
    hasDamagesReported: false,
    damagesDescription: '',
    damagesEstimatedRepairCostUsd: 0,
    tiresWearCondition: '',
    freeDaysAllowed: 0,
    dailyDemurrageChargeUsd: 0,
    demurrageDaysIncurred: 0,
    inspectorFullName: '',
    receiverSignatureName: '',
    notes: ''
  });

  const [newPedimento, setNewPedimento] = useState<CreateCustomsPedimentoRegistrationDto>({
    pedimentoNumber: '',
    customsKey: 'A1',
    customsPortCode: '',
    customsBrokerPatent: '3450',
    commercialInvoiceNumber: '',
    commercialValueUsd: 0,
    exchangeRate: 18.50,
    importerExporterRfcOrTaxId: '',
    importerExporterName: '',
    tariffFractionCode: '',
    totalGrossWeightKg: 0,
    dodaGenerated: true,
    validationStatus: 'VALIDADO_SAT'
  });

  const [newToll, setNewToll] = useState<CreateCrossBorderBridgeTollRecordDto>({
    bridgeName: '',
    crossingDirection: '',
    crossingDateTimeUtc: new Date().toISOString(),
    transponderTagNumber: '',
    axlesCount: 0,
    tollCostUsd: 0,
    exchangeRate: 18.50,
    paymentMethod: 'TAG_PREPAGO',
    ticketReceiptNumber: ''
  });

  const [newInvoice, setNewInvoice] = useState<GenerateInternationalInvoiceDto>({
    drayageTransferTripId: 0,
    customerId: 0,
    customerName: '',
    customerRfcOrTaxId: '',
    currency: 'USD',
    exchangeRate: 18.50,
    baseRateUsd: 0,
    isInternationalExportShuttle: true,
    applicableVatRate: 0.00
  });

  const handleCreateTrip = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createDrayageTransferTrip(newTrip);
      setSuccessMessage('Movimiento transfer creado exitosamente.');
      setIsTripModalOpen(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al crear movimiento transfer.');
    }
  };

  const handleUpdateStatus = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTrip) return;
    try {
      await api.updateDrayageTransferTripStatus(selectedTrip.id, statusUpdate);
      setSuccessMessage(`Estatus del viaje transfer ${selectedTrip.folio} actualizado a ${statusUpdate.newStatus}.`);
      setIsStatusModalOpen(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al actualizar estatus de viaje.');
    }
  };

  const handleCreateTir = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createInterchangeContractTir(newTir);
      setSuccessMessage('Convenio de intercambio TIR registrado exitosamente.');
      setIsTirModalOpen(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar intercambio TIR.');
    }
  };

  const handleCreatePedimento = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createCustomsPedimento(newPedimento);
      setSuccessMessage('Pedimento aduanal registrado exitosamente.');
      setIsPedimentoModalOpen(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar pedimento aduanal.');
    }
  };

  const handleRegisterToll = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerCrossBorderBridgeToll(newToll);
      setSuccessMessage('Peaje de puente internacional registrado exitosamente.');
      setIsTollModalOpen(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar peaje de puente.');
    }
  };

  const handleGenerateInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.generateInternationalFreightInvoice(newInvoice);
      setSuccessMessage('Factura de flete internacional (0% IVA Art. 29 LIVA) timbrada exitosamente.');
      setIsInvoiceModalOpen(false);
      loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al generar factura internacional.');
    }
  };

  return {
    isTripModalOpen,
    setIsTripModalOpen,
    isStatusModalOpen,
    setIsStatusModalOpen,
    isTirModalOpen,
    setIsTirModalOpen,
    isPedimentoModalOpen,
    setIsPedimentoModalOpen,
    isTollModalOpen,
    setIsTollModalOpen,
    isInvoiceModalOpen,
    setIsInvoiceModalOpen,
    selectedTrip,
    setSelectedTrip,
    newTrip,
    setNewTrip,
    statusUpdate,
    setStatusUpdate,
    newTir,
    setNewTir,
    newPedimento,
    setNewPedimento,
    newToll,
    setNewToll,
    newInvoice,
    setNewInvoice,
    handleCreateTrip,
    handleUpdateStatus,
    handleCreateTir,
    handleCreatePedimento,
    handleRegisterToll,
    handleGenerateInvoice
  };
}
