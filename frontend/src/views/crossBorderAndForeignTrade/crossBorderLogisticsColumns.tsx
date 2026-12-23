import {
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import {
  CrossBorderCarrierInterchangeDto,
  CrossBorderReceivableAccountDto,
} from '../../types/modular-engine';
import {
  ShieldCheck,
} from 'lucide-react';

export function getInterchangeColumns(openDamageModal: (ic: CrossBorderCarrierInterchangeDto) => void): VortexDataTableColumn<CrossBorderCarrierInterchangeDto>[] {
  return [
    {
      id: 'interchangeFolio',
      header: 'Folio Interchange',
      render: (ic: CrossBorderCarrierInterchangeDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{ic.interchangeFolio}</span>
      ),
    },
    {
      id: 'equipmentNumber',
      header: 'No. Equipo',
      render: (ic: CrossBorderCarrierInterchangeDto) => (
        <span className="text-[var(--vtx-semanticCryoText)] font-medium">{ic.equipmentNumber}</span>
      ),
    },
    {
      id: 'equipmentType',
      header: 'Tipo',
      render: (ic: CrossBorderCarrierInterchangeDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{ic.equipmentType}</span>
      ),
    },
    {
      id: 'equipmentOwnerCarrier',
      header: 'Transportista US',
      render: (ic: CrossBorderCarrierInterchangeDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{ic.equipmentOwnerCarrier}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">SCAC: {ic.usCarrierScac || 'N/A'}</div>
        </div>
      ),
    },
    {
      id: 'bridgePortOfEntry',
      header: 'Puente / Cruce',
      align: 'center',
      render: (ic: CrossBorderCarrierInterchangeDto) => (
        <span className="text-xs font-medium text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{ic.bridgePortOfEntry}</span>
      ),
    },
    {
      id: 'ctpatInspectionPassed',
      header: 'Seguridad',
      align: 'center',
      render: (ic: CrossBorderCarrierInterchangeDto) =>
        ic.ctpatInspectionPassed ? (
          <span className="inline-flex items-center gap-1 rounded bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 text-xs font-semibold text-[var(--vtx-semanticOkText)]">
            <ShieldCheck className="h-3 w-3" /> Aprobado
          </span>
        ) : (
          <span className="inline-flex items-center gap-1 rounded bg-[var(--vtx-semanticCritBg)] px-2 py-0.5 text-xs font-semibold text-[var(--vtx-semanticCritText)]">
            Rechazado
          </span>
        ),
    },
    {
      id: 'damageCount',
      header: 'Daños',
      align: 'center',
      render: (ic: CrossBorderCarrierInterchangeDto) =>
        ic.damageCount > 0 ? (
          <span className="rounded bg-[var(--vtx-semanticCritBg)] px-2 py-0.5 text-xs font-bold text-[var(--vtx-semanticCritText)]">
            {ic.damageCount} daño(s)
          </span>
        ) : (
          <span className="text-xs text-[var(--vtx-semanticOkText)] font-semibold">Sin Daños</span>
        ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (ic: CrossBorderCarrierInterchangeDto) => (
        <VortexStatusBadge
          status={ic.status === 'COMPLETED' ? 'success' : ic.status === 'DISPUTED' ? 'danger' : 'info'}
          labelOverride={ic.status}
        />
      ),
    },
    {
      id: 'action',
      header: 'Acción',
      align: 'center',
      render: (ic: CrossBorderCarrierInterchangeDto) => (
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={() => openDamageModal(ic)}
        >
          Daños
        </VortexButton>
      ),
    },
  ];
}

export function getReceivableColumns(openPaymentModal: (rec: CrossBorderReceivableAccountDto) => void): VortexDataTableColumn<CrossBorderReceivableAccountDto>[] {
  return [
    {
      id: 'invoiceFolio',
      header: 'Factura',
      render: (rec: CrossBorderReceivableAccountDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{rec.invoiceFolio}</span>
      ),
    },
    {
      id: 'customerName',
      header: 'Cliente Deudor',
      render: (rec: CrossBorderReceivableAccountDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{rec.customerName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{rec.customerTaxId}</div>
        </div>
      ),
    },
    {
      id: 'contrareciboFolio',
      header: 'Contrarecibo',
      align: 'center',
      render: (rec: CrossBorderReceivableAccountDto) => (
        <span className="text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{rec.contrareciboFolio || '-'}</span>
      ),
    },
    {
      id: 'originalAmountUsd',
      header: 'Importe Original USD',
      align: 'right',
      render: (rec: CrossBorderReceivableAccountDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          ${rec.originalAmountUsd.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'totalPaidUsd',
      header: 'Total Pagado USD',
      align: 'right',
      render: (rec: CrossBorderReceivableAccountDto) => (
        <span className="text-[var(--vtx-semanticOkText)]">
          ${rec.totalPaidUsd.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'balanceDueUsd',
      header: 'Saldo Insoluto USD',
      align: 'right',
      render: (rec: CrossBorderReceivableAccountDto) => (
        <span className="font-bold text-[var(--vtx-semanticCritText)]">
          ${rec.balanceDueUsd.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'dueDateUtc',
      header: 'Vencimiento',
      align: 'center',
      render: (rec: CrossBorderReceivableAccountDto) => (
        <span className="text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{new Date(rec.dueDateUtc).toLocaleDateString()}</span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (rec: CrossBorderReceivableAccountDto) => (
        <VortexStatusBadge
          status={rec.status === 'PAID' ? 'success' : rec.status === 'PARTIALLY_PAID' ? 'warning' : 'danger'}
          labelOverride={rec.status}
        />
      ),
    },
    {
      id: 'action',
      header: 'Acción',
      align: 'center',
      render: (rec: CrossBorderReceivableAccountDto) =>
        rec.balanceDueUsd > 0.01 ? (
          <VortexButton
            size="sm"
            variant="primary"
            onClick={() => openPaymentModal(rec)}
          >
            Abonar
          </VortexButton>
        ) : (
          <span className="text-xs font-semibold text-[var(--vtx-semanticOkText)]">Liquidado</span>
        ),
    },
  ];
}
