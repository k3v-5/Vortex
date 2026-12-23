import { CheckCircle } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  TollCrossRecordDto,
  TollDisputeClaimDto,
  HighwayTollBoothDto,
  ReconcileTollCrossDto,
  AssociateSatInvoiceUuidDto,
  CreateTollDisputeClaimDto,
  ResolveTollDisputeClaimDto
} from '../../types/modular-engine';

export interface CrossColumnsCallbacks {
  setSelectedCross: (c: TollCrossRecordDto) => void;
  setReconcileDto: (dto: ReconcileTollCrossDto) => void;
  setShowReconcileCrossModal: (val: boolean) => void;
  setAssociateUuidDto: (dto: AssociateSatInvoiceUuidDto) => void;
  setShowAssociateUuidModal: (val: boolean) => void;
  handleApproveCross: (c: TollCrossRecordDto) => void;
  setCreateDisputeDto: (dto: CreateTollDisputeClaimDto) => void;
  setShowCreateDisputeModal: (val: boolean) => void;
}

export const getCrossColumns = (callbacks: CrossColumnsCallbacks): VortexDataTableColumn<TollCrossRecordDto>[] => [
  {
    header: 'Folio Cruce',
    id: 'folio',
    render: (c) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{c.crossFolio}</span>,
  },
  {
    header: 'Fecha / Hora',
    id: 'date',
    render: (c) => (
      <span className="text-[var(--vtx-textSecondary)] whitespace-nowrap">
        {new Date(c.crossDateUtc).toLocaleString('es-MX', { dateStyle: 'short', timeStyle: 'short' })}
      </span>
    ),
  },
  {
    header: 'Tag RFID',
    id: 'tag',
    render: (c) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{c.tagNumber}</span>,
  },
  {
    header: 'Plaza / Autopista',
    id: 'booth',
    render: (c) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.tollBoothName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{c.highwayName}</div>
      </div>
    ),
  },
  {
    header: 'Unidad / Chofer',
    id: 'unit',
    render: (c) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.vehicleEconomicNumber}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{c.driverFullName || 'Sin conductor'}</div>
      </div>
    ),
  },
  {
    header: 'Eje / Importe',
    id: 'amount',
    render: (c) => (
      <div>
        <span className="inline-block bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] font-mono text-xs px-2 py-0.5 rounded mr-2">
          {c.axleConfigurationKey}
        </span>
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${c.debitedAmount.toFixed(2)}
        </span>
      </div>
    ),
  },
  {
    header: 'Conciliación',
    id: 'reconciliation',
    render: (c) => (
      <div>
        <VortexStatusBadge status={c.matchedStatus} />
        {c.tripAssignmentFolio && (
          <div className="text-xs font-mono text-[var(--vtx-semanticCryoText)] mt-0.5">{c.tripAssignmentFolio}</div>
        )}
      </div>
    ),
  },
  {
    header: 'CFDI SAT',
    id: 'cfdi',
    render: (c) => (
      c.satInvoiceUuid ? (
        <span className="inline-flex items-center gap-1 text-xs text-[var(--vtx-semanticOkText)] font-mono bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticOkBorder)]" title={c.satInvoiceUuid}>
          <CheckCircle className="w-3.5 h-3.5" />
          UUID OK
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Sin CFDI</span>
      )
    ),
  },
  {
    header: 'Acciones',
    id: 'actions',
    align: 'right',
    render: (c) => (
      <div className="space-x-2 whitespace-nowrap">
        {c.matchedStatus === 'PENDIENTE_CONCILIAR' && (
          <VortexButton
            size="sm"
            variant="secondary"
            onClick={() => {
              callbacks.setSelectedCross(c);
              callbacks.setReconcileDto({
                tripAssignmentFolio: '',
                driverFullName: c.driverFullName || '',
                vehicleEconomicNumber: c.vehicleEconomicNumber,
                notes: ''
              });
              callbacks.setShowReconcileCrossModal(true);
            }}
          >
            Conciliar
          </VortexButton>
        )}

        {!c.satInvoiceUuid && (
          <VortexButton
            size="sm"
            variant="success"
            onClick={() => {
              callbacks.setSelectedCross(c);
              callbacks.setAssociateUuidDto({ satInvoiceUuid: '', notes: '' });
              callbacks.setShowAssociateUuidModal(true);
            }}
          >
            Asociar CFDI
          </VortexButton>
        )}

        {!c.isApprovedForSettlement && c.matchedStatus === 'CONCILIADO_VIAJE' && (
          <VortexButton
            size="sm"
            variant="primary"
            onClick={() => callbacks.handleApproveCross(c)}
          >
            Aprobar Liq.
          </VortexButton>
        )}

        {c.matchedStatus !== 'EN_DISPUTA' && (
          <VortexButton
            size="sm"
            variant="danger"
            onClick={() => {
              callbacks.setSelectedCross(c);
              callbacks.setCreateDisputeDto({
                crossRecordId: c.id,
                disputeReason: 'DOBLE_CARGO',
                claimAmount: c.debitedAmount,
                concessionaireTicketNumber: '',
                resolutionNotes: ''
              });
              callbacks.setShowCreateDisputeModal(true);
            }}
          >
            Disputar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export interface DisputeColumnsCallbacks {
  setSelectedDispute: (d: TollDisputeClaimDto) => void;
  setResolveDisputeDto: (dto: ResolveTollDisputeClaimDto) => void;
  setShowResolveDisputeModal: (val: boolean) => void;
}

export const getDisputeColumns = (callbacks: DisputeColumnsCallbacks): VortexDataTableColumn<TollDisputeClaimDto>[] => [
  {
    header: 'Folio Reclamo',
    id: 'folio',
    render: (d) => <span className="font-semibold text-[var(--vtx-semanticCritText)]">{d.claimFolio}</span>,
  },
  {
    header: 'Fecha Reporte',
    id: 'date',
    render: (d) => <span className="text-[var(--vtx-textSecondary)]">{new Date(d.createdAtUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Tag',
    id: 'tag',
    render: (d) => <span className="font-mono text-xs">{d.tagNumber}</span>,
  },
  {
    header: 'Motivo de Disputa',
    id: 'reason',
    render: (d) => <span className="font-medium text-[var(--vtx-textPrimary)]">{d.disputeReason}</span>,
  },
  {
    header: 'Monto Reclamado',
    id: 'amount',
    render: (d) => <span className="font-bold text-[var(--vtx-textPrimary)]">${d.claimAmount.toFixed(2)}</span>,
  },
  {
    header: 'Ticket Concesionaria',
    id: 'ticket',
    render: (d) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{d.concessionaireTicketNumber || 'Sin folio'}</span>,
  },
  {
    header: 'Estatus',
    id: 'status',
    render: (d) => <VortexStatusBadge status={d.claimStatus} />,
  },
  {
    header: 'Acciones',
    id: 'actions',
    align: 'right',
    render: (d) => (
      d.claimStatus !== 'BONIFICADO_FAVOR' && d.claimStatus !== 'RECHAZADO' ? (
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={() => {
            callbacks.setSelectedDispute(d);
            callbacks.setResolveDisputeDto({
              claimStatus: 'BONIFICADO_FAVOR',
              refundAmount: d.claimAmount,
              concessionaireTicketNumber: d.concessionaireTicketNumber || '',
              resolutionNotes: ''
            });
            callbacks.setShowResolveDisputeModal(true);
          }}
        >
          Resolver
        </VortexButton>
      ) : null
    ),
  },
];

export const getBoothColumns = (): VortexDataTableColumn<HighwayTollBoothDto>[] => [
  {
    header: 'Código',
    id: 'code',
    render: (b) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{b.boothCode}</span>,
  },
  {
    header: 'Nombre de Plaza',
    id: 'name',
    render: (b) => <span className="font-medium text-[var(--vtx-textPrimary)]">{b.boothName}</span>,
  },
  {
    header: 'Tramo Carretero',
    id: 'section',
    render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.highwaySection}</span>,
  },
  {
    header: 'Concesionaria',
    id: 'concessionaire',
    render: (b) => <span className="text-[var(--vtx-textSecondary)] font-medium">{b.concessionaireName}</span>,
  },
  {
    header: 'C2 (Auto)',
    id: 'c2',
    align: 'right',
    render: (b) => <span className="text-[var(--vtx-textSecondary)]">${b.rateC2.toFixed(2)}</span>,
  },
  {
    header: 'C5 (Sencillo)',
    id: 'c5',
    align: 'right',
    render: (b) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">${b.rateC5.toFixed(2)}</span>,
  },
  {
    header: 'C9 (Full)',
    id: 'c9',
    align: 'right',
    render: (b) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">${b.rateC9.toFixed(2)}</span>,
  },
  {
    header: 'Estatus',
    id: 'status',
    align: 'center',
    render: (b) => <VortexStatusBadge status={b.status} />,
  },
];
