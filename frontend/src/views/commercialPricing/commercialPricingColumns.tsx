import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  CommercialPricingQuotationDto,
  PricingRatePerKilometerConfigDto,
  CommercialManeuverRateDto,
  PricingQuotationStatus,
} from '../../types/modular-engine';

export const renderPricingStatusBadge = (status: PricingQuotationStatus) => {
  switch (status) {
    case 'Draft':
      return <VortexStatusBadge status="CRYO" labelOverride="Borrador" />;
    case 'Calculated':
      return <VortexStatusBadge status="INFO" labelOverride="Calculada" />;
    case 'PendingMarginApproval':
      return <VortexStatusBadge status="WARN" labelOverride="Pendiente Aprobación" />;
    case 'Approved':
      return <VortexStatusBadge status="OK" labelOverride="Aprobada" />;
    case 'SentToCustomer':
      return <VortexStatusBadge status="INFO" labelOverride="Enviada Cliente" />;
    case 'AcceptedByCustomer':
      return <VortexStatusBadge status="OK" labelOverride="Aceptada Cliente" />;
    case 'RejectedByCustomer':
      return <VortexStatusBadge status="CRIT" labelOverride="Rechazada" />;
    case 'Expired':
      return <VortexStatusBadge status="WARN" labelOverride="Expirada" />;
    case 'ConvertedToAgreement':
      return <VortexStatusBadge status="OK" labelOverride="Convertida a Convenio" />;
    default:
      return <VortexStatusBadge status="CRYO" labelOverride={String(status)} />;
  }
};

interface ColumnHelpers {
  tokens: any;
  onViewDetail: (q: CommercialPricingQuotationDto) => void;
  onAuthorize: (q: CommercialPricingQuotationDto) => void;
  onReject: (q: CommercialPricingQuotationDto) => void;
  onConvertToAgreement: (q: CommercialPricingQuotationDto) => void;
}

export const getQuotationsColumns = ({
  tokens,
  onViewDetail,
  onAuthorize,
  onConvertToAgreement,
}: ColumnHelpers): VortexDataTableColumn<CommercialPricingQuotationDto>[] => [
  {
    header: 'Folio / Fecha',
    render: (q) => (
      <div>
        <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
          {q.quotationFolio}
        </span>
        <span className="block text-xs" style={{ color: tokens.textMuted }}>
          {new Date(q.quotationDateUtc).toLocaleDateString('es-MX')}
        </span>
      </div>
    ),
  },
  {
    header: 'Cliente',
    render: (q) => (
      <div>
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>
          {q.customerName}
        </span>
        <span className="block text-xs font-mono" style={{ color: tokens.textMuted }}>
          {q.customerCode}
        </span>
      </div>
    ),
  },
  {
    header: 'Ruta & Equipo',
    render: (q) => (
      <div>
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {q.originLocationName} → {q.destinationLocationName}
        </span>
        <span className="block text-xs" style={{ color: tokens.textMuted }}>
          {q.distanceKm} km | {q.vehicleConfigurationType} ({q.weightTons} T)
        </span>
      </div>
    ),
  },
  {
    header: 'Flete Ofertado',
    align: 'right',
    render: (q) => (
      <div>
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          ${q.totalFreightOffered.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {q.currency}
        </span>
        <span className="block text-xs" style={{ color: tokens.textMuted }}>
          Base: ${q.baseFreightPrice.toLocaleString('es-MX')}
        </span>
      </div>
    ),
  },
  {
    header: 'Margen %',
    align: 'right',
    render: (q) => (
      <div>
        <span
          className="font-mono font-bold"
          style={{
            color:
              q.quotedMarginPercent < (q.targetMarginPercent || 15)
                ? tokens.semanticWarnText
                : tokens.semanticOkText,
          }}
        >
          {q.quotedMarginPercent.toFixed(2)}%
        </span>
        <span className="block text-xs" style={{ color: tokens.textMuted }}>
          Obj: {q.targetMarginPercent}%
        </span>
      </div>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (q) => renderPricingStatusBadge(q.status),
  },
  {
    header: 'Vigencia',
    align: 'center',
    render: (q) => (
      <span className="text-xs" style={{ color: tokens.textMuted }}>
        {new Date(q.expirationDateUtc).toLocaleDateString('es-MX')}
      </span>
    ),
  },
  {
    header: 'Acciones',
    align: 'center',
    render: (q) => (
      <div className="flex items-center justify-center gap-1.5">
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onViewDetail(q)}
        >
          Detalle
        </VortexButton>

        {q.status === 'PendingMarginApproval' && (
          <VortexButton
            size="xs"
            variant="primary"
            onClick={() => onAuthorize(q)}
          >
            Autorizar
          </VortexButton>
        )}

        {(q.status === 'Approved' || q.status === 'AcceptedByCustomer') && (
          <VortexButton
            size="xs"
            variant="secondary"
            onClick={() => onConvertToAgreement(q)}
          >
            Convenio
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const getAuthorizationsTableColumns = ({
  tokens,
  onAuthorize,
  onReject,
}: ColumnHelpers): VortexDataTableColumn<CommercialPricingQuotationDto>[] => [
  {
    header: 'Folio / Fecha',
    render: (q) => (
      <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
        {q.quotationFolio}
      </span>
    ),
  },
  {
    header: 'Cliente',
    render: (q) => (
      <div>
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>
          {q.customerName}
        </span>
        <span className="block text-xs" style={{ color: tokens.textMuted }}>
          {q.originLocationName} → {q.destinationLocationName}
        </span>
      </div>
    ),
  },
  {
    header: 'Flete Ofrecido',
    align: 'right',
    render: (q) => (
      <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
        ${q.totalFreightOffered.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {q.currency}
      </span>
    ),
  },
  {
    header: 'Costo Estimado',
    align: 'right',
    render: (q) => (
      <span className="font-mono" style={{ color: tokens.textMuted }}>
        ${q.estimatedTotalCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {q.currency}
      </span>
    ),
  },
  {
    header: 'Margen Cotizado',
    align: 'right',
    render: (q) => (
      <span className="font-mono font-bold" style={{ color: tokens.semanticCritText }}>
        {q.quotedMarginPercent.toFixed(2)}%
      </span>
    ),
  },
  {
    header: 'Margen Meta',
    align: 'right',
    render: (q) => (
      <span className="font-mono font-semibold" style={{ color: tokens.textPrimary }}>
        {q.targetMarginPercent ? `${q.targetMarginPercent.toFixed(2)}%` : '15.00%'}
      </span>
    ),
  },
  {
    header: 'Acciones Dictamen',
    align: 'center',
    render: (q) => (
      <div className="flex items-center justify-center gap-2">
        <VortexButton
          size="xs"
          variant="primary"
          onClick={() => onAuthorize(q)}
        >
          Autorizar
        </VortexButton>
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onReject(q)}
        >
          Rechazar
        </VortexButton>
      </div>
    ),
  },
];

export const getRateConfigsColumns = (tokens: any): VortexDataTableColumn<PricingRatePerKilometerConfigDto>[] => [
  {
    header: 'Regla / Tipo',
    render: (r) => (
      <div>
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>
          {r.rateName}
        </span>
        <span className="block text-[10px]" style={{ color: tokens.textMuted }}>
          {r.vehicleConfigType}
        </span>
      </div>
    ),
  },
  {
    header: 'Rango KM',
    align: 'center',
    render: (r) => `${r.minDistanceKm} - ${r.maxDistanceKm} km`,
  },
  {
    header: 'Cargado $/KM',
    align: 'right',
    render: (r) => (
      <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
        ${r.ratePerKmLoaded.toFixed(2)} {r.currency}
      </span>
    ),
  },
  {
    header: 'Vacío $/KM',
    align: 'right',
    render: (r) => (
      <span className="font-mono" style={{ color: tokens.textMuted }}>
        ${r.ratePerKmEmpty.toFixed(2)}
      </span>
    ),
  },
  {
    header: 'Estado',
    align: 'center',
    render: () => <VortexStatusBadge status="OK" labelOverride="Activa" />,
  },
];

export const getManeuverRatesColumns = (tokens: any): VortexDataTableColumn<CommercialManeuverRateDto>[] => [
  {
    header: 'Código / Servicio',
    render: (m) => (
      <div>
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>
          {m.maneuverDescription}
        </span>
        <span className="block text-[10px] font-mono" style={{ color: tokens.textMuted }}>
          {m.maneuverCode}
        </span>
      </div>
    ),
  },
  {
    header: 'Costo Base',
    align: 'right',
    render: (m) => (
      <span className="font-mono" style={{ color: tokens.textMuted }}>
        ${m.baseCost.toFixed(2)} {m.currency}
      </span>
    ),
  },
  {
    header: 'Venta Sugerida',
    align: 'right',
    render: (m) => (
      <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
        ${m.suggestedSellingPrice.toFixed(2)} {m.currency}
      </span>
    ),
  },
  {
    header: 'HazMat %',
    align: 'center',
    render: (m) => (
      <span className="font-bold" style={{ color: tokens.semanticWarnText }}>
        +{m.hazmatSurchargePercent}%
      </span>
    ),
  },
];
