import { Search, Plus } from 'lucide-react';
import type { EmployeeMasterDto } from './types';
import {
  VortexButton,
  VortexBlockShell,
  VortexEnterpriseDataGrid,
  type VortexDataGridColumn,
  VortexSpinner,
  VortexSelect,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';

interface EmployeesTabProps {
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  workerTypeFilter: string;
  setWorkerTypeFilter: (filter: string) => void;
  statusFilter: string;
  setStatusFilter: (filter: string) => void;
  isLoadingEmployees: boolean;
  employees: EmployeeMasterDto[];
  employeeColumns: VortexDataGridColumn<EmployeeMasterDto>[];
  onOpenNewEmployeeModal: () => void;
}

export const EmployeesTab = ({
  searchTerm,
  setSearchTerm,
  workerTypeFilter,
  setWorkerTypeFilter,
  statusFilter,
  setStatusFilter,
  isLoadingEmployees,
  employees,
  employeeColumns,
  onOpenNewEmployeeModal,
}: EmployeesTabProps) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell businessRulesKey="payroll" title={t('Catálogo General de Colaboradores y Personal de Flota')}>
      <div className="flex flex-col md:flex-row items-center justify-between gap-3 mb-4">
        <div className="flex items-center gap-3 w-full md:w-auto">
          <div className="w-full md:w-64">
            <VortexInput
              type="search"
              leadingIcon={Search}
              placeholder={t('Buscar nómina, nombre o RFC...')}
              value={searchTerm}
              onChange={(val) => setSearchTerm(val)}
              size="sm"
            />
          </div>

          <div className="w-56">
            <VortexSelect
              value={workerTypeFilter}
              onChange={(val) => setWorkerTypeFilter(val)}
              options={[
                { value: '', label: 'Todos los Puestos' },
                { value: 'OPERATOR_LONG_HAUL', label: 'Operador Carretero Foráneo' },
                { value: 'OPERATOR_LOCAL', label: 'Operador Local / B1 Transfer' },
                { value: 'MECHANIC', label: 'Taller / Mantenimiento Diésel' },
                { value: 'ADMINISTRATIVE', label: 'Administrativo / Tráfico' },
                { value: 'PATIO_YARD', label: 'Maniobrista Patio' },
              ]}
              size="sm"
            />
          </div>

          <div className="w-44">
            <VortexSelect
              value={statusFilter}
              onChange={(val) => setStatusFilter(val)}
              options={[
                { value: '', label: 'Todos los Estatus' },
                { value: 'ACTIVE', label: 'Activos' },
                { value: 'TERMINATED', label: 'Bajas' },
              ]}
              size="sm"
            />
          </div>
        </div>

        <VortexButton
          variant="primary"
          size="md"
          onClick={onOpenNewEmployeeModal}
        >
          <Plus className="w-4 h-4 mr-1.5" /> Nuevo Trabajador
        </VortexButton>
      </div>

      {isLoadingEmployees ? (
        <div className="p-8 flex justify-center"><VortexSpinner /></div>
      ) : (
        <VortexEnterpriseDataGrid
          columns={employeeColumns}
          data={employees}
          title={t('Colaboradores Vortex')}
          exportFileName="Catalogo_Trabajadores_Vortex"
        />
      )}
    </VortexBlockShell>
  );
};
