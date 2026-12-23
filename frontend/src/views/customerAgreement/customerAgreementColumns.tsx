import {
  VortexStatusBadge,
  VortexCopyChip,
  VortexButton,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import {
  CustomerCommercialAgreementDto,
  AgreementRouteTariffDto,
} from '../../types/modular-engine';

export function getAgreementColumns(
  openAuthorizeAgreementModal: (agr: CustomerCommercialAgreementDto) => void,
  openCreateTariffModal: (agreementId: number) => void,
  viewAuditLog: (agreementId: number) => void
): VortexDataTableColumn<CustomerCommercialAgreementDto>[] {
  return [
    {
      id: 'agreementFolio',
      header: 'Folio',
      render: (a: CustomerCommercialAgreementDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">
          <VortexCopyChip value={a.agreementFolio} />
        </span>
      ),
    },
    {
      id: 'customerName',
      header: 'Cliente / RFC',
      render: (a: CustomerCommercialAgreementDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{a.customerName}</div>
          <div className="text-[11px] text-[var(--vtx-textMuted)]">{a.customerRfc}</div>
        </div>
      ),
    },
    {
      id: 'effectivePeriod',
      header: 'Vigencia',
      render: (a: CustomerCommercialAgreementDto) => (
        <span className="font-mono text-xs">
          {a.effectiveStartDate?.slice(0, 10)} al {a.expirationDate?.slice(0, 10)}
        </span>
      ),
    },
    {
      id: 'creditLimitMxn',
      header: 'Límite Crédito',
      render: (a: CustomerCommercialAgreementDto) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)] font-mono text-xs">
          ${a.creditLimitMxn.toLocaleString('es-MX')} {a.currency}
        </span>
      ),
    },
    {
      id: 'routeTariffsCount',
      header: 'Tarifas',
      align: 'center',
      render: (a: CustomerCommercialAgreementDto) => (
        <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] font-bold text-xs">
          {a.routeTariffsCount}
        </span>
      ),
    },
    {
      id: 'hasHazmatCargo',
      header: 'Hazmat',
      align: 'center',
      render: (a: CustomerCommercialAgreementDto) =>
        a.hasHazmatCargo ? (
          <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
            HAZMAT
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">-</span>
        ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (a: CustomerCommercialAgreementDto) => (
        <VortexStatusBadge
          status={a.status === 'VIGENTE' ? 'success' : a.status === 'BORRADOR' ? 'warning' : 'default'}
          labelOverride={a.status}
        />
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (a: CustomerCommercialAgreementDto) => (
        <div className="flex justify-end gap-1.5">
          {a.status === 'BORRADOR' && (
            <VortexButton
              size="xs"
              variant="cryo"
              onClick={() => openAuthorizeAgreementModal(a)}
            >
              Autorizar
            </VortexButton>
          )}
          <VortexButton
            size="xs"
            variant="primary"
            onClick={() => openCreateTariffModal(a.id)}
          >
            + Tarifa
          </VortexButton>
          <VortexButton
            size="xs"
            variant="secondary"
            onClick={() => viewAuditLog(a.id)}
          >
            Auditoría
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getRouteTariffColumns(): VortexDataTableColumn<AgreementRouteTariffDto>[] {
  return [
    {
      id: 'routeCode',
      header: 'Código',
      render: (t: AgreementRouteTariffDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{t.routeCode}</span>
      ),
    },
    {
      id: 'originDestination',
      header: 'Origen → Destino',
      render: (t: AgreementRouteTariffDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          {t.originName} → {t.destinationName}
        </span>
      ),
    },
    {
      id: 'distanceKm',
      header: 'Distancia',
      render: (t: AgreementRouteTariffDto) => <span className="font-mono">{t.distanceKm} Km</span>,
    },
    {
      id: 'baseFreightRate',
      header: 'Tarifa Base',
      render: (t: AgreementRouteTariffDto) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)] font-mono">
          ${t.baseFreightRate.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {t.currency}
        </span>
      ),
    },
    {
      id: 'fuelSurchargePercentage',
      header: 'Sobrecargo FSC',
      render: (t: AgreementRouteTariffDto) => <span className="font-mono">{t.fuelSurchargePercentage}%</span>,
    },
    {
      id: 'directOperatingCostMxn',
      header: 'Costo Directo',
      render: (t: AgreementRouteTariffDto) => (
        <span className="font-mono text-[var(--vtx-textMuted)]">
          ${t.directOperatingCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'calculatedMarginPercent',
      header: 'Margen %',
      align: 'center',
      render: (t: AgreementRouteTariffDto) => (
        <span
          className={`px-2 py-0.5 rounded text-[11px] font-bold ${
            t.calculatedMarginPercent >= 15
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
          }`}
        >
          {t.calculatedMarginPercent}%
        </span>
      ),
    },
    {
      id: 'equipmentCategory',
      header: 'Equipo',
      align: 'center',
      render: (t: AgreementRouteTariffDto) => (
        <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] text-[10px] font-semibold">
          {t.equipmentCategory}
        </span>
      ),
    },
  ];
}
