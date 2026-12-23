import React, { useMemo } from 'react';
import { getActiveCompanyId } from '../api/client';
import { VortexButton, useVortexI18n } from '../components/vortex';
import { Receipt, RefreshCw, Plus } from 'lucide-react';
import {
  useVendorInvoicingState,
  useVendorInvoicingOperations,
  createVaultColumns,
  createBatchPostColumns,
  VendorInvoicingSummaryCards,
  VendorInvoicingTabs,
  VendorInvoicingModals,
} from './vendorInvoicing';

export interface VendorInvoicingViewProps {
  companyId?: number;
}

export const VendorInvoicingView: React.FC<VendorInvoicingViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useVendorInvoicingState(companyId);
  const operations = useVendorInvoicingOperations(state, companyId);

  const vaultColumns = useMemo(
    () =>
      createVaultColumns({
        onViewDetail: (inv) => {
          state.setSelectedInvoice(inv);
          state.setShowDetailModal(true);
        },
        onValidateSat: (inv) => {
          state.setSelectedInvoice(inv);
          state.setValidateSatForm((prev) => ({ ...prev, invoiceId: inv.id }));
          state.setShowValidateSatModal(true);
        },
        onAuthorize: (inv) => {
          state.setSelectedInvoice(inv);
          state.setApprovalForm((prev) => ({ ...prev, invoiceId: inv.id }));
          state.setShowApprovalModal(true);
        },
        onCarrier: (inv) => {
          state.setSelectedInvoice(inv);
          state.setCarrierComplementForm((prev) => ({ ...prev, invoiceId: inv.id }));
          state.setShowCarrierComplementModal(true);
        },
        onCancel: (inv) => {
          state.setSelectedInvoice(inv);
          state.setCancellationForm((prev) => ({ ...prev, invoiceId: inv.id }));
          state.setShowCancellationModal(true);
        },
      }),
    [state]
  );

  const batchPostColumns = useMemo(
    () => createBatchPostColumns(state.selectedInvoiceIds, state.toggleSelectInvoice),
    [state.selectedInvoiceIds, state.toggleSelectInvoice]
  );

  return (
    <div className="p-6 space-y-6 bg-[var(--vtx-bgCanvas)] min-h-screen text-[var(--vtx-textPrimary)]">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold flex items-center gap-2 text-[var(--vtx-textPrimary)]">
            <Receipt className="w-7 h-7 text-[var(--vtx-semanticCryoText)]" />
            Bóveda Fiscal de Proveedores CFDI 4.0 & Validación SAT
          </h1>
          <p className="text-sm mt-1 text-[var(--vtx-textMuted)]">
            Validación de timbrado SAT, detección EFOS Artículo 69-B, complementos Carta Porte de fletes y contabilización masiva CXP
          </p>
        </div>
        <div className="flex gap-2">
          <VortexButton variant="secondary" size="md" icon={RefreshCw} onClick={operations.loadData}>
            
            {t('Actualizar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="md"
            icon={Plus}
            onClick={() => state.setShowNewInvoiceModal(true)}
          >
            
            {t('Registrar Factura')}
          </VortexButton>
        </div>
      </div>

      {state.feedbackMessage && (
        <div
          className={`p-3 rounded-xl text-xs font-semibold flex items-center justify-between border ${
            state.feedbackMessage.type === 'success'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
          }`}
        >
          <span>{state.feedbackMessage.text}</span>
          <VortexButton
            size="xs"
            variant="ghost"
            onClick={() => state.setFeedbackMessage(null)}
          >
            ✕
          </VortexButton>
        </div>
      )}

      <VendorInvoicingSummaryCards dashboard={state.dashboard} />

      <VendorInvoicingTabs
        state={state}
        vaultColumns={vaultColumns}
        batchPostColumns={batchPostColumns}
      />

      <VendorInvoicingModals
        state={state}
        operations={operations}
        companyId={companyId}
      />
    </div>
  );
};

export default VendorInvoicingView;
