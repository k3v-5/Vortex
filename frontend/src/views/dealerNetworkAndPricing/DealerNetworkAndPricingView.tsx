import React, { useState } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { RefreshCw, Building } from 'lucide-react';
import { useDealerNetworkData } from './useDealerNetworkData';
import { useDealerNetworkOperations } from './useDealerNetworkOperations';
import { DealerNetworkSummaryCards } from './DealerNetworkSummaryCards';
import { DealerNetworkTabs } from './DealerNetworkTabs';
import { dealerColumns, relationshipColumns, getTransitColumns } from './dealerNetworkColumns';
import {
  getOrderPricingColumns,
  agreementColumns,
  directPaymentColumns,
  projectColumns,
  placementColumns,
  pricingHistoryColumns,
} from './dealerPricingColumns';
import { DealerNetworkDealerModals } from './DealerNetworkDealerModals';
import { DealerNetworkTransitModals } from './DealerNetworkTransitModals';
import { DealerNetworkPricingModals } from './DealerNetworkPricingModals';
import { DealerNetworkAgreementModals } from './DealerNetworkAgreementModals';
import { DealerNetworkProjectAndPlacementModals } from './DealerNetworkProjectAndPlacementModals';

interface DealerNetworkAndPricingViewProps {
  companyId?: number;
}

export const DealerNetworkAndPricingView: React.FC<DealerNetworkAndPricingViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || getActiveCompanyId() || 1);
  const [activeTab, setActiveTab] = useState<string>('distribuidores');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = availableCompanies.length > 0
    ? availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }))
    : [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const {
    loading,
    error,
    setError,
    kpis,
    dealers,
    relationships,
    transitUnits,
    orderPricings,
    commercialAgreements,
    directPaymentAgreements,
    projects,
    placements,
    loadData,
  } = useDealerNetworkData(selectedCompanyId);

  const ops = useDealerNetworkOperations(selectedCompanyId, loadData, setError);

  const tabs = [
    { id: 'distribuidores', label: 'Red de Concesionarios' },
    { id: 'relaciones', label: 'Clientes Asociados' },
    { id: 'transito', label: 'Unidades en Tránsito' },
    { id: 'precios', label: 'Precios y Prefacturación' },
    { id: 'convenios', label: 'Convenios y Tarifas' },
    { id: 'pagos_proyectos', label: 'Pago Directo, Proyectos y Colocaciones' },
  ];

  const transitColumns = getTransitColumns((u) => {
    ops.setSelectedTransitUnit(u);
    ops.setUpdStatus(u.transitStatus);
    ops.setIsUpdateTransitModalOpen(true);
  });

  const pricingColumns = getOrderPricingColumns(
    (p) => {
      ops.setSelectedPricing(p);
      ops.setModNewSubtotal(p.subtotalMxn);
      ops.setModNewVatPct(p.vatPercentage);
      ops.setModNewRetPct(p.retentionVatPercentage);
      ops.setIsModifyPricingModalOpen(true);
    },
    (orderId) => ops.handleOpenHistories(orderId)
  );

  return (
    <PermissionGuard screenKey="Commercial.DealerNetworkAndPricingManagement">
      <VortexBlockShell
        blockId="blk-dealer-network-root"
        code="COM-10"
        title="Red de Distribución Automotriz y Prefacturación Comercial"
        subtitle={t('Gestión de concesionarios, rastreo de nodrizas en tránsito, convenios de tarifas comerciales y modificación controlada de importes.')}
        businessRulesKey="Commercial.DealerNetwork"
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
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}
            <VortexButton
              variant="ghost"
              icon={RefreshCw}
              onClick={loadData}
              loading={loading} disabled={loading}
            >
              {loading ? 'Actualizando...' : 'Actualizar'}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Red de Distribución & Tarifas')}
              message={error}
              onRetry={loadData}
            />
          )}

          <DealerNetworkSummaryCards kpis={kpis} />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={setActiveTab}
          />

          <DealerNetworkTabs
            activeTab={activeTab}
            dealers={dealers}
            relationships={relationships}
            transitUnits={transitUnits}
            orderPricings={orderPricings}
            commercialAgreements={commercialAgreements}
            directPaymentAgreements={directPaymentAgreements}
            projects={projects}
            placements={placements}
            dealerColumns={dealerColumns}
            relationshipColumns={relationshipColumns}
            transitColumns={transitColumns}
            pricingColumns={pricingColumns}
            agreementColumns={agreementColumns}
            directPaymentColumns={directPaymentColumns}
            projectColumns={projectColumns}
            placementColumns={placementColumns}
            onOpenDealerModal={() => ops.setIsDealerModalOpen(true)}
            onOpenRelationshipModal={() => ops.setIsRelationshipModalOpen(true)}
            onOpenTransitModal={() => ops.setIsTransitModalOpen(true)}
            onOpenPricingModal={() => ops.setIsPricingModalOpen(true)}
            onOpenAgreementModal={() => ops.setIsAgreementModalOpen(true)}
            onOpenDirectPaymentModal={() => ops.setIsDirectPaymentModalOpen(true)}
            onOpenProjectModal={() => ops.setIsProjectModalOpen(true)}
            onOpenPlacementModal={() => ops.setIsPlacementModalOpen(true)}
          />

          <DealerNetworkDealerModals
            dealers={dealers}
            isDealerModalOpen={ops.isDealerModalOpen}
            setIsDealerModalOpen={ops.setIsDealerModalOpen}
            dealerCode={ops.dealerCode}
            setDealerCode={ops.setDealerCode}
            dealerName={ops.dealerName}
            setDealerName={ops.setDealerName}
            dealerBrand={ops.dealerBrand}
            setDealerBrand={ops.setDealerBrand}
            dealerSatLocation={ops.dealerSatLocation}
            setDealerSatLocation={ops.setDealerSatLocation}
            dealerAddress={ops.dealerAddress}
            setDealerAddress={ops.setDealerAddress}
            dealerState={ops.dealerState}
            setDealerState={ops.setDealerState}
            dealerPostalCode={ops.dealerPostalCode}
            setDealerPostalCode={ops.setDealerPostalCode}
            dealerContact={ops.dealerContact}
            setDealerContact={ops.setDealerContact}
            dealerPhone={ops.dealerPhone}
            setDealerPhone={ops.setDealerPhone}
            dealerEmail={ops.dealerEmail}
            setDealerEmail={ops.setDealerEmail}
            dealerHasBay={ops.dealerHasBay}
            setDealerHasBay={ops.setDealerHasBay}
            dealerHours={ops.dealerHours}
            setDealerHours={ops.setDealerHours}
            dealerNotes={ops.dealerNotes}
            setDealerNotes={ops.setDealerNotes}
            handleCreateDealer={ops.handleCreateDealer}
            isRelationshipModalOpen={ops.isRelationshipModalOpen}
            setIsRelationshipModalOpen={ops.setIsRelationshipModalOpen}
            relDealerId={ops.relDealerId}
            setRelDealerId={ops.setRelDealerId}
            relClientId={ops.relClientId}
            setRelClientId={ops.setRelClientId}
            relClientName={ops.relClientName}
            setRelClientName={ops.setRelClientName}
            relOriginLocation={ops.relOriginLocation}
            setRelOriginLocation={ops.setRelOriginLocation}
            relDestLocation={ops.relDestLocation}
            setRelDestLocation={ops.setRelDestLocation}
            relContractRef={ops.relContractRef}
            setRelContractRef={ops.setRelContractRef}
            relIsPreferred={ops.relIsPreferred}
            setRelIsPreferred={ops.setRelIsPreferred}
            relNotes={ops.relNotes}
            setRelNotes={ops.setRelNotes}
            handleCreateRelationship={ops.handleCreateRelationship}
          />

          <DealerNetworkTransitModals
            dealers={dealers}
            isTransitModalOpen={ops.isTransitModalOpen}
            setIsTransitModalOpen={ops.setIsTransitModalOpen}
            trnDealerId={ops.trnDealerId}
            setTrnDealerId={ops.setTrnDealerId}
            trnOrderId={ops.trnOrderId}
            setTrnOrderId={ops.setTrnOrderId}
            trnOrderFolio={ops.trnOrderFolio}
            setTrnOrderFolio={ops.setTrnOrderFolio}
            trnPlate={ops.trnPlate}
            setTrnPlate={ops.setTrnPlate}
            trnEco={ops.trnEco}
            setTrnEco={ops.setTrnEco}
            trnTrailerEco={ops.trnTrailerEco}
            setTrnTrailerEco={ops.setTrnTrailerEco}
            trnDriver={ops.trnDriver}
            setTrnDriver={ops.setTrnDriver}
            trnVin={ops.trnVin}
            setTrnVin={ops.setTrnVin}
            trnEvidenceSlip={ops.trnEvidenceSlip}
            setTrnEvidenceSlip={ops.setTrnEvidenceSlip}
            handleRegisterTransit={ops.handleRegisterTransit}
            isUpdateTransitModalOpen={ops.isUpdateTransitModalOpen}
            setIsUpdateTransitModalOpen={ops.setIsUpdateTransitModalOpen}
            selectedTransitUnit={ops.selectedTransitUnit}
            updStatus={ops.updStatus}
            setUpdStatus={ops.setUpdStatus}
            updNotes={ops.updNotes}
            setUpdNotes={ops.setUpdNotes}
            handleUpdateTransitStatus={ops.handleUpdateTransitStatus}
          />

          <DealerNetworkPricingModals
            pricingHistoryColumns={pricingHistoryColumns}
            isPricingModalOpen={ops.isPricingModalOpen}
            setIsPricingModalOpen={ops.setIsPricingModalOpen}
            prcOrderId={ops.prcOrderId}
            setPrcOrderId={ops.setPrcOrderId}
            prcOrderFolio={ops.prcOrderFolio}
            setPrcOrderFolio={ops.setPrcOrderFolio}
            prcConceptName={ops.prcConceptName}
            setPrcConceptName={ops.setPrcConceptName}
            prcSubtotal={ops.prcSubtotal}
            setPrcSubtotal={ops.setPrcSubtotal}
            prcVatPct={ops.prcVatPct}
            setPrcVatPct={ops.setPrcVatPct}
            prcRetPct={ops.prcRetPct}
            setPrcRetPct={ops.setPrcRetPct}
            handleCreatePricing={ops.handleCreatePricing}
            isModifyPricingModalOpen={ops.isModifyPricingModalOpen}
            setIsModifyPricingModalOpen={ops.setIsModifyPricingModalOpen}
            selectedPricing={ops.selectedPricing}
            modNewSubtotal={ops.modNewSubtotal}
            setModNewSubtotal={ops.setModNewSubtotal}
            modAuthorizedBy={ops.modAuthorizedBy}
            setModAuthorizedBy={ops.setModAuthorizedBy}
            modJustification={ops.modJustification}
            setModJustification={ops.setModJustification}
            handleModifyPricing={ops.handleModifyPricing}
            isHistoriesModalOpen={ops.isHistoriesModalOpen}
            setIsHistoriesModalOpen={ops.setIsHistoriesModalOpen}
            pricingHistories={ops.pricingHistories}
          />

          <DealerNetworkAgreementModals
            isAgreementModalOpen={ops.isAgreementModalOpen}
            setIsAgreementModalOpen={ops.setIsAgreementModalOpen}
            agrFolio={ops.agrFolio}
            setAgrFolio={ops.setAgrFolio}
            agrClientId={ops.agrClientId}
            setAgrClientId={ops.setAgrClientId}
            agrClientName={ops.agrClientName}
            setAgrClientName={ops.setAgrClientName}
            agrRoute={ops.agrRoute}
            setAgrRoute={ops.setAgrRoute}
            agrScheme={ops.agrScheme}
            setAgrScheme={ops.setAgrScheme}
            agrRate={ops.agrRate}
            setAgrRate={ops.setAgrRate}
            agrHasB1={ops.agrHasB1}
            setAgrHasB1={ops.setAgrHasB1}
            agrB1Pct={ops.agrB1Pct}
            setAgrB1Pct={ops.setAgrB1Pct}
            agrOverhead={ops.agrOverhead}
            setAgrOverhead={ops.setAgrOverhead}
            agrTerms={ops.agrTerms}
            setAgrTerms={ops.setAgrTerms}
            handleCreateAgreement={ops.handleCreateAgreement}
            isDirectPaymentModalOpen={ops.isDirectPaymentModalOpen}
            setIsDirectPaymentModalOpen={ops.setIsDirectPaymentModalOpen}
            dpFolio={ops.dpFolio}
            setDpFolio={ops.setDpFolio}
            dpClientName={ops.dpClientName}
            setDpClientName={ops.setDpClientName}
            dpPayorName={ops.dpPayorName}
            setDpPayorName={ops.setDpPayorName}
            dpPayorRfc={ops.dpPayorRfc}
            setDpPayorRfc={ops.setDpPayorRfc}
            dpTermsDays={ops.dpTermsDays}
            setDpTermsDays={ops.setDpTermsDays}
            dpCreditLimit={ops.dpCreditLimit}
            setDpCreditLimit={ops.setDpCreditLimit}
            dpNotes={ops.dpNotes}
            setDpNotes={ops.setDpNotes}
            handleCreateDirectPayment={ops.handleCreateDirectPayment}
          />

          <DealerNetworkProjectAndPlacementModals
            dealers={dealers}
            isProjectModalOpen={ops.isProjectModalOpen}
            setIsProjectModalOpen={ops.setIsProjectModalOpen}
            prjCode={ops.prjCode}
            setPrjCode={ops.setPrjCode}
            prjName={ops.prjName}
            setPrjName={ops.setPrjName}
            prjClientName={ops.prjClientName}
            setPrjClientName={ops.setPrjClientName}
            prjBudget={ops.prjBudget}
            setPrjBudget={ops.setPrjBudget}
            prjManager={ops.prjManager}
            setPrjManager={ops.setPrjManager}
            prjDescription={ops.prjDescription}
            setPrjDescription={ops.setPrjDescription}
            handleCreateProject={ops.handleCreateProject}
            isPlacementModalOpen={ops.isPlacementModalOpen}
            setIsPlacementModalOpen={ops.setIsPlacementModalOpen}
            plcDealerId={ops.plcDealerId}
            setPlcDealerId={ops.setPlcDealerId}
            plcOrderFolio={ops.plcOrderFolio}
            setPlcOrderFolio={ops.setPlcOrderFolio}
            plcVehiclePlate={ops.plcVehiclePlate}
            setPlcVehiclePlate={ops.setPlcVehiclePlate}
            plcDispatcher={ops.plcDispatcher}
            setPlcDispatcher={ops.setPlcDispatcher}
            plcNotes={ops.plcNotes}
            setPlcNotes={ops.setPlcNotes}
            handleCreatePlacement={ops.handleCreatePlacement}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default DealerNetworkAndPricingView;
