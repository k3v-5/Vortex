import { useMemo } from 'react';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  ExternalRepairWorkOrderDto,
  ShopBayAppointmentCalendarDto,
} from '../../types/modular-engine';
import { ShieldCheck, MapPin } from 'lucide-react';

interface OrderColumnsProps {
  onAuthorizeOrder: (order: ExternalRepairWorkOrderDto) => void;
  onCompleteOrder: (order: ExternalRepairWorkOrderDto) => void;
  onConfirmAppt: (appt: ShopBayAppointmentCalendarDto) => void;
  onReceiveUnit: (appt: ShopBayAppointmentCalendarDto) => void;
}

export const useWorkshopExternalOrderColumns = ({
  onAuthorizeOrder,
  onCompleteOrder,
  onConfirmAppt,
  onReceiveUnit,
}: OrderColumnsProps) => {
  const orderColumns: VortexDataTableColumn<ExternalRepairWorkOrderDto>[] = useMemo(() => [
    {
      id: 'folio',
      header: 'Folio',
      accessor: 'workOrderFolio',
      render: (order: ExternalRepairWorkOrderDto) => (
        <div>
          <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{order.workOrderFolio}</span>
          {order.selloDigitalSha256 && (
            <div className="text-[10px] text-[var(--vtx-semanticOkText)] flex items-center gap-1 mt-0.5" title={`Folio de Control: ${order.selloDigitalSha256}`}>
              <ShieldCheck className="w-3 h-3" /> Sellada Cripto
            </div>
          )}
        </div>
      ),
    },
    {
      id: 'tractor',
      header: 'Tractocamión',
      render: (order: ExternalRepairWorkOrderDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{order.tractorEconomicNumber}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Placas: {order.tractorPlate} | {order.currentOdometerKm.toLocaleString()} km</div>
        </div>
      ),
    },
    {
      id: 'vendor',
      header: 'Proveedor Externo',
      render: (order: ExternalRepairWorkOrderDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{order.vendorName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">RFC: {order.vendorRfc} | Tel: {order.vendorContactPhone}</div>
        </div>
      ),
    },
    {
      id: 'failure',
      header: 'Falla Reportada y Ubicación',
      render: (order: ExternalRepairWorkOrderDto) => (
        <div className="max-w-xs">
          <div className="truncate font-medium text-[var(--vtx-textSecondary)]" title={order.failureDescription}>{order.failureDescription}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] flex items-center gap-1 mt-0.5">
            <MapPin className="w-3 h-3 shrink-0" /> {order.failureLocationHighway}
          </div>
        </div>
      ),
    },
    {
      id: 'budget',
      header: 'Presupuesto / Real',
      render: (order: ExternalRepairWorkOrderDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">${order.authorizedBudgetMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</div>
          {order.actualCostMxn > 0 && (
            <div className="text-xs text-[var(--vtx-semanticOkText)] font-medium">Real: ${order.actualCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
          )}
        </div>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (order: ExternalRepairWorkOrderDto) => {
        const variant = (order.status === 'AUTORIZADA' || order.status === 'EN_TALLER_EXTERNO')
          ? 'info'
          : (order.status === 'CONCLUIDA' || order.status === 'CONCILIADA_CXP')
          ? 'success'
          : 'warning';
        return <VortexStatusBadge status={variant} labelOverride={order.status} />;
      },
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (order: ExternalRepairWorkOrderDto) => (
        <div className="flex items-center justify-center gap-2">
          {order.status === 'GENERADA' && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => onAuthorizeOrder(order)}
            >
              Autorizar
            </VortexButton>
          )}
          {(order.status === 'AUTORIZADA' || order.status === 'EN_TALLER_EXTERNO') && (
            <VortexButton
              variant="success"
              size="xs"
              onClick={() => onCompleteOrder(order)}
            >
              Concluir/CXP
            </VortexButton>
          )}
        </div>
      ),
    },
  ], [onAuthorizeOrder, onCompleteOrder]);

  const appointmentColumns: VortexDataTableColumn<ShopBayAppointmentCalendarDto>[] = useMemo(() => [
    {
      id: 'folio',
      header: 'Folio Cita',
      accessor: 'appointmentFolio',
      render: (appt: ShopBayAppointmentCalendarDto) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{appt.appointmentFolio}</span>,
    },
    {
      id: 'tractor',
      header: 'Unidad Tracto',
      render: (appt: ShopBayAppointmentCalendarDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{appt.tractorEconomicNumber}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Placas: {appt.tractorPlate}</div>
        </div>
      ),
    },
    {
      id: 'workshop',
      header: 'Taller / Bahía',
      accessor: 'workshopName',
      render: (appt: ShopBayAppointmentCalendarDto) => <span className="font-medium text-[var(--vtx-textSecondary)]">{appt.workshopName}</span>,
    },
    {
      id: 'scheduledDate',
      header: 'Fecha Programada',
      render: (appt: ShopBayAppointmentCalendarDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{new Date(appt.scheduledDateUtc).toLocaleString()}</span>,
    },
    {
      id: 'duration',
      header: 'Duración Est.',
      render: (appt: ShopBayAppointmentCalendarDto) => <span className="font-medium">{appt.estimatedDurationHours} hrs</span>,
    },
    {
      id: 'reasonStatus',
      header: 'Motivo / Estatus',
      render: (appt: ShopBayAppointmentCalendarDto) => {
        const variant = appt.status === 'CONFIRMADA'
          ? 'info'
          : appt.status === 'EN_PROCESO'
          ? 'success'
          : 'warning';
        return (
          <div>
            <div className="text-xs text-[var(--vtx-textSecondary)] font-medium">{appt.reasonCategory}</div>
            <div className="mt-1">
              <VortexStatusBadge status={variant} labelOverride={appt.status} />
            </div>
          </div>
        );
      },
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (appt: ShopBayAppointmentCalendarDto) => (
        <div className="flex items-center justify-center gap-2">
          {!appt.isConfirmed && (
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => onConfirmAppt(appt)}
            >
              Confirmar Bahía
            </VortexButton>
          )}
          {appt.isConfirmed && !appt.isReceived && (
            <VortexButton
              variant="success"
              size="xs"
              onClick={() => onReceiveUnit(appt)}
            >
              Recibir en Bahía
            </VortexButton>
          )}
        </div>
      ),
    },
  ], [onConfirmAppt, onReceiveUnit]);

  return {
    orderColumns,
    appointmentColumns,
  };
};
