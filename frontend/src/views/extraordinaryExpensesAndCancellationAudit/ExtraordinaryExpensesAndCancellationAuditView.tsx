import React, { useState, useEffect } from 'react';
import {
  CheckCircle,
  Plus,
  RefreshCw,
  AlertCircle,
  Building,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  useVortexTheme,
  VortexKpiCard,
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { useExtraordinaryAuditOperations } from './useExtraordinaryAuditOperations';
import { ReceiptsTab } from './ReceiptsTab';
import { SettlementAuditLogTab } from './SettlementAuditLogTab';
import { CancellationReasonsTab } from './CancellationReasonsTab';
import { ReasonConceptMappingTab } from './ReasonConceptMappingTab';
import { ReplenishmentsTab } from './ReplenishmentsTab';
import { OperationalMovementsTab } from './OperationalMovementsTab';
import { ReceiptModal } from './ReceiptModal';
import { AuditActionModals } from './AuditActionModals';
import type { ExtraordinaryExpensesAndCancellationAuditViewProps } from './types';

export const ExtraordinaryExpensesAndCancellationAuditView: React.FC<ExtraordinaryExpensesAndCancellationAuditViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(propCompanyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<string>('recibos');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const handleCompanyChange = async (val: string) => {
    const id = parseInt(val, 10);
    if (!isNaN(id)) {
      setSelectedCompanyId(id);
      setActiveCompanyId(id);
      if (switchCompany) {
        await switchCompany(id);
      }
    }
  };

  useEffect(() => {
    if (propCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const ops = useExtraordinaryAuditOperations(selectedCompanyId);

  const formatCurrency = (val: number) => {
    return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(val);
  };

  const currentCompanyName = availableCompanies?.find(c => c.id === selectedCompanyId)?.name || `Empresa ${selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Fleet.ExtraordinaryExpensesAndCancellationAuditManagement">
      <VortexBlockShell
        blockId="blk-extraordinaryexpensesaudit"
        code="FLT-33"
        title={t('Auditoría de Gastos Extraordinarios, Cancelaciones y Reposiciones')}
        subtitle={t('Mesa de Control y Operaciones · Gastos no Previstos en Ruta, Eventos de Liquidación, Causales de Cancelación y Reposición de Fondos')}
        businessRulesKey="Fleet.ExtraordinaryExpensesAndCancellationAuditManagement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {isPlatformOwner && availableCompanies && availableCompanies.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={handleCompanyChange}
                  options={availableCompanies.map(c => ({
                    value: String(c.id),
                    label: c.name || `Empresa ${c.id}`,
                  }))}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {currentCompanyName}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={ops.handleRefreshAll}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => ops.setShowReceiptModal(true)}
              icon={Plus}
            >
              Nuevo Recibo de Gasto
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {ops.actionFeedback && (
            <div
              className="p-3 rounded flex items-center justify-between text-xs font-medium border"
              style={{
                backgroundColor: ops.actionFeedback.type === 'success' ? tokens.semanticOkBg : tokens.semanticWarnBg,
                borderColor: ops.actionFeedback.type === 'success' ? tokens.semanticOkBorder : tokens.semanticWarnBorder,
                color: ops.actionFeedback.type === 'success' ? tokens.semanticOkText : tokens.semanticWarnText,
              }}
            >
              <div className="flex items-center gap-2">
                {ops.actionFeedback.type === 'success' ? <CheckCircle className="w-4 h-4" /> : <AlertCircle className="w-4 h-4" />}
                <span>{ops.actionFeedback.message}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => ops.setActionFeedback(null)}
              >
                ✕
              </VortexButton>
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <VortexKpiCard
              code="KPI-EXP-ACTIVE"
              tokens={tokens}
              title="Recibos de Gasto Activos"
              value={ops.loadingKpis ? '...' : ops.kpis.activeReceiptsCount.toString()}
              unit="Recibos"
              delta="En operación"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-EXP-PENDING"
              tokens={tokens}
              title={t('Gastos Pendientes Autorizar')}
              value={ops.loadingKpis ? '...' : ops.kpis.pendingApprovalCount.toString()}
              unit="Por revisar"
              delta="Firma de supervisor"
              deltaStatus="warn"
            />
            <VortexKpiCard
              code="KPI-EXP-TOTAL"
              tokens={tokens}
              title={t('Gastos Extraordinarios (Mes)')}
              value={ops.loadingKpis ? '...' : formatCurrency(ops.kpis.totalExpensesReceiptMonthMxn)}
              unit="MXN"
              delta="Acumulado periodo"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-EXP-CANCELS"
              tokens={tokens}
              title={t('Cancelaciones Auditadas')}
              value={ops.loadingKpis ? '...' : ops.kpis.cancellationsMonthCount.toString()}
              unit="Eventos"
              delta="Causales registradas"
              deltaStatus="crit"
            />
          </div>

          <VortexBlockShell
            businessRulesKey="fleet"
            title={t('Mesa de Auditoría Operativa y Movimientos de Cuenta')}
            subtitle="Supervisión de gastos imprevistos, bitácoras de liquidación y autorización de reposición automática de fondos."
            tokens={tokens}
          >
            <div className="space-y-4">
              <VortexTabs
                tabs={[
                  { id: 'recibos', label: 'Recibos Gastos Extraordinarios' },
                  { id: 'bitacora', label: 'Bitácora & Aclaraciones Liquidación' },
                  { id: 'cancelaciones', label: 'Motivos de Cancelación' },
                  { id: 'mapeo_conceptos', label: 'Matriz Motivo - Concepto' },
                  { id: 'reposiciones', label: 'Reposición Automática Fondos' },
                  { id: 'movimientos', label: 'Movimientos Operativos' },
                ]}
                activeTab={activeTab}
                onChange={setActiveTab}
              />

              {activeTab === 'recibos' && (
                <ReceiptsTab
                  companyId={selectedCompanyId}
                  textColor={tokens.textSecondary}
                  onNewReceipt={() => ops.setShowReceiptModal(true)}
                />
              )}

              {activeTab === 'bitacora' && (
                <SettlementAuditLogTab
                  companyId={selectedCompanyId}
                  textColor={tokens.textSecondary}
                  onAddComment={() => ops.setShowCommentModal(true)}
                />
              )}

              {activeTab === 'cancelaciones' && (
                <CancellationReasonsTab
                  companyId={selectedCompanyId}
                  textColor={tokens.textSecondary}
                  onNewReason={() => ops.setShowCancellationReasonModal(true)}
                />
              )}

              {activeTab === 'mapeo_conceptos' && (
                <ReasonConceptMappingTab
                  companyId={selectedCompanyId}
                  textColor={tokens.textSecondary}
                />
              )}

              {activeTab === 'reposiciones' && (
                <ReplenishmentsTab
                  companyId={selectedCompanyId}
                  textColor={tokens.textSecondary}
                  onRequestReplenishment={() => ops.setShowReplenishmentModal(true)}
                  onDisapproveReplenishment={() => ops.setShowDisapproveModal(true)}
                />
              )}

              {activeTab === 'movimientos' && (
                <OperationalMovementsTab
                  bgSubtle={tokens.bgSubtle}
                  borderDefault={tokens.borderDefault}
                  textPrimary={tokens.textPrimary}
                  textSecondary={tokens.textSecondary}
                  onSelectAction={(message) => ops.setActionFeedback({ message, type: 'success' })}
                />
              )}
            </div>
          </VortexBlockShell>

          <ReceiptModal
            isOpen={ops.showReceiptModal}
            onClose={() => ops.setShowReceiptModal(false)}
            tokens={tokens}
            receiptForm={ops.receiptForm}
            setReceiptForm={ops.setReceiptForm}
            receiptDetailLine={ops.receiptDetailLine}
            setReceiptDetailLine={ops.setReceiptDetailLine}
            onAddReceiptDetail={ops.handleAddReceiptDetail}
            onSaveReceipt={ops.handleSaveReceipt}
            actionLoading={ops.actionLoading}
            formatCurrency={formatCurrency}
          />

          <AuditActionModals
            tokens={tokens}
            actionLoading={ops.actionLoading}
            showCancellationReasonModal={ops.showCancellationReasonModal}
            setShowCancellationReasonModal={ops.setShowCancellationReasonModal}
            cancellationReasonForm={ops.cancellationReasonForm}
            setCancellationReasonForm={ops.setCancellationReasonForm}
            onSaveCancellationReason={ops.handleSaveCancellationReason}
            showReplenishmentModal={ops.showReplenishmentModal}
            setShowReplenishmentModal={ops.setShowReplenishmentModal}
            replenishmentForm={ops.replenishmentForm}
            setReplenishmentForm={ops.setReplenishmentForm}
            onSaveReplenishment={ops.handleSaveReplenishment}
            showDisapproveModal={ops.showDisapproveModal}
            setShowDisapproveModal={ops.setShowDisapproveModal}
            selectedReplenishmentId={ops.selectedReplenishmentId}
            setSelectedReplenishmentId={ops.setSelectedReplenishmentId}
            disapproveForm={ops.disapproveForm}
            setDisapproveForm={ops.setDisapproveForm}
            onDisapproveReplenishment={ops.handleDisapproveReplenishment}
            showCommentModal={ops.showCommentModal}
            setShowCommentModal={ops.setShowCommentModal}
            selectedTripFolio={ops.selectedTripFolio}
            setSelectedTripFolio={ops.setSelectedTripFolio}
            commentForm={ops.commentForm}
            setCommentForm={ops.setCommentForm}
            onSaveComment={ops.handleSaveComment}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
