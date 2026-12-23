import { ArrowRightLeft, Play, Ban, CheckSquare } from 'lucide-react';
import { VortexButton, VortexStatusBadge, VortexDataTableColumn } from '../../components/vortex';
import type { YardMovementOrderDto } from '../../types/modular-engine';

interface MovementColumnActions {
  onStart: (movement: YardMovementOrderDto) => void;
  onCancel: (id: number, folio: string) => void;
  onComplete: (movement: YardMovementOrderDto) => void;
}

export function createMovementColumns(actions: MovementColumnActions): VortexDataTableColumn<YardMovementOrderDto>[] {
  return [
    {
      id: 'movementFolio',
      header: 'Folio Maniobra',
      accessor: 'movementFolio',
      render: (m: YardMovementOrderDto) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{m.movementFolio}</span>,
    },
    {
      id: 'unitOrTrailer',
      header: 'Unidad / Remolque',
      render: (m: YardMovementOrderDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{m.unitOrTrailerIdentifier}</div>
          {m.containerOrBooking && (
            <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{m.containerOrBooking}</div>
          )}
        </div>
      ),
    },
    {
      id: 'route',
      header: 'Ruta Interna',
      render: (m: YardMovementOrderDto) => (
        <div className="flex items-center gap-1.5 text-xs font-medium">
          <span className="px-2 py-0.5 bg-[var(--vtx-bgElevated)] rounded text-[var(--vtx-textPrimary)]">{m.originSlotCode}</span>
          <ArrowRightLeft className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
          <span className="px-2 py-0.5 bg-[var(--vtx-semanticCryoBg)] rounded text-[var(--vtx-semanticCryoText)]">{m.destinationSlotCode}</span>
        </div>
      ),
    },
    {
      id: 'reason',
      header: 'Motivo',
      render: (m: YardMovementOrderDto) => <span className="text-xs text-[var(--vtx-textSecondary)]">{m.movementReason.replace('_', ' ')}</span>,
    },
    {
      id: 'muleOperator',
      header: 'Tracto Mula / Operador',
      render: (m: YardMovementOrderDto) => (
        <div>
          <div className="text-xs font-medium text-[var(--vtx-textPrimary)]">{m.yardMuleEconomicNumber || 'Sin mula asignada'}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{m.yardOperatorFullName}</div>
        </div>
      ),
    },
    {
      id: 'cycleCost',
      header: 'Ciclo & Costo',
      render: (m: YardMovementOrderDto) => (
        <div>
          <div className="text-xs font-semibold text-[var(--vtx-textPrimary)]">${m.costAmount.toFixed(2)}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{m.cycleDurationMinutes} min ciclo</div>
        </div>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (m: YardMovementOrderDto) => {
        const variant = m.status === 'COMPLETADO'
          ? 'success'
          : m.status === 'EN_CURSO'
          ? 'info'
          : m.status === 'CANCELADO'
          ? 'danger'
          : 'warning';
        return <VortexStatusBadge status={variant} labelOverride={m.status} />;
      },
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (m: YardMovementOrderDto) => (
        <div className="flex justify-end gap-1">
          {m.status === 'PROGRAMADO' && (
            <>
              <VortexButton
                variant="ghost"
                size="xs"
                icon={Play}
                title="Iniciar Maniobra"
                onClick={() => actions.onStart(m)}
              />
              <VortexButton
                variant="ghost"
                size="xs"
                icon={Ban}
                title="Cancelar Maniobra"
                onClick={() => actions.onCancel(m.id, m.movementFolio)}
              />
            </>
          )}
          {m.status === 'EN_CURSO' && (
            <VortexButton
              variant="success"
              size="xs"
              icon={CheckSquare}
              onClick={() => actions.onComplete(m)}
            >
              Finalizar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}
