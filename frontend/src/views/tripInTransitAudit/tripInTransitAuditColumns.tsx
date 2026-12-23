import {
  TripInTransitModificationDto,
  TripScheduleAdjustmentDto,
  TripSupplyDispersionDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexDataTableColumn,
  VortexStatusBadge,
} from '../../components/vortex';

export interface TripInTransitColumnsCallbacks {
  onReviewAuth: (mod: TripInTransitModificationDto) => void;
}

export const getModificationsColumns = (
  callbacks: TripInTransitColumnsCallbacks
): VortexDataTableColumn<TripInTransitModificationDto>[] => [
  {
    header: 'Viaje / Carta Porte',
    render: (m) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)] block">{m.waybillNumber}</span>
        <span className="text-[10px] text-[var(--vtx-textMuted)]">Asig #{m.tripAssignmentId}</span>
      </div>
    ),
  },
  {
    header: 'Tipo Modificación',
    render: (m) => <span className="font-mono text-[var(--vtx-semanticCryoText)] text-xs">{m.modificationType}</span>,
  },
  {
    header: 'Tracto Previo → Nuevo',
    render: (m) => (
      <span className="text-xs">
        <span className="text-[var(--vtx-textMuted)]">{m.previousTractorCode || 'N/A'}</span> →{' '}
        <span className="text-[var(--vtx-semanticOkText)] font-semibold">{m.newTractorCode || 'N/A'}</span>
      </span>
    ),
  },
  {
    header: 'Remolque Previo → Nuevo',
    render: (m) => (
      <span className="text-xs">
        <span className="text-[var(--vtx-textMuted)]">{m.previousTrailerCode || 'N/A'}</span> →{' '}
        <span className="text-[var(--vtx-semanticOkText)] font-semibold">{m.newTrailerCode || 'N/A'}</span>
      </span>
    ),
  },
  {
    header: 'Operador Previo → Nuevo',
    render: (m) => (
      <span className="text-xs">
        <span className="text-[var(--vtx-textMuted)]">{m.previousOperatorName || 'N/A'}</span> →{' '}
        <span className="text-[var(--vtx-semanticOkText)] font-semibold">{m.newOperatorName || 'N/A'}</span>
      </span>
    ),
  },
  {
    header: 'Motivo Operativo',
    render: (m) => (
      <span className="text-[var(--vtx-textSecondary)] max-w-xs truncate block text-xs" title={m.reason}>
        {m.reason}
      </span>
    ),
  },
  {
    header: 'Firma Control',
    render: (m) => (
      <span
        className="font-mono text-[10px] text-[var(--vtx-textMuted)] truncate max-w-[120px] block"
        title={m.auditDigestSha256}
      >
        {m.auditDigestSha256 ? `${m.auditDigestSha256.substring(0, 16)}...` : 'N/A'}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (m) => (
      <VortexStatusBadge
        status={m.isAuthorized ? 'success' : m.rejectionReason ? 'danger' : 'warning'}
        labelOverride={m.operationalStatus}
      />
    ),
  },
  {
    header: 'Acciones',
    align: 'right',
    render: (m) => (
      <div className="flex justify-end">
        {!m.isAuthorized && !m.rejectionReason ? (
          <VortexButton
            size="sm"
            variant="primary"
            onClick={() => callbacks.onReviewAuth(m)}
          >
            Revisar / Firmar
          </VortexButton>
        ) : m.isAuthorized ? (
          <span className="text-[10px] text-[var(--vtx-semanticOkText)] font-medium">✓ Autorizado por {m.authorizedBy}</span>
        ) : null}
      </div>
    ),
  },
];

export const getSchedulesColumns = (): VortexDataTableColumn<TripScheduleAdjustmentDto>[] => [
  {
    header: 'Viaje',
    render: (s) => <span className="font-semibold text-[var(--vtx-textPrimary)] text-xs">{s.waybillNumber}</span>,
  },
  {
    header: 'Evento Operativo',
    render: (s) => <span className="font-mono text-[var(--vtx-semanticCryoText)] text-xs">{s.scheduleEventType}</span>,
  },
  {
    header: 'Fecha Original',
    render: (s) => (
      <span className="text-[var(--vtx-textMuted)] text-xs">
        {s.originalDateTimeUtc ? new Date(s.originalDateTimeUtc).toLocaleString() : 'N/A'}
      </span>
    ),
  },
  {
    header: 'Fecha Ajustada',
    render: (s) => (
      <span className="text-[var(--vtx-semanticOkText)] font-semibold text-xs">
        {new Date(s.adjustedDateTimeUtc).toLocaleString()}
      </span>
    ),
  },
  {
    header: 'Desviación (hrs)',
    align: 'center',
    render: (s) => (
      <VortexStatusBadge
        status={s.deviationHours > 4 ? 'danger' : 'success'}
        labelOverride={`${s.deviationHours.toFixed(1)} hrs`}
      />
    ),
  },
  {
    header: 'Causa Demora',
    render: (s) => <span className="font-mono text-[var(--vtx-textSecondary)] text-xs">{s.delayReasonCode}</span>,
  },
  {
    header: 'Cliente Notificado',
    render: (s) => (
      <span className="text-xs">
        {s.clientNotified ? (
          <span className="text-[var(--vtx-semanticOkText)] font-medium">✓ Sí ({s.clientNotificationMethod || 'EMAIL'})</span>
        ) : (
          <span className="text-[var(--vtx-semanticCritText)] font-medium">✕ No Registrado</span>
        )}
      </span>
    ),
  },
  {
    header: 'Justificación',
    render: (s) => (
      <span className="text-[var(--vtx-textSecondary)] max-w-xs truncate block text-xs" title={s.justification}>
        {s.justification}
      </span>
    ),
  },
  {
    header: 'Tipo Llegada',
    align: 'center',
    render: (s) => (
      <VortexStatusBadge
        status={s.isCancelledArrival ? 'danger' : 'neutral'}
        labelOverride={s.isCancelledArrival ? 'CANCELADA' : 'VIGENTE'}
      />
    ),
  },
];

export const getDispersionsColumns = (): VortexDataTableColumn<TripSupplyDispersionDto>[] => [
  {
    header: 'Viaje',
    render: (d) => <span className="font-semibold text-[var(--vtx-textPrimary)] text-xs">{d.waybillNumber}</span>,
  },
  {
    header: 'Artículo / Insumo',
    render: (d) => <span className="font-medium text-[var(--vtx-semanticOkText)] text-xs">{d.supplyName}</span>,
  },
  {
    header: 'Cantidad Dispersada',
    align: 'right',
    render: (d) => (
      <span className="font-mono text-[var(--vtx-textPrimary)] text-xs">
        {d.dispersedQuantity} {d.unitOfMeasure}
      </span>
    ),
  },
  {
    header: 'Números de Serie / Sellos Fiscales',
    render: (d) => <span className="font-mono text-[var(--vtx-semanticCryoText)] text-xs">{d.serialNumbersOrTags || 'N/A'}</span>,
  },
  {
    header: 'Receptor (Operador / Permisionario)',
    render: (d) => (
      <span className="text-[var(--vtx-textSecondary)] text-xs">
        {d.dispersedToOperatorName || d.subcontractorVendorName || 'Operador en Cabina'}
      </span>
    ),
  },
  {
    header: 'Fecha Dispersión',
    render: (d) => <span className="text-[var(--vtx-textMuted)] text-xs">{new Date(d.dispersionDateUtc).toLocaleString()}</span>,
  },
  {
    header: 'Despachador',
    render: (d) => <span className="text-[var(--vtx-textMuted)] text-xs">{d.dispersedBy}</span>,
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (d) => (
      <VortexStatusBadge status="success" labelOverride={d.dispersionStatus} />
    ),
  },
];
