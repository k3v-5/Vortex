import { Check } from 'lucide-react';
import { VortexDataTableColumn } from '../../components/vortex';
import {
  YardTireInspectionResponseDto,
  YardTireRotationResponseDto,
} from '../../types/modular-engine';

export function getInspectionsColumns(): VortexDataTableColumn<YardTireInspectionResponseDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Inspección',
      render: (insp) => <span className="font-mono font-semibold">{insp.inspectionFolio}</span>,
    },
    {
      id: 'tireUnit',
      header: 'Llanta / Unidad',
      render: (insp) => (
        <div>
          <span className="font-semibold text-[var(--vtx-semanticWarnText)]">{insp.tireCode}</span>
          <span className="text-xs opacity-75 block">{insp.unitEconomicNumber}</span>
        </div>
      ),
    },
    {
      id: 'position',
      header: 'Posición',
      render: (insp) => <span>{insp.positionCode} ({insp.axleType})</span>,
    },
    {
      id: 'outer',
      header: 'Hombro Ext',
      align: 'center',
      render: (insp) => <span>{insp.outerShoulderDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'center',
      header: 'Centro',
      align: 'center',
      render: (insp) => <span>{insp.centerTreadDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'inner',
      header: 'Hombro Int',
      align: 'center',
      render: (insp) => <span>{insp.innerShoulderDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'average',
      header: 'Promedio',
      align: 'center',
      render: (insp) => <span className="font-bold">{insp.averageTreadDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'pressure',
      header: 'Presión TPMS',
      align: 'center',
      render: (insp) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{insp.tpmsMeasuredPressurePsi} PSI ({insp.temperatureCelsius}°C)</span>,
    },
    {
      id: 'lamp',
      header: 'Semáforo',
      align: 'center',
      render: (insp) => (
        <span className={`px-2.5 py-1 rounded-full text-xs font-bold ${
          insp.wearStatusLamp === 'VERDE' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' :
          insp.wearStatusLamp === 'AMARILLO_ALERTA' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' :
          'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
        }`}>
          {insp.wearStatusLamp}
        </span>
      ),
    },
    {
      id: 'wear',
      header: 'Desgaste Irregular',
      render: (insp) => <span className="text-xs">{insp.irregularWearType}</span>,
    },
    {
      id: 'tech',
      header: 'Inspector',
      render: (insp) => <span className="text-xs opacity-75">{insp.inspectorTechnicianName}</span>,
    },
  ];
}

export function getRotationsColumns(): VortexDataTableColumn<YardTireRotationResponseDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Rotación',
      render: (rot) => <span className="font-mono font-semibold">{rot.rotationFolio}</span>,
    },
    {
      id: 'unit',
      header: 'Unidad',
      render: (rot) => <span className="font-bold">{rot.unitEconomicNumber}</span>,
    },
    {
      id: 'date',
      header: 'Fecha',
      render: (rot) => <span className="text-xs">{new Date(rot.rotationDateUtc).toLocaleDateString()}</span>,
    },
    {
      id: 'pattern',
      header: 'Patrón Rotación',
      render: (rot) => <span>{rot.rotationPattern}</span>,
    },
    {
      id: 'odometer',
      header: 'Odómetro',
      align: 'right',
      render: (rot) => <span>{rot.odometerKm.toLocaleString()} km</span>,
    },
    {
      id: 'balancing',
      header: 'Balanceo',
      align: 'center',
      render: (rot) => rot.wheelBalancingCompleted ? (
        <span className="text-[var(--vtx-semanticOkText)] flex items-center justify-center gap-1 text-xs">
          <Check className="w-4 h-4" /> Sí
        </span>
      ) : (
        <span className="text-xs opacity-50">No</span>
      ),
    },
    {
      id: 'torque',
      header: 'Torque Aplicado',
      align: 'right',
      render: (rot) => <span className="font-bold text-[var(--vtx-semanticOkText)]">{rot.appliedTorqueFootPounds} lb-ft</span>,
    },
    {
      id: 'tiresRotated',
      header: 'Llantas Rotadas',
      align: 'center',
      render: (rot) => <span className="font-semibold">{rot.totalTiresRotated}</span>,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (rot) => (
        <span className="px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          {rot.status}
        </span>
      ),
    },
    {
      id: 'tech',
      header: 'Técnico',
      render: (rot) => <span className="text-xs opacity-75">{rot.rotationTechnicianName}</span>,
    },
  ];
}

export function getPendingColumns(): VortexDataTableColumn<YardTireInspectionResponseDto>[] {
  return [
    {
      id: 'tireCode',
      header: 'Código Llanta',
      render: (p) => <span className="font-bold">{p.tireCode}</span>,
    },
    {
      id: 'unit',
      header: 'Unidad Económico',
      render: (p) => <span className="font-bold text-[var(--vtx-semanticWarnText)]">{p.unitEconomicNumber}</span>,
    },
    {
      id: 'position',
      header: 'Posición',
      render: (p) => <span>{p.positionCode}</span>,
    },
    {
      id: 'axleType',
      header: 'Tipo Eje',
      render: (p) => <span>{p.axleType}</span>,
    },
    {
      id: 'depth',
      header: 'Milimetraje Restante',
      align: 'center',
      render: (p) => <span className="font-bold text-[var(--vtx-semanticCritText)]">{p.averageTreadDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'lamp',
      header: 'Semáforo',
      align: 'center',
      render: (p) => (
        <span className={`px-2 py-0.5 rounded-full text-xs font-bold ${
          p.wearStatusLamp === 'ROJO_DESMONTAJE' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
        }`}>
          {p.wearStatusLamp}
        </span>
      ),
    },
    {
      id: 'wear',
      header: 'Diagnóstico Desgaste',
      render: (p) => <span className="text-xs">{p.irregularWearType}</span>,
    },
    {
      id: 'action',
      header: 'Acción Inmediata Requerida',
      render: (p) => <span className="text-xs font-semibold text-[var(--vtx-semanticCritText)]">{p.actionTaken || 'PROGRAMAR_DESMONTE'}</span>,
    },
    {
      id: 'urgent',
      header: 'Desmonte Urgente',
      align: 'center',
      render: (p) => p.requiresImmediateDismount ? (
        <span className="px-2 py-0.5 rounded text-xs font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
          ¡SÍ!
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-semanticWarnText)]">Preventivo</span>
      ),
    },
  ];
}
