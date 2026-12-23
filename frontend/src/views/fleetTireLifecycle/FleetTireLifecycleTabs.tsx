import { Search, Gauge } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexEmptyState,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import {
  FleetTireMasterDto,
  FleetTireAssignmentDto,
  FleetTireInspectionLogDto,
  FleetTireRetreadOrderDto,
  FleetTireScrapRecordDto,
  LookupItem,
} from '../../types/modular-engine';
import { FleetTireLifecycleTab } from './useFleetTireLifecycleState';

export interface FleetTireLifecycleTabsProps {
  activeTab: FleetTireLifecycleTab;
  companyId: number;

  filteredTires: FleetTireMasterDto[];
  inventoryColumns: VortexDataTableColumn<FleetTireMasterDto>[];
  tireSearch: string;
  setTireSearch: (val: string) => void;
  tireStatusFilter: string;
  setTireStatusFilter: (val: string) => void;

  assignments: FleetTireAssignmentDto[];
  mountedColumns: VortexDataTableColumn<FleetTireAssignmentDto>[];

  inspections: FleetTireInspectionLogDto[];
  inspectionsColumns: VortexDataTableColumn<FleetTireInspectionLogDto>[];
  semaphoreFilter: string;
  setSemaphoreFilter: (val: string) => void;
  onOpenInspectionModal: () => void;

  retreads: FleetTireRetreadOrderDto[];
  retreadsColumns: VortexDataTableColumn<FleetTireRetreadOrderDto>[];
  retreadStatusFilter: string;
  setRetreadStatusFilter: (val: string) => void;

  scraps: FleetTireScrapRecordDto[];
  scrapColumns: VortexDataTableColumn<FleetTireScrapRecordDto>[];

  browserSelection: string;
  setBrowserSelection: (val: string) => void;
  selectedLookupKey: string;
  setSelectedLookupKey: (val: string) => void;
  onSelectLookupItem: (item: LookupItem | null) => void;
}

export function FleetTireLifecycleTabs({
  activeTab,
  companyId,
  filteredTires,
  inventoryColumns,
  tireSearch,
  setTireSearch,
  tireStatusFilter,
  setTireStatusFilter,
  assignments,
  mountedColumns,
  inspections,
  inspectionsColumns,
  semaphoreFilter,
  setSemaphoreFilter,
  onOpenInspectionModal,
  retreads,
  retreadsColumns,
  retreadStatusFilter,
  setRetreadStatusFilter,
  scraps,
  scrapColumns,
  browserSelection,
  setBrowserSelection,
  selectedLookupKey,
  setSelectedLookupKey,
  onSelectLookupItem,
}: FleetTireLifecycleTabsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'inventory' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4 bg-vtx-surface p-4 rounded-lg border border-vtx-border">
            <div className="flex-1 w-full sm:w-auto">
              <VortexInput
                icon={Search}
                placeholder={t('Buscar por código, serie, DOT, marca, modelo o unidad...')}
                value={tireSearch}
                onChange={(val) => setTireSearch(val)}
              />
            </div>
            <div className="w-full sm:w-auto sm:min-w-[200px]">
              <VortexSelect
                value={tireStatusFilter}
                onChange={(val) => setTireStatusFilter(val)}
                options={[
                  { value: 'ALL', label: 'Todos los Estatus' },
                  { value: 'NUEVA', label: 'Nuevas' },
                  { value: 'RENOVADA', label: 'Renovadas' },
                  { value: 'EN_UNIDAD', label: 'En Unidad (Montadas)' },
                  { value: 'EN_ALMACEN', label: 'En Almacén' },
                  { value: 'EN_RENOVADO', label: 'En Planta de Renovado' },
                  { value: 'DESECHO', label: 'Desecho / Chatarra' },
                ]}
              />
            </div>
          </div>

          {filteredTires.length === 0 ? (
            <VortexEmptyState
              title={t('No se encontraron neumáticos')}
              description="No existen neumáticos registrados con los criterios de búsqueda seleccionados."
            />
          ) : (
            <VortexDataTable
              data={filteredTires}
              columns={inventoryColumns}
              emptyMessage="No se encontraron neumáticos."
            />
          )}
        </div>
      )}

      {activeTab === 'mounted' && (
        <div className="space-y-4">
          <div className="p-4 bg-vtx-surface rounded-lg border border-vtx-border flex justify-between items-center">
            <div>
              <h3 className="text-base font-semibold text-vtx-text-primary">Neumáticos Montados Activos en Flota</h3>
              <p className="text-xs text-vtx-text-secondary">Monitoreo de neumáticos rodando por unidad tractora y remolques.</p>
            </div>
          </div>

          {assignments.length === 0 ? (
            <VortexEmptyState
              title="No hay neumáticos montados activos"
              description="Todos los neumáticos se encuentran en almacén, renovado o desecho."
            />
          ) : (
            <VortexDataTable
              data={assignments}
              columns={mountedColumns}
              emptyMessage="No hay neumáticos montados activos."
            />
          )}
        </div>
      )}

      {activeTab === 'inspections' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4 bg-vtx-surface p-4 rounded-lg border border-vtx-border">
            <div>
              <h3 className="text-base font-semibold text-vtx-text-primary">Bitácora de Inspecciones Físico-Mecánicas de Patio</h3>
              <p className="text-xs text-vtx-text-secondary">Control del semáforo Físico-Mecánica-SCT y alertas de retiro preventivo.</p>
            </div>
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="min-w-[200px]">
                <VortexSelect
                  value={semaphoreFilter}
                  onChange={(val) => setSemaphoreFilter(val)}
                  options={[
                    { value: 'ALL', label: 'Todos los Semáforos' },
                    { value: 'VERDE_OPTIMO', label: 'Verde Óptimo (>= 8mm)' },
                    { value: 'AMARILLO_PREVENCION', label: 'Amarillo Preventivo (4 a 7.9mm)' },
                    { value: 'ROJO_CAMBIO_URGENTE', label: 'Rojo Cambio Urgente (< 4mm)' },
                  ]}
                />
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Gauge}
                onClick={onOpenInspectionModal}
              >
                Registrar Inspección
              </VortexButton>
            </div>
          </div>

          {inspections.length === 0 ? (
            <VortexEmptyState
              title={t('No hay inspecciones registradas')}
              description="Comience realizando una inspección físico-mecánica de patio."
            />
          ) : (
            <VortexDataTable
              data={inspections}
              columns={inspectionsColumns}
              emptyMessage="No hay inspecciones registradas."
            />
          )}
        </div>
      )}

      {activeTab === 'retreads' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4 bg-vtx-surface p-4 rounded-lg border border-vtx-border">
            <div>
              <h3 className="text-base font-semibold text-vtx-text-primary">Control de Recauchutado y Renovado de Cascos</h3>
              <p className="text-xs text-vtx-text-secondary">Gestión de órdenes de renovado con plantas certificadas (Bandag, Galgo, Michelin).</p>
            </div>
            <div className="flex items-center gap-3 w-full sm:w-auto min-w-[200px]">
              <VortexSelect
                value={retreadStatusFilter}
                onChange={(val) => setRetreadStatusFilter(val)}
                options={[
                  { value: 'ALL', label: 'Todos los Estatus' },
                  { value: 'EN_PROCESO', label: 'En Proceso' },
                  { value: 'RECIBIDO_CONFORME', label: 'Recibido Conforme' },
                  { value: 'RECHAZADO_CASCO_FATIGADO', label: 'Rechazado Casco Fatigado' },
                ]}
              />
            </div>
          </div>

          {retreads.length === 0 ? (
            <VortexEmptyState
              title="No hay órdenes de renovado"
              description="No existen órdenes de renovado registradas con el estatus seleccionado."
            />
          ) : (
            <VortexDataTable
              data={retreads}
              columns={retreadsColumns}
              emptyMessage="No hay órdenes de renovado."
            />
          )}
        </div>
      )}

      {activeTab === 'scrap' && (
        <div className="space-y-4">
          <div className="p-4 bg-vtx-surface rounded-lg border border-vtx-border flex justify-between items-center">
            <div>
              <h3 className="text-base font-semibold text-vtx-text-primary">Dictámenes de Desecho y Confinamiento Ecológico</h3>
              <p className="text-xs text-vtx-text-secondary">
                Registro técnico de neumáticos al término de su vida útil y cálculo de valor rescate por política corporativa.
              </p>
            </div>
          </div>

          {scraps.length === 0 ? (
            <VortexEmptyState
              title="No hay neumáticos desechados"
              description="Todos los cascos en flota se encuentran operativos o en proceso de renovado."
            />
          ) : (
            <VortexDataTable
              data={scraps}
              columns={scrapColumns}
              emptyMessage="No hay neumáticos desechados."
            />
          )}
        </div>
      )}

      {activeTab === 'browsers' && (
        <div className="space-y-6">
          <div className="bg-vtx-surface p-4 rounded-lg border border-vtx-border space-y-3">
            <h3 className="text-sm font-semibold text-vtx-text-primary uppercase tracking-wider">
              Motor Universal de Navegadores de Neumáticos (DynamicBrowserGrid)
            </h3>
            <div className="flex flex-wrap gap-2">
              <VortexButton
                variant={browserSelection === 'brw-almacen-llantas' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setBrowserSelection('brw-almacen-llantas')}
              >
                Almacén de Neumáticos
              </VortexButton>
              <VortexButton
                variant={browserSelection === 'brw-reporte-llantas' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setBrowserSelection('brw-reporte-llantas')}
              >
                Reporte de Neumáticos
              </VortexButton>
              <VortexButton
                variant={browserSelection === 'brw-semaforo-llantas' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setBrowserSelection('brw-semaforo-llantas')}
              >
                Semáforo Físico-Mecánica
              </VortexButton>
            </div>
            <div className="pt-2">
              <DynamicBrowserGrid browserKey={browserSelection} companyId={companyId} />
            </div>
          </div>

          <div className="bg-vtx-surface p-4 rounded-lg border border-vtx-border space-y-3">
            <h3 className="text-sm font-semibold text-vtx-text-primary uppercase tracking-wider">
              Selectores Modulares de Neumáticos (LookupPicker)
            </h3>
            <div className="flex flex-wrap gap-2">
              <VortexButton
                variant={selectedLookupKey === 'pick-asigna-llanta' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setSelectedLookupKey('pick-asigna-llanta')}
              >
                Pick Asignar Llanta
              </VortexButton>
              <VortexButton
                variant={selectedLookupKey === 'pick-condicion-de-entrada-llantas' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setSelectedLookupKey('pick-condicion-de-entrada-llantas')}
              >
                Pick Condición Entrada
              </VortexButton>
              <VortexButton
                variant={selectedLookupKey === 'pick-danos-llanta' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setSelectedLookupKey('pick-danos-llanta')}
              >
                Pick Daños Llanta
              </VortexButton>
              <VortexButton
                variant={selectedLookupKey === 'pick-desasignar-llanta' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setSelectedLookupKey('pick-desasignar-llanta')}
              >
                Pick Desasignar
              </VortexButton>
              <VortexButton
                variant={selectedLookupKey === 'pick-inspeccion-llantas' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setSelectedLookupKey('pick-inspeccion-llantas')}
              >
                Pick Inspección
              </VortexButton>
              <VortexButton
                variant={selectedLookupKey === 'pick-proveedor-llantas' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setSelectedLookupKey('pick-proveedor-llantas')}
              >
                Pick Proveedor
              </VortexButton>
              <VortexButton
                variant={selectedLookupKey === 'pick-renovado-llantas' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setSelectedLookupKey('pick-renovado-llantas')}
              >
                Pick Renovado
              </VortexButton>
            </div>
            <div className="pt-2 max-w-md">
              <LookupPicker
                lookupKey={selectedLookupKey}
                label={`Seleccionar elemento de ${selectedLookupKey}`}
                onSelect={onSelectLookupItem}
              />
            </div>
          </div>
        </div>
      )}
    </>
  );
}
