import React, { useEffect, useMemo } from 'react';
import { Truck, Disc, ShieldCheck, RefreshCw, CheckCircle2 } from 'lucide-react';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import {
  useFixedAssetAndTireState,
  useFixedAssetAndTireOperations,
  FixedAssetAndTireTab,
  createFixedAssetColumns,
  createTireAssetColumns,
  FixedAssetAndTireSummaryCards,
  FixedAssetAndTireTabs,
  FixedAssetModals,
  FixedAssetTireCreateAndMountModals,
  FixedAssetTireInspectAndRetreadModals,
  FixedAssetInsuranceModal,
} from './fixedAssetAndTire';

interface FixedAssetAndTireViewProps {
  companyId: number;
}

export const FixedAssetAndTireView: React.FC<FixedAssetAndTireViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useFixedAssetAndTireState(companyId);
  const ops = useFixedAssetAndTireOperations(companyId, state);

  useEffect(() => {
    ops.loadData();
  }, [ops.loadData]);

  const tabsConfig = useMemo(
    () => [
      { id: 'assets', label: 'Fixed Assets & Depreciation', icon: Truck },
      {
        id: 'tires',
        label: `Tire Management & Casings (${state.summary?.totalActiveTires ?? 0})`,
        icon: Disc,
      },
      {
        id: 'insurance',
        label: `Vehicle Insurance Policies (${state.summary?.totalInsurancePolicies ?? 0})`,
        icon: ShieldCheck,
      },
    ],
    [state.summary?.totalActiveTires, state.summary?.totalInsurancePolicies]
  );

  const assetsColumns = useMemo(
    () =>
      createFixedAssetColumns({
        onDepreciate: (asset) => {
          state.setSelectedAssetForDepreciation(asset);
          state.setDepreciationData({
            ...state.depreciationData,
            fixedAssetId: asset.id,
          });
          state.setIsDepreciateModalOpen(true);
        },
      }),
    [state]
  );

  const tiresColumns = useMemo(
    () =>
      createTireAssetColumns({
        onInspect: (tire) => {
          state.setSelectedTireForInspection(tire);
          state.setInspectionData({
            ...state.inspectionData,
            tireAssetId: tire.id,
          });
          state.setIsInspectModalOpen(true);
        },
        onMount: (tire) => {
          state.setSelectedTireForMount(tire);
          state.setMountData({
            ...state.mountData,
            tireAssetId: tire.id,
          });
          state.setIsMountModalOpen(true);
        },
        onRetread: (tire) => {
          state.setSelectedTireForRetread(tire);
          state.setRetreadData({
            ...state.retreadData,
            tireAssetId: tire.id,
          });
          state.setIsRetreadModalOpen(true);
        },
      }),
    [state]
  );

  return (
    <VortexBlockShell
      blockId="blk-fixed-assets-tires"
      code="AST-01"
      title={t('Activos Fijos, Llantas y Seguros de Flota')}
      subtitle={t('Contabilidad de depreciación de activos (Art. 34 LISR), seguimiento milimétrico del ciclo de cascos de llantas y administración de pólizas de seguro de flota comercial.')}
      businessRulesKey="Master.Assets"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-2">
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => ops.loadData()}
            title={t('Refrescar datos de activos y llantas')}
          >
            <RefreshCw className={`w-4 h-4 ${state.loading ? 'animate-spin' : ''}`} />
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-6">
        {state.errorMsg && (
          <VortexErrorState
            title={t('Error al cargar activos fijos y llantas')}
            message={state.errorMsg}
            onRetry={() => ops.loadData()}
          />
        )}

        {state.successMsg && (
          <div
            className="p-3.5 rounded-[6px] border flex items-center justify-between text-xs"
            style={{
              backgroundColor: tokens.semanticOkBg,
              borderColor: tokens.semanticOkBorder,
              color: tokens.semanticOkText,
            }}
          >
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-4 h-4 shrink-0" />
              <span className="font-semibold">{state.successMsg}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setSuccessMsg(null)}
              className="font-bold underline ml-2"
            >
              Dismiss
            </VortexButton>
          </div>
        )}

        <FixedAssetAndTireSummaryCards summary={state.summary} />

        <VortexTabs
          tabs={tabsConfig}
          activeTab={state.activeTab}
          onChangeTab={(tabId) => state.setActiveTab(tabId as FixedAssetAndTireTab)}
        />

        <FixedAssetAndTireTabs
          activeTab={state.activeTab}
          assets={state.assets}
          assetTypeFilter={state.assetTypeFilter}
          setAssetTypeFilter={state.setAssetTypeFilter}
          onOpenCreateAsset={() => state.setIsCreateAssetModalOpen(true)}
          assetsColumns={assetsColumns}
          tires={state.tires}
          conditionFilter={state.conditionFilter}
          setConditionFilter={state.setConditionFilter}
          onOpenCreateTire={() => state.setIsCreateTireModalOpen(true)}
          tiresColumns={tiresColumns}
          insurancePolicies={state.insurancePolicies}
          onOpenCreatePolicy={() => state.setIsCreatePolicyModalOpen(true)}
        />

        <FixedAssetModals
          isCreateAssetModalOpen={state.isCreateAssetModalOpen}
          onCloseCreateAssetModal={() => state.setIsCreateAssetModalOpen(false)}
          newAsset={state.newAsset}
          setNewAsset={state.setNewAsset}
          onCreateAsset={ops.handleCreateAsset}
          isDepreciateModalOpen={state.isDepreciateModalOpen}
          onCloseDepreciateModal={() => state.setIsDepreciateModalOpen(false)}
          selectedAssetForDepreciation={state.selectedAssetForDepreciation}
          depreciationData={state.depreciationData}
          setDepreciationData={state.setDepreciationData}
          onExecuteDepreciation={ops.handleExecuteDepreciation}
          loading={state.loading}
        />

        <FixedAssetTireCreateAndMountModals
          isCreateTireModalOpen={state.isCreateTireModalOpen}
          onCloseCreateTireModal={() => state.setIsCreateTireModalOpen(false)}
          newTire={state.newTire}
          setNewTire={state.setNewTire}
          onCreateTire={ops.handleCreateTire}
          isMountModalOpen={state.isMountModalOpen}
          onCloseMountModal={() => state.setIsMountModalOpen(false)}
          selectedTireForMount={state.selectedTireForMount}
          mountData={state.mountData}
          setMountData={state.setMountData}
          onMountTire={ops.handleMountTire}
          loading={state.loading}
        />

        <FixedAssetTireInspectAndRetreadModals
          isInspectModalOpen={state.isInspectModalOpen}
          onCloseInspectModal={() => state.setIsInspectModalOpen(false)}
          selectedTireForInspection={state.selectedTireForInspection}
          inspectionData={state.inspectionData}
          setInspectionData={state.setInspectionData}
          onInspectTire={ops.handleInspectTire}
          isRetreadModalOpen={state.isRetreadModalOpen}
          onCloseRetreadModal={() => state.setIsRetreadModalOpen(false)}
          selectedTireForRetread={state.selectedTireForRetread}
          retreadData={state.retreadData}
          setRetreadData={state.setRetreadData}
          onRetreadTire={ops.handleRetreadTire}
          loading={state.loading}
        />

        <FixedAssetInsuranceModal
          isCreatePolicyModalOpen={state.isCreatePolicyModalOpen}
          onCloseCreatePolicyModal={() => state.setIsCreatePolicyModalOpen(false)}
          newPolicy={state.newPolicy}
          setNewPolicy={state.setNewPolicy}
          onCreatePolicy={ops.handleCreatePolicy}
          loading={state.loading}
        />
      </div>
    </VortexBlockShell>
  );
};
