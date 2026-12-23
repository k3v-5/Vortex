import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { useVortexI18n } from '../../components/vortex/VortexI18nContext';
import type {
  CreditNoteSummary,
  CreditNoteDetail,
  PaymentReceiptSummary,
  PaymentReceiptDetail,
  CollectionForecastItem,
  CreditNotesAndRepStats,
} from '../../types/modular-engine';
import {
  CreditNoteAndRepTab,
  ActionMessage,
  NewNoteFormState,
  AuthorizeFormState,
  ApplyFormState,
  NewReceiptFormState,
  initialNewNoteForm,
  initialAuthorizeForm,
  initialApplyForm,
  initialNewReceiptForm,
} from './creditNoteAndRepTypes';

export function useCreditNoteAndRep(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const { t } = useVortexI18n();

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [];
  }, [availableCompanies]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<CreditNoteAndRepTab>('notes');
  const [creditNotes, setCreditNotes] = useState<CreditNoteSummary[]>([]);
  const [paymentReceipts, setPaymentReceipts] = useState<PaymentReceiptSummary[]>([]);
  const [forecastItems, setForecastItems] = useState<CollectionForecastItem[]>([]);
  const [stats, setStats] = useState<CreditNotesAndRepStats | null>(null);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');
  const [loading, setLoading] = useState<boolean>(false);
  const [actionMessage, setActionMessage] = useState<ActionMessage | null>(null);

  const [detailNoteModal, setDetailNoteModal] = useState<CreditNoteDetail | null>(null);
  const [detailReceiptModal, setDetailReceiptModal] = useState<PaymentReceiptDetail | null>(null);
  const [newNoteModalOpen, setNewNoteModalOpen] = useState<boolean>(false);
  const [authorizeModalNote, setAuthorizeModalNote] = useState<CreditNoteSummary | null>(null);
  const [stampNoteModal, setStampNoteModal] = useState<CreditNoteSummary | null>(null);
  const [stampReceiptModal, setStampReceiptModal] = useState<PaymentReceiptSummary | null>(null);
  const [applyModalNote, setApplyModalNote] = useState<CreditNoteSummary | null>(null);
  const [newReceiptModalOpen, setNewReceiptModalOpen] = useState<boolean>(false);
  const [forceFailover, setForceFailover] = useState<boolean>(false);

  const [newNoteForm, setNewNoteForm] = useState<NewNoteFormState>(initialNewNoteForm);
  const [authorizeForm, setAuthorizeForm] = useState<AuthorizeFormState>(initialAuthorizeForm);
  const [applyForm, setApplyForm] = useState<ApplyFormState>(initialApplyForm);
  const [newReceiptForm, setNewReceiptForm] = useState<NewReceiptFormState>(initialNewReceiptForm);

  const isPlatformOwner = Boolean(
    user?.isPlatformOwner || user?.isSuperAdmin || user?.roles?.some((r) => /admin|platformowner/i.test(r))
  );

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [notesRes, receiptsRes, forecastRes, statsRes] = await Promise.all([
        api.getCreditNotes(selectedCompanyId),
        api.getPaymentReceipts(selectedCompanyId),
        api.getCollectionForecast(selectedCompanyId),
        api.getCreditNotesRepStats(selectedCompanyId),
      ]);

      const notes = Array.isArray(notesRes) ? notesRes : (notesRes as any)?.items || [];
      const receipts = Array.isArray(receiptsRes) ? receiptsRes : (receiptsRes as any)?.items || [];
      const forecast = Array.isArray(forecastRes) ? forecastRes : (forecastRes as any)?.items || [];

      setCreditNotes(notes);
      setPaymentReceipts(receipts);
      setForecastItems(forecast);
      setStats(statsRes || null);
      setActionMessage(null);
    } catch (err: any) {
      setActionMessage({
        text: err.message || t('common.errorLoading', 'No se pudieron cargar los datos de la pantalla.'),
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, t]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredNotes = useMemo(() => {
    return creditNotes.filter((n) => {
      const matchesSearch =
        n.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        n.customerName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        n.customerRfc.toLowerCase().includes(searchTerm.toLowerCase()) ||
        (n.fiscalUuid && n.fiscalUuid.toLowerCase().includes(searchTerm.toLowerCase()));

      const matchesStatus =
        statusFilter === 'TODOS' ||
        (statusFilter === 'STAMPED' && n.status === 'Stamped') ||
        (statusFilter === 'DRAFT' && n.status === 'Draft') ||
        (statusFilter === 'REQUIRES_APPROVAL' && n.requiresDualApproval && !n.isApproved);

      return matchesSearch && matchesStatus;
    });
  }, [creditNotes, searchTerm, statusFilter]);

  return {
    user,
    isPlatformOwner,
    companyOptions,
    selectedCompanyId,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    creditNotes,
    filteredNotes,
    paymentReceipts,
    forecastItems,
    stats,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    loading,
    setLoading,
    actionMessage,
    setActionMessage,
    detailNoteModal,
    setDetailNoteModal,
    detailReceiptModal,
    setDetailReceiptModal,
    newNoteModalOpen,
    setNewNoteModalOpen,
    authorizeModalNote,
    setAuthorizeModalNote,
    stampNoteModal,
    setStampNoteModal,
    stampReceiptModal,
    setStampReceiptModal,
    applyModalNote,
    setApplyModalNote,
    newReceiptModalOpen,
    setNewReceiptModalOpen,
    forceFailover,
    setForceFailover,
    newNoteForm,
    setNewNoteForm,
    authorizeForm,
    setAuthorizeForm,
    applyForm,
    setApplyForm,
    newReceiptForm,
    setNewReceiptForm,
    loadData,
  };
}
