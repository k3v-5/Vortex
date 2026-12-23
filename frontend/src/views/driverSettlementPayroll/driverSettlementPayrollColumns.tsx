import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  DriverPayrollSettlementDto,
  DriverSettlementBonusDetailDto,
  DriverSettlementExpenseLineDto,
  DriverSettlementDocumentAuditDto,
  DriverSettlementBankBatchDto,
} from '../../types/modular-engine';

export interface BonusWithSettlement extends DriverSettlementBonusDetailDto {
  settlementFolio: string;
  driverName: string;
}

export interface ExpenseWithSettlement extends DriverSettlementExpenseLineDto {
  settlementFolio: string;
  driverName: string;
}

export interface AuditWithSettlement extends DriverSettlementDocumentAuditDto {
  settlementFolio: string;
  driverName: string;
}

export const getSettlementColumns = (): VortexDataTableColumn<DriverPayrollSettlementDto>[] => [
  {
    id: 'folio',
    header: 'Folio / Fecha',
    render: (item) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{item.settlementFolio}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">
          {new Date(item.periodStartDateUtc).toLocaleDateString()} - {new Date(item.periodEndDateUtc).toLocaleDateString()}
        </div>
      </div>
    )
  },
  {
    id: 'driver',
    header: 'Operador / Unidad',
    render: (item) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{item.driverFullName}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">Unidad: {item.tractorUnitCode} &bull; {item.tripsCount} Viaje(s)</div>
      </div>
    )
  },
  {
    id: 'diesel',
    header: 'Rendimiento Diésel',
    render: (item) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">
          {item.dieselYieldKmPerLiter.toFixed(2)} km/L
        </div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">
          Meta: {item.targetYieldKmPerLiter.toFixed(2)} km/L ({item.actualDieselLiters} L)
        </div>
      </div>
    )
  },
  {
    id: 'breakdown',
    header: 'Bruto / Deducciones',
    render: (item) => (
      <div>
        <div className="text-[var(--vtx-semanticOkText)] font-medium text-xs">
          +${item.totalPerceptions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
        <div className="text-[var(--vtx-semanticCritText)] text-[11px]">
          -${item.totalDeductions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
      </div>
    )
  },
  {
    id: 'net',
    header: 'Neto a Pagar',
    align: 'right',
    render: (item) => (
      <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">
        ${item.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    )
  },
  {
    id: 'status',
    header: 'Estado',
    align: 'center',
    render: (item) => (
      <VortexStatusBadge status={item.status} />
    )
  }
];

export const getBonusColumns = (): VortexDataTableColumn<BonusWithSettlement>[] => [
  {
    id: 'settlement',
    header: 'Liquidación / Operador',
    render: (b) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{b.settlementFolio}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{b.driverName}</div>
      </div>
    )
  },
  {
    id: 'type',
    header: 'Tipo de Bono',
    render: (b) => <span className="font-medium text-[var(--vtx-semanticCryoText)]">{b.bonusType}</span>
  },
  {
    id: 'description',
    header: 'Descripción',
    render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.bonusDescription}</span>
  },
  {
    id: 'metric',
    header: 'Meta vs Real',
    render: (b) => (
      <div className="text-[var(--vtx-textSecondary)] font-mono text-xs">
        Meta: {b.targetMetricValue} &bull; Real: {b.actualMetricValue}
      </div>
    )
  },
  {
    id: 'amount',
    header: 'Importe Bono',
    align: 'right',
    render: (b) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        ${b.bonusAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    )
  },
  {
    id: 'approver',
    header: 'Aprobador',
    render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.approvedByUser}</span>
  },
  {
    id: 'exempt',
    header: 'Exento Fiscal',
    align: 'center',
    render: (b) => (
      <VortexStatusBadge status={b.isFiscalExempt ? 'SI' : 'NO'} />
    )
  }
];

export const getExpenseColumns = (): VortexDataTableColumn<ExpenseWithSettlement>[] => [
  {
    id: 'settlement',
    header: 'Liquidación / Operador',
    render: (exp) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{exp.settlementFolio}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{exp.driverName}</div>
      </div>
    )
  },
  {
    id: 'category',
    header: 'Categoría',
    render: (exp) => <span className="font-medium text-[var(--vtx-semanticWarnText)]">{exp.expenseCategory}</span>
  },
  {
    id: 'invoice',
    header: 'Ticket / Factura',
    render: (exp) => <span className="font-mono text-[var(--vtx-textSecondary)]">{exp.ticketInvoiceNumber}</span>
  },
  {
    id: 'vendor',
    header: 'Proveedor / Caseta',
    render: (exp) => <span className="text-[var(--vtx-textSecondary)]">{exp.stationOrVendorName}</span>
  },
  {
    id: 'amount',
    header: 'Importe',
    align: 'right',
    render: (exp) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">
        ${exp.expenseAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    )
  },
  {
    id: 'reimbursable',
    header: 'Reembolsable',
    align: 'center',
    render: (exp) => (
      <VortexStatusBadge status={exp.isReimbursable ? 'REEMBOLSABLE' : 'COMPROBADO'} />
    )
  },
  {
    id: 'approver',
    header: 'Aprobador',
    render: (exp) => <span className="text-[var(--vtx-textSecondary)]">{exp.approvedByUser}</span>
  }
];

export const getAuditColumns = (): VortexDataTableColumn<AuditWithSettlement>[] => [
  {
    id: 'settlement',
    header: 'Liquidación / Operador',
    render: (aud) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{aud.settlementFolio}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{aud.driverName}</div>
      </div>
    )
  },
  {
    id: 'trip',
    header: 'Folio Viaje',
    render: (aud) => <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{aud.tripFolio}</span>
  },
  {
    id: 'docType',
    header: 'Tipo de Documento',
    render: (aud) => <span className="text-[var(--vtx-textPrimary)]">{aud.documentType}</span>
  },
  {
    id: 'received',
    header: 'Recibido Físico',
    align: 'center',
    render: (aud) => (
      <VortexStatusBadge status={aud.isPhysicallyReceived ? 'RECIBIDO' : 'PENDIENTE'} />
    )
  },
  {
    id: 'hash',
    header: 'Hash Digital Control',
    render: (aud) => (
      <span className="font-mono text-[11px] text-[var(--vtx-textMuted)] max-w-xs truncate block" title={aud.digitalFileHash || undefined}>
        {aud.digitalFileHash || 'N/A'}
      </span>
    )
  },
  {
    id: 'approved',
    header: 'Aprobado p/ Liquidar',
    align: 'center',
    render: (aud) => (
      <VortexStatusBadge status={aud.isApprovedForSettlement ? 'APROBADO' : 'PENDIENTE'} />
    )
  },
  {
    id: 'auditor',
    header: 'Auditor',
    render: (aud) => <span className="text-[var(--vtx-textSecondary)]">{aud.auditedByUser}</span>
  }
];

export const getBankBatchColumns = (): VortexDataTableColumn<DriverSettlementBankBatchDto>[] => [
  {
    id: 'folio',
    header: 'Folio Lote',
    render: (b) => <span className="font-semibold text-[var(--vtx-textPrimary)] font-mono">{b.batchFolio}</span>
  },
  {
    id: 'bank',
    header: 'Banco / Cuenta Emisora',
    render: (b) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{b.bankCode}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] font-mono">Cta: {b.sourceAccount}</div>
      </div>
    )
  },
  {
    id: 'count',
    header: 'Liquidaciones',
    align: 'center',
    render: (b) => <span className="font-bold text-[var(--vtx-semanticCritText)]">{b.settlementsCount}</span>
  },
  {
    id: 'total',
    header: 'Monto Total',
    align: 'right',
    render: (b) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        ${b.totalAmountDisbursed.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    )
  },
  {
    id: 'layout',
    header: 'Archivo Layout',
    render: (b) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{b.layoutFileName}</span>
  },
  {
    id: 'dispersed',
    header: 'Dispersado Por / Fecha',
    render: (b) => (
      <div>
        <div className="text-[var(--vtx-textPrimary)]">{b.dispersedByUser}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{new Date(b.dispersedAtUtc).toLocaleString()}</div>
      </div>
    )
  },
  {
    id: 'status',
    header: 'Estado',
    align: 'center',
    render: (b) => <VortexStatusBadge status={b.status} />
  }
];

export const getCfdiColumns = (
  onStampCfdi: (id: number) => void
): VortexDataTableColumn<DriverPayrollSettlementDto>[] => [
  {
    id: 'settlement',
    header: 'Liquidación / Operador',
    render: (s) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{s.settlementFolio}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{s.driverFullName}</div>
      </div>
    )
  },
  {
    id: 'rfc',
    header: 'RFC Operador',
    render: (s) => <span className="font-mono text-[var(--vtx-textSecondary)]">{s.driverRfc}</span>
  },
  {
    id: 'net',
    header: 'Neto Fiscal',
    align: 'right',
    render: (s) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">
        ${s.netFiscalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    )
  },
  {
    id: 'uuid',
    header: 'UUID Fiscal SAT',
    render: (s) => (
      <span className="font-mono text-[var(--vtx-semanticCryoText)] text-[11px]">
        {s.cfdiFiscalUuid || 'Pendiente de Timbrado'}
      </span>
    )
  },
  {
    id: 'date',
    header: 'Fecha Timbrado',
    render: (s) => (
      <span className="text-[var(--vtx-textMuted)]">
        {s.cfdiStampedAtUtc ? new Date(s.cfdiStampedAtUtc).toLocaleString() : 'N/A'}
      </span>
    )
  },
  {
    id: 'notification',
    header: 'Notificación Email',
    align: 'center',
    render: (s) => (
      <VortexStatusBadge status={s.emailNotificationSent ? 'ENVIADO' : 'NO_ENVIADO'} />
    )
  },
  {
    id: 'action',
    header: 'Acción',
    align: 'center',
    render: (s) => (
      !s.cfdiFiscalUuid && (s.status === 'Authorized' || s.status === 'DisbursedSpei') ? (
        <VortexButton
          variant="primary"
          size="xs"
          onClick={() => onStampCfdi(s.id)}
        >
          Timbrar SAT
        </VortexButton>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-[11px]">&mdash;</span>
      )
    )
  }
];
