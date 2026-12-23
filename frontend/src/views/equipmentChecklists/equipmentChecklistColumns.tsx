import { UserCheck, Check, ArrowRight } from 'lucide-react';
import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge
} from '../../components/vortex';
import {
  EquipmentChecklistExecutionDto,
  EquipmentActionPlanDto,
  WorkshopTaskMasterDto,
  ScheduledTaskAssignmentDto,
  WorkshopToolItemDto,
  YardContainerInventoryDto,
  ServiceRequestTicketDto
} from './equipmentChecklistTypes';

export function getExecutionsColumns(
  setSelectedExecution: (ex: EquipmentChecklistExecutionDto) => void,
  setShowApproveModal: (show: boolean) => void
): VortexDataTableColumn<EquipmentChecklistExecutionDto>[] {
  return [
    { key: 'folio', header: 'Folio', render: (ex) => <span className="font-semibold">{ex.folio}</span> },
    { key: 'equipmentEconomicNumber', header: 'Unidad / Equipo', render: (ex) => <span className="font-mono text-xs">{ex.equipmentEconomicNumber}</span> },
    { key: 'equipmentType', header: 'Tipo', render: (ex) => <span className="text-xs">{ex.equipmentType}</span> },
    { key: 'inspectorName', header: 'Inspector', render: (ex) => <span>{ex.inspectorName}</span> },
    { key: 'locationYardOrBase', header: 'Ubicación', render: (ex) => <span className="text-xs text-[var(--vtx-textSecondary)]">{ex.locationYardOrBase}</span> },
    {
      key: 'scorePercentage',
      header: 'Puntuación',
      render: (ex) => (
        <span className={`font-semibold ${ex.scorePercentage >= 90 ? 'text-[var(--vtx-semanticOkText)]' : ex.scorePercentage >= 70 ? 'text-[var(--vtx-semanticWarnText)]' : 'text-[var(--vtx-semanticCritText)]'}`}>
          {ex.scorePercentage}%
        </span>
      )
    },
    {
      key: 'totalDefectsFound',
      header: 'Defectos',
      render: (ex) => ex.totalDefectsFound > 0 ? (
        <span className="inline-flex items-center text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
          {ex.totalDefectsFound} defecto(s)
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium">0 defectos</span>
      )
    },
    {
      key: 'status',
      header: 'Estado',
      render: (ex) => (
        <VortexStatusBadge
          status={
            ex.status === 'APPROVED' ? 'ACTIVE' :
            ex.status === 'DEFECTS_DETECTED' ? 'SUSPENDED' :
            ex.status === 'REJECTED' ? 'INACTIVE' : 'PENDING'
          }
          labelOverride={
            ex.status === 'APPROVED' ? 'Aprobado' :
            ex.status === 'DEFECTS_DETECTED' ? 'Con Defectos' :
            ex.status === 'REJECTED' ? 'Rechazado' : 'Pendiente Firma'
          }
        />
      )
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (ex) => ex.status !== 'APPROVED' ? (
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={() => {
            setSelectedExecution(ex);
            setShowApproveModal(true);
          }}
        >
          <UserCheck className="w-3.5 h-3.5 mr-1" /> Aprobar
        </VortexButton>
      ) : null
    }
  ];
}

export function getActionPlansColumns(
  setSelectedActionPlan: (ap: EquipmentActionPlanDto) => void,
  setShowResolvePlanModal: (show: boolean) => void
): VortexDataTableColumn<EquipmentActionPlanDto>[] {
  return [
    { key: 'folio', header: 'Folio', render: (ap) => <span className="font-semibold">{ap.folio}</span> },
    { key: 'equipmentEconomicNumber', header: 'Unidad', render: (ap) => <span className="font-mono text-xs">{ap.equipmentEconomicNumber}</span> },
    {
      key: 'severity',
      header: 'Severidad',
      render: (ap) => (
        <span className={`text-xs font-semibold px-2 py-0.5 rounded ${
          ap.severity === 'CRITICAL' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' :
          ap.severity === 'HIGH' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' :
          'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
        }`}>
          {ap.severity}
        </span>
      )
    },
    { key: 'rootCause', header: 'Causa Raíz', render: (ap) => <span className="text-xs max-w-xs truncate">{ap.rootCause}</span> },
    { key: 'correctiveAction', header: 'Acción Correctiva', render: (ap) => <span className="text-xs max-w-xs truncate">{ap.correctiveAction}</span> },
    { key: 'assignedToTechnician', header: 'Responsable', render: (ap) => <span className="text-xs">{ap.assignedToTechnician}</span> },
    {
      key: 'targetCompletionDateUtc',
      header: 'Fecha Límite',
      render: (ap) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(ap.targetCompletionDateUtc).toLocaleDateString()}</span>
    },
    {
      key: 'status',
      header: 'Estado',
      render: (ap) => (
        <VortexStatusBadge
          status={ap.status === 'RESOLVED' ? 'ACTIVE' : ap.status === 'IN_PROGRESS' ? 'PENDING' : 'SUSPENDED'}
          labelOverride={ap.status === 'RESOLVED' ? 'Resuelto' : ap.status === 'IN_PROGRESS' ? 'En Proceso' : 'Abierto'}
        />
      )
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (ap) => ap.status !== 'RESOLVED' ? (
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={() => {
            setSelectedActionPlan(ap);
            setShowResolvePlanModal(true);
          }}
        >
          <Check className="w-3.5 h-3.5 mr-1" /> Concluir
        </VortexButton>
      ) : null
    }
  ];
}

export const taskMastersColumns: VortexDataTableColumn<WorkshopTaskMasterDto>[] = [
  { key: 'taskCode', header: 'Código', render: (tm) => <span className="font-semibold font-mono text-xs">{tm.taskCode}</span> },
  { key: 'name', header: 'Tarea', render: (tm) => <span className="font-medium">{tm.name}</span> },
  { key: 'targetEquipmentType', header: 'Tipo de Equipo', render: (tm) => <span className="text-xs">{tm.targetEquipmentType}</span> },
  { key: 'standardHours', header: 'Horas Estándar', render: (tm) => <span className="text-xs">{tm.standardHours} hrs</span> },
  { key: 'estimatedLaborCostMxn', header: 'Costo Labor MXN', render: (tm) => <span className="font-mono text-xs">${tm.estimatedLaborCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span> },
  {
    key: 'requiresCertification',
    header: 'Certificación',
    render: (tm) => tm.requiresCertification ? (
      <span className="text-[var(--vtx-semanticWarnText)] font-semibold">Requerida</span>
    ) : (
      <span className="text-[var(--vtx-textSecondary)]">General</span>
    )
  },
  {
    key: 'blocksVehicleDispatch',
    header: 'Bloquea Despacho',
    render: (tm) => tm.blocksVehicleDispatch ? (
      <span className="text-[var(--vtx-semanticCritText)] font-semibold">Bloqueante</span>
    ) : (
      <span className="text-[var(--vtx-semanticOkText)]">No bloqueante</span>
    )
  },
  {
    key: 'status',
    header: 'Estado',
    render: (tm) => (
      <VortexStatusBadge
        status={tm.isActive ? 'ACTIVE' : 'INACTIVE'}
        labelOverride={tm.isActive ? 'Activa' : 'Inactiva'}
      />
    )
  }
];

export const scheduledTasksColumns: VortexDataTableColumn<ScheduledTaskAssignmentDto>[] = [
  { key: 'assignmentFolio', header: 'Folio', render: (st) => <span className="font-semibold font-mono text-xs">{st.assignmentFolio}</span> },
  { key: 'equipmentEconomicNumber', header: 'Unidad', render: (st) => <span className="font-mono text-xs">{st.equipmentEconomicNumber}</span> },
  { key: 'assignedTechnician', header: 'Técnico', render: (st) => <span className="font-medium">{st.assignedTechnician}</span> },
  {
    key: 'scheduledDateUtc',
    header: 'Fecha Programada',
    render: (st) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(st.scheduledDateUtc).toLocaleDateString()}</span>
  },
  { key: 'technicianNotes', header: 'Notas', render: (st) => <span className="text-xs max-w-xs truncate">{st.technicianNotes}</span> },
  {
    key: 'status',
    header: 'Estado',
    render: (st) => (
      <VortexStatusBadge
        status={st.status === 'COMPLETED' ? 'ACTIVE' : st.status === 'IN_PROGRESS' ? 'PENDING' : 'SUSPENDED'}
        labelOverride={st.status === 'COMPLETED' ? 'Completada' : st.status === 'IN_PROGRESS' ? 'En Proceso' : 'Programada'}
      />
    )
  }
];

export function getToolsColumns(
  setSelectedTool: (t: WorkshopToolItemDto) => void,
  setShowAssignToolModal: (show: boolean) => void,
  setShowReturnToolModal: (show: boolean) => void
): VortexDataTableColumn<WorkshopToolItemDto>[] {
  return [
    { key: 'toolCode', header: 'Código', render: (t) => <span className="font-semibold font-mono text-xs">{t.toolCode}</span> },
    { key: 'name', header: 'Herramienta', render: (t) => <span className="font-medium">{t.name}</span> },
    { key: 'brand', header: 'Marca / Modelo', render: (t) => <span className="text-xs">{t.brand} {t.model}</span> },
    { key: 'serialNumber', header: 'Serie', render: (t) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{t.serialNumber}</span> },
    { key: 'currentLocationOrBay', header: 'Ubicación / Bahía', render: (t) => <span className="text-xs">{t.currentLocationOrBay}</span> },
    {
      key: 'requiresCalibration',
      header: 'Calibración',
      render: (t) => t.requiresCalibration ? (
        <span className="text-[var(--vtx-semanticOkText)] font-medium">Vigente</span>
      ) : (
        <span className="text-[var(--vtx-textSecondary)]">No aplica</span>
      )
    },
    {
      key: 'status',
      header: 'Estado',
      render: (t) => (
        <VortexStatusBadge
          status={t.status === 'AVAILABLE' ? 'ACTIVE' : t.status === 'ASSIGNED' ? 'PENDING' : 'INACTIVE'}
          labelOverride={t.status === 'AVAILABLE' ? 'Disponible' : t.status === 'ASSIGNED' ? 'Asignada' : 'En Calibración'}
        />
      )
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (t) => (
        <div className="flex justify-end gap-1">
          {t.status === 'AVAILABLE' && (
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => {
                setSelectedTool(t);
                setShowAssignToolModal(true);
              }}
            >
              <ArrowRight className="w-3.5 h-3.5 mr-1" /> Entregar
            </VortexButton>
          )}
          {t.status === 'ASSIGNED' && (
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => {
                setSelectedTool(t);
                setShowReturnToolModal(true);
              }}
            >
              <Check className="w-3.5 h-3.5 mr-1" /> Devolver
            </VortexButton>
          )}
        </div>
      )
    }
  ];
}

export const containersColumns: VortexDataTableColumn<YardContainerInventoryDto>[] = [
  { key: 'containerNumber', header: 'No. Contenedor', render: (c) => <span className="font-semibold font-mono text-xs">{c.containerNumber}</span> },
  { key: 'containerType', header: 'Tipo', render: (c) => <span className="text-xs">{c.containerType}</span> },
  { key: 'shippingLineOwner', header: 'Naviera', render: (c) => <span className="font-medium">{c.shippingLineOwner}</span> },
  { key: 'entryCondition', header: 'Condición', render: (c) => <span className="text-xs">{c.entryCondition}</span> },
  {
    key: 'hasStructuralDamage',
    header: 'Daño Estructural',
    render: (c) => c.hasStructuralDamage ? (
      <span className="text-[var(--vtx-semanticCritText)] font-semibold">Con Daño: {c.damageDescription}</span>
    ) : (
      <span className="text-[var(--vtx-semanticOkText)] font-medium">Sin daños</span>
    )
  },
  { key: 'yardBayLocation', header: 'Ubicación Patio', render: (c) => <span className="font-mono text-xs">{c.yardBayLocation}</span> },
  {
    key: 'status',
    header: 'Estado',
    render: (c) => (
      <VortexStatusBadge
        status={c.status === 'STORED' ? 'ACTIVE' : 'PENDING'}
        labelOverride={c.status === 'STORED' ? 'En Patio' : c.status}
      />
    )
  }
];

export const serviceRequestsColumns: VortexDataTableColumn<ServiceRequestTicketDto>[] = [
  { key: 'folio', header: 'Folio', render: (sr) => <span className="font-semibold font-mono text-xs">{sr.folio}</span> },
  { key: 'equipmentEconomicNumber', header: 'Unidad', render: (sr) => <span className="font-mono text-xs">{sr.equipmentEconomicNumber}</span> },
  { key: 'serviceCategory', header: 'Categoría', render: (sr) => <span className="text-xs">{sr.serviceCategory}</span> },
  {
    key: 'priority',
    header: 'Prioridad',
    render: (sr) => (
      <span className={`text-xs font-semibold px-2 py-0.5 rounded ${
        sr.priority === 'CRITICA' || sr.priority === 'ALTA' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' :
        'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
      }`}>
        {sr.priority}
      </span>
    )
  },
  { key: 'failureDescription', header: 'Falla Reportada', render: (sr) => <span className="text-xs max-w-xs truncate">{sr.failureDescription}</span> },
  { key: 'currentLocationOrKm', header: 'Ubicación / Km', render: (sr) => <span className="text-xs text-[var(--vtx-textSecondary)]">{sr.currentLocationOrKm}</span> },
  { key: 'reportedBy', header: 'Reportó', render: (sr) => <span className="text-xs">{sr.reportedBy}</span> },
  {
    key: 'status',
    header: 'Estado',
    render: (sr) => (
      <VortexStatusBadge
        status={sr.status === 'COMPLETED' ? 'ACTIVE' : sr.status === 'IN_PROGRESS' ? 'PENDING' : 'SUSPENDED'}
        labelOverride={sr.status === 'COMPLETED' ? 'Completada' : sr.status === 'IN_PROGRESS' ? 'En Atención' : 'Pendiente'}
      />
    )
  }
];
