import { useState } from 'react';
import type {
  FreightInvoiceSummary,
  FreightInvoiceDetail,
  PendingTripToBill,
  CustomerAddendaDefinition,
  FreightBillingConfig,
  FreightBillingStats,
  FreightInvoiceCancellationReason,
  CustomerAddendaType,
  CustomerSummary,
} from '../../types/modular-engine';

export type FreightBillingTab = 'invoices' | 'mass-billing' | 'addendas' | 'cancellations' | 'pac-monitor' | 'config';

export interface AddendaFormState {
  poNumber: string;
  deliveryNote: string;
  storeCedis: string;
}

export interface CancelFormState {
  reasonCode: FreightInvoiceCancellationReason;
  substituteUuid: string;
  reasonDescription: string;
  hasCounterReceipt: boolean;
  isTripSettled: boolean;
}

export interface NewInvoiceFormState {
  customerId: number;
  customerName: string;
  customerRfc: string;
  customerZipCode: string;
  taxRegime: string;
  cfdiUse: string;
  paymentMethod: string;
  paymentForm: string;
  isBorderZone: boolean;
  applyVatRetention: boolean;
  hasAddenda: boolean;
  addendaType: CustomerAddendaType;
  hasCartaPorte: boolean;
}

export const initialAddendaForm: AddendaFormState = {
  poNumber: 'PO-WAL-998811',
  deliveryNote: 'REM-8812',
  storeCedis: 'CEDIS-MEX-01',
};

export const initialCancelForm: CancelFormState = {
  reasonCode: 'Motivo02_ErroresSinRelacion' as FreightInvoiceCancellationReason,
  substituteUuid: '',
  reasonDescription: 'Cancelación autorizada por corrección comercial de ruta.',
  hasCounterReceipt: false,
  isTripSettled: false,
};

export const initialNewInvoiceForm: NewInvoiceFormState = {
  customerId: 0,
  customerName: '',
  customerRfc: '',
  customerZipCode: '',
  taxRegime: '601',
  cfdiUse: 'G03',
  paymentMethod: 'PPD',
  paymentForm: '99',
  isBorderZone: false,
  applyVatRetention: true,
  hasAddenda: true,
  addendaType: 'None' as CustomerAddendaType,
  hasCartaPorte: true,
};

export const useFreightBillingState = () => {
  const [activeTab, setActiveTab] = useState<FreightBillingTab>('invoices');
  const [invoices, setInvoices] = useState<FreightInvoiceSummary[]>([]);
  const [pendingTrips, setPendingTrips] = useState<PendingTripToBill[]>([]);
  const [addendaDefs, setAddendaDefs] = useState<CustomerAddendaDefinition[]>([]);
  const [config, setConfig] = useState<FreightBillingConfig | null>(null);
  const [stats, setStats] = useState<FreightBillingStats | null>(null);
  const [customers, setCustomers] = useState<CustomerSummary[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');
  const [loading, setLoading] = useState<boolean>(false);
  const [actionMessage, setActionMessage] = useState<{ text: string; type: 'success' | 'error' | 'info' } | null>(null);

  const [selectedTripIds, setSelectedTripIds] = useState<number[]>([]);

  const [detailModalInvoice, setDetailModalInvoice] = useState<FreightInvoiceDetail | null>(null);
  const [stampModalInvoice, setStampModalInvoice] = useState<FreightInvoiceSummary | null>(null);
  const [forceFailover, setForceFailover] = useState<boolean>(false);
  const [addendaModalInvoice, setAddendaModalInvoice] = useState<FreightInvoiceSummary | null>(null);
  const [cancelModalInvoice, setCancelModalInvoice] = useState<FreightInvoiceSummary | null>(null);
  const [newInvoiceModalOpen, setNewInvoiceModalOpen] = useState<boolean>(false);

  const [addendaForm, setAddendaForm] = useState<AddendaFormState>(initialAddendaForm);
  const [cancelForm, setCancelForm] = useState<CancelFormState>(initialCancelForm);
  const [newInvoiceForm, setNewInvoiceForm] = useState<NewInvoiceFormState>(initialNewInvoiceForm);

  return {
    activeTab,
    setActiveTab,
    invoices,
    setInvoices,
    pendingTrips,
    setPendingTrips,
    addendaDefs,
    setAddendaDefs,
    config,
    setConfig,
    stats,
    setStats,
    customers,
    setCustomers,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    loading,
    setLoading,
    actionMessage,
    setActionMessage,
    selectedTripIds,
    setSelectedTripIds,
    detailModalInvoice,
    setDetailModalInvoice,
    stampModalInvoice,
    setStampModalInvoice,
    forceFailover,
    setForceFailover,
    addendaModalInvoice,
    setAddendaModalInvoice,
    cancelModalInvoice,
    setCancelModalInvoice,
    newInvoiceModalOpen,
    setNewInvoiceModalOpen,
    addendaForm,
    setAddendaForm,
    cancelForm,
    setCancelForm,
    newInvoiceForm,
    setNewInvoiceForm,
  };
};

export type FreightBillingState = ReturnType<typeof useFreightBillingState>;
