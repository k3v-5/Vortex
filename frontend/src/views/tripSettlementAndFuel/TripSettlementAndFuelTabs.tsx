import React from 'react';
import { Search, PlusCircle, Gauge } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { TripSettlementSummary, FuelLoadSummary } from '../../types/modular-engine';
import { getSettlementColumns } from './tripSettlementAndFuelColumns';
import {
  getFuelLoadColumns,
  getAuditColumns,
} from './tripSettlementAndFuelSecondaryColumns';

interface TripSettlementAndFuelTabsProps {
  activeTab: 'settlements' | 'fuel' | 'audit';
  tokens: {
    bgSurface: string;
    borderDefault: string;
    textPrimary: string;
    textSecondary: string;
    textMuted: string;
    bgElevated: string;
    semanticOkText: string;
    semanticWarnText: string;
    semanticCritText: string;
    accentPrimary: string;
  };
  settlements: TripSettlementSummary[];
  fuelLoads: FuelLoadSummary[];
  searchFilter: string;
  setSearchFilter: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  fuelSearch: string;
  setFuelSearch: (val: string) => void;
  sourceFilter: string;
  setSourceFilter: (val: string) => void;
  auditFuelPrice: number;
  setAuditFuelPrice: (val: number) => void;
  onOpenCreateSettlement: () => void;
  onOpenCreateFuel: () => void;
  onViewDetail: (id: number) => void;
  onAddExpense: (id: number) => void;
  onAddAdvance: (id: number) => void;
  onAuthorize: (id: number) => void;
  onDisburse: (id: number) => void;
  onAuditFuel: (id: number) => void;
  onViewFuelDetail: (id: number) => void;
}

export const TripSettlementAndFuelTabs: React.FC<TripSettlementAndFuelTabsProps> = ({
  activeTab,
  tokens,
  settlements,
  fuelLoads,
  searchFilter,
  setSearchFilter,
  statusFilter,
  setStatusFilter,
  fuelSearch,
  setFuelSearch,
  sourceFilter,
  setSourceFilter,
  auditFuelPrice,
  setAuditFuelPrice,
  onOpenCreateSettlement,
  onOpenCreateFuel,
  onViewDetail,
  onAddExpense,
  onAddAdvance,
  onAuthorize,
  onDisburse,
  onAuditFuel,
  onViewFuelDetail,
}) => {
  const { t } = useVortexI18n();
  const filteredSettlements = settlements.filter((s) => {
    const matchesStatus = statusFilter === 'TODOS' || s.status === statusFilter;
    const matchesSearch =
      s.folio.toLowerCase().includes(searchFilter.toLowerCase()) ||
      s.operatorName.toLowerCase().includes(searchFilter.toLowerCase()) ||
      s.unitEconomicNumber.toLowerCase().includes(searchFilter.toLowerCase()) ||
      s.assignmentOrderFolio.toLowerCase().includes(searchFilter.toLowerCase());
    return matchesStatus && matchesSearch;
  });

  const filteredFuelLoads = fuelLoads.filter((f) => {
    const matchesSource = sourceFilter === 'TODOS' || f.sourceType === sourceFilter;
    const matchesSearch =
      f.folio.toLowerCase().includes(fuelSearch.toLowerCase()) ||
      f.unitEconomicNumber.toLowerCase().includes(fuelSearch.toLowerCase()) ||
      f.operatorName.toLowerCase().includes(fuelSearch.toLowerCase()) ||
      f.stationName.toLowerCase().includes(fuelSearch.toLowerCase());
    return matchesSource && matchesSearch;
  });

  const settlementColumns = getSettlementColumns(
    tokens,
    onViewDetail,
    onAddExpense,
    onAddAdvance,
    onAuthorize,
    onDisburse,
    onAuditFuel
  );

  const fuelColumns = getFuelLoadColumns(tokens, onViewFuelDetail);
  const auditColumns = getAuditColumns(tokens);

  return (
    <div>
      {activeTab === 'settlements' && (
        <div className="space-y-4">
          <div
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
            className="p-4 rounded-xl border flex flex-col md:flex-row items-center justify-between gap-4"
          >
            <div className="flex flex-wrap items-center gap-3 w-full md:w-auto">
              <div className="flex-1 md:w-72">
                <VortexInput
                  size="sm"
                  placeholder={t('Buscar por folio, operador, unidad...')}
                  value={searchFilter}
                  onChange={(val) => setSearchFilter(val)}
                  icon={Search}
                />
              </div>

              <div className="w-48">
                <VortexSelect
                  size="sm"
                  value={statusFilter}
                  onChange={(val) => setStatusFilter(val)}
                  options={[
                    { value: 'TODOS', label: 'Todos los Estados' },
                    { value: 'BORRADOR', label: 'Borrador' },
                    { value: 'EN_REVISION', label: 'En Revisión' },
                    { value: 'AUTORIZADA', label: 'Autorizada' },
                    { value: 'PAGADA', label: 'Pagada' },
                    { value: 'CANCELADA', label: 'Cancelada' },
                  ]}
                />
              </div>
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              onClick={onOpenCreateSettlement}
              icon={PlusCircle}
            >
              Nueva Liquidación
            </VortexButton>
          </div>

          <VortexDataTable<TripSettlementSummary>
            data={filteredSettlements}
            keyExtractor={(s) => s.id.toString()}
            emptyMessage="No se encontraron liquidaciones de viaje con los filtros aplicados."
            columns={settlementColumns}
          />
        </div>
      )}

      {activeTab === 'fuel' && (
        <div className="space-y-4">
          <div
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
            className="p-4 rounded-xl border flex flex-col md:flex-row items-center justify-between gap-4"
          >
            <div className="flex flex-wrap items-center gap-3 w-full md:w-auto">
              <div className="flex-1 md:w-72">
                <VortexInput
                  size="sm"
                  placeholder={t('Buscar folio, estación, unidad...')}
                  value={fuelSearch}
                  onChange={(val) => setFuelSearch(val)}
                  icon={Search}
                />
              </div>

              <div className="w-48">
                <VortexSelect
                  size="sm"
                  value={sourceFilter}
                  onChange={(val) => setSourceFilter(val)}
                  options={[
                    { value: 'TODOS', label: 'Todas las Fuentes' },
                    { value: 'AUTOCONSUMO_PATIO', label: 'Autoconsumo Patio' },
                    { value: 'ESTACION_CONVENIO', label: 'Estación Convenio' },
                    { value: 'VALE_EFECTIVO', label: 'Vale en Efectivo' },
                  ]}
                />
              </div>
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              onClick={onOpenCreateFuel}
              icon={PlusCircle}
            >
              Registrar Carga Diésel
            </VortexButton>
          </div>

          <VortexDataTable<FuelLoadSummary>
            data={filteredFuelLoads}
            keyExtractor={(f) => f.id.toString()}
            emptyMessage="No se encontraron registros de combustible diésel."
            columns={fuelColumns}
          />
        </div>
      )}

      {activeTab === 'audit' && (
        <div className="space-y-4">
          <div
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
            className="rounded-xl border overflow-hidden shadow-sm"
          >
            <div
              style={{ borderColor: tokens.borderDefault }}
              className="p-4 border-b flex flex-col sm:flex-row items-start sm:items-center justify-between gap-3"
            >
              <h3
                style={{ color: tokens.textPrimary }}
                className="text-sm font-bold flex items-center gap-2"
              >
                <Gauge style={{ color: tokens.accentPrimary }} className="w-4 h-4" />
                Matriz de Auditoría y Rendimiento Diésel (km/L)
              </h3>
              <div className="flex items-center gap-2">
                <span style={{ color: tokens.textSecondary }} className="text-xs">
                  Precio Referencia Diésel:
                </span>
                <div className="w-24">
                  <VortexInput
                    size="sm"
                    type="number"
                    step="0.10"
                    value={auditFuelPrice}
                    onChange={(val) => setAuditFuelPrice(Number(val))}
                  />
                </div>
                <span style={{ color: tokens.textMuted }} className="text-xs">
                  MXN/L
                </span>
              </div>
            </div>

            <VortexDataTable<TripSettlementSummary>
              data={settlements}
              keyExtractor={(s) => s.id.toString()}
              emptyMessage="No se encontraron liquidaciones de viaje para auditoría."
              columns={auditColumns}
            />
          </div>
        </div>
      )}
    </div>
  );
};
