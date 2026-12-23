import { Check, XCircle, QrCode } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import {
  Nom068PhysicalInspectionDto,
  PreTripInspectionRecordDto,
} from '../../types/modular-engine';

interface InspectionColumnsParams {
  tokens: any;
  onSelectDetail: (insp: Nom068PhysicalInspectionDto) => void;
}

export function getInspectionColumns({ tokens, onSelectDetail }: InspectionColumnsParams) {
  return [
    {
      key: 'folio',
      header: 'Folio Inspección',
      className: 'font-mono font-semibold',
      render: (insp: Nom068PhysicalInspectionDto) => (
        <span style={{ color: tokens.accentPrimary }}>{insp.inspectionFolio}</span>
      ),
    },
    {
      key: 'unit',
      header: 'Unidad Económica',
      render: (insp: Nom068PhysicalInspectionDto) => (
        <div>
          <div className="font-semibold" style={{ color: tokens.textPrimary }}>
            {insp.unitEconomicNumber}
          </div>
          <span className="text-xs" style={{ color: tokens.textSecondary }}>
            {insp.licensePlate}
          </span>
        </div>
      ),
    },
    {
      key: 'inspector',
      header: 'Inspector',
      render: (insp: Nom068PhysicalInspectionDto) => (
        <span style={{ color: tokens.textPrimary }}>{insp.inspectorName}</span>
      ),
    },
    {
      key: 'dateOdometer',
      header: 'Fecha / Odómetro',
      render: (insp: Nom068PhysicalInspectionDto) => (
        <div>
          <div style={{ color: tokens.textPrimary }}>
            {new Date(insp.inspectionDateUtc).toLocaleDateString()}
          </div>
          <span className="text-xs font-mono" style={{ color: tokens.textSecondary }}>
            {insp.odometerKm.toLocaleString()} km
          </span>
        </div>
      ),
    },
    {
      key: 'defects',
      header: 'Defectos A / B',
      align: 'center' as const,
      render: (insp: Nom068PhysicalInspectionDto) => (
        <span className="font-mono text-xs">
          <span className={insp.criticalDefectsCount > 0 ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'}>
            A: {insp.criticalDefectsCount}
          </span>
          {' / '}
          <span className={insp.minorDefectsCount > 0 ? 'text-[var(--vtx-semanticWarnText)] font-bold' : 'text-[var(--vtx-textMuted)]'}>
            B: {insp.minorDefectsCount}
          </span>
        </span>
      ),
    },
    {
      key: 'overallResult',
      header: 'Resultado General',
      align: 'center' as const,
      render: (insp: Nom068PhysicalInspectionDto) => (
        <VortexStatusBadge
          status={insp.canCirculate ? 'APROBADO' : 'RECHAZADO'}
          size="sm"
        />
      ),
    },
    {
      key: 'roadworthy',
      header: 'Apta para Circular',
      align: 'center' as const,
      render: (insp: Nom068PhysicalInspectionDto) => (
        <span
          className={`inline-flex items-center gap-1 px-2 py-0.5 rounded text-xs font-semibold ${
            insp.canCirculate
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
          }`}
        >
          {insp.canCirculate ? <Check className="w-3.5 h-3.5" /> : <XCircle className="w-3.5 h-3.5" />}
          {insp.canCirculate ? 'Autorizada' : 'Bloqueada'}
        </span>
      ),
    },
    {
      key: 'sticker',
      header: 'Engomado SCT',
      align: 'center' as const,
      className: 'font-mono text-xs',
      render: (insp: Nom068PhysicalInspectionDto) => (
        <span style={{ color: tokens.textPrimary }}>{insp.sctStickerNumber}</span>
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center' as const,
      render: (insp: Nom068PhysicalInspectionDto) => (
        <VortexButton
          size="xs"
          variant="ghost"
          icon={QrCode}
          onClick={() => onSelectDetail(insp)}
        >
          Acuse de Control
        </VortexButton>
      ),
    },
  ];
}

interface PreTripColumnsParams {
  tokens: any;
}

export function getPreTripColumns({ tokens }: PreTripColumnsParams) {
  return [
    {
      key: 'folio',
      header: 'Folio Pre-Viaje',
      className: 'font-mono font-semibold',
      render: (pt: PreTripInspectionRecordDto) => (
        <span style={{ color: tokens.accentPrimary }}>{pt.preTripFolio}</span>
      ),
    },
    {
      key: 'unit',
      header: 'Tractocamión',
      className: 'font-semibold',
      render: (pt: PreTripInspectionRecordDto) => (
        <span style={{ color: tokens.textPrimary }}>{pt.unitEconomicNumber}</span>
      ),
    },
    {
      key: 'operator',
      header: 'Operador',
      render: (pt: PreTripInspectionRecordDto) => (
        <span style={{ color: tokens.textSecondary }}>{pt.operatorName}</span>
      ),
    },
    {
      key: 'status',
      header: 'Semáforo',
      align: 'center' as const,
      render: (pt: PreTripInspectionRecordDto) => (
        <span
          className={`inline-block px-3 py-1 rounded-full text-xs font-bold ${
            pt.trafficLightStatus === 'VERDE'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : pt.trafficLightStatus === 'AMARILLO'
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
          }`}
        >
          ● {pt.trafficLightStatus}
        </span>
      ),
    },
    {
      key: 'dispatch',
      header: 'Estatus Despacho',
      align: 'center' as const,
      render: (pt: PreTripInspectionRecordDto) => (
        <span
          className={`inline-flex items-center gap-1 font-bold text-xs ${
            pt.isApprovedForDispatch ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'
          }`}
        >
          {pt.isApprovedForDispatch ? <Check className="w-4 h-4" /> : <XCircle className="w-4 h-4" />}
          {pt.isApprovedForDispatch ? 'AUTORIZADO' : 'BLOQUEADO'}
        </span>
      ),
    },
    {
      key: 'shop',
      header: 'Orden de Taller',
      align: 'center' as const,
      render: (pt: PreTripInspectionRecordDto) =>
        pt.requiresImmediateShopWorkOrder ? (
          <span className="text-xs font-bold text-[var(--vtx-semanticCritText)] bg-[var(--vtx-semanticCritBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticCritBorder)]">
            OT REQUERIDA
          </span>
        ) : (
          <span className="text-xs" style={{ color: tokens.textMuted }}>
            Sin OT
          </span>
        ),
    },
    {
      key: 'comments',
      header: 'Comentarios',
      render: (pt: PreTripInspectionRecordDto) => (
        <span style={{ color: tokens.textSecondary }}>{pt.comments}</span>
      ),
    },
  ];
}
