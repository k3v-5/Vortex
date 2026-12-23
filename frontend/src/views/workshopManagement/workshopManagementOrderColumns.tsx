import { Check, CheckCircle } from 'lucide-react';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
  VortexSelect,
} from '../../components/vortex';
import {
  WorkshopAppointmentDto,
  ExternalWorkshopOrderDto,
  WorkshopAppointmentStatus,
  ExternalWorkOrderStatus,
  APPOINTMENT_STATUS_OPTIONS,
} from './workshopManagementTypes';

export function getAppointmentColumns(
  onUpdateStatus: (id: number, status: WorkshopAppointmentStatus) => void
): VortexDataTableColumn<WorkshopAppointmentDto>[] {
  return [
    {
      id: 'appointmentFolio',
      header: 'Folio',
      accessor: 'appointmentFolio',
      render: (a: WorkshopAppointmentDto) => <span className="font-bold text-[var(--vtx-textPrimary)]">{a.appointmentFolio}</span>,
    },
    {
      id: 'economicNumber',
      header: 'Económico',
      accessor: 'economicNumber',
      render: (a: WorkshopAppointmentDto) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{a.economicNumber}</span>,
    },
    {
      id: 'workshopName',
      header: 'Instalación / Taller',
      accessor: 'workshopName',
      render: (a: WorkshopAppointmentDto) => <span className="text-[var(--vtx-textSecondary)]">{a.workshopName}</span>,
    },
    {
      id: 'bayAssigned',
      header: 'Bahía Asignada',
      render: (a: WorkshopAppointmentDto) => (
        <span className="px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] text-xs font-semibold">
          {a.bayAssigned}
        </span>
      ),
    },
    {
      id: 'scheduledDateTimeUtc',
      header: 'Fecha y Hora Programada',
      render: (a: WorkshopAppointmentDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {new Date(a.scheduledDateTimeUtc).toLocaleString('es-MX')}
        </span>
      ),
    },
    {
      id: 'operatorName',
      header: 'Operador',
      accessor: 'operatorName',
      render: (a: WorkshopAppointmentDto) => <span className="text-[var(--vtx-textSecondary)]">{a.operatorName}</span>,
    },
    {
      id: 'reasonForVisit',
      header: 'Motivo Visita',
      accessor: 'reasonForVisit',
      render: (a: WorkshopAppointmentDto) => <span className="text-[var(--vtx-textSecondary)]">{a.reasonForVisit}</span>,
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (a: WorkshopAppointmentDto) => {
        const variant = a.status === WorkshopAppointmentStatus.Programada
          ? 'warning'
          : a.status === WorkshopAppointmentStatus.Confirmada
          ? 'info'
          : a.status === WorkshopAppointmentStatus.UnidadEnPatio
          ? 'success'
          : 'neutral';
        const label = a.status === 1 ? 'Programada' : a.status === 2 ? 'Confirmada' : a.status === 3 ? 'En Patio' : 'Orden Generada';
        return <VortexStatusBadge status={variant} labelOverride={label} />;
      },
    },
    {
      id: 'actions',
      header: 'Acciones',
      render: (a: WorkshopAppointmentDto) => (
        <div className="w-36">
          <VortexSelect
            value={String(a.status)}
            onChange={(val) => onUpdateStatus(a.id, Number(val) as WorkshopAppointmentStatus)}
            options={APPOINTMENT_STATUS_OPTIONS}
            size="sm"
          />
        </div>
      ),
    },
  ];
}

export function getExternalOrderColumns(
  onAuthorize: (order: ExternalWorkshopOrderDto) => void,
  onReceive: (order: ExternalWorkshopOrderDto) => void
): VortexDataTableColumn<ExternalWorkshopOrderDto>[] {
  return [
    {
      id: 'externalOrderFolio',
      header: 'Folio',
      accessor: 'externalOrderFolio',
      render: (o: ExternalWorkshopOrderDto) => <span className="font-bold text-[var(--vtx-textPrimary)]">{o.externalOrderFolio}</span>,
    },
    {
      id: 'economicNumber',
      header: 'Unidad',
      accessor: 'economicNumber',
      render: (o: ExternalWorkshopOrderDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{o.economicNumber}</span>,
    },
    {
      id: 'vendorSupplierName',
      header: 'Agencia / Proveedor',
      render: (o: ExternalWorkshopOrderDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{o.vendorSupplierName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">{o.vendorRfc}</div>
        </div>
      ),
    },
    {
      id: 'failureDescription',
      header: 'Falla Reportada',
      render: (o: ExternalWorkshopOrderDto) => (
        <span className="max-w-xs truncate text-[var(--vtx-textSecondary)] block" title={o.failureDescription}>
          {o.failureDescription}
        </span>
      ),
    },
    {
      id: 'quotedAmount',
      header: 'Cotizado',
      render: (o: ExternalWorkshopOrderDto) => (
        <span className="font-medium text-[var(--vtx-textSecondary)]">
          ${o.quotedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'authorizedAmount',
      header: 'Autorizado',
      render: (o: ExternalWorkshopOrderDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          {o.authorizedAmount > 0 ? `$${o.authorizedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}` : '-'}
        </span>
      ),
    },
    {
      id: 'digitalSeal',
      header: 'Folio de Control',
      render: (o: ExternalWorkshopOrderDto) => (
        o.authorizationDigitalSealSha256 ? (
          <span className="font-mono text-xs text-[var(--vtx-textMuted)]" title={o.authorizationDigitalSealSha256}>
            {o.authorizationDigitalSealSha256.substring(0, 12)}...
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-xs">Pendiente</span>
        )
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (o: ExternalWorkshopOrderDto) => {
        const variant = (o.status === ExternalWorkOrderStatus.Borrador || o.status === ExternalWorkOrderStatus.Cotizado)
          ? 'warning'
          : o.status === ExternalWorkOrderStatus.Autorizado
          ? 'info'
          : o.status === ExternalWorkOrderStatus.EnReparacion
          ? 'cryo'
          : o.status === ExternalWorkOrderStatus.RecibidoConforme
          ? 'success'
          : 'neutral';
        const label = o.status === 1 ? 'Borrador' : o.status === 2 ? 'Cotizado' : o.status === 3 ? 'Autorizado' : o.status === 4 ? 'En Reparación' : o.status === 5 ? 'Recibido Conforme' : 'Facturado CxP';
        return <VortexStatusBadge status={variant} labelOverride={label} />;
      },
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (o: ExternalWorkshopOrderDto) => (
        <div className="flex justify-end gap-1">
          {o.status <= ExternalWorkOrderStatus.Cotizado && (
            <VortexButton
              variant="success"
              size="xs"
              icon={Check}
              onClick={() => onAuthorize(o)}
            >
              Autorizar
            </VortexButton>
          )}
          {o.status === ExternalWorkOrderStatus.Autorizado && (
            <VortexButton
              variant="primary"
              size="xs"
              icon={CheckCircle}
              onClick={() => onReceive(o)}
            >
              Recibir
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}
