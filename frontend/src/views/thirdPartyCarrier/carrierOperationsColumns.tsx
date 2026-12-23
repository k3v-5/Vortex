import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
  VortexThemeTokens,
} from '../../components/vortex';
import {
  SubcontractedTripAssignmentDto,
  CarrierFreightSettlementDto,
  CarrierInvoiceReconciliationDto,
} from '../../types/modular-engine';

export const createTripColumns = (
  _tokens: VortexThemeTokens,
  _t: (key: string, defaultVal?: string) => string,
  handleCompleteDelivery: (tripId: number) => void
): VortexDataTableColumn<SubcontractedTripAssignmentDto>[] => [
  {
    id: 'assignmentFolio',
    header: 'Folio Asignación',
    accessor: (t: SubcontractedTripAssignmentDto) => (
      <span className="font-semibold text-[var(--vtx-accentPrimary)]">{t.assignmentFolio}</span>
    ),
  },
  {
    id: 'carrier',
    header: 'Permisionario / Tractor',
    accessor: (t: SubcontractedTripAssignmentDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{t.carrierName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">Tractor: {t.equipmentEconomicNumber}</div>
      </div>
    ),
  },
  {
    id: 'clientName',
    header: 'Cliente Remitente',
    accessor: (t: SubcontractedTripAssignmentDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{t.clientName}</span>
    ),
  },
  {
    id: 'route',
    header: 'Ruta (Origen → Destino)',
    accessor: (t: SubcontractedTripAssignmentDto) => (
      <div className="text-xs">
        <div className="font-semibold text-[var(--vtx-accentPrimary)]">{t.originCity}</div>
        <div className="text-[var(--vtx-textMuted)]">↓ {t.destinationCity}</div>
      </div>
    ),
  },
  {
    id: 'freightRate',
    header: 'Flete Pactado',
    accessor: (t: SubcontractedTripAssignmentDto) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">
        ${t.agreedFreightRate.toLocaleString()} {t.currency}
      </span>
    ),
  },
  {
    id: 'advances',
    header: 'Anticipos (Diésel/Peaje)',
    accessor: (t: SubcontractedTripAssignmentDto) => (
      <div className="text-xs">
        <div>Diésel: ${t.advanceFuelAmount.toLocaleString()}</div>
        <div className="text-[var(--vtx-textMuted)]">Casetas: ${t.advanceTollAmount.toLocaleString()}</div>
      </div>
    ),
  },
  {
    id: 'scheduledDeparture',
    header: 'Salida Programada',
    accessor: (t: SubcontractedTripAssignmentDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{t.scheduledDeparture.slice(0, 16).replace('T', ' ')}</span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (t: SubcontractedTripAssignmentDto) => (
      <VortexStatusBadge
        status={
          t.status === 'Liquidado'
            ? 'COMPLETED'
            : t.status === 'Entregado'
            ? 'ACTIVE'
            : 'PENDING'
        }
        labelOverride={t.status}
      />
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    accessor: (t: SubcontractedTripAssignmentDto) => (
      t.status === 'Asignado' || t.status === 'EnRuta' ? (
        <VortexButton
          variant="success"
          size="xs"
          onClick={() => handleCompleteDelivery(t.id)}
        >
          Confirmar Entrega
        </VortexButton>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Concluido</span>
      )
    ),
  },
];

export const createSettlementColumns = (
  _tokens: VortexThemeTokens,
  _t: (key: string, defaultVal?: string) => string,
  handleAuthorizeSettlement: (id: number) => void,
  handleDisburseSettlement: (id: number) => void
): VortexDataTableColumn<CarrierFreightSettlementDto>[] => [
  {
    id: 'settlementFolio',
    header: 'Folio Liquidación',
    accessor: (s: CarrierFreightSettlementDto) => (
      <span className="font-semibold text-[var(--vtx-accentPrimary)]">{s.settlementFolio}</span>
    ),
  },
  {
    id: 'assignmentFolio',
    header: 'Viaje Subcontratado',
    accessor: (s: CarrierFreightSettlementDto) => (
      <span className="text-xs font-mono text-[var(--vtx-textSecondary)]">{s.assignmentFolio}</span>
    ),
  },
  {
    id: 'carrierName',
    header: 'Permisionario',
    accessor: (s: CarrierFreightSettlementDto) => (
      <span className="text-xs font-medium text-[var(--vtx-textPrimary)]">{s.carrierName}</span>
    ),
  },
  {
    id: 'grossFreightAmount',
    header: 'Flete Bruto',
    accessor: (s: CarrierFreightSettlementDto) => (
      <span className="text-xs text-[var(--vtx-textPrimary)]">${s.grossFreightAmount.toLocaleString()}</span>
    ),
  },
  {
    id: 'ivaAmount',
    header: 'IVA (16%)',
    accessor: (s: CarrierFreightSettlementDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">${s.ivaAmount.toLocaleString()}</span>
    ),
  },
  {
    id: 'ivaWithholdingAmount',
    header: 'Ret. IVA (4%)',
    accessor: (s: CarrierFreightSettlementDto) => (
      <span className="text-xs text-[var(--vtx-semanticCritText)] font-semibold">-${s.ivaWithholdingAmount.toLocaleString()}</span>
    ),
  },
  {
    id: 'totalAdvancesDeduction',
    header: 'Anticipos',
    accessor: (s: CarrierFreightSettlementDto) => (
      <span className="text-xs text-[var(--vtx-semanticWarnText)]">-${s.totalAdvancesDeduction.toLocaleString()}</span>
    ),
  },
  {
    id: 'netPayableAmount',
    header: 'Neto a Pagar',
    accessor: (s: CarrierFreightSettlementDto) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">${s.netPayableAmount.toLocaleString()}</span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (s: CarrierFreightSettlementDto) => (
      <VortexStatusBadge
        status={
          s.status === 'Pagado'
            ? 'COMPLETED'
            : s.status === 'Autorizado'
            ? 'ACTIVE'
            : 'NEUTRAL'
        }
        labelOverride={s.status}
      />
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    accessor: (s: CarrierFreightSettlementDto) => (
      <div className="flex justify-end gap-1.5">
        {s.status === 'Borrador' && (
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => handleAuthorizeSettlement(s.id)}
          >
            Autorizar
          </VortexButton>
        )}
        {s.status === 'Autorizado' && (
          <VortexButton
            variant="success"
            size="xs"
            onClick={() => handleDisburseSettlement(s.id)}
          >
            Dispersar SPEI
          </VortexButton>
        )}
        {s.status === 'Pagado' && (
          <span className="text-[11px] text-[var(--vtx-textMuted)] font-mono">Ref: {s.paymentReferenceSpei}</span>
        )}
      </div>
    ),
  },
];

export const createInvoiceColumns = (
  _tokens: VortexThemeTokens,
  _t: (key: string, defaultVal?: string) => string
): VortexDataTableColumn<CarrierInvoiceReconciliationDto>[] => [
  {
    id: 'cfdiUuid',
    header: 'UUID Fiscal (CFDI)',
    accessor: (inv: CarrierInvoiceReconciliationDto) => (
      <span className="font-mono text-xs text-[var(--vtx-accentPrimary)]">{inv.cfdiUuid}</span>
    ),
  },
  {
    id: 'invoice',
    header: 'Factura',
    accessor: (inv: CarrierInvoiceReconciliationDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">{inv.invoiceSeries}-{inv.invoiceFolio}</span>
    ),
  },
  {
    id: 'carrierName',
    header: 'Permisionario',
    accessor: (inv: CarrierInvoiceReconciliationDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{inv.carrierName}</span>
    ),
  },
  {
    id: 'settlementFolio',
    header: 'Liquidación Asociada',
    accessor: (inv: CarrierInvoiceReconciliationDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{inv.settlementFolio}</span>
    ),
  },
  {
    id: 'invoiceTotalAmount',
    header: 'Importe Facturado',
    accessor: (inv: CarrierInvoiceReconciliationDto) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">${inv.invoiceTotalAmount.toLocaleString()}</span>
    ),
  },
  {
    id: 'invoiceIvaWithheld',
    header: 'IVA Retenido (4%)',
    accessor: (inv: CarrierInvoiceReconciliationDto) => (
      <span className="text-xs text-[var(--vtx-semanticCritText)] font-semibold">${inv.invoiceIvaWithheld.toLocaleString()}</span>
    ),
  },
  {
    id: 'satBlacklist',
    header: 'Listas SAT 69-B',
    accessor: () => (
      <span className="px-2 py-0.5 rounded text-[11px] bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
        🛡️ CUMPLIDO
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus Conciliación',
    accessor: (inv: CarrierInvoiceReconciliationDto) => (
      <VortexStatusBadge
        status={inv.reconciliationStatus === 'Conciliado' ? 'ACTIVE' : 'WARNING'}
        labelOverride={inv.reconciliationStatus}
      />
    ),
  },
];
