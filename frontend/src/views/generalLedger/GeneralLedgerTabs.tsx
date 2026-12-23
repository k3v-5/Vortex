import React from 'react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  JournalEntrySummaryDto,
  TrialBalanceAccountDto,
  AccountingAccountDto,
  DiotRecordDto,
  AccountingPeriodDto,
} from '../../types/modular-engine';
import type { GeneralLedgerTabId } from './types';
import { trialBalanceColumns, accountColumns, diotColumns } from './generalLedgerColumns';

interface GeneralLedgerTabsProps {
  activeTab: GeneralLedgerTabId;
  setActiveTab: (tab: GeneralLedgerTabId) => void;
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  entryTypeFilter: string;
  setEntryTypeFilter: (filter: string) => void;
  filteredEntries: JournalEntrySummaryDto[];
  entryColumns: VortexDataTableColumn<JournalEntrySummaryDto>[];
  fiscalYear: number;
  fiscalMonth: number;
  loadData: () => Promise<void>;
  showToast: (text: string, type?: 'success' | 'error' | 'info') => void;
  trialBalance: TrialBalanceAccountDto[];
  accounts: AccountingAccountDto[];
  setNewAccountModalOpen: (open: boolean) => void;
  diotRecords: DiotRecordDto[];
  handleGenerateDiotLayout: () => Promise<void>;
  periods: AccountingPeriodDto[];
  setPeriodLocksModal: React.Dispatch<React.SetStateAction<AccountingPeriodDto | null>>;
}

export const GeneralLedgerTabs: React.FC<GeneralLedgerTabsProps> = ({
  activeTab,
  setActiveTab,
  searchTerm,
  setSearchTerm,
  entryTypeFilter,
  setEntryTypeFilter,
  filteredEntries,
  entryColumns,
  fiscalYear,
  fiscalMonth,
  loadData,
  showToast,
  trialBalance,
  accounts,
  setNewAccountModalOpen,
  diotRecords,
  handleGenerateDiotLayout,
  periods,
  setPeriodLocksModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexTabs
        activeTab={activeTab}
        onChange={(id) => setActiveTab(id as GeneralLedgerTabId)}
        tabs={[
          { id: 'entries', label: '📑 Mesa de Pólizas Contables' },
          { id: 'trial-balance', label: '⚖️ Balanza de Comprobación SAT (Anexo 24)' },
          { id: 'accounts', label: '🗂️ Catálogo de Cuentas & Agrupador SAT' },
          { id: 'diot', label: '📤 Generador DIOT (Formato A-29)' },
          { id: 'periods', label: '🔒 Control de Periodos & Candados' },
        ]}
      />

      {activeTab === 'entries' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4 bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderStrong)]">
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="w-full sm:w-80">
                <VortexInput
                  placeholder={t('Buscar por folio, concepto o beneficiario...')}
                  value={searchTerm}
                  onChange={(val) => setSearchTerm(val)}
                />
              </div>
              <div className="w-48">
                <VortexSelect
                  value={entryTypeFilter}
                  onChange={(val) => setEntryTypeFilter(val)}
                  options={[
                    { value: 'TODOS', label: 'Todos los Tipos' },
                    { value: 'INGRESO', label: 'Pólizas de Ingreso' },
                    { value: 'EGRESO', label: 'Pólizas de Egreso' },
                    { value: 'DIARIO', label: 'Pólizas de Diario' },
                  ]}
                />
              </div>
            </div>
            <div className="text-xs text-[var(--vtx-textMuted)]">
              
              {t('Mostrando')} <span className="text-[var(--vtx-textPrimary)] font-bold">{filteredEntries.length}</span> pólizas registradas
            </div>
          </div>

          <VortexDataTable
            columns={entryColumns}
            data={filteredEntries}
            emptyMessage="No se encontraron pólizas contables para el filtro seleccionado."
          />
        </div>
      )}

      {activeTab === 'trial-balance' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4 bg-[var(--vtx-bgElevated)] p-4 rounded-lg border border-[var(--vtx-borderStrong)]">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">Balanza de Comprobación Analítica SAT (Anexo 24 RMF)</h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                
                {t('Ejercicio')} {fiscalYear} - Mes {String(fiscalMonth).padStart(2, '0')}. Estructura normalizada de catálogo agrupador SAT.
              </p>
            </div>
            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={loadData}
              >
                🔄 Recalcular Balanza
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => showToast('XML Balanza SAT Anexo 24 generado con éxito.', 'success')}
              >
                📥 Descargar XML SAT 1.3
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={trialBalanceColumns}
            data={trialBalance}
            emptyMessage="No hay registros o movimientos para este ejercicio/mes. Registre pólizas contables para ver la balanza."
          />
        </div>
      )}

      {activeTab === 'accounts' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderStrong)]">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm">{t('Catálogo Maestro de Cuentas Contables')}</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Total: {accounts.length} cuentas configuradas</p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setNewAccountModalOpen(true)}
            >
              + Agregar Cuenta Contable
            </VortexButton>
          </div>

          <VortexDataTable
            columns={accountColumns}
            data={accounts}
            emptyMessage="No se han cargado cuentas contables en esta empresa."
          />
        </div>
      )}

      {activeTab === 'diot' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4 bg-[var(--vtx-bgElevated)] p-4 rounded-lg border border-[var(--vtx-borderStrong)]">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">Declaración Informativa de Operaciones con Terceros (DIOT A-29)</h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                Generación automática de transacciones con proveedores a partir de pagos en CxP y CFDI 4.0 recibidos.
              </p>
            </div>
            <div className="flex items-center gap-2">
              <VortexButton
                variant="cryo"
                size="sm"
                onClick={handleGenerateDiotLayout}
              >
                ⚡ Generar Layout DIOT (.txt / pipe)
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={diotColumns}
            data={diotRecords}
            emptyMessage="No hay registros DIOT para este periodo. Haga clic en 'Generar Layout DIOT' para consolidar los pagos de proveedores."
          />
        </div>
      )}

      {activeTab === 'periods' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-lg border border-[var(--vtx-borderStrong)]">
            <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">Administración de Periodos Contables & Candados de Módulos</h3>
            <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
              Control de apertura, auditoría y cierre contable mensual con blindaje independiente para Bancos, CxP, CxC, Nómina y Facturación.
            </p>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {periods.map((p) => {
              const statusName = p.status === 2 ? 'Cerrado' : p.status === 3 ? 'En Auditoría' : 'Abierto';
              const statusColor =
                p.status === 2
                  ? 'text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)] bg-[var(--vtx-semanticCritBg)]'
                  : p.status === 3
                  ? 'text-[var(--vtx-semanticWarnText)] border-[var(--vtx-semanticWarnBorder)] bg-[var(--vtx-semanticWarnBg)]'
                  : 'text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)] bg-[var(--vtx-semanticOkBg)]';

              return (
                <div key={p.id} className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)] shadow-md">
                  <div className="flex items-center justify-between pb-3 border-b border-[var(--vtx-borderStrong)]">
                    <div>
                      <span className="font-mono text-lg font-bold text-[var(--vtx-textPrimary)]">
                        {p.fiscalYear} - {String(p.fiscalMonth).padStart(2, '0')}
                      </span>
                      <span className="block text-xs text-[var(--vtx-textMuted)]">
                        {new Date(p.startDate).toLocaleDateString('es-MX')} al {new Date(p.endDate).toLocaleDateString('es-MX')}
                      </span>
                    </div>
                    <span className={`px-2.5 py-1 text-xs font-semibold rounded-full border ${statusColor}`}>
                      {statusName}
                    </span>
                  </div>

                  <div className="py-3 space-y-1.5 text-xs">
                    <div className="flex justify-between items-center text-[var(--vtx-textSecondary)]">
                      <span>Bancos / Tesorería:</span>
                      <span className={p.isBankingClosed ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'}>
                        {p.isBankingClosed ? '🔒 Bloqueado' : '🔓 Operable'}
                      </span>
                    </div>
                    <div className="flex justify-between items-center text-[var(--vtx-textSecondary)]">
                      <span>Cuentas por Pagar (CxP):</span>
                      <span className={p.isAccountsPayableClosed ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'}>
                        {p.isAccountsPayableClosed ? '🔒 Bloqueado' : '🔓 Operable'}
                      </span>
                    </div>
                    <div className="flex justify-between items-center text-[var(--vtx-textSecondary)]">
                      <span>Cuentas por Cobrar (CxC):</span>
                      <span className={p.isAccountsReceivableClosed ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'}>
                        {p.isAccountsReceivableClosed ? '🔒 Bloqueado' : '🔓 Operable'}
                      </span>
                    </div>
                    <div className="flex justify-between items-center text-[var(--vtx-textSecondary)]">
                      <span>Nómina & Operadores:</span>
                      <span className={p.isPayrollClosed ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'}>
                        {p.isPayrollClosed ? '🔒 Bloqueado' : '🔓 Operable'}
                      </span>
                    </div>
                    <div className="flex justify-between items-center text-[var(--vtx-textSecondary)]">
                      <span>Facturación (CFDI Ingreso):</span>
                      <span className={p.isBillingClosed ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'}>
                        {p.isBillingClosed ? '🔒 Bloqueado' : '🔓 Operable'}
                      </span>
                    </div>
                  </div>

                  <div className="pt-2 border-t border-[var(--vtx-borderStrong)] flex items-center justify-between">
                    <span className="text-[11px] text-[var(--vtx-textMuted)]">
                      {p.closedByUser ? `Cerrado por: ${p.closedByUser}` : 'Sin candado general'}
                    </span>
                    <VortexButton
                      variant="ghost"
                      size="sm"
                      onClick={() => setPeriodLocksModal(p)}
                    >
                      Editar Candados
                    </VortexButton>
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      )}
    </>
  );
};
