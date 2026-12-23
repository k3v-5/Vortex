import React, { useEffect, useMemo } from 'react';
import {
  Disc,
  RotateCcw,
  Gauge,
  Trash2,
  Plus,
  RefreshCw,
  Truck,
  Layers,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexButton,
  VortexSpinner,
  VortexBlockShell,
  VortexTabs,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  useFleetTireLifecycleState,
  useFleetTireLifecycleOperations,
  createFleetTireInventoryColumns,
  createFleetTireMountedColumns,
  createFleetTireScrapColumns,
  createFleetTireInspectionColumns,
  createFleetTireRetreadColumns,
  FleetTireLifecycleSummaryCards,
  FleetTireLifecycleMasterAndMountModals,
  FleetTireLifecycleDismountAndInspectionModals,
  FleetTireLifecycleRetreadAndScrapModals,
  FleetTireLifecycleTabs,
} from './fleetTireLifecycle';

export interface FleetTireLifecycleViewProps {
  companyId?: number;
}

export const FleetTireLifecycleView: React.FC<FleetTireLifecycleViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t: vt } = useVortexI18n();
  const activeCompanyId = companyId || getActiveCompanyId();
  const state = useFleetTireLifecycleState();
  const operations = useFleetTireLifecycleOperations(state);

  const {
    activeTab,
    setActiveTab,
    loading,
    error,
    summary,
    tires,
    assignments,
    inspections,
    retreads,
    scraps,
    tireSearch,
    setTireSearch,
    tireStatusFilter,
    setTireStatusFilter,
    semaphoreFilter,
    setSemaphoreFilter,
    retreadStatusFilter,
    setRetreadStatusFilter,
    browserSelection,
    setBrowserSelection,
    selectedLookupKey,
    setSelectedLookupKey,
    setPickedItem,
    showTireModal,
    setShowTireModal,
    showMountModal,
    setShowMountModal,
    showDismountModal,
    setShowDismountModal,
    showInspectionModal,
    setShowInspectionModal,
    showRetreadModal,
    setShowRetreadModal,
    showReceiveRetreadModal,
    setShowReceiveRetreadModal,
    showScrapModal,
    setShowScrapModal,
    selectedTire,
    setSelectedTire,
    selectedAssignment,
    setSelectedAssignment,
    selectedRetreadOrder,
    setSelectedRetreadOrder,
    tireForm,
    setTireForm,
    mountForm,
    setMountForm,
    dismountForm,
    setDismountForm,
    inspectionForm,
    setInspectionForm,
    retreadForm,
    setRetreadForm,
    receiveRetreadForm,
    setReceiveRetreadForm,
    scrapForm,
    setScrapForm,
  } = state;

  const {
    loadData,
    handleSaveTire,
    handleMountTire,
    handleDismountTire,
    handleRegisterInspection,
    handleCreateRetreadOrder,
    handleReceiveRetreadOrder,
    handleRegisterScrap,
  } = operations;

  useEffect(() => {
    loadData();
  }, [loadData, activeCompanyId]);

  const filteredTires = useMemo(() => {
    if (!tireSearch.trim()) return tires;
    const term = tireSearch.toLowerCase();
    return tires.filter(
      (t) =>
        t.tireCode.toLowerCase().includes(term) ||
        t.serialNumber.toLowerCase().includes(term) ||
        t.dotCode.toLowerCase().includes(term) ||
        t.brand.toLowerCase().includes(term) ||
        t.model.toLowerCase().includes(term) ||
        t.currentUnitEconomicNumber.toLowerCase().includes(term)
    );
  }, [tires, tireSearch]);

  const inventoryColumns = useMemo(
    () =>
      createFleetTireInventoryColumns({
        onMount: (t) => {
          setMountForm({
            tireId: t.id,
            unitId: 0,
            unitEconomicNumber: '',
            unitType: 'TRACTOCAMION',
            wheelPosition: '',
            mountOdometerKm: 0,
            mountedByWorkerName: '',
          });
          setShowMountModal(true);
        },
        onRetread: (t) => {
          setRetreadForm({
            tireId: t.id,
            vendorProviderId: 0,
            vendorProviderName: '',
            casingTrackingToken: '',
            repairType: '',
            treadPatternModel: '',
            retreadCostMxn: 0,
            warrantyMonths: 0,
            remarks: '',
          });
          setShowRetreadModal(true);
        },
        onScrap: (t) => {
          setScrapForm({
            tireId: t.id,
            technicalScrapReason: '',
            finalTreadDepthMm: t.currentTreadDepthMm,
            certifiedInspectorName: '',
            disposalMethod: '',
            notes: '',
          });
          setShowScrapModal(true);
        },
      }),
    [setMountForm, setShowMountModal, setRetreadForm, setShowRetreadModal, setScrapForm, setShowScrapModal]
  );

  const mountedColumns = useMemo(
    () =>
      createFleetTireMountedColumns({
        onDismount: (a) => {
          setSelectedAssignment(a);
          setDismountForm({
            assignmentId: a.id,
            dismountOdometerKm: 0,
            dismountTreadDepthMm: 0,
            dismountReason: '',
            newWarehouseLocation: '',
          });
          setShowDismountModal(true);
        },
      }),
    [setSelectedAssignment, setDismountForm, setShowDismountModal]
  );

  const inspectionsColumns = useMemo(() => createFleetTireInspectionColumns(), []);

  const retreadsColumns = useMemo(
    () =>
      createFleetTireRetreadColumns({
        onReceiveRetread: (r) => {
          setSelectedRetreadOrder(r);
          setReceiveRetreadForm({
            newTreadDepthMm: 0,
            passedInspection: false,
            remarks: '',
          });
          setShowReceiveRetreadModal(true);
        },
      }),
    [setSelectedRetreadOrder, setReceiveRetreadForm, setShowReceiveRetreadModal]
  );

  const scrapColumns = useMemo(() => createFleetTireScrapColumns(), []);

  return (
    <VortexBlockShell
      blockId="blk-fleettirelifecycle"
      code="FLT-08"
      title={vt('Gestión de Neumáticos, Inspecciones y Renovado')}
      subtitle="Operaciones de Flota · Ciclo de Vida de Llantas, Semáforo de Milimetraje Físico-Mecánica-SCT, Recauchutado y Dictamen de Desecho"
      businessRulesKey="Fleet.FleetTireLifecycle"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCw}
            loading={loading}
            onClick={loadData}
          >
            
            {vt('Actualizar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={() => {
              setSelectedTire(null);
              setTireForm({
                tireCode: '', serialNumber: '', dotCode: '', brand: '', model: '', size: '', tireType: '',
                recommendedAxleType: 'TRACCION', initialTreadDepthMm: 0, targetPressurePsi: 0, purchaseCost: 0, warehouseLocation: '', notes: '',
              });
              setShowTireModal(true);
            }}
          >
            Nuevo Neumático
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        <FleetTireLifecycleSummaryCards summary={summary} />

        <VortexTabs
          tabs={[
            { id: 'inventory', label: `Maestro e Inventario (${tires.length})`, icon: Disc },
            { id: 'mounted', label: `Neumáticos en Rodado (${assignments.length})`, icon: Truck },
            { id: 'inspections', label: `Semáforo de Desgaste Físico-Mecánica (${inspections.length})`, icon: Gauge },
            { id: 'retreads', label: `Órdenes de Renovado (${retreads.length})`, icon: RotateCcw },
            { id: 'scrap', label: `Dictamen de Desecho (${scraps.length})`, icon: Trash2 },
            { id: 'browsers', label: 'Consultas & Selectores Universales', icon: Layers },
          ]}
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId as any)}
        />

        {(error || state.actionError) && (
          <VortexErrorState
            title={vt('Error en Gestión de Neumáticos')}
            message={error || state.actionError || ''}
            onRetry={error ? loadData : undefined}
          />
        )}
        {state.actionSuccess && (
          <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
            <span>{state.actionSuccess}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setActionSuccess(null)}>
              
              {vt('Cerrar')}
            </VortexButton>
          </div>
        )}

        {loading ? (
          <div className="flex justify-center p-12">
            <VortexSpinner size="lg" />
          </div>
        ) : (
          <FleetTireLifecycleTabs
            activeTab={activeTab}
            companyId={activeCompanyId}
            filteredTires={filteredTires}
            inventoryColumns={inventoryColumns}
            tireSearch={tireSearch}
            setTireSearch={setTireSearch}
            tireStatusFilter={tireStatusFilter}
            setTireStatusFilter={setTireStatusFilter}
            assignments={assignments}
            mountedColumns={mountedColumns}
            inspections={inspections}
            inspectionsColumns={inspectionsColumns}
            semaphoreFilter={semaphoreFilter}
            setSemaphoreFilter={setSemaphoreFilter}
            onOpenInspectionModal={() => {
              setInspectionForm({
                tireId: tires[0]?.id ?? 0,
                unitId: null,
                unitEconomicNumber: '',
                wheelPosition: '',
                unitOdometerKm: 0,
                outerTreadDepthMm: 0,
                centerTreadDepthMm: 0,
                innerTreadDepthMm: 0,
                measuredPressurePsi: 0,
                hasIrregularWear: false,
                hasSidewallCutOrBulge: false,
                damageDescription: '',
                inspectorWorkerName: '',
              });
              setShowInspectionModal(true);
            }}
            retreads={retreads}
            retreadsColumns={retreadsColumns}
            retreadStatusFilter={retreadStatusFilter}
            setRetreadStatusFilter={setRetreadStatusFilter}
            scraps={scraps}
            scrapColumns={scrapColumns}
            browserSelection={browserSelection}
            setBrowserSelection={setBrowserSelection}
            selectedLookupKey={selectedLookupKey}
            setSelectedLookupKey={setSelectedLookupKey}
            onSelectLookupItem={(item) => setPickedItem(item)}
          />
        )}

        <FleetTireLifecycleMasterAndMountModals
          showTireModal={showTireModal}
          onCloseTireModal={() => setShowTireModal(false)}
          selectedTire={selectedTire}
          tireForm={tireForm}
          setTireForm={setTireForm}
          onSaveTire={handleSaveTire}
          showMountModal={showMountModal}
          onCloseMountModal={() => setShowMountModal(false)}
          mountForm={mountForm}
          setMountForm={setMountForm}
          onMountTire={handleMountTire}
        />

        <FleetTireLifecycleDismountAndInspectionModals
          showDismountModal={showDismountModal}
          onCloseDismountModal={() => setShowDismountModal(false)}
          selectedAssignment={selectedAssignment}
          dismountForm={dismountForm}
          setDismountForm={setDismountForm}
          onDismountTire={handleDismountTire}
          showInspectionModal={showInspectionModal}
          onCloseInspectionModal={() => setShowInspectionModal(false)}
          inspectionForm={inspectionForm}
          setInspectionForm={setInspectionForm}
          tires={tires}
          onRegisterInspection={handleRegisterInspection}
        />

        <FleetTireLifecycleRetreadAndScrapModals
          showRetreadModal={showRetreadModal}
          onCloseRetreadModal={() => setShowRetreadModal(false)}
          retreadForm={retreadForm}
          setRetreadForm={setRetreadForm}
          onCreateRetreadOrder={handleCreateRetreadOrder}
          showReceiveRetreadModal={showReceiveRetreadModal}
          onCloseReceiveRetreadModal={() => setShowReceiveRetreadModal(false)}
          selectedRetreadOrder={selectedRetreadOrder}
          receiveRetreadForm={receiveRetreadForm}
          setReceiveRetreadForm={setReceiveRetreadForm}
          onReceiveRetreadOrder={handleReceiveRetreadOrder}
          showScrapModal={showScrapModal}
          onCloseScrapModal={() => setShowScrapModal(false)}
          scrapForm={scrapForm}
          setScrapForm={setScrapForm}
          onRegisterScrap={handleRegisterScrap}
        />
      </div>
    </VortexBlockShell>
  );
};

export default FleetTireLifecycleView;
