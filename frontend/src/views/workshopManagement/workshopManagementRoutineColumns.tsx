import {
  VortexDataTableColumn,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  MaintenanceRoutinePlanDto,
  WorkshopStandardTaskDto,
} from './workshopManagementTypes';

export function getRoutineColumns(): VortexDataTableColumn<MaintenanceRoutinePlanDto>[] {
  return [
    {
      id: 'routineCode',
      header: 'Código',
      accessor: 'routineCode',
      render: (r: MaintenanceRoutinePlanDto) => <span className="font-bold text-[var(--vtx-textPrimary)]">{r.routineCode}</span>,
    },
    {
      id: 'routineName',
      header: 'Nombre de Rutina',
      accessor: 'routineName',
      render: (r: MaintenanceRoutinePlanDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{r.routineName}</span>,
    },
    {
      id: 'vehicleTargetType',
      header: 'Tipo Vehículo',
      render: (r: MaintenanceRoutinePlanDto) => (
        <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] text-xs font-semibold">
          {r.vehicleTargetType}
        </span>
      ),
    },
    {
      id: 'frequencyKm',
      header: 'Frecuencia Km',
      render: (r: MaintenanceRoutinePlanDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{r.everyKilometers.toLocaleString()} km</span>,
    },
    {
      id: 'hoursDays',
      header: 'Horas / Días',
      render: (r: MaintenanceRoutinePlanDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {r.everyEngineHours > 0 ? `${r.everyEngineHours} hrs` : `${r.everyDays} días`}
        </span>
      ),
    },
    {
      id: 'warnings',
      header: '1er / 2do Aviso',
      render: (r: MaintenanceRoutinePlanDto) => (
        <span className="text-[var(--vtx-textMuted)]">
          {r.warningNoticeKm1.toLocaleString()} / {r.warningNoticeKm2.toLocaleString()} km
        </span>
      ),
    },
    {
      id: 'standardCost',
      header: 'Costo Estándar',
      render: (r: MaintenanceRoutinePlanDto) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          ${r.estimatedStandardCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'duration',
      header: 'Duración Est.',
      render: (r: MaintenanceRoutinePlanDto) => <span className="text-[var(--vtx-textSecondary)]">{r.estimatedDurationMinutes} min</span>,
    },
    {
      id: 'blocks',
      header: 'Bloqueo',
      render: (r: MaintenanceRoutinePlanDto) => (
        <VortexStatusBadge
          status={r.blocksVehicleOnOverdue ? 'danger' : 'warning'}
          labelOverride={r.blocksVehicleOnOverdue ? 'Bloqueo Activo' : 'Solo Alerta'}
        />
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: () => <VortexStatusBadge status="success" labelOverride="Activa" />,
    },
  ];
}

export function getTaskColumns(): VortexDataTableColumn<WorkshopStandardTaskDto>[] {
  return [
    {
      id: 'taskCode',
      header: 'Código',
      accessor: 'taskCode',
      render: (t: WorkshopStandardTaskDto) => <span className="font-bold text-[var(--vtx-textPrimary)]">{t.taskCode}</span>,
    },
    {
      id: 'taskName',
      header: 'Nombre de la Tarea',
      accessor: 'taskName',
      render: (t: WorkshopStandardTaskDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{t.taskName}</span>,
    },
    {
      id: 'specialty',
      header: 'Especialidad',
      render: (t: WorkshopStandardTaskDto) => (
        <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] text-xs font-semibold">
          {t.specialtyCategory}
        </span>
      ),
    },
    {
      id: 'standardMinutes',
      header: 'Tiempo Estándar',
      render: (t: WorkshopStandardTaskDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{t.standardMinutes} min</span>,
    },
    {
      id: 'laborRate',
      header: 'Tarifa M.O. / Hora',
      render: (t: WorkshopStandardTaskDto) => (
        <span className="font-medium text-[var(--vtx-textSecondary)]">
          ${t.standardLaborRatePerHour.toLocaleString('es-MX', { minimumFractionDigits: 2 })} / h
        </span>
      ),
    },
    {
      id: 'requiresParts',
      header: 'Refacciones Requeridas',
      render: (t: WorkshopStandardTaskDto) => (
        t.requiresSpareParts ? (
          <span className="text-[var(--vtx-semanticWarnText)] font-semibold">Sí (Matriz Almacén)</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">Solo M.O.</span>
        )
      ),
    },
    {
      id: 'security',
      header: 'Seguridad',
      render: (t: WorkshopStandardTaskDto) => (
        t.isMandatorySecurityPoint ? (
          <VortexStatusBadge status="danger" labelOverride="Punto Crítico" />
        ) : (
          <span className="text-[var(--vtx-textMuted)]">-</span>
        )
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: () => <VortexStatusBadge status="success" labelOverride="Activa" />,
    },
  ];
}
