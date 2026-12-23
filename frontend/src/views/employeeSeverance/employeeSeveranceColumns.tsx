import { Eye, Plus, Send, Scale, Trash2 } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import {
  EmployeeSeveranceSettlementDto,
  EmployeeSeverancePerceptionItemDto,
  EmployeeSeveranceDeductionItemDto,
  SeveranceSeparationCauseCatalogDto,
} from '../../types/modular-engine';

export const formatCurrency = (val?: number): string => {
  return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(val || 0);
};

export const formatDate = (val?: string): string => {
  if (!val) return '—';
  try {
    return new Date(val).toLocaleDateString('es-MX', { year: 'numeric', month: 'short', day: 'numeric' });
  } catch {
    return val;
  }
};

interface SettlementColumnsOptions {
  onViewDetail: (item: EmployeeSeveranceSettlementDto) => void;
  onOpenDeduction: (item: EmployeeSeveranceSettlementDto) => void;
  onOpenDisburse: (item: EmployeeSeveranceSettlementDto) => void;
  onOpenAgreement: (item: EmployeeSeveranceSettlementDto) => void;
}

export function getSettlementColumns({
  onViewDetail,
  onOpenDeduction,
  onOpenDisburse,
  onOpenAgreement,
}: SettlementColumnsOptions) {
  return [
    {
      header: 'Folio / Fecha',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{item.settlementFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Baja: {formatDate(item.terminationDateUtc)}</div>
        </div>
      ),
    },
    {
      header: 'Colaborador / Puesto',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{item.employeeFullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {item.employeeNumber} • {item.jobPosition}
          </div>
        </div>
      ),
    },
    {
      header: 'Causa Separación',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <div>
          <span className="text-xs font-medium text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded">
            {item.terminationType}
          </span>
          <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
            {item.seniorityYears} años, {item.seniorityDaysInLastYear} días
          </div>
        </div>
      ),
    },
    {
      header: 'Salario Base',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <div className="text-right">
          <div>{formatCurrency(item.dailyBaseSalary)}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">SDI: {formatCurrency(item.integratedDailySalarySdi)}</div>
        </div>
      ),
    },
    {
      header: 'Monto Bruto',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(item.grossSeveranceAmount)}</span>
      ),
    },
    {
      header: 'Exención SAT',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <span className="text-[var(--vtx-semanticOkText)] text-xs">{formatCurrency(item.exemptSeveranceAmount)}</span>
      ),
    },
    {
      header: 'Retención ISR',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <span className="text-[var(--vtx-semanticCritText)] text-xs">{formatCurrency(item.isrWithholdingAmount)}</span>
      ),
    },
    {
      header: 'Deducciones',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <span className="text-[var(--vtx-semanticWarnText)] text-xs">{formatCurrency(item.totalDeductionsAmount)}</span>
      ),
    },
    {
      header: 'Neto a Dispersar',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)] text-base">{formatCurrency(item.netSeveranceAmountToPay)}</span>
      ),
    },
    {
      header: 'Estatus',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <VortexStatusBadge status={item.status} />
      ),
    },
    {
      header: 'Acciones',
      accessor: (item: EmployeeSeveranceSettlementDto) => (
        <div className="flex items-center justify-center gap-1">
          <VortexButton
            size="sm"
            variant="ghost"
            icon={Eye}
            onClick={() => onViewDetail(item)}
            title="Ver desglose detallado"
          />
          {item.status !== 'DispersadoTesoreria' && item.status !== 'RatificadoCFCRL' && (
            <VortexButton
              size="sm"
              variant="ghost"
              icon={Plus}
              onClick={() => onOpenDeduction(item)}
              title="Agregar deducción (Préstamo/INFONAVIT)"
            />
          )}
          {item.status === 'AutorizadoLegal' && (
            <VortexButton
              size="sm"
              variant="ghost"
              icon={Send}
              onClick={() => onOpenDisburse(item)}
              title="Dispersar SPEI"
            />
          )}
          {!item.cfcrlRatificationFolio && (
            <VortexButton
              size="sm"
              variant="ghost"
              icon={Scale}
              onClick={() => onOpenAgreement(item)}
              title="Agendar audiencia CFCRL"
            />
          )}
        </div>
      ),
    },
  ];
}

export const simulationPerceptionColumns = [
  {
    header: 'Concepto',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => p.conceptDescription,
  },
  {
    header: 'SAT',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => p.satPerceptionCode,
  },
  {
    header: 'Días',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => p.factorDays,
  },
  {
    header: 'Importe Bruto',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">{formatCurrency(p.grossAmount)}</span>
    ),
  },
  {
    header: 'Exento',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => (
      <span className="text-[var(--vtx-semanticOkText)]">{formatCurrency(p.exemptAmount)}</span>
    ),
  },
  {
    header: 'Gravable',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => formatCurrency(p.taxableAmount),
  },
];

export const detailPerceptionColumns = [
  {
    header: 'Concepto',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => p.conceptDescription,
  },
  {
    header: 'Días',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => p.factorDays,
  },
  {
    header: 'Bruto',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(p.grossAmount)}</span>
    ),
  },
  {
    header: 'Exento',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => (
      <span className="text-[var(--vtx-semanticOkText)]">{formatCurrency(p.exemptAmount)}</span>
    ),
  },
  {
    header: 'Gravable',
    accessor: (p: EmployeeSeverancePerceptionItemDto) => formatCurrency(p.taxableAmount),
  },
];

interface DetailDeductionColumnsOptions {
  onRemoveDeduction: (settlementId: number, deductionId: number) => void;
  selectedSettlement: EmployeeSeveranceSettlementDto | null;
}

export function getDetailDeductionColumns({
  onRemoveDeduction,
  selectedSettlement,
}: DetailDeductionColumnsOptions) {
  return [
    {
      header: 'Concepto',
      accessor: (d: EmployeeSeveranceDeductionItemDto) => d.conceptDescription,
    },
    {
      header: 'Referencia',
      accessor: (d: EmployeeSeveranceDeductionItemDto) => d.referenceDocumentNumber || '—',
    },
    {
      header: 'Importe',
      accessor: (d: EmployeeSeveranceDeductionItemDto) => (
        <span className="font-bold text-[var(--vtx-semanticCritText)]">-{formatCurrency(d.amount)}</span>
      ),
    },
    {
      header: 'Acción',
      accessor: (d: EmployeeSeveranceDeductionItemDto) => (
        <VortexButton
          size="sm"
          variant="danger"
          icon={Trash2}
          onClick={() => selectedSettlement && onRemoveDeduction(selectedSettlement.id, d.id)}
          title="Eliminar deducción"
        />
      ),
    },
  ];
}

export const causeColumns = [
  {
    header: 'Código / Causa',
    accessor: (cause: SeveranceSeparationCauseCatalogDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        {cause.causeName} ({cause.causeCode})
      </span>
    ),
  },
  {
    header: 'Artículo LFT',
    accessor: (cause: SeveranceSeparationCauseCatalogDto) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">{cause.legalArticleReference}</span>
    ),
  },
  {
    header: '90 Días Constitucionales',
    accessor: (cause: SeveranceSeparationCauseCatalogDto) =>
      cause.requiresConstitutionalIndemnity ? (
        <span className="text-[var(--vtx-semanticOkText)] font-bold">Sí (Art. 48)</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)]">No</span>
      ),
  },
  {
    header: '20 Días x Año',
    accessor: (cause: SeveranceSeparationCauseCatalogDto) =>
      cause.requires20DaysPerYear ? (
        <span className="text-[var(--vtx-semanticOkText)] font-bold">Sí (Art. 50)</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)]">No</span>
      ),
  },
  {
    header: 'Prima de Antigüedad',
    accessor: (cause: SeveranceSeparationCauseCatalogDto) =>
      cause.requiresSeniorityPremium ? (
        <span className="text-[var(--vtx-semanticOkText)] font-bold">Sí (Art. 162)</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)]">Solo si &ge;15 años</span>
      ),
  },
  {
    header: 'Descripción / Regla',
    accessor: (cause: SeveranceSeparationCauseCatalogDto) => cause.description,
  },
];
