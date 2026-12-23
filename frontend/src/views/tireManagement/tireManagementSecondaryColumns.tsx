import { CheckCircle2 } from 'lucide-react';
import { VortexDataTableColumn, VortexStatusBadge, VortexButton } from '../../components/vortex';
import { VehicleTireRetreadOrderDto } from '../../types/modular-engine';

export interface RetreadColumnsParams {
  onReceive: (order: VehicleTireRetreadOrderDto) => void;
}

export const createRetreadColumns = ({
  onReceive,
}: RetreadColumnsParams): VortexDataTableColumn<VehicleTireRetreadOrderDto>[] => [
  {
    id: 'retreadFolio',
    header: 'Folio Orden',
    render: (order) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{order.retreadFolio}</span>
    ),
  },
  {
    id: 'tireCode',
    header: 'Neumático Casco',
    render: (order) => (
      <div>
        <div className="font-semibold text-[var(--vtx-semanticCryoText)]">{order.tireCode}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{order.dotSerialNumber}</div>
      </div>
    ),
  },
  {
    id: 'supplier',
    header: 'Planta Renovadora',
    render: (order) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">{order.retreadSupplierName}</span>
    ),
  },
  {
    id: 'pattern',
    header: 'Banda / Profundidad',
    render: (order) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{order.treadPatternName}</div>
        <div className="text-xs text-[var(--vtx-semanticCritText)] font-semibold">{order.targetTreadDepthMm} mm objetivo</div>
      </div>
    ),
  },
  {
    id: 'cost',
    header: 'Costo Renovado',
    render: (order) => (
      <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
        ${order.retreadCost.toLocaleString()} MXN
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus Orden',
    render: (order) => (
      <VortexStatusBadge
        status={
          order.status === 'RECIBIDO_APROBADO'
            ? 'success'
            : order.status === 'CASCO_RECHAZADO_ESTRUCTURAL'
            ? 'danger'
            : 'warning'
        }
        labelOverride={order.status}
      />
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'right',
    render: (order) => (
      <div className="flex items-center justify-end">
        {order.status === 'EN_PROCESO_PLANTA' && (
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onReceive(order)}
          >
            Recibir en Taller
          </VortexButton>
        )}
        {order.status === 'RECIBIDO_APROBADO' && (
          <span className="text-xs text-[var(--vtx-semanticOkText)] font-semibold flex items-center justify-end gap-1">
            <CheckCircle2 className="w-3.5 h-3.5" />
            Revitalizada
          </span>
        )}
      </div>
    ),
  },
];
