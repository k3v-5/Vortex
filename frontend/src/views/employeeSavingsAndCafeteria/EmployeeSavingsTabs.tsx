import React from 'react';
import {
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import {
  Plus,
  Users,
  Calendar,
  TrendingUp,
  QrCode,
} from 'lucide-react';
import {
  SavingsContributionRecordDto,
  SavingsPeriodCycleDto,
  SavingsLoanApplicationDto,
  FinancialRunProjectionDto,
  CafeteriaMenuItemDto,
  CafeteriaMealTicketDto,
  OperatorAnnualSocialSecurityDeductionDto,
  SavingsActiveTab,
} from './employeeSavingsAndCafeteriaTypes';

interface EmployeeSavingsTabsProps {
  activeTab: SavingsActiveTab;
  filterSearch: string;
  setFilterSearch: (val: string) => void;
  selectedCycleId: number;
  setSelectedCycleId: (id: number) => void;
  cycles: SavingsPeriodCycleDto[];
  menuItems: CafeteriaMenuItemDto[];
  filteredContributions: SavingsContributionRecordDto[];
  contributionColumns: any[];
  filteredLoans: SavingsLoanApplicationDto[];
  loanColumns: any[];
  runs: FinancialRunProjectionDto[];
  runColumns: any[];
  mealTickets: CafeteriaMealTicketDto[];
  mealTicketColumns: any[];
  annualDeductions: OperatorAnnualSocialSecurityDeductionDto[];
  annualDeductionColumns: any[];
  onOpenContributionModal: () => void;
  onOpenCycleModal: () => void;
  onOpenEnrollAllModal: () => void;
  onOpenLoanModal: () => void;
  onOpenMenuModal: () => void;
  onOpenTicketModal: () => void;
  onOpenConfirmTicketModal: () => void;
  onOpenImssCalcModal: () => void;
  onCalculateFinancialRun: () => Promise<void>;
}

export const EmployeeSavingsTabs: React.FC<EmployeeSavingsTabsProps> = ({
  activeTab,
  filterSearch,
  setFilterSearch,
  selectedCycleId,
  setSelectedCycleId,
  cycles,
  menuItems,
  filteredContributions,
  contributionColumns,
  filteredLoans,
  loanColumns,
  runs,
  runColumns,
  mealTickets,
  mealTicketColumns,
  annualDeductions,
  annualDeductionColumns,
  onOpenContributionModal,
  onOpenCycleModal,
  onOpenEnrollAllModal,
  onOpenLoanModal,
  onOpenMenuModal,
  onOpenTicketModal,
  onOpenConfirmTicketModal,
  onOpenImssCalcModal,
  onCalculateFinancialRun,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'savings' && (
        <div className="space-y-6">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div className="flex items-center space-x-3 w-72">
              <VortexInput
                placeholder={t('Buscar aportación, empleado o folio...')}
                value={filterSearch}
                onChange={(val) => setFilterSearch(val)}
              />
            </div>

            <div className="flex items-center space-x-3">
              <VortexButton
                variant="secondary"
                icon={Users}
                onClick={onOpenEnrollAllModal}
              >
                Afiliación Masiva
              </VortexButton>
              <VortexButton
                variant="secondary"
                icon={Calendar}
                onClick={onOpenCycleModal}
              >
                Nuevo Periodo Anual
              </VortexButton>
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={onOpenContributionModal}
              >
                Registrar Aportación
              </VortexButton>
            </div>
          </div>

          <div>
            <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider mb-3">Periodos y Ciclos de Ahorro</h4>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {cycles.map((c) => (
                <div key={c.id} className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] flex justify-between items-center">
                  <div>
                    <div className="flex items-center space-x-2">
                      <span className="font-bold text-[var(--vtx-textPrimary)]">{c.cycleCode}</span>
                      <VortexStatusBadge status={c.status} />
                    </div>
                    <p className="text-xs text-[var(--vtx-textSecondary)] mt-1">{c.cycleName}</p>
                    <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                      Del {new Date(c.startDateUtc).toLocaleDateString()} al {new Date(c.endDateUtc).toLocaleDateString()} | Entrega: {new Date(c.settlementDateUtc).toLocaleDateString()}
                    </p>
                    <p className="text-xs font-semibold text-[var(--vtx-textSecondary)] mt-1">
                      {c.enrolledEmployeesCount} Empleados Afiliados | Tasa Préstamos: {c.annualLoanInterestRatePercentage}% Anual
                    </p>
                  </div>
                  <div className="text-right">
                    <p className="text-xs text-[var(--vtx-textMuted)] uppercase">Fondo Acumulado</p>
                    <p className="text-lg font-bold text-[var(--vtx-semanticOkText)]">${(c.totalAccumulatedFund || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</p>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <VortexDataTable
            data={filteredContributions}
            columns={contributionColumns}
            emptyMessage="No hay aportaciones registradas."
          />
        </div>
      )}

      {activeTab === 'loans' && (
        <div className="space-y-6">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div className="flex items-center space-x-3 w-72">
              <VortexInput
                placeholder={t('Filtrar préstamos por folio o empleado...')}
                value={filterSearch}
                onChange={(val) => setFilterSearch(val)}
              />
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={onOpenLoanModal}
            >
              Nueva Solicitud de Préstamo
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredLoans}
            columns={loanColumns}
            emptyMessage="No hay préstamos activos registrados."
          />
        </div>
      )}

      {activeTab === 'runs' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)]">Proyección Actuarial de Rendimientos e Intereses</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Estimación de patrimonio acumulado con cálculo de rendimiento neto para fin de ciclo.</p>
            </div>
            <div className="flex items-center space-x-3">
              <div className="w-64">
                <VortexSelect
                  value={selectedCycleId}
                  onChange={(val) => setSelectedCycleId(Number(val))}
                  options={cycles.map((c) => ({
                    value: c.id,
                    label: `${c.cycleName} (${c.cycleCode})`,
                  }))}
                />
              </div>
              <VortexButton
                variant="primary"
                icon={TrendingUp}
                onClick={onCalculateFinancialRun}
              >
                Calcular Corrida Actuarial
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            data={runs}
            columns={runColumns}
            emptyMessage="No hay corridas financieras calculadas para el periodo seleccionado."
          />
        </div>
      )}

      {activeTab === 'cafeteria' && (
        <div className="space-y-6">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)]">Catálogo de Alimentos y Boletos de Comedor</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Subsidio patronal y cobro a nómina garantizando exención SBC IMSS (Art. 27 LSS).</p>
            </div>
            <div className="flex items-center space-x-3">
              <VortexButton
                variant="secondary"
                icon={QrCode}
                onClick={onOpenConfirmTicketModal}
              >
                Validar Consumo QR
              </VortexButton>
              <VortexButton
                variant="secondary"
                icon={Plus}
                onClick={onOpenMenuModal}
              >
                Nuevo Platillo
              </VortexButton>
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={onOpenTicketModal}
              >
                Emitir Boleto
              </VortexButton>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            {menuItems.map((m) => (
              <div key={m.id} className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] flex flex-col justify-between">
                <div>
                  <div className="flex items-center justify-between">
                    <span className="font-bold text-[var(--vtx-textPrimary)]">{m.name}</span>
                    <span className="px-2 py-0.5 text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded">{m.category}</span>
                  </div>
                  <p className="text-xs text-[var(--vtx-textMuted)] mt-1">{m.description}</p>
                </div>
                <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-between items-center text-xs">
                  <div>
                    <p className="text-[var(--vtx-textMuted)]">Precio Base: <span className="font-bold text-[var(--vtx-textPrimary)]">${m.basePrice.toFixed(2)}</span></p>
                    <p className="text-[var(--vtx-semanticOkText)]">Subsidio Empresa: {m.employerSubsidyPercentage}%</p>
                  </div>
                  <div className="text-right">
                    <p className="text-[var(--vtx-textMuted)]">Cargo Operador</p>
                    <p className="text-base font-bold text-[var(--vtx-textPrimary)]">${m.employeePrice.toFixed(2)}</p>
                  </div>
                </div>
              </div>
            ))}
          </div>

          <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider mt-6">Historial de Boletos y Consumos</h4>
          <VortexDataTable
            data={mealTickets}
            columns={mealTicketColumns}
            emptyMessage="No hay boletos de comedor emitidos."
          />
        </div>
      )}

      {activeTab === 'imss' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)]">Conciliación Anual de Seguridad Social y Beneficios de Previsión Social</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Conciliación anual conforme a Art. 27 LSS y Art. 27 LISR para operadores.</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={onOpenImssCalcModal}
            >
              Calcular Conciliación Anual
            </VortexButton>
          </div>

          <VortexDataTable
            data={annualDeductions}
            columns={annualDeductionColumns}
            emptyMessage="No hay conciliaciones anuales registradas."
          />
        </div>
      )}
    </>
  );
};
