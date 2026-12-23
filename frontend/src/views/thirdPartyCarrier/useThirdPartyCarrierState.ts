import { useState } from 'react';
import {
  ThirdPartyCarrierDto,
  CreateThirdPartyCarrierDto,
  CarrierBankAccountDto,
  CreateCarrierBankAccountDto,
  CarrierAssignedEquipmentDto,
  CreateCarrierAssignedEquipmentDto,
  SubcontractedTripAssignmentDto,
  CreateSubcontractedTripAssignmentDto,
  CarrierFreightSettlementDto,
  CreateCarrierFreightSettlementDto,
  CarrierInvoiceReconciliationDto,
  CreateInvoiceReconciliationDto,
  ThirdPartyCarrierDashboardSummaryDto,
} from '../../types/modular-engine';

export type CarrierTabType = 'carriers' | 'equipment' | 'trips' | 'settlements' | 'invoices';

export const useThirdPartyCarrierState = () => {
  const [activeTab, setActiveTab] = useState<CarrierTabType>('carriers');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [summary, setSummary] = useState<ThirdPartyCarrierDashboardSummaryDto | null>(null);

  const [carriers, setCarriers] = useState<ThirdPartyCarrierDto[]>([]);
  const [carrierSearch, setCarrierSearch] = useState('');
  const [showCarrierModal, setShowCarrierModal] = useState(false);
  const [newCarrier, setNewCarrier] = useState<CreateThirdPartyCarrierDto>({
    code: '',
    businessName: '',
    commercialName: '',
    taxIdRfc: '',
    fiscalRegime: '601',
    postalCode: '',
    streetAddress: '',
    neighborhood: '',
    city: '',
    state: '',
    contactPhone: '',
    contactEmail: '',
    carrierType: 'HombreCamion',
    sctPermitType: '',
    sctPermitNumber: '',
    commissionPercentage: 0,
    requiresCtpatCertification: false,
    isForeignCarrier: false,
    notes: '',
  });

  const [selectedCarrierForBank, setSelectedCarrierForBank] = useState<ThirdPartyCarrierDto | null>(null);
  const [bankAccounts, setBankAccounts] = useState<CarrierBankAccountDto[]>([]);
  const [showBankModal, setShowBankModal] = useState(false);
  const [newBank, setNewBank] = useState<CreateCarrierBankAccountDto>({
    thirdPartyCarrierId: 0,
    bankName: '',
    accountNumber: '',
    clabeInterbancaria: '',
    currency: 'MXN',
    accountHolder: '',
    branchName: '',
    isPrimary: true,
  });

  const [selectedCarrierForEquip, setSelectedCarrierForEquip] = useState<ThirdPartyCarrierDto | null>(null);
  const [equipmentList, setEquipmentList] = useState<CarrierAssignedEquipmentDto[]>([]);
  const [showEquipModal, setShowEquipModal] = useState(false);
  const [newEquip, setNewEquip] = useState<CreateCarrierAssignedEquipmentDto>({
    thirdPartyCarrierId: 0,
    economicNumber: '',
    licensePlate: '',
    vehicleYear: '2023',
    vehicleConfiguration: 'T3S2',
    insuranceCarrier: '',
    insurancePolicyNumber: '',
    insuranceExpirationDate: new Date(Date.now() + 300 * 24 * 3600 * 1000).toISOString().split('T')[0],
    environmentalPolicyNumber: '',
    driverFullName: '',
    driverTaxIdRfc: '',
    driverLicenseNumber: '',
    trailer1Plate: '',
    trailer1Type: 'CTR001',
    trailer2Plate: '',
    trailer2Type: '',
  });

  const [trips, setTrips] = useState<SubcontractedTripAssignmentDto[]>([]);
  const [tripStatusFilter, setTripStatusFilter] = useState('');
  const [showTripModal, setShowTripModal] = useState(false);
  const [newTrip, setNewTrip] = useState<CreateSubcontractedTripAssignmentDto>({
    thirdPartyCarrierId: 0,
    carrierAssignedEquipmentId: 0,
    tripAssignmentOrderId: 0,
    clientName: '',
    originCity: '',
    destinationCity: '',
    agreedFreightRate: 0,
    advanceFuelAmount: 0,
    advanceTollAmount: 0,
    advanceCashAmount: 0,
    currency: 'MXN',
    scheduledDeparture: new Date().toISOString(),
    instructionSheetNumber: '',
    cartaPorteFolio: '',
    notes: '',
  });

  const [settlements, setSettlements] = useState<CarrierFreightSettlementDto[]>([]);
  const [settleStatusFilter, setSettleStatusFilter] = useState('');
  const [showSettleModal, setShowSettleModal] = useState(false);
  const [newSettle, setNewSettle] = useState<CreateCarrierFreightSettlementDto>({
    subcontractedTripAssignmentId: 0,
    maneuversAndAccessorials: 0,
    cargoDamageDeduction: 0,
    isResico: false,
    notes: '',
  });

  const [invoices, setInvoices] = useState<CarrierInvoiceReconciliationDto[]>([]);
  const [showInvoiceModal, setShowInvoiceModal] = useState(false);
  const [newInvoice, setNewInvoice] = useState<CreateInvoiceReconciliationDto>({
    carrierFreightSettlementId: 0,
    cfdiUuid: '',
    invoiceSeries: '',
    invoiceFolio: '',
    invoiceDateUtc: new Date().toISOString(),
    invoiceTotalAmount: 0,
    invoiceIvaWithheld: 0,
    reconciliationRemarks: '',
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    successMsg,
    setSuccessMsg,
    summary,
    setSummary,
    carriers,
    setCarriers,
    carrierSearch,
    setCarrierSearch,
    showCarrierModal,
    setShowCarrierModal,
    newCarrier,
    setNewCarrier,
    selectedCarrierForBank,
    setSelectedCarrierForBank,
    bankAccounts,
    setBankAccounts,
    showBankModal,
    setShowBankModal,
    newBank,
    setNewBank,
    selectedCarrierForEquip,
    setSelectedCarrierForEquip,
    equipmentList,
    setEquipmentList,
    showEquipModal,
    setShowEquipModal,
    newEquip,
    setNewEquip,
    trips,
    setTrips,
    tripStatusFilter,
    setTripStatusFilter,
    showTripModal,
    setShowTripModal,
    newTrip,
    setNewTrip,
    settlements,
    setSettlements,
    settleStatusFilter,
    setSettleStatusFilter,
    showSettleModal,
    setShowSettleModal,
    newSettle,
    setNewSettle,
    invoices,
    setInvoices,
    showInvoiceModal,
    setShowInvoiceModal,
    newInvoice,
    setNewInvoice,
  };
};

export type ThirdPartyCarrierState = ReturnType<typeof useThirdPartyCarrierState>;
