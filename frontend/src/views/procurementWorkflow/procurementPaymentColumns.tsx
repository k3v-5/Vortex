import { useMemo } from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import {
  ProcurementPurchasePaymentDto,
  ProcurementVendorPriceListDto,
  ProcurementWarrantyProviderDto,
} from '../../types/modular-engine';

interface PaymentColumnsProps {
  onConfirmPayment: (paymentId: number) => void;
}

export const useProcurementPaymentColumns = ({
  onConfirmPayment,
}: PaymentColumnsProps) => {
  const { tokens } = useVortexTheme();

  const paymentColumns: VortexGridColumnConfig<ProcurementPurchasePaymentDto>[] = useMemo(
    () => [
      {
        key: 'id',
        label: 'No. Pago',
        width: 90,
        render: (row) => <span className="font-mono text-xs">#{row.id}</span>,
      },
      {
        key: 'invoiceFolio',
        label: 'Factura Relacionada',
        width: 140,
        render: (row) => (
          <span className="font-semibold text-xs text-[var(--vtx-textPrimary)] font-mono">{row.invoiceFolio}</span>
        ),
      },
      {
        key: 'paymentDateUtc',
        label: 'Fecha Pago',
        width: 110,
        render: (row) => (
          <span className="text-xs text-[var(--vtx-textSecondary)]">
            {new Date(row.paymentDateUtc).toLocaleDateString('es-MX')}
          </span>
        ),
      },
      {
        key: 'paymentMethod',
        label: 'Método / Cuenta',
        width: 180,
        render: (row) => (
          <div>
            <div className="font-medium text-xs">{row.paymentMethod}</div>
            <div className="text-[10px] text-[var(--vtx-textMuted)]">{row.bankAccountName}</div>
          </div>
        ),
      },
      {
        key: 'paymentAmount',
        label: 'Monto Pagado',
        width: 130,
        align: 'right',
        render: (row) => (
          <span className="font-bold text-xs font-mono" style={{ color: tokens.accentPrimary }}>
            ${row.paymentAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
        ),
      },
      {
        key: 'status',
        label: 'Estatus',
        width: 130,
        align: 'center',
        render: (row) => {
          const status = row.status === 'CONFIRMED' ? 'OK' : 'WARNING';
          return <VortexStatusBadge status={status} labelOverride={row.status} />;
        },
      },
      {
        key: 'id',
        label: 'Tesorería',
        width: 130,
        align: 'center',
        render: (row) => (
          <div>
            {row.status !== 'CONFIRMED' ? (
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => onConfirmPayment(row.id)}
              >
                Confirmar
              </VortexButton>
            ) : (
              <span className="text-[10px] text-[var(--vtx-semanticOkText)] font-medium">Dispersado</span>
            )}
          </div>
        ),
      },
    ],
    [tokens, onConfirmPayment]
  );

  const priceListColumns: VortexGridColumnConfig<ProcurementVendorPriceListDto>[] = useMemo(
    () => [
      {
        key: 'listCode',
        label: 'Código Convenio',
        width: 160,
        render: (row) => (
          <span className="font-semibold text-xs font-mono" style={{ color: tokens.accentPrimary }}>
            {row.listCode}
          </span>
        ),
      },
      {
        key: 'vendorName',
        label: 'Proveedor',
        width: 240,
        render: (row) => <span className="font-medium text-xs">{row.vendorName}</span>,
      },
      {
        key: 'effectiveStartDateUtc',
        label: 'Vigencia',
        width: 180,
        render: (row) => (
          <span className="text-xs text-[var(--vtx-textSecondary)]">
            {new Date(row.effectiveStartDateUtc).toLocaleDateString('es-MX')} al{' '}
            {new Date(row.effectiveEndDateUtc).toLocaleDateString('es-MX')}
          </span>
        ),
      },
      {
        key: 'items',
        label: 'Partidas Convenio',
        width: 120,
        align: 'center',
        render: (row) => (
          <span className="text-xs font-mono">{row.items?.length || 0} ítems</span>
        ),
      },
      {
        key: 'status',
        label: 'Estatus',
        width: 120,
        align: 'center',
        render: (row) => (
          <VortexStatusBadge status={row.status === 'ACTIVE' ? 'OK' : 'NEUTRAL'} labelOverride={row.status} />
        ),
      },
    ],
    [tokens]
  );

  const warrantyColumns: VortexGridColumnConfig<ProcurementWarrantyProviderDto>[] = useMemo(
    () => [
      {
        key: 'warrantyPolicyFolio',
        label: 'Póliza Garantía',
        width: 180,
        render: (row) => (
          <span className="font-semibold text-xs font-mono" style={{ color: tokens.accentPrimary }}>
            {row.warrantyPolicyFolio}
          </span>
        ),
      },
      {
        key: 'vendorName',
        label: 'Proveedor Autorizado',
        width: 240,
        render: (row) => <span className="font-medium text-xs">{row.vendorName}</span>,
      },
      {
        key: 'coverageType',
        label: 'Cobertura',
        width: 150,
        render: (row) => <span className="text-xs text-[var(--vtx-textSecondary)]">{row.coverageType}</span>,
      },
      {
        key: 'maxCoverageAmount',
        label: 'Monto Máximo',
        width: 140,
        align: 'right',
        render: (row) => (
          <span className="font-bold text-xs font-mono" style={{ color: tokens.accentPrimary }}>
            ${row.maxCoverageAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
        ),
      },
      {
        key: 'contactPhone',
        label: 'Contacto Técnico',
        width: 200,
        render: (row) => (
          <div>
            <div className="text-xs text-[var(--vtx-textPrimary)]">{row.contactPhone}</div>
            <div className="text-[10px] text-[var(--vtx-textMuted)]">{row.contactEmail}</div>
          </div>
        ),
      },
      {
        key: 'status',
        label: 'Estatus',
        width: 120,
        align: 'center',
        render: (row) => (
          <VortexStatusBadge status={row.status === 'ACTIVE' ? 'OK' : 'NEUTRAL'} labelOverride={row.status} />
        ),
      },
    ],
    [tokens]
  );

  return {
    paymentColumns,
    priceListColumns,
    warrantyColumns,
  };
};
