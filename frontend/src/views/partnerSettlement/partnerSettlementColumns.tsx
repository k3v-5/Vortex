import { useMemo } from 'react';
import {
  VortexDataTableColumn,
  VortexCheckbox,
  VortexCopyChip,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  SpecializedPartnerSettlementDto,
  AllyCarrierSettlementDto,
} from '../../types/modular-engine';

export interface UsePartnerColumnsParams {
  partnerSettlements: SpecializedPartnerSettlementDto[];
  selectedSettlementIds: number[];
  setSelectedSettlementIds: (ids: number[] | ((prev: number[]) => number[])) => void;
  onViewDetail: (settlement: SpecializedPartnerSettlementDto) => void;
  onAuthorize: (settlementId: number) => void;
  onOpenDeauthorize: (settlement: SpecializedPartnerSettlementDto) => void;
}

export const usePartnerColumns = ({
  partnerSettlements,
  selectedSettlementIds,
  setSelectedSettlementIds,
  onViewDetail,
  onAuthorize,
  onOpenDeauthorize,
}: UsePartnerColumnsParams) => {
  const toggleSelectSettlement = (id: number) => {
    setSelectedSettlementIds(prev =>
      prev.includes(id) ? prev.filter(x => x !== id) : [...prev, id]
    );
  };

  return useMemo<VortexDataTableColumn<SpecializedPartnerSettlementDto>[]>(() => [
    {
      id: 'select',
      header: (
        <VortexCheckbox
          checked={partnerSettlements.length > 0 && selectedSettlementIds.length === partnerSettlements.filter(p => p.isAuthorized).length}
          onChange={() => {
            const authIds = partnerSettlements.filter(p => p.isAuthorized).map(p => p.id);
            setSelectedSettlementIds(selectedSettlementIds.length === authIds.length ? [] : authIds);
          }}
        />
      ),
      accessor: (p) => (
        p.isAuthorized && p.settlementStatus !== 'DISPERSADA' ? (
          <VortexCheckbox
            checked={selectedSettlementIds.includes(p.id)}
            onChange={() => toggleSelectSettlement(p.id)}
          />
        ) : null
      )
    },
    {
      id: 'folio',
      header: 'Folio / Socio',
      accessor: (p) => (
        <div>
          <VortexCopyChip value={p.folio} label={p.folio} />
          <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{p.partnerName} ({p.partnerRfc})</p>
        </div>
      )
    },
    {
      id: 'tractor',
      header: 'Tractor',
      accessor: (p) => (
        <span className="font-mono text-xs bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded text-[var(--vtx-textSecondary)]">
          {p.tractorEconomicNumber}
        </span>
      )
    },
    {
      id: 'period',
      header: 'Periodo',
      accessor: (p) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">
          {p.periodStartUtc.split('T')[0]} al {p.periodEndUtc.split('T')[0]}
        </span>
      )
    },
    {
      id: 'freight',
      header: 'Flete Bruto',
      align: 'right',
      accessor: (p) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${p.totalFreightRevenue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      )
    },
    {
      id: 'fee',
      header: 'Comisión',
      align: 'right',
      accessor: (p) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">
          ${p.managementFeeAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} ({p.managementFeePercentage}%)
        </span>
      )
    },
    {
      id: 'deductions',
      header: 'Deducciones',
      align: 'right',
      accessor: (p) => {
        const totalDeds = p.fuelDeductionsAmount + p.tollDeductionsAmount + p.maintenanceDeductionsAmount + p.otherExpensesAmount;
        return (
          <span className="text-xs text-[var(--vtx-semanticCritText)] font-medium">
            -${totalDeds.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
        );
      }
    },
    {
      id: 'net',
      header: 'Neto a Pagar',
      align: 'right',
      accessor: (p) => (
        <span className="font-bold text-[var(--vtx-accentPrimary)]">
          ${p.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      )
    },
    {
      id: 'status',
      header: 'Estado',
      align: 'center',
      accessor: (p) => (
        <VortexStatusBadge status={p.settlementStatus} />
      )
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      accessor: (p) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onViewDetail(p)}
          >
            Ver Detalle
          </VortexButton>
          {!p.isAuthorized && p.settlementStatus !== 'RECHAZADA' && (
            <VortexButton
              variant="success"
              size="xs"
              onClick={() => onAuthorize(p.id)}
              title="Autorizar Liquidación"
            >
              Autorizar
            </VortexButton>
          )}
          {p.isAuthorized && p.settlementStatus !== 'DISPERSADA' && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => onOpenDeauthorize(p)}
              title="Desautorizar para Corrección"
            >
              Desautorizar
            </VortexButton>
          )}
        </div>
      )
    }
  ], [partnerSettlements, selectedSettlementIds, onViewDetail, onAuthorize, onOpenDeauthorize]);
};

export const useAllyColumns = () => {
  return useMemo<VortexDataTableColumn<AllyCarrierSettlementDto>[]>(() => [
    {
      id: 'folio',
      header: 'Folio / Transportista Aliado',
      accessor: (a) => (
        <div>
          <VortexCopyChip value={a.folio} label={a.folio} />
          <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{a.carrierName} ({a.carrierRfc})</p>
        </div>
      )
    },
    {
      id: 'trips',
      header: 'Viajes',
      align: 'center',
      accessor: (a) => <span className="font-medium text-[var(--vtx-textPrimary)]">{a.totalTripsCompleted}</span>
    },
    {
      id: 'freight',
      header: 'Flete Pactado',
      align: 'right',
      accessor: (a) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${a.totalAgreedFreight.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      )
    },
    {
      id: 'retention',
      header: 'Retención SAT 4%',
      align: 'right',
      accessor: (a) => (
        <span className="text-xs text-[var(--vtx-semanticCritText)] font-medium">
          -${a.retentionTaxAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      )
    },
    {
      id: 'advances',
      header: 'Anticipos / Maniobras',
      align: 'right',
      accessor: (a) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">
          -${(a.advanceDeductionsAmount + a.maneuverExpensesAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      )
    },
    {
      id: 'net',
      header: 'Neto a Dispersar',
      align: 'right',
      accessor: (a) => (
        <span className="font-bold text-[var(--vtx-accentPrimary)]">
          ${a.netDisbursementAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      )
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      accessor: (a) => <VortexStatusBadge status={a.settlementStatus} />
    }
  ], []);
};
