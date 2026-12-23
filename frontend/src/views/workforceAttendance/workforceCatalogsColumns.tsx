import {
  PayrollDeductionDto,
  WorkforceGroupDeductionDto,
  MinimumWageTabulatorDto,
  EmployeeSeparationReasonDto,
  OperationalIncidentDto
} from '../../types/modular-engine';
import {
  VortexStatusBadge,
  VortexDataTableColumn
} from '../../components/vortex';

export const deductionsColumns: VortexDataTableColumn<PayrollDeductionDto>[] = [
  {
    key: 'code',
    header: 'Código',
    render: (d) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{d.code}</span>
  },
  {
    key: 'concept',
    header: 'Concepto',
    render: (d) => <span className="font-medium text-[var(--vtx-textPrimary)]">{d.conceptName}</span>
  },
  {
    key: 'satCode',
    header: 'Clave SAT',
    render: (d) => <span className="font-mono text-xs">{d.satDeductionCode}</span>
  },
  {
    key: 'type',
    header: 'Tipo',
    render: (d) => <span className="text-xs">{d.isPercentage ? 'Porcentual' : 'Fija'}</span>
  },
  {
    key: 'defaultValue',
    header: 'Valor Default',
    render: (d) => <span className="font-mono">{d.isPercentage ? `${d.defaultPercentage.toFixed(2)}%` : `$${d.defaultAmountMxn.toFixed(2)}`}</span>
  }
];

export const groupRulesColumns: VortexDataTableColumn<WorkforceGroupDeductionDto>[] = [
  {
    key: 'group',
    header: 'Grupo Laboral',
    render: (gr) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{gr.targetGroupType}</span>
  },
  { key: 'deduction', header: 'Deducción', render: (gr) => gr.deductionConcept },
  {
    key: 'percentage',
    header: 'Porcentaje',
    render: (gr) => <span className="font-mono">{gr.percentage.toFixed(2)}%</span>
  },
  {
    key: 'cap',
    header: 'Tope (MXN)',
    render: (gr) => <span className="font-mono">${gr.maximumCapMxn.toFixed(2)}</span>
  },
  {
    key: 'priority',
    header: 'Prioridad',
    align: 'center',
    render: (gr) => gr.calculationPriority
  }
];

export const wagesColumns: VortexDataTableColumn<MinimumWageTabulatorDto>[] = [
  {
    key: 'effectiveDate',
    header: 'Vigencia',
    render: (w) => <span className="font-mono text-xs">{new Date(w.effectiveDate).toLocaleDateString()}</span>
  },
  {
    key: 'smg',
    header: 'SMG General',
    render: (w) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">${w.generalMinimumWageMxn.toFixed(2)}</span>
  },
  {
    key: 'border',
    header: 'Frontera Norte',
    render: (w) => <span className="font-mono">${w.northernBorderMinimumWageMxn.toFixed(2)}</span>
  },
  {
    key: 'uma',
    header: 'UMA Diaria',
    render: (w) => <span className="font-mono text-xs">${w.dailyUmaMxn.toFixed(2)}</span>
  },
  {
    key: 'umi',
    header: 'UMI Diaria',
    render: (w) => <span className="font-mono text-xs">${w.dailyUmiMxn.toFixed(2)}</span>
  }
];

export const separationsColumns: VortexDataTableColumn<EmployeeSeparationReasonDto>[] = [
  {
    key: 'code',
    header: 'Código',
    render: (s) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{s.code}</span>
  },
  {
    key: 'description',
    header: 'Descripción Causa',
    render: (s) => <span className="font-medium text-[var(--vtx-textPrimary)]">{s.description}</span>
  },
  {
    key: 'category',
    header: 'Categoría',
    render: (s) => <span className="text-xs">{s.severanceCategory}</span>
  },
  {
    key: 'approval',
    header: 'Visto Bueno Consejo',
    align: 'center',
    render: (s) => s.requiresBoardApproval ? (
      <span className="text-[var(--vtx-semanticWarnText)] font-semibold text-xs">Requerido</span>
    ) : (
      <span className="text-[var(--vtx-textMuted)] text-xs">No</span>
    )
  }
];

export const incidentsColumns: VortexDataTableColumn<OperationalIncidentDto>[] = [
  {
    key: 'folio',
    header: 'Folio',
    render: (inc) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{inc.folio}</span>
  },
  {
    key: 'date',
    header: 'Fecha',
    render: (inc) => <span className="text-xs">{new Date(inc.incidentDate).toLocaleDateString()}</span>
  },
  {
    key: 'type',
    header: 'Tipo',
    render: (inc) => <span className="font-semibold text-xs">{inc.incidentType}</span>
  },
  {
    key: 'severity',
    header: 'Severidad',
    render: (inc) => (
      <span className={`px-2 py-0.5 rounded text-xs font-semibold ${inc.severity === 'CRITICAL' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' : inc.severity === 'HIGH' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'}`}>
        {inc.severity}
      </span>
    )
  },
  { key: 'reportedBy', header: 'Reportado Por', render: (inc) => inc.reportedBy },
  {
    key: 'description',
    header: 'Descripción',
    render: (inc) => <span className="text-xs max-w-xs truncate block">{inc.description}</span>
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (inc) => <VortexStatusBadge status={inc.status === 'RESOLVED' ? 'active' : 'warning'} labelOverride={inc.status} />
  }
];
