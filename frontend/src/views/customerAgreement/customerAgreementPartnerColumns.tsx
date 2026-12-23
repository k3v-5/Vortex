import {
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import {
  PartnerCarrierAgreementDto,
  B1FreightSettlementDto,
  DifferentialRateTariffDto,
} from '../../types/modular-engine';

export function getPartnerColumns(): VortexDataTableColumn<PartnerCarrierAgreementDto>[] {
  return [
    {
      id: 'partnerCarrierFolio',
      header: 'Folio',
      render: (p: PartnerCarrierAgreementDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">{p.partnerCarrierFolio}</span>
      ),
    },
    {
      id: 'partnerName',
      header: 'Aliado / RFC',
      render: (p: PartnerCarrierAgreementDto) => (
        <div className="font-semibold text-[var(--vtx-textPrimary)]">
          {p.partnerName}
          <span className="block text-[11px] text-[var(--vtx-textMuted)] font-normal">{p.partnerRfc}</span>
        </div>
      ),
    },
    {
      id: 'agreementType',
      header: 'Tipo Esquema',
      render: (p: PartnerCarrierAgreementDto) => p.agreementType,
    },
    {
      id: 'commissionPercentage',
      header: '% Comisión',
      render: (p: PartnerCarrierAgreementDto) => <span className="font-mono">{p.commissionPercentage}%</span>,
    },
    {
      id: 'retentionPercentage',
      header: '% Retención',
      render: (p: PartnerCarrierAgreementDto) => <span className="font-mono">{p.retentionPercentage}%</span>,
    },
    {
      id: 'maxAdvancePercentage',
      header: 'Anticipo Máx',
      render: (p: PartnerCarrierAgreementDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{p.maxAdvancePercentage}%</span>
      ),
    },
    {
      id: 'requiresCtpatCertification',
      header: 'Seguridad',
      align: 'center',
      render: (p: PartnerCarrierAgreementDto) =>
        p.requiresCtpatCertification ? (
          <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
            CERTIFICADO
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">NO REQ</span>
        ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (p: PartnerCarrierAgreementDto) => (
        <VortexStatusBadge status={p.status === 'ACTIVO' ? 'success' : 'default'} labelOverride={p.status} />
      ),
    },
  ];
}

export function getSettlementColumns(
  openAuthorizeSettlementModal: (set: B1FreightSettlementDto) => void
): VortexDataTableColumn<B1FreightSettlementDto>[] {
  return [
    {
      id: 'settlementFolio',
      header: 'Folio',
      render: (s: B1FreightSettlementDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">{s.settlementFolio}</span>
      ),
    },
    {
      id: 'partnerName',
      header: 'Aliado',
      render: (s: B1FreightSettlementDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{s.partnerName}</span>,
    },
    {
      id: 'waybillFolio',
      header: 'Carta Porte',
      render: (s: B1FreightSettlementDto) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{s.waybillFolio}</span>,
    },
    {
      id: 'subtotalMxn',
      header: 'Subtotal',
      render: (s: B1FreightSettlementDto) => <span className="font-mono">${s.subtotalMxn.toLocaleString('es-MX')}</span>,
    },
    {
      id: 'ivaRetention',
      header: 'IVA / Retención',
      render: (s: B1FreightSettlementDto) => (
        <span className="font-mono text-[var(--vtx-textMuted)]">
          +${s.ivaAmountMxn.toLocaleString('es-MX')} / -${s.retentionAmountMxn.toLocaleString('es-MX')}
        </span>
      ),
    },
    {
      id: 'advances',
      header: 'Anticipos',
      render: (s: B1FreightSettlementDto) => (
        <span className="font-mono text-[var(--vtx-semanticWarnText)]">
          -${(s.dieselAdvanceMxn + s.tollAdvanceMxn).toLocaleString('es-MX')}
        </span>
      ),
    },
    {
      id: 'netPayableMxn',
      header: 'Neto Liquidable',
      render: (s: B1FreightSettlementDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)] text-sm">
          ${s.netPayableMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'paymentStatus',
      header: 'Estatus',
      align: 'center',
      render: (s: B1FreightSettlementDto) => (
        <VortexStatusBadge
          status={s.paymentStatus === 'AUTORIZADO' ? 'success' : 'warning'}
          labelOverride={s.paymentStatus}
        />
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (s: B1FreightSettlementDto) => (
        <div className="flex justify-end gap-1.5">
          {s.paymentStatus === 'PENDIENTE' && (
            <VortexButton
              size="xs"
              variant="success"
              onClick={() => openAuthorizeSettlementModal(s)}
            >
              Autorizar CXP
            </VortexButton>
          )}
          {s.paymentStatus === 'AUTORIZADO' && (
            <span className="text-[10px] font-mono text-[var(--vtx-textMuted)]">UUID: {s.cxPInvoiceUuid?.slice(0, 8)}...</span>
          )}
        </div>
      ),
    },
  ];
}

export function getDifferentialColumns(): VortexDataTableColumn<DifferentialRateTariffDto>[] {
  return [
    {
      id: 'weightRange',
      header: 'Rango de Tonelaje',
      render: (d: DifferentialRateTariffDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          {d.minWeightTons} Ton - {d.maxWeightTons} Ton
        </span>
      ),
    },
    {
      id: 'differentialRatePerKm',
      header: 'Cuota Diferencial / Km',
      render: (d: DifferentialRateTariffDto) => (
        <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">
          ${d.differentialRatePerKm.toFixed(2)} / Km
        </span>
      ),
    },
    {
      id: 'baseFeeMxn',
      header: 'Tarifa Base Fija',
      render: (d: DifferentialRateTariffDto) => <span className="font-mono">${d.baseFeeMxn.toFixed(2)}</span>,
    },
    {
      id: 'currency',
      header: 'Divisa',
      render: (d: DifferentialRateTariffDto) => d.currency,
    },
    {
      id: 'period',
      header: 'Vigencia',
      render: (d: DifferentialRateTariffDto) => (
        <span className="font-mono text-xs">
          {d.activeFromDate?.slice(0, 10)} al {d.activeToDate?.slice(0, 10)}
        </span>
      ),
    },
    {
      id: 'isActive',
      header: 'Estatus',
      align: 'center',
      render: (d: DifferentialRateTariffDto) => (
        <VortexStatusBadge status={d.isActive ? 'success' : 'default'} labelOverride={d.isActive ? 'ACTIVO' : 'INACTIVO'} />
      ),
    },
  ];
}
