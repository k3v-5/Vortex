import { Lock } from 'lucide-react';
import {
  SapAccountConceptDto,
  AccountingPeriodDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';

export const sapConceptsColumns: VortexDataTableColumn<SapAccountConceptDto>[] = [
  {
    header: 'Código',
    key: 'conceptCode',
    render: (c) => <span className="font-mono font-medium text-[var(--vtx-accentPrimary)]">{c.conceptCode}</span>,
  },
  {
    header: 'Concepto Operativo',
    key: 'conceptName',
    render: (c) => <span className="text-[var(--vtx-textPrimary)]">{c.conceptName}</span>,
  },
  {
    header: 'Cuenta Mayor SAP',
    key: 'sapAccountCode',
    render: (c) => <span className="font-mono">{c.sapAccountCode}</span>,
  },
  {
    header: 'Tipo Cuenta',
    key: 'accountType',
    render: (c) => (
      <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)]">
        {c.accountType}
      </span>
    ),
  },
  {
    header: 'Centro Costos SAP',
    key: 'costCenterSapCode',
    render: (c) => <span className="font-mono">{c.costCenterSapCode}</span>,
  },
  {
    header: 'Indicador SAT',
    key: 'taxIndicatorSap',
    render: (c) => c.taxIndicatorSap,
  },
  {
    header: 'Estado',
    key: 'isActive',
    align: 'center',
    render: (c) => <VortexStatusBadge status={c.isActive ? 'ACTIVO' : 'CANCELADA'} />,
  },
];

export function getPeriodsColumns(
  onClosePeriod: (period: AccountingPeriodDto) => void
): VortexDataTableColumn<AccountingPeriodDto>[] {
  return [
    {
      header: 'Ejercicio',
      key: 'fiscalYear',
      render: (p) => <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">{p.fiscalYear}</span>,
    },
    {
      header: 'Mes',
      key: 'periodMonth',
      render: (p) => <span className="font-mono">{p.periodMonth}</span>,
    },
    {
      header: 'Nombre Período',
      key: 'periodName',
      render: (p) => <span className="font-medium text-[var(--vtx-textPrimary)]">{p.periodName}</span>,
    },
    {
      header: 'Fecha Inicio',
      key: 'startDateUtc',
      render: (p) => <span className="text-xs">{new Date(p.startDateUtc).toLocaleDateString()}</span>,
    },
    {
      header: 'Fecha Fin',
      key: 'endDateUtc',
      render: (p) => <span className="text-xs">{new Date(p.endDateUtc).toLocaleDateString()}</span>,
    },
    {
      header: 'Ajustes',
      key: 'allowAdjustmentEntries',
      align: 'center',
      render: (p) => (
        <span className={`px-2 py-0.5 rounded text-xs ${p.allowAdjustmentEntries ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'}`}>
          {p.allowAdjustmentEntries ? 'Permitidos' : 'Bloqueados'}
        </span>
      ),
    },
    {
      header: 'Estatus',
      key: 'isClosed',
      align: 'center',
      render: (p) => <VortexStatusBadge status={p.isClosed ? 'CERRADO' : 'ABIERTO'} />,
    },
    {
      header: 'Acciones',
      key: 'actions',
      align: 'right',
      render: (p) => (
        <>
          {!p.isClosed && (
            <VortexButton
              variant="danger"
              size="sm"
              onClick={() => onClosePeriod(p)}
              icon={Lock}
            >
              Cerrar
            </VortexButton>
          )}
          {p.isClosed && (
            <span className="text-xs text-[var(--vtx-textMuted)] italic">
              Cerrado por {p.closedBy}
            </span>
          )}
        </>
      ),
    },
  ];
}
