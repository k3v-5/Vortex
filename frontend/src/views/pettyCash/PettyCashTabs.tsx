import React from 'react';
import {
  Wallet,
  Receipt,
  FileCheck2,
  Scale,
  Plus,
  Search,
  ArrowUpRight,
} from 'lucide-react';
import {
  VortexButton,
  VortexTabs,
  VortexDataTable,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  formatCurrency,
  getTransactionColumns,
} from './pettyCashColumns';
import {
  getReplenishmentColumns,
  getAuditColumns,
} from './pettyCashSecondaryColumns';
import { usePettyCashState } from './usePettyCashState';
import { usePettyCashOperations } from './usePettyCashOperations';

type PettyCashState = ReturnType<typeof usePettyCashState>;
type PettyCashOperations = ReturnType<typeof usePettyCashOperations>;

interface PettyCashTabsProps {
  state: PettyCashState;
  operations: PettyCashOperations;
}

export const PettyCashTabs: React.FC<PettyCashTabsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const filteredFunds = state.funds.filter(f =>
    f.fundName.toLowerCase().includes(state.searchTerm.toLowerCase()) ||
    f.fundCode.toLowerCase().includes(state.searchTerm.toLowerCase()) ||
    f.custodianFullName.toLowerCase().includes(state.searchTerm.toLowerCase())
  );

  const filteredTransactions = state.transactions.filter(t => {
    const matchSearch =
      t.transactionFolio.toLowerCase().includes(state.searchTerm.toLowerCase()) ||
      t.conceptDescription.toLowerCase().includes(state.searchTerm.toLowerCase()) ||
      t.beneficiaryName.toLowerCase().includes(state.searchTerm.toLowerCase()) ||
      (t.cfdiUuid && t.cfdiUuid.toLowerCase().includes(state.searchTerm.toLowerCase()));
    const matchStatus = state.statusFilter ? t.status === state.statusFilter : true;
    return matchSearch && matchStatus;
  });

  const transactionColumns = getTransactionColumns(
    (tx) => state.setSelectedTxDetail(tx),
    (txId) => operations.handleOpenEvidences(txId),
    (tx) => operations.handleOpenVerifyProof(tx),
    (tx) => operations.handleOpenReview(tx),
    (txId, action) => operations.handleAuthorizeTransaction(txId, action)
  );

  const replenishmentColumns = getReplenishmentColumns(
    (repId) => operations.handleOpenLayout(repId),
    (repId) => {
      state.setDisburseForm(prev => ({ ...prev, replenishmentId: repId }));
      state.setShowDisburseModal(true);
    }
  );

  const auditColumns = getAuditColumns();

  return (
    <>
      <div className="mb-4">
        <VortexTabs
          activeTab={state.activeTab}
          onChange={(tab) => state.setActiveTab(tab as any)}
          tabs={[
            { id: 'funds', label: 'Fondos Fijos Asignados', icon: Wallet, badge: state.funds.length },
            { id: 'transactions', label: 'Comprobantes y Vales de Caja', icon: Receipt, badge: state.transactions.length },
            { id: 'replenishments', label: 'Remesas de Reposición Bancaria', icon: FileCheck2, badge: state.replenishments.length },
            { id: 'audits', label: 'Arqueos Físicos de Caja', icon: Scale, badge: state.audits.length },
            { id: 'categories', label: 'Conceptos de Gasto', badge: state.categories.length },
          ]}
        />
      </div>

      {state.activeTab === 'funds' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3">
            <div className="w-full sm:w-72">
              <VortexInput
                placeholder={t('Buscar fondo por código o custodio...')}
                value={state.searchTerm}
                onChange={(val) => state.setSearchTerm(val)}
                leadingIcon={Search}
              />
            </div>
            <VortexButton
              onClick={() => state.setShowFundModal(true)}
              variant="cryo"
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nuevo Fondo Fijo
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {filteredFunds.map((fund) => {
              const consumptionPercent = Math.min(
                100,
                Math.round(((fund.assignedLimitAmount - fund.currentBalance) / fund.assignedLimitAmount) * 100)
              );
              const isLowBalance = consumptionPercent >= 60;

              return (
                <div key={fund.id} className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-5 shadow-xs flex flex-col justify-between hover:border-[var(--vtx-borderDefault)] transition-all">
                  <div>
                    <div className="flex items-start justify-between mb-3">
                      <div>
                        <span className="text-xs font-semibold px-2 py-0.5 bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] rounded-md font-mono">
                          {fund.fundCode}
                        </span>
                        <h3 className="font-bold text-base text-[var(--vtx-textPrimary)] mt-1">{fund.fundName}</h3>
                        <p className="text-xs text-[var(--vtx-textMuted)]">{fund.operatingYardCode || 'Patio General'}</p>
                      </div>
                      <span className={`text-xs font-semibold px-2 py-0.5 rounded-full ${
                        fund.status === 'ACTIVA'
                          ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                          : fund.status === 'EN_ARQUEO'
                          ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                          : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                      }`}>
                        {fund.status}
                      </span>
                    </div>

                    <div className="space-y-2 mb-4 text-xs">
                      <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                        <span>{t('Custodio:')}</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">{fund.custodianFullName}</span>
                      </div>
                      <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                        <span>Cuenta Contable:</span>
                        <span className="font-mono text-[var(--vtx-textSecondary)]">{fund.generalLedgerAccount}</span>
                      </div>
                    </div>

                    <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl space-y-2 mb-4 border border-[var(--vtx-borderDefault)]">
                      <div className="flex justify-between items-baseline">
                        <span className="text-xs text-[var(--vtx-textMuted)]">Saldo en Efectivo:</span>
                        <span className={`text-base font-bold font-mono ${isLowBalance ? 'text-[var(--vtx-semanticWarnText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
                          {formatCurrency(fund.currentBalance)}
                        </span>
                      </div>
                      <div className="w-full bg-[var(--vtx-bgSubtle)] h-2 rounded-full overflow-hidden">
                        <div
                          className={`h-full rounded-full transition-all ${
                            isLowBalance ? 'bg-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-semanticOkText)]'
                          }`}
                          style={{ width: `${100 - consumptionPercent}%` }}
                        />
                      </div>
                      <div className="flex justify-between text-[11px] text-[var(--vtx-textMuted)]">
                        <span>Techo: {formatCurrency(fund.assignedLimitAmount)}</span>
                        <span>{consumptionPercent}% ejercido</span>
                      </div>
                    </div>
                  </div>

                  <div className="flex items-center gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
                    <VortexButton
                      variant="ghost"
                      size="sm"
                      className="flex-1"
                      onClick={() => operations.handleOpenStatement(fund.id)}
                    >
                      <ArrowUpRight className="w-3.5 h-3.5 mr-1" />
                      Estado de Cuenta
                    </VortexButton>
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      )}

      {state.activeTab === 'transactions' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3">
            <div className="flex flex-1 gap-2 w-full sm:w-auto">
              <div className="w-full sm:w-72">
                <VortexInput
                  placeholder={t('Buscar por folio, beneficiario, CFDI...')}
                  value={state.searchTerm}
                  onChange={(val) => state.setSearchTerm(val)}
                  leadingIcon={Search}
                />
              </div>
              <div className="w-48">
                <VortexSelect
                  value={state.statusFilter}
                  onChange={(val) => state.setStatusFilter(String(val))}
                  options={[
                    { value: '', label: 'Todos los Estados' },
                    { value: 'PENDIENTE_COMPROBAR', label: 'Pendiente Comprobar' },
                    { value: 'COMPROBADO', label: 'Comprobado SAT' },
                    { value: 'AUTORIZADO', label: 'Autorizado' },
                    { value: 'EN_REPOSICION', label: 'En Reposición' },
                    { value: 'RECHAZADO', label: 'Rechazado' }
                  ]}
                />
              </div>
            </div>
            <VortexButton
              onClick={() => state.setShowTransactionModal(true)}
              variant="cryo"
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nuevo Movimiento / Vale
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredTransactions}
            columns={transactionColumns}
            keyExtractor={(tx) => tx.id}
            emptyMessage="No se encontraron comprobantes o vales con los filtros seleccionados."
          />
        </div>
      )}

      {state.activeTab === 'replenishments' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div className="text-xs text-[var(--vtx-textSecondary)]">
              Remesas enviadas a Tesorería para dispersión bancaria
            </div>
            <VortexButton
              onClick={() => state.setShowReplenishModal(true)}
              variant="cryo"
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Solicitud de Reposición
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.replenishments}
            columns={replenishmentColumns}
            keyExtractor={(rep) => rep.id}
            emptyMessage="No existen solicitudes de reposición registradas."
          />
        </div>
      )}

      {state.activeTab === 'audits' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div className="text-xs text-[var(--vtx-textSecondary)]">
              Auditorías periódicas de corte y arqueo físico de caja chica
            </div>
            <VortexButton
              onClick={() => state.setShowAuditModal(true)}
              variant="cryo"
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nuevo Arqueo Físico
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.audits}
            columns={auditColumns}
            keyExtractor={(aud) => aud.id}
            emptyMessage="No existen arqueos físicos registrados en el periodo."
          />
        </div>
      )}

      {state.activeTab === 'categories' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div className="text-xs text-[var(--vtx-textSecondary)]">
              Catálogo de conceptos permitidos para gastos menores
            </div>
            <VortexButton
              onClick={() => state.setShowCategoryModal(true)}
              variant="cryo"
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nueva Categoría
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {state.categories.map((cat) => (
              <div key={cat.id} className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-4 shadow-xs">
                <div className="flex justify-between items-start mb-2">
                  <span className="font-mono text-xs bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] px-2 py-0.5 rounded font-semibold">
                    {cat.categoryCode}
                  </span>
                  <span className="text-xs font-bold text-[var(--vtx-textPrimary)]">
                    Max: {formatCurrency(cat.maximumAmountAllowed)}
                  </span>
                </div>
                <h4 className="font-bold text-sm text-[var(--vtx-textPrimary)] mb-1">{cat.categoryName}</h4>
                <div className="text-xs text-[var(--vtx-textMuted)] font-mono mb-3">
                  Cuenta: {cat.generalLedgerAccount}
                </div>
                <div className="flex gap-2">
                  {cat.requiresCfdiProof && (
                    <span className="text-[10px] font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
                      CFDI Obligatorio
                    </span>
                  )}
                  {cat.requiresManagerAuthorization && (
                    <span className="text-[10px] font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
                      Req. Autorización
                    </span>
                  )}
                </div>
              </div>
            ))}
          </div>
        </div>
      )}
    </>
  );
};
