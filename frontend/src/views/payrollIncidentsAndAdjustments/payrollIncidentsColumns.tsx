import { VortexDataTableColumn } from '../../components/vortex';
import { VortexButton } from '../../components/vortex/VortexButton';
import {
  PayrollIncidentTypeDto,
  ClientOperationalIncidentTypeDto,
  IncidentAuthorizationEmailRuleDto,
  AguinaldoIncidentImpactConfigDto,
  IndividualScheduledBonusDeductionDto,
  IndividualBonusDeductionAdjustmentDto,
  PayrollConceptLayoutBatchDto,
  PayrollConceptLayoutItemDto,
} from '../../types/modular-engine';

export function getIncidentTypeColumns(): VortexDataTableColumn<PayrollIncidentTypeDto>[] {
  return [
    { header: 'Código', accessor: 'code', className: 'font-semibold text-[var(--vtx-textPrimary)]' },
    { header: 'Nombre', accessor: 'name', className: 'text-[var(--vtx-textSecondary)]' },
    {
      header: 'Categoría',
      accessor: (item: PayrollIncidentTypeDto) => (
        <span className="px-2 py-0.5 rounded-full text-[11px] bg-[var(--vtx-bgElevated)] font-medium text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
          {item.category}
        </span>
      ),
    },
    {
      header: 'Resta Sueldo',
      align: 'center',
      accessor: (item: PayrollIncidentTypeDto) => (item.affectsSalary ? 'SÍ' : 'NO'),
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Resta 7mo Día',
      align: 'center',
      accessor: (item: PayrollIncidentTypeDto) => (item.affectsSeventhDay ? 'SÍ' : 'NO'),
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Resta Aguinaldo',
      align: 'center',
      accessor: (item: PayrollIncidentTypeDto) => (item.affectsAguinaldo ? 'SÍ' : 'NO'),
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Requiere Justif.',
      align: 'center',
      accessor: (item: PayrollIncidentTypeDto) => (item.requiresJustificationProof ? 'Obligatorio' : 'No'),
      className: 'text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (item: PayrollIncidentTypeDto) => (
        <span
          className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
            item.isActive
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)]'
          }`}
        >
          {item.status}
        </span>
      ),
    },
  ];
}

export function getClientIncidentColumns(): VortexDataTableColumn<ClientOperationalIncidentTypeDto>[] {
  return [
    { header: 'Código', accessor: 'code', className: 'font-semibold text-[var(--vtx-textPrimary)]' },
    { header: 'Cliente', accessor: 'clientName', className: 'text-[var(--vtx-textSecondary)]' },
    { header: 'Descripción', accessor: 'description', className: 'text-[var(--vtx-textMuted)]' },
    {
      header: 'Afecta Factura',
      align: 'center',
      accessor: (c: ClientOperationalIncidentTypeDto) => (c.billingImpact ? 'Sí (+ Cobro)' : 'No'),
      className: 'font-medium text-[var(--vtx-textSecondary)]',
    },
  ];
}

export function getEmailRuleColumns(): VortexDataTableColumn<IncidentAuthorizationEmailRuleDto>[] {
  return [
    { header: 'Rol / Puesto', accessor: 'positionOrRole', className: 'font-semibold text-[var(--vtx-textPrimary)]' },
    { header: 'Destinatarios', accessor: 'recipientEmails', className: 'text-[var(--vtx-textMuted)] truncate max-w-[180px]' },
    {
      header: 'Umbral (Hrs)',
      align: 'center',
      accessor: (e: IncidentAuthorizationEmailRuleDto) => `${e.approvalThresholdHours} hrs`,
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Req. Dirección',
      align: 'center',
      accessor: (e: IncidentAuthorizationEmailRuleDto) => (e.requiresDirectorApproval ? 'Sí' : 'No'),
      className: 'text-[var(--vtx-textSecondary)]',
    },
  ];
}

export function getAguinaldoConfigColumns(): VortexDataTableColumn<AguinaldoIncidentImpactConfigDto>[] {
  return [
    { header: 'Código Incidencia', accessor: 'incidentTypeCode', className: 'font-semibold text-[var(--vtx-textPrimary)]' },
    { header: 'Nombre Incidencia', accessor: 'incidentTypeName', className: 'text-[var(--vtx-textSecondary)]' },
    {
      header: 'Descuenta Días Aguinaldo',
      align: 'center',
      accessor: (ag: AguinaldoIncidentImpactConfigDto) => (ag.deductsFromAguinaldoDays ? 'Sí (Resta días)' : 'No (Protegido)'),
      className: 'text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Descuenta Días PTU',
      align: 'center',
      accessor: (ag: AguinaldoIncidentImpactConfigDto) => (ag.deductsFromPtuDays ? 'Sí (Resta días)' : 'No (Protegido)'),
      className: 'text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Faltas Perdonables/Año',
      align: 'center',
      accessor: (ag: AguinaldoIncidentImpactConfigDto) => `${ag.maxForgivableAbsencesPerYear} días`,
      className: 'font-bold text-[var(--vtx-semanticCryoText)]',
    },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (ag: AguinaldoIncidentImpactConfigDto) => (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
          {ag.status}
        </span>
      ),
    },
  ];
}

export function getScheduledColumns(
  onAdjust: (item: IndividualScheduledBonusDeductionDto) => void
): VortexDataTableColumn<IndividualScheduledBonusDeductionDto>[] {
  return [
    {
      header: 'Empleado',
      accessor: (item: IndividualScheduledBonusDeductionDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{item.employeeFullName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">{item.employeeCode}</div>
        </div>
      ),
    },
    { header: 'Concepto', accessor: 'conceptName', className: 'text-[var(--vtx-textSecondary)]' },
    {
      header: 'Tipo',
      accessor: (item: IndividualScheduledBonusDeductionDto) => (
        <span className="px-2 py-0.5 rounded text-[10px] font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
          {item.conceptType}
        </span>
      ),
    },
    {
      header: 'Monto Total',
      align: 'right',
      accessor: (item: IndividualScheduledBonusDeductionDto) =>
        `$${item.totalOriginalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-medium text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Saldo Actual',
      align: 'right',
      accessor: (item: IndividualScheduledBonusDeductionDto) =>
        `$${item.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-bold text-[var(--vtx-textPrimary)]',
    },
    {
      header: 'Abono Period.',
      align: 'right',
      accessor: (item: IndividualScheduledBonusDeductionDto) =>
        `$${item.installmentAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Avance',
      align: 'center',
      accessor: (item: IndividualScheduledBonusDeductionDto) => `${item.installmentsApplied} / ${item.installmentsTotal}`,
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    { header: 'Frecuencia', align: 'center', accessor: 'frequency', className: 'text-[var(--vtx-textSecondary)]' },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (item: IndividualScheduledBonusDeductionDto) => (
        <span
          className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
            item.status === 'Active'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)]'
          }`}
        >
          {item.status}
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (item: IndividualScheduledBonusDeductionDto) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={(e) => {
            e?.stopPropagation();
            onAdjust(item);
          }}
        >
          Ajustar
        </VortexButton>
      ),
    },
  ];
}

export function getAdjustmentColumns(): VortexDataTableColumn<IndividualBonusDeductionAdjustmentDto>[] {
  return [
    {
      header: 'Fecha',
      accessor: (adj: IndividualBonusDeductionAdjustmentDto) => new Date(adj.authorizedAtUtc).toLocaleDateString(),
      className: 'text-[var(--vtx-textMuted)]',
    },
    { header: 'Periodo', accessor: 'periodCode', className: 'font-semibold text-[var(--vtx-textPrimary)]' },
    {
      header: 'Tipo Ajuste',
      accessor: (adj: IndividualBonusDeductionAdjustmentDto) => (
        <span className="px-2 py-0.5 rounded text-[11px] font-medium bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
          {adj.adjustmentType}
        </span>
      ),
    },
    {
      header: 'Monto Ajuste',
      align: 'right',
      accessor: (adj: IndividualBonusDeductionAdjustmentDto) =>
        `$${adj.adjustmentAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-bold text-[var(--vtx-textPrimary)]',
    },
    {
      header: 'Saldo Anterior',
      align: 'right',
      accessor: (adj: IndividualBonusDeductionAdjustmentDto) =>
        `$${adj.previousBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'text-[var(--vtx-textMuted)] font-mono',
    },
    {
      header: 'Nuevo Saldo',
      align: 'right',
      accessor: (adj: IndividualBonusDeductionAdjustmentDto) =>
        `$${adj.newBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-bold text-[var(--vtx-semanticOkText)] font-mono',
    },
    { header: 'Motivo / Justificación', accessor: 'reason', className: 'text-[var(--vtx-textSecondary)]' },
    { header: 'Autorizado Por', accessor: 'authorizedBy', className: 'text-[var(--vtx-textSecondary)]' },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (adj: IndividualBonusDeductionAdjustmentDto) => (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
          {adj.status}
        </span>
      ),
    },
  ];
}

export function getLayoutBatchColumns(
  onViewItems: (batchId: number) => void
): VortexDataTableColumn<PayrollConceptLayoutBatchDto>[] {
  return [
    { header: 'Folio Lote', accessor: 'batchFolio', className: 'font-semibold text-[var(--vtx-textPrimary)]' },
    { header: 'Periodo', accessor: 'periodCode', className: 'text-[var(--vtx-textSecondary)]' },
    { header: 'Archivo', accessor: 'fileName', className: 'text-[var(--vtx-textMuted)] truncate max-w-[180px]' },
    { header: 'Total Filas', align: 'center', accessor: 'totalRows', className: 'font-bold text-[var(--vtx-textPrimary)]' },
    { header: 'Válidas', align: 'center', accessor: 'validRows', className: 'text-[var(--vtx-semanticOkText)] font-bold' },
    { header: 'Con Error', align: 'center', accessor: 'errorRows', className: 'text-[var(--vtx-semanticCritText)] font-bold' },
    {
      header: 'Total Percepciones',
      align: 'right',
      accessor: (batch: PayrollConceptLayoutBatchDto) =>
        `$${batch.totalAmountPerceptions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'text-[var(--vtx-semanticOkText)] font-medium font-mono',
    },
    {
      header: 'Total Deducciones',
      align: 'right',
      accessor: (batch: PayrollConceptLayoutBatchDto) =>
        `$${batch.totalAmountDeductions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'text-[var(--vtx-semanticCritText)] font-medium font-mono',
    },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (batch: PayrollConceptLayoutBatchDto) => (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
          {batch.status}
        </span>
      ),
    },
    {
      header: 'Detalle',
      align: 'center',
      accessor: (batch: PayrollConceptLayoutBatchDto) => (
        <VortexButton variant="secondary" size="xs" onClick={() => onViewItems(batch.id)}>
          Ver Filas
        </VortexButton>
      ),
    },
  ];
}

export function getBatchItemColumns(): VortexDataTableColumn<PayrollConceptLayoutItemDto>[] {
  return [
    { header: 'Fila', accessor: 'rowNumber', className: 'font-bold text-[var(--vtx-textPrimary)]' },
    {
      header: 'Empleado',
      accessor: (item: PayrollConceptLayoutItemDto) => item.employeeFullName || item.employeeCode,
      className: 'text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Concepto',
      accessor: (item: PayrollConceptLayoutItemDto) => item.conceptName || item.conceptCode,
      className: 'text-[var(--vtx-textSecondary)]',
    },
    { header: 'Tipo', accessor: 'conceptType', className: 'text-[var(--vtx-textMuted)]' },
    {
      header: 'Monto',
      align: 'right',
      accessor: (item: PayrollConceptLayoutItemDto) => `$${item.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-medium font-mono text-[var(--vtx-textPrimary)]',
    },
    {
      header: 'Referencia',
      accessor: (item: PayrollConceptLayoutItemDto) => item.reference || '-',
      className: 'text-[var(--vtx-textMuted)]',
    },
    {
      header: 'Validación',
      align: 'center',
      accessor: (item: PayrollConceptLayoutItemDto) =>
        item.isValid ? (
          <span className="text-[var(--vtx-semanticOkText)] font-bold">Válido</span>
        ) : (
          <span className="text-[var(--vtx-semanticCritText)] font-bold">{item.errorMessage}</span>
        ),
    },
  ];
}
