import React, { useState } from 'react';
import {
  TrendingUp,
  AlertOctagon,
  Truck,
  Plus,
  RefreshCw,
  BarChart3,
  AlertTriangle,
  CheckCircle,
  Building,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { BorderCrossingTabType } from './types';
import { BorderCrossingSummaryCards } from './BorderCrossingSummaryCards';
import { useBorderCrossingData } from './useBorderCrossingData';
import { useBorderCrossingOperations } from './useBorderCrossingOperations';
import { BorderCrossingTabsContent } from './BorderCrossingTabsContent';
import { BorderCrossingModals } from './BorderCrossingModals';

export const BorderCrossingAndProfitabilityView: React.FC = () => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user, availableCompanies, switchCompany } = useAuth();

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    user?.activeCompanyId || getActiveCompanyId() || 1
  );

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  const [activeTab, setActiveTab] = useState<BorderCrossingTabType>('transfers');

  const {
    loading,
    setLoading,
    transfers,
    profitabilitySummary,
    statusFilter,
    setStatusFilter,
    statusMessage,
    setStatusMessage,
    loadData,
    dryRunTransfers,
  } = useBorderCrossingData(selectedCompanyId);

  const {
    showTransferModal,
    setShowTransferModal,
    showDryRunModal,
    setShowDryRunModal,
    selectedTransferForDryRun,
    setSelectedTransferForDryRun,
    dryRunReason,
    setDryRunReason,
    showProfitabilityModal,
    setShowProfitabilityModal,
    newTransfer,
    setNewTransfer,
    newProfitability,
    setNewProfitability,
    handleUpdateTransferStatus,
    handleConfirmDryRun,
    handleCreateTransfer,
    handleRecordProfitability,
  } = useBorderCrossingOperations(selectedCompanyId, setLoading, setStatusMessage, loadData);

  const companyOptions = availableCompanies.map(c => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    availableCompanies.find(c => c.id === selectedCompanyId)?.name ||
    `Empresa ${selectedCompanyId}`;

  const tabsConfig = [
    { id: 'transfers', label: `Cruces Transfer (${transfers.length})`, icon: Truck },
    { id: 'dryrun', label: `Movimientos en Falso (${dryRunTransfers.length})`, icon: AlertOctagon },
    { id: 'profitability', label: 'Tablero de Rentabilidad de Viaje', icon: BarChart3 },
  ];

  return (
    <VortexBlockShell
      blockId="blk-border-crossing"
      code="BOR-01"
      title={t('Cruces Fronterizos (Transfer / Drayage) y Rentabilidad de Viajes')}
      subtitle={t('Despacho intermodal binacional, trazabilidad en puentes internacionales, cargos por falso flete y análisis ejecutivo de margen operativo.')}
      businessRulesKey="Fleet.BorderCrossing"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-2">
          {isPlatformOwner && companyOptions.length > 0 ? (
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
                {activeCompanyName}
              </span>
            </div>
          )}

          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => setShowTransferModal(true)}
          >
            <Plus className="w-4 h-4 mr-1" />
            Nuevo Cruce Transfer
          </VortexButton>

          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => setShowProfitabilityModal(true)}
          >
            <TrendingUp className="w-4 h-4 mr-1" />
            Evaluar Rentabilidad
          </VortexButton>

          <VortexButton
            variant="ghost"
            size="sm"
            onClick={loadData}
            title={t('Actualizar datos de cruces y rentabilidad')}
          >
            <RefreshCw className={`w-4 h-4 ${loading ? 'animate-spin' : ''}`} />
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-6">
        {statusMessage && (
          <div
            className="p-3.5 rounded-[6px] border flex items-center justify-between text-xs"
            style={{
              backgroundColor: statusMessage.type === 'error' ? tokens.semanticCritBg : tokens.semanticOkBg,
              borderColor: statusMessage.type === 'error' ? tokens.semanticCritBorder : tokens.semanticOkBorder,
              color: statusMessage.type === 'error' ? tokens.semanticCritText : tokens.semanticOkText,
            }}
          >
            <div className="flex items-center gap-2">
              {statusMessage.type === 'error' ? (
                <AlertTriangle className="w-4 h-4 shrink-0" />
              ) : (
                <CheckCircle className="w-4 h-4 shrink-0" />
              )}
              <span className="font-semibold">{statusMessage.text}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setStatusMessage(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <BorderCrossingSummaryCards
          profitabilitySummary={profitabilitySummary}
          transfers={transfers}
          dryRunTransfers={dryRunTransfers}
        />

        <VortexTabs
          tabs={tabsConfig}
          activeTab={activeTab}
          onChangeTab={(tabId) => setActiveTab(tabId as BorderCrossingTabType)}
        />

        <BorderCrossingTabsContent
          activeTab={activeTab}
          transfers={transfers}
          dryRunTransfers={dryRunTransfers}
          profitabilitySummary={profitabilitySummary}
          statusFilter={statusFilter}
          setStatusFilter={setStatusFilter}
          setShowTransferModal={setShowTransferModal}
          handleUpdateTransferStatus={handleUpdateTransferStatus}
          setSelectedTransferForDryRun={setSelectedTransferForDryRun}
          setShowDryRunModal={setShowDryRunModal}
        />

        <BorderCrossingModals
          showTransferModal={showTransferModal}
          setShowTransferModal={setShowTransferModal}
          showDryRunModal={showDryRunModal}
          setShowDryRunModal={setShowDryRunModal}
          selectedTransferForDryRun={selectedTransferForDryRun}
          setSelectedTransferForDryRun={setSelectedTransferForDryRun}
          dryRunReason={dryRunReason}
          setDryRunReason={setDryRunReason}
          showProfitabilityModal={showProfitabilityModal}
          setShowProfitabilityModal={setShowProfitabilityModal}
          newTransfer={newTransfer}
          setNewTransfer={setNewTransfer}
          newProfitability={newProfitability}
          setNewProfitability={setNewProfitability}
          handleCreateTransfer={handleCreateTransfer}
          handleConfirmDryRun={handleConfirmDryRun}
          handleRecordProfitability={handleRecordProfitability}
          loading={loading}
        />
      </div>
    </VortexBlockShell>
  );
};
