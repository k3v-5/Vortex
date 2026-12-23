import React from 'react';
import { CommercialAccountDto } from '../../types/modular-engine';
import {
  VortexBlockShell,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn,
  VortexEmptyState,
 useVortexI18n, } from '../../components/vortex';

interface CommercialPortalAccountsTabProps {
  accounts: CommercialAccountDto[];
  columns: VortexDataTableColumn<CommercialAccountDto>[];
  searchTerm: string;
  onSearchChange: (val: string) => void;
  selectedAccountTypeFilter: string;
  onAccountTypeFilterChange: (val: string) => void;
}

export const CommercialPortalAccountsTab: React.FC<CommercialPortalAccountsTabProps> = ({
  accounts,
  columns,
  searchTerm,
  onSearchChange,
  selectedAccountTypeFilter,
  onAccountTypeFilterChange,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      businessRulesKey="commercial"
      title={t('Directorio Maestro de Clientes y Proveedores B2B')}
      subtitle={t('Administración unificada de cuentas, límites de crédito, días de gracia y bloqueo preventivo')}
    >
      <div className="space-y-4">
        <div className="flex flex-col sm:flex-row justify-between items-center gap-3">
          <div className="w-full sm:w-80">
            <VortexInput
              size="sm"
              placeholder={t('Buscar por Razón Social, RFC o Código...')}
              value={searchTerm}
              onChange={onSearchChange}
            />
          </div>

          <div className="w-full sm:w-auto">
            <VortexSelect
              size="sm"
              value={selectedAccountTypeFilter}
              onChange={onAccountTypeFilterChange}
              options={[
                { value: 'ALL', label: 'Todos los Tipos de Cuenta' },
                { value: 'CLIENT', label: 'Clientes Comerciales' },
                { value: 'VENDOR', label: 'Proveedores Operativos' },
                { value: 'BOTH', label: 'Mixtos (Cliente / Proveedor)' },
              ]}
            />
          </div>
        </div>

        {accounts.length === 0 ? (
          <VortexEmptyState
            title="No se encontraron cuentas comerciales"
            description="No existen registros con los criterios de búsqueda seleccionados."
          />
        ) : (
          <VortexDataTable
            columns={columns}
            data={accounts}
            emptyMessage="No se encontraron cuentas comerciales."
          />
        )}
      </div>
    </VortexBlockShell>
  );
};
