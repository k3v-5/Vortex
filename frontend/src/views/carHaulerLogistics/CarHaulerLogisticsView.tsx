import React, { useState } from 'react';
import {
  Truck,
  FileText,
  AlertTriangle,
  DollarSign,
  Layers,
  Search,
  Building,
  X
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexSelect,
  VortexTabs,
  VortexButton,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import { CarHaulerLogisticsTab, CarHaulerLogisticsViewProps } from './types';
import { useCarHaulerData } from './useCarHaulerData';
import { useCarHaulerOperations } from './useCarHaulerOperations';
import { CarHaulerSummaryCards } from './CarHaulerSummaryCards';
import { getVinsColumns, getManifestsColumns } from './carHaulerColumns';
import { CarHaulerStowageTab } from './CarHaulerStowageTab';
import { CarHaulerVinsTab } from './CarHaulerVinsTab';
import { CarHaulerDamagesTab } from './CarHaulerDamagesTab';
import {
  CarHaulerManifestsTab,
  CarHaulerBillingTab,
  CarHaulerBrowsersTab
} from './CarHaulerManifestsAndBillingTab';
import { CarHaulerModals } from './CarHaulerModals';

export const CarHaulerLogisticsView: React.FC<CarHaulerLogisticsViewProps> = ({
  companyId: propCompanyId
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const [activeTab, setActiveTab] = useState<CarHaulerLogisticsTab>('stowage');

  const {
    companyId,
    handleCompanyChange,
    companyOptions,
    kpis,
    carriers,
    vins,
    filteredVins,
    assignments,
    selectedAssignment,
    setSelectedAssignment,
    claims,
    manifests,
    loadData,
    vinSearch,
    setVinSearch,
    vinStatusFilter,
    setVinStatusFilter,
    activeBrowserKey,
    setActiveBrowserKey,
    error,
    setError,
  } = useCarHaulerData(propCompanyId);

  const operations = useCarHaulerOperations({
    companyId,
    selectedAssignment,
    loadData,
    setSelectedAssignment
  });

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const vinsColumns = getVinsColumns({
    onReassign: (v) => {
      operations.setSelectedVinForAction(v);
      operations.setShowChangeDealerModal(true);
    },
    onAddDamage: (v) => {
      operations.setDamageForm((prev) => ({ ...prev, vinId: v.id }));
      operations.setShowDamageModal(true);
    }
  });

  const manifestsColumns = getManifestsColumns({
    onRegisterPod: (m) => {
      operations.setSelectedManifestForAction(m);
      operations.setShowCompleteDeliveryModal(true);
    }
  });

  return (
    <VortexBlockShell
      blockId="blk-carhaulerlogistics"
      code="FLT-02"
      title={t('Logística Especializada de Madrinas y Nodrizas (Car Haulers)')}
      subtitle={t('Estiba multinivel de vehículos terminados (FVL), auditoría de amarres NOM-012, codificación AIAG y despacho a concesionarios.')}
      businessRulesKey="Fleet.CarHaulerLogistics"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          {isPlatformOwner ? (
            <div className="w-80">
              <VortexSelect
                size="sm"
                value={String(companyId)}
                onChange={(val) => handleCompanyChange(Number(val))}
                options={companyOptions}
              />
            </div>
          ) : (
            <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
              <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span className="font-semibold text-[var(--vtx-textPrimary)]">
                {companyOptions.find((c) => c.value === String(companyId))?.label || 'Vortex Transportes'}
              </span>
            </div>
          )}
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {(error || operations.feedbackMsg?.type === 'error') && (
          <VortexErrorState
            title={t('Error en Logística de Madrinas')}
            message={error || operations.feedbackMsg?.text || ''}
            onRetry={() => {
              setError(null);
              operations.setFeedbackMsg(null);
              loadData();
            }}
          />
        )}

        {operations.feedbackMsg?.type === 'success' && (
          <div className="mb-5 p-4 rounded-xl border flex items-center justify-between animate-fade-in bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]">
            <div className="flex items-center gap-2">
              <span className="font-bold">✓ Éxito:</span>
              <span>{operations.feedbackMsg.text}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="sm"
              icon={X}
              onClick={() => operations.setFeedbackMsg(null)}
            />
          </div>
        )}

        <CarHaulerSummaryCards kpis={kpis} />

        <VortexTabs
          tabs={[
            { id: 'stowage', label: 'Mesa de Estiba Madrinas (Diagrama 10 Pos)', icon: Truck },
            { id: 'vins', label: 'Trazabilidad Universal VIN', icon: Layers },
            { id: 'damages', label: 'Centro de Daños AIAG', icon: AlertTriangle },
            { id: 'manifests', label: 'Pre-Bitácoras & POD Entrega', icon: FileText },
            { id: 'billing', label: 'Facturación FVL', icon: DollarSign },
            { id: 'browsers', label: 'Reportes y Consultas de Madrinas', icon: Search }
          ]}
          activeTab={activeTab}
          onChange={(tab) => setActiveTab(tab as CarHaulerLogisticsTab)}
        />

        {activeTab === 'stowage' && (
          <CarHaulerStowageTab
            companyId={companyId}
            assignments={assignments}
            selectedAssignment={selectedAssignment}
            carriers={carriers}
            setSelectedAssignment={setSelectedAssignment}
            setShowCarrierModal={operations.setShowCarrierModal}
            onOpenStowModal={(posNum, deck) => {
              operations.setTargetStowPosition(posNum);
              operations.setTargetStowDeck(deck);
              operations.setShowStowModal(true);
            }}
            handleUnstowVin={operations.handleUnstowVin}
            showNotification={operations.showNotification}
            loadData={loadData}
          />
        )}

        {activeTab === 'vins' && (
          <CarHaulerVinsTab
            vinSearch={vinSearch}
            setVinSearch={setVinSearch}
            vinStatusFilter={vinStatusFilter}
            setVinStatusFilter={setVinStatusFilter}
            filteredVins={filteredVins}
            vinsColumns={vinsColumns}
            onOpenVinModal={() => operations.setShowVinModal(true)}
          />
        )}

        {activeTab === 'damages' && (
          <CarHaulerDamagesTab
            claims={claims}
            onOpenDamageModal={() => operations.setShowDamageModal(true)}
            handleApproveQuality={operations.handleApproveQuality}
          />
        )}

        {activeTab === 'manifests' && (
          <CarHaulerManifestsTab
            manifests={manifests}
            manifestsColumns={manifestsColumns}
          />
        )}

        {activeTab === 'billing' && (
          <CarHaulerBillingTab
            companyId={companyId}
            totalPendingBillingAmountMxn={kpis.totalPendingBillingAmountMxn}
          />
        )}

        {activeTab === 'browsers' && (
          <CarHaulerBrowsersTab
            companyId={companyId}
            activeBrowserKey={activeBrowserKey}
            setActiveBrowserKey={setActiveBrowserKey}
          />
        )}

        <CarHaulerModals
          showCarrierModal={operations.showCarrierModal}
          setShowCarrierModal={operations.setShowCarrierModal}
          carrierForm={operations.carrierForm}
          setCarrierForm={operations.setCarrierForm}
          handleCreateCarrier={operations.handleCreateCarrier}
          showVinModal={operations.showVinModal}
          setShowVinModal={operations.setShowVinModal}
          vinForm={operations.vinForm}
          setVinForm={operations.setVinForm}
          handleCreateVin={operations.handleCreateVin}
          showStowModal={operations.showStowModal}
          setShowStowModal={operations.setShowStowModal}
          targetStowPosition={operations.targetStowPosition}
          targetStowDeck={operations.targetStowDeck}
          stowForm={operations.stowForm}
          setStowForm={operations.setStowForm}
          vins={vins}
          handleStowVin={operations.handleStowVin}
          showDamageModal={operations.showDamageModal}
          setShowDamageModal={operations.setShowDamageModal}
          damageForm={operations.damageForm}
          setDamageForm={operations.setDamageForm}
          fullAiagCodePreview={operations.fullAiagCodePreview}
          handleCreateDamage={operations.handleCreateDamage}
          showChangeDealerModal={operations.showChangeDealerModal}
          setShowChangeDealerModal={operations.setShowChangeDealerModal}
          selectedVinForAction={operations.selectedVinForAction}
          changeDealerState={operations.changeDealerState}
          setChangeDealerState={operations.setChangeDealerState}
          handleUpdateDealer={operations.handleUpdateDealer}
          showCompleteDeliveryModal={operations.showCompleteDeliveryModal}
          setShowCompleteDeliveryModal={operations.setShowCompleteDeliveryModal}
          selectedManifestForAction={operations.selectedManifestForAction}
          podContact={operations.podContact}
          setPodContact={operations.setPodContact}
          handleCompleteDelivery={operations.handleCompleteDelivery}
        />
      </div>
    </VortexBlockShell>
  );
};
