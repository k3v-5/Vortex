import { Truck, Clock, Play, Check, DollarSign } from 'lucide-react';
import {
  TerminalYardSpottingMovementDto,
  TerminalYardOperationExpenseDto,
  TerminalMovementStatus,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';

export const renderMovementStatusBadge = (status: TerminalMovementStatus) => {
  switch (status) {
    case 'Requested':
      return <VortexStatusBadge status="PENDING" labelOverride="Solicitada" />;
    case 'Assigned':
      return <VortexStatusBadge status="PROCESSING" labelOverride="Asignada" />;
    case 'InProgress':
      return <VortexStatusBadge status="PROCESSING" labelOverride="En Tránsito" />;
    case 'Completed':
      return <VortexStatusBadge status="ON_TIME" labelOverride="Completada" />;
    case 'Cancelled':
      return <VortexStatusBadge status="INACTIVE" labelOverride="Cancelada" />;
    default:
      return <VortexStatusBadge status="INACTIVE" labelOverride={status} />;
  }
};

export const createSpottingColumns = (
  onStart: (move: TerminalYardSpottingMovementDto) => void,
  onComplete: (move: TerminalYardSpottingMovementDto) => void,
  onExpense: (move: TerminalYardSpottingMovementDto) => void
): VortexDataTableColumn<TerminalYardSpottingMovementDto>[] => [
  {
    id: 'folio',
    header: 'Folio / Fecha',
    accessor: (move: TerminalYardSpottingMovementDto) => (
      <div>
        <span className="font-mono font-bold text-[var(--vtx-accentPrimary)] block">
          {move.folio}
        </span>
        <span className="text-[10px] text-[var(--vtx-textMuted)] flex items-center gap-1 mt-0.5">
          <Clock className="w-3 h-3" />
          {new Date(move.requestedAtUtc).toLocaleTimeString('es-MX')}
        </span>
      </div>
    ),
  },
  {
    id: 'movementType',
    header: 'Tipo Movimiento',
    accessor: (move: TerminalYardSpottingMovementDto) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          {move.movementType}
        </span>
        {move.dispatchOrderFolio && (
          <span className="text-[10px] text-[var(--vtx-textMuted)] block">
            Ref: {move.dispatchOrderFolio}
          </span>
        )}
      </div>
    ),
  },
  {
    id: 'unit',
    header: 'Unidad / Remolque',
    accessor: (move: TerminalYardSpottingMovementDto) => (
      <div className="font-bold flex items-center gap-1 text-[var(--vtx-textPrimary)]">
        <Truck className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
        {move.unitOrTrailerIdentifier}
      </div>
    ),
  },
  {
    id: 'route',
    header: 'Origen ➔ Destino',
    accessor: (move: TerminalYardSpottingMovementDto) => (
      <div className="flex items-center gap-1.5 font-medium">
        <span className="px-1.5 py-0.5 rounded bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)]">
          {move.sourceSpotName || 'Punto Entrada'}
        </span>
        <span className="text-[var(--vtx-textMuted)]">➔</span>
        <span className="px-1.5 py-0.5 rounded bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] text-[var(--vtx-semanticOkText)]">
          {move.targetSpotName || 'Rampa Destino'}
        </span>
      </div>
    ),
  },
  {
    id: 'hostler',
    header: 'Operador Mula',
    accessor: (move: TerminalYardSpottingMovementDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">
          {move.hostlerOperatorName}
        </div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">
          Tractor: {move.spotterTruckUnitNumber || 'Mula de Patio'}
        </div>
      </div>
    ),
  },
  {
    id: 'fee',
    header: 'Tarifa Maniobra',
    accessor: (move: TerminalYardSpottingMovementDto) => (
      <div>
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
          ${move.spottingFeeAmount.toFixed(2)} MXN
        </span>
        {move.operationExpenses && move.operationExpenses.length > 0 && (
          <span className="text-[10px] text-[var(--vtx-semanticWarnText)] block">
            +${move.operationExpenses.reduce((acc, curr) => acc + curr.amount, 0).toFixed(2)} en gastos
          </span>
        )}
      </div>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (move: TerminalYardSpottingMovementDto) => renderMovementStatusBadge(move.status),
  },
  {
    id: 'actions',
    header: 'Acciones',
    accessor: (move: TerminalYardSpottingMovementDto) => (
      <div className="flex items-center justify-end gap-1.5">
        {move.status === 'Requested' && (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => onStart(move)}
            icon={Play}
          >
            Iniciar
          </VortexButton>
        )}

        {move.status === 'InProgress' && (
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => onComplete(move)}
            icon={Check}
          >
            Concluir
          </VortexButton>
        )}

        <VortexButton
          variant="ghost"
          size="sm"
          onClick={() => onExpense(move)}
          icon={DollarSign}
        >
          Gasto
        </VortexButton>
      </div>
    ),
  },
];

export const createExpenseColumns = (): VortexDataTableColumn<TerminalYardOperationExpenseDto>[] => [
  {
    id: 'folio',
    header: 'ID / Fecha',
    accessor: (exp: TerminalYardOperationExpenseDto) => (
      <div>
        <span className="font-mono font-bold text-[var(--vtx-accentPrimary)] block">
          #EXP-{exp.id.toString().padStart(4, '0')}
        </span>
        <span className="text-[10px] text-[var(--vtx-textMuted)] flex items-center gap-1 mt-0.5">
          <Clock className="w-3 h-3" />
          {new Date(exp.createdAtUtc).toLocaleDateString('es-MX')}
        </span>
      </div>
    ),
  },
  {
    id: 'type',
    header: 'Concepto / Tipo',
    accessor: (exp: TerminalYardOperationExpenseDto) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)] block">
          {exp.expenseType}
        </span>
        <span className="text-[10px] text-[var(--vtx-textMuted)]">
          Maniobra #{exp.yardSpottingMovementId}
        </span>
      </div>
    ),
  },
  {
    id: 'description',
    header: 'Descripción',
    accessor: (exp: TerminalYardOperationExpenseDto) => (
      <span className="text-[var(--vtx-textSecondary)]">
        {exp.expenseDescription || 'Sin observaciones'}
      </span>
    ),
  },
  {
    id: 'ticket',
    header: 'Comprobante / Ticket',
    accessor: (exp: TerminalYardOperationExpenseDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textPrimary)]">
        {exp.receiptOrTicketNumber || 'S/N'}
      </span>
    ),
  },
  {
    id: 'authorized',
    header: 'Autorizado Por',
    accessor: (exp: TerminalYardOperationExpenseDto) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">
        {exp.authorizedBy || 'Supervisión'}
      </span>
    ),
  },
  {
    id: 'amount',
    header: 'Importe',
    accessor: (exp: TerminalYardOperationExpenseDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
        ${exp.amount.toFixed(2)} {exp.currency}
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus Reembolso',
    accessor: (exp: TerminalYardOperationExpenseDto) => (
      <VortexStatusBadge
        status={exp.isReimbursed ? 'ON_TIME' : 'PENDING'}
        labelOverride={exp.isReimbursed ? 'Reembolsado' : 'Por Liquidar'}
      />
    ),
  },
];
