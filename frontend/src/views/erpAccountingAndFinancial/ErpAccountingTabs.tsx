import React from 'react';
import {
  Plus,
  Calendar,
  FileSpreadsheet,
  ArrowRightLeft,
  CreditCard,
  Clock,
  Layers,
} from 'lucide-react';
import {
  VortexTabs,
  VortexBlockShell,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  SapAccountConceptDto,
  AccountingPeriodDto,
  InProcessAccountingVoucherDto,
  CorporateBudgetPlanningDto,
  InterAccountFundTransferDto,
  FinancialBillingCutoffDto,
  LogisticsAgingBalanceItemDto,
  CorporateExpenseCardDto,
} from '../../types/modular-engine';
import {
  sapConceptsColumns,
  getPeriodsColumns,
  getVouchersColumns,
  budgetsColumns,
  transfersColumns,
  cutoffsColumns,
  agingBalancesColumns,
  getExpenseCardsColumns,
} from './erpAccountingColumns';
import { ErpAccountingModalsState } from './erpAccountingTypes';

interface ErpAccountingTabsProps {
  activeTab: string;
  setActiveTab: (tab: string) => void;
  sapConcepts: SapAccountConceptDto[];
  periods: AccountingPeriodDto[];
  vouchers: InProcessAccountingVoucherDto[];
  budgets: CorporateBudgetPlanningDto[];
  transfers: InterAccountFundTransferDto[];
  cutoffs: FinancialBillingCutoffDto[];
  agingBalances: LogisticsAgingBalanceItemDto[];
  expenseCards: CorporateExpenseCardDto[];
  modals: ErpAccountingModalsState;
}

const tabs = [
  { id: 'conceptos_sap', label: 'Conceptos SAP / ERP' },
  { id: 'periodos', label: 'Períodos Contables' },
  { id: 'polizas', label: 'Pólizas en Proceso' },
  { id: 'presupuesto', label: 'Presupuestos' },
  { id: 'transferencias', label: 'Transferencias' },
  { id: 'cortes_tarjetas', label: 'Cortes y Tarjetas' },
];

export const ErpAccountingTabs: React.FC<ErpAccountingTabsProps> = ({
  activeTab,
  setActiveTab,
  sapConcepts,
  periods,
  vouchers,
  budgets,
  transfers,
  cutoffs,
  agingBalances,
  expenseCards,
  modals,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexTabs
        tabs={tabs}
        activeTab={activeTab}
        onChange={(id) => setActiveTab(id)}
      />

      {activeTab === 'conceptos_sap' && (
        <VortexBlockShell
          businessRulesKey="treasury"
          blockId="BLK-SAP-CONCEPTS"
          title={t('Catálogo de Conceptos y Cuentas Mayores SAP Business One / S4HANA')}
          subtitle={t('Homologación de conceptos operativos de transporte contra cuentas contables mayores y centros de costos')}
        >
          <div className="p-4 space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
                {sapConcepts.length} Conceptos Registrados
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => modals.setIsSapModalOpen(true)}
                icon={Plus}
              >
                Nuevo Concepto SAP
              </VortexButton>
            </div>

            <VortexDataTable
              columns={sapConceptsColumns}
              data={sapConcepts}
              emptyMessage="No hay conceptos SAP registrados para esta empresa."
            />
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'periodos' && (
        <VortexBlockShell
          blockId="BLK-PERIODS"
          title={t('Gestión de Períodos Contables y Candados de Cierre Fiscal')}
          subtitle={t('Apertura y cierre de ejercicios contables con validación de pólizas cuadradas y bloqueo de ajustes')}
        >
          <div className="p-4 space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
                {periods.length} Períodos en Catálogo
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => modals.setIsPeriodModalOpen(true)}
                icon={Calendar}
              >
                Nuevo Período
              </VortexButton>
            </div>

            <VortexDataTable
              columns={getPeriodsColumns((p) => {
                modals.setSelectedPeriod(p);
                modals.setIsClosePeriodModalOpen(true);
              })}
              data={periods}
              emptyMessage="No hay períodos contables registrados."
            />
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'polizas' && (
        <VortexBlockShell
          blockId="BLK-VOUCHERS"
          title="Pólizas Contables en Proceso de Afectación"
          subtitle="Validación de partidas de cargo/abono, comprobación de balance y afectación a cuentas de mayor"
        >
          <div className="p-4 space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
                {vouchers.length} Pólizas Registradas
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => modals.setIsVoucherModalOpen(true)}
                icon={FileSpreadsheet}
              >
                Nueva Póliza
              </VortexButton>
            </div>

            <VortexDataTable
              columns={getVouchersColumns((v) => {
                modals.setSelectedVoucher(v);
                modals.setIsPostVoucherModalOpen(true);
              })}
              data={vouchers}
              emptyMessage="No hay pólizas contables registradas."
            />
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'presupuesto' && (
        <VortexBlockShell
          blockId="BLK-BUDGETS"
          title="Planificación y Control Presupuestal Corporativo"
          subtitle={t('Asignación, ejercicio y seguimiento de variaciones presupuestales por centro de costo')}
        >
          <div className="p-4 space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
                {budgets.length} Asignaciones Presupuestales
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => modals.setIsBudgetModalOpen(true)}
                icon={Layers}
              >
                Nuevo Presupuesto
              </VortexButton>
            </div>

            <VortexDataTable
              columns={budgetsColumns}
              data={budgets}
              emptyMessage="No hay registros presupuestales para este ejercicio."
            />
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'transferencias' && (
        <VortexBlockShell
          blockId="BLK-TRANSFERS"
          title="Transferencias Interbancarias Cuenta a Cuenta y Tesorería"
          subtitle="Traspasos de fondeo operativo, dispersión de gastos y conciliación interbancaria dual"
        >
          <div className="p-4 space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
                {transfers.length} Transferencias Ejecutadas
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => modals.setIsTransferModalOpen(true)}
                icon={ArrowRightLeft}
              >
                Nueva Transferencia
              </VortexButton>
            </div>

            <VortexDataTable
              columns={transfersColumns}
              data={transfers}
              emptyMessage="No hay transferencias interbancarias registradas."
            />
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'cortes_tarjetas' && (
        <div className="space-y-6">
          <VortexBlockShell
            blockId="BLK-CUTOFFS"
            title={t('Cortes Financieros de Facturación y Liquidación de Fletes')}
            subtitle={t('Conciliación de viajes concluidos, montos facturados, cobrados y saldos pendientes')}
          >
            <div className="p-4 space-y-4">
              <div className="flex justify-between items-center">
                <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
                  {cutoffs.length} Cortes de Facturación
                </span>
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => modals.setIsCutoffModalOpen(true)}
                  icon={Clock}
                >
                  Nuevo Corte Financiero
                </VortexButton>
              </div>

              <VortexDataTable
                columns={cutoffsColumns}
                data={cutoffs}
                emptyMessage="No hay cortes financieros registrados."
              />
            </div>
          </VortexBlockShell>

          <VortexBlockShell
            blockId="BLK-AGING"
            title={t('Antigüedad de Saldos de Facturas de Logística')}
            subtitle={t('Estratificación de saldos vencidos por cliente para control de retención de crédito')}
          >
            <div className="p-4 space-y-4">
              <div className="flex justify-between items-center">
                <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
                  {agingBalances.length} Partidas en Cartera
                </span>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={() => modals.setIsAgingModalOpen(true)}
                  icon={Plus}
                >
                  Registrar Saldo Cliente
                </VortexButton>
              </div>

              <VortexDataTable
                columns={agingBalancesColumns}
                data={agingBalances}
                emptyMessage="No hay partidas en cartera de clientes."
              />
            </div>
          </VortexBlockShell>

          <VortexBlockShell
            blockId="BLK-CARDS"
            title="Tarjetas Corporativas Operativas (Lowe's, Visa, Mantenimiento)"
            subtitle={t('Asignación y límites de gasto para compras de carretera, reparaciones y operadores')}
          >
            <div className="p-4 space-y-4">
              <div className="flex justify-between items-center">
                <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
                  {expenseCards.length} Tarjetas en Circulación
                </span>
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => modals.setIsCardModalOpen(true)}
                  icon={CreditCard}
                >
                  Nueva Tarjeta Corporativa
                </VortexButton>
              </div>

              <VortexDataTable
                columns={getExpenseCardsColumns((card) => {
                  modals.setSelectedCard(card);
                  modals.setIsAssignCardModalOpen(true);
                })}
                data={expenseCards}
                emptyMessage="No hay tarjetas corporativas en circulación."
              />
            </div>
          </VortexBlockShell>
        </div>
      )}
    </>
  );
};
