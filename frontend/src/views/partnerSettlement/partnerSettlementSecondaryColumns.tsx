import { useMemo } from 'react';
import {
  VortexDataTableColumn,
  VortexCopyChip,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  YardMovementSettlementDto,
  TieDownCrewSettlementDto,
  PartnerSettlementAuditLogDto,
} from '../../types/modular-engine';

export const useYardColumns = () => {
  return useMemo<VortexDataTableColumn<YardMovementSettlementDto>[]>(() => [
    {
      id: 'folio',
      header: 'Folio / Terminal',
      accessor: (y) => (
        <div>
          <VortexCopyChip value={y.folio} label={y.folio} />
          <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{y.yardFacilityName}</p>
        </div>
      )
    },
    {
      id: 'shunter',
      header: 'Operador Shunter',
      accessor: (y) => (
        <div>
          <p className="font-medium text-[var(--vtx-textPrimary)]">{y.shunterOperatorName}</p>
          <p className="text-xs text-[var(--vtx-textMuted)]">{y.movementTypeCode}</p>
        </div>
      )
    },
    {
      id: 'tractor',
      header: 'Tractor / Remolque',
      align: 'center',
      accessor: (y) => (
        <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
          {y.tractorCode} / {y.trailerCode}
        </span>
      )
    },
    {
      id: 'movements',
      header: 'Movimientos',
      align: 'center',
      accessor: (y) => <span className="font-bold text-[var(--vtx-textPrimary)]">{y.movementsCount}</span>
    },
    {
      id: 'rate',
      header: 'Tarifa Unitaria',
      align: 'right',
      accessor: (y) => (
        <span className="text-[var(--vtx-textSecondary)]">
          ${y.ratePerMovement.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      )
    },
    {
      id: 'total',
      header: 'Total a Pagar',
      align: 'right',
      accessor: (y) => (
        <span className="font-bold text-[var(--vtx-accentPrimary)]">
          ${y.totalAmountPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      )
    },
    {
      id: 'receipt',
      header: 'Recibo',
      align: 'center',
      accessor: (y) => (
        <span className="font-mono text-xs bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded text-[var(--vtx-textSecondary)]">
          {y.receiptNumber}
        </span>
      )
    }
  ], []);
};

export const useTieDownColumns = () => {
  return useMemo<VortexDataTableColumn<TieDownCrewSettlementDto>[]>(() => [
    {
      id: 'folio',
      header: 'Folio / Cuadrilla',
      accessor: (t) => (
        <div>
          <VortexCopyChip value={t.folio} label={t.folio} />
          <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{t.crewLeaderName}</p>
        </div>
      )
    },
    {
      id: 'type',
      header: 'Tipo Maniobra',
      accessor: (t) => (
        <span className="font-medium text-xs bg-[var(--vtx-bgElevated)] text-[var(--vtx-accentPrimary)] px-2 py-0.5 rounded">
          {t.tieDownType}
        </span>
      )
    },
    {
      id: 'waybill',
      header: 'Carta Porte / Unidad',
      align: 'center',
      accessor: (t) => (
        <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
          {t.waybillNumber} ({t.tractorCode})
        </span>
      )
    },
    {
      id: 'date',
      header: 'Fecha',
      align: 'center',
      accessor: (t) => <span className="text-xs text-[var(--vtx-textMuted)]">{t.serviceDateUtc.split('T')[0]}</span>
    },
    {
      id: 'rate',
      header: 'Importe Recibo',
      align: 'right',
      accessor: (t) => (
        <span className="font-bold text-[var(--vtx-accentPrimary)]">
          ${t.rateAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      )
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      accessor: (t) => <VortexStatusBadge status={t.settlementStatus} />
    }
  ], []);
};

export const useAuditColumns = () => {
  return useMemo<VortexDataTableColumn<PartnerSettlementAuditLogDto>[]>(() => [
    {
      id: 'folio',
      header: 'Folio / Evento',
      accessor: (log) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{log.folio}</span>
    },
    {
      id: 'action',
      header: 'Tipo Acción',
      accessor: (log) => <VortexStatusBadge status={log.actionType} />
    },
    {
      id: 'user',
      header: 'Usuario',
      accessor: (log) => <span className="text-xs text-[var(--vtx-textSecondary)]">{log.performedBy}</span>
    },
    {
      id: 'timestamp',
      header: 'Fecha / Hora',
      accessor: (log) => <span className="text-xs text-[var(--vtx-textMuted)]">{log.eventTimestampUtc.replace('T', ' ').split('.')[0]}</span>
    },
    {
      id: 'comments',
      header: 'Comentarios',
      accessor: (log) => <span className="text-xs text-[var(--vtx-textSecondary)]">{log.comments}</span>
    },
    {
      id: 'seal',
      header: 'Sello Criptográfico',
      align: 'center',
      accessor: (log) => (
        log.digitalSeal ? (
          <VortexCopyChip value={log.digitalSeal} label={`${log.digitalSeal.substring(0, 16)}...`} />
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">N/A</span>
        )
      )
    }
  ], []);
};
