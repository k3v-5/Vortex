import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateAutomotiveDealerRequest,
  CreateDealerClientRelationshipRequest,
  DealerTransitUnitDto,
  RegisterDealerTransitUnitRequest,
  UpdateTransitStatusRequest,
} from '../../types/modular-engine';

export function useDealerTransitOperations(
  selectedCompanyId: number,
  loadData: () => Promise<void>,
  setError?: (err: string | null) => void
) {
  const [isDealerModalOpen, setIsDealerModalOpen] = useState<boolean>(false);
  const [isRelationshipModalOpen, setIsRelationshipModalOpen] = useState<boolean>(false);
  const [isTransitModalOpen, setIsTransitModalOpen] = useState<boolean>(false);
  const [isUpdateTransitModalOpen, setIsUpdateTransitModalOpen] = useState<boolean>(false);
  const [selectedTransitUnit, setSelectedTransitUnit] = useState<DealerTransitUnitDto | null>(null);

  const [dealerCode, setDealerCode] = useState<string>('');
  const [dealerName, setDealerName] = useState<string>('');
  const [dealerBrand, setDealerBrand] = useState<string>('');
  const [dealerSatLocation, setDealerSatLocation] = useState<string>('');
  const [dealerAddress, setDealerAddress] = useState<string>('');
  const [dealerState, setDealerState] = useState<string>('');
  const [dealerPostalCode, setDealerPostalCode] = useState<string>('');
  const [dealerContact, setDealerContact] = useState<string>('');
  const [dealerPhone, setDealerPhone] = useState<string>('');
  const [dealerEmail, setDealerEmail] = useState<string>('');
  const [dealerHasBay, setDealerHasBay] = useState<boolean>(true);
  const [dealerHours, setDealerHours] = useState<string>('');
  const [dealerNotes, setDealerNotes] = useState<string>('');

  const [relDealerId, setRelDealerId] = useState<number>(0);
  const [relClientId, setRelClientId] = useState<number>(0);
  const [relClientName, setRelClientName] = useState<string>('');
  const [relOriginLocation, setRelOriginLocation] = useState<string>('');
  const [relDestLocation, setRelDestLocation] = useState<string>('');
  const [relContractRef, setRelContractRef] = useState<string>('');
  const [relIsPreferred, setRelIsPreferred] = useState<boolean>(true);
  const [relNotes, setRelNotes] = useState<string>('');

  const [trnDealerId, setTrnDealerId] = useState<number>(0);
  const [trnOrderId, setTrnOrderId] = useState<number>(0);
  const [trnOrderFolio, setTrnOrderFolio] = useState<string>('');
  const [trnPlate, setTrnPlate] = useState<string>('');
  const [trnEco, setTrnEco] = useState<string>('');
  const [trnTrailerEco, setTrnTrailerEco] = useState<string>('');
  const [trnDriver, setTrnDriver] = useState<string>('');
  const [trnVin, setTrnVin] = useState<string>('');
  const [trnEvidenceSlip, setTrnEvidenceSlip] = useState<string>('');

  const [updStatus, setUpdStatus] = useState<string>('ENTREGADO');
  const [updNotes, setUpdNotes] = useState<string>('');

  const resetDealerForm = () => {
    setDealerCode('');
    setDealerName('');
    setDealerAddress('');
    setDealerContact('');
    setDealerPhone('');
    setDealerEmail('');
    setDealerNotes('');
  };

  const handleCreateDealer = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateAutomotiveDealerRequest = {
        dealerCode,
        name: dealerName,
        commercialBrand: dealerBrand,
        satLocationCode: dealerSatLocation,
        fullAddress: dealerAddress,
        stateProvince: dealerState,
        postalCode: dealerPostalCode,
        contactPerson: dealerContact,
        phoneNumber: dealerPhone,
        emailAddress: dealerEmail,
        hasUnloadingBay: dealerHasBay,
        receivingHours: dealerHours,
        notes: dealerNotes,
      };
      await api.dealerNetwork.createDealer(payload, selectedCompanyId);
      setIsDealerModalOpen(false);
      resetDealerForm();
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error creando concesionario.');
    }
  };

  const handleCreateRelationship = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateDealerClientRelationshipRequest = {
        dealerId: relDealerId,
        clientBeneficiaryId: relClientId,
        clientName: relClientName,
        originSatLocation: relOriginLocation,
        destinationSatLocation: relDestLocation,
        contractReferenceNumber: relContractRef,
        isPreferredDealer: relIsPreferred,
        notes: relNotes,
      };
      await api.dealerNetwork.createRelationship(payload, selectedCompanyId);
      setIsRelationshipModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error creando relación cliente-concesionario.');
    }
  };

  const handleRegisterTransit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: RegisterDealerTransitUnitRequest = {
        dealerId: trnDealerId,
        assignmentOrderId: trnOrderId,
        orderFolio: trnOrderFolio,
        vehiclePlate: trnPlate,
        vehicleEconomicNumber: trnEco,
        trailerEconomicNumber: trnTrailerEco,
        driverFullName: trnDriver,
        vinNumber: trnVin,
        estimatedArrivalUtc: new Date(Date.now() + 86400000).toISOString(),
        deliveryEvidenceSlip: trnEvidenceSlip,
      };
      await api.dealerNetwork.registerTransitUnit(payload, selectedCompanyId);
      setIsTransitModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error registrando unidad en tránsito.');
    }
  };

  const handleUpdateTransitStatus = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTransitUnit) return;
    try {
      const payload: UpdateTransitStatusRequest = {
        id: selectedTransitUnit.id,
        transitStatus: updStatus,
        actualArrivalUtc: new Date().toISOString(),
        discrepancyNotes: updNotes,
      };
      await api.dealerNetwork.updateTransitStatus(payload, selectedCompanyId);
      setIsUpdateTransitModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error actualizando estatus de unidad.');
    }
  };

  return {
    isDealerModalOpen,
    setIsDealerModalOpen,
    isRelationshipModalOpen,
    setIsRelationshipModalOpen,
    isTransitModalOpen,
    setIsTransitModalOpen,
    isUpdateTransitModalOpen,
    setIsUpdateTransitModalOpen,
    selectedTransitUnit,
    setSelectedTransitUnit,

    dealerCode,
    setDealerCode,
    dealerName,
    setDealerName,
    dealerBrand,
    setDealerBrand,
    dealerSatLocation,
    setDealerSatLocation,
    dealerAddress,
    setDealerAddress,
    dealerState,
    setDealerState,
    dealerPostalCode,
    setDealerPostalCode,
    dealerContact,
    setDealerContact,
    dealerPhone,
    setDealerPhone,
    dealerEmail,
    setDealerEmail,
    dealerHasBay,
    setDealerHasBay,
    dealerHours,
    setDealerHours,
    dealerNotes,
    setDealerNotes,

    relDealerId,
    setRelDealerId,
    relClientId,
    setRelClientId,
    relClientName,
    setRelClientName,
    relOriginLocation,
    setRelOriginLocation,
    relDestLocation,
    setRelDestLocation,
    relContractRef,
    setRelContractRef,
    relIsPreferred,
    setRelIsPreferred,
    relNotes,
    setRelNotes,

    trnDealerId,
    setTrnDealerId,
    trnOrderId,
    setTrnOrderId,
    trnOrderFolio,
    setTrnOrderFolio,
    trnPlate,
    setTrnPlate,
    trnEco,
    setTrnEco,
    trnTrailerEco,
    setTrnTrailerEco,
    trnDriver,
    setTrnDriver,
    trnVin,
    setTrnVin,
    trnEvidenceSlip,
    setTrnEvidenceSlip,

    updStatus,
    setUpdStatus,
    updNotes,
    setUpdNotes,

    handleCreateDealer,
    handleCreateRelationship,
    handleRegisterTransit,
    handleUpdateTransitStatus,
  };
}
