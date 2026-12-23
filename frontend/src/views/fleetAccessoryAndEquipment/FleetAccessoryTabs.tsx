import React from 'react';
import {
  Layers,
  Truck,
  ClipboardCheck,
  History,
  Grid,
  Search,
  Plus,
  ShieldCheck,
  CheckCircle2,
  AlertCircle,
} from 'lucide-react';
import {
  VehicleAccessoryAssignmentDto,
} from '../../types/modular-engine';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import { FleetAccessoryState } from './useFleetAccessoryState';
import { FleetAccessoryOperations } from './useFleetAccessoryOperations';
import {
  getCatalogColumns,
  getAssignmentsColumns,
  getInspectionsColumns,
  getTransfersColumns,
} from './fleetAccessoryColumns';

export interface FleetAccessoryTabsProps {
  state: FleetAccessoryState;
  operations: FleetAccessoryOperations;
  companyId: number;
}

const CATEGORY_OPTIONS = [
  { value: '', label: 'Todas las Categorías' },
  { value: 1, label: 'Tractocamión' },
  { value: 2, label: 'Caja / Remolque' },
  { value: 3, label: 'Cómputo Móvil' },
  { value: 4, label: 'Telefonía / Radio' },
  { value: 5, label: 'Seguridad Físico-Mecánica' },
  { value: 6, label: 'Herramientas Generales' },
];

const TARGET_FILTER_OPTIONS = [
  { value: '', label: 'Todos los Tipos' },
  { value: 1, label: 'Tractocamión' },
  { value: 2, label: 'Caja / Remolque' },
  { value: 3, label: 'Operador Custodio' },
  { value: 4, label: 'Empleado / Patio' },
];

export const FleetAccessoryTabs: React.FC<FleetAccessoryTabsProps> = ({
  state,
  operations,
  companyId,
}) => {
  const { t: vt } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    activeBrowserKey,
    setActiveBrowserKey,
    catalog,
    assignments,
    inspections,
    transfers,
    catalogSearch,
    setCatalogSearch,
    selectedCategory,
    setSelectedCategory,
    assignmentSearch,
    setAssignmentSearch,
    assignmentTargetFilter,
    setAssignmentTargetFilter,
    setShowCreateCatalogModal,
    setShowAssignModal,
    setNewAssignment,
    setSelectedAssignmentForTransfer,
    setTransferForm,
    setShowTransferModal,
    setSelectedAssignmentForReturn,
    setReturnForm,
    setShowReturnModal,
    setShowInspectionModal,
    setNewInspection,
    checkUnitId,
    setCheckUnitId,
    checkIsRefrigerated,
    setCheckIsRefrigerated,
    checkIsHazardous,
    setCheckIsHazardous,
    checkIsCrossBorder,
    setCheckIsCrossBorder,
    dispatchResult,
    checkingDispatch,
  } = state;

  const { handleRunDispatchCheck } = operations;

  const handleOpenTransfer = (item: VehicleAccessoryAssignmentDto) => {
    setSelectedAssignmentForTransfer(item);
    setTransferForm((prev) => ({
      ...prev,
      assignmentId: item.id,
      newTargetType: item.targetType,
    }));
    setShowTransferModal(true);
  };

  const handleOpenReturn = (item: VehicleAccessoryAssignmentDto) => {
    setSelectedAssignmentForReturn(item);
    setReturnForm((prev) => ({
      ...prev,
      assignmentId: item.id,
    }));
    setShowReturnModal(true);
  };

  const catalogColumns = getCatalogColumns();
  const assignmentsColumns = getAssignmentsColumns(handleOpenTransfer, handleOpenReturn);
  const inspectionsColumns = getInspectionsColumns();
  const transfersColumns = getTransfersColumns();

  const filteredCatalog = catalog.filter((a) => {
    const matchSearch = !catalogSearch || a.code.toLowerCase().includes(catalogSearch.toLowerCase()) || a.name.toLowerCase().includes(catalogSearch.toLowerCase());
    return matchSearch && (selectedCategory === undefined || a.category === selectedCategory);
  });

  const filteredAssignments = assignments.filter((a) => {
    const matchSearch = !assignmentSearch || a.folio.toLowerCase().includes(assignmentSearch.toLowerCase()) || a.vehicleEcoNumber.toLowerCase().includes(assignmentSearch.toLowerCase()) || a.serialNumber.toLowerCase().includes(assignmentSearch.toLowerCase()) || a.accessoryName.toLowerCase().includes(assignmentSearch.toLowerCase());
    return matchSearch && (assignmentTargetFilter === undefined || a.targetType === assignmentTargetFilter);
  });

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={[
          { id: 'catalog', label: 'Catálogo de Accesorios', icon: Layers },
          { id: 'assignments', label: 'Asignaciones & Resguardos', icon: Truck },
          { id: 'inspections', label: 'Inspección Físico-Mecánica & Despacho', icon: ClipboardCheck },
          { id: 'transfers', label: 'Bitácora de Movimientos', icon: History },
          { id: 'browsers', label: 'Navegadores Dinámicos & Reportes', icon: Grid },
        ]}
        activeTab={activeTab}
        onChangeTab={(t) => setActiveTab(t as any)}
      />

      {activeTab === 'catalog' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-4">
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="sm:w-64">
                <VortexInput
                  placeholder={vt('Buscar por clave o nombre...')}
                  value={catalogSearch}
                  onChange={(val) => setCatalogSearch(val)}
                  leadingIcon={Search}
                />
              </div>

              <VortexSelect
                value={selectedCategory ?? ''}
                onChange={(val) => setSelectedCategory(val ? Number(val) : undefined)}
                options={CATEGORY_OPTIONS}
              />
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowCreateCatalogModal(true)}
            >
              Nuevo Accesorio
            </VortexButton>
          </div>

          <VortexDataTable
            columns={catalogColumns}
            data={filteredCatalog}
            emptyMessage="No se encontraron accesorios registrados en el catálogo maestro."
          />
        </div>
      )}

      {activeTab === 'assignments' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-4">
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="sm:w-64">
                <VortexInput
                  placeholder={vt('Buscar por eco, serie, folio...')}
                  value={assignmentSearch}
                  onChange={(val) => setAssignmentSearch(val)}
                  leadingIcon={Search}
                />
              </div>

              <VortexSelect
                value={assignmentTargetFilter ?? ''}
                onChange={(val) => setAssignmentTargetFilter(val ? Number(val) : undefined)}
                options={TARGET_FILTER_OPTIONS}
              />
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => {
                if (catalog.length > 0) {
                  setNewAssignment((prev) => ({ ...prev, accessoryId: catalog[0].id }));
                }
                setShowAssignModal(true);
              }}
            >
              Asignar Equipamiento
            </VortexButton>
          </div>

          <VortexDataTable
            columns={assignmentsColumns}
            data={filteredAssignments}
            emptyMessage="No hay resguardos de accesorios activos registrados."
          />
        </div>
      )}

      {activeTab === 'inspections' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
            <div className="flex items-center gap-3 pb-3 border-b border-[var(--vtx-borderDefault)]">
              <ShieldCheck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">
                  Simulador y Verificación de Cumplimiento Pre-Despacho
                </h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Ejecuta las reglas de validación de equipamiento de la política operativa activa.
                </p>
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-5 gap-4 items-end">
              <div>
                <VortexInput
                  label="ID Unidad Vehicular"
                  type="number"
                  value={checkUnitId}
                  onChange={(val) => setCheckUnitId(Number(val))}
                />
              </div>

              <div className="flex items-center pb-2">
                <VortexCheckbox
                  label="Carga Refrigerada"
                  checked={checkIsRefrigerated}
                  onChange={(c) => setCheckIsRefrigerated(c)}
                />
              </div>

              <div className="flex items-center pb-2">
                <VortexCheckbox
                  label="Materiales Peligrosos"
                  checked={checkIsHazardous}
                  onChange={(c) => setCheckIsHazardous(c)}
                />
              </div>

              <div className="flex items-center pb-2">
                <VortexCheckbox
                  label="Cruce Seguridad / Fronterizo"
                  checked={checkIsCrossBorder}
                  onChange={(c) => setCheckIsCrossBorder(c)}
                />
              </div>

              <VortexButton
                variant="primary"
                size="sm"
                icon={ShieldCheck}
                onClick={handleRunDispatchCheck}
                disabled={checkingDispatch}
              >
                {checkingDispatch ? 'Validando...' : 'Verificar Despacho'}
              </VortexButton>
            </div>

            {dispatchResult && (
              <div
                className={`p-4 rounded-xl border flex items-start gap-3 mt-4 ${
                  dispatchResult.isAllowed
                    ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                    : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
                }`}
              >
                {dispatchResult.isAllowed ? (
                  <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)] flex-shrink-0 mt-0.5" />
                ) : (
                  <AlertCircle className="w-5 h-5 text-[var(--vtx-semanticCritText)] flex-shrink-0 mt-0.5" />
                )}
                <div>
                  <h4 className="text-xs font-bold uppercase tracking-wide">
                    {dispatchResult.isAllowed ? 'DESPACHO AUTORIZADO' : 'DESPACHO BLOQUEADO POR POLÍTICA'}
                  </h4>
                  <p className="text-xs mt-1">{dispatchResult.reason}</p>
                  {dispatchResult.missingMandatoryAccessories.length > 0 && (
                    <ul className="list-disc list-inside text-xs mt-2 space-y-1">
                      {dispatchResult.missingMandatoryAccessories.map((m, idx) => (
                        <li key={idx} className="font-semibold">{m}</li>
                      ))}
                    </ul>
                  )}
                </div>
              </div>
            )}
          </div>

          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Bitácora de Inspecciones Pre-Viaje & Físico-Mecánica</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Dictámenes y actas de verificación de equipo físico instalado</p>
              </div>

              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => {
                  if (catalog.length > 0) {
                    setNewInspection((prev) => ({ ...prev, accessoryId: catalog[0].id }));
                  }
                  setShowInspectionModal(true);
                }}
              >
                Registrar Inspección
              </VortexButton>
            </div>

            <VortexDataTable
              columns={inspectionsColumns}
              data={inspections}
              emptyMessage="No hay inspecciones normativas registradas."
            />
          </div>
        </div>
      )}

      {activeTab === 'transfers' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
          <div>
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Bitácora Histórica de Altas, Bajas y Traspasos</h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">Trazabilidad patrimonial inmutable de movimientos entre unidades vehiculares</p>
          </div>

          <VortexDataTable
            columns={transfersColumns}
            data={transfers}
            emptyMessage="No hay movimientos históricos registrados."
          />
        </div>
      )}

      {activeTab === 'browsers' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-4 pb-4 border-b border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Consultas Dinámicas y Exportación Oficial de Inventario</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Consultas tabulares interactivas con filtros avanzados y exportación a Excel.</p>
            </div>

            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--vtx-textMuted)] font-medium">Reporte:</span>
              <VortexSelect
                value={activeBrowserKey}
                onChange={(val) => setActiveBrowserKey(val)}
                options={[
                  { value: 'brw-asignacion-accesorios-herramientas', label: 'Resguardo y Asignación de Accesorios y Herramientas' },
                  { value: 'brw-asignacion-accesorios-reporte', label: 'Reporte Ejecutivo de Inventario Físico' },
                  { value: 'brw-historico-accesorios', label: 'Bitácora Histórica de Altas, Bajas y Traspasos' },
                ]}
              />
            </div>
          </div>

          <DynamicBrowserGrid browserKey={activeBrowserKey} companyId={companyId} />
        </div>
      )}
    </div>
  );
};
