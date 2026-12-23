import React from 'react';
import {
  ClipboardList,
  Scale,
  FileWarning,
  Users,
  Calendar,
  Search,
  Plus,
  UserCheck
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import { DriverShiftState } from './useDriverShiftState';
import {
  getDailyColumns,
  getRestColumns,
  getAbsenceColumns,
  getCellAssignmentColumns,
  getScheduleColumns
} from './driverShiftColumns';

interface DriverShiftTabsProps {
  companyId: number;
  state: DriverShiftState;
  onSelectCell: (cell: any) => void;
}

export const DriverShiftTabs: React.FC<DriverShiftTabsProps> = ({
  companyId,
  state,
  onSelectCell
}) => {
  const { t } = useVortexI18n();
  const tabsConfig = [
    { id: 'availability', label: 'Disponibilidad Diaria', icon: ClipboardList, badge: state.dailyRecords.length },
    { id: 'rest-cycles', label: 'Descansos Horas de Servicio / DOT HOS', icon: Scale, badge: state.restCycles.length },
    { id: 'absences', label: 'Incidencias e Incapacidades', icon: FileWarning, badge: state.absences.length },
    { id: 'cells', label: 'Células Operativas', icon: Users, badge: state.cells.length },
    { id: 'schedules', label: 'Roles Semanales de Turnos', icon: Calendar, badge: state.schedules.length },
    { id: 'browsers', label: 'Consultas & Selectores', icon: Search }
  ];

  const dailyColumns = getDailyColumns();
  const restColumns = getRestColumns();
  const absenceColumns = getAbsenceColumns((a) => {
    state.setSelectedAbsenceForApproval(a);
    state.setShowApproveAbsenceModal(true);
  });
  const cellAssignmentColumns = getCellAssignmentColumns();
  const scheduleColumns = getScheduleColumns();

  return (
    <>
      <div className="mb-6">
        <VortexTabs
          tabs={tabsConfig}
          activeTab={state.activeTab}
          onChangeTab={(id) => state.setActiveTab(id as any)}
        />
      </div>

      {state.activeTab === 'availability' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-[color:var(--vtx-bgElevated)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)]">
            <div className="flex flex-wrap items-center gap-3">
              <div className="w-64">
                <VortexInput
                  placeholder={t('Buscar por operador, nómina o tracto...')}
                  value={state.searchFilter}
                  onChange={state.setSearchFilter}
                />
              </div>
              <div className="w-56">
                <VortexSelect
                  value={state.statusFilter}
                  onChange={state.setStatusFilter}
                  options={[
                    { value: '', label: 'Todos los Estatus' },
                    { value: 'DISPONIBLE', label: 'DISPONIBLE' },
                    { value: 'EN_TRANSITO', label: 'EN_TRANSITO' },
                    { value: 'DESCANSO_PROGRAMADO', label: 'DESCANSO_PROGRAMADO' },
                    { value: 'INCAPACIDAD_MEDICA', label: 'INCAPACIDAD_MEDICA' },
                    { value: 'PERMISO_ESPECIAL', label: 'PERMISO_ESPECIAL' },
                    { value: 'GUARDIA_POSTURERO', label: 'GUARDIA_POSTURERO' }
                  ]}
                />
              </div>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowDailyModal(true)}
            >
              Registrar Disponibilidad Diaria
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.filteredDailyRecords}
            columns={dailyColumns}
            emptyMessage="No hay registros de disponibilidad que coincidan con los filtros."
          />
        </div>
      )}

      {state.activeTab === 'rest-cycles' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-[color:var(--vtx-bgElevated)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Auditoría de Bitácora y Jornadas de Conducción</h2>
              <p className="text-xs text-[color:var(--vtx-textMuted)]">
                Límites configurados conforme a la normativa activa de prevención de fatiga (Horas de Servicio-SCT / Regulación Vial HOS)
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Scale}
              onClick={() => state.setShowRestModal(true)}
            >
              Evaluar Jornada y Descanso
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.restCycles}
            columns={restColumns}
            emptyMessage="No hay registros de bitácora de descanso evaluados."
          />
        </div>
      )}

      {state.activeTab === 'absences' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-[color:var(--vtx-bgElevated)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Solicitudes de Ausencia, Permisos e Incapacidades Médicas</h2>
              <p className="text-xs text-[color:var(--vtx-textMuted)]">
                Control de avisos previos, incapacidades oficiales IMSS y licencias con o sin goce de sueldo
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowAbsenceModal(true)}
            >
              Registrar Incidencia / Ausencia
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.absences}
            columns={absenceColumns}
            emptyMessage="No hay incidencias de ausencia registradas."
          />
        </div>
      )}

      {state.activeTab === 'cells' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-[color:var(--vtx-bgElevated)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Células Operativas y Distribución de Flota</h2>
              <p className="text-xs text-[color:var(--vtx-textMuted)]">
                Organización de operadores por rutas, zonas geográficas y retenes de contingencia
              </p>
            </div>
            <div className="flex gap-2">
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => state.setShowCellModal(true)}
              >
                Nueva Célula
              </VortexButton>
              {state.selectedCell && (
                <VortexButton
                  variant="cryo"
                  icon={UserCheck}
                  onClick={() => {
                    state.setAssignForm(prev => ({ ...prev, operationalWorkCellId: state.selectedCell!.id }));
                    state.setShowAssignDriverModal(true);
                  }}
                >
                  Asignar Conductor
                </VortexButton>
              )}
            </div>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            <div className="space-y-3">
              <h3 className="text-xs font-bold uppercase text-[color:var(--vtx-textMuted)] tracking-wider">Células Registradas</h3>
              {state.cells.map(c => (
                <div
                  key={c.id}
                  onClick={() => onSelectCell(c)}
                  className={`p-4 rounded-xl border cursor-pointer transition-all ${
                    state.selectedCell?.id === c.id
                      ? 'bg-[color:var(--vtx-semanticCryoBg)] border-[color:var(--vtx-semanticCryoBorder)] text-[var(--vtx-textPrimary)] shadow-lg'
                      : 'bg-[color:var(--vtx-bgElevated)] border-[color:var(--vtx-borderDefault)] text-[color:var(--vtx-textPrimary)] hover:bg-[color:var(--vtx-bgElevated)]'
                  }`}
                >
                  <div className="flex justify-between items-start mb-2">
                    <span className="font-mono text-xs font-bold text-[color:var(--vtx-semanticCryoText)]">{c.cellCode}</span>
                    <span className="text-[10px] px-2 py-0.5 rounded-full bg-[color:var(--vtx-bgElevated)] font-semibold text-[color:var(--vtx-textPrimary)]">
                      Capacidad: {c.assignedDriversCount} / {c.targetDriversCapacity}
                    </span>
                  </div>
                  <h4 className="font-bold text-sm text-[var(--vtx-textPrimary)] mb-1">{c.cellName}</h4>
                  <p className="text-xs text-[color:var(--vtx-textMuted)]">Supervisor: <span className="text-[color:var(--vtx-textPrimary)]">{c.supervisorName}</span></p>
                  <p className="text-xs text-[color:var(--vtx-textMuted)] mt-1">Zona: <span className="text-[color:var(--vtx-textPrimary)]">{c.primaryOperatingZone}</span></p>
                </div>
              ))}
            </div>

            <div className="lg:col-span-2 space-y-3">
              <div className="flex justify-between items-center">
                <h3 className="text-xs font-bold uppercase text-[color:var(--vtx-textMuted)] tracking-wider">
                  Integrantes Asignados: <span className="text-[color:var(--vtx-semanticCryoText)]">{state.selectedCell?.cellName || 'Ninguna seleccionada'}</span>
                </h3>
                <span className="text-xs text-[color:var(--vtx-textMuted)]">Total: {state.cellAssignments.length}</span>
              </div>

              <VortexDataTable
                data={state.cellAssignments}
                columns={cellAssignmentColumns}
                emptyMessage="No hay conductores asignados a esta célula operativa."
              />
            </div>
          </div>
        </div>
      )}

      {state.activeTab === 'schedules' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-[color:var(--vtx-bgElevated)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Programación de Turnos y Roles Semanales</h2>
              <p className="text-xs text-[color:var(--vtx-textMuted)]">
                Planificación preventiva de jornadas para evitar horas extraordinarias y garantizar descansos
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowScheduleModal(true)}
            >
              Programar Rol Semanal
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.schedules}
            columns={scheduleColumns}
            emptyMessage="No hay roles semanales programados."
          />
        </div>
      )}

      {state.activeTab === 'browsers' && (
        <div className="space-y-6">
          <div className="bg-[color:var(--vtx-bgElevated)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)]">
            <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2">Consultas Tabulares de Disponibilidad y Operadores</h2>
            <p className="text-xs text-[color:var(--vtx-textMuted)] mb-4">
              Monitoreo interactivo de unidades, tractocamiones y registros de incidencias con filtros y exportación.
            </p>

            <div className="flex flex-wrap gap-2 mb-4">
              {[
                { key: 'browser-disponibilidad-unidades', label: 'Disponibilidad de Unidades' },
                { key: 'browser-disponibilidad-tractos', label: 'Disponibilidad de Tractocamiones' },
                { key: 'browser-resumen-incidencias-operadores', label: 'Resumen de Incidencias de Operadores' }
              ].map(b => (
                <VortexButton
                  key={b.key}
                  variant={state.activeBrowserKey === b.key ? 'primary' : 'secondary'}
                  size="xs"
                  onClick={() => state.setActiveBrowserKey(b.key)}
                >
                  {b.label}
                </VortexButton>
              ))}
            </div>

            <DynamicBrowserGrid browserKey={state.activeBrowserKey} companyId={companyId} />
          </div>

          <div className="bg-[color:var(--vtx-bgElevated)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)]">
            <h3 className="text-xs font-bold uppercase text-[color:var(--vtx-textMuted)] tracking-wider mb-3">
              Buscadores Rápidos de Disponibilidad y Operadores
            </h3>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label className="text-xs text-[color:var(--vtx-textMuted)] block mb-1">Cajas Disponibles</label>
                <LookupPicker lookupKey="cajas-disponibilidad-lookup" onSelect={() => {}} placeholder={t('Buscar caja disponible...')} />
              </div>
              <div>
                <label className="text-xs text-[color:var(--vtx-textMuted)] block mb-1">Células Operativas</label>
                <LookupPicker lookupKey="celulas-operativas-lookup" onSelect={() => {}} placeholder={t('Buscar célula operativa...')} />
              </div>
              <div>
                <label className="text-xs text-[color:var(--vtx-textMuted)] block mb-1">Tipos de Ausencia</label>
                <LookupPicker lookupKey="incidencias-tipo-ausencia-lookup" onSelect={() => {}} placeholder={t('Buscar tipo de ausencia...')} />
              </div>
              <div>
                <label className="text-xs text-[color:var(--vtx-textMuted)] block mb-1">Horarios por Usuario</label>
                <LookupPicker lookupKey="horarios-por-usuario-lookup" onSelect={() => {}} placeholder={t('Buscar turnos / horarios...')} />
              </div>
              <div>
                <label className="text-xs text-[color:var(--vtx-textMuted)] block mb-1">Operadores Team</label>
                <LookupPicker lookupKey="operadores-team-lookup" onSelect={() => {}} placeholder={t('Buscar conductor pareja...')} />
              </div>
              <div>
                <label className="text-xs text-[color:var(--vtx-textMuted)] block mb-1">Clasificación de Operador</label>
                <LookupPicker lookupKey="clasificacion-operador-lookup" onSelect={() => {}} placeholder={t('Buscar clasificación...')} />
              </div>
            </div>
          </div>
        </div>
      )}
    </>
  );
};
