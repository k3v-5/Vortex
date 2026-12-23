import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  useTollAndManeuverState,
  useTollAndManeuverOperations,
  TollAndManeuverSummaryCards,
  TollAndManeuverBoothsTab,
  TollAndManeuverTagsAndCrossingsTab,
  TollAndManeuverManeuversTab,
  TollAndManeuverReconciliationTab,
  TollAndManeuverBoothAndTagModals,
  TollAndManeuverCrossingAndManeuverModals,
  TollAndManeuverReconciliationModal,
} from './tollAndManeuver';

export interface TollAndManeuverViewProps {
  companyId?: number;
}

const TABS = [
  { id: 'booths', label: 'Casetas & Tarifas por Ejes' },
  { id: 'tags_crossings', label: 'Tags IAVE & Cruces en Caseta' },
  { id: 'maneuvers', label: 'Vales de Maniobra & Cruces Intermodales' },
  { id: 'reconciliation', label: 'Conciliación Mensual Facturas (CxP)' },
];

export const TollAndManeuverView: React.FC<TollAndManeuverViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useTollAndManeuverState();
  const ops = useTollAndManeuverOperations(state);

  const {
    activeTab,
    setActiveTab,
    summary,
    booths,
    tags,
    crossings,
    maneuvers,
    reconciliations,
    loading,
    error,
    searchTerm,
    setSearchTerm,
    selectedAxleConfig,
    setSelectedAxleConfig,
    showBoothModal,
    setShowBoothModal,
    showTagModal,
    setShowTagModal,
    showCrossingModal,
    setShowCrossingModal,
    showManeuverModal,
    setShowManeuverModal,
    showReconciliationModal,
    setShowReconciliationModal,
    boothForm,
    setBoothForm,
    tagForm,
    setTagForm,
    crossingForm,
    setCrossingForm,
    maneuverForm,
    setManeuverForm,
    reconciliationForm,
    setReconciliationForm,
  } = state;

  const {
    fetchData,
    handleCreateBooth,
    handleRegisterTag,
    handleRecordCrossing,
    handleCreateManeuver,
    handleAuthorizeManeuver,
    handleRunReconciliation,
  } = ops;

  useEffect(() => {
    fetchData();
  }, [companyId]);

  return (
    <PermissionGuard screenKey="Master.TollboothManagement">
      <VortexBlockShell
        title={t('Gestión de Casetas de Peaje, Tags Electrónicos y Maniobras Intermodales')}
        subtitle={t('Administración de tarifas por ejes SICT, tarjetas RFID IAVE/PASE/TeleVía, vales de patio y conciliación fiscal CxP')}
        code="MST-15"
        businessRulesKey="Master.TollAndManeuver"
        headerExtra={
          <VortexButton
            onClick={fetchData}
            loading={loading} disabled={loading}
            variant="secondary"
            icon={RefreshCw}
          >
            
            {t('Refrescar')}
          </VortexButton>
        }
      >
        <div className="space-y-6">
          {error && <VortexErrorState title={t('Error de Carga')} message={error} />}

          <TollAndManeuverSummaryCards
            summary={summary}
            boothsCount={booths.length}
            tagsCount={tags.length}
            crossings={crossings}
            maneuvers={maneuvers}
          />

          <VortexTabs
            tabs={TABS}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as any)}
          />

          {activeTab === 'booths' && (
            <TollAndManeuverBoothsTab
              booths={booths}
              searchTerm={searchTerm}
              setSearchTerm={setSearchTerm}
              selectedAxleConfig={selectedAxleConfig}
              setSelectedAxleConfig={setSelectedAxleConfig}
              onOpenNewBoothModal={() => setShowBoothModal(true)}
            />
          )}

          {activeTab === 'tags_crossings' && (
            <TollAndManeuverTagsAndCrossingsTab
              tags={tags}
              crossings={crossings}
              onOpenNewTagModal={() => setShowTagModal(true)}
              onOpenNewCrossingModal={() => setShowCrossingModal(true)}
            />
          )}

          {activeTab === 'maneuvers' && (
            <TollAndManeuverManeuversTab
              maneuvers={maneuvers}
              onOpenNewManeuverModal={() => setShowManeuverModal(true)}
              onAuthorizeManeuver={handleAuthorizeManeuver}
            />
          )}

          {activeTab === 'reconciliation' && (
            <TollAndManeuverReconciliationTab
              reconciliations={reconciliations}
              onOpenNewReconciliationModal={() => setShowReconciliationModal(true)}
            />
          )}

          <TollAndManeuverBoothAndTagModals
            showBoothModal={showBoothModal}
            setShowBoothModal={setShowBoothModal}
            boothForm={boothForm}
            setBoothForm={setBoothForm}
            handleCreateBooth={handleCreateBooth}
            showTagModal={showTagModal}
            setShowTagModal={setShowTagModal}
            tagForm={tagForm}
            setTagForm={setTagForm}
            handleRegisterTag={handleRegisterTag}
          />

          <TollAndManeuverCrossingAndManeuverModals
            showCrossingModal={showCrossingModal}
            setShowCrossingModal={setShowCrossingModal}
            crossingForm={crossingForm}
            setCrossingForm={setCrossingForm}
            handleRecordCrossing={handleRecordCrossing}
            showManeuverModal={showManeuverModal}
            setShowManeuverModal={setShowManeuverModal}
            maneuverForm={maneuverForm}
            setManeuverForm={setManeuverForm}
            handleCreateManeuver={handleCreateManeuver}
          />

          <TollAndManeuverReconciliationModal
            showReconciliationModal={showReconciliationModal}
            setShowReconciliationModal={setShowReconciliationModal}
            reconciliationForm={reconciliationForm}
            setReconciliationForm={setReconciliationForm}
            handleRunReconciliation={handleRunReconciliation}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
