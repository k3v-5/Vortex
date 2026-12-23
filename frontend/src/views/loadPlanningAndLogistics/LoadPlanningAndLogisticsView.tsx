import React, { useState } from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useLoadPlanningData } from './useLoadPlanningData';
import { useLoadPlanningOperations } from './useLoadPlanningOperations';
import {
  usePlanColumns,
  useOrderColumns,
  useHaulerColumns,
  useVinColumns,
  useRiggingColumns,
  useCargoColumns,
} from './LoadPlanningColumns';
import { LoadPlanningSummaryCards } from './LoadPlanningSummaryCards';
import { LoadPlanningTabs } from './LoadPlanningTabs';
import { LoadPlanningModals } from './LoadPlanningModals';
import { LoadPlanningTabId, LoadPlanningAndLogisticsViewProps } from './types';
import {
  PlusCircle,
  RefreshCw,
  Building,
} from 'lucide-react';

export const LoadPlanningAndLogisticsView: React.FC<LoadPlanningAndLogisticsViewProps> = ({
  companyId: initialCompanyId,
}) => {
  const { t } = useVortexI18n();
  const [activeTab, setActiveTab] = useState<LoadPlanningTabId>('planes_carga');

  const {
    companyId,
    companyOptions,
    isPlatformOwner,
    handleCompanyChange,
    loading,
    error,
    setError,
    kpis,
    loadPlans,
    orders,
    carHaulers,
    searchVin,
    setSearchVin,
    filteredVins,
    riggingEquipments,
    cargoClassifications,
    loadData,
  } = useLoadPlanningData(initialCompanyId);

  const {
    showPlanModal,
    setShowPlanModal,
    planForm,
    setPlanForm,
    handleCreatePlan,
    showDispatchModal,
    setShowDispatchModal,
    selectedPlanForDispatch,
    dispatchForm,
    setDispatchForm,
    handleOpenDispatchModal,
    handleDispatchPlan,
    showOrderModal,
    setShowOrderModal,
    orderForm,
    setOrderForm,
    handleCreateOrder,
    showAssignModal,
    setShowAssignModal,
    selectedOrderForAssign,
    targetPlanId,
    setTargetPlanId,
    handleOpenAssignModal,
    handleAssignOrder,
    showHaulerModal,
    setShowHaulerModal,
    haulerForm,
    setHaulerForm,
    handleCreateHauler,
    showVinModal,
    setShowVinModal,
    vinForm,
    setVinForm,
    handleRegisterVin,
    showRiggingModal,
    setShowRiggingModal,
    riggingForm,
    setRiggingForm,
    handleCreateRigging,
    showCargoModal,
    setShowCargoModal,
    cargoForm,
    setCargoForm,
    handleCreateCargo,
  } = useLoadPlanningOperations(companyId, loadPlans, loadData, setError);

  const planColumns = usePlanColumns(handleOpenDispatchModal);
  const orderColumns = useOrderColumns(handleOpenAssignModal);
  const haulerColumns = useHaulerColumns();
  const vinColumns = useVinColumns();
  const riggingColumns = useRiggingColumns();
  const cargoColumns = useCargoColumns();

  return (
    <PermissionGuard screenKey="Master.LogisticsloadplanV3Browser">
      <VortexBlockShell
        code="FLT-17"
        title={t('Logística de Planes de Carga y Madrinas')}
        subtitle="Operaciones de Flota · Programación de Estiba Vehicular, Control de Pedidos, Madrinas en Patio y Trazabilidad de VINs"
        businessRulesKey="Fleet.LoadPlanningLogistics"
        headerExtra={
          <div className="flex flex-wrap items-center gap-2">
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
                  {companyOptions.find((c) => c.value === String(companyId))?.label || `Empresa ${companyId}`}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              loading={loading} disabled={loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
            {activeTab === 'planes_carga' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowPlanModal(true)}
                icon={PlusCircle}
              >
                Nuevo Plan de Carga
              </VortexButton>
            )}
            {activeTab === 'pedidos' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowOrderModal(true)}
                icon={PlusCircle}
              >
                Nuevo Pedido
              </VortexButton>
            )}
            {activeTab === 'madrinas' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowHaulerModal(true)}
                icon={PlusCircle}
              >
                Registrar Madrina
              </VortexButton>
            )}
            {activeTab === 'vins' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowVinModal(true)}
                icon={PlusCircle}
              >
                Registrar VIN
              </VortexButton>
            )}
            {activeTab === 'rigging' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowRiggingModal(true)}
                icon={PlusCircle}
              >
                Asignar Rigging
              </VortexButton>
            )}
            {activeTab === 'clasificacion' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowCargoModal(true)}
                icon={PlusCircle}
              >
                Nueva Clasificación
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Planeación de Carga Logística')}
              message={error}
              onRetry={loadData}
            />
          )}

          <LoadPlanningSummaryCards kpis={kpis} />

          <LoadPlanningTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            loading={loading}
            loadPlans={loadPlans}
            planColumns={planColumns}
            onNewPlan={() => setShowPlanModal(true)}
            orders={orders}
            orderColumns={orderColumns}
            onNewOrder={() => setShowOrderModal(true)}
            carHaulers={carHaulers}
            haulerColumns={haulerColumns}
            onNewHauler={() => setShowHaulerModal(true)}
            filteredVins={filteredVins}
            vinColumns={vinColumns}
            searchVin={searchVin}
            setSearchVin={setSearchVin}
            onNewVin={() => setShowVinModal(true)}
            riggingEquipments={riggingEquipments}
            riggingColumns={riggingColumns}
            onNewRigging={() => setShowRiggingModal(true)}
            cargoClassifications={cargoClassifications}
            cargoColumns={cargoColumns}
            onNewCargo={() => setShowCargoModal(true)}
          />

          <LoadPlanningModals
            showPlanModal={showPlanModal}
            setShowPlanModal={setShowPlanModal}
            planForm={planForm}
            setPlanForm={setPlanForm}
            handleCreatePlan={handleCreatePlan}
            showDispatchModal={showDispatchModal}
            setShowDispatchModal={setShowDispatchModal}
            selectedPlanForDispatch={selectedPlanForDispatch}
            dispatchForm={dispatchForm}
            setDispatchForm={setDispatchForm}
            handleDispatchPlan={handleDispatchPlan}
            showOrderModal={showOrderModal}
            setShowOrderModal={setShowOrderModal}
            orderForm={orderForm}
            setOrderForm={setOrderForm}
            handleCreateOrder={handleCreateOrder}
            showAssignModal={showAssignModal}
            setShowAssignModal={setShowAssignModal}
            selectedOrderForAssign={selectedOrderForAssign}
            targetPlanId={targetPlanId}
            setTargetPlanId={setTargetPlanId}
            loadPlans={loadPlans}
            handleAssignOrder={handleAssignOrder}
            showHaulerModal={showHaulerModal}
            setShowHaulerModal={setShowHaulerModal}
            haulerForm={haulerForm}
            setHaulerForm={setHaulerForm}
            handleCreateHauler={handleCreateHauler}
            showVinModal={showVinModal}
            setShowVinModal={setShowVinModal}
            vinForm={vinForm}
            setVinForm={setVinForm}
            handleRegisterVin={handleRegisterVin}
            showRiggingModal={showRiggingModal}
            setShowRiggingModal={setShowRiggingModal}
            riggingForm={riggingForm}
            setRiggingForm={setRiggingForm}
            handleCreateRigging={handleCreateRigging}
            showCargoModal={showCargoModal}
            setShowCargoModal={setShowCargoModal}
            cargoForm={cargoForm}
            setCargoForm={setCargoForm}
            handleCreateCargo={handleCreateCargo}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
export default LoadPlanningAndLogisticsView;
