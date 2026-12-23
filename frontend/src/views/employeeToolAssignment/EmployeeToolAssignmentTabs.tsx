import { Search, Plus, Printer, ClipboardList, Wrench, Layers, ShieldAlert, FileCheck2 } from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import type {
  ToolAssignmentTabType,
  ToolEquipmentAssignmentDto,
  ToolEquipmentItemDto,
  ToolEquipmentCategoryDto,
  VehicleAccessoryAuditRecordDto,
  ToolEquipmentAssignmentItemDto,
} from './employeeToolAssignmentTypes';

interface TabsProps {
  activeTab: ToolAssignmentTabType;
  setActiveTab: (tab: ToolAssignmentTabType) => void;
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  assignments: ToolEquipmentAssignmentDto[];
  assignmentColumns: VortexDataTableColumn<ToolEquipmentAssignmentDto>[];
  items: ToolEquipmentItemDto[];
  categories: ToolEquipmentCategoryDto[];
  audits: VehicleAccessoryAuditRecordDto[];
  auditColumns: VortexDataTableColumn<VehicleAccessoryAuditRecordDto>[];
  reportItemColumns: VortexDataTableColumn<ToolEquipmentAssignmentItemDto>[];
  onOpenNewAssignment: () => void;
  onOpenNewItem: () => void;
  onOpenNewCategory: () => void;
  onOpenNewAudit: () => void;
}

export function EmployeeToolAssignmentTabs({
  activeTab,
  setActiveTab,
  searchTerm,
  setSearchTerm,
  assignments,
  assignmentColumns,
  items,
  categories,
  audits,
  auditColumns,
  reportItemColumns,
  onOpenNewAssignment,
  onOpenNewItem,
  onOpenNewCategory,
  onOpenNewAudit,
}: TabsProps) {
  const { t } = useVortexI18n();
  const TABS = [
    { id: 'assignments', label: 'Resguardos y Responsivas Activas', icon: ClipboardList },
    { id: 'items', label: 'Catálogo de Herramientas y Dispositivos', icon: Wrench },
    { id: 'categories', label: 'Familias y Clasificación', icon: Layers },
    { id: 'audits', label: 'Auditorías e Inspecciones', icon: ShieldAlert },
    { id: 'report', label: 'Reporte Ejecutivo y Costeo Consolidado', icon: FileCheck2 },
  ];

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={TABS}
        activeTab={activeTab}
        onChangeTab={(tabId) => setActiveTab(tabId as ToolAssignmentTabType)}
      />

      {activeTab === 'assignments' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
            <div className="flex-1 max-w-md">
              <VortexInput
                placeholder={t('Buscar por folio, custodio, unidad o firma...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
                leadingIcon={Search}
              />
            </div>

            <VortexButton
              variant="primary"
              onClick={onOpenNewAssignment}
              icon={Plus}
            >
              Nueva Responsiva / Resguardo
            </VortexButton>
          </div>

          <VortexDataTable
            columns={assignmentColumns}
            data={assignments}
            emptyMessage="No se encontraron resguardos registrados para los filtros seleccionados."
          />
        </div>
      )}

      {activeTab === 'items' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div className="text-sm text-[var(--vtx-textMuted)]">
              Inventario de herramientas de taller, accesorios operativos, terminales de cómputo y telefonía móvil celular con SIM.
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={onOpenNewItem}
            >
              Alta de Herramienta / Dispositivo
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {items.map((item) => (
              <div key={item.id} className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-3">
                <div className="flex justify-between items-start">
                  <div>
                    <span className="text-xs font-mono px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] font-bold text-[var(--vtx-textSecondary)]">
                      {item.itemCode}
                    </span>
                    <h3 className="font-bold text-[var(--vtx-textPrimary)] mt-1">{item.name}</h3>
                    <p className="text-xs text-[var(--vtx-textMuted)]">{item.categoryName}</p>
                  </div>
                  <span
                    className={`px-2 py-1 text-xs font-semibold rounded-full ${
                      item.statusName === 'Disponible'
                        ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                        : item.statusName === 'Asignado'
                        ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
                        : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                    }`}
                  >
                    {item.statusName}
                  </span>
                </div>

                <div className="text-xs text-[var(--vtx-textSecondary)] space-y-1 bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
                  {item.brand && <div><span className="font-semibold">Marca / Modelo:</span> {item.brand} {item.model}</div>}
                  {item.serialNumber && <div><span className="font-semibold">No. Serie:</span> {item.serialNumber}</div>}
                  {item.imeiNumber && (
                    <div className="text-[var(--vtx-semanticCryoText)] font-mono">
                      <span className="font-semibold">IMEI MDM:</span> {item.imeiNumber}
                    </div>
                  )}
                  {item.simCardNumber && (
                    <div className="text-[var(--vtx-semanticCryoText)] font-mono">
                      <span className="font-semibold">SIM / Línea:</span> {item.phoneNumber || item.simCardNumber}
                    </div>
                  )}
                  <div><span className="font-semibold">Ubicación Almacén:</span> {item.warehouseLocation || 'N/A'}</div>
                </div>

                <div className="flex justify-between items-center text-sm pt-2 border-t border-[var(--vtx-borderDefault)]">
                  <div>
                    <span className="text-xs text-[var(--vtx-textMuted)]">Costo Reposición:</span>
                    <div className="font-bold text-[var(--vtx-textPrimary)]">
                      ${item.replacementCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </div>
                  </div>
                  <div className="text-right">
                    <span className="text-xs text-[var(--vtx-textMuted)]">Estado Físico:</span>
                    <div className="font-semibold text-[var(--vtx-textSecondary)]">{item.conditionName}</div>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'categories' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div className="text-sm text-[var(--vtx-textMuted)]">
              Clasificación canónica de herramientas y accesorios de resguardo patronal.
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={onOpenNewCategory}
            >
              Nueva Categoría
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {categories.map((cat) => (
              <div key={cat.id} className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-3">
                <div className="flex justify-between items-start">
                  <div>
                    <span className="text-xs font-mono font-bold text-[var(--vtx-semanticCryoText)]">{cat.code}</span>
                    <h3 className="font-bold text-[var(--vtx-textPrimary)] text-lg mt-0.5">{cat.name}</h3>
                  </div>
                  <span className="px-2 py-1 text-xs font-semibold rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
                    {cat.categoryTypeName}
                  </span>
                </div>
                <p className="text-xs text-[var(--vtx-textSecondary)]">{cat.description || 'Sin descripción detallada.'}</p>
                <div className="flex flex-wrap gap-2 pt-2 border-t border-[var(--vtx-borderDefault)] text-xs">
                  <span
                    className={`px-2 py-1 rounded font-medium ${
                      cat.requiresSerialNumber ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)]'
                    }`}
                  >
                    {cat.requiresSerialNumber ? '✓ Requiere No. Serie' : 'Sin Serie'}
                  </span>
                  <span
                    className={`px-2 py-1 rounded font-medium ${
                      cat.requiresNom068Inspection ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)]'
                    }`}
                  >
                    {cat.requiresNom068Inspection ? '✓ Inspección Periódica' : 'Inspección Interna'}
                  </span>
                  <span className="px-2 py-1 bg-[var(--vtx-bgElevated)] rounded text-[var(--vtx-textSecondary)] font-medium">
                    Frecuencia: {cat.inspectionFrequencyDays} días
                  </span>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'audits' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div className="text-sm text-[var(--vtx-textMuted)]">
              Checklist digital de seguridad física de tractocamión e inspecciones operativas.
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={onOpenNewAudit}
            >
              Nueva Auditoría Física de Cabina
            </VortexButton>
          </div>

          <VortexDataTable
            columns={auditColumns}
            data={audits}
            emptyText="No hay auditorías registradas en este período."
          />
        </div>
      )}

      {activeTab === 'report' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-6">
          <div className="flex justify-between items-center pb-4 border-b border-[var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">
                Reporte Consolidado de Herramientas y Accesorios Asignados
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Desglose analítico para contraloría, auditoría interna y deducción en nómina
              </p>
            </div>
            <VortexButton
              variant="secondary"
              icon={Printer}
              onClick={() => window.print()}
            >
              Exportar a PDF / Impresión
            </VortexButton>
          </div>

          <div className="space-y-4">
            {assignments.map((a) => (
              <div key={a.id} className="border border-[var(--vtx-borderDefault)] rounded-lg p-4 bg-[var(--vtx-bgElevated)] space-y-3">
                <div className="flex justify-between items-center">
                  <div>
                    <span className="font-bold text-[var(--vtx-semanticCryoText)] text-base">{a.folio}</span>
                    <span className="ml-3 text-sm font-semibold text-[var(--vtx-textPrimary)]">
                      
                      {t('Custodio:')} {a.responsibleSignerName || a.employeeFullName}
                    </span>
                    {a.unitPlateOrEco && (
                      <span className="ml-3 text-xs bg-[var(--vtx-bgSurface)] border px-2 py-0.5 rounded text-[var(--vtx-textSecondary)]">
                        
                        {t('Unidad:')} {a.unitPlateOrEco}
                      </span>
                    )}
                  </div>
                  <div className="font-bold text-[var(--vtx-textPrimary)] text-base">
                    Total: ${a.totalAssignedCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                </div>

                <VortexDataTable
                  columns={reportItemColumns}
                  data={a.details}
                  emptyText="Sin detalles de asignación"
                />
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}
