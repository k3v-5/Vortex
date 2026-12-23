import { AlertTriangle, Clock } from 'lucide-react';
import { ServiceDeskTicketDto, ServiceDeskPreventiveTaskDto } from '../../types/modular-engine';
import {
  VortexDataGridColumn,
  VortexStatusBadge,
  VortexCopyChip,
  VortexButton,
} from '../../components/vortex';

interface TicketColumnsOptions {
  onView: (ticket: ServiceDeskTicketDto) => void;
  onAssign: (ticket: ServiceDeskTicketDto) => void;
  onResolve: (ticket: ServiceDeskTicketDto) => void;
  onClose: (ticket: ServiceDeskTicketDto) => void;
}

export function createTicketColumns({
  onView,
  onAssign,
  onResolve,
  onClose,
}: TicketColumnsOptions): VortexDataGridColumn<ServiceDeskTicketDto>[] {
  return [
    {
      key: 'ticketFolio',
      header: 'Folio',
      width: 140,
      render: (t) => (
        <div className="flex items-center gap-1.5 font-mono text-xs font-semibold">
          <span>{t.ticketFolio}</span>
          <VortexCopyChip value={t.ticketFolio} />
        </div>
      ),
    },
    {
      key: 'title',
      header: 'Título / Asunto',
      width: 250,
      render: (t) => (
        <div>
          <div className="font-medium text-sm truncate max-w-xs">{t.title}</div>
          <div className="text-xs text-[color:var(--vtx-textMuted)] flex items-center gap-2">
            <span>{t.ticketType}</span>
            <span>•</span>
            <span>{t.systemModuleCategory}</span>
          </div>
        </div>
      ),
    },
    {
      key: 'priority',
      header: 'Prioridad',
      width: 110,
      align: 'center',
      render: (t) => {
        const badgeStatus =
          t.priority === 'CriticaSLA' ? 'DANGER' : t.priority === 'Alta' ? 'WARNING' : t.priority === 'Media' ? 'INFO' : 'DEFAULT';
        return <VortexStatusBadge status={badgeStatus} labelOverride={t.priority} />;
      },
    },
    {
      key: 'status',
      header: 'Estatus',
      width: 120,
      align: 'center',
      render: (t) => {
        const badgeStatus =
          t.status === 'Cerrado'
            ? 'SUCCESS'
            : t.status === 'Resuelto'
            ? 'INFO'
            : t.status === 'EnProceso' || t.status === 'EnPruebas'
            ? 'WARNING'
            : 'DEFAULT';
        return <VortexStatusBadge status={badgeStatus} labelOverride={t.status} />;
      },
    },
    {
      key: 'requesterUserName',
      header: 'Solicitante',
      width: 160,
      render: (t) => (
        <div className="text-xs">
          <div className="font-medium">{t.requesterUserName}</div>
          <div className="text-[color:var(--vtx-textMuted)]">{t.requesterDepartment}</div>
        </div>
      ),
    },
    {
      key: 'assignedEngineerUserName',
      header: 'Ingeniero Asignado',
      width: 150,
      render: (t) => (
        <span className="text-xs font-medium">
          {t.assignedEngineerUserName ? (
            <span className="text-[color:var(--vtx-semanticCryoText)]">{t.assignedEngineerUserName}</span>
          ) : (
            <span className="text-[color:var(--vtx-textMuted)] italic">Sin Asignar</span>
          )}
        </span>
      ),
    },
    {
      key: 'slaCommittedHours',
      header: 'SLA Restante / Estatus',
      width: 160,
      align: 'center',
      render: (t) => (
        <div className="text-xs">
          {t.isSlaBreached ? (
            <span className="text-[color:var(--vtx-semanticCritText)] font-bold flex items-center justify-center gap-1">
              <AlertTriangle className="w-3.5 h-3.5" /> SLA Vencido
            </span>
          ) : (
            <span className="text-[color:var(--vtx-semanticOkText)] font-medium flex items-center justify-center gap-1">
              <Clock className="w-3.5 h-3.5" /> {t.slaCommittedHours} hrs SLA
            </span>
          )}
          <div className="text-[10px] text-[color:var(--vtx-textMuted)] font-mono">
            Vence: {new Date(t.slaDueAtUtc).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
          </div>
        </div>
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 220,
      align: 'right',
      render: (t) => (
        <div className="flex items-center justify-end gap-1.5">
          <VortexButton
            size="sm"
            variant="ghost"
            onClick={() => onView(t)}
          >
            Ver
          </VortexButton>
          {t.status === 'Nuevo' && (
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => onAssign(t)}
            >
              Asignar
            </VortexButton>
          )}
          {(t.status === 'Asignado' || t.status === 'EnProceso' || t.status === 'EnPruebas') && (
            <VortexButton
              size="sm"
              variant="primary"
              onClick={() => onResolve(t)}
            >
              Resolver
            </VortexButton>
          )}
          {t.status === 'Resuelto' && (
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => onClose(t)}
            >
              Cerrar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function createPreventiveTaskColumns() {
  return [
    {
      key: 'taskCode',
      header: 'Código',
      render: (pt: ServiceDeskPreventiveTaskDto) => (
        <span className="font-mono font-bold text-[color:var(--vtx-semanticCryoText)]">{pt.taskCode}</span>
      ),
    },
    {
      key: 'taskName',
      header: 'Tarea Preventiva',
      render: (pt: ServiceDeskPreventiveTaskDto) => (
        <div>
          <div className="font-medium text-sm text-[var(--vtx-textPrimary)]">{pt.taskName}</div>
          <div className="text-[color:var(--vtx-textMuted)] text-[11px]">{pt.description}</div>
        </div>
      ),
    },
    {
      key: 'classificationCategory',
      header: 'Categoría',
      render: (pt: ServiceDeskPreventiveTaskDto) => <span className="font-medium">{pt.classificationCategory}</span>,
    },
    {
      key: 'frequencyDays',
      header: 'Frecuencia',
      render: (pt: ServiceDeskPreventiveTaskDto) => <span className="font-mono">Cada {pt.frequencyDays} días</span>,
    },
    {
      key: 'nextScheduledDateUtc',
      header: 'Próxima Fecha',
      render: (pt: ServiceDeskPreventiveTaskDto) => (
        <span className="font-mono">{new Date(pt.nextScheduledDateUtc).toLocaleDateString()}</span>
      ),
    },
    {
      key: 'responsibleEngineer',
      header: 'Responsable',
      render: (pt: ServiceDeskPreventiveTaskDto) => pt.responsibleEngineer,
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (pt: ServiceDeskPreventiveTaskDto) => (
        <VortexStatusBadge
          status={pt.status === 'Completada' ? 'SUCCESS' : pt.status === 'Programada' ? 'INFO' : 'WARNING'}
          labelOverride={pt.status}
        />
      ),
    },
  ];
}
