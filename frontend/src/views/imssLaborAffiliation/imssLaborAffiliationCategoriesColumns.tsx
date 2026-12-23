import { useMemo } from 'react';
import {
  OperatorSalaryCategoryDto,
  PayrollDeductionConceptDto,
  GroupDeductionRuleDto,
  AlimonyPensionOrderDto,
} from '../../types/modular-engine';
import {
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';

export function useSalaryCategoryColumns() {
  return useMemo<VortexDataTableColumn<OperatorSalaryCategoryDto>[]>(() => [
    {
      key: 'code',
      header: 'Código',
      render: (c: OperatorSalaryCategoryDto) => (
        <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{c.categoryCode}</span>
      ),
    },
    {
      key: 'name',
      header: 'Nombre Categoría',
      render: (c: OperatorSalaryCategoryDto) => (
        <span className="text-[var(--vtx-textPrimary)] font-medium">{c.categoryName}</span>
      ),
    },
    {
      key: 'tripType',
      header: 'Tipo de Viaje',
      render: (c: OperatorSalaryCategoryDto) => (
        <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
          {c.tripType}
        </span>
      ),
    },
    {
      key: 'baseSalary',
      header: 'Sueldo Diario Base',
      align: 'right',
      render: (c: OperatorSalaryCategoryDto) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">${c.baseDailySalary.toFixed(2)}</span>
      ),
    },
    {
      key: 'bonus',
      header: 'Bono Rendimiento',
      align: 'right',
      render: (c: OperatorSalaryCategoryDto) => (
        <span className="font-semibold text-[var(--vtx-semanticCryoText)]">+{c.performanceBonusPercentage}%</span>
      ),
    },
    {
      key: 'experience',
      header: 'Experiencia Min.',
      render: (c: OperatorSalaryCategoryDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{c.minimumExperienceYears} años</span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (c: OperatorSalaryCategoryDto) => (
        <VortexStatusBadge
          status={c.isActive ? 'ok' : 'crit'}
          labelOverride={c.isActive ? 'ACTIVO' : 'INACTIVO'}
        />
      ),
    },
  ], []);
}

export function useDeductionColumns() {
  return useMemo<VortexDataTableColumn<PayrollDeductionConceptDto>[]>(() => [
    {
      key: 'code',
      header: 'Código',
      render: (d: PayrollDeductionConceptDto) => (
        <span className="font-mono text-[var(--vtx-semanticCryoText)]">{d.deductionCode}</span>
      ),
    },
    {
      key: 'name',
      header: 'Concepto',
      render: (d: PayrollDeductionConceptDto) => (
        <span className="text-[var(--vtx-textPrimary)] font-medium">{d.conceptName}</span>
      ),
    },
    {
      key: 'category',
      header: 'Categoría',
      render: (d: PayrollDeductionConceptDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{d.deductionCategory}</span>
      ),
    },
    {
      key: 'satCode',
      header: 'Clave SAT',
      render: (d: PayrollDeductionConceptDto) => (
        <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{d.satDeductionCode ?? 'N/A'}</span>
      ),
    },
    {
      key: 'type',
      header: 'Tipo',
      render: (d: PayrollDeductionConceptDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{d.isRecurring ? 'Recurrente' : 'Eventual'}</span>
      ),
    },
    {
      key: 'operators',
      header: 'Aplica Operadores',
      render: (d: PayrollDeductionConceptDto) => (
        <span className={`px-2 py-0.5 rounded text-xs ${
          d.applyToOperatorsOnly ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
        }`}>
          {d.applyToOperatorsOnly ? 'Solo Operadores' : 'Todos'}
        </span>
      ),
    },
  ], []);
}

export function useGroupRuleColumns() {
  return useMemo<VortexDataTableColumn<GroupDeductionRuleDto>[]>(() => [
    {
      key: 'code',
      header: 'Concepto',
      render: (g: GroupDeductionRuleDto) => (
        <span className="font-mono text-[var(--vtx-semanticCryoText)]">{g.deductionCode}</span>
      ),
    },
    {
      key: 'targetGroup',
      header: 'Grupo Laboral',
      render: (g: GroupDeductionRuleDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{g.targetGroup}</span>
      ),
    },
    {
      key: 'ruleType',
      header: 'Tipo Regla',
      render: (g: GroupDeductionRuleDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{g.ruleType}</span>
      ),
    },
    {
      key: 'rate',
      header: 'Tasa / Importe',
      align: 'right',
      render: (g: GroupDeductionRuleDto) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          {g.ruleType === 'PORCENTAJE' ? `${g.rateValue}%` : `$${g.rateValue.toFixed(2)}`}
        </span>
      ),
    },
    {
      key: 'cap',
      header: 'Tope Máximo',
      align: 'right',
      render: (g: GroupDeductionRuleDto) => (
        <span className="text-[var(--vtx-textMuted)]">{g.maxCapAmount ? `$${g.maxCapAmount.toFixed(2)}` : 'Sin tope'}</span>
      ),
    },
    {
      key: 'periodicity',
      header: 'Periodicidad',
      render: (g: GroupDeductionRuleDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{g.periodicity}</span>
      ),
    },
  ], []);
}

export function useAlimonyColumns() {
  return useMemo<VortexDataTableColumn<AlimonyPensionOrderDto>[]>(() => [
    {
      key: 'courtFile',
      header: 'Expediente Judicial',
      render: (a: AlimonyPensionOrderDto) => (
        <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{a.courtFileNumber}</span>
      ),
    },
    {
      key: 'employee',
      header: 'Trabajador Demandado',
      render: (a: AlimonyPensionOrderDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{a.employeeFullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{a.employeeCode}</div>
        </div>
      ),
    },
    {
      key: 'authority',
      header: 'Autoridad Judicial',
      render: (a: AlimonyPensionOrderDto) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">{a.judicialAuthority}</span>
      ),
    },
    {
      key: 'beneficiary',
      header: 'Beneficiaria(o)',
      render: (a: AlimonyPensionOrderDto) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)] font-medium">{a.beneficiaryName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{a.beneficiaryBank} {a.beneficiaryClabe}</div>
        </div>
      ),
    },
    {
      key: 'retention',
      header: 'Retención',
      align: 'right',
      render: (a: AlimonyPensionOrderDto) => (
        <span className="font-semibold text-[var(--vtx-semanticCritText)]">
          {a.pensionCalculationType.includes('PORCENTAJE') ? `${a.percentageOrAmount}%` : `$${a.percentageOrAmount.toFixed(2)}`}
        </span>
      ),
    },
    {
      key: 'bonuses',
      header: 'Aguinaldo/Bonos',
      render: (a: AlimonyPensionOrderDto) => (
        <span className={`px-2 py-0.5 rounded text-xs ${
          a.appliesToBonuses ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)]'
        }`}>
          {a.appliesToBonuses ? 'Incluye Bonos' : 'Solo Ordinario'}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (a: AlimonyPensionOrderDto) => (
        <VortexStatusBadge
          status={a.status === 'ACTIVA' ? 'ok' : 'warn'}
          labelOverride={a.status}
        />
      ),
    },
  ], []);
}
