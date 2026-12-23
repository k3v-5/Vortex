import { VortexButton, VortexDataTableColumn } from '../../components/vortex';
import {
  TaxWithholdingBracketDto,
  SocialSecurityRateDto,
  SeniorityFactorDto,
  BimonthlyVariableSbcDto
} from '../../types/modular-engine';

export function buildTaxBracketColumns(): VortexDataTableColumn<TaxWithholdingBracketDto>[] {
  return [
    {
      header: 'Tipo Rango',
      accessor: (b) => (
        <span
          className={`px-2 py-0.5 rounded font-mono text-[10px] ${
            b.bracketType === 'ISR'
              ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
              : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
          }`}
        >
          {b.bracketType}
        </span>
      ),
    },
    {
      header: 'Periodicidad',
      accessor: 'periodicity',
      render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.periodicity}</span>,
    },
    {
      header: 'Límite Inferior ($)',
      align: 'right',
      accessor: (b) => `$${b.lowerLimit.toFixed(2)}`,
      className: 'font-mono text-[var(--vtx-textPrimary)]',
    },
    {
      header: 'Límite Superior ($)',
      align: 'right',
      accessor: (b) => (b.upperLimit >= 9999999 ? 'En adelante' : `$${b.upperLimit.toFixed(2)}`),
      className: 'font-mono text-[var(--vtx-textPrimary)]',
    },
    {
      header: 'Cuota Fija ($)',
      align: 'right',
      accessor: (b) => `$${b.fixedFee.toFixed(2)}`,
      className: 'font-mono text-[var(--vtx-semanticCryoText)]',
    },
    {
      header: '% Sobre Excedente',
      align: 'right',
      accessor: (b) => `${b.overLimitPercentage.toFixed(2)}%`,
      className: 'font-mono text-[var(--vtx-semanticWarnText)]',
    },
    {
      header: 'Subsidio ($)',
      align: 'right',
      accessor: (b) => (b.employmentSubsidyAmount > 0 ? `$${b.employmentSubsidyAmount.toFixed(2)}` : '-'),
      className: 'font-mono text-[var(--vtx-semanticOkText)]',
    },
    {
      header: 'Estatus',
      align: 'center',
      accessor: () => (
        <span className="px-2 py-0.5 rounded text-[10px] font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
          Vigente
        </span>
      ),
    },
  ];
}

export function buildImssRateColumns(
  onEdit: (r: SocialSecurityRateDto) => void
): VortexDataTableColumn<SocialSecurityRateDto>[] {
  return [
    {
      header: 'Código Rama',
      accessor: 'insuranceBranchCode',
      className: 'font-mono font-bold text-[var(--vtx-semanticCryoText)]',
    },
    {
      header: 'Ramo de Aseguramiento',
      accessor: (r) => (
        <div className="text-[var(--vtx-textPrimary)] font-medium flex items-center gap-2">
          <span>{r.insuranceBranchName}</span>
          {r.appliesRiskClass && (
            <span className="px-1.5 py-0.5 rounded text-[10px] bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
              Clase {r.riskClassLevel}
            </span>
          )}
        </div>
      ),
    },
    {
      header: 'Cuota Patronal (%)',
      align: 'right',
      accessor: (r) => `${(r.employerRatePercentage + (r.appliesRiskClass ? r.riskPremiumRate : 0)).toFixed(4)}%`,
      className: 'font-mono font-bold text-[var(--vtx-semanticWarnText)]',
    },
    {
      header: 'Cuota Obrera (%)',
      align: 'right',
      accessor: (r) => `${r.employeeRatePercentage.toFixed(4)}%`,
      className: 'font-mono font-bold text-[var(--vtx-semanticCryoText)]',
    },
    {
      header: 'Tasa Global (%)',
      align: 'right',
      accessor: (r) => `${(r.totalRatePercentage + (r.appliesRiskClass ? r.riskPremiumRate : 0)).toFixed(4)}%`,
      className: 'font-mono font-black text-[var(--vtx-textPrimary)]',
    },
    {
      header: 'Base / Exención',
      align: 'center',
      accessor: (r) => (r.exemptUmasThreshold > 0 ? `${r.exemptUmasThreshold} UMAs` : 'SBC Completo'),
      className: 'font-mono text-[var(--vtx-textMuted)]',
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (r) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => onEdit(r)}
        >
          Modificar
        </VortexButton>
      ),
    },
  ];
}

export function buildSeniorityFactorColumns(): VortexDataTableColumn<SeniorityFactorDto>[] {
  return [
    {
      header: 'Años Antigüedad',
      accessor: (f) => `${f.seniorityYears} ${f.seniorityYears === 1 ? 'Año' : 'Años'}`,
      className: 'font-bold text-[var(--vtx-textPrimary)]',
    },
    {
      header: 'Días Vacaciones LFT',
      align: 'center',
      accessor: (f) => `${f.vacationDays} días`,
      className: 'font-mono text-[var(--vtx-semanticCryoText)] font-bold',
    },
    {
      header: '% Prima Vacacional',
      align: 'center',
      accessor: (f) => `${f.vacationPremiumPercentage.toFixed(0)}%`,
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Días Aguinaldo',
      align: 'center',
      accessor: (f) => `${f.yearEndBonusDays} días`,
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Factor Integración SBC',
      align: 'right',
      accessor: (f) => f.integrationFactor.toFixed(6),
      className: 'font-mono font-black text-[var(--vtx-semanticCryoText)]',
    },
  ];
}

export function buildVariabilityColumns(): VortexDataTableColumn<BimonthlyVariableSbcDto>[] {
  return [
    {
      header: 'No. Empleado',
      accessor: 'employeeNumber',
      className: 'font-mono font-bold text-[var(--vtx-semanticCryoText)]',
    },
    {
      header: 'Trabajador / Puesto',
      accessor: (v) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{v.employeeFullName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">{v.jobTitle}</div>
        </div>
      ),
    },
    {
      header: 'NSS',
      accessor: 'socialSecurityNumberNss',
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Sueldo Diario Fijo',
      align: 'right',
      accessor: (v) => `$${v.fixedDailyWage.toFixed(2)}`,
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Percepciones Variables',
      align: 'right',
      accessor: (v) => `$${v.totalVariablePerceptionsInBimester.toFixed(2)}`,
      className: 'font-mono text-[var(--vtx-semanticCryoText)]',
    },
    {
      header: 'Días Trab.',
      align: 'center',
      accessor: 'daysWorkedInBimester',
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'SBC Variable',
      align: 'right',
      accessor: (v) => `$${v.dailyVariableSbc.toFixed(2)}`,
      className: 'font-mono text-[var(--vtx-semanticWarnText)]',
    },
    {
      header: 'SBC Anterior',
      align: 'right',
      accessor: (v) => `$${v.previousIntegratedSbc.toFixed(2)}`,
      className: 'font-mono text-[var(--vtx-textMuted)]',
    },
    {
      header: 'Nuevo SBC Integrado',
      align: 'right',
      accessor: (v) => `$${v.newIntegratedSbc.toFixed(2)}`,
      className: 'font-mono font-black text-[var(--vtx-semanticOkText)] text-sm',
    },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (v) => (
        <span
          className={`px-2 py-0.5 rounded text-[10px] font-medium ${
            v.status === 'Applied'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
          }`}
        >
          {v.status === 'Applied' ? 'Aplicado' : 'Calculado'}
        </span>
      ),
    },
  ];
}
