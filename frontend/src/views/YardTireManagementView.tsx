import React, { useEffect } from 'react';
import { RefreshCw, AlertTriangle, CheckCircle, XCircle } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexSpinner, useVortexI18n,
} from '../components/vortex';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  useYardTireState,
  useYardTireOperations,
  YardTireSummaryCards,
  YardTireTabs,
  YardTireModals,
} from './yardTireManagement';

export interface YardTireManagementViewProps {
  companyId?: number;
}

export const YardTireManagementView: React.FC<YardTireManagementViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useYardTireState(companyId);
  const ops = useYardTireOperations(state);

  const {
    selectedCompanyId,
    setSelectedCompanyId,
    loading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    summary,
  } = state;

  useEffect(() => {
    if (companyId && companyId !== selectedCompanyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId, selectedCompanyId, setSelectedCompanyId]);

  return (
    <PermissionGuard screenKey="Workshop.YardTireManagementManagement">
      <VortexBlockShell
        blockId="blk-yardtiremanagement"
        code="YRD-02"
        title={t('Control de Neumáticos en Patio y Puntos de Apoyo')}
        subtitle={t('Ciclo de vida, torque en lb-ft, profundímetro digital 3 puntos, cascos y semáforo de desgaste.')}
        businessRulesKey="Yard.YardTireManagement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={ops.loadData}
              loading={loading} disabled={loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {errorMsg && (
            <div
              className="p-3.5 rounded-[6px] border flex items-center justify-between text-xs"
              style={{
                backgroundColor: tokens.semanticCritBg,
                borderColor: tokens.semanticCritBorder,
                color: tokens.semanticCritText,
              }}
            >
              <div className="flex items-center gap-2">
                <AlertTriangle className="w-4 h-4 shrink-0" />
                <span className="font-semibold">{errorMsg}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => setErrorMsg(null)}
              >
                <XCircle className="w-4 h-4" />
              </VortexButton>
            </div>
          )}

          {successMsg && (
            <div
              className="p-3.5 rounded-[6px] border flex items-center justify-between text-xs"
              style={{
                backgroundColor: tokens.semanticOkBg,
                borderColor: tokens.semanticOkBorder,
                color: tokens.semanticOkText,
              }}
            >
              <div className="flex items-center gap-2">
                <CheckCircle className="w-4 h-4 shrink-0" />
                <span className="font-semibold">{successMsg}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => setSuccessMsg(null)}
              >
                <XCircle className="w-4 h-4" />
              </VortexButton>
            </div>
          )}

          <YardTireSummaryCards summary={summary} />

          {loading && !summary ? (
            <div className="py-12 flex justify-center items-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <YardTireTabs state={state} />
          )}

          <YardTireModals state={state} ops={ops} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
export default YardTireManagementView;
