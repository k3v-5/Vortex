import { VortexButton, VortexStatusBadge, VortexDataTableColumn } from '../../components/vortex';
import type {
  TripOperationalIncidentDto,
  CustomerIncidentNotificationDto,
  CustomerSlaIncidentDto,
  TripIncidentTypeCatalogDto,
} from '../../types/modular-engine';

export function getSeverityBadge(severity: string) {
  switch (severity) {
    case 'CRITICA':
      return <VortexStatusBadge status="DANGER" labelOverride="CRÍTICA" />;
    case 'ALTA':
      return <VortexStatusBadge status="WARNING" labelOverride="ALTA" />;
    case 'MEDIA':
      return <VortexStatusBadge status="INFO" labelOverride="MEDIA" />;
    case 'BAJA':
    default:
      return <VortexStatusBadge status="NEUTRAL" labelOverride="BAJA" />;
  }
}

export function getStatusBadge(status: string) {
  switch (status) {
    case 'ABIERTA':
      return <VortexStatusBadge status="DANGER" labelOverride="ABIERTA" />;
    case 'EN_INVESTIGACION':
      return <VortexStatusBadge status="WARNING" labelOverride="EN INVESTIGACIÓN" />;
    case 'DICTAMINADA':
      return <VortexStatusBadge status="INFO" labelOverride="DICTAMINADA" />;
    case 'CONCILIADA_CLIENTE':
      return <VortexStatusBadge status="ACTIVE" labelOverride="CONCILIADA" />;
    case 'RESUELTA':
      return <VortexStatusBadge status="SUCCESS" labelOverride="RESUELTA" />;
    case 'CANCELADA':
      return <VortexStatusBadge status="INACTIVE" labelOverride="CANCELADA" />;
    default:
      return <VortexStatusBadge status="NEUTRAL" labelOverride={status} />;
  }
}

export interface IncidentsColumnsProps {
  onOpenStatusModal: (incident: TripOperationalIncidentDto) => void;
  onOpenResolveModal: (incident: TripOperationalIncidentDto) => void;
  onOpenNotifModal: (incident: TripOperationalIncidentDto) => void;
  onCalculatePenalty: (incident: TripOperationalIncidentDto) => void;
}

export function createIncidentsColumns(props: IncidentsColumnsProps): VortexDataTableColumn<TripOperationalIncidentDto>[] {
  const { onOpenStatusModal, onOpenResolveModal, onOpenNotifModal, onCalculatePenalty } = props;

  return [
    {
      header: 'Folio Incidencia',
      render: (item) => (
        <div>
          <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{item.incidentFolio}</span>
          <div className="text-xs text-[var(--vtx-textMuted)]">Viaje: {item.assignmentOrderFolio}</div>
        </div>
      ),
    },
    {
      header: 'Unidad / Operador',
      render: (item) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">
            {item.unitEconomicNumber} {item.trailerEconomicNumber ? `/ ${item.trailerEconomicNumber}` : ''}
          </div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{item.operatorFullName}</div>
        </div>
      ),
    },
    {
      header: 'Cliente / Receptor',
      render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.customerName}</span>,
    },
    {
      header: 'Tipo Incidencia',
      render: (item) => (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
          {item.incidentTypeCode}
        </span>
      ),
    },
    {
      header: 'Severidad',
      align: 'center',
      render: (item) => getSeverityBadge(item.severityLevel),
    },
    {
      header: 'Demora Est.',
      align: 'center',
      render: (item) => (
        <span className={`font-bold ${item.estimatedDelayMinutes >= 120 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textPrimary)]'}`}>
          {item.estimatedDelayMinutes} min
        </span>
      ),
    },
    {
      header: 'Costo Est.',
      align: 'right',
      render: (item) => (
        <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
          ${item.estimatedEconomicCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (item) => getStatusBadge(item.status),
    },
    {
      header: 'Acciones de Flota',
      align: 'center',
      render: (item) => (
        <div className="flex items-center justify-center gap-1.5 flex-wrap">
          {!item.isResolved && item.status !== 'CANCELADA' && (
            <>
              <VortexButton size="xs" variant="secondary" onClick={() => onOpenStatusModal(item)}>
                Estatus
              </VortexButton>
              <VortexButton size="xs" variant="success" onClick={() => onOpenResolveModal(item)}>
                Cerrar
              </VortexButton>
            </>
          )}
          <VortexButton size="xs" variant="ghost" onClick={() => onOpenNotifModal(item)}>
            Avisar
          </VortexButton>
          <VortexButton size="xs" variant="ghost" onClick={() => onCalculatePenalty(item)}>
            SLA
          </VortexButton>
        </div>
      ),
    },
  ];
}

export interface NotificationsColumnsProps {
  onOpenAckModal: (notif: CustomerIncidentNotificationDto) => void;
}

export function createNotificationsColumns(props: NotificationsColumnsProps): VortexDataTableColumn<CustomerIncidentNotificationDto>[] {
  const { onOpenAckModal } = props;

  return [
    {
      header: 'Folio Notificación',
      render: (n) => (
        <div>
          <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{n.notificationFolio}</span>
          <div className="text-xs text-[var(--vtx-textMuted)]">Incidencia: {n.incidentFolio}</div>
        </div>
      ),
    },
    {
      header: 'Cliente / Contacto',
      render: (n) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{n.customerName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {n.customerContactName} ({n.customerContactEmail})
          </div>
        </div>
      ),
    },
    {
      header: 'Canal',
      align: 'center',
      render: (n) => (
        <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] font-medium">
          {n.notificationMethod}
        </span>
      ),
    },
    {
      header: 'ETA Original',
      align: 'center',
      render: (n) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">
          {new Date(n.originalDeliveryEtaUtc).toLocaleString('es-MX', {
            dateStyle: 'short',
            timeStyle: 'short',
          })}
        </span>
      ),
    },
    {
      header: 'ETA Reprogramada',
      align: 'center',
      render: (n) => (
        <span className="text-xs font-semibold text-[var(--vtx-semanticWarnText)]">
          {new Date(n.rescheduledDeliveryEtaUtc).toLocaleString('es-MX', {
            dateStyle: 'short',
            timeStyle: 'short',
          })}
        </span>
      ),
    },
    {
      header: 'Demora (min)',
      align: 'center',
      render: (n) => <span className="font-bold text-[var(--vtx-textPrimary)]">{n.delayImpactMinutes} min</span>,
    },
    {
      header: 'Acuse de Recibo',
      align: 'center',
      render: (n) =>
        n.clientAcknowledgmentStatus === 'ACUSADO_RECIBIDO' ||
        n.clientAcknowledgmentStatus === 'EXCEPCION_ACEPTADA_SIN_PENALIZACION' ? (
          <VortexStatusBadge
            status="ACTIVE"
            labelOverride={
              n.clientAcknowledgmentStatus === 'EXCEPCION_ACEPTADA_SIN_PENALIZACION'
                ? 'Exención Aceptada'
                : 'Acusado'
            }
          />
        ) : (
          <VortexStatusBadge status="WARNING" labelOverride="Pendiente Acuse" />
        ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (n) =>
        n.clientAcknowledgmentStatus === 'PENDIENTE_ACUSE' ? (
          <VortexButton size="xs" variant="secondary" onClick={() => onOpenAckModal(n)}>
            Registrar Acuse
          </VortexButton>
        ) : null,
    },
  ];
}

export function createSlasColumns(): VortexDataTableColumn<CustomerSlaIncidentDto>[] {
  return [
    {
      header: 'Folio Acuerdo',
      render: (s) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{s.agreementFolio}</span>,
    },
    {
      header: 'Razón Social Cliente',
      render: (s) => <span className="font-medium text-[var(--vtx-textPrimary)]">{s.customerName}</span>,
    },
    {
      header: 'Incidencia Pactada',
      render: (s) => <span className="text-[var(--vtx-textSecondary)]">{s.incidentTypeCode}</span>,
    },
    {
      header: 'Tolerancia Gracia',
      align: 'center',
      render: (s) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{s.allowedGracePeriodMinutes} min</span>,
    },
    {
      header: 'Penalización / Hora',
      align: 'right',
      render: (s) => (
        <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
          ${s.penaltyPerHourExcessAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Tope Máximo',
      align: 'right',
      render: (s) => (
        <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
          ${s.maxPenaltyCapAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Acta GN Exención',
      align: 'center',
      render: (s) => (
        <span className={`text-xs font-semibold ${s.requiresPoliceReportForForceMajeure ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textMuted)]'}`}>
          {s.requiresPoliceReportForForceMajeure ? 'Obligatoria' : 'Opcional'}
        </span>
      ),
    },
    {
      header: 'Deduce Factura',
      align: 'center',
      render: (s) => (
        <span className={s.allowDeductionFromFreightInvoice ? 'text-[var(--vtx-semanticOkText)] font-semibold text-xs' : 'text-[var(--vtx-textMuted)] text-xs'}>
          {s.allowDeductionFromFreightInvoice ? 'Sí' : 'No'}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (s) => <VortexStatusBadge status={s.isActive ? 'ACTIVE' : 'INACTIVE'} />,
    },
  ];
}

export function createTypesColumns(): VortexDataTableColumn<TripIncidentTypeCatalogDto>[] {
  return [
    {
      header: 'Clave',
      render: (t) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{t.typeCode}</span>,
    },
    {
      header: 'Descripción de Tipo',
      render: (t) => <span className="font-medium text-[var(--vtx-textPrimary)]">{t.typeName}</span>,
    },
    {
      header: 'Categoría',
      align: 'center',
      render: (t) => (
        <span className="px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
          {t.category}
        </span>
      ),
    },
    {
      header: 'Severidad Base',
      align: 'center',
      render: (t) => getSeverityBadge(t.defaultSeverityLevel),
    },
    {
      header: 'Aviso Inmediato',
      align: 'center',
      render: (t) => (
        <span className={t.requiresImmediateCustomerAlert ? 'text-xs font-bold text-[var(--vtx-semanticWarnText)]' : 'text-xs text-[var(--vtx-textMuted)]'}>
          {t.requiresImmediateCustomerAlert ? 'Sí' : 'No'}
        </span>
      ),
    },
    {
      header: 'Escalación Sup.',
      align: 'center',
      render: (t) => (
        <span className={t.requiresSupervisorIntervention ? 'text-xs font-bold text-[var(--vtx-semanticCritText)]' : 'text-xs text-[var(--vtx-textMuted)]'}>
          {t.requiresSupervisorIntervention ? 'Requerida' : 'Opcional'}
        </span>
      ),
    },
    {
      header: 'Detalle / Protocolo',
      render: (t) => <span className="text-xs text-[var(--vtx-textMuted)] max-w-sm truncate block">{t.description}</span>,
    },
  ];
}
