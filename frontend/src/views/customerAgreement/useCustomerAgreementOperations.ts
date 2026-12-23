import React, { useState } from 'react';
import { api } from '../../api/client';
import {
  CustomerCommercialAgreementDto,
  CreateCustomerCommercialAgreementDto,
  CreateAgreementRouteTariffDto,
  CreatePartnerCarrierAgreementDto,
  B1FreightSettlementDto,
  CreateB1FreightSettlementDto,
  AgreementAuditEntryDto,
} from '../../types/modular-engine';
import { CustomerAgreementDataState } from './useCustomerAgreementData';

export function useCustomerAgreementOperations(dataState: CustomerAgreementDataState) {
  const { user, setErrorMsg, setSuccessMsg, loadAllData } = dataState;

  // Modals visibility
  const [showCreateAgreementModal, setShowCreateAgreementModal] = useState<boolean>(false);
  const [showAuthorizeAgreementModal, setShowAuthorizeAgreementModal] = useState<boolean>(false);
  const [selectedAgreementForAuth, setSelectedAgreementForAuth] = useState<CustomerCommercialAgreementDto | null>(null);
  const [showCreateTariffModal, setShowCreateTariffModal] = useState<boolean>(false);
  const [showCreatePartnerModal, setShowCreatePartnerModal] = useState<boolean>(false);
  const [showCreateSettlementModal, setShowCreateSettlementModal] = useState<boolean>(false);
  const [showAuthorizeSettlementModal, setShowAuthorizeSettlementModal] = useState<boolean>(false);
  const [selectedSettlementForAuth, setSelectedSettlementForAuth] = useState<B1FreightSettlementDto | null>(null);
  const [showAuditModal, setShowAuditModal] = useState<boolean>(false);
  const [auditLogs, setAuditLogs] = useState<AgreementAuditEntryDto[]>([]);

  // Forms
  const [newAgreement, setNewAgreement] = useState<CreateCustomerCommercialAgreementDto>({
    customerId: 0,
    customerName: '',
    customerRfc: '',
    effectiveStartDate: new Date().toISOString().slice(0, 10),
    expirationDate: new Date(Date.now() + 365 * 86400000).toISOString().slice(0, 10),
    currency: 'MXN',
    billingCycleDays: 30,
    creditLimitMxn: 0,
    hasHazmatCargo: false,
    requiresRefrigeration: false,
    isFullTruckload: true,
    notes: '',
  });

  const [authAgreementNotes, setAuthAgreementNotes] = useState<string>('');

  const [newTariff, setNewTariff] = useState<CreateAgreementRouteTariffDto>({
    agreementId: 0,
    routeCode: '',
    originName: '',
    destinationName: '',
    distanceKm: 0,
    baseFreightRate: 0,
    fuelSurchargePercentage: 0,
    emptyReturnPercentage: 0,
    tollIncludedAmount: 0,
    maniobrasAmount: 0,
    directOperatingCostMxn: 0,
    equipmentCategory: 'SECO_53',
    currency: 'MXN',
  });

  const [newPartner, setNewPartner] = useState<CreatePartnerCarrierAgreementDto>({
    partnerId: 0,
    partnerName: '',
    partnerRfc: '',
    agreementType: 'PERMISIONARIO_B1',
    commissionPercentage: 0,
    retentionPercentage: 0,
    allowsAdvancePayment: true,
    maxAdvancePercentage: 0,
    requiresGpsTracking: false,
    requiresCtpatCertification: false,
    paymentTermDays: 0,
  });

  const [newSettlement, setNewSettlement] = useState<CreateB1FreightSettlementDto>({
    partnerAgreementId: 0,
    partnerId: 0,
    partnerName: '',
    waybillFolio: '',
    subtotalMxn: 0,
    ivaPercentage: 16,
    retentionPercentage: 4,
    dieselAdvanceMxn: 0,
    tollAdvanceMxn: 0,
    currency: 'MXN',
    hasActiveGps: true,
    isCtpatCertified: true,
  });

  const [authSettlementUuid, setAuthSettlementUuid] = useState<string>('');

  const handleCreateAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrorMsg(null);
    try {
      await api.customerAgreements.createAgreement(newAgreement);
      setSuccessMsg(`Convenio comercial para ${newAgreement.customerName} registrado correctamente.`);
      setShowCreateAgreementModal(false);
      loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al crear convenio comercial.');
    }
  };

  const handleAuthorizeAgreement = async () => {
    if (!selectedAgreementForAuth) return;
    setErrorMsg(null);
    try {
      const res = await api.customerAgreements.authorizeAgreement({
        agreementId: selectedAgreementForAuth.id,
        authorizerUsername: user?.username || 'DIRECTOR_COMERCIAL',
        approvalNotes: authAgreementNotes,
      });
      setSuccessMsg(`Convenio ${res.agreementFolio} autorizado con sello digital ${res.approvalSealSha256?.slice(0, 16)}...`);
      setShowAuthorizeAgreementModal(false);
      loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al autorizar convenio comercial.');
    }
  };

  const handleCreateTariff = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrorMsg(null);
    try {
      await api.customerAgreements.createRouteTariff(newTariff);
      setSuccessMsg(`Tarifa de ruta ${newTariff.routeCode} dada de alta exitosamente.`);
      setShowCreateTariffModal(false);
      loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al agregar tarifa de ruta.');
    }
  };

  const handleCreatePartner = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrorMsg(null);
    try {
      await api.customerAgreements.createPartner(newPartner);
      setSuccessMsg(`Convenio con aliado ${newPartner.partnerName} registrado.`);
      setShowCreatePartnerModal(false);
      loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al registrar aliado transportista.');
    }
  };

  const handleCreateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrorMsg(null);
    try {
      await api.customerAgreements.createSettlement(newSettlement);
      setSuccessMsg(`Liquidación B1 para carta porte ${newSettlement.waybillFolio} generada.`);
      setShowCreateSettlementModal(false);
      loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al crear liquidación B1.');
    }
  };

  const handleAuthorizeSettlement = async () => {
    if (!selectedSettlementForAuth || !authSettlementUuid.trim()) return;
    setErrorMsg(null);
    try {
      await api.customerAgreements.authorizeSettlement({
        settlementId: selectedSettlementForAuth.id,
        authorizerUsername: user?.username || 'TESORERIA_COMERCIAL',
        cxPInvoiceUuid: authSettlementUuid.trim(),
      });
      setSuccessMsg(`Liquidación ${selectedSettlementForAuth.settlementFolio} autorizada con factura CXP vinculada.`);
      setShowAuthorizeSettlementModal(false);
      loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al autorizar liquidación.');
    }
  };

  const viewAuditLog = async (agreementId: number) => {
    try {
      const logs = await api.customerAgreements.getAuditLog(agreementId);
      setAuditLogs(logs);
      setShowAuditModal(true);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al consultar auditoría.');
    }
  };

  const openAuthorizeAgreementModal = (agr: CustomerCommercialAgreementDto) => {
    setSelectedAgreementForAuth(agr);
    setAuthAgreementNotes('');
    setShowAuthorizeAgreementModal(true);
  };

  const openCreateTariffModal = (agreementId: number) => {
    setNewTariff((prev) => ({ ...prev, agreementId }));
    setShowCreateTariffModal(true);
  };

  const openAuthorizeSettlementModal = (settlement: B1FreightSettlementDto) => {
    setSelectedSettlementForAuth(settlement);
    setAuthSettlementUuid('');
    setShowAuthorizeSettlementModal(true);
  };

  return {
    showCreateAgreementModal,
    setShowCreateAgreementModal,
    newAgreement,
    setNewAgreement,
    handleCreateAgreement,
    showAuthorizeAgreementModal,
    setShowAuthorizeAgreementModal,
    selectedAgreementForAuth,
    openAuthorizeAgreementModal,
    authAgreementNotes,
    setAuthAgreementNotes,
    handleAuthorizeAgreement,
    showCreateTariffModal,
    setShowCreateTariffModal,
    newTariff,
    setNewTariff,
    openCreateTariffModal,
    handleCreateTariff,
    showCreatePartnerModal,
    setShowCreatePartnerModal,
    newPartner,
    setNewPartner,
    handleCreatePartner,
    showCreateSettlementModal,
    setShowCreateSettlementModal,
    newSettlement,
    setNewSettlement,
    handleCreateSettlement,
    showAuthorizeSettlementModal,
    setShowAuthorizeSettlementModal,
    selectedSettlementForAuth,
    openAuthorizeSettlementModal,
    authSettlementUuid,
    setAuthSettlementUuid,
    handleAuthorizeSettlement,
    showAuditModal,
    setShowAuditModal,
    auditLogs,
    viewAuditLog,
  };
}

export type CustomerAgreementOperationsState = ReturnType<typeof useCustomerAgreementOperations>;
