import { Eye, Receipt, DollarSign, CheckCircle2, CreditCard, Fuel } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import { TripSettlementSummary } from '../../types/modular-engine';

interface ThemeTokens {
  textPrimary: string;
  textSecondary: string;
  textMuted: string;
  bgElevated: string;
  semanticOkText: string;
  semanticWarnText: string;
  semanticCritText: string;
  accentPrimary: string;
}

export const getStatusBadge = (status: string) => {
  switch (status) {
    case 'BORRADOR':
      return <VortexStatusBadge status="DRAFT" labelOverride="Borrador" size="sm" />;
    case 'EN_REVISION':
      return <VortexStatusBadge status="WARNING" labelOverride="En Revisión" size="sm" />;
    case 'AUTORIZADA':
      return <VortexStatusBadge status="APPROVED" labelOverride="Autorizada" size="sm" />;
    case 'PAGADA':
      return <VortexStatusBadge status="COMPLETED" labelOverride="Pagada" size="sm" />;
    case 'CANCELADA':
      return <VortexStatusBadge status="REJECTED" labelOverride="Cancelada" size="sm" />;
    default:
      return <VortexStatusBadge status="DRAFT" labelOverride={status} size="sm" />;
  }
};

export const getAuditStatusBadge = (status?: string) => {
  switch (status) {
    case 'EXCELENCIA_BONIFICABLE':
      return <VortexStatusBadge status="COMPLETED" labelOverride="Bono de Rendimiento" size="sm" />;
    case 'CONFORME':
    case 'CONFORME_ESTRICTO':
      return <VortexStatusBadge status="ACTIVE" labelOverride="Dentro de Meta" size="sm" />;
    case 'SOBRECONSUMO_PENALIZABLE':
    case 'SOBRECONSUMO_ESTRICTO':
      return <VortexStatusBadge status="CRITICAL" labelOverride="Sobreconsumo" size="sm" />;
    default:
      return <VortexStatusBadge status="DRAFT" labelOverride="Cargas Pendientes" size="sm" />;
  }
};

export const getSettlementColumns = (
  tokens: ThemeTokens,
  onViewDetail: (id: number) => void,
  onAddExpense: (id: number) => void,
  onAddAdvance: (id: number) => void,
  onAuthorize: (id: number) => void,
  onDisburse: (id: number) => void,
  onAuditFuel: (id: number) => void
) => [
  {
    key: 'folio',
    header: 'Folio',
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.textPrimary }} className="font-mono font-bold">
        {s.folio}
      </span>
    ),
  },
  {
    key: 'order',
    header: 'Orden N.º',
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.textMuted }} className="font-mono">
        {s.assignmentOrderFolio}
      </span>
    ),
  },
  {
    key: 'driver',
    header: 'Operador',
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.textPrimary }} className="font-medium">
        {s.operatorName}
      </span>
    ),
  },
  {
    key: 'unit',
    header: 'Unidad',
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.textSecondary }} className="font-mono">
        {s.unitEconomicNumber}
      </span>
    ),
  },
  {
    key: 'distance',
    header: 'Distancia',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.textSecondary }} className="font-mono">
        {s.totalKmTraveled.toLocaleString()} km
      </span>
    ),
  },
  {
    key: 'baseFreight',
    header: 'Flete Base',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.semanticOkText }} className="font-mono">
        ${s.baseFreightAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'expenses',
    header: 'Gastos',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.accentPrimary }} className="font-mono">
        ${s.totalExpensesAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'advances',
    header: 'Anticipos',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.semanticWarnText }} className="font-mono">
        -${s.totalAdvancesAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'dieselDed',
    header: 'Desc. Diésel',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.semanticCritText }} className="font-mono font-semibold">
        {s.fuelDeductionAmount > 0
          ? `-$${s.fuelDeductionAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}`
          : '$0.00'}
      </span>
    ),
  },
  {
    key: 'netPay',
    header: 'Neto a Pagar',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => (
      <span
        style={{
          color: tokens.textPrimary,
          backgroundColor: tokens.bgElevated,
        }}
        className="px-2 py-1 rounded font-mono font-bold"
      >
        ${s.netAmountToPay.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center' as const,
    render: (s: TripSettlementSummary) => getStatusBadge(s.status),
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'center' as const,
    render: (s: TripSettlementSummary) => (
      <div className="flex items-center justify-center space-x-1">
        <VortexButton
          variant="ghost"
          size="xs"
          onClick={() => onViewDetail(s.id)}
          icon={Eye}
        >
          Ver
        </VortexButton>

        {s.status !== 'AUTORIZADA' && s.status !== 'PAGADA' && (
          <>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => onAddExpense(s.id)}
              icon={Receipt}
            >
              Gasto
            </VortexButton>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => onAddAdvance(s.id)}
              icon={DollarSign}
            >
              Anticipo
            </VortexButton>
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => onAuthorize(s.id)}
              icon={CheckCircle2}
            >
              Autorizar
            </VortexButton>
          </>
        )}

        {s.status === 'AUTORIZADA' && (
          <VortexButton
            variant="cryo"
            size="xs"
            onClick={() => onDisburse(s.id)}
            icon={CreditCard}
          >
            Dispersar
          </VortexButton>
        )}

        <VortexButton
          variant="ghost"
          size="xs"
          onClick={() => onAuditFuel(s.id)}
          icon={Fuel}
        >
          Auditar
        </VortexButton>
      </div>
    ),
  },
];
