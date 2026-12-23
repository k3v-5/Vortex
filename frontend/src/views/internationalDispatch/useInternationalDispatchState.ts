import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId as setGlobalActiveCompanyId } from '../../api/client';
import type {
  InternationalDispatchSummaryDto,
  TransferCustomsCrossingDto,
  TransferCustomsCrossingCheckpointDto,
  CustomsManeuverVoucherDto,
  BridgeCrossingTariffDto,
  ManeuverVoucherReconciliationDto,
  CreateTransferCrossingDto,
  UpdateTransferCrossingStatusDto,
  AddTransferCheckpointDto,
  CreateCustomsManeuverVoucherDto,
  CreateBridgeCrossingTariffDto,
  CreateManeuverVoucherReconciliationDto,
} from '../../types/modular-engine';

export function useInternationalDispatchState(initialCompanyId?: number, actorName: string = '') {
  const [activeCompanyId, setActiveCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== activeCompanyId) {
      setActiveCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setGlobalActiveCompanyId(activeCompanyId);
  }, [activeCompanyId]);

  const [activeTab, setActiveTab] = useState<'cruces' | 'checkpoints' | 'vales' | 'tarifas' | 'conciliaciones'>('cruces');
  const [loading, setLoading] = useState<boolean>(false);
  const [message, setMessage] = useState<{ text: string; type: 'success' | 'error' } | null>(null);

  const [summary, setSummary] = useState<InternationalDispatchSummaryDto | null>(null);
  const [crossings, setCrossings] = useState<TransferCustomsCrossingDto[]>([]);
  const [selectedCrossing, setSelectedCrossing] = useState<TransferCustomsCrossingDto | null>(null);
  const [checkpoints, setCheckpoints] = useState<TransferCustomsCrossingCheckpointDto[]>([]);
  const [vouchers, setVouchers] = useState<CustomsManeuverVoucherDto[]>([]);
  const [tariffs, setTariffs] = useState<BridgeCrossingTariffDto[]>([]);
  const [reconciliations, setReconciliations] = useState<ManeuverVoucherReconciliationDto[]>([]);

  const [filterText, setFilterText] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('Todos');

  const [showCreateCrossingModal, setShowCreateCrossingModal] = useState<boolean>(false);
  const [showUpdateStatusModal, setShowUpdateStatusModal] = useState<boolean>(false);
  const [showAddCheckpointModal, setShowAddCheckpointModal] = useState<boolean>(false);
  const [showCreateVoucherModal, setShowCreateVoucherModal] = useState<boolean>(false);
  const [showCreateTariffModal, setShowCreateTariffModal] = useState<boolean>(false);
  const [showReconcileModal, setShowReconcileModal] = useState<boolean>(false);

  const [crossingForm, setCrossingForm] = useState<CreateTransferCrossingDto>({
    companyId: activeCompanyId,
    assignmentOrderId: undefined,
    customerId: undefined,
    customerName: '',
    isCompanyOwnedVehicle: true,
    tractorUnitId: undefined,
    tractorUnitCode: '',
    trailer1Id: undefined,
    trailer1Code: '',
    trailer2Id: undefined,
    trailer2Code: '',
    transferDriverId: undefined,
    transferDriverFullName: '',
    driverGafeteUnico: '',
    driverFastCardId: '',
    thirdPartyCarrierId: undefined,
    thirdPartyCarrierName: '',
    crossingType: 'ExportacionMexUsa',
    customsBridgeName: '',
    customsPortCode: '',
    originLocation: '',
    destinationLocation: '',
    dodaQrBarcode: '',
    mexicanCustomsPedimentoNumber: '',
    usCustomsEntryNumber: '',
    securitySealNumber: '',
    crossingCost: 0,
    currency: 'USD',
    scheduledCrossingDateUtc: new Date().toISOString(),
    notes: '',
  });

  const [statusForm, setStatusForm] = useState<UpdateTransferCrossingStatusDto>({
    id: 0,
    newStatus: 'EnTransitoPuente',
    satResult: 'PendienteModulacion',
    cbpStatus: 'PendienteInspeccion',
    isDryRun: false,
    dryRunReason: '',
    checkpointStage: 'GaritaMexicana',
    locationName: '',
    bridgeWaitTimeMinutes: 0,
    observations: '',
    reportedByUser: actorName,
  });

  const [checkpointForm, setCheckpointForm] = useState<AddTransferCheckpointDto>({
    transferCrossingId: 0,
    checkpointStage: 'ModulacionSAT',
    locationName: '',
    latitude: undefined,
    longitude: undefined,
    bridgeWaitTimeMinutes: 30,
    satResult: 'VerdeDesaduanamientoLibre',
    cbpResult: 'ClearedDirect',
    observations: '',
    reportedByUser: actorName,
  });

  const [voucherForm, setVoucherForm] = useState<CreateCustomsManeuverVoucherDto>({
    companyId: activeCompanyId,
    providerId: undefined,
    providerName: '',
    assignmentOrderId: undefined,
    transferCrossingId: undefined,
    tractorUnitId: undefined,
    tractorUnitCode: '',
    operatorId: undefined,
    operatorFullName: '',
    serviceType: 'ManiobraRampaAduanal',
    issueDateUtc: new Date().toISOString(),
    subtotal: 0,
    vatPercentage: 0,
    vatRetentionPercentage: 0,
    currency: 'MXN',
    notes: '',
    issuedByUser: actorName,
  });

  const [tariffForm, setTariffForm] = useState<CreateBridgeCrossingTariffDto>({
    companyId: activeCompanyId,
    thirdPartyCarrierId: undefined,
    thirdPartyCarrierName: '',
    customsBridgeName: '',
    serviceType: 'CruceTransferOrdinario',
    baseAmount: 0,
    vatPercentage: 0,
    vatRetentionPercentage: 0,
    currency: 'USD',
    billableToCustomer: true,
    notes: '',
  });

  const [reconcileForm, setReconcileForm] = useState<CreateManeuverVoucherReconciliationDto>({
    companyId: activeCompanyId,
    providerId: 0,
    providerName: '',
    providerRfc: '',
    invoiceUuid: '',
    invoiceFolio: '',
    invoiceDateUtc: new Date().toISOString(),
    invoiceTotalAmount: 0,
    maneuverVoucherId: 0,
    reconciledBy: actorName,
    cxpPaymentReference: '',
    notes: '',
  });

  useEffect(() => {
    setCrossingForm(prev => ({ ...prev, companyId: activeCompanyId }));
    setVoucherForm(prev => ({ ...prev, companyId: activeCompanyId }));
    setTariffForm(prev => ({ ...prev, companyId: activeCompanyId }));
    setReconcileForm(prev => ({ ...prev, companyId: activeCompanyId }));
  }, [activeCompanyId]);

  return {
    activeCompanyId,
    setActiveCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    message,
    setMessage,
    summary,
    setSummary,
    crossings,
    setCrossings,
    selectedCrossing,
    setSelectedCrossing,
    checkpoints,
    setCheckpoints,
    vouchers,
    setVouchers,
    tariffs,
    setTariffs,
    reconciliations,
    setReconciliations,
    filterText,
    setFilterText,
    statusFilter,
    setStatusFilter,
    showCreateCrossingModal,
    setShowCreateCrossingModal,
    showUpdateStatusModal,
    setShowUpdateStatusModal,
    showAddCheckpointModal,
    setShowAddCheckpointModal,
    showCreateVoucherModal,
    setShowCreateVoucherModal,
    showCreateTariffModal,
    setShowCreateTariffModal,
    showReconcileModal,
    setShowReconcileModal,
    crossingForm,
    setCrossingForm,
    statusForm,
    setStatusForm,
    checkpointForm,
    setCheckpointForm,
    voucherForm,
    setVoucherForm,
    tariffForm,
    setTariffForm,
    reconcileForm,
    setReconcileForm,
  };
}
