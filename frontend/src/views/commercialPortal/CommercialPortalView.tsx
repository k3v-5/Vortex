import React, { useEffect, useMemo } from 'react';
import {
  Building2,
  Users,
  FileCheck2,
  AlertTriangle,
  FileText,
  Plus,
  RefreshCw,
  FileSignature,
} from 'lucide-react';
import { useCommercialPortalState } from './useCommercialPortalState';
import { useCommercialPortalOperations } from './useCommercialPortalOperations';
import {
  getAccountsColumns,
  getPortalUsersColumns,
  getEvidencesColumns,
  getIncidentsColumns,
  getStatementsColumns,
} from './commercialPortalColumns';
import { CommercialPortalSummaryCards } from './CommercialPortalSummaryCards';
import { CommercialPortalAccountsTab } from './CommercialPortalAccountsTab';
import { CommercialPortalUsersTab } from './CommercialPortalUsersTab';
import { CommercialPortalEvidencesTab } from './CommercialPortalEvidencesTab';
import { CommercialPortalIncidentsTab } from './CommercialPortalIncidentsTab';
import { CommercialPortalBillingTab } from './CommercialPortalBillingTab';
import { CommercialPortalModals } from './CommercialPortalModals';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';

interface CommercialPortalViewProps {
  companyId?: number;
}

export const CommercialPortalView: React.FC<CommercialPortalViewProps> = () => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useCommercialPortalState();
  const ops = useCommercialPortalOperations(state);

  useEffect(() => {
    ops.loadData();
  }, []);

  useEffect(() => {
    ops.loadTabDetails();
  }, [state.activeTab, state.selectedAccountId, state.selectedIncidentStatusFilter]);

  const accountsColumns = useMemo(
    () =>
      getAccountsColumns(
        tokens,
        (acc) => {
          state.setSelectedAccountForCredit(acc);
          state.setCreditForm({
            accountId: acc.id,
            creditLimitAmount: acc.creditLimitAmount,
            creditDaysAllowed: acc.creditDaysAllowed,
            isCreditBlocked: acc.isCreditBlocked,
            creditBlockReason: acc.creditBlockReason || '',
          });
          state.setShowCreditModal(true);
        },
        (acc) => {
          state.setSelectedAccountId(acc.id);
          state.setActiveTab('portalUsers');
        },
      ),
    [tokens, state],
  );

  const portalUsersColumns = useMemo(() => getPortalUsersColumns(tokens), [tokens]);
  const evidencesColumns = useMemo(() => getEvidencesColumns(tokens), [tokens]);
  const incidentsColumns = useMemo(
    () =>
      getIncidentsColumns(tokens, (inc) => {
        state.setSelectedIncidentForResolve(inc);
        state.setResolveForm({
          incidentId: inc.id,
          resolutionNotes: '',
          finalStatus: 'Resolved',
        });
        state.setShowResolveModal(true);
      }),
    [tokens, state],
  );
  const statementsColumns = useMemo(() => getStatementsColumns(tokens), [tokens]);

  const openBillingModal = () => {
    if (!state.selectedAccountId) return;
    if (state.billingRequirement) {
      state.setBillingForm({
        commercialAccountId: state.selectedAccountId,
        requiresPurchaseOrderRef: state.billingRequirement.requiresPurchaseOrderRef,
        requiresDeliveryProofPod: state.billingRequirement.requiresDeliveryProofPod,
        requiresXmlAddenda: state.billingRequirement.requiresXmlAddenda,
        addendaIdentifier: state.billingRequirement.addendaIdentifier || '',
        defaultCfdiUsageCode: state.billingRequirement.defaultCfdiUsageCode,
        defaultPaymentMethodCode: state.billingRequirement.defaultPaymentMethodCode,
        defaultPaymentTypeCode: state.billingRequirement.defaultPaymentTypeCode,
        requiresAdvanceCopyByEmail: state.billingRequirement.requiresAdvanceCopyByEmail,
        notificationEmails: state.billingRequirement.notificationEmails,
        specificBillingInstructions: state.billingRequirement.specificBillingInstructions || '',
      });
    } else {
      state.setBillingForm({
        commercialAccountId: state.selectedAccountId,
        requiresPurchaseOrderRef: true,
        requiresDeliveryProofPod: true,
        requiresXmlAddenda: false,
        addendaIdentifier: '',
        defaultCfdiUsageCode: 'G03',
        defaultPaymentMethodCode: 'PPD',
        defaultPaymentTypeCode: '03',
        requiresAdvanceCopyByEmail: true,
        notificationEmails: '',
        specificBillingInstructions: '',
      });
    }
    state.setShowBillingModal(true);
  };

  return (
    <PermissionGuard screenKey="Commercial.B2bcommercialaccountDashboard">
      <VortexBlockShell
        blockId="blk-commercialportal"
        code="COM-05"
        title="Portales B2B & Autoservicio Comercial"
        subtitle={t('Directorio maestro de clientes y proveedores, evidencias digitales de entrega (e-POD), trazabilidad de incidencias y timbrado CFDI 4.0.')}
        businessRulesKey="Commercial.Portal"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2.5">
            <VortexButton
              variant="cryo"
              size="sm"
              onClick={() => {
                state.setEvidenceForm(prev => ({ ...prev, commercialAccountId: state.selectedAccountId || 0 }));
                state.setShowEvidenceModal(true);
              }}
            >
              <FileCheck2 className="w-3.5 h-3.5 mr-1" /> Cargar e-POD
            </VortexButton>

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => {
                state.setIncidentForm(prev => ({ ...prev, commercialAccountId: state.selectedAccountId || 0 }));
                state.setShowIncidentModal(true);
              }}
            >
              <AlertTriangle className="w-3.5 h-3.5 mr-1" /> Reclamo
            </VortexButton>

            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setShowAccountModal(true)}
            >
              <Plus className="w-3.5 h-3.5 mr-1" />  {t('Nueva Cuenta')}
            </VortexButton>

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={ops.handleRefresh}
              disabled={state.refreshing || state.loading}
            >
              <RefreshCw className={`w-3.5 h-3.5 mr-1 ${state.refreshing ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {state.error && (
            <VortexErrorState
              title={t('Error en Portal Comercial')}
              message={state.error}
              onRetry={ops.loadData}
            />
          )}

          <CommercialPortalSummaryCards kpis={state.kpis} />

          <VortexTabs
            tabs={[
              { id: 'accounts', label: 'Directorio Comercial', icon: Building2 },
              { id: 'portalUsers', label: 'Usuarios B2B', icon: Users },
              { id: 'evidences', label: 'Evidencias e-POD', icon: FileCheck2 },
              { id: 'incidents', label: 'Mesa de Incidencias', icon: AlertTriangle },
              { id: 'billing', label: 'Requisitos Fiscales & Cartera', icon: FileText },
            ]}
            activeTab={state.activeTab}
            onChangeTab={tab => state.setActiveTab(tab as any)}
          />

          {state.activeTab !== 'accounts' && (
            <div
              className="p-4 rounded-xl flex items-center justify-between gap-4 flex-wrap"
              style={{
                background: tokens.bgElevated,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              <div className="flex items-center gap-3">
                <span className="text-xs font-semibold uppercase tracking-wider" style={{ color: tokens.textMuted }}>
                  Cuenta Seleccionada:
                </span>
                <div className="w-80">
                  <VortexSelect
                    size="sm"
                    value={state.selectedAccountId || ''}
                    onChange={val => state.setSelectedAccountId(Number(val) || undefined)}
                    options={[
                      { value: '', label: '-- Todas las Cuentas Comerciales --' },
                      ...state.accounts.map(acc => ({
                        value: acc.id,
                        label: `${acc.accountCode} - ${acc.legalBusinessName} (${acc.taxIdRfc})`,
                      })),
                    ]}
                  />
                </div>
              </div>

              {state.activeTab === 'billing' && state.selectedAccountId && (
                <VortexButton
                  variant="primary"
                  onClick={openBillingModal}
                >
                  <FileSignature className="w-3.5 h-3.5 mr-1" /> Configurar Requisitos Fiscales
                </VortexButton>
              )}
            </div>
          )}

          {state.activeTab === 'accounts' && (
            <CommercialPortalAccountsTab
              accounts={state.filteredAccounts}
              columns={accountsColumns}
              searchTerm={state.searchTerm}
              onSearchChange={state.setSearchTerm}
              selectedAccountTypeFilter={state.selectedAccountTypeFilter}
              onAccountTypeFilterChange={state.setSelectedAccountTypeFilter}
            />
          )}

          {state.activeTab === 'portalUsers' && (
            <CommercialPortalUsersTab
              portalUsers={state.portalUsers}
              columns={portalUsersColumns}
              selectedAccountId={state.selectedAccountId}
              onNewUser={() => {
                state.setUserForm(prev => ({ ...prev, commercialAccountId: state.selectedAccountId || 0 }));
                state.setShowUserModal(true);
              }}
            />
          )}

          {state.activeTab === 'evidences' && (
            <CommercialPortalEvidencesTab
              evidences={state.evidences}
              columns={evidencesColumns}
            />
          )}

          {state.activeTab === 'incidents' && (
            <CommercialPortalIncidentsTab
              incidents={state.incidents}
              columns={incidentsColumns}
              selectedAccountId={state.selectedAccountId}
              selectedIncidentStatusFilter={state.selectedIncidentStatusFilter}
              onStatusFilterChange={state.setSelectedIncidentStatusFilter}
              onReportIncident={() => {
                state.setIncidentForm(prev => ({ ...prev, commercialAccountId: state.selectedAccountId || 0 }));
                state.setShowIncidentModal(true);
              }}
            />
          )}

          {state.activeTab === 'billing' && (
            <CommercialPortalBillingTab
              billingRequirement={state.billingRequirement}
              statements={state.statements}
              columns={statementsColumns}
            />
          )}
        </div>

        <CommercialPortalModals state={state} ops={ops} />
      </VortexBlockShell>
    </PermissionGuard>
  );
};
