import React, { useState } from 'react';
import {
  Scale,
  TrendingUp,
  PlusCircle,
  RefreshCw,
  X,
  AlertTriangle,
  CheckCircle2,
  FileText,
  Building,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  BankReconciliationTab,
  BankReconciliationAndCashFlowViewProps,
} from './types';
import { useBankReconciliationData } from './useBankReconciliationData';
import { useBankReconciliationOperations } from './useBankReconciliationOperations';
import { BankReconciliationSummaryCards } from './BankReconciliationSummaryCards';
import { BankReconciliationRecordsTab } from './BankReconciliationRecordsTab';
import { BankReconciliationStatementsTab } from './BankReconciliationStatementsTab';
import { BankReconciliationCashFlowTab } from './BankReconciliationCashFlowTab';
import { BankReconciliationModals } from './BankReconciliationModals';

const tabs = [
  { id: 'records', label: 'Expedientes Mensuales', icon: Scale },
  { id: 'statements', label: 'Extractos Bancarios (Movimientos)', icon: FileText },
  { id: 'cashflow', label: 'Flujo de Caja Proyectado 30 Días', icon: TrendingUp },
];

export const BankReconciliationAndCashFlowView: React.FC<BankReconciliationAndCashFlowViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [activeTab, setActiveTab] = useState<BankReconciliationTab>('records');

  const data = useBankReconciliationData(propCompanyId);
  const {
    activeCompanyId,
    handleCompanyChange,
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    dashboard,
    records,
    statementItems,
    cashFlowProjection,
    filteredStatements,
    statementStatusFilter,
    setStatementStatusFilter,
    searchStatement,
    setSearchStatement,
    loadData,
  } = data;

  const ops = useBankReconciliationOperations({
    activeCompanyId,
    setLoading,
    setErrorMsg,
    setSuccessMsg,
    loadData,
  });

  const companyOptions = (availableCompanies && availableCompanies.length > 0)
    ? availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }))
    : [{ value: String(activeCompanyId), label: `Empresa ${activeCompanyId}` }];

  return (
    <div className="space-y-6">
      <VortexBlockShell
        blockId="blk-bank-reconciliation"
        code="TRS-02"
        title={t('Conciliación Bancaria y Flujo de Caja Continuo')}
        subtitle="Procesamiento de estados de cuenta electrónicos, conciliación algorítmica automatizada, libros auxiliares y proyecciones de flujo de caja a 30 días."
        businessRulesKey="Treasury.BankReconciliation"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-2 flex-wrap">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  tokens={tokens}
                  value={String(activeCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                  size="sm"
                />
              </div>
            ) : (
              <div
                className="flex items-center gap-2 px-3 py-1.5 rounded-lg border text-xs"
                style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
              >
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(activeCompanyId))?.label || `Empresa ${activeCompanyId}`}
                </span>
              </div>
            )}
            <VortexButton
              tokens={tokens}
              variant="secondary"
              icon={RefreshCw}
              onClick={loadData}
              loading={loading} disabled={loading}
              size="sm"
            >
              
              {t('Sincronizar')}
            </VortexButton>
            {activeTab === 'records' && (
              <VortexButton
                tokens={tokens}
                variant="primary"
                icon={PlusCircle}
                onClick={() => ops.setShowCreateRecordModal(true)}
                size="sm"
              >
                Abrir Expediente Mensual
              </VortexButton>
            )}
            {activeTab === 'statements' && (
              <VortexButton
                tokens={tokens}
                variant="primary"
                icon={PlusCircle}
                onClick={() => ops.setShowCreateStatementModal(true)}
                size="sm"
              >
                Agregar Línea de Estado de Cuenta
              </VortexButton>
            )}
            {activeTab === 'cashflow' && (
              <VortexButton
                tokens={tokens}
                variant="primary"
                icon={PlusCircle}
                onClick={() => ops.setShowCreateForecastModal(true)}
                size="sm"
              >
                Agregar Partida Proyectada
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="space-y-6">
          {errorMsg && (
            <div
              className="p-4 rounded-[6px] border flex items-start gap-3 text-xs"
              style={{
                backgroundColor: tokens.semanticCritBg,
                borderColor: tokens.semanticCritBorder,
                color: tokens.semanticCritText,
              }}
            >
              <AlertTriangle className="w-4 h-4 shrink-0 mt-0.5" />
              <div className="flex-1">
                <p className="font-semibold">Alerta de Validación</p>
                <p>{errorMsg}</p>
              </div>
              <VortexButton tokens={tokens} variant="ghost" size="xs" onClick={() => setErrorMsg(null)}>
                <X className="w-4 h-4" />
              </VortexButton>
            </div>
          )}

          {successMsg && (
            <div
              className="p-4 rounded-[6px] border flex items-start gap-3 text-xs"
              style={{
                backgroundColor: tokens.semanticOkBg,
                borderColor: tokens.semanticOkBorder,
                color: tokens.semanticOkText,
              }}
            >
              <CheckCircle2 className="w-4 h-4 shrink-0 mt-0.5" />
              <div className="flex-1">{successMsg}</div>
              <VortexButton tokens={tokens} variant="ghost" size="xs" onClick={() => setSuccessMsg(null)}>
                <X className="w-4 h-4" />
              </VortexButton>
            </div>
          )}

          <BankReconciliationSummaryCards dashboard={dashboard} />

          <VortexTabs
            tokens={tokens}
            tabs={tabs}
            activeTab={activeTab}
            onChange={(id) => setActiveTab(id as BankReconciliationTab)}
          />

          {activeTab === 'records' && (
            <BankReconciliationRecordsTab
              tokens={tokens}
              records={records}
              onDetail={(rec) => {
                ops.setSelectedRecord(rec);
                ops.setShowDetailRecordModal(true);
              }}
              onAutoMatch={ops.handleAutoMatch}
              onClose={(rec) => {
                ops.setSelectedRecord(rec);
                ops.setShowCloseRecordModal(true);
              }}
            />
          )}

          {activeTab === 'statements' && (
            <BankReconciliationStatementsTab
              tokens={tokens}
              statementItems={statementItems}
              filteredStatements={filteredStatements}
              searchStatement={searchStatement}
              setSearchStatement={setSearchStatement}
              statementStatusFilter={statementStatusFilter}
              setStatementStatusFilter={setStatementStatusFilter}
              onManualMatch={(item) => {
                ops.setManualMatchTargetStmtId(item.id);
                ops.setManualMatchPayload({
                  ...ops.manualMatchPayload,
                  bankStatementItemId: item.id,
                });
                ops.setShowManualMatchModal(true);
              }}
              hasRecords={records.length > 0}
            />
          )}

          {activeTab === 'cashflow' && (
            <BankReconciliationCashFlowTab
              tokens={tokens}
              cashFlowProjection={cashFlowProjection}
            />
          )}
        </div>
      </VortexBlockShell>

      <BankReconciliationModals
        tokens={tokens}
        loading={loading}
        showCreateRecordModal={ops.showCreateRecordModal}
        setShowCreateRecordModal={ops.setShowCreateRecordModal}
        newRecord={ops.newRecord}
        setNewRecord={ops.setNewRecord}
        handleCreateRecord={ops.handleCreateRecord}
        showDetailRecordModal={ops.showDetailRecordModal}
        setShowDetailRecordModal={ops.setShowDetailRecordModal}
        selectedRecord={ops.selectedRecord}
        showCloseRecordModal={ops.showCloseRecordModal}
        setShowCloseRecordModal={ops.setShowCloseRecordModal}
        closePayload={ops.closePayload}
        setClosePayload={ops.setClosePayload}
        handleCloseRecord={ops.handleCloseRecord}
        showAutoMatchResultModal={ops.showAutoMatchResultModal}
        setShowAutoMatchResultModal={ops.setShowAutoMatchResultModal}
        autoMatchResult={ops.autoMatchResult}
        showCreateStatementModal={ops.showCreateStatementModal}
        setShowCreateStatementModal={ops.setShowCreateStatementModal}
        newStatement={ops.newStatement}
        setNewStatement={ops.setNewStatement}
        handleCreateStatement={ops.handleCreateStatement}
        showManualMatchModal={ops.showManualMatchModal}
        setShowManualMatchModal={ops.setShowManualMatchModal}
        manualMatchTargetStmtId={ops.manualMatchTargetStmtId}
        manualMatchPayload={ops.manualMatchPayload}
        setManualMatchPayload={ops.setManualMatchPayload}
        handleManualMatchSubmit={ops.handleManualMatchSubmit}
        showCreateForecastModal={ops.showCreateForecastModal}
        setShowCreateForecastModal={ops.setShowCreateForecastModal}
        newForecast={ops.newForecast}
        setNewForecast={ops.setNewForecast}
        handleCreateForecast={ops.handleCreateForecast}
      />
    </div>
  );
};

export default BankReconciliationAndCashFlowView;
