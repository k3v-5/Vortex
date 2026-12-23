import {
  VortexButton,
  VortexCheckbox,
  VortexStatusBadge,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  FuelDispensationSummary,
  FuelEcmPerformanceAudit,
  ExternalFuelCardTransaction,
} from '../../types/modular-engine';
import type { FuelDieselAuditState } from './useFuelDieselAuditState';

export const getEcmColumns = (
  state: FuelDieselAuditState
): VortexDataTableColumn<FuelEcmPerformanceAudit>[] => [
  {
    key: 'unit',
    header: 'Unidad',
    render: (a: FuelEcmPerformanceAudit) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">{a.tractorEconomicNumber}</span>
    ),
  },
  {
    key: 'operator',
    header: 'Operador',
    render: (a: FuelEcmPerformanceAudit) => <span className="text-[var(--vtx-textSecondary)]">{a.driverFullName}</span>,
  },
  {
    key: 'targetYield',
    header: 'Meta (km/L)',
    align: 'right',
    render: (a: FuelEcmPerformanceAudit) => (
      <span className="text-[var(--vtx-textSecondary)]">{a.routeTargetKmPerLiter.toFixed(2)}</span>
    ),
  },
  {
    key: 'measuredYield',
    header: 'ECM Medido',
    align: 'right',
    render: (a: FuelEcmPerformanceAudit) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">{a.ecmMeasuredKmPerLiter.toFixed(2)}</span>
    ),
  },
  {
    key: 'variance',
    header: 'Varianza (%)',
    align: 'right',
    render: (a: FuelEcmPerformanceAudit) => (
      <span className={`font-bold ${a.variancePercentage < 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
        {a.variancePercentage.toFixed(2)}%
      </span>
    ),
  },
  {
    key: 'suspectedTheft',
    header: 'Sospecha Ordeña',
    align: 'right',
    render: (a: FuelEcmPerformanceAudit) => (
      <span className="font-bold text-[var(--vtx-semanticCritText)]">
        {a.fuelTheftSuspectedLiters > 0 ? `${a.fuelTheftSuspectedLiters.toFixed(2)} L` : '0 L'}
      </span>
    ),
  },
  {
    key: 'classification',
    header: 'Clasificación',
    align: 'center',
    render: (a: FuelEcmPerformanceAudit) => <VortexStatusBadge status={a.anomalyClassification} />,
  },
  {
    key: 'investigated',
    header: 'Investigado',
    align: 'center',
    render: (a: FuelEcmPerformanceAudit) => (
      <span
        className={`text-xs px-2 py-0.5 rounded-full font-medium ${
          a.isInvestigated ? 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] font-bold'
        }`}
      >
        {a.isInvestigated ? 'SI' : 'PENDIENTE'}
      </span>
    ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (a: FuelEcmPerformanceAudit) =>
      !a.isInvestigated ? (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => {
            state.setSelectedAuditRecord(a);
            state.setInvestigateForm({
              auditRecordId: a.id,
              investigationNotes: '',
              newClassification: 'SOBRECONSUMO_MECANICO',
              investigatedByUsername: 'ING_MANTENIMIENTO',
            });
            state.setShowInvestigateModal(true);
          }}
        >
          Dictaminar
        </VortexButton>
      ) : null,
  },
];

export const getReconciliationGridColumns = (
  state: FuelDieselAuditState
): VortexDataTableColumn<FuelDispensationSummary>[] => [
  {
    key: 'select',
    header: 'Selección',
    align: 'center',
    render: (d: FuelDispensationSummary) => (
      <VortexCheckbox
        checked={state.selectedDispensationsForRecon.includes(d.id)}
        disabled={d.isReconciledWithVendorInvoice}
        onChange={(checked) => {
          if (checked) {
            state.setSelectedDispensationsForRecon((prev) => [...prev, d.id]);
          } else {
            state.setSelectedDispensationsForRecon((prev) => prev.filter((id) => id !== d.id));
          }
        }}
      />
    ),
  },
  {
    key: 'ticket',
    header: 'Folio Ticket',
    render: (d: FuelDispensationSummary) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">{d.dispensationTicketFolio}</span>
    ),
  },
  {
    key: 'date',
    header: 'Fecha Despacho',
    render: (d: FuelDispensationSummary) => (
      <span className="text-[var(--vtx-textSecondary)]">{new Date(d.dispensedAtUtc).toLocaleDateString()}</span>
    ),
  },
  {
    key: 'liters',
    header: 'Litros',
    align: 'right',
    render: (d: FuelDispensationSummary) => <span className="font-medium text-[var(--vtx-textPrimary)]">{d.dispensedLiters} L</span>,
  },
  {
    key: 'amount',
    header: 'Importe Carga ($)',
    align: 'right',
    render: (d: FuelDispensationSummary) => (
      <span className="font-semibold text-[var(--vtx-textSecondary)]">
        ${d.totalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'invoice',
    header: 'Factura CFDI CXP',
    align: 'center',
    render: (d: FuelDispensationSummary) => (
      <span className="font-mono text-xs text-[var(--vtx-semanticCritText)] font-semibold">{d.reconciledInvoiceFolio || '—'}</span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (d: FuelDispensationSummary) => (
      <VortexStatusBadge status={d.isReconciledWithVendorInvoice ? 'CONCILIADO' : 'PENDIENTE'} />
    ),
  },
];

export const getExternalCardColumns = (): VortexDataTableColumn<ExternalFuelCardTransaction>[] => [
  {
    key: 'provider',
    header: 'Proveedor',
    render: (c: ExternalFuelCardTransaction) => (
      <span className="text-xs bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-2 py-0.5 rounded font-bold">
        {c.providerCardType}
      </span>
    ),
  },
  {
    key: 'card',
    header: 'Tarjeta / Auth',
    render: (c: ExternalFuelCardTransaction) => (
      <span className="text-[var(--vtx-textSecondary)] font-mono text-xs">
        {c.cardNumberMasked} <span className="text-[var(--vtx-textMuted)]">({c.authorizationNumber})</span>
      </span>
    ),
  },
  {
    key: 'merchant',
    header: 'Establecimiento',
    render: (c: ExternalFuelCardTransaction) => <span className="text-[var(--vtx-textSecondary)]">{c.merchantEstablishmentName}</span>,
  },
  {
    key: 'city',
    header: 'Ciudad / Plaza',
    render: (c: ExternalFuelCardTransaction) => <span className="text-[var(--vtx-textSecondary)]">{c.merchantLocationCity}</span>,
  },
  {
    key: 'liters',
    header: 'Litros',
    align: 'right',
    render: (c: ExternalFuelCardTransaction) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">{c.litersPurchased.toFixed(2)} L</span>
    ),
  },
  {
    key: 'total',
    header: 'Total ($)',
    align: 'right',
    render: (c: ExternalFuelCardTransaction) => (
      <span className="font-semibold text-[var(--vtx-textSecondary)]">
        ${c.totalAmountChargedMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Conciliado Local',
    align: 'center',
    render: (c: ExternalFuelCardTransaction) => (
      <VortexStatusBadge status={c.isMatchedWithLocalVoucher ? 'CONCILIADO' : 'PENDIENTE'} />
    ),
  },
];
