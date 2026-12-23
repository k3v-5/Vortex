import {
  VehicleCargoInsurancePolicyDto,
  AccidentSiniestroRecordDto,
  CargoDamageClaimRecordDto,
  InsuranceIndemnificationRecoveryDto,
} from '../../types/modular-engine';
import { VortexDataTableColumn, VortexButton } from '../../components/vortex';

export const formatCurrency = (val: number): string => {
  return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(val);
};

export const getPoliciesColumns = (): VortexDataTableColumn<VehicleCargoInsurancePolicyDto>[] => [
  {
    key: 'policyFolio',
    header: 'Folio Póliza',
    render: (p) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{p.policyFolio}</span>,
  },
  {
    key: 'insuranceCarrierName',
    header: 'Aseguradora',
  },
  {
    key: 'policyType',
    header: 'Tipo Cobertura',
    render: (p) => (
      <span className="px-2 py-0.5 text-xs rounded-full bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-medium">
        {p.policyType}
      </span>
    ),
  },
  {
    key: 'unitEconomicNumber',
    header: 'Unidad / Remolque',
    render: (p) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">
        {p.unitEconomicNumber || 'Flota General'} {p.trailerEconomicNumber && `/ ${p.trailerEconomicNumber}`}
      </span>
    ),
  },
  {
    key: 'insuredSumAmount',
    header: 'Suma Asegurada',
    align: 'right',
    render: (p) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(p.insuredSumAmount)}</span>,
  },
  {
    key: 'annualPremiumAmount',
    header: 'Prima Anual',
    align: 'right',
    render: (p) => formatCurrency(p.annualPremiumAmount),
  },
  {
    key: 'deductiveMaterialDamagePercent',
    header: 'Deducibles (DM/RT/CG)',
    align: 'center',
    render: (p) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {p.deductiveMaterialDamagePercent}% / {p.deductiveTotalTheftPercent}% / {p.deductiveCargoPercent}%
      </span>
    ),
  },
  {
    key: 'policyExpirationUtc',
    header: 'Vigencia Fin',
    render: (p) => <span className="text-xs">{new Date(p.policyExpirationUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    key: 'policyStatus',
    header: 'Estatus',
    align: 'center',
    render: (p) => (
      <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
        {p.policyStatus}
      </span>
    ),
  },
];

export const getSiniestrosColumns = (
  onDictaminar: (id: number) => void
): VortexDataTableColumn<AccidentSiniestroRecordDto>[] => [
  {
    key: 'siniestroFolio',
    header: 'Folio Interno',
    render: (s) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{s.siniestroFolio}</span>,
  },
  {
    key: 'insuranceReportNumber',
    header: 'Reporte Aseguradora',
    render: (s) => <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)] font-semibold">{s.insuranceReportNumber}</span>,
  },
  {
    key: 'incidentDateUtc',
    header: 'Fecha',
    render: (s) => <span className="text-xs">{new Date(s.incidentDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    key: 'unitEconomicNumber',
    header: 'Unidad / Operador',
    render: (s) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{s.unitEconomicNumber}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{s.operatorName}</div>
      </div>
    ),
  },
  {
    key: 'siniestroType',
    header: 'Tipo Siniestro',
    render: (s) => (
      <span className="px-2 py-0.5 text-xs rounded-full bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)] font-medium">
        {s.siniestroType}
      </span>
    ),
  },
  {
    key: 'highwayLocationDescription',
    header: 'Ubicación Carretera',
    render: (s) => (
      <span className="text-xs max-w-xs truncate block" title={s.highwayLocationDescription}>
        {s.highwayLocationDescription}
      </span>
    ),
  },
  {
    key: 'siniestroSeverity',
    header: 'Severidad',
    align: 'center',
    render: (s) => (
      <span
        className={`px-2 py-0.5 text-xs font-semibold rounded-full ${
          s.siniestroSeverity === 'GRAVE' || s.siniestroSeverity === 'PERDIDA_TOTAL'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
            : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
        }`}
      >
        {s.siniestroSeverity}
      </span>
    ),
  },
  {
    key: 'siniestroStatus',
    header: 'Estatus',
    align: 'center',
    render: (s) => (
      <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
        {s.siniestroStatus}
      </span>
    ),
  },
  {
    key: 'id',
    header: 'Acciones',
    align: 'center',
    render: (s) => (
      <VortexButton
        size="xs"
        variant="secondary"
        onClick={() => onDictaminar(s.id)}
      >
        Dictaminar
      </VortexButton>
    ),
  },
];

export const getClaimsColumns = (
  onResolve: (id: number) => void
): VortexDataTableColumn<CargoDamageClaimRecordDto>[] => [
  {
    key: 'claimFolio',
    header: 'Folio Reclamo',
    render: (c) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{c.claimFolio}</span>,
  },
  {
    key: 'customerBusinessName',
    header: 'Cliente',
    render: (c) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.customerBusinessName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">Orden: {c.assignmentOrderFolio}</div>
      </div>
    ),
  },
  {
    key: 'goodsDescription',
    header: 'Mercancía / Causa',
    render: (c) => (
      <div className="text-xs">
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.goodsDescription}</div>
        <div className="text-[var(--vtx-textMuted)]">{c.damageOrigin}</div>
      </div>
    ),
  },
  {
    key: 'claimedDamageAmount',
    header: 'Monto Reclamado',
    align: 'right',
    render: (c) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(c.claimedDamageAmount)}</span>,
  },
  {
    key: 'deductibleApplicableAmount',
    header: 'Deducible',
    align: 'right',
    render: (c) => <span className="text-xs text-[var(--vtx-semanticWarnText)] font-semibold">{formatCurrency(c.deductibleApplicableAmount)}</span>,
  },
  {
    key: 'companyAbsorbedAmount',
    header: 'Empresa Absorbe',
    align: 'right',
    render: (c) => <span className="text-xs text-[var(--vtx-semanticCryoText)] font-semibold">{formatCurrency(c.companyAbsorbedAmount)}</span>,
  },
  {
    key: 'operatorLiabilityAmount',
    header: 'Cargo Operador (LFT)',
    align: 'right',
    render: (c) => <span className="text-xs text-[var(--vtx-semanticCritText)] font-semibold">{formatCurrency(c.operatorLiabilityAmount)}</span>,
  },
  {
    key: 'claimStatus',
    header: 'Estatus',
    align: 'center',
    render: (c) => (
      <span
        className={`px-2 py-0.5 text-xs font-semibold rounded-full ${
          c.claimStatus === 'FINIQUITADO' || c.claimStatus === 'ACEPTADO_PAGADO'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
        }`}
      >
        {c.claimStatus}
      </span>
    ),
  },
  {
    key: 'id',
    header: 'Acciones',
    align: 'center',
    render: (c) =>
      c.claimStatus !== 'FINIQUITADO' ? (
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onResolve(c.id)}
        >
          Finiquitar
        </VortexButton>
      ) : null,
  },
];

export const getIndemnificationsColumns = (): VortexDataTableColumn<InsuranceIndemnificationRecoveryDto>[] => [
  {
    key: 'recoveryFolio',
    header: 'Folio Cobro',
    render: (r) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{r.recoveryFolio}</span>,
  },
  {
    key: 'insuranceCarrierName',
    header: 'Aseguradora',
    render: (r) => <span className="font-medium text-[var(--vtx-textPrimary)]">{r.insuranceCarrierName}</span>,
  },
  {
    key: 'paymentConcept',
    header: 'Concepto Indemnización',
    render: (r) => <span className="text-xs">{r.paymentConcept}</span>,
  },
  {
    key: 'indemnifiedGrossAmount',
    header: 'Monto Bruto',
    align: 'right',
    render: (r) => formatCurrency(r.indemnifiedGrossAmount),
  },
  {
    key: 'deductibleSubtractedAmount',
    header: 'Deducible Descontado',
    align: 'right',
    render: (r) => <span className="text-xs text-[var(--vtx-semanticCritText)]">-{formatCurrency(r.deductibleSubtractedAmount)}</span>,
  },
  {
    key: 'netSettlementPaidAmount',
    header: 'Neto Cobrado',
    align: 'right',
    render: (r) => <span className="font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(r.netSettlementPaidAmount)}</span>,
  },
  {
    key: 'bankReferenceTrackingNumber',
    header: 'Clave Rastreo SPEI',
    render: (r) => <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)]">{r.bankReferenceTrackingNumber}</span>,
  },
  {
    key: 'settlementDateUtc',
    header: 'Fecha Cobro',
    render: (r) => <span className="text-xs">{new Date(r.settlementDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    key: 'recoveryStatus',
    header: 'Estatus',
    align: 'center',
    render: (r) => (
      <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
        {r.recoveryStatus}
      </span>
    ),
  },
];
