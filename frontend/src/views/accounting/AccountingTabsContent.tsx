import React from 'react';
import {
  Download,
  Plus,
  RefreshCw,
  FileSpreadsheet,
  Calendar,
  Unlock,
  Lock,
} from 'lucide-react';
import {
  VortexButton,
  VortexSelect,
  VortexDataTable,
  VortexKpiCard, useVortexI18n,
} from '../../components/vortex';
import {
  AccountingVoucherDto,
  TrialBalanceDto,
  ChartOfAccountDto,
  AccountingFiscalPeriodDto,
} from '../../types/modular-engine';
import {
  getVoucherColumns,
  trialBalanceColumns,
  accountColumns,
} from './accountingColumns';
import { AccountingActiveTab } from './types';

interface AccountingTabsContentProps {
  activeTab: AccountingActiveTab;
  loading: boolean;
  selectedYear: number;
  setSelectedYear: (y: number) => void;
  selectedMonth: number;
  setSelectedMonth: (m: number) => void;
  vouchers: AccountingVoucherDto[];
  onAuditVoucher: (id: number) => void;
  onDownloadVouchersXml: () => void;
  onOpenNewVoucherModal: () => void;

  balanceYear: number;
  setBalanceYear: (y: number) => void;
  balanceMonth: number;
  setBalanceMonth: (m: number) => void;
  balanceType: string;
  setBalanceType: (t: string) => void;
  trialBalance: TrialBalanceDto | null;
  onGenerateTrialBalance: () => void;
  onDownloadTrialBalanceXml: () => void;

  accounts: ChartOfAccountDto[];
  onDownloadAccountsCatalogXml: () => void;
  onOpenNewAccountModal: () => void;

  periods: AccountingFiscalPeriodDto[];
  onOpenReopenModal: () => void;
  onOpenCloseModal: () => void;
}

export const AccountingTabsContent: React.FC<AccountingTabsContentProps> = ({
  activeTab,
  loading,
  selectedYear,
  setSelectedYear,
  selectedMonth,
  setSelectedMonth,
  vouchers,
  onAuditVoucher,
  onDownloadVouchersXml,
  onOpenNewVoucherModal,
  balanceYear,
  setBalanceYear,
  balanceMonth,
  setBalanceMonth,
  balanceType,
  setBalanceType,
  trialBalance,
  onGenerateTrialBalance,
  onDownloadTrialBalanceXml,
  accounts,
  onDownloadAccountsCatalogXml,
  onOpenNewAccountModal,
  periods,
  onOpenReopenModal,
  onOpenCloseModal,
}) => {
  const { t } = useVortexI18n();
  const voucherColumns = getVoucherColumns(onAuditVoucher);

  const monthNames = [
    '', 'Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
    'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre', 'Ajuste Anual'
  ];

  return (
    <>
      {activeTab === 'vouchers' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
            <div className="flex items-center gap-3">
              <span className="text-sm font-semibold text-[var(--vtx-textSecondary)]">Periodo Contable:</span>
              <div className="w-44">
                <VortexSelect
                  size="sm"
                  value={selectedYear}
                  onChange={(val) => setSelectedYear(Number(val))}
                  options={[
                    { value: 2026, label: 'Ejercicio 2026' },
                    { value: 2025, label: 'Ejercicio 2025' },
                  ]}
                />
              </div>

              <div className="w-48">
                <VortexSelect
                  size="sm"
                  value={selectedMonth}
                  onChange={(val) => setSelectedMonth(Number(val))}
                  options={[
                    { value: 8, label: 'Agosto (Mes 08)' },
                    { value: 9, label: 'Septiembre (Mes 09)' },
                    { value: 10, label: 'Octubre (Mes 10)' },
                  ]}
                />
              </div>
            </div>

            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                icon={Download}
                onClick={onDownloadVouchersXml}
              >
                Descargar XML Pólizas (Anexo 24)
              </VortexButton>

              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenNewVoucherModal}
              >
                Nueva Póliza Contable
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={voucherColumns}
            data={vouchers}
            emptyMessage="No se encontraron pólizas registradas para el periodo seleccionado."
          />
        </div>
      )}

      {activeTab === 'trialBalance' && (
        <div className="space-y-6">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
            <div className="flex items-center gap-3">
              <span className="text-sm font-semibold text-[var(--vtx-textSecondary)]">Periodo a Evaluar:</span>
              <div className="w-32">
                <VortexSelect
                  size="sm"
                  value={balanceYear}
                  onChange={(val) => setBalanceYear(Number(val))}
                  options={[
                    { value: 2026, label: '2026' },
                    { value: 2025, label: '2025' },
                  ]}
                />
              </div>

              <div className="w-48">
                <VortexSelect
                  size="sm"
                  value={balanceMonth}
                  onChange={(val) => setBalanceMonth(Number(val))}
                  options={[
                    { value: 9, label: 'Septiembre (Mes 09)' },
                    { value: 10, label: 'Octubre (Mes 10)' },
                  ]}
                />
              </div>

              <div className="w-44">
                <VortexSelect
                  size="sm"
                  value={balanceType}
                  onChange={(val) => setBalanceType(val)}
                  options={[
                    { value: 'NORMAL', label: 'Normal' },
                    { value: 'COMPLEMENTARIA', label: 'Complementaria' },
                  ]}
                />
              </div>
            </div>

            <div className="flex items-center gap-2">
              {trialBalance && (
                <VortexButton
                  variant="secondary"
                  size="sm"
                  icon={Download}
                  onClick={onDownloadTrialBalanceXml}
                >
                  Descargar XML Balanza 1.3 SAT
                </VortexButton>
              )}

              <VortexButton
                variant="primary"
                size="sm"
                disabled={loading}
                loading={loading}
                icon={RefreshCw}
                onClick={onGenerateTrialBalance}
              >
                Generar y Cuadrar Balanza
              </VortexButton>
            </div>
          </div>

          {trialBalance ? (
            <div className="space-y-6">
              <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
                <VortexKpiCard
                  code="INI-01"
                  title="Saldos Iniciales (Debe / Haber)"
                  value={`$${trialBalance.totalInitialDebit.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
                  delta="Sumas Iguales Iniciales"
                  deltaStatus="ok"
                />

                <VortexKpiCard
                  code="MOV-01"
                  title={t('Movimientos Periodo (Debe)')}
                  value={`$${trialBalance.totalPeriodDebit.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
                  delta="Total Cargos del Periodo"
                  deltaStatus="ok"
                />

                <VortexKpiCard
                  code="MOV-02"
                  title={t('Movimientos Periodo (Haber)')}
                  value={`$${trialBalance.totalPeriodCredit.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
                  delta="Total Abonos del Periodo"
                  deltaStatus="ok"
                />

                <VortexKpiCard
                  code="SAT-24"
                  title={t('Estatus Validación Anexo 24')}
                  value={trialBalance.status}
                  delta={trialBalance.validationRemarks || 'Validada SAT'}
                  deltaStatus="ok"
                />
              </div>

              <VortexDataTable
                columns={trialBalanceColumns}
                data={trialBalance.items}
                emptyMessage="No se encontraron movimientos registrados en la balanza."
              />
            </div>
          ) : (
            <div className="text-center py-12 bg-[var(--vtx-bgSurface)] rounded-2xl border border-[var(--vtx-borderDefault)]">
              <FileSpreadsheet className="w-12 h-12 text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] mx-auto mb-3" />
              <p className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] font-medium">Haga clic en 'Generar y Cuadrar Balanza' para procesar el periodo contable.</p>
            </div>
          )}
        </div>
      )}

      {activeTab === 'accounts' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
            <span className="text-sm text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] font-medium">
              
              {t('Mostrando')} {accounts.length} cuentas con Código Agrupador del SAT (Anexo 24).
            </span>

            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                icon={Download}
                onClick={onDownloadAccountsCatalogXml}
              >
                Descargar XML Catálogo 1.3 SAT
              </VortexButton>

              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenNewAccountModal}
              >
                Nueva Cuenta Contable
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={accountColumns}
            data={accounts}
            emptyMessage="No se encontraron cuentas contables registradas."
          />
        </div>
      )}

      {activeTab === 'periods' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
            <div className="flex items-center gap-2">
              <Calendar className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              <span className="text-sm font-semibold text-[var(--vtx-textPrimary)]">Ejercicio Fiscal: {selectedYear}</span>
            </div>

            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                icon={Unlock}
                onClick={onOpenReopenModal}
              >
                Reabrir Periodo
              </VortexButton>

              <VortexButton
                variant="primary"
                size="sm"
                icon={Lock}
                onClick={onOpenCloseModal}
              >
                
                {t('Cierre Mensual Fiscal')}
              </VortexButton>
            </div>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
            {periods.map((p) => {
              const isClosedDefinitive = p.periodStatus === 'CERRADO_DEFINITIVO';
              const isClosedPrevio = p.periodStatus === 'CERRADO_PREVIO';
              const isOpen = p.periodStatus === 'ABIERTO';

              return (
                <div
                  key={p.id}
                  className={`p-5 rounded-2xl border transition-all ${
                    isClosedDefinitive
                      ? 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)]'
                      : isClosedPrevio
                      ? 'bg-[var(--vtx-semanticWarnBg)] border-[var(--vtx-semanticWarnBorder)]'
                      : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)] shadow-sm'
                  }`}
                >
                  <div className="flex items-center justify-between mb-3">
                    <span className="font-bold text-[var(--vtx-textPrimary)]">
                      {monthNames[p.fiscalMonth]} ({p.fiscalYear})
                    </span>
                    <span
                      className={`px-2.5 py-0.5 rounded-full text-xs font-bold ${
                        isClosedDefinitive
                          ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                          : isClosedPrevio
                          ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                          : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                      }`}
                    >
                      {p.periodStatus}
                    </span>
                  </div>

                  <div className="text-xs text-[var(--vtx-textMuted)] space-y-1">
                    {p.closedAtUtc && (
                      <p>Cierre: {new Date(p.closedAtUtc).toLocaleDateString()} por {p.closedBy}</p>
                    )}
                    {p.reopenedAtUtc && (
                      <p className="text-[var(--vtx-semanticWarnText)]">Reabierto: {new Date(p.reopenedAtUtc).toLocaleDateString()} por {p.reopenedBy}</p>
                    )}
                    {isOpen && <p className="text-[var(--vtx-semanticOkText)] font-medium">Permite registro y edición de pólizas contables.</p>}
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
