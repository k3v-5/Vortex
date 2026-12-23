import React, { useEffect, useMemo, useCallback } from 'react';
import {
  Banknote,
  Plus,
  FileSpreadsheet,
  Users,
  ShieldCheck,
  Building2,
  Receipt,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexTabs,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import type { PartnerTripSettlementDto } from '../types/modular-engine';
import { useTripSettlementState } from './tripSettlements/useTripSettlementState';
import { useTripSettlementOperations } from './tripSettlements/useTripSettlementOperations';
import {
  getSettlementColumns,
  getLasherColumns,
  getLayoutColumns,
} from './tripSettlements/tripSettlementColumns';
import { TripSettlementSummaryCards } from './tripSettlements/TripSettlementSummaryCards';
import { TripSettlementsTab } from './tripSettlements/TripSettlementsTab';
import { TripSettlementLashersTab } from './tripSettlements/TripSettlementLashersTab';
import { TripSettlementTreasuryTab } from './tripSettlements/TripSettlementTreasuryTab';
import { TripSettlementExplorersTab } from './tripSettlements/TripSettlementExplorersTab';
import { TripSettlementModals } from './tripSettlements/TripSettlementModals';

interface TripSettlementsViewProps {
  companyId?: number;
}

export const TripSettlementsView: React.FC<TripSettlementsViewProps> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useTripSettlementState(companyId);
  const operations = useTripSettlementOperations(state);

  const {
    activeTab,
    setActiveTab,
    searchFilter,
    setSearchFilter,
    statusFilter,
    setStatusFilter,
    loading,
    error,
    filteredSettlements,
    lasherReceipts,
    treasuryLayouts,
    selectedBrowserKey,
    setSelectedBrowserKey,
    selectedLookupKey,
    setSelectedLookupKey,
    selectedLookupItem,
    setSelectedLookupItem,
    setSelectedSettlement,
    setIsDetailModalOpen,
    setIsAuthModalOpen,
    setAuthForm,
    setIsCancelModalOpen,
    setIsNewSettlementModalOpen,
    setGroupLashersForm,
    setIsGroupLashersModalOpen,
    setIsNewLasherReceiptModalOpen,
    setIsNewLayoutModalOpen,
    metrics,
  } = state;

  const { loadData } = operations;

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleViewDetail = useCallback(
    (row: PartnerTripSettlementDto) => {
      setSelectedSettlement(row);
      setIsDetailModalOpen(true);
    },
    [setSelectedSettlement, setIsDetailModalOpen]
  );

  const handleOpenAuth = useCallback(
    (row: PartnerTripSettlementDto) => {
      setSelectedSettlement(row);
      setAuthForm((prev) => ({ ...prev, settlementId: row.id }));
      setIsAuthModalOpen(true);
    },
    [setSelectedSettlement, setAuthForm, setIsAuthModalOpen]
  );

  const handleOpenCancel = useCallback(
    (row: PartnerTripSettlementDto) => {
      setSelectedSettlement(row);
      setIsCancelModalOpen(true);
    },
    [setSelectedSettlement, setIsCancelModalOpen]
  );

  const settlementColumns = useMemo(
    () => getSettlementColumns(tokens, handleViewDetail, handleOpenAuth, handleOpenCancel),
    [tokens, handleViewDetail, handleOpenAuth, handleOpenCancel]
  );

  const lasherColumns = useMemo(() => getLasherColumns(tokens), [tokens]);
  const layoutColumns = useMemo(() => getLayoutColumns(tokens), [tokens]);

  return (
    <div className="space-y-6">
      <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
        <div>
          <h1
            className="text-2xl font-bold tracking-tight"
            style={{ color: tokens.textPrimary }}
          >
            Liquidación Integral de Viajes y Tesorería
          </h1>
          <p
            className="text-sm mt-1"
            style={{ color: tokens.textSecondary }}
          >
            Liquidación de fletes para socios y permisionarios, control y agrupación de maniobristas de carga, y dispersión bancaria automatizada.
          </p>
        </div>
        <div className="flex items-center gap-2">
          {activeTab === 'settlements' && (
            <VortexButton
              variant="primary"
              onClick={() => setIsNewSettlementModalOpen(true)}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nueva Liquidación
            </VortexButton>
          )}
          {activeTab === 'lashers' && (
            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => {
                  setGroupLashersForm((prev) => ({
                    ...prev,
                    receiptIds: lasherReceipts.filter((r) => r.status === 'GENERADO').map((r) => r.id),
                  }));
                  setIsGroupLashersModalOpen(true);
                }}
              >
                <Users className="w-4 h-4 mr-1.5" />
                Agrupar Recibos
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={() => setIsNewLasherReceiptModalOpen(true)}
              >
                <Plus className="w-4 h-4 mr-1.5" />
                Nuevo Recibo
              </VortexButton>
            </div>
          )}
          {activeTab === 'treasury' && (
            <VortexButton
              variant="primary"
              onClick={() => setIsNewLayoutModalOpen(true)}
            >
              <FileSpreadsheet className="w-4 h-4 mr-1.5" />
              
              {t('Generar Layout Bancario')}
            </VortexButton>
          )}
        </div>
      </div>

      {error && (
        <VortexErrorState
          title={t('Error en Liquidación de Viajes')}
          message={error}
          onRetry={loadData}
        />
      )}

      <TripSettlementSummaryCards tokens={tokens} metrics={metrics} />

      <VortexTabs
        tokens={tokens}
        activeTab={activeTab}
        onChange={(k) => setActiveTab(k as typeof activeTab)}
        tabs={[
          { id: 'settlements', label: 'Liquidaciones de Socios', icon: Banknote },
          { id: 'lashers', label: 'Amarradores y Patio', icon: Receipt },
          { id: 'treasury', label: 'Layouts de Dispersión', icon: FileSpreadsheet },
          { id: 'browsers', label: 'Exploradores Tabulares', icon: ShieldCheck },
          { id: 'lookups', label: 'Búsquedas de Catálogo', icon: Building2 },
        ]}
      />

      {activeTab === 'settlements' && (
        <TripSettlementsTab
          tokens={tokens}
          searchFilter={searchFilter}
          setSearchFilter={setSearchFilter}
          statusFilter={statusFilter}
          setStatusFilter={setStatusFilter}
          onRefresh={loadData}
          loading={loading}
          filteredSettlements={filteredSettlements}
          columns={settlementColumns}
        />
      )}

      {activeTab === 'lashers' && (
        <TripSettlementLashersTab
          tokens={tokens}
          loading={loading}
          lasherReceipts={lasherReceipts}
          columns={lasherColumns}
          onRefresh={loadData}
        />
      )}

      {activeTab === 'treasury' && (
        <TripSettlementTreasuryTab
          tokens={tokens}
          loading={loading}
          treasuryLayouts={treasuryLayouts}
          columns={layoutColumns}
          onRefresh={loadData}
        />
      )}

      {(activeTab === 'browsers' || activeTab === 'lookups') && (
        <TripSettlementExplorersTab
          activeTab={activeTab}
          selectedBrowserKey={selectedBrowserKey}
          setSelectedBrowserKey={setSelectedBrowserKey}
          selectedLookupKey={selectedLookupKey}
          setSelectedLookupKey={setSelectedLookupKey}
          selectedLookupItem={selectedLookupItem}
          setSelectedLookupItem={setSelectedLookupItem}
          companyId={companyId}
          tokens={tokens}
        />
      )}

      <TripSettlementModals state={state} operations={operations} />
    </div>
  );
};
