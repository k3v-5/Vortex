import React, { useState, useEffect } from 'react';
import {
  FileText,
  Scale,
  Calculator,
  Settings,
  Layers,
  RefreshCw,
  Plus,
  Building2,
  ArrowRightLeft,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexKpiCard,
  VortexStatusBadge,
  VortexTabs,
  useVortexI18n,
} from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { FinancialStatementsViewProps } from './types';
import { useFinancialStatementsOperations } from './useFinancialStatementsOperations';
import { IncomeStatementTab } from './IncomeStatementTab';
import { BalanceSheetTab } from './BalanceSheetTab';
import { TrialBalanceTab } from './TrialBalanceTab';
import { PeriodsAndParamsTab } from './PeriodsAndParamsTab';
import { AuxiliaryLedgerTab } from './AuxiliaryLedgerTab';
import { ModularEnginesTab } from './ModularEnginesTab';
import { FinancialStatementsModals } from './FinancialStatementsModals';

export const FinancialStatementsView: React.FC<FinancialStatementsViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isPlatformOwner ||
      user?.isSuperAdmin ||
      user?.roles?.some((r: string) => /admin|platformowner/i.test(r))
  );

  const [companyId, setCompanyId] = useState<number>(propCompanyId ?? user?.activeCompanyId ?? 0);

  useEffect(() => {
    if (propCompanyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  const [activeTab, setActiveTab] = useState<string>('income-statement');
  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('brw-estado-resultados');
  const [activeLookupKey, setActiveLookupKey] = useState<string>('');

  const ops = useFinancialStatementsOperations(companyId);

  const currentCompanyName =
    availableCompanies?.find((c) => c.id === companyId)?.name || `Empresa ${companyId}`;

  return (
    <PermissionGuard screenKey="Treasury.FinancialstatementconfigurationManagement">
      <div className="space-y-6 p-6">
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 border-b pb-5 border-[color:var(--vtx-borderDefault)]">
          <div>
            <div className="flex items-center gap-3">
              <h1 className="text-2xl font-black tracking-tight" style={{ color: tokens.textPrimary }}>
                Estados Financieros, Balance General y P&L
              </h1>
              <VortexStatusBadge status="SUCCESS" labelOverride="ACTIVO" />
              <span className="text-xs text-[color:var(--vtx-textMuted)] font-mono">
                ({ops.configurations.length} Estructuras)
              </span>
            </div>
            <p className="text-sm mt-1" style={{ color: tokens.textSecondary }}>
              Balance General, Estado de Resultados analítico con comparativa presupuestal, Balanza Fiscal SAT Anexo 24,
              administración de periodos contables y parámetros corporativos.
            </p>
          </div>

          <div className="flex items-center gap-3">
            <div className="flex items-center gap-2 bg-[color:var(--vtx-bgElevated)] px-3 py-1.5 rounded-lg border border-[color:var(--vtx-borderDefault)] text-xs font-mono">
              <Building2 className="w-4 h-4 text-[color:var(--vtx-textMuted)]" />
              <span className="text-[color:var(--vtx-textMuted)]">{t('common.company', 'Empresa')}:</span>
              <span className="font-bold text-[color:var(--vtx-textPrimary)]">{currentCompanyName}</span>
              {isPlatformOwner && availableCompanies && availableCompanies.length > 1 && (
                <div className="flex items-center gap-1 ml-2">
                  {availableCompanies.map((comp) => (
                    <VortexButton
                      key={comp.id}
                      variant={companyId === comp.id ? 'primary' : 'ghost'}
                      size="xs"
                      onClick={() => {
                        setCompanyId(comp.id);
                        if (switchCompany) switchCompany(comp.id);
                      }}
                    >
                      {comp.name ? comp.name.substring(0, 3).toUpperCase() : `E${comp.id}`}
                    </VortexButton>
                  ))}
                </div>
              )}
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => ops.setIsNewConfigModalOpen(true)}
            >
              {t('financial.newStructure', 'Nueva Estructura')}
            </VortexButton>

            <VortexButton
              variant="secondary"
              icon={RefreshCw}
              onClick={ops.loadData}
              loading={ops.loading} disabled={ops.loading}
            >
              {ops.loading ? t('common.loading', 'Cargando...') : t('common.refresh', 'Actualizar')}
            </VortexButton>
          </div>
        </div>

        {ops.feedback && (
          <div
            className={`p-4 rounded-lg flex items-center justify-between text-sm ${
              ops.feedback.type === 'ok'
                ? 'bg-[color:var(--vtx-semanticOkBg)] border border-[color:var(--vtx-semanticOkBorder)] text-[color:var(--vtx-semanticOkText)]'
                : 'bg-[color:var(--vtx-semanticCritBg)] border border-[color:var(--vtx-semanticCritBorder)] text-[color:var(--vtx-semanticCritText)]'
            }`}
          >
            <span>{ops.feedback.text}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => ops.setFeedback(null)}
              className="font-bold ml-4"
            >
              ×
            </VortexButton>
          </div>
        )}

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
          <VortexKpiCard
            code="REV"
            title={t('Ingresos Netos (P&L)')}
            value={`$${ops.kpis?.netRevenueMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 }) || '0.00'}`}
            delta="+8.4% vs mes anterior"
            deltaStatus="ok"
          />
          <VortexKpiCard
            code="MRG"
            title={t('Margen Bruto')}
            value={`${ops.kpis?.grossMarginPercent || 0}%`}
            delta="Costo de ventas controlado"
            deltaStatus="ok"
          />
          <VortexKpiCard
            code="OPR"
            title={t('Margen Operativo')}
            value={`${ops.kpis?.operatingMarginPercent || 0}%`}
            delta="EBITDA institucional"
            deltaStatus="ok"
          />
          <VortexKpiCard
            code="NET"
            title="Utilidad Neta Ejercicio"
            value={`$${ops.kpis?.netIncomeMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 }) || '0.00'}`}
            delta="Conforme a NIF B-3"
            deltaStatus="ok"
          />
          <VortexKpiCard
            code="AST"
            title={t('Activo Total')}
            value={`$${ops.kpis?.totalAssetsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 }) || '0.00'}`}
            delta={`Razón Circulante: ${ops.kpis?.currentRatio || 0}`}
            deltaStatus="ok"
          />
          <VortexKpiCard
            code="PER"
            title="Periodos Contables"
            value={`${ops.kpis?.closedPeriodsCount || 0} / 12`}
            delta={ops.kpis?.isFiscalTrialBalanced ? 'Balanza Cuadrada SAT' : 'Pendiente'}
            deltaStatus={ops.kpis?.isFiscalTrialBalanced ? 'ok' : 'crit'}
          />
        </div>

        <VortexTabs
          activeTab={activeTab}
          onChange={setActiveTab}
          tabs={[
            { id: 'income-statement', label: 'Estado de Resultados (P&L)', icon: Calculator },
            { id: 'balance-sheet', label: 'Balance General', icon: Scale },
            { id: 'trial-balance', label: 'Balanza Fiscal SAT', icon: FileText },
            { id: 'periods-and-params', label: 'Periodos y Parámetros', icon: Settings },
            { id: 'auxiliary-ledger', label: 'Auxiliar y Reclasificación', icon: ArrowRightLeft },
            { id: 'browsers-lookups', label: 'Motores Modulares', icon: Layers },
          ]}
        />

        {activeTab === 'income-statement' && (
          <IncomeStatementTab incomeReport={ops.incomeReport} />
        )}

        {activeTab === 'balance-sheet' && (
          <BalanceSheetTab balanceReport={ops.balanceReport} />
        )}

        {activeTab === 'trial-balance' && (
          <TrialBalanceTab trialBalance={ops.trialBalance} />
        )}

        {activeTab === 'periods-and-params' && (
          <PeriodsAndParamsTab
            periods={ops.periods}
            parameters={ops.parameters}
            onClosePeriod={(p) => {
              ops.setClosePeriodData({
                fiscalYear: p.fiscalYear,
                fiscalMonth: p.fiscalMonth,
                authorizationTokenHmac: '',
              });
              ops.setIsClosePeriodModalOpen(true);
            }}
            onEditParam={(param) => {
              ops.setSelectedParam(param);
              ops.setParamValue(param.parameterValue);
              ops.setIsParamModalOpen(true);
            }}
          />
        )}

        {activeTab === 'auxiliary-ledger' && (
          <AuxiliaryLedgerTab
            auxiliaryLedger={ops.auxiliaryLedger}
            onOpenTransferModal={() => ops.setIsTransferModalOpen(true)}
            onTransferItem={(item) => {
              ops.setTransferData({
                sourceMovementId: item.id,
                sourceAccountCode: item.accountCode,
                targetAccountCode: '',
                amountMxn: item.creditMxn > 0 ? String(item.creditMxn) : String(item.debitMxn),
                reclassificationReason: '',
                authorizationTokenHmac: '',
              });
              ops.setIsTransferModalOpen(true);
            }}
          />
        )}

        {activeTab === 'browsers-lookups' && (
          <ModularEnginesTab
            companyId={companyId}
            activeBrowserKey={activeBrowserKey}
            setActiveBrowserKey={setActiveBrowserKey}
            activeLookupKey={activeLookupKey}
            setActiveLookupKey={setActiveLookupKey}
            onSelectLookup={(item) => {
              if (item) {
                ops.setFeedback({
                  type: 'ok',
                  text: `Registro seleccionado en ${activeLookupKey}: [${item.id}] ${item.description}`,
                });
              }
            }}
          />
        )}

        <FinancialStatementsModals
          isNewConfigModalOpen={ops.isNewConfigModalOpen}
          setIsNewConfigModalOpen={ops.setIsNewConfigModalOpen}
          newConfig={ops.newConfig}
          setNewConfig={ops.setNewConfig}
          handleCreateConfig={ops.handleCreateConfig}
          isClosePeriodModalOpen={ops.isClosePeriodModalOpen}
          setIsClosePeriodModalOpen={ops.setIsClosePeriodModalOpen}
          closePeriodData={ops.closePeriodData}
          setClosePeriodData={ops.setClosePeriodData}
          handleClosePeriod={ops.handleClosePeriod}
          isTransferModalOpen={ops.isTransferModalOpen}
          setIsTransferModalOpen={ops.setIsTransferModalOpen}
          transferData={ops.transferData}
          setTransferData={ops.setTransferData}
          handleTransferMovement={ops.handleTransferMovement}
          isParamModalOpen={ops.isParamModalOpen}
          setIsParamModalOpen={ops.setIsParamModalOpen}
          selectedParam={ops.selectedParam}
          paramValue={ops.paramValue}
          setParamValue={ops.setParamValue}
          handleUpdateParam={ops.handleUpdateParam}
        />
      </div>
    </PermissionGuard>
  );
};

export default FinancialStatementsView;
