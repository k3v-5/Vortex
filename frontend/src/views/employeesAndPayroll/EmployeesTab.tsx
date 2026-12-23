import React from 'react';
import { Search } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexDataTable,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import { EmployeeSummary } from '../../types/modular-engine';

interface EmployeesTabProps {
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  statusFilter: string;
  setStatusFilter: (status: string) => void;
  onlyDriversFilter: boolean;
  setOnlyDriversFilter: (only: boolean) => void;
  onApplyFilters: () => void;
  loading: boolean;
  employees: EmployeeSummary[];
  columns: VortexDataTableColumn<EmployeeSummary>[];
  tokens: any;
}

export const EmployeesTab: React.FC<EmployeesTabProps> = ({
  searchTerm,
  setSearchTerm,
  statusFilter,
  setStatusFilter,
  onlyDriversFilter,
  setOnlyDriversFilter,
  onApplyFilters,
  loading,
  employees,
  columns,
  tokens,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      {/* Filter bar */}
      <div
        className="p-4 rounded-[6px] border flex flex-wrap items-center justify-between gap-4"
        style={{
          backgroundColor: tokens.bgElevated,
          borderColor: tokens.borderDefault,
        }}
      >
        <div className="flex flex-wrap items-center gap-3">
          <div className="min-w-[280px]">
            <VortexInput
              leadingIcon={Search}
              placeholder={t('Buscar por nombre, RFC o No. empleado...')}
              value={searchTerm}
              onChange={(val) => setSearchTerm(val)}
              onKeyDown={(e) => e.key === 'Enter' && onApplyFilters()}
            />
          </div>

          <div className="min-w-[150px]">
            <VortexSelect
              value={statusFilter}
              onChange={(val) => setStatusFilter(val)}
              options={[
                { value: 'TODOS', label: 'Todos los Estatus' },
                { value: 'ACTIVO', label: 'Activo' },
                { value: 'BAJA', label: 'Baja' },
                { value: 'SUSPENDIDO', label: 'Suspendido' },
              ]}
            />
          </div>

          <VortexCheckbox
            label="Solo Operadores de Flete / Conductores"
            checked={onlyDriversFilter}
            onChange={(checked) => setOnlyDriversFilter(checked)}
          />
        </div>

        <VortexButton
          variant="secondary"
          size="sm"
          onClick={onApplyFilters}
          loading={loading} disabled={loading}
        >
          
          {t('Aplicar Filtros')}
        </VortexButton>
      </div>

      {/* Data Table */}
      <div
        className="rounded-[6px] border shadow-sm overflow-hidden"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        {loading ? (
          <div className="py-12 text-center">
            <VortexSpinner label="Cargando directorio de personal..." size="md" />
          </div>
        ) : employees.length === 0 ? (
          <div className="py-12">
            <VortexEmptyState
              title={t('Sin registros')}
              description="No se encontraron colaboradores con los filtros activos."
            />
          </div>
        ) : (
          <VortexDataTable columns={columns} data={employees} rowKey="id" />
        )}
      </div>
    </div>
  );
};
