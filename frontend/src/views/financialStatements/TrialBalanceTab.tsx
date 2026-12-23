import React from 'react';
import {
  VortexBlockShell,
  VortexStatusBadge,
  VortexEnterpriseDataGrid,
 useVortexI18n, } from '../../components/vortex';
import { TrialBalanceReportResultDto } from './types';
import { getTrialColumns } from './financialStatementsColumns';

interface TrialBalanceTabProps {
  trialBalance: TrialBalanceReportResultDto | null;
}

export const TrialBalanceTab: React.FC<TrialBalanceTabProps> = ({ trialBalance }) => {
  const { t } = useVortexI18n();
  const columns = getTrialColumns();

  return (
    <div className="space-y-6">
      <VortexBlockShell
        title={t('Balanza de Comprobación Fiscal SAT (Anexo 24 RMF)')}
        subtitle="Reporte analítico mensual para contabilidad electrónica con código agrupador SAT y verificación de saldos deudores y acreedores."
        headerExtra={
          <div className="flex items-center gap-3">
            <span className="text-xs text-[color:var(--vtx-textMuted)]">
              Cargos:{' '}
              <strong className="text-[var(--vtx-textPrimary)]">
                ${trialBalance?.totalDebitsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </strong>
            </span>
            <span className="text-xs text-[color:var(--vtx-textMuted)]">
              Abonos:{' '}
              <strong className="text-[var(--vtx-textPrimary)]">
                ${trialBalance?.totalCreditsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </strong>
            </span>
            <VortexStatusBadge
              status={trialBalance?.isBalanced ? 'SUCCESS' : 'DANGER'}
              labelOverride={trialBalance?.isBalanced ? 'CUADRADA' : 'DESCUADRADA'}
            />
          </div>
        }
      >
        <VortexEnterpriseDataGrid
          columns={columns}
          data={trialBalance?.items || []}
          title={t('Cuentas Contables y Saldos Fiscales')}
        />
      </VortexBlockShell>
    </div>
  );
};
