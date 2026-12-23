import {
  TripMasterLogDto,
  TripLogisticsTrackingRecordDto,
  CargoLashingAssignmentDto,
  TripEmptyLegRecordDto,
  TripFuelConciliationRecordDto,
} from '../../types/modular-engine';
import { VortexStatusBadge, VortexDataTableColumn } from '../../components/vortex';
import { ShieldCheck, CheckCircle2, AlertTriangle } from 'lucide-react';

export const getMasterLogsColumns = (): VortexDataTableColumn<TripMasterLogDto>[] => [
  {
    header: 'Folio',
    render: (log) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)] text-xs">{log.series}-{log.folio}</span>,
  },
  {
    header: 'Unidad Tracto',
    render: (log) => (
      <div>
        <span className="font-semibold text-[var(--vtx-semanticCryoText)] text-xs block">{log.unitEconomicNumber}</span>
        {log.trailer1Number && <span className="text-xs text-[var(--vtx-textMuted)] block">Rem: {log.trailer1Number}</span>}
      </div>
    ),
  },
  {
    header: 'Operador(es)',
    render: (log) => (
      <div>
        <div className="text-[var(--vtx-textPrimary)] font-medium text-xs">{log.primaryOperatorName}</div>
        {log.isTeamCrew && (
          <span className="text-xs text-[var(--vtx-semanticWarnText)] flex items-center gap-1">
            <ShieldCheck className="w-3 h-3" /> Team: {log.teamOperatorName || 'En pareja'}
          </span>
        )}
      </div>
    ),
  },
  {
    header: 'Tipo & Corredor',
    render: (log) => (
      <div>
        <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
          {log.tripType}
        </span>
        <span className="text-xs block text-[var(--vtx-textMuted)] mt-1">{log.corridor || 'Ruta estándar'}</span>
      </div>
    ),
  },
  {
    header: 'Origen / Destino',
    render: (log) => (
      <div className="text-xs">
        <span className="text-[var(--vtx-textPrimary)] font-medium">{log.originTerminal}</span>
        <span className="text-[var(--vtx-textMuted)] mx-1">&rarr;</span>
        <span className="text-[var(--vtx-semanticCryoText)]">{log.destinationTerminal}</span>
      </div>
    ),
  },
  {
    header: 'Estimado',
    render: (log) => (
      <div>
        <span className="text-[var(--vtx-textPrimary)] font-medium text-xs">{log.estimatedTotalKm} km</span>
        <span className="text-xs block text-[var(--vtx-textMuted)]">{log.estimatedFuelLiters} L diesel</span>
      </div>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (log) => <VortexStatusBadge status={log.status} />,
  },
];

export const getTrackingRecordsColumns = (): VortexDataTableColumn<TripLogisticsTrackingRecordDto>[] => [
  {
    header: 'Bitácora',
    render: (t) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)] text-xs">{t.folioBitacora}</span>,
  },
  {
    header: 'Ubicación en Ruta',
    render: (t) => <span className="font-medium text-[var(--vtx-semanticCryoText)] text-xs">{t.currentLocation}</span>,
  },
  {
    header: 'Odómetro',
    render: (t) => <span className="text-[var(--vtx-textPrimary)] text-xs">{t.odometerKm.toLocaleString()} KM</span>,
  },
  {
    header: 'Estatus & Sub-Estatus',
    render: (t) => (
      <div>
        <VortexStatusBadge status={t.status} />
        {t.subStatus && <span className="text-xs block text-[var(--vtx-textMuted)] mt-0.5">{t.subStatus}</span>}
      </div>
    ),
  },
  {
    header: 'Demoras',
    render: (t) =>
      t.delayMinutes > 0 ? (
        <span className="text-xs font-medium px-2 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
          {t.delayMinutes} min
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Sin demora</span>
      ),
  },
  {
    header: 'Fecha Evento',
    render: (t) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(t.eventTimestampUtc).toLocaleString()}</span>,
  },
  {
    header: 'Observaciones',
    render: (t) => (
      <span className="text-xs text-[var(--vtx-textMuted)] max-w-xs truncate block" title={t.observations || ''}>
        {t.observations || 'N/A'}
      </span>
    ),
  },
];

export const getLashingAssignmentsColumns = (): VortexDataTableColumn<CargoLashingAssignmentDto>[] => [
  {
    header: 'Amarrador',
    render: (l) => <span className="font-semibold text-[var(--vtx-textPrimary)] text-xs">{l.workerName}</span>,
  },
  {
    header: 'Turno',
    render: (l) => (
      <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
        {l.shiftType}
      </span>
    ),
  },
  {
    header: 'Horas (Diurnas / Nocturnas)',
    render: (l) => <span className="text-[var(--vtx-textSecondary)] text-xs">{l.daytimeHours}h D / {l.nighttimeHours}h N</span>,
  },
  {
    header: 'Prestaciones Adicionales',
    render: (l) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">
        {l.mealAllowanceIncluded && 'Comida '}
        {l.isForeignLashing && 'Foráneo '}
        {l.isHoliday && 'Festivo'}
        {!l.mealAllowanceIncluded && !l.isForeignLashing && !l.isHoliday && 'Estándar'}
      </span>
    ),
  },
  {
    header: 'Costo Mano Obra',
    render: (l) => <span className="font-mono font-bold text-[var(--vtx-semanticOkText)] text-xs">${l.laborCost.toLocaleString()} MXN</span>,
  },
  {
    header: 'Fecha',
    render: (l) => <span className="text-xs text-[var(--vtx-textMuted)]">{new Date(l.lashingDateUtc).toLocaleDateString()}</span>,
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (l) => <VortexStatusBadge status={l.status} />,
  },
];

export const getEmptyLegsColumns = (): VortexDataTableColumn<TripEmptyLegRecordDto>[] => [
  {
    header: 'Motivo / Concepto',
    render: (leg) => <span className="font-medium text-[var(--vtx-textPrimary)] text-xs">{leg.reasonConcept}</span>,
  },
  {
    header: 'Ruta en Vacío',
    render: (leg) => (
      <div className="text-xs">
        <span className="text-[var(--vtx-textPrimary)]">{leg.originCity}</span>
        <span className="text-[var(--vtx-textMuted)] mx-1">&rarr;</span>
        <span className="text-[var(--vtx-semanticCryoText)]">{leg.destinationCity}</span>
      </div>
    ),
  },
  {
    header: 'KM Autorizados / Reales',
    render: (leg) => <span className="text-[var(--vtx-textSecondary)] text-xs">{leg.authorizedKm} KM aut. / {leg.actualKm} KM real</span>,
  },
  {
    header: 'Diesel Estimado',
    render: (leg) => <span className="font-mono text-[var(--vtx-semanticWarnText)] text-xs">{leg.authorizedFuelLiters} L</span>,
  },
  {
    header: 'Autorización',
    render: (leg) => (
      <span className="text-xs">
        {leg.isAuthorized ? (
          <span className="text-[var(--vtx-semanticOkText)] flex items-center gap-1 font-semibold">
            <CheckCircle2 className="w-3.5 h-3.5" />
            {leg.authorizerUser || 'Aprobado'}
          </span>
        ) : (
          <span className="text-[var(--vtx-semanticWarnText)] flex items-center gap-1 font-semibold">
            <AlertTriangle className="w-3.5 h-3.5" /> Requiere VoBo
          </span>
        )}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (leg) => <VortexStatusBadge status={leg.status} />,
  },
];

export const getFuelConciliationsColumns = (): VortexDataTableColumn<TripFuelConciliationRecordDto>[] => [
  {
    header: 'Folio Vale',
    render: (f) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)] text-xs">{f.fuelVoucherFolio}</span>,
  },
  {
    header: 'Gasolinera / Estación',
    render: (f) => <span className="text-[var(--vtx-semanticCryoText)] font-medium text-xs">{f.gasStationName}</span>,
  },
  {
    header: 'Litros & Precio',
    render: (f) => <span className="text-[var(--vtx-textSecondary)] text-xs">{f.liters} L a ${f.pricePerLiter.toFixed(2)}/L</span>,
  },
  {
    header: 'Importe Total',
    render: (f) => <span className="font-mono font-bold text-[var(--vtx-semanticOkText)] text-xs">${f.totalAmount.toLocaleString()} MXN</span>,
  },
  {
    header: 'Odómetro Carga',
    render: (f) => <span className="text-xs text-[var(--vtx-textMuted)]">{f.odometerAtRefuel.toLocaleString()} KM</span>,
  },
  {
    header: 'Fecha',
    render: (f) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(f.fuelDateUtc).toLocaleDateString()}</span>,
  },
  {
    header: 'Estatus & Notas',
    render: (f) => (
      <div>
        <VortexStatusBadge status={f.status} />
        {f.notes && <span className="text-xs block text-[var(--vtx-textMuted)] mt-1 max-w-xs truncate">{f.notes}</span>}
      </div>
    ),
  },
];
