import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSelect,
  VortexErrorState,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { Building, Calculator, RefreshCw } from 'lucide-react';
import { CrossBorderAndForeignTradeViewProps } from './crossBorderTypes';
import { useCrossBorderData } from './useCrossBorderData';
import { useCrossBorderOperations } from './useCrossBorderOperations';
import { CrossBorderSummaryCards } from './CrossBorderSummaryCards';
import { CrossBorderAndForeignTradeTabs } from './CrossBorderAndForeignTradeTabs';
import { CrossBorderModalsPart1 } from './CrossBorderModalsPart1';
import { CrossBorderModalsPart2 } from './CrossBorderModalsPart2';

export const CrossBorderAndForeignTradeView: React.FC<CrossBorderAndForeignTradeViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const dataState = useCrossBorderData(companyId);
  const operations = useCrossBorderOperations(dataState);

  const {
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    isPlatformOwner,
    kpis,
    loading,
    loadData,
  } = dataState;

  const { setShowCalculatorModal } = operations;

  return (
    <PermissionGuard screenKey="Fleet.ForeigntradecustomsdeclarationManagement">
      <VortexBlockShell
        title="Operaciones de Comercio Exterior y Cruces Transfronterizos"
        subtitle={t('Control integral de pedimentos SAT, fracciones TIGIE, facturación CFDI 4.0 con Complemento Comercio Exterior 2.0, boletas de intercambio Seguridad y cobranza transfronteriza USA')}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div
                className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
              >
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold" style={{ color: tokens.textPrimary }}>
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || 'Vortex Transportes'}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => setShowCalculatorModal(true)}
              icon={Calculator}
            >
              Calculadora T.C. DOF
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              loading={loading} disabled={loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {(dataState.error || operations.actionError) && (
            <VortexErrorState
              title={t('Error en Comercio Exterior y Cruces Transfronterizos')}
              message={dataState.error || operations.actionError || ''}
              onRetry={() => {
                dataState.setError(null);
                operations.setActionError(null);
                loadData();
              }}
            />
          )}

          <CrossBorderSummaryCards kpis={kpis} />

          <VortexBlockShell businessRulesKey="fleet" title={t('Gestión Transfronteriza y Operaciones de Comercio Exterior')}>
            <CrossBorderAndForeignTradeTabs dataState={dataState} operations={operations} />
          </VortexBlockShell>

          <CrossBorderModalsPart1 operations={operations} />
          <CrossBorderModalsPart2 operations={operations} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default CrossBorderAndForeignTradeView;
