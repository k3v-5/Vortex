import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  TripCashAdvanceDisbursementDto,
  TreasuryDisbursementBatchDto,
  VendorSubcontractorAdvanceDto,
} from '../../types/modular-engine';

export interface TripCashAdvanceColumnsHandlers {
  onAuthorizeAdvance: (adv: TripCashAdvanceDisbursementDto) => void;
  onViewVoucher: (id: number) => void;
  onViewLayout: (payload: string) => void;
  onConfirmBank: (batch: TreasuryDisbursementBatchDto) => void;
  onAuthorizeVendor: (id: number, approve: boolean) => void;
  onApplyTeamSettlement: (id: number) => void;
}

export function getAdvancesColumns(
  handlers: TripCashAdvanceColumnsHandlers
): VortexDataTableColumn<TripCashAdvanceDisbursementDto>[] {
  return [
    {
      header: 'Folio / Ref. Viaje',
      render: (adv) => (
        <div>
          <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{adv.advanceNumber}</span>
          <div className="text-xs text-[var(--vtx-textMuted)]">{adv.tripReference}</div>
        </div>
      ),
    },
    {
      header: 'Operador',
      render: (adv) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{adv.operatorName}</div>
          {adv.secondaryOperatorName && (
            <div className="text-xs text-[var(--vtx-semanticCritText)]">2do: {adv.secondaryOperatorName}</div>
          )}
        </div>
      ),
    },
    {
      header: 'Importe',
      align: 'right',
      render: (adv) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          ${adv.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {adv.currency}
        </span>
      ),
    },
    {
      header: 'Método',
      align: 'center',
      render: (adv) => (
        <div>
          <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgElevated)] font-medium text-[var(--vtx-textSecondary)]">
            {adv.disbursementMethod}
          </span>
          <div className="text-[11px] text-[var(--vtx-textMuted)]">{adv.recipientBank}</div>
        </div>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (adv) => (
        <VortexStatusBadge
          status={
            adv.status === 'AUTORIZADO' ? 'info' :
            adv.status === 'DISPERSADO' ? 'active' :
            adv.status === 'RECHAZADO' ? 'inactive' :
            'warning'
          }
        >
          {adv.status}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'Autorizado Por',
      render: (adv) => (
        adv.authorizedBy ? (
          <div>
            <span className="font-semibold text-[var(--vtx-textSecondary)]">{adv.authorizedBy}</span>
            <div className="text-[10px] text-[var(--vtx-textMuted)]">
              {adv.authorizedAtUtc && new Date(adv.authorizedAtUtc).toLocaleDateString()}
            </div>
          </div>
        ) : (
          <span className="text-[var(--vtx-textMuted)] italic">Pendiente de firma</span>
        )
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (adv) => (
        <div className="flex items-center justify-center gap-1">
          {adv.status === 'PENDIENTE' && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => handlers.onAuthorizeAdvance(adv)}
            >
              Decidir
            </VortexButton>
          )}
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => handlers.onViewVoucher(adv.id)}
          >
            Vale Digital
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getBatchesColumns(
  handlers: TripCashAdvanceColumnsHandlers
): VortexDataTableColumn<TreasuryDisbursementBatchDto>[] {
  return [
    {
      header: 'Folio Lote',
      render: (b) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{b.batchFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">Token: {b.generationToken}</div>
        </div>
      ),
    },
    {
      header: 'Banco',
      align: 'center',
      render: (b) => <span className="font-bold text-[var(--vtx-textSecondary)]">{b.bankCode}</span>,
    },
    {
      header: 'Anticipos',
      align: 'center',
      render: (b) => <span className="font-semibold text-[var(--vtx-textSecondary)]">{b.itemCount}</span>,
    },
    {
      header: 'Monto Total',
      align: 'right',
      render: (b) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${b.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (b) => (
        <div>
          <VortexStatusBadge status={b.status === 'CONCILIADO' ? 'active' : 'info'}>
            {b.status}
          </VortexStatusBadge>
          {b.bankResponseFolio && (
            <div className="text-[11px] text-[var(--vtx-textMuted)] mt-0.5">Acuse: {b.bankResponseFolio}</div>
          )}
        </div>
      ),
    },
    {
      header: 'Generado Por / Fecha',
      render: (b) => (
        <div className="text-xs text-[var(--vtx-textMuted)]">
          <div>{b.generatedBy}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">
            {new Date(b.generatedAtUtc).toLocaleString()}
          </div>
        </div>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (b) => (
        <div className="flex items-center justify-center gap-1">
          {b.layoutPayload && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => handlers.onViewLayout(b.layoutPayload!)}
            >
              Ver Layout
            </VortexButton>
          )}
          {b.status === 'GENERADO' && (
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => handlers.onConfirmBank(b)}
            >
              Confirmar Banco
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getVendorsColumns(
  handlers: TripCashAdvanceColumnsHandlers
): VortexDataTableColumn<VendorSubcontractorAdvanceDto>[] {
  return [
    {
      header: 'Folio / Viaje',
      render: (v) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{v.advanceNumber}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{v.tripFolio || 'Sin viaje asignado'}</div>
        </div>
      ),
    },
    {
      header: 'Proveedor Permisionario',
      render: (v) => <span className="font-medium text-[var(--vtx-textPrimary)]">{v.vendorBusinessName}</span>,
    },
    {
      header: 'Banco / CLABE',
      render: (v) => (
        <div className="text-xs">
          <div className="font-semibold text-[var(--vtx-textSecondary)]">{v.bankName}</div>
          <div className="font-mono text-[var(--vtx-textMuted)]">{v.clabe}</div>
        </div>
      ),
    },
    {
      header: 'Importe',
      align: 'right',
      render: (v) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          ${v.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {v.currency}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (v) => (
        <VortexStatusBadge
          status={
            v.authorizationStatus === 'AUTORIZADO' ? 'info' :
            v.authorizationStatus === 'RECHAZADO' ? 'inactive' :
            'warning'
          }
        >
          {v.authorizationStatus}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'Autorizado Por',
      render: (v) => (
        v.authorizedBy ? (
          <div className="text-xs text-[var(--vtx-textMuted)]">
            <span className="font-semibold text-[var(--vtx-textSecondary)]">{v.authorizedBy}</span>
            <div className="text-[10px] text-[var(--vtx-textMuted)]">
              {v.authorizedAtUtc && new Date(v.authorizedAtUtc).toLocaleDateString()}
            </div>
          </div>
        ) : (
          <span className="text-[var(--vtx-textMuted)] italic text-xs">Pendiente</span>
        )
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (v) => (
        v.authorizationStatus === 'PENDIENTE' ? (
          <div className="flex items-center justify-center gap-1">
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => handlers.onAuthorizeVendor(v.id, true)}
            >
              Aprobar
            </VortexButton>
            <VortexButton
              variant="danger"
              size="xs"
              onClick={() => handlers.onAuthorizeVendor(v.id, false)}
            >
              Rechazar
            </VortexButton>
          </div>
        ) : null
      ),
    },
  ];
}
