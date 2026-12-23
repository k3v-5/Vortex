import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import { VortexThemeTokens } from '../../components/vortex/vortex-tokens';
import {
  CommercialAgreementDto,
  RouteRateItemDto,
} from '../../types/modular-engine';

export const getAgreementsColumns = (
  tokens: VortexThemeTokens
): VortexDataTableColumn<CommercialAgreementDto>[] => [
  {
    header: 'Folio',
    render: (a) => (
      <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
        {a.agreementFolio}
      </span>
    ),
  },
  {
    header: 'Cliente / Razón Social',
    render: (a) => (
      <div>
        <div className="font-semibold" style={{ color: tokens.textPrimary }}>{a.customerName}</div>
        <div className="text-xs" style={{ color: tokens.textMuted }}>{a.customerRfc}</div>
      </div>
    ),
  },
  {
    header: 'Tipo',
    render: (a) => <VortexStatusBadge status="CRYO" labelOverride={a.agreementType} />,
  },
  {
    header: 'Moneda',
    render: (a) => (
      <span className="font-medium" style={{ color: tokens.textPrimary }}>
        {a.currency} {a.currency === 'USD' ? `(TC FIX $${a.agreedFixExchangeRate})` : ''}
      </span>
    ),
  },
  {
    header: 'Crédito',
    render: (a) => <span style={{ color: tokens.textPrimary }}>{a.creditDays} días</span>,
  },
  {
    header: 'Diésel Base',
    render: (a) => <span className="font-mono" style={{ color: tokens.textPrimary }}>${a.baseDieselPrice.toFixed(2)}</span>,
  },
  {
    header: 'Cortesía Carga/Descarga',
    render: (a) => <span style={{ color: tokens.textMuted }}>{a.freeGraceHoursLoading}h libre</span>,
  },
  {
    header: 'Estadía/Hr',
    render: (a) => (
      <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
        ${a.layoverHourlyRate.toFixed(2)} {a.currency}/hr
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (a) => (
      <VortexStatusBadge
        status={a.status === 'VIGENTE' ? 'OK' : 'WARN'}
        labelOverride={a.status}
      />
    ),
  },
];

export const getRoutesColumns = (
  tokens: VortexThemeTokens,
  onAuthorizeRoute: (id: number) => void
): VortexDataTableColumn<RouteRateItemDto>[] => [
  {
    header: 'Clave',
    render: (r) => <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>{r.routeCode}</span>,
  },
  {
    header: 'Ruta (Origen → Destino)',
    render: (r) => (
      <div>
        <div className="font-medium" style={{ color: tokens.textPrimary }}>{r.routeDescription}</div>
        <div className="text-xs" style={{ color: tokens.textMuted }}>{r.originCity} → {r.destinationCity}</div>
      </div>
    ),
  },
  {
    header: 'Convenio / Cliente',
    render: (r) => (
      <div>
        <div className="text-xs font-semibold" style={{ color: tokens.accentPrimary }}>{r.agreementFolio}</div>
        <div className="text-xs" style={{ color: tokens.textMuted }}>{r.customerName}</div>
      </div>
    ),
  },
  {
    header: 'Configuración',
    render: (r) => <span className="text-xs" style={{ color: tokens.textMuted }}>{r.vehicleConfiguration}</span>,
  },
  {
    header: 'Distancia',
    render: (r) => <span style={{ color: tokens.textPrimary }}>{r.distanceKm} km</span>,
  },
  {
    header: 'Tarifa Flete Base',
    render: (r) => (
      <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
        ${r.baseFreightRate.toLocaleString()} {r.currency}
      </span>
    ),
  },
  {
    header: 'Casetas IAVE',
    render: (r) => (
      <span className="text-xs" style={{ color: tokens.textMuted }}>
        ${r.tollsAmount.toLocaleString()} {r.tollsIncludedInBaseRate ? '(Incluidas)' : '(Extra)'}
      </span>
    ),
  },
  {
    header: 'Margen %',
    align: 'right',
    render: (r) => {
      const meetsThreshold = r.targetProfitMarginPercentage >= 15;
      return (
        <span
          className="font-bold font-mono"
          style={{ color: meetsThreshold ? tokens.semanticOkText : tokens.semanticCritText }}
        >
          {r.targetProfitMarginPercentage.toFixed(1)}%
        </span>
      );
    },
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (r) => (
      <VortexStatusBadge
        status={r.status === 'ACTIVA' ? 'OK' : 'WARN'}
        labelOverride={r.status}
      />
    ),
  },
  {
    header: 'Acciones',
    align: 'center',
    render: (r) => (
      r.requiresManagerAuthorization ? (
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onAuthorizeRoute(r.id)}
        >
          Autorizar
        </VortexButton>
      ) : null
    ),
  },
];
