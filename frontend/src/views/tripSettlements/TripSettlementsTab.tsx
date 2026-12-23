import React from 'react';
import { Search, RotateCcw } from 'lucide-react';
import {
  VortexBlockShell,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexEnterpriseDataGrid,
  type VortexDataGridColumn,
  type VortexThemeTokens,
 useVortexI18n, } from '../../components/vortex';
import type { PartnerTripSettlementDto } from '../../types/modular-engine';

interface TripSettlementsTabProps {
  tokens: VortexThemeTokens;
  searchFilter: string;
  setSearchFilter: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  onRefresh: () => void;
  loading: boolean;
  filteredSettlements: PartnerTripSettlementDto[];
  columns: VortexDataGridColumn<PartnerTripSettlementDto>[];
}

export const TripSettlementsTab: React.FC<TripSettlementsTabProps> = ({
  tokens,
  searchFilter,
  setSearchFilter,
  statusFilter,
  setStatusFilter,
  onRefresh,
  loading,
  filteredSettlements,
  columns,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell businessRulesKey="fleet" title={t('Catálogo Operativo de Liquidaciones a Socios y Permisionarios')}>
      <div className="flex flex-col sm:flex-row items-center justify-between gap-4 mb-4">
        <div className="w-full sm:w-80">
          <VortexInput
            value={searchFilter}
            onChange={(val) => setSearchFilter(val)}
            placeholder={t('Buscar por folio, socio o RFC...')}
            leadingIcon={Search}
            size="sm"
          />
        </div>
        <div className="flex items-center gap-2 w-full sm:w-auto">
          <VortexSelect
            value={statusFilter}
            onChange={(val) => setStatusFilter(val)}
            size="sm"
            options={[
              { value: '', label: 'Todos los Estados' },
              { value: 'BORRADOR', label: 'Borrador' },
              { value: 'AUTORIZADA', label: 'Autorizada' },
              { value: 'CANCELADA', label: 'Cancelada' },
            ]}
          />
          <VortexButton variant="ghost" onClick={onRefresh}>
            <RotateCcw className="w-4 h-4" />
          </VortexButton>
        </div>
      </div>

      {loading ? (
        <div className="py-12 flex justify-center">
          <VortexSpinner tokens={tokens} size="lg" />
        </div>
      ) : filteredSettlements.length === 0 ? (
        <VortexEmptyState
          tokens={tokens}
          title={t('No hay liquidaciones disponibles')}
          description="No se encontraron registros de liquidación de viajes para los filtros seleccionados."
        />
      ) : (
        <VortexEnterpriseDataGrid
          tokens={tokens}
          data={filteredSettlements}
          columns={columns}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
