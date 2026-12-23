import React from 'react';
import {
  DollarSign,
  Award,
  Receipt,
  FileCheck,
  Plus,
  Search,
  ShieldCheck,
  FileSpreadsheet,
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  DriverPayrollSettlementDto,
  DriverSettlementBankBatchDto,
  DriverSettlementSummaryKpiDto,
} from '../../types/modular-engine';
import {
  BonusWithSettlement,
  ExpenseWithSettlement,
  AuditWithSettlement,
  getSettlementColumns,
  getBonusColumns,
  getExpenseColumns,
  getAuditColumns,
  getBankBatchColumns,
  getCfdiColumns,
} from './driverSettlementPayrollColumns';
import { DriverSettlementPayrollTab } from './useDriverSettlementPayrollState';
import { DriverSettlementPayrollSidePanel } from './DriverSettlementPayrollSidePanel';

interface DriverSettlementPayrollTabsProps {
  activeTab: DriverSettlementPayrollTab;
  setActiveTab: (tab: DriverSettlementPayrollTab) => void;
  summary: DriverSettlementSummaryKpiDto | null;
  settlements: DriverPayrollSettlementDto[];
  filteredSettlements: DriverPayrollSettlementDto[];
  activeSettlement: DriverPayrollSettlementDto | null;
  allBonuses: BonusWithSettlement[];
  allExpenses: ExpenseWithSettlement[];
  allAudits: AuditWithSettlement[];
  bankBatches: DriverSettlementBankBatchDto[];
  searchTerm: string;
  setSearchTerm: (v: string) => void;
  statusFilter: string;
  setStatusFilter: (v: string) => void;
  onOpenBankBatch: () => void;
  onOpenAddBonus: () => void;
  onOpenAddExpense: () => void;
  onOpenAuditDoc: () => void;
  onOpenAuthorize: () => void;
  onOpenRevoke: () => void;
  onOpenCancel: () => void;
  onStampCfdi: (id: number) => void;
}

export const DriverSettlementPayrollTabs: React.FC<DriverSettlementPayrollTabsProps> = ({
  activeTab,
  setActiveTab,
  summary,
  settlements,
  filteredSettlements,
  activeSettlement,
  allBonuses,
  allExpenses,
  allAudits,
  bankBatches,
  searchTerm,
  setSearchTerm,
  statusFilter,
  setStatusFilter,
  onOpenBankBatch,
  onOpenAddBonus,
  onOpenAddExpense,
  onOpenAuditDoc,
  onOpenAuthorize,
  onOpenRevoke,
  onOpenCancel,
  onStampCfdi,
}) => {
  const { t } = useVortexI18n();
  const tabsConfig = [
    {
      id: 'settlements',
      label: 'Mesa de Liquidaciones',
      icon: Receipt,
      badge: settlements.length
    },
    {
      id: 'bonuses',
      label: 'Bonos & Rendimientos',
      icon: Award,
      badge: allBonuses.length
    },
    {
      id: 'expenses',
      label: 'Comprobación de Gastos',
      icon: DollarSign,
      badge: allExpenses.length
    },
    {
      id: 'pod_audit',
      label: 'Auditoría Documental & POD',
      icon: FileCheck,
      badge: allAudits.length
    },
    {
      id: 'bank_spei',
      label: 'Layouts Bancarios SPEI',
      icon: FileSpreadsheet,
      badge: bankBatches.length
    },
    {
      id: 'fiscal_cfdi',
      label: 'Auditoría Fiscal & CFDI SAT',
      icon: ShieldCheck,
      badge: summary?.stampedCfdiCount || 0
    }
  ];

  return (
    <div className="space-y-0">
      <VortexTabs
        tabs={tabsConfig}
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as DriverSettlementPayrollTab)}
      />

      <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm min-h-[450px]">
        {activeTab === 'settlements' && (
          <div className="space-y-4">
            <div className="flex flex-col sm:flex-row gap-3 justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
              <div className="w-full sm:w-80">
                <VortexInput
                  placeholder={t('Buscar por folio, operador, tractor...')}
                  value={searchTerm}
                  onChange={setSearchTerm}
                  leadingIcon={Search}
                />
              </div>

              <div className="flex items-center gap-3 w-full sm:w-auto">
                <div className="w-48">
                  <VortexSelect
                    value={statusFilter}
                    onChange={setStatusFilter}
                    options={[
                      { value: 'ALL', label: 'Todos los Estados' },
                      { value: 'Draft', label: 'Borrador' },
                      { value: 'Calculated', label: 'Calculada' },
                      { value: 'InReview', label: 'En Revisión' },
                      { value: 'Authorized', label: 'Autorizada' },
                      { value: 'DisbursedSpei', label: 'Dispersada SPEI' },
                      { value: 'StampedCfdi', label: 'Timbrada CFDI' },
                      { value: 'Cancelled', label: 'Cancelada' }
                    ]}
                  />
                </div>

                <VortexButton
                  variant="primary"
                  size="sm"
                  icon={FileSpreadsheet}
                  onClick={onOpenBankBatch}
                >
                  Generar Lote SPEI
                </VortexButton>
              </div>
            </div>

            <div className="grid grid-cols-1 lg:grid-cols-3 gap-5">
              <div className="lg:col-span-2 space-y-2">
                <div className="flex justify-between items-center text-xs text-[var(--vtx-textMuted)] font-medium px-1">
                  <span>Liquidaciones Registradas ({filteredSettlements.length})</span>
                  <span>Selecciona una fila para ver auditoría</span>
                </div>

                <VortexDataTable
                  columns={getSettlementColumns()}
                  data={filteredSettlements}
                  emptyText="No se encontraron liquidaciones con los filtros seleccionados."
                />
              </div>

              <DriverSettlementPayrollSidePanel
                activeSettlement={activeSettlement}
                onOpenAddBonus={onOpenAddBonus}
                onOpenAddExpense={onOpenAddExpense}
                onOpenAuditDoc={onOpenAuditDoc}
                onOpenAuthorize={onOpenAuthorize}
                onOpenRevoke={onOpenRevoke}
                onOpenCancel={onOpenCancel}
              />
            </div>
          </div>
        )}

        {activeTab === 'bonuses' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Bonos por Rendimiento y Desempeño Operativo</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">Incentivos calculados contra metas de telemetría y entregas a tiempo</p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenAddBonus}
              >
                Registrar Bono
              </VortexButton>
            </div>

            <VortexDataTable
              columns={getBonusColumns()}
              data={allBonuses}
              emptyText="No hay bonos registrados en el conjunto actual."
            />
          </div>
        )}

        {activeTab === 'expenses' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Comprobación de Gastos Operativos en Ruta</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">Casetas, básculas, maniobras, pensiones y reparaciones menores comprobadas</p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenAddExpense}
              >
                Comprobar Gasto
              </VortexButton>
            </div>

            <VortexDataTable
              columns={getExpenseColumns()}
              data={allExpenses}
              emptyText="No hay gastos comprobados registrados."
            />
          </div>
        )}

        {activeTab === 'pod_audit' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Auditoría Documental de Viajes y POD (Proof of Delivery)</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">Control de remisiones originales, sellos de cliente y hashes criptográficos</p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={FileCheck}
                onClick={onOpenAuditDoc}
              >
                Auditar Documento
              </VortexButton>
            </div>

            <VortexDataTable
              columns={getAuditColumns()}
              data={allAudits}
              emptyText="No hay auditorías documentales registradas."
            />
          </div>
        )}

        {activeTab === 'bank_spei' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Lotes de Dispersión Bancaria Masiva SPEI</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">Layouts compatibles con BBVA Net Cash, Banorte Enlace y CitiDirect</p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={FileSpreadsheet}
                onClick={onOpenBankBatch}
              >
                Generar Lote Bancario
              </VortexButton>
            </div>

            <VortexDataTable
              columns={getBankBatchColumns()}
              data={bankBatches}
              emptyText="No hay lotes bancarios generados aún."
            />
          </div>
        )}

        {activeTab === 'fiscal_cfdi' && (
          <div className="space-y-4">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Comprobación Fiscal Digital (CFDI de Nómina SAT)</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Emisión de recibos de nómina timbrados por PAC, sellos digitales y UUID</p>
            </div>

            <VortexDataTable
              columns={getCfdiColumns(onStampCfdi)}
              data={settlements}
              emptyText="No hay liquidaciones disponibles para fiscalización."
            />
          </div>
        )}
      </div>
    </div>
  );
};
