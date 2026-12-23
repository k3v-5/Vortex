import { VortexDataTableColumn } from '../../components/vortex';
import type {
  TireAxleWearAnalysisDto,
  TireCasingRetreadEvaluationDto,
} from '../../types/modular-engine';

export const axleWearColumns: VortexDataTableColumn<TireAxleWearAnalysisDto>[] = [
  {
    id: 'folio',
    header: 'Folio / Fecha',
    render: (a) => (
      <div>
        <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{a.analysisFolio}</span>
        <div className="text-xs text-[color:var(--vtx-textMuted)]">{new Date(a.analysisDateUtc).toLocaleDateString()}</div>
      </div>
    ),
  },
  {
    id: 'unit',
    header: 'Unidad / Eje',
    render: (a) => (
      <div>
        <span className="font-bold text-[color:var(--vtx-textPrimary)]">{a.unitEconomicNumber}</span>
        <div className="text-xs text-[color:var(--vtx-textMuted)]">
          Eje {a.axleNumber} ({a.axleType}) • {a.unitOdometerKm.toLocaleString()} km
        </div>
      </div>
    ),
  },
  {
    id: 'leftTire',
    header: 'Llanta Izquierda (Ext-Cen-Int)',
    render: (a) => (
      <div className="font-mono text-xs">
        <div className="font-semibold text-[color:var(--vtx-textSecondary)]">{a.leftTireCode}</div>
        <div className="text-[color:var(--vtx-textMuted)]">
          {a.leftOuterMm} / {a.leftCenterMm} / {a.leftInnerMm} mm
        </div>
        <div className="text-[color:var(--vtx-semanticWarnText)] font-semibold">Δ {a.leftWearDeltaMm} mm</div>
      </div>
    ),
  },
  {
    id: 'rightTire',
    header: 'Llanta Derecha (Ext-Cen-Int)',
    render: (a) => (
      <div className="font-mono text-xs">
        <div className="font-semibold text-[color:var(--vtx-textSecondary)]">{a.rightTireCode}</div>
        <div className="text-[color:var(--vtx-textMuted)]">
          {a.rightOuterMm} / {a.rightCenterMm} / {a.rightInnerMm} mm
        </div>
        <div className="text-[color:var(--vtx-semanticWarnText)] font-semibold">Δ {a.rightWearDeltaMm} mm</div>
      </div>
    ),
  },
  {
    id: 'crossDelta',
    header: 'Deltas Transversales',
    render: (a) => (
      <div>
        <div className="text-xs font-bold text-[color:var(--vtx-textPrimary)]">Cruce: {a.crossAxleDeltaMm} mm</div>
        <div
          className={`text-xs px-2 py-0.5 rounded-full inline-block mt-1 ${
            a.leftWearDeltaMm > 1.5 || a.rightWearDeltaMm > 1.5
              ? 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] font-bold'
              : 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] font-medium'
          }`}
        >
          {a.leftWearDeltaMm > 1.5 || a.rightWearDeltaMm > 1.5 ? 'Fuera de Tolerancia' : 'En Tolerancia'}
        </div>
      </div>
    ),
  },
  {
    id: 'diagnostic',
    header: 'Diagnóstico TMC RP 216',
    render: (a) => (
      <span
        className={`px-2 py-0.5 text-xs font-bold rounded-full ${
          a.mechanicalDiagnostic.includes('DESALINEACION')
            ? 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]'
            : a.mechanicalDiagnostic.includes('SOBREINFLADO') || a.mechanicalDiagnostic.includes('SUBINFLADO')
            ? 'bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]'
            : 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]'
        }`}
      >
        {a.mechanicalDiagnostic}
      </span>
    ),
  },
  {
    id: 'action',
    header: 'Acción Recomendada',
    render: (a) => (
      <div className="text-xs">
        <div className="font-medium text-[color:var(--vtx-textPrimary)]">{a.recommendedAction}</div>
        {a.correctiveWorkOrderId && (
          <div className="text-[color:var(--vtx-semanticCryoText)] font-bold mt-0.5">OT Taller #{a.correctiveWorkOrderId}</div>
        )}
      </div>
    ),
  },
];

export const casingEvalColumns: VortexDataTableColumn<TireCasingRetreadEvaluationDto>[] = [
  {
    id: 'folio',
    header: 'Folio / Fecha',
    render: (c) => (
      <div>
        <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{c.evaluationFolio}</span>
        <div className="text-xs text-[color:var(--vtx-textMuted)]">{new Date(c.inspectionDateUtc).toLocaleDateString()}</div>
      </div>
    ),
  },
  {
    id: 'tireCode',
    header: 'Llanta / DOT Serial',
    render: (c) => (
      <div>
        <div className="font-bold text-[color:var(--vtx-semanticCryoText)]">{c.tireCode}</div>
        <div className="text-xs font-mono text-[color:var(--vtx-textMuted)]">{c.dotSerialNumber}</div>
      </div>
    ),
  },
  {
    id: 'cycles',
    header: 'Ciclos Previos',
    render: (c) => (
      <span
        className={`px-2 py-0.5 rounded-full font-bold text-xs ${
          c.accumulatedRetreadCycles === 0
            ? 'bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]'
            : c.accumulatedRetreadCycles === 1
            ? 'bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]'
            : 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]'
        }`}
      >
        {c.accumulatedRetreadCycles === 0
          ? 'Casco Original (0)'
          : `R${c.accumulatedRetreadCycles}`}
      </span>
    ),
  },
  {
    id: 'checklist',
    header: 'Checklist Carcasa',
    render: (c) => (
      <div className="grid grid-cols-2 gap-x-2 gap-y-0.5 text-xs">
        <span className={c.isCrownAreaIntact ? 'text-[color:var(--vtx-semanticOkText)] font-medium' : 'text-[color:var(--vtx-semanticCritText)]'}>
          {c.isCrownAreaIntact ? '✓ Corona' : '✗ Corona'}
        </span>
        <span className={c.isSidewallCleanNoCuts ? 'text-[color:var(--vtx-semanticOkText)] font-medium' : 'text-[color:var(--vtx-semanticCritText)]'}>
          {c.isSidewallCleanNoCuts ? '✓ Flanco' : '✗ Flanco'}
        </span>
        <span className={c.isBeadAreaFreeOfDamage ? 'text-[color:var(--vtx-semanticOkText)] font-medium' : 'text-[color:var(--vtx-semanticCritText)]'}>
          {c.isBeadAreaFreeOfDamage ? '✓ Ceja' : '✗ Ceja'}
        </span>
        <span className={c.isInnerLinerHermetic ? 'text-[color:var(--vtx-semanticOkText)] font-medium' : 'text-[color:var(--vtx-semanticCritText)]'}>
          {c.isInnerLinerHermetic ? '✓ Liner' : '✗ Liner'}
        </span>
      </div>
    ),
  },
  {
    id: 'shearography',
    header: 'Prueba Shearografía',
    render: (c) => (
      <span
        className={`px-2 py-0.5 rounded font-bold text-xs ${
          c.shearographySteelCordApproved
            ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]'
            : 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]'
        }`}
      >
        {c.shearographySteelCordApproved ? 'APROBADA (Sin fisuras)' : 'FALLIDA (Delaminación)'}
      </span>
    ),
  },
  {
    id: 'verdict',
    header: 'Veredicto Planta',
    render: (c) => (
      <div>
        <span
          className={`px-2 py-0.5 text-xs font-bold rounded-full ${
            c.evaluationVerdict === 'APROBADO_PARA_RENOVADO'
              ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]'
              : 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]'
          }`}
        >
          {c.evaluationVerdict}
        </span>
        <div className="text-xs text-[color:var(--vtx-textMuted)] mt-1">{c.retreadPlantName}</div>
      </div>
    ),
  },
  {
    id: 'target',
    header: 'Banda Destino / Rescate',
    render: (c) => (
      <div className="text-xs">
        <div className="font-semibold text-[color:var(--vtx-textPrimary)]">{c.appliedTreadModelTarget || 'N/A'}</div>
        <div className="text-[color:var(--vtx-textMuted)]">Valor rescate: ${c.estimatedCasingSalvageValue.toFixed(2)}</div>
      </div>
    ),
  },
];
