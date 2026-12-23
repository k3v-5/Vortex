import {
  Clock as ClockIcon,
  ArrowRight as ArrowRightIcon,
} from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  TransferCustomsCrossingDto,
  BridgeCrossingTariffDto,
  ManeuverVoucherReconciliationDto,
  TransferCrossingStatus,
  SatCustomsInspectionResult,
} from '../../types/modular-engine';

export const getStatusBadge = (status: TransferCrossingStatus) => {
  switch (status) {
    case 'Programado':
      return <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">Programado</span>;
    case 'EnTransitoPuente':
      return <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)] animate-pulse">En Puente</span>;
    case 'EnInspeccionAduanal':
      return <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">En Aduana</span>;
    case 'CruzoCompletado':
      return <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">Cruzó OK</span>;
    case 'CruceEnFalso':
      return <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">Dry Run</span>;
    case 'Cancelado':
      return <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-bgSurface)] text-[var(--vtx-textMuted)] border border-[var(--vtx-borderDefault)]">Cancelado</span>;
    default:
      return null;
  }
};

export const getSatBadge = (result: SatCustomsInspectionResult) => {
  switch (result) {
    case 'VerdeDesaduanamientoLibre':
      return <span className="px-2 py-0.5 rounded text-[11px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">Verde (Libre)</span>;
    case 'RojoReconocimientoAduanero':
      return <span className="px-2 py-0.5 rounded text-[11px] font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">Rojo (Reconocimiento)</span>;
    case 'PendienteModulacion':
      return <span className="px-2 py-0.5 rounded text-[11px] font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)]">Pendiente DODA</span>;
    default:
      return <span className="text-[var(--vtx-textSecondary)] text-xs">N/A</span>;
  }
};

export function getCrossingColumns(
  onOpenStatusModal: (c: TransferCustomsCrossingDto) => void,
  onOpenCheckpointModal: (c: TransferCustomsCrossingDto) => void,
): VortexDataTableColumn<TransferCustomsCrossingDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio / Fecha',
      render: (c) => (
        <div>
          <div className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{c.folio}</div>
          <div className="text-[11px] text-[var(--vtx-textMuted)]">
            {new Date(c.scheduledCrossingDateUtc).toLocaleDateString()}
          </div>
        </div>
      ),
    },
    {
      id: 'crossingType',
      header: 'Sentido / Puente',
      render: (c) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{c.crossingTypeName}</div>
          <div className="text-[11px] text-[var(--vtx-textMuted)] truncate max-w-xs">{c.customsBridgeName}</div>
        </div>
      ),
    },
    {
      id: 'units',
      header: 'Unidad & Remolque',
      render: (c) => (
        <div>
          <div className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
            {c.tractorUnitCode || 'T-Tercero'}
          </div>
          <div className="text-[11px] text-[var(--vtx-textMuted)] font-mono">
            {c.trailer1Code} {c.trailer2Code ? `/ ${c.trailer2Code}` : ''}
          </div>
        </div>
      ),
    },
    {
      id: 'driver',
      header: 'Operador Transfer',
      render: (c) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)] font-medium">{c.transferDriverFullName || 'Por Asignar'}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">
            {c.driverGafeteUnico ? `GUT: ${c.driverGafeteUnico}` : ''} {c.driverFastCardId ? `FAST: ${c.driverFastCardId}` : ''}
          </div>
        </div>
      ),
    },
    {
      id: 'doda',
      header: 'DODA / Pedimento',
      render: (c) => (
        <div>
          <div className="font-mono text-[var(--vtx-textSecondary)]">
            {c.mexicanCustomsPedimentoNumber || 'Consolidado'}
          </div>
          {c.securitySealNumber && (
            <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">
              Sello: {c.securitySealNumber}
            </div>
          )}
        </div>
      ),
    },
    {
      id: 'sat',
      header: 'Semáforo SAT',
      align: 'center',
      render: (c) => getSatBadge(c.satInspectionResult),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (c) => getStatusBadge(c.status),
    },
    {
      id: 'cost',
      header: 'Costo Cruce',
      align: 'right',
      render: (c) => (
        <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
          ${c.crossingCost.toFixed(2)} {c.currency}
        </span>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (c) => (
        <div className="flex items-center justify-center gap-1.5" onClick={(e) => e.stopPropagation()}>
          <VortexButton
            size="xs"
            variant="secondary"
            icon={ArrowRightIcon}
            onClick={() => onOpenStatusModal(c)}
            title="Actualizar estatus / Checkpoint"
          />
          <VortexButton
            size="xs"
            variant="secondary"
            icon={ClockIcon}
            onClick={() => onOpenCheckpointModal(c)}
            title="Agregar checkpoint"
          />
        </div>
      ),
    },
  ];
}

export function getTariffColumns(): VortexDataTableColumn<BridgeCrossingTariffDto>[] {
  return [
    {
      id: 'bridge',
      header: 'Puente Internacional',
      render: (t) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{t.customsBridgeName}</span>,
    },
    {
      id: 'service',
      header: 'Tipo de Servicio',
      accessor: (t) => t.serviceTypeName,
    },
    {
      id: 'carrier',
      header: 'Transportista / Proveedor',
      render: (t) => <span className="text-[var(--vtx-textMuted)]">{t.thirdPartyCarrierName || 'Unidad Propia'}</span>,
    },
    {
      id: 'baseAmount',
      header: 'Tarifa Base',
      align: 'right',
      render: (t) => <span className="font-mono">${t.baseAmount.toFixed(2)}</span>,
    },
    {
      id: 'vat',
      header: 'IVA (16%)',
      align: 'right',
      render: (t) => <span className="font-mono text-[var(--vtx-textMuted)]">${t.vatAmount.toFixed(2)}</span>,
    },
    {
      id: 'retention',
      header: 'Retención (4%)',
      align: 'right',
      render: (t) => <span className="font-mono text-[var(--vtx-semanticCritText)]">-${t.vatRetentionAmount.toFixed(2)}</span>,
    },
    {
      id: 'total',
      header: 'Total Facturable',
      align: 'right',
      render: (t) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
          ${t.totalAmount.toFixed(2)} {t.currency}
        </span>
      ),
    },
    {
      id: 'billable',
      header: 'Cobro Cliente',
      align: 'center',
      render: (t) => t.billableToCustomer ? (
        <span className="px-2 py-0.5 rounded text-[10px] bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)] font-semibold">Sí</span>
      ) : (
        <span className="px-2 py-0.5 rounded text-[10px] bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)] font-semibold">Costo Operativo</span>
      ),
    },
  ];
}

export function getReconciliationColumns(): VortexDataTableColumn<ManeuverVoucherReconciliationDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Conciliación',
      render: (r) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{r.folio}</span>,
    },
    {
      id: 'provider',
      header: 'Proveedor / RFC',
      render: (r) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)] font-medium">{r.providerName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{r.providerRfc}</div>
        </div>
      ),
    },
    {
      id: 'invoice',
      header: 'UUID Factura / Folio',
      render: (r) => (
        <div>
          <div className="font-mono text-[var(--vtx-textPrimary)]">{r.invoiceFolio}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono truncate max-w-[120px]">{r.invoiceUuid}</div>
        </div>
      ),
    },
    {
      id: 'voucher',
      header: 'Vale Asociado',
      render: (r) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{r.maneuverVoucherFolio}</span>,
    },
    {
      id: 'invTotal',
      header: 'Monto Factura',
      align: 'right',
      render: (r) => <span className="font-mono">${r.invoiceTotalAmount.toFixed(2)}</span>,
    },
    {
      id: 'vouchTotal',
      header: 'Monto Vale',
      align: 'right',
      render: (r) => <span className="font-mono text-[var(--vtx-textMuted)]">${r.voucherTotalAmount.toFixed(2)}</span>,
    },
    {
      id: 'diff',
      header: 'Diferencia',
      align: 'right',
      render: (r) => (
        <span className="font-mono font-semibold">
          {Math.abs(r.discrepancyAmount) > 0.05 ? (
            <span className="text-[var(--vtx-semanticCritText)]">${r.discrepancyAmount.toFixed(2)}</span>
          ) : (
            <span className="text-[var(--vtx-semanticOkText)]">$0.00</span>
          )}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (r) => (
        <span
          className={`px-2 py-0.5 rounded text-[10px] font-semibold ${
            r.status === 'ConciliadoConforme'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
          }`}
        >
          {r.statusName}
        </span>
      ),
    },
    {
      id: 'date',
      header: 'Fecha / Auditor',
      align: 'center',
      render: (r) => (
        <div className="text-[11px]">
          <div>{new Date(r.reconciliationDateUtc).toLocaleDateString()}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">{r.reconciledBy}</div>
        </div>
      ),
    },
  ];
}
