import React, { useMemo } from 'react';
import { Plus, FileSpreadsheet, DollarSign } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import {
  PayrollIncidentTypeDto,
  ClientOperationalIncidentTypeDto,
  IncidentAuthorizationEmailRuleDto,
  AguinaldoIncidentImpactConfigDto,
  IndividualScheduledBonusDeductionDto,
  IndividualBonusDeductionAdjustmentDto,
  PayrollConceptLayoutBatchDto,
  PayrollConceptLayoutItemDto,
  NonFiscalPayrollTreasuryDisbursementDto,
  NonFiscalPayrollAccountPayableDto,
  DepartmentPayrollSummaryDto,
  CostCenterPayrollSummaryDto,
} from '../../types/modular-engine';
import { PayrollIncidentsTabId } from './types';
import {
  getIncidentTypeColumns,
  getClientIncidentColumns,
  getEmailRuleColumns,
  getAguinaldoConfigColumns,
  getScheduledColumns,
  getAdjustmentColumns,
  getLayoutBatchColumns,
  getBatchItemColumns,
} from './payrollIncidentsColumns';
import {
  getDisbursementColumns,
  getAccountsPayableColumns,
  getDeptSummaryColumns,
  getCostCenterColumns,
} from './payrollTreasuryColumns';

export interface PayrollIncidentsTabsContentProps {
  activeTab: PayrollIncidentsTabId;
  incidentTypes: PayrollIncidentTypeDto[];
  clientIncidents: ClientOperationalIncidentTypeDto[];
  emailRules: IncidentAuthorizationEmailRuleDto[];
  aguinaldoConfigs: AguinaldoIncidentImpactConfigDto[];
  scheduledList: IndividualScheduledBonusDeductionDto[];
  selectedScheduled: IndividualScheduledBonusDeductionDto | null;
  adjustmentsList: IndividualBonusDeductionAdjustmentDto[];
  layoutBatches: PayrollConceptLayoutBatchDto[];
  selectedBatchItems: PayrollConceptLayoutItemDto[];
  activeBatchId: number | null;
  disbursements: NonFiscalPayrollTreasuryDisbursementDto[];
  accountsPayable: NonFiscalPayrollAccountPayableDto[];
  deptSummaries: DepartmentPayrollSummaryDto[];
  ccSummaries: CostCenterPayrollSummaryDto[];
  onOpenIncidentModal: () => void;
  onOpenClientIncModal: () => void;
  onOpenScheduledModal: () => void;
  onOpenAdjustmentModal: () => void;
  onOpenDisbursementModal: () => void;
  onOpenLayoutModal: () => void;
  onSelectScheduled: (item: IndividualScheduledBonusDeductionDto) => void;
  onViewBatchItems: (batchId: number) => void;
}

export const PayrollIncidentsTabsContent: React.FC<PayrollIncidentsTabsContentProps> = ({
  activeTab,
  incidentTypes,
  clientIncidents,
  emailRules,
  aguinaldoConfigs,
  scheduledList,
  selectedScheduled,
  adjustmentsList,
  layoutBatches,
  selectedBatchItems,
  activeBatchId,
  disbursements,
  accountsPayable,
  deptSummaries,
  ccSummaries,
  onOpenIncidentModal,
  onOpenClientIncModal,
  onOpenScheduledModal,
  onOpenAdjustmentModal,
  onOpenDisbursementModal,
  onOpenLayoutModal,
  onSelectScheduled,
  onViewBatchItems,
}) => {
  const incidentTypeCols = useMemo(() => getIncidentTypeColumns(), []);
  const clientIncidentCols = useMemo(() => getClientIncidentColumns(), []);
  const emailRuleCols = useMemo(() => getEmailRuleColumns(), []);
  const aguinaldoConfigCols = useMemo(() => getAguinaldoConfigColumns(), []);
  const scheduledCols = useMemo(
    () =>
      getScheduledColumns((item) => {
        onSelectScheduled(item);
        onOpenAdjustmentModal();
      }),
    [onSelectScheduled, onOpenAdjustmentModal]
  );
  const adjustmentCols = useMemo(() => getAdjustmentColumns(), []);
  const layoutBatchCols = useMemo(() => getLayoutBatchColumns(onViewBatchItems), [onViewBatchItems]);
  const batchItemCols = useMemo(() => getBatchItemColumns(), []);
  const disbursementCols = useMemo(() => getDisbursementColumns(), []);
  const accountsPayableCols = useMemo(() => getAccountsPayableColumns(), []);
  const deptSummaryCols = useMemo(() => getDeptSummaryColumns(), []);
  const costCenterCols = useMemo(() => getCostCenterColumns(), []);

  return (
    <>
      {activeTab === 'incidencias' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Catálogo Maestro de Tipos de Incidencia</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Mapeo de afectaciones legales en Sueldo, 7mo Día, Aguinaldo y Justificantes
                </p>
              </div>
              <VortexButton variant="primary" size="sm" icon={Plus} onClick={onOpenIncidentModal}>
                Nuevo Tipo Incidencia
              </VortexButton>
            </div>

            <VortexDataTable
              data={incidentTypes}
              columns={incidentTypeCols}
              emptyMessage="No hay tipos de incidencia registrados."
            />
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
              <div className="flex justify-between items-center">
                <div>
                  <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Incidencias Operativas por Cliente / Patio</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)]">Eventos de patio, rechazos y maniobras con cobro</p>
                </div>
                <VortexButton variant="secondary" size="xs" icon={Plus} onClick={onOpenClientIncModal}>
                  Registrar
                </VortexButton>
              </div>

              <VortexDataTable
                data={clientIncidents}
                columns={clientIncidentCols}
                emptyMessage="No hay incidencias operativas de cliente."
              />
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Matriz de Correos & Notificación de Incidencias</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Destinatarios y umbrales de autorización de ausencias</p>
              </div>

              <VortexDataTable
                data={emailRules}
                columns={emailRuleCols}
                emptyMessage="No hay reglas de notificación por correo."
              />
            </div>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Reglas de Impacto en Aguinaldo y PTU (Art. 87 y 117 LFT)</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Determinación de descuento de días trabajados y tolerancias anuales de faltas
              </p>
            </div>

            <VortexDataTable
              data={aguinaldoConfigs}
              columns={aguinaldoConfigCols}
              emptyMessage="No hay reglas de impacto en aguinaldo y PTU."
            />
          </div>
        </div>
      )}

      {activeTab === 'programados' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
            <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
              <div>
                <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Préstamos y Deducciones Programadas del Personal</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">Amortizaciones automáticas por nómina con control de saldo insoluto</p>
              </div>
              <VortexButton variant="primary" size="sm" icon={Plus} onClick={onOpenScheduledModal}>
                Nuevo Concepto Programado
              </VortexButton>
            </div>

            <VortexDataTable
              data={scheduledList}
              columns={scheduledCols}
              emptyMessage="No hay préstamos ni deducciones programadas."
              onRowClick={(item) => onSelectScheduled(item)}
            />
          </div>
        </div>
      )}

      {activeTab === 'ajustes' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Historial y Bitácora de Ajustes Manuales</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  {selectedScheduled
                    ? `Visualizando ajustes de: ${selectedScheduled.employeeFullName} (${selectedScheduled.conceptName})`
                    : 'Seleccione un concepto programado en el Tab anterior para visualizar su historial.'}
                </p>
              </div>
              {selectedScheduled && (
                <VortexButton variant="primary" size="sm" icon={Plus} onClick={onOpenAdjustmentModal}>
                  Nuevo Ajuste Manual
                </VortexButton>
              )}
            </div>

            <VortexDataTable
              data={adjustmentsList}
              columns={adjustmentCols}
              emptyMessage="No hay ajustes manuales registrados para el concepto seleccionado."
            />
          </div>
        </div>
      )}

      {activeTab === 'layouts' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
            <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
              <div>
                <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Consola de Carga Masiva de Layouts de Nómina</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Importación y validación de bonos, deducciones y percepciones por Excel/CSV
                </p>
              </div>
              <div className="flex gap-2">
                <VortexButton variant="primary" onClick={onOpenLayoutModal} icon={FileSpreadsheet}>
                  Cargar Layout
                </VortexButton>
              </div>
            </div>

            <VortexDataTable
              data={layoutBatches}
              columns={layoutBatchCols}
              keyExtractor={(b) => b.id}
              emptyMessage="No hay lotes de layout registrados."
            />

            {activeBatchId && (
              <div className="mt-6 border-t border-[var(--vtx-borderDefault)] pt-4 space-y-3">
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">
                  Partidas del Lote #{activeBatchId} ({selectedBatchItems.length} registros)
                </h3>
                <VortexDataTable
                  data={selectedBatchItems}
                  columns={batchItemCols}
                  keyExtractor={(item) => item.id}
                  emptyMessage="No hay partidas en este lote."
                />
              </div>
            )}
          </div>
        </div>
      )}

      {activeTab === 'tesoreria' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Tesorería No Fiscal y Pasivos por Pagar (CXP)</h2>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Programación de apoyos operativos, anticipos y pólizas de tesorería
                </p>
              </div>
              <VortexButton variant="primary" onClick={onOpenDisbursementModal} icon={DollarSign}>
                Nueva Dispersión
              </VortexButton>
            </div>

            <VortexDataTable
              data={disbursements}
              columns={disbursementCols}
              keyExtractor={(d) => d.id}
              emptyMessage="No hay dispersiones registradas."
            />

            <div className="mt-4 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2">Cuentas por Pagar Integradas (CXP No Fiscal)</h3>
              <VortexDataTable
                data={accountsPayable}
                columns={accountsPayableCols}
                keyExtractor={(ap) => ap.id}
                emptyMessage="No hay cuentas por pagar registradas."
              />
            </div>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Consolidado por Departamento</h3>
              <VortexDataTable
                data={deptSummaries}
                columns={deptSummaryCols}
                keyExtractor={(_, i) => i}
                emptyMessage="No hay consolidados por departamento."
              />
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Distribución por Centro de Costo</h3>
              <VortexDataTable
                data={ccSummaries}
                columns={costCenterCols}
                keyExtractor={(_, i) => i}
                emptyMessage="No hay distribución por centro de costo."
              />
            </div>
          </div>
        </div>
      )}
    </>
  );
};
