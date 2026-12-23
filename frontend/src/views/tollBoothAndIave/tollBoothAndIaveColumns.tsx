import { useMemo } from 'react';
import {
  TollBoothMasterDto,
  IaveTagTransactionDto,
  TollConcessionCfdiReconciliationDto,
  TollClearanceDisputeDto,
  TollTripLiquidationAssignmentDto
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';

export const useBoothColumns = (): VortexDataTableColumn<TollBoothMasterDto>[] => {
  return useMemo(() => [
    {
      header: 'Código',
      id: 'code',
      render: (b) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{b.boothCode}</span>,
    },
    {
      header: 'Caseta',
      id: 'name',
      render: (b) => <span className="font-medium text-[var(--vtx-textPrimary)]">{b.name}</span>,
    },
    {
      header: 'Concesionaria',
      id: 'concessionaire',
      render: (b) => (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">
          {b.concessionaire}
        </span>
      ),
    },
    {
      header: 'Tramo Carretero',
      id: 'section',
      render: (b) => <span>{b.highwaySection}</span>,
    },
    {
      header: 'Estado',
      id: 'state',
      render: (b) => <span>{b.state}</span>,
    },
    {
      header: 'Tarifa 5 Ejes',
      id: 'r5',
      align: 'right',
      render: (b) => <span className="font-mono">${b.rate5Axles.toFixed(2)}</span>,
    },
    {
      header: 'Tarifa 6 Ejes',
      id: 'r6',
      align: 'right',
      render: (b) => <span className="font-mono">${b.rate6Axles.toFixed(2)}</span>,
    },
    {
      header: 'Tarifa Full (9)',
      id: 'r9',
      align: 'right',
      render: (b) => <span className="font-mono font-bold">${b.rate9Axles.toFixed(2)}</span>,
    },
    {
      header: 'Estatus',
      id: 'status',
      align: 'center',
      render: (b) => <VortexStatusBadge status={b.status} />,
    },
  ], []);
};

interface TransactionColumnActions {
  onAuthorize: (tx: IaveTagTransactionDto) => void;
  onCfdi: (tx: IaveTagTransactionDto) => void;
  onDispute: (tx: IaveTagTransactionDto) => void;
  onLiquidation: (tx: IaveTagTransactionDto) => void;
}

export const useTransactionColumns = ({
  onAuthorize,
  onCfdi,
  onDispute,
  onLiquidation,
}: TransactionColumnActions): VortexDataTableColumn<IaveTagTransactionDto>[] => {
  return useMemo(() => [
    {
      header: 'Tag / Tarjeta',
      id: 'tag',
      render: (tx) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{tx.tagNumber}</span>,
    },
    {
      header: 'Unidad',
      id: 'unit',
      render: (tx) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{tx.vehicleUnitNumber}</span>,
    },
    {
      header: 'Plaza de Cobro',
      id: 'booth',
      render: (tx) => <span className="font-medium">{tx.tollBoothName}</span>,
    },
    {
      header: 'Fecha Cruce',
      id: 'date',
      render: (tx) => <span className="text-xs">{new Date(tx.crossingDateTimeUtc).toLocaleString('es-MX')}</span>,
    },
    {
      header: 'Carril',
      id: 'lane',
      render: (tx) => <span className="font-mono">{tx.laneNumber}</span>,
    },
    {
      header: 'Importe',
      id: 'amount',
      align: 'right',
      render: (tx) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">${tx.debitedAmount.toFixed(2)}</span>,
    },
    {
      header: 'Ejes',
      id: 'axles',
      align: 'center',
      render: (tx) => <span>{tx.axlesDetected}</span>,
    },
    {
      header: 'Proveedor',
      id: 'provider',
      render: (tx) => (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
          {tx.tagProvider}
        </span>
      ),
    },
    {
      header: 'Estatus',
      id: 'status',
      align: 'center',
      render: (tx) => <VortexStatusBadge status={tx.reconciliationStatus} />,
    },
    {
      header: 'Acciones',
      id: 'actions',
      align: 'center',
      render: (tx) => (
        <div className="flex items-center justify-center gap-1">
          {!tx.isAuthorized && (
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => onAuthorize(tx)}
            >
              Autorizar
            </VortexButton>
          )}
          <VortexButton
            size="sm"
            variant="success"
            onClick={() => onCfdi(tx)}
          >
            CFDI
          </VortexButton>
          <VortexButton
            size="sm"
            variant="secondary"
            onClick={() => onDispute(tx)}
          >
            Disputa
          </VortexButton>
          <VortexButton
            size="sm"
            variant="secondary"
            onClick={() => onLiquidation(tx)}
          >
            Viaje
          </VortexButton>
        </div>
      ),
    },
  ], [onAuthorize, onCfdi, onDispute, onLiquidation]);
};

export const useReconciliationColumns = (): VortexDataTableColumn<TollConcessionCfdiReconciliationDto>[] => {
  return useMemo(() => [
    {
      header: 'UUID SAT',
      id: 'uuid',
      render: (r) => <span className="font-mono text-xs font-bold text-[var(--vtx-textPrimary)]">{r.cfdiUuid}</span>,
    },
    {
      header: 'Concesionaria',
      id: 'concessionaire',
      render: (r) => <span className="font-medium">{r.concessionaireName}</span>,
    },
    {
      header: 'RFC Emisor',
      id: 'rfc',
      render: (r) => <span className="font-mono text-xs">{r.concessionaireRfc}</span>,
    },
    {
      header: 'Factura',
      id: 'invoice',
      render: (r) => <span className="font-mono">{r.invoiceSeriesFolio}</span>,
    },
    {
      header: 'Esperado',
      id: 'expected',
      align: 'right',
      render: (r) => <span className="font-mono">${r.expectedAmount.toFixed(2)}</span>,
    },
    {
      header: 'Facturado',
      id: 'invoiced',
      align: 'right',
      render: (r) => <span className="font-mono font-bold">${r.invoicedAmount.toFixed(2)}</span>,
    },
    {
      header: 'Diferencia',
      id: 'diff',
      align: 'right',
      render: (r) => (
        <span className={`font-mono font-bold ${
          r.differenceAmount === 0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'
        }`}>
          ${r.differenceAmount.toFixed(2)}
        </span>
      ),
    },
    {
      header: 'Estatus',
      id: 'status',
      align: 'center',
      render: (r) => <VortexStatusBadge status={r.reconciliationStatus} />,
    },
    {
      header: 'Notas / Dictamen',
      id: 'notes',
      render: (r) => <span className="text-xs text-[var(--vtx-textMuted)]">{r.notes}</span>,
    },
  ], []);
};

interface DisputeColumnActions {
  onResolveDispute: (d: TollClearanceDisputeDto) => void;
}

export const useDisputeColumns = ({
  onResolveDispute,
}: DisputeColumnActions): VortexDataTableColumn<TollClearanceDisputeDto>[] => {
  return useMemo(() => [
    {
      header: 'Folio Disputa',
      id: 'folio',
      render: (d) => <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">{d.disputeFolio}</span>,
    },
    {
      header: 'Tipo Disputa',
      id: 'type',
      render: (d) => <span className="font-medium">{d.disputeType}</span>,
    },
    {
      header: 'Monto Reclamado',
      id: 'claimed',
      align: 'right',
      render: (d) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">${d.claimedAmount.toFixed(2)}</span>,
    },
    {
      header: 'Monto Reembolsado',
      id: 'refunded',
      align: 'right',
      render: (d) => (
        <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">
          ${d.refundedAmount ? d.refundedAmount.toFixed(2) : '0.00'}
        </span>
      ),
    },
    {
      header: 'Ticket Concesionaria',
      id: 'ticket',
      render: (d) => <span className="font-mono text-xs">{d.concessionaireTicketNumber || 'S/N'}</span>,
    },
    {
      header: 'Estatus',
      id: 'status',
      align: 'center',
      render: (d) => <VortexStatusBadge status={d.status} />,
    },
    {
      header: 'Fecha Registro',
      id: 'date',
      render: (d) => <span className="text-xs">{new Date(d.filingDateUtc).toLocaleDateString('es-MX')}</span>,
    },
    {
      header: 'Acciones',
      id: 'actions',
      align: 'center',
      render: (d) => (
        d.status === 'Registered' ? (
          <VortexButton
            size="sm"
            variant="success"
            onClick={() => onResolveDispute(d)}
          >
            Dictaminar
          </VortexButton>
        ) : null
      ),
    },
  ], [onResolveDispute]);
};

export const useLiquidationColumns = (): VortexDataTableColumn<TollTripLiquidationAssignmentDto>[] => {
  return useMemo(() => [
    {
      header: 'Bitácora Viaje',
      id: 'trip',
      render: (a) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">#{a.tripAssignmentId}</span>,
    },
    {
      header: 'Tipo Asignación',
      id: 'type',
      render: (a) => <span className="font-medium">{a.assignmentType}</span>,
    },
    {
      header: 'Monto Aplicado',
      id: 'amount',
      align: 'right',
      render: (a) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">${a.amountApplied.toFixed(2)}</span>,
    },
    {
      header: 'Deducible',
      id: 'deductible',
      align: 'center',
      render: (a) => (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          {a.isDeductibleInLiquidation ? 'Sí' : 'No'}
        </span>
      ),
    },
    {
      header: 'Estatus Liquidación',
      id: 'status',
      align: 'center',
      render: (a) => <VortexStatusBadge status={a.liquidationStatus} />,
    },
    {
      header: 'Notas de Liquidación',
      id: 'notes',
      render: (a) => <span className="text-xs text-[var(--vtx-textMuted)]">{a.settlementNotes}</span>,
    },
  ], []);
};
