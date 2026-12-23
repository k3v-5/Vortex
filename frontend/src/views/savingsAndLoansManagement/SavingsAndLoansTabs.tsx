import React from 'react';
import {
  useVortexTheme,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexTabs,
  VortexDataTable,
  type VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import { Plus } from 'lucide-react';
import type {
  SavingsAndLoansTab,
  SavingsPeriodDto,
  SavingsWorkerAccountDto,
  SavingsAndLoansContributionDto,
  SavingsAndLoansLoanDto,
  OperatorEconomicSupportDto,
  SupplierCommercialAgreementDto,
} from './savingsAndLoansTypes';

interface SavingsAndLoansTabsProps {
  activeTab: SavingsAndLoansTab;
  setActiveTab: (tab: SavingsAndLoansTab) => void;
  // Accounts tab
  periods: SavingsPeriodDto[];
  selectedPeriodId: number | undefined;
  setSelectedPeriodId: (id: number) => void;
  accountSearch: string;
  setAccountSearch: (search: string) => void;
  filteredAccounts: SavingsWorkerAccountDto[];
  accountColumns: VortexDataTableColumn<SavingsWorkerAccountDto>[];
  onOpenPeriodModal: () => void;
  onOpenEnrollModal: () => void;
  // Contributions tab
  contributions: SavingsAndLoansContributionDto[];
  contributionColumns: VortexDataTableColumn<SavingsAndLoansContributionDto>[];
  onOpenContributionModal: () => void;
  // Loans tab
  loanSearch: string;
  setLoanSearch: (search: string) => void;
  filteredLoans: SavingsAndLoansLoanDto[];
  loanColumns: VortexDataTableColumn<SavingsAndLoansLoanDto>[];
  onOpenLoanApplyModal: () => void;
  // Supports tab
  supportSearch: string;
  setSupportSearch: (search: string) => void;
  filteredSupports: OperatorEconomicSupportDto[];
  supportColumns: VortexDataTableColumn<OperatorEconomicSupportDto>[];
  onOpenSupportModal: () => void;
  // Agreements tab
  agreementSearch: string;
  setAgreementSearch: (search: string) => void;
  filteredAgreements: SupplierCommercialAgreementDto[];
  agreementColumns: VortexDataTableColumn<SupplierCommercialAgreementDto>[];
  onOpenAgreementModal: () => void;
  // Tab badge counts
  workerAccountsCount: number;
  contributionsCount: number;
  loansCount: number;
  supportsCount: number;
  agreementsCount: number;
}

export const SavingsAndLoansTabs: React.FC<SavingsAndLoansTabsProps> = ({
  activeTab,
  setActiveTab,
  periods,
  selectedPeriodId,
  setSelectedPeriodId,
  accountSearch,
  setAccountSearch,
  filteredAccounts,
  accountColumns,
  onOpenPeriodModal,
  onOpenEnrollModal,
  contributions,
  contributionColumns,
  onOpenContributionModal,
  loanSearch,
  setLoanSearch,
  filteredLoans,
  loanColumns,
  onOpenLoanApplyModal,
  supportSearch,
  setSupportSearch,
  filteredSupports,
  supportColumns,
  onOpenSupportModal,
  agreementSearch,
  setAgreementSearch,
  filteredAgreements,
  agreementColumns,
  onOpenAgreementModal,
  workerAccountsCount,
  contributionsCount,
  loansCount,
  supportsCount,
  agreementsCount,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  const tabs = [
    { id: 'accounts', label: `Cuentas y Trabajadores (${workerAccountsCount})` },
    { id: 'contributions', label: `Aportaciones de Nómina (${contributionsCount})` },
    { id: 'loans', label: `Préstamos y Amortizaciones (${loansCount})` },
    { id: 'supports', label: `Apoyos Sindicales (${supportsCount})` },
    { id: 'agreements', label: `Convenios Proveedores (${agreementsCount})` },
  ];

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabs}
        activeTab={activeTab}
        onChange={(id: string) => setActiveTab(id as SavingsAndLoansTab)}
      />

      {activeTab === 'accounts' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <div className="flex items-center gap-3">
              <div className="w-72">
                <VortexInput
                  placeholder={t('Buscar trabajador o expediente...')}
                  value={accountSearch}
                  onChange={val => setAccountSearch(String(val))}
                />
              </div>

              {periods.length > 0 && (
                <div className="flex items-center gap-2">
                  <span className="text-xs font-semibold uppercase tracking-wider" style={{ color: tokens.textMuted }}>
                    Periodo:
                  </span>
                  <VortexSelect
                    value={selectedPeriodId ? String(selectedPeriodId) : ''}
                    options={periods.map(p => ({
                      value: String(p.id),
                      label: `${p.periodCode} (${p.status}) - ${p.annualInterestRate}% Rendimiento`
                    }))}
                    onChange={val => setSelectedPeriodId(Number(val))}
                  />
                </div>
              )}
            </div>

            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                onClick={onOpenPeriodModal}
              >
                <Plus className="w-4 h-4 mr-1.5" />
                Nuevo Periodo Anual
              </VortexButton>

              <VortexButton
                variant="primary"
                onClick={onOpenEnrollModal}
              >
                <Plus className="w-4 h-4 mr-1.5" />
                Inscribir Trabajador
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            data={filteredAccounts}
            columns={accountColumns}
            emptyMessage="No hay cuentas registradas en este periodo"
          />
        </div>
      )}

      {activeTab === 'contributions' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <p className="text-sm" style={{ color: tokens.textSecondary }}>
              Historial de aportaciones ordinarias y extraordinarias recibidas vía dispersión de nómina.
            </p>

            <VortexButton
              variant="primary"
              onClick={onOpenContributionModal}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Registrar Aportación Manual
            </VortexButton>
          </div>

          <VortexDataTable
            data={contributions}
            columns={contributionColumns}
            emptyMessage="No hay aportaciones registradas"
          />
        </div>
      )}

      {activeTab === 'loans' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <div className="w-72">
              <VortexInput
                placeholder={t('Buscar por folio o solicitante...')}
                value={loanSearch}
                onChange={val => setLoanSearch(String(val))}
              />
            </div>

            <VortexButton
              variant="primary"
              onClick={onOpenLoanApplyModal}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nueva Solicitud de Préstamo
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredLoans}
            columns={loanColumns}
            emptyMessage="No hay préstamos registrados"
          />
        </div>
      )}

      {activeTab === 'supports' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <div className="w-72">
              <VortexInput
                placeholder={t('Buscar por código o beneficiario...')}
                value={supportSearch}
                onChange={val => setSupportSearch(String(val))}
              />
            </div>

            <VortexButton
              variant="primary"
              onClick={onOpenSupportModal}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Otorgar Apoyo Económico / Sindical
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredSupports}
            columns={supportColumns}
            emptyMessage="No hay fondos de apoyo registrados"
          />
        </div>
      )}

      {activeTab === 'agreements' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <div className="w-72">
              <VortexInput
                placeholder={t('Buscar proveedor o código...')}
                value={agreementSearch}
                onChange={val => setAgreementSearch(String(val))}
              />
            </div>

            <VortexButton
              variant="primary"
              onClick={onOpenAgreementModal}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nuevo Convenio con Proveedor
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredAgreements}
            columns={agreementColumns}
            emptyMessage="No hay convenios comerciales registrados"
          />
        </div>
      )}
    </div>
  );
};
