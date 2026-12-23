import React, { useState, useMemo } from 'react';
import { Receipt, Plus, RefreshCw, Building } from 'lucide-react';
import {
  VortexButton,
  VortexTabs,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { useVortexTheme } from '../../components/vortex/VortexThemeContext';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { AdvancedBillingMasterReconciliationViewProps, BillingReconciliationTabId } from './types';
import { BillingReconciliationSummaryCards } from './BillingReconciliationSummaryCards';
import { useBillingReconciliationData } from './useBillingReconciliationData';
import { useBillingReconciliationOperations } from './useBillingReconciliationOperations';
import { BillingReconciliationTabsContent } from './BillingReconciliationTabsContent';
import { BillingReconciliationModals } from './BillingReconciliationModals';

export const AdvancedBillingMasterReconciliationView: React.FC<AdvancedBillingMasterReconciliationViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { user, activeCompanyId, availableCompanies, switchCompany } = useAuth();
  const selectedCompanyId = companyId ?? activeCompanyId;

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const { colorMode } = useVortexTheme();
  const isDark = colorMode === 'dark';
  const [activeTab, setActiveTab] = useState<BillingReconciliationTabId>('facturas_master');

  const {
    kpis,
    masterInvoices,
    xmlBatches,
    pendingAlerts,
    reconciliations,
    debitNotes,
    frequencies,
    loading,
    feedbackMessage,
    setFeedbackMessage,
    loadData,
  } = useBillingReconciliationData(selectedCompanyId);

  const operations = useBillingReconciliationOperations({
    selectedCompanyId,
    userName: user?.fullName || user?.username,
    setFeedbackMessage,
    loadData,
  });

  const companySelectOptions = useMemo(() => {
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`,
    }));
  }, [availableCompanies]);

  const activeCompanyName = useMemo(() => {
    return availableCompanies.find((c) => c.id === selectedCompanyId)?.name || 'Empresa Actual';
  }, [availableCompanies, selectedCompanyId]);

  return (
    <PermissionGuard screenKey="Billing.AdvancedbillingmasterinvoiceBrowser">
      <div className={`p-6 space-y-6 min-h-screen ${isDark ? 'bg-[var(--vtx-bgCanvas)] text-[var(--vtx-textPrimary)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]'}`}>
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 border-b border-[var(--vtx-borderStrong)] pb-4">
          <div>
            <div className="flex items-center gap-3">
              <div className="p-2.5 rounded-xl bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] shadow-sm">
                <Receipt className="w-6 h-6" />
              </div>
              <div>
                <h1 className="text-2xl font-bold tracking-tight">Facturación Avanzada Master y Conciliación CFDI</h1>
                <p className="text-sm text-[var(--vtx-textMuted)]">
                  Carga Masiva de XML CFDI 4.0, Auditoría de Documentos Pendientes R2, Conciliación de Pagos REP y Notas de Cargo
                </p>
              </div>
            </div>
          </div>
          <div className="flex items-center gap-3 flex-wrap">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => switchCompany(Number(val))}
                  options={companySelectOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {selectedCompanyId} - {activeCompanyName}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
            >
              <RefreshCw className={`w-4 h-4 mr-2 ${loading ? 'animate-spin' : ''}`} />
              
              {t('Sincronizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => operations.setIsInvoiceModalOpen(true)}
            >
              <Plus className="w-4 h-4 mr-2" />
              Nueva Factura Master
            </VortexButton>
          </div>
        </div>

        {feedbackMessage && (
          <div className="p-3.5 rounded-lg bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] text-sm flex items-center justify-between">
            <span>{feedbackMessage}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setFeedbackMessage(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <BillingReconciliationSummaryCards kpis={kpis} />

        <VortexTabs
          activeTab={activeTab}
          onChange={(tab) => setActiveTab(tab as BillingReconciliationTabId)}
          tabs={[
            { id: 'facturas_master', label: 'Facturas Master CFDI', badge: 'Emisión' },
            { id: 'carga_xml_cfdi', label: 'Carga Masiva XML', badge: 'Ingresos/Egresos' },
            { id: 'doctos_pendientes', label: 'Monitoreo Doctos R2', badge: 'Auditoría' },
            { id: 'conciliacion_pagos', label: 'Conciliación de Pagos', badge: 'REP 2.0' },
            { id: 'notas_cargo', label: 'Notas de Cargo', badge: 'Ajustes' },
            { id: 'frecuencia_config', label: 'Frecuencia y Políticas', badge: 'Control' },
          ]}
        />

        <BillingReconciliationTabsContent
          activeTab={activeTab}
          activeCompanyId={selectedCompanyId}
          masterInvoices={masterInvoices}
          xmlBatches={xmlBatches}
          pendingAlerts={pendingAlerts}
          reconciliations={reconciliations}
          debitNotes={debitNotes}
          frequencies={frequencies}
          onOpenInvoiceModal={() => operations.setIsInvoiceModalOpen(true)}
          onOpenXmlBatchModal={() => operations.setIsXmlBatchModalOpen(true)}
          onOpenReconciliationModal={() => operations.setIsReconciliationModalOpen(true)}
          onOpenDebitNoteModal={() => operations.setIsDebitNoteModalOpen(true)}
          onOpenFrequencyModal={() => operations.setIsFrequencyModalOpen(true)}
          onStampInvoice={(inv) => {
            operations.setSelectedInvoiceId(inv.id);
            operations.setIsStampModalOpen(true);
          }}
          onCancelInvoice={(inv) => {
            operations.setSelectedInvoiceId(inv.id);
            operations.setIsCancelModalOpen(true);
          }}
          onResolveAlert={(id) => {
            operations.setSelectedAlertId(id);
            operations.setIsResolveAlertModalOpen(true);
          }}
          onApproveDebitNote={(id) => operations.handleApproveDebitNote(id)}
        />

        <BillingReconciliationModals
          isInvoiceModalOpen={operations.isInvoiceModalOpen}
          setIsInvoiceModalOpen={operations.setIsInvoiceModalOpen}
          invoiceForm={operations.invoiceForm}
          setInvoiceForm={operations.setInvoiceForm}
          handleCreateInvoice={operations.handleCreateInvoice}
          isStampModalOpen={operations.isStampModalOpen}
          setIsStampModalOpen={operations.setIsStampModalOpen}
          stampForm={operations.stampForm}
          setStampForm={operations.setStampForm}
          handleStampInvoice={operations.handleStampInvoice}
          isCancelModalOpen={operations.isCancelModalOpen}
          setIsCancelModalOpen={operations.setIsCancelModalOpen}
          cancelForm={operations.cancelForm}
          setCancelForm={operations.setCancelForm}
          handleCancelInvoice={operations.handleCancelInvoice}
          isXmlBatchModalOpen={operations.isXmlBatchModalOpen}
          setIsXmlBatchModalOpen={operations.setIsXmlBatchModalOpen}
          xmlBatchForm={operations.xmlBatchForm}
          setXmlBatchForm={operations.setXmlBatchForm}
          handleCreateXmlBatch={operations.handleCreateXmlBatch}
          isResolveAlertModalOpen={operations.isResolveAlertModalOpen}
          setIsResolveAlertModalOpen={operations.setIsResolveAlertModalOpen}
          resolveAlertForm={operations.resolveAlertForm}
          setResolveAlertForm={operations.setResolveAlertForm}
          handleResolveAlert={operations.handleResolveAlert}
          isReconciliationModalOpen={operations.isReconciliationModalOpen}
          setIsReconciliationModalOpen={operations.setIsReconciliationModalOpen}
          reconciliationForm={operations.reconciliationForm}
          setReconciliationForm={operations.setReconciliationForm}
          handleCreateReconciliation={operations.handleCreateReconciliation}
          isDebitNoteModalOpen={operations.isDebitNoteModalOpen}
          setIsDebitNoteModalOpen={operations.setIsDebitNoteModalOpen}
          debitNoteForm={operations.debitNoteForm}
          setDebitNoteForm={operations.setDebitNoteForm}
          handleCreateDebitNote={operations.handleCreateDebitNote}
          isFrequencyModalOpen={operations.isFrequencyModalOpen}
          setIsFrequencyModalOpen={operations.setIsFrequencyModalOpen}
          frequencyForm={operations.frequencyForm}
          setFrequencyForm={operations.setFrequencyForm}
          handleCreateFrequency={operations.handleCreateFrequency}
        />
      </div>
    </PermissionGuard>
  );
};

export default AdvancedBillingMasterReconciliationView;
