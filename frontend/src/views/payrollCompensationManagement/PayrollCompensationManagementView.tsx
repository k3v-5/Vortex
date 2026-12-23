import React from 'react';
import {
  VortexButton,
  VortexKpiCard,
  VortexBlockShell,
  VortexErrorState,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  usePayrollCompensationOperations,
  PayrollCompensationTabId,
} from './usePayrollCompensationOperations';
import { PayrollCompensationTabsContent } from './PayrollCompensationTabsContent';
import { PayrollCompensationBonusAndSeveranceModals } from './PayrollCompensationBonusAndSeveranceModals';
import { PayrollCompensationDeductionsAndFonacotModals } from './PayrollCompensationDeductionsAndFonacotModals';
import {
  Award,
  DollarSign,
  Scale,
  CheckCircle2,
  RefreshCw,
  Shield,
  Layers,
  Building,
} from 'lucide-react';

export interface PayrollCompensationManagementViewProps {
  companyId?: number;
}

export const PayrollCompensationManagementView: React.FC<PayrollCompensationManagementViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const ops = usePayrollCompensationOperations(propCompanyId);
  const {
    companyId,
    isPlatformOwner,
    dynamicCompanyOptions,
    activeCompanyLabel,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    kpis,
    feedback,
    setFeedback,
    loadData,
  } = ops;

  const tabs = [
    { id: 'bonuses', label: 'Aguinaldos & Timbrado SAT', icon: Award },
    { id: 'severance', label: 'Finiquitos & Liquidaciones LFT', icon: Scale },
    { id: 'deductions', label: 'Descuentos Programados', icon: DollarSign },
    { id: 'alimony', label: 'Pensión Alimenticia Judicial', icon: Shield },
    { id: 'fonacot', label: 'Cédula FONACOT', icon: Layers },
  ];

  return (
    <PermissionGuard screenKey="Payroll.AnnualbonusbatchManagement">
      <VortexBlockShell
        code="PAY-14"
        title={t('Compensaciones, Aguinaldos y Finiquitos')}
        subtitle={t('Cálculo de aguinaldos, liquidación de finiquitos laborales, retenciones judiciales y créditos FONACOT')}
        businessRulesKey="Payroll.CompensationManagement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(companyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyLabel}</span>
              </div>
            )}
            <VortexButton
              variant="ghost"
              size="sm"
              onClick={loadData}
              disabled={loading}
              className="flex items-center gap-2 text-[color:var(--vtx-textSecondary)] hover:text-[color:var(--vtx-accentPrimaryFg)]"
            >
              <RefreshCw className={`w-4 h-4 ${loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {feedback && feedback.type === 'error' && (
            <VortexErrorState
              title={t('Error en Compensaciones y Aguinaldos')}
              message={feedback.message}
              onRetry={loadData}
            />
          )}
          {feedback && feedback.type === 'success' && (
            <div className="p-4 rounded-lg flex items-center justify-between bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkText)]">
              <div className="flex items-center gap-2">
                <CheckCircle2 className="w-5 h-5" />
                <span className="text-sm font-medium">{feedback.message}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => setFeedback(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
            <VortexKpiCard
              code="PAY-01"
              title={t('Aguinaldo Proyectado')}
              value={kpis ? `$${kpis.totalBonusProjected.toLocaleString('es-MX', { minimumFractionDigits: 2 })}` : '$0.00'}
              delta="Provisión Acumulada"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="PAY-02"
              title="Timbrado CFDI 4.0"
              value={kpis ? `${kpis.totalBonusStampedPercentage}%` : '0%'}
              delta="Recibos Validados SAT"
              deltaStatus={kpis && kpis.totalBonusStampedPercentage >= 100 ? 'ok' : 'warn'}
            />
            <VortexKpiCard
              code="PAY-03"
              title={t('Finiquitos Emitidos')}
              value={kpis ? kpis.totalSeveranceSettlementsCount.toString() : '0'}
              delta="Expedientes Dictaminados"
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="PAY-04"
              title="Saldo Retenciones"
              value={kpis ? `$${kpis.totalActiveDeductionsBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}` : '$0.00'}
              delta="Deducciones Activas"
              deltaStatus="warn"
            />
            <VortexKpiCard
              code="PAY-05"
              title={t('Antigüedad Promedio')}
              value={kpis ? `${kpis.averageSeniorityYears} años` : '0 años'}
              delta="Plantilla Laboral Activa"
              deltaStatus="ok"
            />
          </div>

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={(id) => setActiveTab(id as PayrollCompensationTabId)}
          />

          <PayrollCompensationTabsContent ops={ops} />
          <PayrollCompensationBonusAndSeveranceModals ops={ops} />
          <PayrollCompensationDeductionsAndFonacotModals ops={ops} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
