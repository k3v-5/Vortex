import { Truck, Check, X } from 'lucide-react';
import {
  VortexDataTableColumn,
  VortexButton,
} from '../../components/vortex';
import {
  PreTripVehicleInspectionResponseDto,
  Security17PointInspectionResponseDto,
} from '../../types/modular-engine';

export const renderStatusLamp = (lamp: string) => {
  switch (lamp) {
    case 'VERDE_LIBERADO':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">Verde - Despacho Liberado</span>;
    case 'AMARILLO_OBSERVACIONES':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">Amarillo - Con Observaciones</span>;
    case 'ROJO_DESPACHO_BLOQUEADO':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">Rojo - Despacho Bloqueado</span>;
    default:
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">{lamp}</span>;
  }
};

export const renderVerdictBadge = (verdict: string) => {
  switch (verdict) {
    case 'LIBERADA_EXPORTACION':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">Liberada para Exportación</span>;
    case 'RETENIDA_REVISION_ADUANAL':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">Retenida Revisión Aduanal</span>;
    case 'RECHAZADA_RIESGO_SEGURIDAD':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">Riesgo de Seguridad - Bloqueada</span>;
    default:
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">{verdict}</span>;
  }
};

interface CreateInspectionColumnsParams {
  setSelectedInspectionDetail: (insp: PreTripVehicleInspectionResponseDto | null) => void;
}

export function createInspectionColumns({
  setSelectedInspectionDetail,
}: CreateInspectionColumnsParams): VortexDataTableColumn<PreTripVehicleInspectionResponseDto>[] {
  return [
    {
      header: 'Folio',
      accessor: 'inspectionFolio',
      render: (insp) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{insp.inspectionFolio}</span>,
    },
    {
      header: 'Unidad / Remolque',
      render: (insp) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{insp.unitEconomicNumber}</div>
          {insp.trailer1EconomicNumber && (
            <div className="text-xs text-[var(--vtx-textMuted)] flex items-center gap-1">
              <Truck className="w-3 h-3" /> {insp.trailer1EconomicNumber}
            </div>
          )}
        </div>
      ),
    },
    {
      header: 'Operador',
      accessor: 'driverFullName',
    },
    {
      header: 'Inspector de Patio',
      accessor: 'inspectorFullName',
    },
    {
      header: 'Odómetro',
      accessor: (insp) => `${insp.odometerKm.toLocaleString()} km`,
    },
    {
      header: 'Semáforo',
      render: (insp) => renderStatusLamp(insp.overallStatusLamp),
    },
    {
      header: 'Despacho',
      render: (insp) =>
        insp.dispatchReleaseApproved ? (
          <span className="inline-flex items-center text-xs font-semibold text-[var(--vtx-semanticOkText)] gap-1">
            <Check className="w-3.5 h-3.5" /> Autorizado
          </span>
        ) : (
          <span className="inline-flex items-center text-xs font-semibold text-[var(--vtx-semanticCritText)] gap-1">
            <X className="w-3.5 h-3.5" /> Bloqueado
          </span>
        ),
    },
    {
      header: 'Vigencia Hasta',
      accessor: (insp) => new Date(insp.expirationDateUtc).toLocaleString(),
    },
    {
      header: 'Acciones',
      render: (insp) => (
        <VortexButton
          size="xs"
          variant="ghost"
          onClick={() => setSelectedInspectionDetail(insp)}
        >
          Ver Puntos ({insp.items.length})
        </VortexButton>
      ),
    },
  ];
}

export const securityInspectionColumns: VortexDataTableColumn<Security17PointInspectionResponseDto>[] = [
  {
    header: 'Folio Seguridad',
    accessor: 'securityInspectionFolio',
    render: (sec) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{sec.securityInspectionFolio}</span>,
  },
  {
    header: 'Remolque / Caja',
    accessor: 'trailerEconomicNumber',
    render: (sec) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{sec.trailerEconomicNumber}</span>,
  },
  {
    header: 'Inspector Certificado',
    accessor: 'inspectorName',
  },
  {
    header: 'No. Sello ISO 17712',
    accessor: 'securitySealNumber',
    render: (sec) => <span className="font-mono text-xs">{sec.securitySealNumber}</span>,
  },
  {
    header: 'Sello Intacto',
    render: (sec) =>
      sec.securitySealIntact ? (
        <span className="text-[var(--vtx-semanticOkText)] font-semibold text-xs flex items-center gap-1">
          <Check className="w-3.5 h-3.5" /> Intacto
        </span>
      ) : (
        <span className="text-[var(--vtx-semanticCritText)] font-semibold text-xs flex items-center gap-1">
          <X className="w-3.5 h-3.5" /> Violado / Dañado
        </span>
      ),
  },
  {
    header: '17 Puntos',
    render: (sec) =>
      sec.all17PointsPassed ? (
        <span className="text-[var(--vtx-semanticOkText)] font-semibold text-xs">17/17 OK</span>
      ) : (
        <span className="text-[var(--vtx-semanticWarnText)] font-semibold text-xs">Con Fallas</span>
      ),
  },
  {
    header: 'Veredicto Aduanal',
    render: (sec) => renderVerdictBadge(sec.inspectionVerdict),
  },
  {
    header: 'Fecha',
    accessor: (sec) => new Date(sec.inspectionDateUtc).toLocaleDateString(),
  },
];
