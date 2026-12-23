import React from 'react';
import { Search as SearchIcon } from 'lucide-react';
import {
  VortexInput,
  VortexSelect,
  VortexDataTable,
  type VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import type { CustomerFreightOrderDto } from '../../types/modular-engine';
import { statusFilterOptions } from './freightOrderConstants';

interface FreightOrderOrdersTabProps {
  orders: CustomerFreightOrderDto[];
  filterText: string;
  setFilterText: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  ordersColumns: VortexDataTableColumn<CustomerFreightOrderDto>[];
}

export const FreightOrderOrdersTab: React.FC<FreightOrderOrdersTabProps> = ({
  orders,
  filterText,
  setFilterText,
  statusFilter,
  setStatusFilter,
  ordersColumns,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <div className="flex-1 max-w-md">
          <VortexInput
            size="sm"
            placeholder={t('Buscar por folio, cliente, booking, OC u origen...')}
            value={filterText}
            onChange={(val) => setFilterText(val)}
            leadingIcon={SearchIcon}
          />
        </div>

        <div className="flex items-center gap-2">
          <span className="text-xs font-semibold text-[color:var(--vtx-textSecondary)] uppercase">{t('Estatus:')}</span>
          <VortexSelect
            size="sm"
            value={statusFilter}
            onChange={(val) => setStatusFilter(val)}
            options={statusFilterOptions}
          />
        </div>
      </div>

      <VortexDataTable
        columns={ordersColumns}
        data={orders}
        emptyMessage="No se encontraron pedidos de flete con los filtros especificados."
      />
    </div>
  );
};
