import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  FixedAssetDisposalInvoiceDto,
  FixedAssetDepreciationLedgerDto,
  AssetIdleUnitMonitoringDto,
} from '../../types/modular-engine';

export function createDisposalsColumns(
  onStamp: (id: number) => void,
  onCancel: (id: number) => void
): VortexDataTableColumn<FixedAssetDisposalInvoiceDto>[] {
  return [
    {
      id: 'invoiceFolio',
      header: 'Folio',
      render: (inv) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{inv.invoiceFolio}</span>
      ),
    },
    {
      id: 'assetIdentifier',
      header: 'Activo',
      render: (inv) => (
        <div>
          <span className="font-semibold text-[var(--vtx-semanticCryoText)]">
            {inv.assetIdentifier}
          </span>
          <div className="text-xs text-[var(--vtx-textMuted)] truncate max-w-xs">
            {inv.assetDescription}
          </div>
        </div>
      ),
    },
    {
      id: 'buyerName',
      header: 'Comprador',
      render: (inv) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{inv.buyerName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{inv.buyerRfc}</div>
        </div>
      ),
    },
    {
      id: 'salePrice',
      header: 'Precio Venta',
      align: 'right',
      render: (inv) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${inv.salePrice.toLocaleString('es-MX', { minimumFractionDigits: 2 })}{' '}
          {inv.currency}
        </span>
      ),
    },
    {
      id: 'taxAmount',
      header: 'IVA (16%)',
      align: 'right',
      render: (inv) => (
        <span className="text-[var(--vtx-textMuted)]">
          ${inv.taxAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'total',
      header: 'Total Factura',
      align: 'right',
      render: (inv) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${inv.total.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'accountingGainLoss',
      header: 'Utilidad / Pérdida',
      align: 'right',
      render: (inv) => (
        <span
          className={`font-semibold ${
            inv.accountingGainLoss >= 0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'
          }`}
        >
          {inv.accountingGainLoss >= 0 ? '+' : ''}$
          {inv.accountingGainLoss.toLocaleString('es-MX', {
            minimumFractionDigits: 2,
          })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (inv) => (
        <VortexStatusBadge
          status={
            inv.status === 'TIMBRADA'
              ? 'active'
              : inv.status === 'BORRADOR'
              ? 'pending'
              : 'error'
          }
          labelOverride={inv.status}
        />
      ),
    },
    {
      id: 'fiscalUuid',
      header: 'UUID Fiscal',
      align: 'center',
      render: (inv) =>
        inv.fiscalUuid ? (
          <span
            className="text-xs font-mono text-[var(--vtx-textMuted)]"
            title={inv.fiscalUuid}
          >
            {inv.fiscalUuid.substring(0, 8)}...
          </span>
        ) : (
          <span className="text-xs text-[var(--vtx-textSecondary)]">—</span>
        ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (inv) => (
        <div className="flex items-center justify-center gap-1.5">
          {inv.status === 'BORRADOR' && (
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => onStamp(inv.id)}
              title="Timbrar con PAC SAT"
            >
              Timbrar
            </VortexButton>
          )}
          {inv.status !== 'CANCELADA' && (
            <VortexButton
              variant="danger"
              size="xs"
              onClick={() => onCancel(inv.id)}
              title="Cancelar factura"
            >
              Cancelar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function createDepreciationColumns(
  onCancel: (id: number) => void
): VortexDataTableColumn<FixedAssetDepreciationLedgerDto>[] {
  return [
    {
      id: 'period',
      header: 'Ejercicio/Mes',
      render: (dep) => (
        <span className="font-semibold text-[var(--vtx-semanticCryoText)]">
          {dep.fiscalYear}-
          {dep.fiscalPeriodMonth < 10
            ? `0${dep.fiscalPeriodMonth}`
            : dep.fiscalPeriodMonth}
        </span>
      ),
    },
    {
      id: 'assetIdentifier',
      header: 'Activo',
      render: (dep) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{dep.assetIdentifier}</span>
      ),
    },
    {
      id: 'assetDescription',
      header: 'Descripción',
      render: (dep) => (
        <span className="text-[var(--vtx-textMuted)] text-xs">{dep.assetDescription}</span>
      ),
    },
    {
      id: 'acquisitionCostMoi',
      header: 'Costo MOI',
      align: 'right',
      render: (dep) => (
        <span className="font-medium text-[var(--vtx-textSecondary)]">
          $
          {dep.acquisitionCostMoi.toLocaleString('es-MX', {
            minimumFractionDigits: 2,
          })}
        </span>
      ),
    },
    {
      id: 'monthlyDepreciationAmount',
      header: 'Deprec. Mes',
      align: 'right',
      render: (dep) => (
        <span className="font-bold text-[var(--vtx-semanticCritText)]">
          $
          {dep.monthlyDepreciationAmount.toLocaleString('es-MX', {
            minimumFractionDigits: 2,
          })}
        </span>
      ),
    },
    {
      id: 'newAccumulatedDepreciation',
      header: 'Deprec. Acumulada',
      align: 'right',
      render: (dep) => (
        <span className="text-[var(--vtx-textMuted)]">
          $
          {dep.newAccumulatedDepreciation.toLocaleString('es-MX', {
            minimumFractionDigits: 2,
          })}
        </span>
      ),
    },
    {
      id: 'currentBookValue',
      header: 'Valor en Libros',
      align: 'right',
      render: (dep) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          $
          {dep.currentBookValue.toLocaleString('es-MX', {
            minimumFractionDigits: 2,
          })}
        </span>
      ),
    },
    {
      id: 'accountingPolicyFolio',
      header: 'Póliza Contable',
      align: 'center',
      render: (dep) => (
        <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
          {dep.accountingPolicyFolio}
        </span>
      ),
    },
    {
      id: 'policyStatus',
      header: 'Estatus',
      align: 'center',
      render: (dep) => (
        <VortexStatusBadge
          status={dep.policyStatus === 'APLICADA' ? 'active' : 'error'}
          labelOverride={dep.policyStatus}
        />
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (dep) =>
        dep.canCancel && dep.policyStatus !== 'CANCELADA' ? (
          <VortexButton
            variant="danger"
            size="xs"
            onClick={() => onCancel(dep.id)}
          >
            Cancelar
          </VortexButton>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">Cerrada</span>
        ),
    },
  ];
}

export function createIdleUnitsColumns(
  onAuthorize: (unit: AssetIdleUnitMonitoringDto) => void
): VortexDataTableColumn<AssetIdleUnitMonitoringDto>[] {
  return [
    {
      id: 'economicNumber',
      header: 'Económico',
      render: (unit) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{unit.economicNumber}</span>
      ),
    },
    {
      id: 'unitStatus',
      header: 'Estatus',
      render: (unit) => (
        <VortexStatusBadge status="neutral" labelOverride={unit.unitStatus} />
      ),
    },
    {
      id: 'yardName',
      header: 'Ubicación / Patio',
      render: (unit) => <span className="text-[var(--vtx-textSecondary)]">{unit.yardName}</span>,
    },
    {
      id: 'idleHours',
      header: 'Horas Detenido',
      align: 'right',
      render: (unit) => (
        <span className="font-bold text-[var(--vtx-semanticWarnText)]">
          {unit.idleHours.toFixed(1)} hrs
        </span>
      ),
    },
    {
      id: 'idleReason',
      header: 'Motivo de Espera',
      render: (unit) => (
        <span className="text-[var(--vtx-textMuted)] text-xs max-w-xs truncate">
          {unit.idleReason}
        </span>
      ),
    },
    {
      id: 'requiresSupervisorAuthorization',
      header: 'Alerta Horas',
      align: 'center',
      render: (unit) =>
        unit.requiresSupervisorAuthorization ? (
          <VortexStatusBadge status="error" labelOverride="Alerta Excedida" />
        ) : (
          <VortexStatusBadge status="active" labelOverride="Dentro de Rango" />
        ),
    },
    {
      id: 'isAuthorizedToDispatch',
      header: 'Autorización Despacho',
      align: 'center',
      render: (unit) =>
        unit.isAuthorizedToDispatch ? (
          <div className="text-xs text-[var(--vtx-semanticOkText)] font-medium">
            ✓ Autorizado ({unit.authorizedBy})
          </div>
        ) : (
          <span className="text-xs text-[var(--vtx-semanticCritText)] font-medium">
            ✗ Pendiente Autorizar
          </span>
        ),
    },
    {
      id: 'action',
      header: 'Acción',
      align: 'center',
      render: (unit) =>
        !unit.isAuthorizedToDispatch ? (
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => onAuthorize(unit)}
          >
            Autorizar
          </VortexButton>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">Completado</span>
        ),
    },
  ];
}
