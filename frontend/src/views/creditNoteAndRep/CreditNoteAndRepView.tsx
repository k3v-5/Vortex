import React, { useMemo } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useVortexI18n } from '../../components/vortex/VortexI18nContext';
import {
  FileText,
  CreditCard,
  RefreshCw,
  ShieldAlert,
  DollarSign,
  Building,
} from 'lucide-react';
import { useCreditNoteAndRep } from './useCreditNoteAndRep';
import { useCreditNoteAndRepOperations } from './useCreditNoteAndRepOperations';
import { getNoteColumns, getApplicationColumns } from './creditNoteColumns';
import { getReceiptColumns, getForecastColumns } from './paymentReceiptColumns';
import { CreditNoteAndRepSummaryCards } from './CreditNoteAndRepSummaryCards';
import { CreditNoteAndRepTabs } from './CreditNoteAndRepTabs';
import { NewCreditNoteModal } from './NewCreditNoteModal';
import {
  AuthorizeCreditNoteModal,
  StampCreditNoteModal,
  ApplyCreditNoteModal,
} from './CreditNoteAndRepModalsPart1';
import {
  NewPaymentReceiptModal,
  StampPaymentReceiptModal,
} from './NewPaymentReceiptModal';
import {
  DetailCreditNoteModal,
  DetailPaymentReceiptModal,
} from './CreditNoteAndRepDetailModals';

interface CreditNoteAndRepViewProps {
  companyId?: number;
}

export const CreditNoteAndRepView: React.FC<CreditNoteAndRepViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useCreditNoteAndRep(companyId);
  const operations = useCreditNoteAndRepOperations(state);

  const {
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
  } = state;

  const noteColumns = useMemo(
    () =>
      getNoteColumns({
        onOpenDetail: operations.handleOpenDetailNote,
        onAuthorize: (n) => setAuthorizeModalNote(n),
        onStamp: (n) => setStampNoteModal(n),
        onApply: (n) => {
          setApplyModalNote(n);
          setApplyForm({
            ...applyForm,
            amountToApply: n.availableBalance,
          });
        },
        applyForm,
        setApplyForm,
      }),
    [operations, setAuthorizeModalNote, setStampNoteModal, setApplyModalNote, applyForm, setApplyForm]
  );

  const applicationColumns = useMemo(() => getApplicationColumns(), []);

  const receiptColumns = useMemo(
    () =>
      getReceiptColumns({
        onOpenDetail: operations.handleOpenDetailReceipt,
        onStamp: (r) => setStampReceiptModal(r),
      }),
    [operations, setStampReceiptModal]
  );

  const forecastColumns = useMemo(() => getForecastColumns(), []);

  const tabs = [
    { id: 'notes', label: "Notas de Crédito (Egreso 'E')", icon: FileText },
    { id: 'applications', label: 'Aplicación a Facturas', icon: DollarSign },
    { id: 'receipts', label: 'Recibos de Pago (REP 2.0)', icon: CreditCard },
    { id: 'forecast', label: 'Pronóstico y Cartera', icon: Building },
    { id: 'sat-concepts', label: 'Conceptos SAT & Políticas', icon: ShieldAlert },
  ];

  return (
    <PermissionGuard screenKey="Billing.CreditNoteBrowser">
      <VortexBlockShell
        blockId="blk-creditnoteandrep"
        code="BIL-08"
        title={t('billing.creditNoteAndRep.title', 'Notas de Crédito CFDI 4.0 & Complementos REP 2.0')}
        subtitle={t('billing.creditNoteAndRep.subtitle', 'Emisión tipo Egreso (E), Aplicación de Saldos y Recibos de Pago (REP 2.0)')}
        businessRulesKey="Billing.CreditNoteAndRep"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || 'Empresa Activa'}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={loadData}
              loading={loading} disabled={loading}
              title={t('common.refresh', 'Refrescar datos')}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {actionMessage && actionMessage.type === 'error' && (
            <VortexErrorState
              title={t('billing.creditNoteAndRep.errorTitle', 'Error en Notas de Crédito & REP')}
              message={actionMessage.text}
              onRetry={loadData}
            />
          )}

          {actionMessage && actionMessage.type !== 'error' && (
            <div
              className={`p-4 rounded-xl border flex items-center justify-between ${
                actionMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCryoBg)] border-[var(--vtx-semanticCryoBorder)] text-[var(--vtx-semanticCryoText)]'
              }`}
            >
              <div className="flex items-center gap-3">
                <span className="text-sm font-medium">{actionMessage.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => setActionMessage(null)}
              >
                ✕
              </VortexButton>
            </div>
          )}

          <CreditNoteAndRepSummaryCards
            stats={stats}
            creditNotes={creditNotes}
            paymentReceipts={paymentReceipts}
            forecastItems={forecastItems}
          />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChangeTab={(tabId) => setActiveTab(tabId as typeof activeTab)}
          />

          <CreditNoteAndRepTabs
            activeTab={activeTab}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            statusFilter={statusFilter}
            setStatusFilter={setStatusFilter}
            onOpenNewNote={() => setNewNoteModalOpen(true)}
            onOpenNewReceipt={() => setNewReceiptModalOpen(true)}
            filteredNotes={filteredNotes}
            creditNotes={creditNotes}
            paymentReceipts={paymentReceipts}
            forecastItems={forecastItems}
            noteColumns={noteColumns}
            applicationColumns={applicationColumns}
            receiptColumns={receiptColumns}
            forecastColumns={forecastColumns}
          />

          <NewCreditNoteModal
            isOpen={newNoteModalOpen}
            onClose={() => setNewNoteModalOpen(false)}
            onSubmit={operations.handleCreateNote}
            form={newNoteForm}
            setForm={setNewNoteForm}
            loading={loading}
          />

          <AuthorizeCreditNoteModal
            note={authorizeModalNote}
            onClose={() => setAuthorizeModalNote(null)}
            onConfirm={operations.handleAuthorizeNote}
            form={authorizeForm}
            setForm={setAuthorizeForm}
            loading={loading}
          />

          <StampCreditNoteModal
            note={stampNoteModal}
            onClose={() => setStampNoteModal(null)}
            onConfirm={operations.handleStampNote}
            forceFailover={forceFailover}
            setForceFailover={setForceFailover}
            loading={loading}
          />

          <ApplyCreditNoteModal
            note={applyModalNote}
            onClose={() => setApplyModalNote(null)}
            onSubmit={operations.handleApplyNote}
            form={applyForm}
            setForm={setApplyForm}
            loading={loading}
          />

          <NewPaymentReceiptModal
            isOpen={newReceiptModalOpen}
            onClose={() => setNewReceiptModalOpen(false)}
            onSubmit={operations.handleCreateReceipt}
            form={newReceiptForm}
            setForm={setNewReceiptForm}
            loading={loading}
          />

          <StampPaymentReceiptModal
            receipt={stampReceiptModal}
            onClose={() => setStampReceiptModal(null)}
            onConfirm={operations.handleStampReceipt}
            forceFailover={forceFailover}
            setForceFailover={setForceFailover}
            loading={loading}
          />

          <DetailCreditNoteModal
            detail={detailNoteModal}
            onClose={() => setDetailNoteModal(null)}
          />

          <DetailPaymentReceiptModal
            detail={detailReceiptModal}
            onClose={() => setDetailReceiptModal(null)}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
