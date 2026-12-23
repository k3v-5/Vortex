import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  useVortexI18n,
} from '../components/vortex';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  useBulkFuelStorageState,
  useBulkFuelStorageOperations,
  BulkFuelStorageSummaryCards,
  BulkFuelStorageTabs,
  BulkFuelStorageTankAndReceptionModals,
  BulkFuelStoragePumpAndDispensationModals,
  BulkFuelStorageTransferAndAnnex30Modals,
} from './bulkFuelStorage';

export const BulkFuelStorageViewContent: React.FC = () => {
  const { t } = useVortexI18n();
  const state = useBulkFuelStorageState();
  const operations = useBulkFuelStorageOperations(state);

  const {
    loading,
    error,
    setError,
    successMsg,
    setSuccessMsg,
    activeTab,
    setActiveTab,
    kpis,
    tanks,
    receptions,
    pumps,
    dispensations,
    transfers,
    reconciliations,
    showCreateTankModal,
    setShowCreateTankModal,
    tankForm,
    setTankForm,
    showSyncProbeModal,
    setShowSyncProbeModal,
    selectedTank,
    setSelectedTank,
    probeForm,
    setProbeForm,
    showCreateReceptionModal,
    setShowCreateReceptionModal,
    receptionForm,
    setReceptionForm,
    showCreatePumpModal,
    setShowCreatePumpModal,
    pumpForm,
    setPumpForm,
    showCalibratePumpModal,
    setShowCalibratePumpModal,
    selectedPump,
    setSelectedPump,
    calibrationForm,
    setCalibrationForm,
    showCreateDispensationModal,
    setShowCreateDispensationModal,
    dispensationForm,
    setDispensationForm,
    showCreateTransferModal,
    setShowCreateTransferModal,
    transferForm,
    setTransferForm,
    showConfirmTransferModal,
    setShowConfirmTransferModal,
    selectedTransfer,
    setSelectedTransfer,
    confirmTransferForm,
    setConfirmTransferForm,
    showExecuteReconciliationModal,
    setShowExecuteReconciliationModal,
    reconciliationForm,
    setReconciliationForm,
  } = state;

  const {
    loadData,
    handleCreateTank,
    handleSyncProbe,
    handleCreateReception,
    handleCreatePump,
    handleCalibratePump,
    handleCreateDispensation,
    handleCreateTransfer,
    handleConfirmTransfer,
    handleExecuteReconciliation,
  } = operations;

  useEffect(() => {
    loadData();
  }, [loadData]);

  return (
    <VortexBlockShell
      blockId="blk-bulkfuelstorage"
      code="FUL-01"
      title={t('bulkFuel.title', 'Combustible a Granel y Tanques de Patio')}
      subtitle={t('bulkFuel.subtitle', 'Aforos, telemetría Veeder-Root, calibración NOM-005, balances volumétricos y SAT Anexo 30 / 31')}
      businessRulesKey="Fuel.BulkFuelStorage"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCw}
            onClick={() => loadData()}
            loading={loading} disabled={loading}
          >
            {t('common.refresh', 'Refrescar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {error && (
          <div className="p-4 bg-[color:var(--vtx-semanticCritBg)] border border-[color:var(--vtx-semanticCritBorder)] text-[color:var(--vtx-semanticCritText)] rounded-lg text-sm flex justify-between items-center shadow">
            <span>⚠️ {error}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => setError(null)}>✕</VortexButton>
          </div>
        )}
        {successMsg && (
          <div className="p-4 bg-[color:var(--vtx-semanticOkBg)] border border-[color:var(--vtx-semanticOkBorder)] text-[color:var(--vtx-semanticOkText)] rounded-lg text-sm flex justify-between items-center shadow">
            <span>✅ {successMsg}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => setSuccessMsg(null)}>✕</VortexButton>
          </div>
        )}

        <BulkFuelStorageSummaryCards kpis={kpis} />

        <BulkFuelStorageTabs
          activeTab={activeTab}
          setActiveTab={setActiveTab}
          tanks={tanks}
          receptions={receptions}
          pumps={pumps}
          dispensations={dispensations}
          transfers={transfers}
          reconciliations={reconciliations}
          onOpenCreateTank={() => setShowCreateTankModal(true)}
          onOpenSyncProbe={(tank) => {
            setSelectedTank(tank);
            setProbeForm({
              probeVolumeLiters: tank.currentVolumeLiters,
              waterLevelMm: tank.currentWaterLevelMm,
              temperatureCelsius: tank.currentTemperatureCelsius,
            });
            setShowSyncProbeModal(true);
          }}
          onOpenCreateReception={() => setShowCreateReceptionModal(true)}
          onOpenCreatePump={() => setShowCreatePumpModal(true)}
          onOpenCalibratePump={(pump) => {
            setSelectedPump(pump);
            setCalibrationForm((prev) => ({
              ...prev,
              dispensaryPumpId: pump.id,
              mechanicalTotalizerReading: pump.currentMechanicalTotalizerLiters,
              electronicTotalizerReading: pump.currentElectronicTotalizerLiters,
            }));
            setShowCalibratePumpModal(true);
          }}
          onOpenCreateDispensation={() => setShowCreateDispensationModal(true)}
          onOpenCreateTransfer={() => setShowCreateTransferModal(true)}
          onConfirmTransfer={(transfer) => {
            setSelectedTransfer(transfer);
            setConfirmTransferForm((prev) => ({
              ...prev,
              transferId: transfer.id,
              transferredLitersReceived: transfer.transferredLitersSent - 20,
            }));
            setShowConfirmTransferModal(true);
          }}
          onOpenExecuteReconciliation={() => setShowExecuteReconciliationModal(true)}
        />

        <BulkFuelStorageTankAndReceptionModals
          loading={loading}
          tanks={tanks}
          showCreateTankModal={showCreateTankModal}
          setShowCreateTankModal={setShowCreateTankModal}
          tankForm={tankForm}
          setTankForm={setTankForm}
          handleCreateTank={handleCreateTank}
          showSyncProbeModal={showSyncProbeModal}
          setShowSyncProbeModal={setShowSyncProbeModal}
          selectedTank={selectedTank}
          probeForm={probeForm}
          setProbeForm={setProbeForm}
          handleSyncProbe={handleSyncProbe}
          showCreateReceptionModal={showCreateReceptionModal}
          setShowCreateReceptionModal={setShowCreateReceptionModal}
          receptionForm={receptionForm}
          setReceptionForm={setReceptionForm}
          handleCreateReception={handleCreateReception}
        />

        <BulkFuelStoragePumpAndDispensationModals
          loading={loading}
          tanks={tanks}
          pumps={pumps}
          showCalibratePumpModal={showCalibratePumpModal}
          setShowCalibratePumpModal={setShowCalibratePumpModal}
          selectedPump={selectedPump}
          calibrationForm={calibrationForm}
          setCalibrationForm={setCalibrationForm}
          handleCalibratePump={handleCalibratePump}
          showCreatePumpModal={showCreatePumpModal}
          setShowCreatePumpModal={setShowCreatePumpModal}
          pumpForm={pumpForm}
          setPumpForm={setPumpForm}
          handleCreatePump={handleCreatePump}
          showCreateDispensationModal={showCreateDispensationModal}
          setShowCreateDispensationModal={setShowCreateDispensationModal}
          dispensationForm={dispensationForm}
          setDispensationForm={setDispensationForm}
          handleCreateDispensation={handleCreateDispensation}
        />

        <BulkFuelStorageTransferAndAnnex30Modals
          loading={loading}
          tanks={tanks}
          showCreateTransferModal={showCreateTransferModal}
          setShowCreateTransferModal={setShowCreateTransferModal}
          transferForm={transferForm}
          setTransferForm={setTransferForm}
          handleCreateTransfer={handleCreateTransfer}
          showConfirmTransferModal={showConfirmTransferModal}
          setShowConfirmTransferModal={setShowConfirmTransferModal}
          selectedTransfer={selectedTransfer}
          confirmTransferForm={confirmTransferForm}
          setConfirmTransferForm={setConfirmTransferForm}
          handleConfirmTransfer={handleConfirmTransfer}
          showExecuteReconciliationModal={showExecuteReconciliationModal}
          setShowExecuteReconciliationModal={setShowExecuteReconciliationModal}
          reconciliationForm={reconciliationForm}
          setReconciliationForm={setReconciliationForm}
          handleExecuteReconciliation={handleExecuteReconciliation}
        />
      </div>
    </VortexBlockShell>
  );
};

export const BulkFuelStorageView: React.FC = () => {
  return (
    <PermissionGuard screenKey="Fuel.BulkStorageTankBrowser">
      <BulkFuelStorageViewContent />
    </PermissionGuard>
  );
};

export default BulkFuelStorageView;
