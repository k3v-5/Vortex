import {
  DockAppointmentDto,
  VendorPreInvoiceSubmissionDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';

export const createDockAppointmentColumns = (
  onCheckIn: (id: number) => void
): VortexDataTableColumn<DockAppointmentDto>[] => [
  {
    header: 'Folio',
    accessor: 'folio',
    render: (appt) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{appt.folio}</span>,
  },
  {
    header: 'Tipo Cita',
    accessor: 'appointmentType',
    render: (appt) => (
      <span className="px-2 py-0.5 bg-[var(--vtx-bgElevated)] rounded text-xs font-medium text-[var(--vtx-textSecondary)]">
        {appt.appointmentType}
      </span>
    ),
  },
  {
    header: 'Muelle',
    accessor: 'assignedDockDoor',
    render: (appt) => <span className="font-medium text-[var(--vtx-textPrimary)]">{appt.assignedDockDoor}</span>,
  },
  {
    header: 'Inicio Programado',
    accessor: 'scheduledStartUtc',
    render: (appt) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(appt.scheduledStartUtc).toLocaleString('es-MX')}
      </span>
    ),
  },
  {
    header: 'Arribo Real',
    accessor: 'actualArrivalUtc',
    render: (appt) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {appt.actualArrivalUtc
          ? new Date(appt.actualArrivalUtc).toLocaleTimeString('es-MX')
          : 'Pendiente'}
      </span>
    ),
  },
  {
    header: 'Placas / Operador',
    render: (appt) => (
      <div>
        <div className="text-xs font-semibold text-[var(--vtx-textPrimary)]">{appt.vehiclePlates}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{appt.driverName}</div>
      </div>
    ),
  },
  {
    header: 'Bultos',
    accessor: 'palletsOrPackagesCount',
    render: (appt) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">{appt.palletsOrPackagesCount}</span>
    ),
  },
  {
    header: 'Estatus',
    accessor: 'status',
    align: 'center',
    render: (appt) => (
      <VortexStatusBadge
        status={
          appt.status === 'EN_RAMPA'
            ? 'active'
            : appt.status === 'CUARENTENA_PATIO'
            ? 'inactive'
            : 'pending'
        }
        labelOverride={appt.status}
      />
    ),
  },
  {
    header: 'Acciones',
    align: 'right',
    render: (appt) =>
      appt.status === 'PROGRAMADA' ? (
        <VortexButton
          size="xs"
          variant="success"
          onClick={() => onCheckIn(appt.id)}
        >
          Check-In Caseta
        </VortexButton>
      ) : null,
  },
];

export const createPreInvoiceColumns = (
  onAuthorize: (id: number) => void,
  onOpenObservations: (inv: VendorPreInvoiceSubmissionDto) => void
): VortexDataTableColumn<VendorPreInvoiceSubmissionDto>[] => [
  {
    header: 'Folio Pre-Factura',
    accessor: 'folio',
    render: (inv) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{inv.folio}</span>,
  },
  {
    header: 'UUID SAT',
    accessor: 'uuid',
    render: (inv) => <span className="text-xs font-mono text-[var(--vtx-textMuted)]">{inv.uuid}</span>,
  },
  {
    header: 'Serie / Folio',
    render: (inv) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">
        {inv.serie}-{inv.folioFactura}
      </span>
    ),
  },
  {
    header: 'Fecha',
    accessor: 'invoiceDateUtc',
    render: (inv) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(inv.invoiceDateUtc).toLocaleDateString('es-MX')}
      </span>
    ),
  },
  {
    header: 'Total Facturado',
    accessor: 'total',
    align: 'right',
    render: (inv) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">
        ${inv.total.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {inv.currency}
      </span>
    ),
  },
  {
    header: 'Estatus Validación',
    accessor: 'status',
    align: 'center',
    render: (inv) => (
      <VortexStatusBadge
        status={
          inv.status === 'APROBADA_CXP'
            ? 'active'
            : inv.status === 'PRE_VALIDADA'
            ? 'pending'
            : 'inactive'
        }
        labelOverride={inv.status}
      />
    ),
  },
  {
    header: 'Resultado Validación',
    accessor: 'validationMessage',
    render: (inv) => (
      <span
        className="text-xs max-w-xs truncate block text-[var(--vtx-textSecondary)]"
        title={inv.validationMessage}
      >
        {inv.validationMessage}
      </span>
    ),
  },
  {
    header: 'Acciones',
    align: 'right',
    render: (inv) => (
      <div className="flex items-center justify-end gap-2">
        {inv.status === 'PRE_VALIDADA' && (
          <VortexButton
            size="xs"
            variant="success"
            onClick={() => onAuthorize(inv.id)}
          >
            Autorizar CxP
          </VortexButton>
        )}
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onOpenObservations(inv)}
        >
          Bitácora ({inv.observations?.length || 0})
        </VortexButton>
      </div>
    ),
  },
];
