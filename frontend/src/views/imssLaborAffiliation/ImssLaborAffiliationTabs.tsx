import {
  VortexTabs,
  VortexDataTable,
  VortexSpinner,
  type VortexDataTableColumn,
} from '../../components/vortex';
import {
  Users,
  Activity,
  Award,
  Scale,
  FileCheck,
} from 'lucide-react';
import {
  ImssAffiliationMovementDto,
  EmployeeMedicalDisabilityDto,
  OperatorSalaryCategoryDto,
  PayrollDeductionConceptDto,
  GroupDeductionRuleDto,
  AlimonyPensionOrderDto,
} from '../../types/modular-engine';
import { ImssLaborAffiliationTab } from './imssLaborAffiliationTypes';

interface ImssLaborAffiliationTabsProps {
  activeTab: ImssLaborAffiliationTab;
  setActiveTab: (tab: ImssLaborAffiliationTab) => void;
  movementsCount: number;
  disabilitiesCount: number;
  salaryCategoriesCount: number;
  deductionsCount: number;
  alimonyCount: number;
  isLoading: boolean;
  filteredMovements: ImssAffiliationMovementDto[];
  movementColumns: VortexDataTableColumn<ImssAffiliationMovementDto>[];
  filteredDisabilities: EmployeeMedicalDisabilityDto[];
  disabilityColumns: VortexDataTableColumn<EmployeeMedicalDisabilityDto>[];
  filteredCategories: OperatorSalaryCategoryDto[];
  salaryCategoryColumns: VortexDataTableColumn<OperatorSalaryCategoryDto>[];
  deductions: PayrollDeductionConceptDto[];
  deductionColumns: VortexDataTableColumn<PayrollDeductionConceptDto>[];
  groupRules: GroupDeductionRuleDto[];
  groupRuleColumns: VortexDataTableColumn<GroupDeductionRuleDto>[];
  filteredAlimony: AlimonyPensionOrderDto[];
  alimonyColumns: VortexDataTableColumn<AlimonyPensionOrderDto>[];
}

export function ImssLaborAffiliationTabs({
  activeTab,
  setActiveTab,
  movementsCount,
  disabilitiesCount,
  salaryCategoriesCount,
  deductionsCount,
  alimonyCount,
  isLoading,
  filteredMovements,
  movementColumns,
  filteredDisabilities,
  disabilityColumns,
  filteredCategories,
  salaryCategoryColumns,
  deductions,
  deductionColumns,
  groupRules,
  groupRuleColumns,
  filteredAlimony,
  alimonyColumns,
}: ImssLaborAffiliationTabsProps) {
  return (
    <>
      <VortexTabs
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as ImssLaborAffiliationTab)}
        tabs={[
          { id: 'movements', label: `Movimientos IMSS / IDSE (${movementsCount})`, icon: Users },
          { id: 'disabilities', label: `Incapacidades Médicas (${disabilitiesCount})`, icon: Activity },
          { id: 'salaryCategories', label: `Tabuladores de Operadores (${salaryCategoriesCount})`, icon: Award },
          { id: 'deductions', label: `Conceptos y Reglas de Descuento (${deductionsCount})`, icon: FileCheck },
          { id: 'alimony', label: `Pensiones Alimenticias (${alimonyCount})`, icon: Scale },
        ]}
      />

      {isLoading ? (
        <div className="py-20 flex justify-center items-center">
          <VortexSpinner size="lg" />
        </div>
      ) : (
        <>
          {activeTab === 'movements' && (
            <VortexDataTable
              columns={movementColumns}
              data={filteredMovements}
              emptyMessage="No se encontraron movimientos registrados ante el IMSS/IDSE"
            />
          )}

          {activeTab === 'disabilities' && (
            <VortexDataTable
              columns={disabilityColumns}
              data={filteredDisabilities}
              emptyMessage="No hay certificados de incapacidad médica registrados actualmente"
            />
          )}

          {activeTab === 'salaryCategories' && (
            <VortexDataTable
              columns={salaryCategoryColumns}
              data={filteredCategories}
              emptyMessage="No se han registrado categorías salariales de operadores"
            />
          )}

          {activeTab === 'deductions' && (
            <div className="space-y-6">
              <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg overflow-hidden">
                <div className="p-4 border-b border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] font-semibold text-[var(--vtx-textPrimary)]">
                  Conceptos Maestros de Deducción de Nómina
                </div>
                <VortexDataTable
                  columns={deductionColumns}
                  data={deductions}
                  emptyMessage="No se encontraron conceptos de deducción"
                />
              </div>

              <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg overflow-hidden">
                <div className="p-4 border-b border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] font-semibold text-[var(--vtx-textPrimary)]">
                  Reglas de Descuento por Grupo Laboral
                </div>
                <VortexDataTable
                  columns={groupRuleColumns}
                  data={groupRules}
                  emptyMessage="No se encontraron reglas de descuento por grupo"
                />
              </div>
            </div>
          )}

          {activeTab === 'alimony' && (
            <VortexDataTable
              columns={alimonyColumns}
              data={filteredAlimony}
              emptyMessage="No se encuentran mandatos judiciales activos de retención salarial"
            />
          )}
        </>
      )}
    </>
  );
}
