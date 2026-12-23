import React, { useState } from 'react';
import {
  Box,
  Users,
  Link2,
  Globe,
  RefreshCw,
  Layers,
  ArrowRightLeft,
  Building,
} from 'lucide-react';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexSpinner,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { useIntermodalAndTeamDriversData } from './useIntermodalAndTeamDriversData';
import { useIntermodalAndTeamDriversOperations } from './useIntermodalAndTeamDriversOperations';
import { IntermodalSummaryCards } from './IntermodalSummaryCards';
import { IntermodalTabs } from './IntermodalTabs';
import { IntermodalModals } from './IntermodalModals';
import { IntermodalAndTeamDriversViewProps, IntermodalTabId } from './types';

export const IntermodalAndTeamDriversView: React.FC<IntermodalAndTeamDriversViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const [activeTab, setActiveTab] = useState<IntermodalTabId>('containers');

  const {
    selectedCompanyId,
    setSelectedCompanyId,
    isPlatformOwner,
    companyOptions,
    loading,
    error,
    summary,
    containers,
    foreignUnits,
    movements,
    teamCrews,
    dollyLinks,
    containerSearch,
    setContainerSearch,
    containerStatusFilter,
    setContainerStatusFilter,
    foreignUnitSearch,
    setForeignUnitSearch,
    movementTypeFilter,
    setMovementTypeFilter,
    browserSelection,
    setBrowserSelection,
    selectedLookupKey,
    setSelectedLookupKey,
    pickedItem,
    setPickedItem,
    loadData,
    filteredContainers,
    filteredForeignUnits,
    filteredMovements,
  } = useIntermodalAndTeamDriversData(companyId);

  const {
    actionError,
    actionSuccess,
    setActionSuccess,
    showContainerModal,
    setShowContainerModal,
    showForeignUnitModal,
    setShowForeignUnitModal,
    showMovementModal,
    setShowMovementModal,
    showTeamCrewModal,
    setShowTeamCrewModal,
    showDollyModal,
    setShowDollyModal,
    containerForm,
    setContainerForm,
    foreignUnitForm,
    setForeignUnitForm,
    movementForm,
    setMovementForm,
    teamCrewForm,
    setTeamCrewForm,
    dollyLinkForm,
    setDollyLinkForm,
    handleContainerSubmit,
    handleForeignUnitSubmit,
    handleMovementSubmit,
    handleTeamCrewSubmit,
    handleDollyLinkSubmit,
  } = useIntermodalAndTeamDriversOperations(loadData);

  return (
    <PermissionGuard screenKey="Fleet.IntermodalAndTeamDriversManagement">
      <VortexBlockShell
        blockId="blk-intermodalandteamdrivers"
        code="FLT-14"
        title={t('Logística Intermodal y Conducción en Equipo')}
        subtitle="Operaciones de Flota · Contenedores Marítimos y Ferroviarios, Intercambio de Cajas Extranjeras, Configuración Full/Dolly y Team Drivers"
        businessRulesKey="Fleet.IntermodalAndTeamDrivers"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => {
                    setSelectedCompanyId(Number(val));
                  }}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
                    `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              loading={loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          <IntermodalSummaryCards
            loading={loading}
            summary={summary}
            containersCount={containers.length}
            foreignUnitsCount={foreignUnits.length}
            movementsCount={movements.length}
            teamCrewsCount={teamCrews.length}
          />

          <VortexTabs
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as IntermodalTabId)}
            tabs={[
              { id: 'containers', label: `Inventario Contenedores (${containers.length})`, icon: Box },
              { id: 'foreign-units', label: `Cajas Extranjeras (${foreignUnits.length})`, icon: Globe },
              { id: 'movements', label: `Movimientos & Cruces (${movements.length})`, icon: ArrowRightLeft },
              { id: 'team-crews', label: `Cuadrillas Team Drivers (${teamCrews.length})`, icon: Users },
              { id: 'dolly-full', label: `Enlaces Full / Dolly (${dollyLinks.length})`, icon: Link2 },
              { id: 'browsers', label: 'Consultas & Selectores de Ruta', icon: Layers },
            ]}
          />

          {(error || actionError) && (
            <VortexErrorState
              title={t('Error en Operaciones Intermodales')}
              message={error || actionError || ''}
              onRetry={error ? loadData : undefined}
            />
          )}
          {actionSuccess && (
            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
              <span>{actionSuccess}</span>
              <VortexButton variant="ghost" size="xs" onClick={() => setActionSuccess(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          {loading ? (
            <div className="py-20 flex justify-center">
              <VortexSpinner label="Cargando operaciones intermodales..." />
            </div>
          ) : (
            <IntermodalTabs
              activeTab={activeTab}
              containerSearch={containerSearch}
              setContainerSearch={setContainerSearch}
              containerStatusFilter={containerStatusFilter}
              setContainerStatusFilter={setContainerStatusFilter}
              filteredContainers={filteredContainers}
              onOpenContainerModal={() => setShowContainerModal(true)}
              foreignUnitSearch={foreignUnitSearch}
              setForeignUnitSearch={setForeignUnitSearch}
              filteredForeignUnits={filteredForeignUnits}
              onOpenForeignUnitModal={() => setShowForeignUnitModal(true)}
              movementTypeFilter={movementTypeFilter}
              setMovementTypeFilter={setMovementTypeFilter}
              filteredMovements={filteredMovements}
              onOpenMovementModal={() => setShowMovementModal(true)}
              teamCrews={teamCrews}
              onOpenTeamCrewModal={() => setShowTeamCrewModal(true)}
              dollyLinks={dollyLinks}
              onOpenDollyModal={() => setShowDollyModal(true)}
              browserSelection={browserSelection}
              setBrowserSelection={setBrowserSelection}
              selectedLookupKey={selectedLookupKey}
              setSelectedLookupKey={setSelectedLookupKey}
              pickedItem={pickedItem}
              setPickedItem={setPickedItem}
              selectedCompanyId={selectedCompanyId}
            />
          )}

          <IntermodalModals
            showContainerModal={showContainerModal}
            setShowContainerModal={setShowContainerModal}
            containerForm={containerForm}
            setContainerForm={setContainerForm}
            handleContainerSubmit={handleContainerSubmit}
            showForeignUnitModal={showForeignUnitModal}
            setShowForeignUnitModal={setShowForeignUnitModal}
            foreignUnitForm={foreignUnitForm}
            setForeignUnitForm={setForeignUnitForm}
            handleForeignUnitSubmit={handleForeignUnitSubmit}
            showMovementModal={showMovementModal}
            setShowMovementModal={setShowMovementModal}
            movementForm={movementForm}
            setMovementForm={setMovementForm}
            handleMovementSubmit={handleMovementSubmit}
            foreignUnits={foreignUnits}
            showTeamCrewModal={showTeamCrewModal}
            setShowTeamCrewModal={setShowTeamCrewModal}
            teamCrewForm={teamCrewForm}
            setTeamCrewForm={setTeamCrewForm}
            handleTeamCrewSubmit={handleTeamCrewSubmit}
            showDollyModal={showDollyModal}
            setShowDollyModal={setShowDollyModal}
            dollyLinkForm={dollyLinkForm}
            setDollyLinkForm={setDollyLinkForm}
            handleDollyLinkSubmit={handleDollyLinkSubmit}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
