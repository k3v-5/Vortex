import React from 'react';
import {
  FileText,
  Plus,
  RefreshCw,
  Truck,
  Users,
  Shield,
  Layers,
  FileSpreadsheet,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { useAuth, formatSessionAuthorizer } from '../contexts/AuthContext';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs, useVortexI18n,
} from '../components/vortex';
import {
  usePartnerSettlementState,
  usePartnerSettlementOperations,
  usePartnerColumns,
  useAllyColumns,
  useYardColumns,
  useTieDownColumns,
  useAuditColumns,
  useTripDetailColumns,
  useExpenseDetailColumns,
  PartnerSettlementSummaryCards,
  PartnerSettlementTabs,
  PartnerSettlementDetailModal,
  PartnerSettlementModals,
} from './partnerSettlement';
import { api } from '../api/client';

export interface PartnerSettlementViewProps {
  companyId?: number;
}

export const PartnerSettlementView: React.FC<PartnerSettlementViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const actorName = formatSessionAuthorizer(user);

  const state = usePartnerSettlementState();
  const {
    activeTab,
    setActiveTab,
    loading,
    feedback,
    setFeedback,
    kpis,
    partnerSettlements,
    allySettlements,
    yardSettlements,
    tieDownSettlements,
    auditLogs,
    selectedSettlement,
    setSelectedSettlement,
    showDetailModal,
    setShowDetailModal,
    setShowDeauthorizeModal,
    setShowExpenseModal,
    setShowCreatePartnerModal,
    selectedSettlementIds,
    setSelectedSettlementIds,
  } = state;

  const ops = usePartnerSettlementOperations({
    state,
    companyId,
    actorName,
  });

  const partnerColumns = usePartnerColumns({
    partnerSettlements,
    selectedSettlementIds,
    setSelectedSettlementIds,
    onViewDetail: async (settlement) => {
      try {
        const full = await api.partnerSettlement.getSettlementById(settlement.id);
        setSelectedSettlement(full);
        setShowDetailModal(true);
      } catch (err: any) {
        setFeedback({ message: err.message || 'Error al obtener detalle.', type: 'error' });
      }
    },
    onAuthorize: ops.handleAuthorize,
    onOpenDeauthorize: (settlement) => {
      setSelectedSettlement(settlement);
      setShowDeauthorizeModal(true);
    },
  });

  const allyColumns = useAllyColumns();
  const yardColumns = useYardColumns();
  const tieDownColumns = useTieDownColumns();
  const auditColumns = useAuditColumns();

  const tripDetailColumns = useTripDetailColumns({
    selectedSettlement,
    onExcludeTrip: ops.handleExcludeTrip,
  });

  const expenseDetailColumns = useExpenseDetailColumns();

  const tabItems = [
    { id: 'partners', label: `Liquidaciones a Socios (${partnerSettlements.length})`, icon: Users },
    { id: 'allies', label: `Líneas Aliadas (${allySettlements.length})`, icon: Truck },
    { id: 'yard', label: `Movimientos Patio (${yardSettlements.length})`, icon: Layers },
    { id: 'tiedown', label: `Amarradores (${tieDownSettlements.length})`, icon: Shield },
    { id: 'treasury', label: 'Layouts Tesorería', icon: FileSpreadsheet },
    { id: 'audit', label: `Bitácora Criptográfica (${auditLogs.length})`, icon: FileText },
  ];

  return (
    <VortexBlockShell
      blockId="blk-partnersettlement"
      code="BIL-08"
      title={t('Liquidación de Socios, Líneas Aliadas y Maniobras')}
      subtitle={t('Liquidación a socios permisionarios, líneas aliadas de interconexión, cuadrillas de amarre, maniobras de patio y dispersión bancaria')}
      businessRulesKey="Billing.PartnerSettlement"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-2">
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => ops.loadData()}
            disabled={loading}
            loading={loading}
            icon={RefreshCw}
            title={t('Refrescar datos')}
          >
            
            {t('Actualizar')}
          </VortexButton>

          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => setShowCreatePartnerModal(true)}
            icon={Plus}
          >
            Nueva Liquidación Socio
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {feedback && (
          <div
            className={`p-4 rounded-xl flex items-center justify-between text-sm ${
              feedback.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
            }`}
          >
            <span>{feedback.message}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setFeedback(null)}
            >
              ✕
            </VortexButton>
          </div>
        )}

        <PartnerSettlementSummaryCards kpis={kpis} />

        <VortexTabs
          tabs={tabItems}
          activeTab={activeTab}
          onChange={(id) => setActiveTab(id as any)}
        />

        <PartnerSettlementTabs
          state={state}
          partnerColumns={partnerColumns}
          allyColumns={allyColumns}
          yardColumns={yardColumns}
          tieDownColumns={tieDownColumns}
          auditColumns={auditColumns}
          onGenerateTreasuryLayout={ops.handleGenerateTreasuryLayout}
          onDownloadLayoutFile={ops.downloadLayoutFile}
        />

        <PartnerSettlementDetailModal
          isOpen={showDetailModal}
          onClose={() => setShowDetailModal(false)}
          selectedSettlement={selectedSettlement}
          tripDetailColumns={tripDetailColumns}
          expenseDetailColumns={expenseDetailColumns}
          onOpenExpenseModal={() => setShowExpenseModal(true)}
        />

        <PartnerSettlementModals
          state={state}
          onCreateSettlement={ops.handleCreatePartnerSettlement}
          onDeauthorize={ops.handleDeauthorize}
          onAddExpense={ops.handleAddExpense}
        />
      </div>
    </VortexBlockShell>
  );
};
export default PartnerSettlementView;
