import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexEmptyState,
  VortexSpinner,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  CorporateBankAccountDto,
  BankMovementTransactionDto,
} from '../../types/modular-engine';
import {
  PlusCircle,
  ArrowRightLeft,
} from 'lucide-react';
import {
  formatCurrency,
  getMovementsColumns,
} from './treasuryAndDisabilitiesColumns';

interface Props {
  accounts: CorporateBankAccountDto[];
  selectedAccountId: number | null;
  movements: BankMovementTransactionDto[];
  loadingMovements: boolean;
  onAccountSelect: (id: number) => void;
  onNewAccount: () => void;
  onTransfer: () => void;
  onNewMovement: () => void;
}

export const TreasuryAndDisabilitiesAccountsTab: React.FC<Props> = ({
  accounts,
  selectedAccountId,
  movements,
  loadingMovements,
  onAccountSelect,
  onNewAccount,
  onTransfer,
  onNewMovement,
}) => {
  const { t } = useVortexI18n();
  const selectedAccount = accounts.find((a) => a.id === selectedAccountId);
  const movementsColumns = getMovementsColumns();

  return (
    <div className="space-y-6">
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <VortexBlockShell
          businessRulesKey="treasury"
          title={t('Cuentas Bancarias Registradas')}
          headerExtra={
            <div className="flex gap-2">
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={onNewAccount}
              >
                
                {t('Nueva Cuenta')}
              </VortexButton>
              <VortexButton
                variant="secondary"
                size="sm"
                icon={ArrowRightLeft}
                onClick={onTransfer}
              >
                Traspaso
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3">
            {accounts.length === 0 ? (
              <VortexEmptyState
                title={t('No hay cuentas registradas')}
                description="Agregue cuentas bancarias corporativas para comenzar a registrar movimientos."
              />
            ) : (
              accounts.map((acc) => (
                <div
                  key={acc.id}
                  onClick={() => onAccountSelect(acc.id)}
                  className={`p-3.5 rounded-lg border transition-all cursor-pointer ${
                    selectedAccountId === acc.id
                      ? 'border-[var(--vtx-accentPrimary)] bg-[var(--vtx-bgElevated)] shadow-sm'
                      : 'border-[var(--vtx-borderDefault)] hover:border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgSurface)]'
                  }`}
                >
                  <div className="flex items-center justify-between">
                    <span className="font-semibold text-sm text-[var(--vtx-textPrimary)]">
                      {acc.bankName}
                    </span>
                    <VortexStatusBadge
                      status={acc.isActive ? 'ACTIVO' : 'CANCELADO'}
                      labelOverride={acc.accountType}
                    />
                  </div>
                  <div className="flex items-center justify-between mt-2">
                    <span className="text-xs font-mono text-[var(--vtx-textSecondary)]">
                      Cta: {acc.accountNumber}
                    </span>
                    <span className="font-bold text-sm text-[var(--vtx-accentPrimary)]">
                      {formatCurrency(acc.currentBalance, acc.currency)}
                    </span>
                  </div>
                  <div className="flex items-center justify-between mt-2 pt-2 border-t border-[var(--vtx-borderDefault)]/40 text-xs text-[var(--vtx-textMuted)]">
                    <span>CLABE: {acc.clabeNumber}</span>
                    {acc.requiresDualAuthorization && (
                      <span className="text-[var(--vtx-semanticWarnText)] font-medium text-[11px]">Doble Firma</span>
                    )}
                  </div>
                </div>
              ))
            )}
          </div>
        </VortexBlockShell>

        <div className="lg:col-span-2">
          <VortexBlockShell
            title={`Movimientos Bancarios ${
              selectedAccount ? `- ${selectedAccount.bankName} (${selectedAccount.accountNumber})` : ''
            }`}
            headerExtra={
              selectedAccountId ? (
                <VortexButton
                  variant="primary"
                  size="sm"
                  icon={PlusCircle}
                  onClick={onNewMovement}
                >
                  
                  {t('Registrar Movimiento')}
                </VortexButton>
              ) : null
            }
          >
            {loadingMovements ? (
              <div className="flex justify-center p-8">
                <VortexSpinner size="md" />
              </div>
            ) : movements.length === 0 ? (
              <VortexEmptyState
                title="Sin movimientos registrados"
                description="No se registran cargos ni abonos para la cuenta bancaria seleccionada."
              />
            ) : (
              <VortexDataTable<BankMovementTransactionDto>
                data={movements}
                columns={movementsColumns}
                emptyMessage="No se registran cargos ni abonos para la cuenta bancaria seleccionada."
              />
            )}
          </VortexBlockShell>
        </div>
      </div>
    </div>
  );
};
