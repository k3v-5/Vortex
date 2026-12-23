import {
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import {
  ForeignTradeCustomsDeclarationDto,
  CrossBorderTariffClassificationItemDto,
  ForeignTradeCommercialInvoiceDto,
} from '../../types/modular-engine';
import {
  CheckCircle2,
  AlertTriangle,
} from 'lucide-react';

export function getDeclarationColumns(): VortexDataTableColumn<ForeignTradeCustomsDeclarationDto>[] {
  return [
    {
      id: 'declarationNumber',
      header: 'No. Pedimento (15D)',
      render: (d: ForeignTradeCustomsDeclarationDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          <VortexCopyChip value={d.declarationNumber} />
        </span>
      ),
    },
    {
      id: 'customsOfficeCode',
      header: 'Aduana',
      align: 'center',
      render: (d: ForeignTradeCustomsDeclarationDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{d.customsOfficeCode}</span>
      ),
    },
    {
      id: 'customsBrokerPatent',
      header: 'Patente',
      align: 'center',
      render: (d: ForeignTradeCustomsDeclarationDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{d.customsBrokerPatent}</span>
      ),
    },
    {
      id: 'operationType',
      header: 'Operación',
      align: 'center',
      render: (d: ForeignTradeCustomsDeclarationDto) => (
        <span
          className={`inline-flex rounded-full px-2 py-0.5 text-xs font-semibold ${
            d.operationType === 'IMPORT'
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
              : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
          }`}
        >
          {d.operationType}
        </span>
      ),
    },
    {
      id: 'customsRegimeCode',
      header: 'Régimen',
      align: 'center',
      render: (d: ForeignTradeCustomsDeclarationDto) => (
        <span className="font-medium text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{d.customsRegimeCode}</span>
      ),
    },
    {
      id: 'exchangeRate',
      header: 'T.C.',
      align: 'right',
      render: (d: ForeignTradeCustomsDeclarationDto) => (
        <span className="text-[var(--vtx-textSecondary)]">${d.exchangeRate.toFixed(4)}</span>
      ),
    },
    {
      id: 'totalUsdValue',
      header: 'Valor USD',
      align: 'right',
      render: (d: ForeignTradeCustomsDeclarationDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${d.totalUsdValue.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'totalCustomsValueMxn',
      header: 'Valor MXN',
      align: 'right',
      render: (d: ForeignTradeCustomsDeclarationDto) => (
        <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
          ${d.totalCustomsValueMxn.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (d: ForeignTradeCustomsDeclarationDto) => (
        <VortexStatusBadge
          status={d.status === 'CLEARED' ? 'success' : d.status === 'VALIDATED' ? 'info' : 'warning'}
          labelOverride={d.status}
        />
      ),
    },
  ];
}

export function getTariffColumns(): VortexDataTableColumn<CrossBorderTariffClassificationItemDto>[] {
  return [
    {
      id: 'tariffFractionCode',
      header: 'Fracción Arancelaria',
      render: (t: CrossBorderTariffClassificationItemDto) => (
        <span className="font-bold text-[var(--vtx-semanticCryoText)]">
          <VortexCopyChip value={t.tariffFractionCode} />
        </span>
      ),
    },
    {
      id: 'nicoCode',
      header: 'NICO',
      align: 'center',
      render: (t: CrossBorderTariffClassificationItemDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{t.nicoCode}</span>
      ),
    },
    {
      id: 'satProductServiceCode',
      header: 'Clave Prod/Serv SAT',
      align: 'center',
      render: (t: CrossBorderTariffClassificationItemDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{t.satProductServiceCode}</span>
      ),
    },
    {
      id: 'satUnitCode',
      header: 'Unidad SAT',
      align: 'center',
      render: (t: CrossBorderTariffClassificationItemDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{t.satUnitCode}</span>
      ),
    },
    {
      id: 'commercialDescription',
      header: 'Descripción Comercial',
      render: (t: CrossBorderTariffClassificationItemDto) => (
        <span className="text-[var(--vtx-textPrimary)]">{t.commercialDescription}</span>
      ),
    },
    {
      id: 'importDutyPercent',
      header: 'Arancel Imp %',
      align: 'right',
      render: (t: CrossBorderTariffClassificationItemDto) => (
        <span className="font-medium text-[var(--vtx-textSecondary)]">
          {(t.importDutyPercent * 100).toFixed(1)}%
        </span>
      ),
    },
    {
      id: 'isRegulated',
      header: 'Regulado',
      align: 'center',
      render: (t: CrossBorderTariffClassificationItemDto) =>
        t.isRegulated ? (
          <span className="inline-flex items-center gap-1 text-xs font-semibold text-[var(--vtx-semanticWarnText)]">
            <AlertTriangle className="h-3 w-3" /> Regulado
          </span>
        ) : (
          <span className="inline-flex items-center gap-1 text-xs text-[var(--vtx-textMuted)]">Libre</span>
        ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (t: CrossBorderTariffClassificationItemDto) => (
        <VortexStatusBadge status={t.status === 'ACTIVE' ? 'success' : 'default'} labelOverride={t.status} />
      ),
    },
  ];
}

export function getInvoiceColumns(): VortexDataTableColumn<ForeignTradeCommercialInvoiceDto>[] {
  return [
    {
      id: 'invoiceFolio',
      header: 'Folio',
      render: (inv: ForeignTradeCommercialInvoiceDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{inv.invoiceFolio}</span>
      ),
    },
    {
      id: 'fiscalUuid',
      header: 'UUID Fiscal',
      render: (inv: ForeignTradeCommercialInvoiceDto) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">
          <VortexCopyChip value={inv.fiscalUuid} />
        </span>
      ),
    },
    {
      id: 'customerName',
      header: 'Cliente Transfronterizo',
      render: (inv: ForeignTradeCommercialInvoiceDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{inv.customerName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{inv.customerTaxId}</div>
        </div>
      ),
    },
    {
      id: 'incotermCode',
      header: 'Incoterm',
      align: 'center',
      render: (inv: ForeignTradeCommercialInvoiceDto) => (
        <span className="rounded bg-[var(--vtx-bgElevated)] px-2 py-0.5 text-xs font-semibold text-[var(--vtx-textPrimary)]">
          {inv.incotermCode}
        </span>
      ),
    },
    {
      id: 'certificateOfOrigin',
      header: 'Cert. Origen',
      align: 'center',
      render: (inv: ForeignTradeCommercialInvoiceDto) =>
        inv.certificateOfOrigin ? (
          <CheckCircle2 className="inline h-4 w-4 text-[var(--vtx-semanticOkText)]" />
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">-</span>
        ),
    },
    {
      id: 'totalAmountUsd',
      header: 'Total USD',
      align: 'right',
      render: (inv: ForeignTradeCommercialInvoiceDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${inv.totalAmountUsd.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'totalAmountMxn',
      header: 'Total MXN',
      align: 'right',
      render: (inv: ForeignTradeCommercialInvoiceDto) => (
        <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
          ${inv.totalAmountMxn.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'satStampStatus',
      header: 'Timbrado SAT',
      align: 'center',
      render: (inv: ForeignTradeCommercialInvoiceDto) => (
        <VortexStatusBadge
          status={inv.satStampStatus === 'TIMBRADO_OK' ? 'success' : 'warning'}
          labelOverride={inv.satStampStatus}
        />
      ),
    },
  ];
}
