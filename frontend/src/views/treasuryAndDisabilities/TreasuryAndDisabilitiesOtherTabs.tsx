import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  ManualBankReconciliationBatchDto,
  CashFlowCategoryBudgetDto,
  TreasuryLayOutBatchDto,
  WorkerMedicalDisabilityDto,
} from '../../types/modular-engine';
import { PlusCircle } from 'lucide-react';
import {
  getReconciliationColumns,
  getCashFlowColumns,
  getLayoutsColumns,
  getDisabilitiesColumns,
} from './treasuryAndDisabilitiesColumns';
import { TreasuryTab } from './useTreasuryAndDisabilitiesState';

interface Props {
  activeTab: TreasuryTab;
  reconciliationBatches: ManualBankReconciliationBatchDto[];
  cashFlowBudgets: CashFlowCategoryBudgetDto[];
  layouts: TreasuryLayOutBatchDto[];
  disabilities: WorkerMedicalDisabilityDto[];
  onOpenCreateBatch: () => void;
  onOpenApproveBatch: (batchId: number) => void;
  onOpenCashFlow: () => void;
  onOpenGenerateLayout: () => void;
  onOpenDisperseLayout: (layoutId: number) => void;
  onOpenRegisterDisability: () => void;
  onOpenRegisterSua: (disabilityId: number) => void;
}

export const TreasuryAndDisabilitiesOtherTabs: React.FC<Props> = ({
  activeTab,
  reconciliationBatches,
  cashFlowBudgets,
  layouts,
  disabilities,
  onOpenCreateBatch,
  onOpenApproveBatch,
  onOpenCashFlow,
  onOpenGenerateLayout,
  onOpenDisperseLayout,
  onOpenRegisterDisability,
  onOpenRegisterSua,
}) => {
  const { t } = useVortexI18n();
  const reconciliationColumns = getReconciliationColumns(onOpenApproveBatch);
  const cashFlowColumns = getCashFlowColumns();
  const layoutsColumns = getLayoutsColumns(onOpenDisperseLayout);
  const disabilitiesColumns = getDisabilitiesColumns(onOpenRegisterSua);

  if (activeTab === 'reconciliation') {
    return (
      <VortexBlockShell
        title={t('Lotes de Conciliación Bancaria Manual')}
        headerExtra={
          <VortexButton
            variant="primary"
            size="sm"
            icon={PlusCircle}
            onClick={onOpenCreateBatch}
          >
            Nuevo Lote de Conciliación
          </VortexButton>
        }
      >
        {reconciliationBatches.length === 0 ? (
          <VortexEmptyState
            title={t('No hay lotes de conciliación registrados')}
            description="Genere un lote de conciliación bancaria mensual comparando extracto bancario contra libros contables."
          />
        ) : (
          <VortexDataTable<ManualBankReconciliationBatchDto>
            data={reconciliationBatches}
            columns={reconciliationColumns}
            emptyMessage="No hay lotes de conciliación registrados."
          />
        )}
      </VortexBlockShell>
    );
  }

  if (activeTab === 'cashFlow') {
    return (
      <VortexBlockShell
        title="Rubros y Presupuestos de Flujo de Efectivo"
        headerExtra={
          <VortexButton
            variant="primary"
            size="sm"
            icon={PlusCircle}
            onClick={onOpenCashFlow}
          >
            Nuevo Rubro Presupuestal
          </VortexButton>
        }
      >
        {cashFlowBudgets.length === 0 ? (
          <VortexEmptyState
            title="Sin rubros de flujo de efectivo"
            description="Registre los conceptos de operación, inversión y financiamiento proyectados vs devengados."
          />
        ) : (
          <VortexDataTable<CashFlowCategoryBudgetDto>
            data={cashFlowBudgets}
            columns={cashFlowColumns}
            emptyMessage="Sin rubros de flujo de efectivo registrados."
          />
        )}
      </VortexBlockShell>
    );
  }

  if (activeTab === 'layouts') {
    return (
      <VortexBlockShell
        title={t('Lotes de Dispersión Masiva y Layouts Bancarios')}
        headerExtra={
          <VortexButton
            variant="primary"
            size="sm"
            icon={PlusCircle}
            onClick={onOpenGenerateLayout}
          >
            
            {t('Generar Layout Bancario')}
          </VortexButton>
        }
      >
        {layouts.length === 0 ? (
          <VortexEmptyState
            title={t('No hay layouts generados')}
            description="Genere archivos de dispersión masiva compatibles con Banorte PayW, BBVA Cash y Santander Enlace."
          />
        ) : (
          <VortexDataTable<TreasuryLayOutBatchDto>
            data={layouts}
            columns={layoutsColumns}
            emptyMessage="No hay layouts generados."
          />
        )}
      </VortexBlockShell>
    );
  }

  if (activeTab === 'disabilities') {
    return (
      <VortexBlockShell
        title={t('Expediente de Incapacidades Médicas IMSS')}
        headerExtra={
          <VortexButton
            variant="primary"
            size="sm"
            icon={PlusCircle}
            onClick={onOpenRegisterDisability}
          >
            Registrar Incapacidad IMSS
          </VortexButton>
        }
      >
        {disabilities.length === 0 ? (
          <VortexEmptyState
            title={t('No hay incapacidades registradas')}
            description="Registre certificados médicos emitidos por el IMSS (Riesgo de Trabajo, Enfermedad General o Maternidad)."
          />
        ) : (
          <VortexDataTable<WorkerMedicalDisabilityDto>
            data={disabilities}
            columns={disabilitiesColumns}
            emptyMessage="No hay incapacidades registradas."
          />
        )}
      </VortexBlockShell>
    );
  }

  return null;
};
