import React from 'react';
import { PlusCircle, Eye, AlertTriangle } from 'lucide-react';
import { VortexButton, VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import { BankAccountSummary, TreasuryHealthResult } from './types';

interface BankAccountsTabProps {
  tokens: any;
  accounts: BankAccountSummary[];
  accountHealthMap: Record<number, TreasuryHealthResult>;
  onOpenCreateModal: () => void;
  onOpenAccountDetails: (id: number) => void;
}

export const BankAccountsTab: React.FC<BankAccountsTabProps> = ({
  tokens,
  accounts,
  accountHealthMap,
  onOpenCreateModal,
  onOpenAccountDetails,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-3">
        <div>
          <h2 className="text-base font-semibold" style={{ color: tokens.textPrimary }}>
            Cuentas Bancarias Operativas
          </h2>
          <p className="text-xs" style={{ color: tokens.textSecondary }}>
            Saldos disponibles en tiempo real, validación de cuentas y salud de conciliación.
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={PlusCircle}
          onClick={onOpenCreateModal}
          size="sm"
        >
          Nueva Cuenta Bancaria
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {accounts.map((acc) => {
          const health = accountHealthMap[acc.id];
          return (
            <div
              key={acc.id}
              className="border rounded-[6px] p-4 transition space-y-4"
              style={{
                backgroundColor: tokens.bgSurface,
                borderColor: tokens.borderDefault,
              }}
            >
              <div className="flex items-start justify-between">
                <div>
                  <span
                    className="text-[11px] font-semibold px-2 py-0.5 rounded-[4px]"
                    style={{
                      backgroundColor: tokens.bgElevated,
                      color: tokens.accentPrimary,
                      border: `1px solid ${tokens.borderDefault}`,
                    }}
                  >
                    {acc.accountType}
                  </span>
                  <h3 className="font-bold text-sm mt-1.5" style={{ color: tokens.textPrimary }}>
                    {acc.bankName}
                  </h3>
                  <p className="text-xs" style={{ color: tokens.textSecondary }}>
                    {acc.alias}
                  </p>
                </div>
                {health && (
                  <VortexStatusBadge
                    status={health.isHealthy ? 'Conciliada' : 'Pendiente Auditoría'}
                    size="sm"
                  />
                )}
              </div>

              <div
                className="space-y-1.5 py-2.5 border-y text-xs"
                style={{ borderColor: tokens.borderDefault }}
              >
                <div className="flex justify-between">
                  <span style={{ color: tokens.textSecondary }}>Número de Cuenta:</span>
                  <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
                    {acc.accountNumber}
                  </span>
                </div>
                <div className="flex justify-between">
                  <span style={{ color: tokens.textSecondary }}>CLABE (18 dígitos):</span>
                  <span className="font-mono" style={{ color: tokens.textPrimary }}>
                    {acc.clabe}
                  </span>
                </div>
                <div className="flex justify-between">
                  <span style={{ color: tokens.textSecondary }}>Cuenta Contable:</span>
                  <span className="font-mono" style={{ color: tokens.textPrimary }}>
                    {acc.accountingAccountCode || '1120-001-0001'}
                  </span>
                </div>
              </div>

              <div>
                <span className="text-xs" style={{ color: tokens.textSecondary }}>
                  
                  {t('Saldo Disponible:')}
                </span>
                <div className="text-xl font-bold font-mono mt-0.5" style={{ color: tokens.textPrimary }}>
                  ${acc.currentBalance.toLocaleString('en-US', { minimumFractionDigits: 2 })}{' '}
                  <span className="text-xs font-normal" style={{ color: tokens.textSecondary }}>
                    {acc.currency}
                  </span>
                </div>
              </div>

              {health && !health.isHealthy && (
                <div
                  className="p-2.5 rounded-[4px] border text-xs"
                  style={{
                    backgroundColor: tokens.semanticWarnBg,
                    borderColor: tokens.semanticWarnBorder,
                    color: tokens.semanticWarnText,
                  }}
                >
                  <p className="font-semibold flex items-center gap-1">
                    <AlertTriangle className="w-3.5 h-3.5" />
                    {health.status}
                  </p>
                  <p className="mt-0.5">{health.message}</p>
                </div>
              )}

              <div className="pt-2 flex justify-end">
                <VortexButton
                  variant="ghost"
                  size="xs"
                  icon={Eye}
                  onClick={() => onOpenAccountDetails(acc.id)}
                >
                  Carátula de Cuenta
                </VortexButton>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
};
