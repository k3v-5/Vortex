import React from 'react';
import { Plus } from 'lucide-react';
import { OvertimeWorkDto } from '../../types/modular-engine';
import {
  VortexButton,
  VortexBlockShell,
  VortexEmptyState,
  VortexSpinner,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface OvertimeTabProps {
  loading: boolean;
  overtimeList: OvertimeWorkDto[];
  columns: VortexDataTableColumn<OvertimeWorkDto>[];
  onOpenModal: () => void;
}

export const OvertimeTab: React.FC<OvertimeTabProps> = ({
  loading,
  overtimeList,
  columns,
  onOpenModal
}) => (
  <div className="space-y-4">
    <div className="flex justify-between items-center">
      <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
        Solicitudes y Autorización de Horas Extras
      </h3>
      <VortexButton variant="primary" onClick={onOpenModal}>
        <Plus className="w-4 h-4 mr-2" /> Registrar Horas Extras
      </VortexButton>
    </div>

    <VortexBlockShell businessRulesKey="payroll" title="Bandeja de Autorización de Horas Extras">
      {loading ? (
        <div className="p-8 flex justify-center"><VortexSpinner size="lg" /></div>
      ) : overtimeList.length === 0 ? (
        <VortexEmptyState title="Sin solicitudes" description="No hay registros de horas extras pendientes." />
      ) : (
        <VortexDataTable columns={columns} data={overtimeList} rowKey="id" />
      )}
    </VortexBlockShell>

    <DynamicBrowserGrid browserKey="horas-extras-autoriza-grid" />
  </div>
);
