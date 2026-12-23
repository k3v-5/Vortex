import { VortexDataTableColumn } from '../../components/vortex';
import type {
  FleetTeamShiftLogDto,
  FleetUnitStatusTransitionDto,
} from '../../types/modular-engine';

export const shiftsColumns: VortexDataTableColumn<FleetTeamShiftLogDto>[] = [
  {
    key: 'id',
    header: 'ID Turno',
    render: (sh) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">SH-{sh.id}</span>,
  },
  {
    key: 'teamId',
    header: 'ID Team',
    render: (sh) => <span className="font-mono">TEAM-{sh.teamId}</span>,
  },
  {
    key: 'activeOperatorName',
    header: 'Operador en Conducción',
    render: (sh) => <span className="font-medium text-[var(--vtx-textPrimary)]">{sh.activeOperatorName}</span>,
  },
  {
    key: 'shiftStartUtc',
    header: 'Inicio Turno',
    render: (sh) => <span>{new Date(sh.shiftStartUtc).toLocaleString()}</span>,
  },
  {
    key: 'shiftEndUtc',
    header: 'Fin Turno',
    render: (sh) => <span>{sh.shiftEndUtc ? new Date(sh.shiftEndUtc).toLocaleString() : 'En curso'}</span>,
  },
  {
    key: 'drivingHours',
    header: 'Horas Manejo',
    render: (sh) => <span className="font-bold text-[var(--vtx-semanticOkText)]">{sh.drivingHours} hrs</span>,
  },
  {
    key: 'odometer',
    header: 'Odómetro (Km)',
    render: (sh) => (
      <span className="font-mono">
        {sh.odometerStart.toLocaleString()} &rarr; {sh.odometerEnd.toLocaleString()}
      </span>
    ),
  },
  {
    key: 'location',
    header: 'Tramo / Ubicación',
    render: (sh) => (
      <span>
        {sh.startLocation} &rarr; {sh.endLocation}
      </span>
    ),
  },
  {
    key: 'notes',
    header: 'Notas',
    render: (sh) => <span className="text-[var(--vtx-textMuted)] italic max-w-xs truncate block">{sh.notes || '—'}</span>,
  },
];

export const transitionsColumns: VortexDataTableColumn<FleetUnitStatusTransitionDto>[] = [
  {
    key: 'id',
    header: 'ID',
    render: (tr) => <span className="font-mono font-bold text-[var(--vtx-textMuted)]">#{tr.id}</span>,
  },
  {
    key: 'unitEconomicNumber',
    header: 'Unidad (No. Eco)',
    render: (tr) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{tr.unitEconomicNumber}</span>,
  },
  {
    key: 'previousStatus',
    header: 'Estatus Anterior',
    render: (tr) => (
      <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
        {tr.previousStatus}
      </span>
    ),
  },
  {
    key: 'newStatus',
    header: 'Nuevo Estatus',
    render: (tr) => (
      <span className="px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] font-semibold">
        {tr.newStatus}
      </span>
    ),
  },
  {
    key: 'reason',
    header: 'Motivo / Causa',
    render: (tr) => <span className="font-medium text-[var(--vtx-textPrimary)]">{tr.reason}</span>,
  },
  {
    key: 'location',
    header: 'Ubicación',
    render: (tr) => <span className="text-[var(--vtx-textMuted)]">{tr.location || '—'}</span>,
  },
  {
    key: 'createdAtUtc',
    header: 'Fecha / Hora',
    render: (tr) => <span className="text-[var(--vtx-textMuted)]">{new Date(tr.createdAtUtc).toLocaleString()}</span>,
  },
  {
    key: 'createdBy',
    header: 'Registrado Por',
    render: (tr) => <span className="font-mono text-[var(--vtx-textMuted)]">{tr.createdBy}</span>,
  },
];
