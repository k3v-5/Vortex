import {
  VortexButton,
  VortexSelect,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  GpsExternalDeviceHardwareDto,
  GpsDeviceReplacementRequestDto,
} from '../../types/modular-engine';
import { ShieldCheck } from 'lucide-react';

interface HardwareColumnActionsProps {
  onUpdateHardwareStatus: (id: number, status: string) => Promise<void>;
  onOpenAuthReplacement: (r: GpsDeviceReplacementRequestDto) => void;
  onOpenInstallReplacement: (r: GpsDeviceReplacementRequestDto) => void;
}

export function getHardwareColumns(
  onUpdateHardwareStatus: HardwareColumnActionsProps['onUpdateHardwareStatus']
): VortexDataTableColumn<GpsExternalDeviceHardwareDto>[] {
  return [
    {
      id: 'unit',
      header: 'No. Económico',
      render: (h) => <span className="font-bold text-[var(--vtx-textPrimary)]">{h.unitEconomicNumber}</span>,
    },
    {
      id: 'provider',
      header: 'Proveedor / Dispositivo',
      render: (h) => (
        <div>
          <p className="font-semibold text-[var(--vtx-textPrimary)]">{h.providerName}</p>
          <p className="text-xs text-[var(--vtx-textMuted)]">{h.deviceType}</p>
        </div>
      ),
    },
    {
      id: 'serial',
      header: 'No. de Serie',
      render: (h) => <span className="font-mono text-[var(--vtx-textSecondary)]">{h.serialNumber}</span>,
    },
    {
      id: 'imei',
      header: 'IMEI Módem',
      render: (h) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{h.imei}</span>,
    },
    {
      id: 'sim',
      header: 'SIM ICCID / Carrier',
      render: (h) => (
        <div>
          <p className="font-mono text-xs text-[var(--vtx-textSecondary)]">{h.simCardIccid}</p>
          <p className="text-[11px] text-[var(--vtx-textMuted)]">{h.carrier}</p>
        </div>
      ),
    },
    {
      id: 'cost',
      header: 'Renta Mensual',
      align: 'right',
      render: (h) => <span className="font-semibold text-[var(--vtx-textPrimary)]">${h.monthlyServiceCost.toFixed(2)}</span>,
    },
    {
      id: 'status',
      header: 'Estatus Hardware',
      align: 'center',
      render: (h) => (
        <span
          className={`px-2.5 py-0.5 rounded-full text-xs font-semibold ${
            h.hardwareStatus === 'Active'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : h.hardwareStatus === 'Maintenance'
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
          }`}
        >
          {h.hardwareStatus}
        </span>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (h) => (
        <div className="w-28">
          <VortexSelect
            size="xs"
            value={h.hardwareStatus}
            onChange={(newStatus) => onUpdateHardwareStatus(h.id, newStatus)}
            options={[
              { value: 'Active', label: 'Activo' },
              { value: 'Maintenance', label: 'Mantenimiento' },
              { value: 'Damaged', label: 'Dañado' },
              { value: 'Inactive', label: 'Inactivo' },
            ]}
          />
        </div>
      ),
    },
  ];
}

export function getReplacementColumns(
  onOpenAuthReplacement: HardwareColumnActionsProps['onOpenAuthReplacement'],
  onOpenInstallReplacement: HardwareColumnActionsProps['onOpenInstallReplacement']
): VortexDataTableColumn<GpsDeviceReplacementRequestDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Reposición',
      render: (r) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{r.replacementFolio}</span>,
    },
    {
      id: 'unit',
      header: 'Unidad',
      render: (r) => <span className="font-bold text-[var(--vtx-textPrimary)]">{r.unitEconomicNumber}</span>,
    },
    {
      id: 'reason',
      header: 'Causa Siniestro/Falla',
      render: (r) => <span className="text-[var(--vtx-textSecondary)]">{r.failureReason}</span>,
    },
    {
      id: 'cost',
      header: 'Costo Estimado',
      align: 'right',
      render: (r) => (
        <span className="font-bold text-[var(--vtx-textPrimary)] font-mono">
          ${r.estimatedReplacementCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'charge',
      header: 'Cobro Chofer',
      align: 'center',
      render: (r) => r.chargeToDriver ? (
        <span className="px-2 py-0.5 rounded text-xs font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
          Sí ({r.responsibleDriverFullName})
        </span>
      ) : (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)] border border-[var(--vtx-borderStrong)]">
          No (Empresa)
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus Dictamen',
      align: 'center',
      render: (r) => (
        <span
          className={`px-2.5 py-1 rounded-full text-xs font-bold ${
            r.approvalStatus === 'Approved'
              ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
              : r.approvalStatus === 'HardwareInstalled'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : r.approvalStatus === 'PendingReview'
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
          }`}
        >
          {r.approvalStatus}
        </span>
      ),
    },
    {
      id: 'hmac',
      header: 'Firma HMAC',
      render: (r) => r.securityHmacToken ? (
        <div className="flex items-center gap-1.5 text-xs text-[var(--vtx-semanticCryoText)] font-mono">
          <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticCryoText)] shrink-0" />
          <span className="truncate max-w-[140px]" title={r.securityHmacToken}>
            {r.securityHmacToken.substring(0, 16)}...
          </span>
        </div>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Sin firma requerida</span>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (r) => (
        <div className="flex items-center justify-center gap-1">
          {r.approvalStatus === 'PendingReview' && (
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => onOpenAuthReplacement(r)}
            >
              Autorizar
            </VortexButton>
          )}

          {r.approvalStatus === 'Approved' && (
            <VortexButton
              variant="success"
              size="xs"
              onClick={() => onOpenInstallReplacement(r)}
            >
              Instalar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}
