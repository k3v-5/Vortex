import React from 'react';
import { Search, MapPin, User, Building, Plus } from 'lucide-react';
import {
  VortexInput,
  VortexStatusBadge,
  VortexButton,
  VortexEmptyState, useVortexI18n } from '../../components/vortex';
import { PettyCashFundDto, PettyCashTabType } from './types';

interface PettyCashFundsTabProps {
  funds: PettyCashFundDto[];
  filteredFunds: PettyCashFundDto[];
  fundsSearch: string;
  setFundsSearch: (val: string) => void;
  openFundCreate: () => void;
  openFundEdit: (fund: PettyCashFundDto) => void;
  openMovementCreate: (fundId?: number) => void;
  setSelectedFundId: (id: number | null) => void;
  setActiveTab: (tab: PettyCashTabType) => void;
}

export const PettyCashFundsTab: React.FC<PettyCashFundsTabProps> = ({
  funds,
  filteredFunds,
  fundsSearch,
  setFundsSearch,
  openFundCreate,
  openFundEdit,
  openMovementCreate,
  setSelectedFundId,
  setActiveTab
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row gap-3 items-center justify-between">
        <div className="w-full sm:w-96">
          <VortexInput
            value={fundsSearch}
            onChange={val => setFundsSearch(val)}
            placeholder={t('Buscar por código, nombre, terminal o custodio...')}
            icon={Search}
          />
        </div>

        <div className="flex items-center gap-2 w-full sm:w-auto justify-end">
          <span className="text-xs text-[var(--vtx-textSecondary)]">
            
            {t('Mostrando')} {filteredFunds.length} de {funds.length} fondos
          </span>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={openFundCreate}
          >
            <Plus className="w-3.5 h-3.5 mr-1" />
            Nuevo Fondo
          </VortexButton>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {filteredFunds.map(fund => {
          const balancePercent = fund.assignedAmount > 0
            ? Math.round((fund.currentBalance / fund.assignedAmount) * 100)
            : 0;
          const isLow = balancePercent <= 30;

          return (
            <div
              key={fund.id}
              className="rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] p-5 hover:border-[var(--vtx-accentPrimary)] transition-all flex flex-col justify-between shadow-sm"
            >
              <div>
                <div className="flex items-start justify-between gap-2 mb-2">
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="text-xs font-mono font-bold px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-accentPrimary)]">
                        {fund.fundCode}
                      </span>
                      <VortexStatusBadge
                        status={fund.status === 'ACTIVO' ? 'ACTIVA' : 'INACTIVA'}
                      />
                    </div>
                    <h3 className="font-semibold text-base text-[var(--vtx-textPrimary)] mt-1">
                      {fund.fundName}
                    </h3>
                  </div>
                  <div className="text-right">
                    <span className="text-xs text-[var(--vtx-textMuted)] block">Saldo Actual</span>
                    <span className={`text-lg font-bold font-mono ${isLow ? 'text-[var(--vtx-semanticWarnText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
                      ${fund.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>
                </div>

                <div className="space-y-1.5 text-xs text-[var(--vtx-textSecondary)] mt-3">
                  <div className="flex items-center gap-1.5">
                    <MapPin className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
                    <span>Terminal: <strong className="text-[var(--vtx-textPrimary)]">{fund.terminalOrHub}</strong></span>
                  </div>
                  <div className="flex items-center gap-1.5">
                    <User className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
                    <span>{t('Custodio:')} <strong className="text-[var(--vtx-textPrimary)]">{fund.custodianEmployeeName}</strong></span>
                  </div>
                  <div className="flex items-center gap-1.5">
                    <Building className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
                    <span>Cta. Bancaria: {fund.bankAccountCode || 'N/D'} • Contable: {fund.accountingAccountCode || 'N/D'}</span>
                  </div>
                </div>

                <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)]">
                  <div className="flex justify-between text-xs mb-1">
                    <span className="text-[var(--vtx-textMuted)]">Reserva del Fondo ({balancePercent}%)</span>
                    <span className="font-medium text-[var(--vtx-textPrimary)] font-mono">
                      Asignado: ${fund.assignedAmount.toLocaleString('es-MX')} {fund.currency}
                    </span>
                  </div>
                  <div className="w-full bg-[var(--vtx-bgSubtle)] h-2 rounded-full overflow-hidden">
                    <div
                      className={`h-full rounded-full transition-all ${
                        isLow ? 'bg-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-accentPrimary)]'
                      }`}
                      style={{ width: `${Math.min(100, Math.max(0, balancePercent))}%` }}
                    />
                  </div>
                </div>
              </div>

              <div className="flex items-center justify-between gap-2 mt-5 pt-3 border-t border-[var(--vtx-borderDefault)]">
                <div className="flex gap-1.5">
                  <VortexButton
                    variant="secondary"
                    size="sm"
                    onClick={() => openFundEdit(fund)}
                  >
                    
                    {t('Editar')}
                  </VortexButton>
                  <VortexButton
                    variant="ghost"
                    size="sm"
                    onClick={() => {
                      setSelectedFundId(fund.id);
                      setActiveTab('movements');
                    }}
                  >
                    Movimientos
                  </VortexButton>
                </div>

                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => openMovementCreate(fund.id)}
                >
                  <Plus className="w-3.5 h-3.5 mr-1" />
                  Gasto
                </VortexButton>
              </div>
            </div>
          );
        })}

        {filteredFunds.length === 0 && (
          <div className="col-span-full py-12">
            <VortexEmptyState
              title="Sin Fondos Fijos Registrados"
              description="Ningún fondo coincide con los criterios de búsqueda o aún no se han creado fondos operativos."
              actionLabel="Crear Primer Fondo"
              onAction={openFundCreate}
            />
          </div>
        )}
      </div>
    </div>
  );
};
