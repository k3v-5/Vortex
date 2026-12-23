import React from 'react';
import { Plus } from 'lucide-react';
import {
  PayrollDeductionDto,
  WorkforceGroupDeductionDto
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexBlockShell,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface DeductionsTabProps {
  deductionsList: PayrollDeductionDto[];
  groupRulesList: WorkforceGroupDeductionDto[];
  deductionsColumns: VortexDataTableColumn<PayrollDeductionDto>[];
  groupRulesColumns: VortexDataTableColumn<WorkforceGroupDeductionDto>[];
  onOpenModal: () => void;
}

export const DeductionsTab: React.FC<DeductionsTabProps> = ({
  deductionsList,
  groupRulesList,
  deductionsColumns,
  groupRulesColumns,
  onOpenModal
}) => (
  <div className="space-y-4">
    <div className="flex justify-between items-center">
      <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
        Catálogo de Deducciones de Nómina y Reglas Grupales
      </h3>
      <VortexButton variant="primary" onClick={onOpenModal}>
        <Plus className="w-4 h-4 mr-2" /> Nueva Deducción
      </VortexButton>
    </div>

    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <VortexBlockShell title="Catálogo Maestro de Deducciones">
        <VortexDataTable columns={deductionsColumns} data={deductionsList} rowKey="id" />
      </VortexBlockShell>

      <VortexBlockShell title="Reglas Colectivas por Grupo Laboral">
        <VortexDataTable columns={groupRulesColumns} data={groupRulesList} rowKey="id" />
      </VortexBlockShell>
    </div>

    <DynamicBrowserGrid browserKey="deducciones-nomina-grid" />
  </div>
);
