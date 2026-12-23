import {
  TrailerBrakeOrderDto,
  AirBrakeInspectionDto,
  SuspensionCalibrationDto,
} from '../../types/modular-engine';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import { CheckCircle2, AlertTriangle } from 'lucide-react';

export function getOrderColumns(handleCompleteOrder: (id: number) => void) {
  return [
    {
      header: 'Folio',
      key: 'folio',
      render: (order: TrailerBrakeOrderDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{order.folio}</span>
      ),
    },
    {
      header: 'Remolque',
      key: 'trailerNumber',
      render: (order: TrailerBrakeOrderDto) => (
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">{order.trailerNumber}</span>
      ),
    },
    {
      header: 'Tipo / Subtipo',
      key: 'trailerType',
      render: (order: TrailerBrakeOrderDto) => (
        <span>
          {order.trailerType} <span className="text-xs text-[var(--vtx-textSecondary)]">({order.subtype})</span>
        </span>
      ),
    },
    {
      header: 'Mantenimiento',
      key: 'maintenanceType',
      render: (order: TrailerBrakeOrderDto) => (
        <span className="px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] text-[var(--vtx-textPrimary)]">
          {order.maintenanceType}
        </span>
      ),
    },
    {
      header: 'Taller / Mecánico',
      key: 'workshopName',
      render: (order: TrailerBrakeOrderDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{order.workshopName}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">{order.mechanicName || 'No asignado'}</div>
        </div>
      ),
    },
    {
      header: 'Fecha Prog.',
      key: 'scheduledDate',
      render: (order: TrailerBrakeOrderDto) => (
        <span>{order.scheduledDate ? new Date(order.scheduledDate).toLocaleDateString() : '-'}</span>
      ),
    },
    {
      header: 'Costo MXN',
      key: 'totalCost',
      render: (order: TrailerBrakeOrderDto) => (
        <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
          ${order.totalCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      key: 'status',
      render: (order: TrailerBrakeOrderDto) => (
        <VortexStatusBadge status={order.status} labelOverride={order.status} />
      ),
    },
    {
      header: 'Acciones',
      key: 'id',
      render: (order: TrailerBrakeOrderDto) => (
        <div className="text-right">
          {order.status !== 'COMPLETADA' && (
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => handleCompleteOrder(order.id)}
            >
              Liquidado / Cerrar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getInspectionColumns() {
  return [
    {
      header: 'Folio Insp.',
      key: 'folio',
      render: (item: AirBrakeInspectionDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{item.folio}</span>
      ),
    },
    {
      header: 'Remolque',
      key: 'trailerNumber',
      render: (item: AirBrakeInspectionDto) => (
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">{item.trailerNumber}</span>
      ),
    },
    {
      header: 'Cámara de Freno',
      key: 'brakeChamberType',
    },
    {
      header: 'Carrera Eje 1/2',
      key: 'strokeMeasurementMmAxle1',
      render: (item: AirBrakeInspectionDto) => (
        <span className="font-mono">
          {item.strokeMeasurementMmAxle1} mm / {item.strokeMeasurementMmAxle2} mm
        </span>
      ),
    },
    {
      header: 'Balata Eje 1/2',
      key: 'liningThicknessMmAxle1',
      render: (item: AirBrakeInspectionDto) => (
        <span className="font-mono">
          {item.liningThicknessMmAxle1} mm / {item.liningThicknessMmAxle2} mm
        </span>
      ),
    },
    {
      header: 'Fuga Circuito',
      key: 'airPressureLeakPsiPerMin',
      render: (item: AirBrakeInspectionDto) => (
        <span className={`font-mono font-medium ${item.airPressureLeakPsiPerMin > 3.0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
          {item.airPressureLeakPsiPerMin} psi/min
        </span>
      ),
    },
    {
      header: 'Físico-Mecánica',
      key: 'nom068Compliant',
      render: (item: AirBrakeInspectionDto) =>
        item.nom068Compliant ? (
          <span className="text-[var(--vtx-semanticOkText)] font-semibold flex items-center gap-1">
            <CheckCircle2 className="w-3.5 h-3.5" /> Cumple
          </span>
        ) : (
          <span className="text-[var(--vtx-semanticCritText)] font-semibold flex items-center gap-1">
            <AlertTriangle className="w-3.5 h-3.5" /> Falla
          </span>
        ),
    },
    {
      header: 'Veredicto',
      key: 'verdict',
      render: (item: AirBrakeInspectionDto) => (
        <VortexStatusBadge status={item.verdict} labelOverride={item.verdict} />
      ),
    },
    {
      header: 'Inspector',
      key: 'inspectorName',
    },
  ];
}

export function getSuspensionColumns() {
  return [
    {
      header: 'Folio Calib.',
      key: 'folio',
      render: (item: SuspensionCalibrationDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{item.folio}</span>
      ),
    },
    {
      header: 'Remolque',
      key: 'trailerNumber',
      render: (item: SuspensionCalibrationDto) => (
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">{item.trailerNumber}</span>
      ),
    },
    {
      header: 'Tipo Suspensión',
      key: 'suspensionType',
    },
    {
      header: 'Altura Objetivo',
      key: 'rideHeightTargetMm',
      render: (item: SuspensionCalibrationDto) => (
        <span className="font-mono">{item.rideHeightTargetMm} mm</span>
      ),
    },
    {
      header: 'Altura Real',
      key: 'rideHeightActualMm',
      render: (item: SuspensionCalibrationDto) => (
        <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{item.rideHeightActualMm} mm</span>
      ),
    },
    {
      header: 'Bolsa de Aire',
      key: 'airBagCondition',
      render: (item: SuspensionCalibrationDto) => (
        <span className="px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] text-[var(--vtx-textPrimary)]">
          {item.airBagCondition}
        </span>
      ),
    },
    {
      header: 'Amortiguador',
      key: 'shockAbsorberStatus',
    },
    {
      header: 'Estatus',
      key: 'status',
      render: (item: SuspensionCalibrationDto) => (
        <VortexStatusBadge status={item.status} labelOverride={item.status} />
      ),
    },
    {
      header: 'Técnico',
      key: 'calibratedBy',
    },
  ];
}
