import { useState } from 'react';
import { useAuth } from '../../contexts/AuthContext';
import {
  AccountsReceivableInvoiceDto,
  CashFlowCollectionForecastDto,
  BillingFrequencyRuleDto,
  AgingReportSummaryDto,
  CollectionsDashboardSummaryDto,
  RetailAddendaType,
  CollectionChannel,
} from '../../types/modular-engine';

export function useCollectionsAndAgingState() {
  const { user } = useAuth();
  const [activeTab, setActiveTab] = useState<'invoices' | 'aging' | 'forecasts' | 'addendas' | 'billingRules'>('invoices');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [dashboard, setDashboard] = useState<CollectionsDashboardSummaryDto | null>(null);
  const [agingSummary, setAgingSummary] = useState<AgingReportSummaryDto | null>(null);
  const [invoices, setInvoices] = useState<AccountsReceivableInvoiceDto[]>([]);
  const [forecasts, setForecasts] = useState<CashFlowCollectionForecastDto[]>([]);
  const [billingRules, setBillingRules] = useState<BillingFrequencyRuleDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [bucketFilter, setBucketFilter] = useState<string>('');
  const [onlyOutstanding, setOnlyOutstanding] = useState<boolean>(true);

  const [showNewInvoiceModal, setShowNewInvoiceModal] = useState<boolean>(false);
  const [showNewForecastModal, setShowNewForecastModal] = useState<boolean>(false);
  const [showReconcileModal, setShowReconcileModal] = useState<boolean>(false);
  const [showAddendaModal, setShowAddendaModal] = useState<boolean>(false);
  const [showCloseForecastModal, setShowCloseForecastModal] = useState<boolean>(false);
  const [selectedInvoice, setSelectedInvoice] = useState<AccountsReceivableInvoiceDto | null>(null);
  const [selectedForecast, setSelectedForecast] = useState<CashFlowCollectionForecastDto | null>(null);

  const [newInvoiceForm, setNewInvoiceForm] = useState({
    invoiceFolio: '',
    fiscalUuid: '',
    customerId: 0,
    customerCode: '',
    customerName: '',
    assignmentOrderFolio: '',
    podFolio: '',
    creditDaysAllowed: 30,
    totalAmount: 0,
    currencyCode: 'MXN',
    notes: '',
  });

  const [newForecastForm, setNewForecastForm] = useState({
    periodDescription: '',
    cutoffDateUtc: new Date().toISOString().split('T')[0],
    projectedPaymentDateUtc: new Date(Date.now() + 5 * 86400000).toISOString().split('T')[0],
    notes: '',
    selectedInvoiceIds: [] as number[],
  });

  const [reconcileForm, setReconcileForm] = useState({
    actualCollectedAmount: 0,
    bankReferenceTrackingKey: '',
    reconciledByUsername: user?.fullName || user?.username || '',
    channel: 'TransferenciaSPEI' as CollectionChannel,
    notes: '',
  });

  const [addendaForm, setAddendaForm] = useState({
    addendaType: '' as RetailAddendaType,
    purchaseOrderNumber: '',
    vendorGlnNumber: '',
    deliveryStoreOrCedisCode: '',
    dockAppointmentNumber: '',
    deptNumber: '',
    extraNotes: '',
  });

  const [closeForecastForm, setCloseForecastForm] = useState({
    closedByUsername: user?.fullName || user?.username || '',
    closingNotes: '',
  });

  return {
    user,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedbackMessage,
    setFeedbackMessage,
    dashboard,
    setDashboard,
    agingSummary,
    setAgingSummary,
    invoices,
    setInvoices,
    forecasts,
    setForecasts,
    billingRules,
    setBillingRules,
    searchTerm,
    setSearchTerm,
    bucketFilter,
    setBucketFilter,
    onlyOutstanding,
    setOnlyOutstanding,
    showNewInvoiceModal,
    setShowNewInvoiceModal,
    showNewForecastModal,
    setShowNewForecastModal,
    showReconcileModal,
    setShowReconcileModal,
    showAddendaModal,
    setShowAddendaModal,
    showCloseForecastModal,
    setShowCloseForecastModal,
    selectedInvoice,
    setSelectedInvoice,
    selectedForecast,
    setSelectedForecast,
    newInvoiceForm,
    setNewInvoiceForm,
    newForecastForm,
    setNewForecastForm,
    reconcileForm,
    setReconcileForm,
    addendaForm,
    setAddendaForm,
    closeForecastForm,
    setCloseForecastForm,
  };
}

export type CollectionsAndAgingState = ReturnType<typeof useCollectionsAndAgingState>;
