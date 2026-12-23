import { useState } from 'react';
import { api } from '../../api/client';
import type {
  CfdiCartaPorteDocumentDto,
  CartaPortePrintPayload,
  CreateCfdiCartaPorteRequest,
  CancelCartaPorteFiscalRequest,
  CreateInstructionLetterRequest,
  CreateTransitDamageRecordRequest,
} from '../../types/modular-engine';

export function useCfdiCartaPorteOperations(
  companyId: number,
  reloadData: () => Promise<void>,
  setError?: (err: string | null) => void
) {
  const [selectedDoc, setSelectedDoc] = useState<CfdiCartaPorteDocumentDto | null>(null);
  const [printPayload, setPrintPayload] = useState<CartaPortePrintPayload | null>(null);
  const [actionLoading, setActionLoading] = useState(false);

  const [isNewDocModalOpen, setIsNewDocModalOpen] = useState(false);
  const [isCancelModalOpen, setIsCancelModalOpen] = useState(false);
  const [isPrintModalOpen, setIsPrintModalOpen] = useState(false);
  const [isNewInstructionModalOpen, setIsNewInstructionModalOpen] = useState(false);
  const [isNewDamageModalOpen, setIsNewDamageModalOpen] = useState(false);

  const [selectedBrowserKey, setSelectedBrowserKey] = useState('brw-cartas-porte');
  const [selectedLookupKey, setSelectedLookupKey] = useState('pick-carta-porte');
  const [selectedLookupItem, setSelectedLookupItem] = useState<{ id: string | number; description: string } | null>(null);

  const [newDocForm, setNewDocForm] = useState<CreateCfdiCartaPorteRequest>({
    companyId,
    series: 'CP',
    folio: '',
    ccpVersion: '3.1',
    documentType: 'Ingreso',
    tripReferenceFolio: '',
    economicNumber: '',
    vehiclePlates: '',
    operatorName: '',
    operatorTaxId: '',
    clientName: '',
    clientTaxId: '',
    totalDistanceKm: 0,
    totalGrossWeightKg: 0,
    subtotalAmount: 0,
    taxIvaAmount: 0,
    taxRetainedAmount: 0,
    totalAmount: 0,
    notes: '',
    locations: [
      {
        locationType: 'ORIGEN',
        sequenceOrder: 1,
        locationCodeIdSat: 'OR000001',
        taxIdRfc: '',
        nameOrBusinessName: '',
        estimatedDateTimeUtc: new Date(),
        distanceTraveledKm: 0,
        street: '',
        exteriorNumber: '',
        colonyName: '',
        municipalityName: '',
        stateCode: '',
        countryCode: 'MEX',
        postalCode: '',
      },
      {
        locationType: 'DESTINO',
        sequenceOrder: 2,
        locationCodeIdSat: 'DE000001',
        taxIdRfc: '',
        nameOrBusinessName: '',
        estimatedDateTimeUtc: new Date(Date.now() + 86400000),
        distanceTraveledKm: 0,
        street: '',
        exteriorNumber: '',
        colonyName: '',
        municipalityName: '',
        stateCode: '',
        countryCode: 'MEX',
        postalCode: '',
      },
    ],
    merchandises: [
      {
        satProductCode: '78101802',
        description: '',
        quantity: 1,
        satUnitCode: 'H87',
        weightInKg: 0,
        declaredValueAmount: 0,
        currencyCode: 'MXN',
        isHazardousMaterial: false,
      },
    ],
    federalTransport: {
      sctPermitType: 'TPAF01',
      sctPermitNumber: '',
      vehicleConfigurationSat: 'T3S2',
      licensePlates: '',
      modelYear: 2024,
      grossVehicleWeightTons: 0,
      trailer1SubtypeSat: 'CTR001',
      trailer1Plates: '',
    },
    insurance: {
      civilLiabilityInsurer: '',
      civilLiabilityPolicyNumber: '',
      insuranceCoverageAmount: 0,
    },
  });

  const [cancelForm, setCancelForm] = useState<CancelCartaPorteFiscalRequest>({
    companyId,
    cartaPorteId: 0,
    cancellationReasonCode: '02',
    substitutionSatUuid: '',
    requestedByUserName: '',
    justificationComments: '',
  });

  const [newInstructionForm, setNewInstructionForm] = useState<CreateInstructionLetterRequest>({
    companyId,
    instructionFolio: '',
    clientName: '',
    commodityType: '',
    handlingInstructions: '',
    temperatureRangeRequirements: '',
    authorizedRouteCorridor: '',
    requiresArmedEscort: false,
  });

  const [newDamageForm, setNewDamageForm] = useState<CreateTransitDamageRecordRequest>({
    companyId,
    damageFolio: '',
    economicNumber: '',
    vehicleVin: '',
    clientName: '',
    routeCorridor: '',
    damageOriginCategory: 'Tránsito',
    damageCodeVw: 'D-101',
    damageDescription: '',
    severityLevel: 'Leve',
    estimatedRepairCost: 0,
    claimStatus: 'En Investigación',
    insuranceClaimNumber: '',
    reportedByOperator: '',
    comments: '',
  });

  const handleStamp = async (doc: CfdiCartaPorteDocumentDto) => {
    setActionLoading(true);
    try {
      await api.cfdiCartaPorte.stampDocument(doc.id, companyId);
      await reloadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al timbrar Carta Porte';
      setError?.(msg);
    } finally {
      setActionLoading(false);
    }
  };

  const handleOpenCancel = (doc: CfdiCartaPorteDocumentDto) => {
    setSelectedDoc(doc);
    setCancelForm((prev) => ({
      ...prev,
      cartaPorteId: doc.id,
      companyId,
    }));
    setIsCancelModalOpen(true);
  };

  const handleConfirmCancel = async () => {
    if (!cancelForm.cartaPorteId) return;
    setActionLoading(true);
    try {
      await api.cfdiCartaPorte.cancelDocument(cancelForm);
      setIsCancelModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cancelar Carta Porte';
      setError?.(msg);
    } finally {
      setActionLoading(false);
    }
  };

  const handlePrint = async (doc: CfdiCartaPorteDocumentDto) => {
    setSelectedDoc(doc);
    setActionLoading(true);
    try {
      const payload = await api.cfdiCartaPorte.getPrintablePayload(doc.id, companyId);
      setPrintPayload(payload);
      setIsPrintModalOpen(true);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al obtener representación imprimible';
      setError?.(msg);
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateDocument = async () => {
    if (!newDocForm.folio) return;
    setActionLoading(true);
    try {
      await api.cfdiCartaPorte.createDocument({ ...newDocForm, companyId });
      setIsNewDocModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear documento';
      setError?.(msg);
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateInstruction = async () => {
    if (!newInstructionForm.instructionFolio || !newInstructionForm.clientName) return;
    setActionLoading(true);
    try {
      await api.cfdiCartaPorte.createInstructionLetter({ ...newInstructionForm, companyId });
      setIsNewInstructionModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear carta de instrucción';
      setError?.(msg);
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateDamage = async () => {
    if (!newDamageForm.damageFolio || !newDamageForm.damageDescription) return;
    setActionLoading(true);
    try {
      await api.cfdiCartaPorte.createTransitDamageRecord({ ...newDamageForm, companyId });
      setIsNewDamageModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar siniestro';
      setError?.(msg);
    } finally {
      setActionLoading(false);
    }
  };

  return {
    selectedDoc,
    printPayload,
    actionLoading,
    isNewDocModalOpen,
    setIsNewDocModalOpen,
    isCancelModalOpen,
    setIsCancelModalOpen,
    isPrintModalOpen,
    setIsPrintModalOpen,
    isNewInstructionModalOpen,
    setIsNewInstructionModalOpen,
    isNewDamageModalOpen,
    setIsNewDamageModalOpen,
    selectedBrowserKey,
    setSelectedBrowserKey,
    selectedLookupKey,
    setSelectedLookupKey,
    selectedLookupItem,
    setSelectedLookupItem,
    newDocForm,
    setNewDocForm,
    cancelForm,
    setCancelForm,
    newInstructionForm,
    setNewInstructionForm,
    newDamageForm,
    setNewDamageForm,
    handleStamp,
    handleOpenCancel,
    handleConfirmCancel,
    handlePrint,
    handleCreateDocument,
    handleCreateInstruction,
    handleCreateDamage,
  };
}
