import {
  ForeignTrailerYardMovementDto,
  InterchangeAuthorizedTractorDto
} from '../../types/modular-engine';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';

export function getYardMovementColumns(
  onCalculateDemurrage: (mov: ForeignTrailerYardMovementDto) => void,
  formatCurrency: (amount: number) => string
) {
  return [
    {
      header: 'Folio Movimiento',
      render: (mov: ForeignTrailerYardMovementDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{mov.movementFolio}</span>
      ),
    },
    {
      header: 'No. Remolque',
      render: (mov: ForeignTrailerYardMovementDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{mov.trailerNumber}</span>
      ),
    },
    {
      header: 'Línea Propietaria',
      render: (mov: ForeignTrailerYardMovementDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{mov.lineName}</span>
      ),
    },
    {
      header: 'Tipo Movimiento',
      render: (mov: ForeignTrailerYardMovementDto) => (
        <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
          {mov.movementType.replace('_', ' ')}
        </span>
      ),
    },
    {
      header: 'Origen / Bahía',
      render: (mov: ForeignTrailerYardMovementDto) => (
        <span>{mov.sourceYardLocation} ({mov.sourceBayNumber || '-'})</span>
      ),
    },
    {
      header: 'Destino / Bahía',
      render: (mov: ForeignTrailerYardMovementDto) => (
        <span>{mov.destinationYardLocation} ({mov.destinationBayNumber || '-'})</span>
      ),
    },
    {
      header: 'Días en Patio',
      align: 'center' as const,
      render: (mov: ForeignTrailerYardMovementDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{mov.daysInYard} d</span>
      ),
    },
    {
      header: 'Estatus Estadía',
      align: 'center' as const,
      render: (mov: ForeignTrailerYardMovementDto) => (
        <VortexStatusBadge status={mov.demurrageStatus === 'EN_DEMORAS' ? 'crit' : 'success'}>
          {mov.demurrageStatus.replace('_', ' ')}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'Demoras ($ USD)',
      align: 'right' as const,
      render: (mov: ForeignTrailerYardMovementDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          {formatCurrency(mov.totalDemurrageAmountUsd)}
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center' as const,
      render: (mov: ForeignTrailerYardMovementDto) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => onCalculateDemurrage(mov)}
        >
          Calcular Per Diem
        </VortexButton>
      ),
    },
  ];
}

export function getTractorColumns() {
  return [
    {
      header: 'No. Económico',
      render: (t: InterchangeAuthorizedTractorDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{t.unitEconomicNumber}</span>
      ),
    },
    {
      header: 'Placas',
      render: (t: InterchangeAuthorizedTractorDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{t.plateNumber}</span>
      ),
    },
    {
      header: 'Número de Serie (VIN)',
      render: (t: InterchangeAuthorizedTractorDto) => (
        <span className="font-mono text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] text-[11px]">{t.vinNumber}</span>
      ),
    },
    {
      header: 'DOT / MC Number',
      render: (t: InterchangeAuthorizedTractorDto) => (
        <span className="font-mono text-[11px] text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{t.dotNumber || 'N/A'}</span>
      ),
    },
    {
      header: 'Seguridad',
      align: 'center' as const,
      render: (t: InterchangeAuthorizedTractorDto) => (
        t.hasCtpatCertification ? (
          <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">Seguridad</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-[11px] italic">No</span>
        )
      ),
    },
    {
      header: 'FAST Card',
      align: 'center' as const,
      render: (t: InterchangeAuthorizedTractorDto) => (
        t.hasFastApprovedPermit ? (
          <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">FAST</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-[11px] italic">No</span>
        )
      ),
    },
    {
      header: 'Ejes',
      align: 'center' as const,
      render: (t: InterchangeAuthorizedTractorDto) => <span className="font-bold">{t.axleCount}</span>,
    },
    {
      header: 'Estatus',
      align: 'center' as const,
      render: (t: InterchangeAuthorizedTractorDto) => (
        <VortexStatusBadge status={t.isActive ? 'success' : 'neutral'}>
          {t.isActive ? 'ACTIVO' : 'INACTIVO'}
        </VortexStatusBadge>
      ),
    },
  ];
}
