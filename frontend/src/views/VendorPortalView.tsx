import React, { useMemo } from 'react';
import { Truck, RefreshCw, CheckCircle2, AlertTriangle, Clock } from 'lucide-react';
import { useAuth } from '../contexts/AuthContext';
import { getActiveCompanyId } from '../api/client';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../components/vortex';
import {
  useVendorPortalState,
  useVendorPortalOperations,
  createDockAppointmentColumns,
  createPreInvoiceColumns,
  VendorPortalSummaryCards,
  VendorPortalTabs,
  VendorPortalModals,
} from './vendorPortal';

export interface VendorPortalViewProps {
  companyId?: number;
}

export const VendorPortalView: React.FC<VendorPortalViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const state = useVendorPortalState(companyId);
  const operations = useVendorPortalOperations(state, companyId, user);

  const appointmentsColumns = useMemo(
    () => createDockAppointmentColumns(operations.handleCheckInAppointment),
    [operations.handleCheckInAppointment]
  );

  const preInvoicesColumns = useMemo(
    () =>
      createPreInvoiceColumns(
        operations.handleAuthorizePreInvoice,
        (inv) => {
          state.setSelectedSubmissionForObs(inv);
          state.setObservationPayload({
            submissionId: inv.id,
            subject: 'Aclaración de Factura',
            comment: '',
            isInternalOnly: false,
            createdByRole: 'AUDITOR_CXP',
          });
        }
      ),
    [operations.handleAuthorizePreInvoice, state]
  );

  return (
    <VortexBlockShell
      blockId="blk-vendorportal"
      code="COM-05"
      title="Portal de Proveedores Externos & Autogestión de Citas"
      subtitle={t('Gestión Comercial y Proveedores · Pre-Validación Fiscal SAT CFDI 4.0, Three-Way Match, Cumplimiento Seguridad y Programación de Andenes')}
      businessRulesKey="Commercial.VendorPortal"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div className="flex items-center gap-3">
              <span className="p-2 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded-lg">
                <Truck className="w-6 h-6" />
              </span>
              <div>
                <h1 className="text-xl font-bold text-[var(--vtx-textPrimary)]">
                  Portal de Proveedores Externos & Autogestión de Citas (Dock Scheduling)
                </h1>
                <p className="text-sm text-[var(--vtx-textMuted)]">
                  Pre-Validación Fiscal SAT CFDI 4.0 • Three-Way Match • Programación y Control de Rampas
                </p>
              </div>
            </div>

            <div className="flex items-center gap-3">
              <VortexButton
                variant="secondary"
                icon={RefreshCw}
                onClick={operations.loadData}
                loading={state.loading} disabled={state.loading}
                title={t('Refrescar datos')}
              />
            </div>
          </div>
        </div>

        {state.notification && (
          <div
            className={`p-4 rounded-xl border flex items-center justify-between ${
              state.notification.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : state.notification.type === 'error'
                ? 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
                : 'bg-[var(--vtx-semanticCryoBg)] border-[var(--vtx-semanticCryoBorder)] text-[var(--vtx-semanticCryoText)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {state.notification.type === 'success' ? (
                <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              ) : state.notification.type === 'error' ? (
                <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              ) : (
                <Clock className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              )}
              <span className="font-medium text-sm">{state.notification.message}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setNotification(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <VendorPortalSummaryCards dashboard={state.dashboard} />

        <VendorPortalTabs
          state={state}
          appointmentsColumns={appointmentsColumns}
          preInvoicesColumns={preInvoicesColumns}
        />

        <VendorPortalModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};

export default VendorPortalView;
