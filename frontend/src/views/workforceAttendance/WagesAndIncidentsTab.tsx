import React from 'react';
import { AlertTriangle } from 'lucide-react';
import {
  MinimumWageTabulatorDto,
  EmployeeSeparationReasonDto,
  OperationalIncidentDto
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexBlockShell,
  VortexEmptyState,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface WagesAndIncidentsTabProps {
  wagesList: MinimumWageTabulatorDto[];
  separationsList: EmployeeSeparationReasonDto[];
  incidentsList: OperationalIncidentDto[];
  wagesColumns: VortexDataTableColumn<MinimumWageTabulatorDto>[];
  separationsColumns: VortexDataTableColumn<EmployeeSeparationReasonDto>[];
  incidentsColumns: VortexDataTableColumn<OperationalIncidentDto>[];
  onOpenModal: () => void;
}

export const WagesAndIncidentsTab: React.FC<WagesAndIncidentsTabProps> = ({
  wagesList,
  separationsList,
  incidentsList,
  wagesColumns,
  separationsColumns,
  incidentsColumns,
  onOpenModal
}) => (
  <div className="space-y-4">
    <div className="flex justify-between items-center">
      <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
        Tabuladores Salariales, Causas de Baja e Incidencias Operativas
      </h3>
      <VortexButton variant="primary" onClick={onOpenModal}>
        <AlertTriangle className="w-4 h-4 mr-2" /> Reportar Incidencia
      </VortexButton>
    </div>

    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <VortexBlockShell title="Tabulador Histórico de Salarios Mínimos y UMA">
        <VortexDataTable columns={wagesColumns} data={wagesList} rowKey="id" />
      </VortexBlockShell>

      <VortexBlockShell title="Catálogo de Motivos de Baja Laboral (Finiquitos / LFT)">
        <VortexDataTable columns={separationsColumns} data={separationsList} rowKey="id" />
      </VortexBlockShell>
    </div>

    <VortexBlockShell title="Bitácora de Incidencias Operativas de Tráfico y Flota">
      {incidentsList.length === 0 ? (
        <VortexEmptyState title="Sin incidencias" description="No hay incidencias operativas activas." />
      ) : (
        <VortexDataTable columns={incidentsColumns} data={incidentsList} rowKey="id" />
      )}
    </VortexBlockShell>

    <DynamicBrowserGrid browserKey="incidencias-operaciones-grid" />
  </div>
);
