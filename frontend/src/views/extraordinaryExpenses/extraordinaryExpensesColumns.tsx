import { CheckCircle, XCircle } from 'lucide-react';
import type { ExtraordinaryExpenseDto } from './types';
import {
  VortexButton,
  VortexCheckbox,
  type VortexDataTableColumn,
} from '../../components/vortex';

export const getStatusBadge = (status: number) => {
  switch (status) {
    case 1:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">Pendiente Autorizar</span>;
    case 2:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">Autorizado</span>;
    case 3:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">Rechazado</span>;
    case 4:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">En Recibo</span>;
    case 5:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)] border border-[var(--vtx-borderDefault)]">Cancelado</span>;
    default:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">Desconocido</span>;
  }
};

export const getExpensesColumns = (
  onViewDetail: (exp: ExtraordinaryExpenseDto) => void
): VortexDataTableColumn<ExtraordinaryExpenseDto>[] => [
  {
    header: 'Folio',
    key: 'folio',
    render: (exp) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{exp.folio}</span>,
  },
  {
    header: 'Fecha',
    key: 'expenseDateUtc',
    render: (exp) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(exp.expenseDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Concepto',
    key: 'conceptName',
    render: (exp) => <span className="font-medium text-[var(--vtx-textPrimary)]">{exp.conceptName}</span>,
  },
  {
    header: 'Operador',
    key: 'driverFullName',
    render: (exp) => <span className="text-[var(--vtx-textSecondary)]">{exp.driverFullName}</span>,
  },
  {
    header: 'Unidad / Viaje',
    key: 'unitTrip',
    render: (exp) => (
      <div className="text-xs text-[var(--vtx-textSecondary)]">
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{exp.tractorUnitCode || 'N/A'}</div>
        <div>{exp.tripFolio || 'Sin viaje'}</div>
      </div>
    ),
  },
  {
    header: 'Monto',
    key: 'amount',
    align: 'right',
    render: (exp) => (
      <span className={`font-bold ${exp.expenseType === -1 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textPrimary)]'}`}>
        {exp.expenseType === -1 ? '-' : ''}${exp.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    key: 'status',
    align: 'center',
    render: (exp) => getStatusBadge(exp.status),
  },
  {
    header: 'Autorizado Por',
    key: 'authorizedBy',
    render: (exp) => (
      <div className="text-xs text-[var(--vtx-textSecondary)]">
        {exp.authorizedBy ? (
          <div>
            <span className="font-semibold">{exp.authorizedBy}</span>
            {exp.digitalSignatureSha256 && (
              <div className="text-[10px] text-[var(--vtx-semanticCryoText)] font-mono" title={exp.digitalSignatureSha256}>
                Control ✓
              </div>
            )}
          </div>
        ) : (
          <span className="text-[var(--vtx-textMuted)] italic">Pendiente</span>
        )}
      </div>
    ),
  },
  {
    header: 'Acciones',
    key: 'actions',
    align: 'center',
    render: (exp) => (
      <VortexButton
        variant="secondary"
        size="xs"
        onClick={() => onViewDetail(exp)}
      >
        Ver Detalle
      </VortexButton>
    ),
  },
];

export const getAuthorizationColumns = (
  selectedExpenseIds: number[],
  pendingExpenses: ExtraordinaryExpenseDto[],
  onSelectAll: (checked: boolean) => void,
  onSelectRow: (id: number, checked: boolean) => void,
  onOpenAuthorizeModal: (exp: ExtraordinaryExpenseDto, approved: boolean) => void
): VortexDataTableColumn<ExtraordinaryExpenseDto>[] => [
  {
    header: (
      <VortexCheckbox
        checked={selectedExpenseIds.length > 0 && selectedExpenseIds.length === pendingExpenses.length}
        onChange={onSelectAll}
      />
    ),
    key: 'select',
    align: 'center',
    width: '48px',
    render: (exp) => {
      const isSelected = selectedExpenseIds.includes(exp.id);
      return (
        <VortexCheckbox
          checked={isSelected}
          onChange={(checked) => onSelectRow(exp.id, checked)}
        />
      );
    },
  },
  {
    header: 'Folio',
    key: 'folio',
    render: (exp) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{exp.folio}</span>,
  },
  {
    header: 'Fecha',
    key: 'expenseDateUtc',
    render: (exp) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(exp.expenseDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Concepto',
    key: 'conceptName',
    render: (exp) => <span className="font-medium text-[var(--vtx-textPrimary)]">{exp.conceptName}</span>,
  },
  {
    header: 'Operador',
    key: 'driverFullName',
    render: (exp) => <span className="text-[var(--vtx-textSecondary)]">{exp.driverFullName}</span>,
  },
  {
    header: 'Unidad / Viaje',
    key: 'unitTrip',
    render: (exp) => (
      <div className="text-xs text-[var(--vtx-textSecondary)]">
        <div>{exp.tractorUnitCode}</div>
        <div>{exp.tripFolio}</div>
      </div>
    ),
  },
  {
    header: 'Monto',
    key: 'amount',
    align: 'right',
    render: (exp) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">
        ${exp.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Justificación / Ticket',
    key: 'notes',
    render: (exp) => (
      <div className="text-xs text-[var(--vtx-textSecondary)] max-w-xs truncate">
        <div>{exp.notes}</div>
        {exp.proofTicketReference && (
          <span className="text-[var(--vtx-semanticWarnText)] font-mono">Ref: {exp.proofTicketReference}</span>
        )}
      </div>
    ),
  },
  {
    header: 'Acciones',
    key: 'actions',
    align: 'center',
    render: (exp) => (
      <div className="flex items-center justify-center gap-1.5">
        <VortexButton
          variant="success"
          size="xs"
          onClick={() => onOpenAuthorizeModal(exp, true)}
          icon={CheckCircle}
        >
          Aprobar
        </VortexButton>
        <VortexButton
          variant="danger"
          size="xs"
          onClick={() => onOpenAuthorizeModal(exp, false)}
          icon={XCircle}
        >
          Rechazar
        </VortexButton>
      </div>
    ),
  },
];
