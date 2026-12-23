import React from 'react';
import {
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  TripProfitabilityAnalysisDto,
  TripCostMatrixDto,
  TripClosureTypeDto,
  TripHistoricalAuditLogDto,
  TripCostParametersDto,
  SaveTripCostParametersDto,
} from '../../types/modular-engine';
import { TripProfitabilityDetailPanel } from './TripProfitabilityDetailPanel';
import { TripProfitabilityTabKey } from './useTripProfitabilityState';
import { AlertTriangle, Lock, Plus } from 'lucide-react';

interface Props {
  activeTab: TripProfitabilityTabKey;
  filteredTrips: TripProfitabilityAnalysisDto[];
  tripsColumns: VortexDataTableColumn<TripProfitabilityAnalysisDto>[];
  selectedTrip: TripProfitabilityAnalysisDto | null;
  onCloseDetail: () => void;
  searchTerm: string;
  onSearchChange: (v: string) => void;
  statusFilter: string;
  onStatusFilterChange: (v: string) => void;
  pendingTariffTrips: TripProfitabilityAnalysisDto[];
  pendingTariffColumns: VortexDataTableColumn<TripProfitabilityAnalysisDto>[];
  matrices: TripCostMatrixDto[];
  matricesColumns: VortexDataTableColumn<TripCostMatrixDto>[];
  onOpenMatrixModal: () => void;
  parameters: TripCostParametersDto | null;
  paramsForm: SaveTripCostParametersDto;
  onParamsFormChange: (form: SaveTripCostParametersDto) => void;
  onSaveParameters: (e: React.FormEvent) => void;
  loading: boolean;
  closureTypes: TripClosureTypeDto[];
  closureTypesColumns: VortexDataTableColumn<TripClosureTypeDto>[];
  onOpenClosureTypeModal: () => void;
  historicalLogs: TripHistoricalAuditLogDto[];
  historicalLogsColumns: VortexDataTableColumn<TripHistoricalAuditLogDto>[];
}

export const TripProfitabilityTabs: React.FC<Props> = ({
  activeTab,
  filteredTrips,
  tripsColumns,
  selectedTrip,
  onCloseDetail,
  searchTerm,
  onSearchChange,
  statusFilter,
  onStatusFilterChange,
  pendingTariffTrips,
  pendingTariffColumns,
  matrices,
  matricesColumns,
  onOpenMatrixModal,
  parameters,
  paramsForm,
  onParamsFormChange,
  onSaveParameters,
  loading,
  closureTypes,
  closureTypesColumns,
  onOpenClosureTypeModal,
  historicalLogs,
  historicalLogsColumns,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'rentabilidad' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-3">
            <div className="w-full md:w-80">
              <VortexInput
                value={searchTerm}
                onChange={onSearchChange}
                placeholder={t('Buscar por folio, cliente, ruta, tracto o conductor...')}
              />
            </div>
            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--vtx-textMuted)] font-medium">Estado:</span>
              <VortexSelect
                value={statusFilter}
                onChange={onStatusFilterChange}
                options={[
                  { value: 'ALL', label: 'Todos los Estados' },
                  { value: 'AbiertoEnRuta', label: 'Abierto en Ruta' },
                  { value: 'CompletadoPendienteTarifa', label: 'Pendiente de Tarifa' },
                  { value: 'CerradoOperativamente', label: 'Cerrado Operativamente' },
                  { value: 'AuditadoFinanciero', label: 'Auditado Financiero' },
                  { value: 'CanceladoRuta', label: 'Cancelado' },
                ]}
              />
            </div>
          </div>

          <VortexDataTable
            data={filteredTrips}
            columns={tripsColumns}
            emptyMessage="No se encontraron viajes con los filtros seleccionados."
          />

          {selectedTrip && (
            <TripProfitabilityDetailPanel
              selectedTrip={selectedTrip}
              onClose={onCloseDetail}
            />
          )}
        </div>
      )}

      {activeTab === 'sin-tarifa' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] p-4 rounded-xl flex items-start gap-3">
            <AlertTriangle className="h-5 w-5 text-[var(--vtx-semanticWarnText)] shrink-0 mt-0.5" />
            <div>
              <h4 className="text-xs font-bold text-[var(--vtx-semanticWarnText)] uppercase">
                Mesa de Control de Viajes sin Tarifa Comercial Asignada
              </h4>
              <p className="text-xs text-[var(--vtx-semanticWarnText)] mt-1">
                Viajes concluidos u operados físicamente que no cuentan con tarifa de flete comercial registrada o cuyo margen se encuentra en cero.
              </p>
            </div>
          </div>

          <VortexDataTable
            data={pendingTariffTrips}
            columns={pendingTariffColumns}
            emptyMessage="No hay viajes pendientes de tarifa comercial."
          />
        </div>
      )}

      {activeTab === 'matriz-costos' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">
                Matriz de Tarifas y Costos por Kilómetro de Ruta
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Valores de referencia para flete cargado vs vacío por tipo de configuración vehicular y categoría de operador.
              </p>
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              onClick={onOpenMatrixModal}
              icon={Plus}
            >
              Agregar Regla Matriz
            </VortexButton>
          </div>

          <VortexDataTable
            data={matrices}
            columns={matricesColumns}
            emptyMessage="No hay matrices de costeo registradas para esta empresa."
          />
        </div>
      )}

      {activeTab === 'parametros' && (
        <div className="max-w-3xl space-y-6">
          <div className="flex items-center justify-between">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">
                Parámetros Financieros y Operativos por Empresa
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Definición corporativa de costo de diésel base, factor de mantenimiento por kilómetro, costo de pólizas de seguro y porcentaje de gastos administrativos.
              </p>
            </div>
            {parameters && (
              <div className="text-right">
                <span className="px-2.5 py-1 rounded text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
                  
                  {t('Estatus:')} {parameters.status}
                </span>
                <div className="text-[10px] text-[var(--vtx-textMuted)] mt-1">
                  Vigente desde: {new Date(parameters.createdAtUtc).toLocaleDateString('es-MX')}
                </div>
              </div>
            )}
          </div>

          <form onSubmit={onSaveParameters} className="space-y-4 bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Precio Diésel Base ($ / Litro):
                </label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(paramsForm.costDieselBase)}
                  onChange={(v) => onParamsFormChange({ ...paramsForm, costDieselBase: Number(v) })}
                  required
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Costo Mantenimiento Proyectado ($ / Km):
                </label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(paramsForm.costMaintenancePerKm)}
                  onChange={(v) => onParamsFormChange({ ...paramsForm, costMaintenancePerKm: Number(v) })}
                  required
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Costo Seguro Vehicular ($ / Km):
                </label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(paramsForm.costInsurancePerKm)}
                  onChange={(v) => onParamsFormChange({ ...paramsForm, costInsurancePerKm: Number(v) })}
                  required
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Gastos Administrativos / Overhead (% del Flete):
                </label>
                <VortexInput
                  type="number"
                  step="0.1"
                  value={String(paramsForm.administrativeExpensesPercentage)}
                  onChange={(v) => onParamsFormChange({ ...paramsForm, administrativeExpensesPercentage: Number(v) })}
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Comentarios / Justificación del Ajuste:
              </label>
              <VortexTextarea
                value={paramsForm.systemComments || ''}
                onChange={(v) => onParamsFormChange({ ...paramsForm, systemComments: v })}
                rows={2}
                placeholder={t('Motivo del ajuste tarifario o presupuestal...')}
              />
            </div>

            <div className="flex justify-end">
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar Parámetros de Costeo
              </VortexButton>
            </div>
          </form>
        </div>
      )}

      {activeTab === 'tipos-cierre' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">
                Catálogo de Tipos y Motivos de Cierre de Viaje
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Condiciones operativas bajo las cuales se concluye la ruta y sus reglas de deducción o aprobación dual de supervisión.
              </p>
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              onClick={onOpenClosureTypeModal}
              icon={Plus}
            >
              Nuevo Tipo de Cierre
            </VortexButton>
          </div>

          <VortexDataTable
            data={closureTypes}
            columns={closureTypesColumns}
            emptyMessage="No hay tipos de cierre registrados."
          />
        </div>
      )}

      {activeTab === 'bitacora' && (
        <div className="space-y-4">
          <div>
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <Lock className="h-4 w-4 text-[var(--vtx-semanticCryoText)]" />
              Bitácora Histórica Inmutable de Modificaciones y Cierres (Control)
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Auditoría cronológica criptográficamente firmada de cada evento, cambio de estado y cálculo financiero de viaje.
            </p>
          </div>

          <VortexDataTable
            data={historicalLogs}
            columns={historicalLogsColumns}
            emptyMessage="No hay registros en la bitácora histórica."
          />
        </div>
      )}
    </>
  );
};
