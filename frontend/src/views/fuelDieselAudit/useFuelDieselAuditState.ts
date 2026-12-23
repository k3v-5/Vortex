import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import type {
  FuelDieselDashboardSummary,
  FuelVoucherSummary,
  CreateFuelVoucherPayload,
  FuelDispensationSummary,
  RegisterFuelDispensationPayload,
  FuelEcmPerformanceAudit,
  AuditEcmPerformancePayload,
  InvestigateFuelAnomalyPayload,
  ReconcileFuelWithVendorInvoicePayload,
  FuelReconciliationResult,
  ExternalFuelCardTransaction,
  FuelTerminalPricing,
  UpsertFuelPricingPayload,
} from '../../types/modular-engine';

export type FuelDieselAuditTab = 'vales' | 'despachos' | 'ecm' | 'conciliacion' | 'precios_tar';

export interface FuelDieselAuditState {
  selectedCompanyId: number;
  setSelectedCompanyId: (id: number) => void;
  activeTab: FuelDieselAuditTab;
  setActiveTab: (tab: FuelDieselAuditTab) => void;
  loading: boolean;
  setLoading: (l: boolean) => void;
  feedbackMessage: { type: 'success' | 'error'; text: string } | null;
  setFeedbackMessage: (msg: { type: 'success' | 'error'; text: string } | null) => void;

  dashboard: FuelDieselDashboardSummary | null;
  setDashboard: (d: FuelDieselDashboardSummary | null) => void;
  vouchers: FuelVoucherSummary[];
  setVouchers: (v: FuelVoucherSummary[]) => void;
  dispensations: FuelDispensationSummary[];
  setDispensations: (d: FuelDispensationSummary[]) => void;
  ecmAudits: FuelEcmPerformanceAudit[];
  setEcmAudits: (e: FuelEcmPerformanceAudit[]) => void;
  externalCards: ExternalFuelCardTransaction[];
  setExternalCards: (c: ExternalFuelCardTransaction[]) => void;
  terminalPricings: FuelTerminalPricing[];
  setTerminalPricings: (p: FuelTerminalPricing[]) => void;

  statusFilter: string;
  setStatusFilter: (s: string) => void;
  onlyAnomaliesFilter: boolean;
  setOnlyAnomaliesFilter: (o: boolean) => void;
  searchTerm: string;
  setSearchTerm: (s: string) => void;

  showVoucherModal: boolean;
  setShowVoucherModal: (s: boolean) => void;
  showDispensationModal: boolean;
  setShowDispensationModal: (s: boolean) => void;
  showEcmAuditModal: boolean;
  setShowEcmAuditModal: (s: boolean) => void;
  showInvestigateModal: boolean;
  setShowInvestigateModal: (s: boolean) => void;
  showReconcileModal: boolean;
  setShowReconcileModal: (s: boolean) => void;
  showPricingModal: boolean;
  setShowPricingModal: (s: boolean) => void;

  selectedAuditRecord: FuelEcmPerformanceAudit | null;
  setSelectedAuditRecord: (a: FuelEcmPerformanceAudit | null) => void;
  selectedVoucherForDispense: FuelVoucherSummary | null;
  setSelectedVoucherForDispense: (v: FuelVoucherSummary | null) => void;
  selectedDispensationsForRecon: number[];
  setSelectedDispensationsForRecon: React.Dispatch<React.SetStateAction<number[]>>;
  reconciliationResult: FuelReconciliationResult | null;
  setReconciliationResult: (r: FuelReconciliationResult | null) => void;

  voucherForm: CreateFuelVoucherPayload;
  setVoucherForm: React.Dispatch<React.SetStateAction<CreateFuelVoucherPayload>>;
  dispensationForm: RegisterFuelDispensationPayload;
  setDispensationForm: React.Dispatch<React.SetStateAction<RegisterFuelDispensationPayload>>;
  ecmForm: AuditEcmPerformancePayload;
  setEcmForm: React.Dispatch<React.SetStateAction<AuditEcmPerformancePayload>>;
  investigateForm: InvestigateFuelAnomalyPayload;
  setInvestigateForm: React.Dispatch<React.SetStateAction<InvestigateFuelAnomalyPayload>>;
  reconcileForm: ReconcileFuelWithVendorInvoicePayload;
  setReconcileForm: React.Dispatch<React.SetStateAction<ReconcileFuelWithVendorInvoicePayload>>;
  pricingForm: UpsertFuelPricingPayload;
  setPricingForm: React.Dispatch<React.SetStateAction<UpsertFuelPricingPayload>>;
}

export const useFuelDieselAuditState = (initialCompanyId?: number): FuelDieselAuditState => {
  const [selectedCompanyId, setSelectedCompanyIdState] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );

  const setSelectedCompanyId = (id: number) => {
    setSelectedCompanyIdState(id);
    setActiveCompanyId(id);
  };

  useEffect(() => {
    if (initialCompanyId) {
      setSelectedCompanyIdState(initialCompanyId);
      setActiveCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const [activeTab, setActiveTab] = useState<FuelDieselAuditTab>('vales');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [dashboard, setDashboard] = useState<FuelDieselDashboardSummary | null>(null);
  const [vouchers, setVouchers] = useState<FuelVoucherSummary[]>([]);
  const [dispensations, setDispensations] = useState<FuelDispensationSummary[]>([]);
  const [ecmAudits, setEcmAudits] = useState<FuelEcmPerformanceAudit[]>([]);
  const [externalCards, setExternalCards] = useState<ExternalFuelCardTransaction[]>([]);
  const [terminalPricings, setTerminalPricings] = useState<FuelTerminalPricing[]>([]);

  const [statusFilter, setStatusFilter] = useState<string>('');
  const [onlyAnomaliesFilter, setOnlyAnomaliesFilter] = useState<boolean>(false);
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [showVoucherModal, setShowVoucherModal] = useState<boolean>(false);
  const [showDispensationModal, setShowDispensationModal] = useState<boolean>(false);
  const [showEcmAuditModal, setShowEcmAuditModal] = useState<boolean>(false);
  const [showInvestigateModal, setShowInvestigateModal] = useState<boolean>(false);
  const [showReconcileModal, setShowReconcileModal] = useState<boolean>(false);
  const [showPricingModal, setShowPricingModal] = useState<boolean>(false);

  const [selectedAuditRecord, setSelectedAuditRecord] = useState<FuelEcmPerformanceAudit | null>(null);
  const [selectedVoucherForDispense, setSelectedVoucherForDispense] = useState<FuelVoucherSummary | null>(null);
  const [selectedDispensationsForRecon, setSelectedDispensationsForRecon] = useState<number[]>([]);
  const [reconciliationResult, setReconciliationResult] = useState<FuelReconciliationResult | null>(null);

  const [voucherForm, setVoucherForm] = useState<CreateFuelVoucherPayload>({
    companyId: selectedCompanyId,
    unitTractorId: 0,
    tractorEconomicNumber: '',
    tractorPlate: '',
    driverEmployeeId: 0,
    driverFullName: '',
    driverLicenseNumber: '',
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    routeName: '',
    fuelStationId: 0,
    fuelStationName: '',
    stationType: 'INTERNA',
    fuelType: 'DIESEL_UBA',
    authorizedLiters: 0,
    estimatedPricePerLiter: 0,
    previousOdometerKm: 0,
    estimatedTargetOdometerKm: 0,
    expectedKmPerLiter: 0,
    dualApprovalGranted: false,
    authorizedByUsername: '',
    validityHours: 0,
  });

  const [dispensationForm, setDispensationForm] = useState<RegisterFuelDispensationPayload>({
    companyId: selectedCompanyId,
    fuelVoucherId: 0,
    dispensationTicketFolio: '',
    dispensedLiters: 0,
    pricePerLiter: 0,
    dispensedAtUtc: new Date().toISOString(),
    pumpDispenserNumber: 1,
    currentOdometerKm: 0,
    dispensationLatitude: 25.6866,
    dispensationLongitude: -100.3161,
    registeredByUsername: '',
  });

  const [ecmForm, setEcmForm] = useState<AuditEcmPerformancePayload>({
    companyId: selectedCompanyId,
    unitTractorId: 0,
    driverEmployeeId: 0,
    assignmentOrderId: 0,
    targetKmPerLiter: 0,
    ecmMeasuredKmPerLiter: 0,
    totalDistanceKm: 0,
    dispensedLiters: 0,
    performedByUsername: '',
  });

  const [investigateForm, setInvestigateForm] = useState<InvestigateFuelAnomalyPayload>({
    auditRecordId: 0,
    investigationNotes: '',
    newClassification: '',
    investigatedByUsername: '',
  });

  const [reconcileForm, setReconcileForm] = useState<ReconcileFuelWithVendorInvoicePayload>({
    companyId: selectedCompanyId,
    vendorInvoiceId: 0,
    vendorInvoiceFolio: '',
    fuelDispensationIds: [],
    invoiceTotalAmount: 0,
    reconciledByUsername: '',
  });

  const [pricingForm, setPricingForm] = useState<UpsertFuelPricingPayload>({
    companyId: selectedCompanyId,
    terminalZoneCode: '',
    terminalZoneName: '',
    fuelBrand: 'PEMEX',
    basePricePerLiterExTax: 0,
    iepsFiscalRate: 0,
    ivaTaxRate: 0,
    effectiveDateUtc: new Date().toISOString(),
  });

  useEffect(() => {
    setVoucherForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setDispensationForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setEcmForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setReconcileForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setPricingForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedbackMessage,
    setFeedbackMessage,

    dashboard,
    setDashboard,
    vouchers,
    setVouchers,
    dispensations,
    setDispensations,
    ecmAudits,
    setEcmAudits,
    externalCards,
    setExternalCards,
    terminalPricings,
    setTerminalPricings,

    statusFilter,
    setStatusFilter,
    onlyAnomaliesFilter,
    setOnlyAnomaliesFilter,
    searchTerm,
    setSearchTerm,

    showVoucherModal,
    setShowVoucherModal,
    showDispensationModal,
    setShowDispensationModal,
    showEcmAuditModal,
    setShowEcmAuditModal,
    showInvestigateModal,
    setShowInvestigateModal,
    showReconcileModal,
    setShowReconcileModal,
    showPricingModal,
    setShowPricingModal,

    selectedAuditRecord,
    setSelectedAuditRecord,
    selectedVoucherForDispense,
    setSelectedVoucherForDispense,
    selectedDispensationsForRecon,
    setSelectedDispensationsForRecon,
    reconciliationResult,
    setReconciliationResult,

    voucherForm,
    setVoucherForm,
    dispensationForm,
    setDispensationForm,
    ecmForm,
    setEcmForm,
    investigateForm,
    setInvestigateForm,
    reconcileForm,
    setReconcileForm,
    pricingForm,
    setPricingForm,
  };
};
