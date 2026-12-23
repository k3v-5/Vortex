import {
  PreventiveServiceForecastDto,
  PreventivePlanDto,
  WorkshopNoticeOfFaultDto,
  MaintenanceBillableOrderDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataGridColumn,
  VortexCopyChip,
} from '../../components/vortex';

export function getForecastColumns(
  onSelectOdometer: (row: PreventiveServiceForecastDto) => void,
  onSelectAppointment: (row: PreventiveServiceForecastDto) => void
): VortexDataGridColumn<PreventiveServiceForecastDto>[] {
  return [
    {
      key: 'economicNumber',
      header: 'Económico',
      width: 120,
      render: (row) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{row.economicNumber}</span>,
    },
    { key: 'planTitle', header: 'Plan de Servicio', width: 220 },
    {
      key: 'currentOdometerKms',
      header: 'Km Actual',
      width: 120,
      render: (row) => <span>{row.currentOdometerKms.toLocaleString()} km</span>,
    },
    {
      key: 'nextServiceTargetKms',
      header: 'Meta Próxima',
      width: 130,
      render: (row) => <span>{row.nextServiceTargetKms.toLocaleString()} km</span>,
    },
    {
      key: 'remainingKilometers',
      header: 'Kms Restantes',
      width: 130,
      render: (row) => (
        <span
          className={`font-semibold ${
            row.remainingKilometers <= 0
              ? 'text-[var(--vtx-semanticCritText)]'
              : row.remainingKilometers <= 2500
              ? 'text-[var(--vtx-semanticWarnText)]'
              : 'text-[var(--vtx-semanticOkText)]'
          }`}
        >
          {row.remainingKilometers.toLocaleString()} km
        </span>
      ),
    },
    {
      key: 'remainingDays',
      header: 'Días Restantes',
      width: 120,
      render: (row) => (
        <span className={row.remainingDays <= 0 ? 'text-[var(--vtx-semanticCritText)] font-bold' : ''}>
          {row.remainingDays} días
        </span>
      ),
    },
    {
      key: 'alertStatus',
      header: 'Alerta',
      width: 130,
      render: (row) => {
        const badgeStatus =
          row.alertStatus === 'URGENTE' || row.alertStatus === 'VENCIDO'
            ? 'REJECTED'
            : row.alertStatus === 'PROXIMO'
            ? 'WARNING'
            : 'APPROVED';
        return <VortexStatusBadge status={badgeStatus} labelOverride={row.alertStatus} />;
      },
    },
    {
      key: 'isServiceScheduled',
      header: 'Cita Taller',
      width: 140,
      render: (row) => (
        <span className="text-xs">
          {row.isServiceScheduled ? (
            <span className="text-[var(--vtx-semanticCryoText)] font-medium">Programada (#{row.scheduledAppointmentId})</span>
          ) : (
            <span className="text-[var(--vtx-textMuted)]">Sin cita</span>
          )}
        </span>
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 180,
      render: (row) => (
        <div className="flex gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => onSelectOdometer(row)}
          >
            Km
          </VortexButton>
          {!row.isServiceScheduled && (
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => onSelectAppointment(row)}
            >
              Cita
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getPlanColumns(
  onSelectPlan: (row: PreventivePlanDto) => void
): VortexDataGridColumn<PreventivePlanDto>[] {
  return [
    { key: 'planCode', header: 'Código', width: 130, render: (r) => <VortexCopyChip value={r.planCode} /> },
    { key: 'planTitle', header: 'Título de Plan', width: 240 },
    { key: 'classificationName', header: 'Clasificación', width: 160 },
    { key: 'targetVehicleType', header: 'Tipo de Unidad', width: 140 },
    {
      key: 'intervalKilometers',
      header: 'Intervalo Km',
      width: 130,
      render: (r) => `${r.intervalKilometers.toLocaleString()} km`,
    },
    {
      key: 'intervalDays',
      header: 'Intervalo Días',
      width: 120,
      render: (r) => `${r.intervalDays} días`,
    },
    {
      key: 'estimatedTotalCost',
      header: 'Costo Est.',
      width: 130,
      render: (r) => `$${r.estimatedTotalCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'isActive',
      header: 'Estatus',
      width: 110,
      render: (r) => (
        <VortexStatusBadge status={r.isActive ? 'ACTIVE' : 'INACTIVE'} labelOverride={r.isActive ? 'Activo' : 'Inactivo'} />
      ),
    },
    {
      key: 'select',
      header: 'Selección',
      width: 110,
      render: (r) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onSelectPlan(r)}
        >
          Ver Tareas
        </VortexButton>
      ),
    },
  ];
}

export function getFaultColumns(): VortexDataGridColumn<WorkshopNoticeOfFaultDto>[] {
  return [
    {
      key: 'noticeFolio',
      header: 'Folio Aviso',
      width: 140,
      render: (r) => <VortexCopyChip value={r.noticeFolio} />,
    },
    { key: 'economicNumber', header: 'Económico', width: 110 },
    { key: 'operatorName', header: 'Operador / Reportante', width: 170 },
    { key: 'systemName', header: 'Sistema', width: 130, render: (r) => r.systemName || 'General' },
    {
      key: 'severity',
      header: 'Severidad',
      width: 120,
      render: (r) => {
        const badgeStatus = r.severity === 'Crítica' || r.severity === 'Alta' ? 'REJECTED' : r.severity === 'Media' ? 'WARNING' : 'APPROVED';
        return <VortexStatusBadge status={badgeStatus} labelOverride={r.severity} />;
      },
    },
    {
      key: 'diagnosticTroubleCodes',
      header: 'Código DTC',
      width: 140,
      render: (r) => (
        <span className="font-mono text-xs bg-[var(--vtx-bgElevated)] px-1 py-0.5 rounded">
          {r.diagnosticTroubleCodes || 'N/A'}
        </span>
      ),
    },
    { key: 'reportedLocationDesc', header: 'Ubicación Satelital', width: 220 },
    {
      key: 'status',
      header: 'Estatus',
      width: 120,
      render: (r) => {
        const badgeStatus = r.status === 'Resuelto' ? 'APPROVED' : r.status === 'Atendido' ? 'PENDING' : 'WARNING';
        return <VortexStatusBadge status={badgeStatus} labelOverride={r.status} />;
      },
    },
  ];
}

export function getBillableColumns(
  onAddPart: (row: MaintenanceBillableOrderDto) => void,
  onBillOrder: (row: MaintenanceBillableOrderDto) => void
): VortexDataGridColumn<MaintenanceBillableOrderDto>[] {
  return [
    {
      key: 'workOrderFolio',
      header: 'Orden Mtto',
      width: 140,
      render: (r) => <VortexCopyChip value={r.workOrderFolio} />,
    },
    { key: 'economicNumber', header: 'Económico', width: 110 },
    { key: 'clientName', header: 'Cliente / Tercero', width: 180 },
    { key: 'clientTaxId', header: 'RFC', width: 130 },
    {
      key: 'subtotalAmount',
      header: 'Subtotal',
      width: 120,
      render: (r) => `$${r.subtotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'taxIvaAmount',
      header: 'IVA',
      width: 100,
      render: (r) => `$${r.taxIvaAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'totalAmount',
      header: 'Total',
      width: 130,
      render: (r) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${r.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'billingStatus',
      header: 'Estatus Facturación',
      width: 140,
      render: (r) => {
        const badgeStatus = r.billingStatus === 'FACTURADO' ? 'APPROVED' : 'WARNING';
        return <VortexStatusBadge status={badgeStatus} labelOverride={r.billingStatus} />;
      },
    },
    {
      key: 'satFiscalUuid',
      header: 'UUID SAT',
      width: 160,
      render: (r) =>
        r.satFiscalUuid ? <VortexCopyChip value={r.satFiscalUuid} /> : <span className="text-[var(--vtx-textMuted)]">Pendiente</span>,
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 200,
      render: (r) => (
        <div className="flex gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => onAddPart(r)}
          >
            Refacción
          </VortexButton>
          {r.billingStatus !== 'FACTURADO' && (
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => onBillOrder(r)}
            >
              Timbrar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}
