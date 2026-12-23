import React, { useEffect, useMemo } from 'react';
import {
  Truck,
  FileText,
  TrendingDown,
  Navigation,
  Clock,
  Layers,
  AlertTriangle,
  CheckCircle2,
  Search,
  Plus,
  RefreshCw,
  Zap,
  Tag,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexTabs,
 useVortexI18n, } from '../components/vortex';
import {
  useFixedAssetAndDepreciationState,
  useFixedAssetAndDepreciationOperations,
  createDisposalsColumns,
  createDepreciationColumns,
  createIdleUnitsColumns,
  FixedAssetAndDepreciationSummaryCards,
  FixedAssetAndDepreciationTabs,
  FixedAssetDisposalAndAcquisitionModals,
  FixedAssetDepreciationAndDispatchModals,
  FixedAssetCatalogModals,
  FixedAssetAndDepreciationTab,
} from './fixedAssetAndDepreciation';

interface FixedAssetAndDepreciationViewProps {
  companyId?: number;
}

export const FixedAssetAndDepreciationView: React.FC<
  FixedAssetAndDepreciationViewProps
> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const activeCompanyId = companyId ?? getActiveCompanyId();

  const state = useFixedAssetAndDepreciationState();
  const operations = useFixedAssetAndDepreciationOperations(
    activeCompanyId,
    actorName,
    state
  );

  useEffect(() => {
    operations.loadData();
  }, [operations.loadData]);

  const disposalsColumns = useMemo(
    () =>
      createDisposalsColumns(
        operations.handleStampDisposal,
        (id: number) => {
          state.setSelectedDisposalId(id);
          state.setShowCancelDisposalModal(true);
        }
      ),
    [operations.handleStampDisposal, state]
  );

  const depreciationColumns = useMemo(
    () =>
      createDepreciationColumns((id: number) => {
        state.setSelectedDepreciationId(id);
        state.setShowCancelDepreciationModal(true);
      }),
    [state]
  );

  const idleUnitsColumns = useMemo(
    () =>
      createIdleUnitsColumns((unit) => {
        state.setSelectedIdleUnit(unit);
        state.setShowAuthorizeDispatchModal(true);
      }),
    [state]
  );

  return (
    <VortexBlockShell
      blockId="blk-fixedassetanddepreciation"
      code="MST-06"
      title={t('Activos Fijos, Enajenación, Depreciación y Telemetría')}
      subtitle={t('Gobernanza Maestra e Integridad Contable · Clasificación de Activos, Facturación CFDI 4.0, Pólizas LISR y Monitoreo GPS')}
      businessRulesKey="Master.FixedAssetAndDepreciation"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        {state.toastMessage && (
          <div
            className={`fixed bottom-5 right-5 z-50 px-4 py-3 rounded-lg shadow-xl text-sm flex items-center gap-3 transition-all ${
              state.toastMessage.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                : state.toastMessage.type === 'error'
                ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
                : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
            }`}
          >
            {state.toastMessage.type === 'success' && (
              <CheckCircle2 className="w-5 h-5" />
            )}
            {state.toastMessage.type === 'error' && (
              <AlertTriangle className="w-5 h-5" />
            )}
            {state.toastMessage.type === 'info' && <Zap className="w-5 h-5" />}
            <span>{state.toastMessage.text}</span>
          </div>
        )}

        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-6 rounded-xl">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div className="flex items-center gap-4">
              <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl text-[var(--vtx-semanticCryoText)]">
                <Truck className="w-8 h-8" />
              </div>
              <div>
                <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)] tracking-tight">
                  Activos Fijos, Enajenación & Telemetría
                </h1>
                <p className="text-sm text-[var(--vtx-textMuted)] mt-1">
                  Ciclo de vida de activos corporativos: clasificación, facturación CFDI 4.0, pólizas de depreciación contable LISR y rastreo GPS.
                </p>
              </div>
            </div>

            <div className="flex items-center gap-3">
              <VortexButton
                variant="secondary"
                size="sm"
                icon={RefreshCw}
                onClick={operations.loadData}
                loading={state.loading} disabled={state.loading}
                title={t('Refrescar datos')}
              />
            </div>
          </div>

          <div className="mt-6">
            <FixedAssetAndDepreciationSummaryCards kpis={state.kpis} />
          </div>

          <div className="mt-6 border-b border-[var(--vtx-borderDefault)] -mb-6">
            <VortexTabs
              activeTab={state.activeTab}
              onChange={(tab) =>
                state.setActiveTab(tab as FixedAssetAndDepreciationTab)
              }
              tabs={[
                {
                  id: 'disposals',
                  label: 'Facturación & Enajenación (CFDI 4.0)',
                  icon: FileText,
                },
                {
                  id: 'depreciation',
                  label: 'Depreciación Contable Mensual',
                  icon: TrendingDown,
                },
                {
                  id: 'telemetry',
                  label: 'Telemetría & Rastreo GPS',
                  icon: Navigation,
                },
                {
                  id: 'idleUnits',
                  label: 'Unidades Detenidas & Patios',
                  icon: Clock,
                  badge: state.idleUnits.some(
                    (u) => !u.isAuthorizedToDispatch
                  )
                    ? '!'
                    : undefined,
                },
                {
                  id: 'catalogs',
                  label: 'Catálogos & Proveedores',
                  icon: Layers,
                },
              ]}
            />
          </div>
        </div>

        <div className="flex-1 p-6 space-y-6">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div className="w-full sm:w-80">
              <VortexInput
                placeholder={t('Buscar por folio, económico o RFC...')}
                value={state.searchTerm}
                onChange={(val) => state.setSearchTerm(val)}
                icon={Search}
              />
            </div>

            <div className="flex items-center gap-2 w-full sm:w-auto">
              {state.activeTab === 'disposals' && (
                <VortexButton
                  variant="primary"
                  icon={Plus}
                  onClick={() => state.setShowCreateDisposalModal(true)}
                >
                  Nueva Factura de Activo
                </VortexButton>
              )}

              {state.activeTab === 'depreciation' && (
                <VortexButton
                  variant="primary"
                  icon={TrendingDown}
                  onClick={() => state.setShowDepreciationModal(true)}
                >
                  
                  {t('Calcular Depreciación Mensual')}
                </VortexButton>
              )}

              {state.activeTab === 'catalogs' && (
                <div className="flex items-center gap-2">
                  <VortexButton
                    variant="secondary"
                    icon={Plus}
                    onClick={() => state.setShowCreateTypeModal(true)}
                  >
                    Tipo de Activo
                  </VortexButton>
                  <VortexButton
                    variant="secondary"
                    icon={Tag}
                    onClick={() => state.setShowCreateConceptModal(true)}
                  >
                    
                    {t('Concepto')}
                  </VortexButton>
                  <VortexButton
                    variant="primary"
                    icon={Plus}
                    onClick={() => state.setShowAcquisitionModal(true)}
                  >
                    Factura Proveedor
                  </VortexButton>
                </div>
              )}
            </div>
          </div>

          <FixedAssetAndDepreciationTabs
            activeTab={state.activeTab}
            searchTerm={state.searchTerm}
            disposalInvoices={state.disposalInvoices}
            disposalsColumns={disposalsColumns}
            depreciationLedgers={state.depreciationLedgers}
            depreciationColumns={depreciationColumns}
            telemetryPositions={state.telemetryPositions}
            idleUnits={state.idleUnits}
            idleUnitsColumns={idleUnitsColumns}
            assetTypes={state.assetTypes}
            acquisitionInvoices={state.acquisitionInvoices}
          />
        </div>

        <FixedAssetDisposalAndAcquisitionModals
          showCreateDisposalModal={state.showCreateDisposalModal}
          setShowCreateDisposalModal={state.setShowCreateDisposalModal}
          handleCreateDisposal={operations.handleCreateDisposal}
          disposalForm={state.disposalForm}
          setDisposalForm={state.setDisposalForm}
          invoiceConcepts={state.invoiceConcepts}
          showCancelDisposalModal={state.showCancelDisposalModal}
          setShowCancelDisposalModal={state.setShowCancelDisposalModal}
          handleCancelDisposal={operations.handleCancelDisposal}
          cancelDisposalReason={state.cancelDisposalReason}
          setCancelDisposalReason={state.setCancelDisposalReason}
          cancelDisposalToken={state.cancelDisposalToken}
          setCancelDisposalToken={state.setCancelDisposalToken}
          showAcquisitionModal={state.showAcquisitionModal}
          setShowAcquisitionModal={state.setShowAcquisitionModal}
          handleRegisterAcquisition={operations.handleRegisterAcquisition}
          acquisitionForm={state.acquisitionForm}
          setAcquisitionForm={state.setAcquisitionForm}
        />

        <FixedAssetDepreciationAndDispatchModals
          showDepreciationModal={state.showDepreciationModal}
          setShowDepreciationModal={state.setShowDepreciationModal}
          handleGenerateDepreciation={operations.handleGenerateDepreciation}
          depreciationForm={state.depreciationForm}
          setDepreciationForm={state.setDepreciationForm}
          showCancelDepreciationModal={state.showCancelDepreciationModal}
          setShowCancelDepreciationModal={state.setShowCancelDepreciationModal}
          handleCancelDepreciation={operations.handleCancelDepreciation}
          cancelDepreciationReason={state.cancelDepreciationReason}
          setCancelDepreciationReason={state.setCancelDepreciationReason}
          cancelDepreciationToken={state.cancelDepreciationToken}
          setCancelDepreciationToken={state.setCancelDepreciationToken}
          showAuthorizeDispatchModal={state.showAuthorizeDispatchModal}
          setShowAuthorizeDispatchModal={state.setShowAuthorizeDispatchModal}
          handleAuthorizeDispatch={operations.handleAuthorizeDispatch}
          selectedIdleUnit={state.selectedIdleUnit}
          dispatchRemarks={state.dispatchRemarks}
          setDispatchRemarks={state.setDispatchRemarks}
        />

        <FixedAssetCatalogModals
          showCreateTypeModal={state.showCreateTypeModal}
          setShowCreateTypeModal={state.setShowCreateTypeModal}
          handleCreateType={operations.handleCreateType}
          typeForm={state.typeForm}
          setTypeForm={state.setTypeForm}
          showCreateConceptModal={state.showCreateConceptModal}
          setShowCreateConceptModal={state.setShowCreateConceptModal}
          handleCreateConcept={operations.handleCreateConcept}
          conceptForm={state.conceptForm}
          setConceptForm={state.setConceptForm}
        />
      </div>
    </VortexBlockShell>
  );
};
