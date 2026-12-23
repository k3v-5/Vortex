import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateCustomsDeclarationRequest,
  CreateTariffClassificationRequest,
  CreateForeignTradeInvoiceRequest,
  CrossBorderCarrierInterchangeDto,
  CreateCarrierInterchangeRequest,
  RecordInterchangeDamageRequest,
  CreateCustomsBrokerAgencyRequest,
  CrossBorderReceivableAccountDto,
  ApplyReceivablePaymentRequest,
  ExchangeRateCalculationDto,
  CalculateExchangeRateRequest,
} from '../../types/modular-engine';
import { CrossBorderDataState } from './useCrossBorderData';

export function useCrossBorderOperations(dataState: CrossBorderDataState) {
  const { selectedCompanyId, loadData } = dataState;
  const [actionError, setActionError] = useState<string | null>(null);

  // Declaration Modal & Form
  const [showDeclarationModal, setShowDeclarationModal] = useState<boolean>(false);
  const [declarationForm, setDeclarationForm] = useState<CreateCustomsDeclarationRequest>({
    companyId: selectedCompanyId,
    declarationNumber: '',
    customsOfficeCode: '',
    customsBrokerPatent: '3567',
    operationType: 'IMPORT',
    customsRegimeCode: '',
    exchangeRate: 19.8540,
    totalCustomsValueMxn: 0,
    totalUsdValue: 0,
    totalDutiableValueMxn: 0,
    totalVatMxn: 0,
    remarks: '',
  });

  // Tariff Modal & Form
  const [showTariffModal, setShowTariffModal] = useState<boolean>(false);
  const [tariffForm, setTariffForm] = useState<CreateTariffClassificationRequest>({
    companyId: selectedCompanyId,
    tariffFractionCode: '',
    nicoCode: '',
    satProductServiceCode: '78101802',
    satUnitCode: 'E48',
    commercialDescription: '',
    importDutyPercent: 0,
    exportDutyPercent: 0,
    isRegulated: true,
  });

  // Invoice Modal & Form
  const [showInvoiceModal, setShowInvoiceModal] = useState<boolean>(false);
  const [invoiceForm, setInvoiceForm] = useState<CreateForeignTradeInvoiceRequest>({
    companyId: selectedCompanyId,
    invoiceFolio: '',
    customerTaxId: '',
    customerName: '',
    operationType: '',
    incotermCode: '',
    subdivision: 0,
    certificateOfOrigin: true,
    certificateOfOriginNumber: '',
    reliableExporterNumber: '',
    exchangeRate: 19.8540,
    totalAmountUsd: 0,
    notes: '',
  });

  // Interchange Modal & Form
  const [showInterchangeModal, setShowInterchangeModal] = useState<boolean>(false);
  const [interchangeForm, setInterchangeForm] = useState<CreateCarrierInterchangeRequest>({
    companyId: selectedCompanyId,
    interchangeFolio: '',
    equipmentNumber: '',
    equipmentType: 'DRY_VAN_53',
    equipmentOwnerCarrier: '',
    usCarrierDot: '',
    usCarrierMc: '',
    usCarrierScac: '',
    interchangeType: 'OUTBOUND_MEXICO',
    bridgePortOfEntry: '',
    ctpatInspectionPassed: true,
    securitySeal1: '',
    securitySeal2: '',
  });

  // Damage Modal & Form
  const [selectedInterchangeForDamage, setSelectedInterchangeForDamage] = useState<CrossBorderCarrierInterchangeDto | null>(null);
  const [showDamageModal, setShowDamageModal] = useState<boolean>(false);
  const [damageForm, setDamageForm] = useState<RecordInterchangeDamageRequest>({
    id: 0,
    companyId: selectedCompanyId,
    damageCount: 0,
    damageDescription: '',
    status: 'DISPUTED',
  });

  // Agency Modal & Form
  const [showAgencyModal, setShowAgencyModal] = useState<boolean>(false);
  const [agencyForm, setAgencyForm] = useState<CreateCustomsBrokerAgencyRequest>({
    companyId: selectedCompanyId,
    agencyCode: '',
    agencyTradeName: '',
    legalName: '',
    taxId: '',
    patentNumber: '',
    principalBrokerName: '',
    borderCrossingPort: 'NUEVO_LAREDO',
    contactEmail: '',
    contactPhone: '',
    creditDays: 30,
    creditLimitUsd: 0,
  });

  // Payment Modal & Form
  const [selectedReceivable, setSelectedReceivable] = useState<CrossBorderReceivableAccountDto | null>(null);
  const [showPaymentModal, setShowPaymentModal] = useState<boolean>(false);
  const [paymentForm, setPaymentForm] = useState<ApplyReceivablePaymentRequest>({
    id: 0,
    companyId: selectedCompanyId,
    paymentAmountUsd: 0,
    contrareciboFolio: '',
    paymentDateUtc: new Date().toISOString(),
  });

  // Calculator Modal & Form
  const [showCalculatorModal, setShowCalculatorModal] = useState<boolean>(false);
  const [calculatorForm, setCalculatorForm] = useState<CalculateExchangeRateRequest>({
    amountInUsd: 0,
    customRate: 0,
    companyId: selectedCompanyId,
  });
  const [calcResult, setCalcResult] = useState<ExchangeRateCalculationDto | null>(null);

  const handleCreateDeclaration = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.crossBorder.createDeclaration({ ...declarationForm, companyId: selectedCompanyId }, selectedCompanyId);
      setShowDeclarationModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al crear pedimento aduanal');
    }
  };

  const handleCreateTariff = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.crossBorder.createTariff({ ...tariffForm, companyId: selectedCompanyId }, selectedCompanyId);
      setShowTariffModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al registrar fracción arancelaria');
    }
  };

  const handleCreateInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.crossBorder.createInvoice({ ...invoiceForm, companyId: selectedCompanyId }, selectedCompanyId);
      setShowInvoiceModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al emitir factura de comercio exterior');
    }
  };

  const handleCreateInterchange = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.crossBorder.createInterchange({ ...interchangeForm, companyId: selectedCompanyId }, selectedCompanyId);
      setShowInterchangeModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al crear boleta de intercambio');
    }
  };

  const handleRecordDamage = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInterchangeForDamage) return;
    try {
      setActionError(null);
      await api.crossBorder.recordInterchangeDamage(selectedInterchangeForDamage.id, { ...damageForm, companyId: selectedCompanyId }, selectedCompanyId);
      setShowDamageModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al registrar daño');
    }
  };

  const handleCreateAgency = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.crossBorder.createAgency({ ...agencyForm, companyId: selectedCompanyId }, selectedCompanyId);
      setShowAgencyModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al registrar agencia aduanal');
    }
  };

  const handleApplyPayment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedReceivable) return;
    try {
      setActionError(null);
      await api.crossBorder.applyReceivablePayment(selectedReceivable.id, { ...paymentForm, companyId: selectedCompanyId }, selectedCompanyId);
      setShowPaymentModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(err.message || 'Error al aplicar abono');
    }
  };

  const handleCalculateRate = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      const res = await api.crossBorder.calculateExchangeRate({ ...calculatorForm, companyId: selectedCompanyId }, selectedCompanyId);
      setCalcResult(res);
    } catch (err: any) {
      setActionError(err.message || 'Error al calcular tipo de cambio');
    }
  };

  const openDamageModal = (ic: CrossBorderCarrierInterchangeDto) => {
    setSelectedInterchangeForDamage(ic);
    setDamageForm({
      id: ic.id,
      companyId: selectedCompanyId,
      damageCount: ic.damageCount || 1,
      damageDescription: ic.damageDescription || '',
      status: 'DISPUTED',
    });
    setShowDamageModal(true);
  };

  const openPaymentModal = (rec: CrossBorderReceivableAccountDto) => {
    setSelectedReceivable(rec);
    setPaymentForm({
      id: rec.id,
      companyId: selectedCompanyId,
      paymentAmountUsd: rec.balanceDueUsd,
      contrareciboFolio: rec.contrareciboFolio || '',
      paymentDateUtc: new Date().toISOString(),
    });
    setShowPaymentModal(true);
  };

  return {
    actionError,
    setActionError,
    showDeclarationModal,
    setShowDeclarationModal,
    declarationForm,
    setDeclarationForm,
    handleCreateDeclaration,
    showTariffModal,
    setShowTariffModal,
    tariffForm,
    setTariffForm,
    handleCreateTariff,
    showInvoiceModal,
    setShowInvoiceModal,
    invoiceForm,
    setInvoiceForm,
    handleCreateInvoice,
    showInterchangeModal,
    setShowInterchangeModal,
    interchangeForm,
    setInterchangeForm,
    handleCreateInterchange,
    showDamageModal,
    setShowDamageModal,
    damageForm,
    setDamageForm,
    handleRecordDamage,
    openDamageModal,
    showAgencyModal,
    setShowAgencyModal,
    agencyForm,
    setAgencyForm,
    handleCreateAgency,
    showPaymentModal,
    setShowPaymentModal,
    selectedReceivable,
    paymentForm,
    setPaymentForm,
    handleApplyPayment,
    openPaymentModal,
    showCalculatorModal,
    setShowCalculatorModal,
    calculatorForm,
    setCalculatorForm,
    calcResult,
    handleCalculateRate,
  };
}

export type CrossBorderOperationsState = ReturnType<typeof useCrossBorderOperations>;
