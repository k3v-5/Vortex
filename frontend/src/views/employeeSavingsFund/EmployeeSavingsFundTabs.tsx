import React, { useMemo } from 'react';
import {
  Users,
  CreditCard,
  PiggyBank,
  Calendar,
  ShieldCheck,
  Search,
  Plus,
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexButton,
  VortexDataTable,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import {
  EmployeeSavingsFundTab,
  SavingsFundCycleDto,
  EmployeeSavingsAccountDto,
  SavingsLoanDto,
  SavingsContributionDto,
  EmployeeSavingsDashboardSummaryDto,
} from './employeeSavingsFundTypes';

interface SavingsFundTabsProps {
  activeTab: EmployeeSavingsFundTab;
  setActiveTab: (tab: EmployeeSavingsFundTab) => void;
  filterText: string;
  setFilterText: (text: string) => void;
  accounts: EmployeeSavingsAccountDto[];
  loans: SavingsLoanDto[];
  contributions: SavingsContributionDto[];
  cycles: SavingsFundCycleDto[];
  summary: EmployeeSavingsDashboardSummaryDto | null;
  accountColumns: any[];
  loanColumns: any[];
  contributionColumns: any[];
  setShowEnrollAccountModal: (show: boolean) => void;
  setShowRequestLoanModal: (show: boolean) => void;
  setShowAddContributionModal: (show: boolean) => void;
  setShowCreateCycleModal: (show: boolean) => void;
  handleOpenAuthorizeLoan: (loan: SavingsLoanDto) => void;
}

export const EmployeeSavingsFundTabs: React.FC<SavingsFundTabsProps> = ({
  activeTab,
  setActiveTab,
  filterText,
  setFilterText,
  accounts,
  loans,
  contributions,
  cycles,
  summary,
  accountColumns,
  loanColumns,
  contributionColumns,
  setShowEnrollAccountModal,
  setShowRequestLoanModal,
  setShowAddContributionModal,
  setShowCreateCycleModal,
  handleOpenAuthorizeLoan,
}) => {
  const { t } = useVortexI18n();
  const tabs = [
    { id: 'accounts', code: 'ACC', label: 'Cuentas & Ahorro Individual', icon: Users, badge: accounts.length },
    { id: 'loans', code: 'LOA', label: 'Préstamos & Amortizaciones', icon: CreditCard, badge: loans.length },
    { id: 'contributions', code: 'CON', label: 'Aportaciones (Nómina / SPEI)', icon: PiggyBank, badge: contributions.length },
    { id: 'cycles', code: 'CYC', label: 'Ciclos del Fondo', icon: Calendar, badge: cycles.length },
    { id: 'committee', code: 'COM', label: 'Comité & Firmas', icon: ShieldCheck, badge: summary?.pendingCommitteeAuthorizationsCount || undefined },
  ];

  const filteredAccounts = useMemo(() => {
    if (!filterText) return accounts;
    const q = filterText.toLowerCase();
    return accounts.filter(
      (a) =>
        a.employeeFullName.toLowerCase().includes(q) ||
        a.accountNumber.toLowerCase().includes(q) ||
        a.employeeRfc.toLowerCase().includes(q)
    );
  }, [accounts, filterText]);

  const filteredLoans = useMemo(() => {
    if (!filterText) return loans;
    const q = filterText.toLowerCase();
    return loans.filter(
      (l) =>
        l.loanFolio.toLowerCase().includes(q) ||
        l.employeeFullName.toLowerCase().includes(q)
    );
  }, [loans, filterText]);

  const filteredContributions = useMemo(() => {
    if (!filterText) return contributions;
    const q = filterText.toLowerCase();
    return contributions.filter(
      (c) =>
        c.contributionFolio.toLowerCase().includes(q) ||
        (c.payrollReceiptFolio && c.payrollReceiptFolio.toLowerCase().includes(q))
    );
  }, [contributions, filterText]);

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabs}
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as EmployeeSavingsFundTab)}
      />

      {activeTab === 'accounts' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
            <div className="w-full sm:w-80">
              <VortexInput
                placeholder={t('Buscar por empleado o cuenta...')}
                value={filterText}
                onChange={(val) => setFilterText(val)}
                icon={Search}
              />
            </div>
            <div className="flex items-center gap-2 w-full sm:w-auto">
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => setShowEnrollAccountModal(true)}
              >
                Inscribir Trabajador
              </VortexButton>
            </div>
          </div>
          <VortexDataTable
            data={filteredAccounts}
            columns={accountColumns}
            emptyMessage="No hay cuentas de ahorro registradas en la empresa seleccionada."
          />
        </div>
      )}

      {activeTab === 'loans' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
            <div className="w-full sm:w-80">
              <VortexInput
                placeholder={t('Buscar por folio o solicitante...')}
                value={filterText}
                onChange={(val) => setFilterText(val)}
                icon={Search}
              />
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowRequestLoanModal(true)}
            >
              Solicitar Préstamo
            </VortexButton>
          </div>
          <VortexDataTable
            data={filteredLoans}
            columns={loanColumns}
            emptyMessage="No hay solicitudes de préstamo registradas en esta empresa."
          />
        </div>
      )}

      {activeTab === 'contributions' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
            <div className="w-full sm:w-80">
              <VortexInput
                placeholder={t('Buscar por folio o nómina...')}
                value={filterText}
                onChange={(val) => setFilterText(val)}
                icon={Search}
              />
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowAddContributionModal(true)}
            >
              Registrar Aportación
            </VortexButton>
          </div>
          <VortexDataTable
            data={filteredContributions}
            columns={contributionColumns}
            emptyMessage="No hay aportaciones registradas."
          />
        </div>
      )}

      {activeTab === 'cycles' && (
        <div className="space-y-4">
          <div className="flex justify-end">
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateCycleModal(true)}
            >
              Aperturar Ciclo Anual
            </VortexButton>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {cycles.map((cyc) => (
              <div key={cyc.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5 space-y-3">
                <div className="flex items-center justify-between">
                  <span className="text-xs font-mono font-bold px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
                    {cyc.cycleCode}
                  </span>
                  <VortexStatusBadge status={cyc.status} />
                </div>
                <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">{cyc.cycleName}</h3>
                <div className="space-y-1.5 text-xs text-[var(--vtx-textSecondary)]">
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Inicio:</span>
                    <span>{new Date(cyc.startDateUtc).toLocaleDateString('es-MX')}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Fin Ciclo:</span>
                    <span>{new Date(cyc.endDateUtc).toLocaleDateString('es-MX')}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Fecha Liquidación:</span>
                    <span className="font-semibold text-[var(--vtx-semanticOkText)]">
                      {new Date(cyc.settlementDateUtc).toLocaleDateString('es-MX')}
                    </span>
                  </div>
                  <div className="flex justify-between border-t border-[var(--vtx-borderStrong)] pt-1.5">
                    <span className="text-[var(--vtx-textMuted)]">Límite Ahorro Mensual:</span>
                    <span className="font-semibold text-[var(--vtx-semanticWarnText)]">
                      ${cyc.maxMonthlySavingsAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Tasa Interés Préstamos:</span>
                    <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{cyc.annualLoanInterestRatePercentage}% anual</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'committee' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5 space-y-4">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <ShieldCheck className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                Mesa Directiva y Comité Dictaminador de Caja de Ahorro
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Validación de solvencia, cumplimiento de ratios de ahorro y asamblea dictaminadora con triple firma electrónica.
              </p>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl">
                <div className="text-xs uppercase text-[var(--vtx-textMuted)] font-semibold">Presidente del Comité</div>
                <div className="text-sm font-bold text-[var(--vtx-textPrimary)] mt-1">Por designar</div>
                <div className="text-xs text-[var(--vtx-semanticOkText)] mt-0.5">Representante de Dirección</div>
              </div>
              <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl">
                <div className="text-xs uppercase text-[var(--vtx-textMuted)] font-semibold">Tesorero de Caja</div>
                <div className="text-sm font-bold text-[var(--vtx-textPrimary)] mt-1">Por designar</div>
                <div className="text-xs text-[var(--vtx-semanticCryoText)] mt-0.5">Control de Fondos y Dispersión</div>
              </div>
              <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl">
                <div className="text-xs uppercase text-[var(--vtx-textMuted)] font-semibold">Comisario de Vigilancia</div>
                <div className="text-sm font-bold text-[var(--vtx-textPrimary)] mt-1">Por designar</div>
                <div className="text-xs text-[var(--vtx-semanticCryoText)] mt-0.5">Veedor de Trabajadores y Operadores</div>
              </div>
            </div>

            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] pt-2">
              Préstamos en espera de dictamen ({loans.filter((l) => l.status === 'SOLICITADO').length})
            </h3>

            <div className="divide-y divide-[var(--vtx-borderDefault)] border border-[var(--vtx-borderStrong)] rounded-xl overflow-hidden bg-[var(--vtx-bgSurface)]">
              {loans.filter((l) => l.status === 'SOLICITADO').map((l) => (
                <div key={l.id} className="p-4 flex flex-col md:flex-row md:items-center justify-between gap-3">
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">{l.loanFolio}</span>
                      <span className="font-semibold text-[var(--vtx-textPrimary)]">{l.employeeFullName}</span>
                    </div>
                    <div className="text-xs text-[var(--vtx-textMuted)] mt-1 flex gap-4">
                      <span>Monto: <strong className="text-[var(--vtx-semanticWarnText)]">${l.principalAmount.toLocaleString('es-MX')}</strong></span>
                      <span>Plazo: <strong>{l.termInstallmentsCount} quincenas</strong></span>
                      <span>Tasa: <strong>{l.interestRatePercentage}%</strong></span>
                    </div>
                  </div>

                  <div className="flex items-center gap-2">
                    <VortexButton
                      size="sm"
                      variant="primary"
                      onClick={() => handleOpenAuthorizeLoan(l)}
                    >
                      Asentar Dictamen
                    </VortexButton>
                  </div>
                </div>
              ))}
              {loans.filter((l) => l.status === 'SOLICITADO').length === 0 && (
                <div className="p-6 text-center text-[var(--vtx-textMuted)] text-xs">
                  No hay solicitudes pendientes de firma en el comité.
                </div>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
