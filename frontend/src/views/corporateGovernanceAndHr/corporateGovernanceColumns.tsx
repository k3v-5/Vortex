import { VortexDataTableColumn, VortexStatusBadge } from '../../components/vortex';
import {
  CorporateShareholderDto,
  CompanyParameterSettingDto,
  OperatingBaseParameterDto,
  CorporateJobPositionDto,
  PersonnelChecklistItemDto,
} from '../../types/modular-engine';

export function getShareholdersColumns(tokens: any): VortexDataTableColumn<CorporateShareholderDto>[] {
  return [
    {
      header: 'Accionista / Razón Social',
      render: (s) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {s.fullName}
        </span>
      ),
    },
    {
      header: 'RFC',
      render: (s) => (
        <span className="font-mono text-xs" style={{ color: tokens.textPrimary }}>
          {s.rfc}
        </span>
      ),
    },
    {
      header: 'C.P.',
      render: (s) => s.postalCode,
    },
    {
      header: 'Nacionalidad',
      render: (s) => s.nationality,
    },
    {
      header: '% Accionario',
      align: 'right',
      render: (s) => (
        <span className="font-semibold" style={{ color: tokens.accentPrimary }}>
          {s.shareholdingPercentage.toFixed(2)}%
        </span>
      ),
    },
    {
      header: 'No. Acciones',
      align: 'right',
      render: (s) => (
        <span className="font-mono">{s.sharesCount.toLocaleString()}</span>
      ),
    },
    {
      header: 'Cargo en Consejo',
      align: 'center',
      render: (s) => (
        <span
          className="inline-block px-2 py-0.5 text-xs rounded border"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textPrimary,
          }}
        >
          {s.boardRole}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (s) => (
        <VortexStatusBadge status={s.status === 'ACTIVO' ? 'OK' : 'CRIT'} labelOverride={s.status} />
      ),
    },
  ];
}

export function getCompanyParametersColumns(tokens: any): VortexDataTableColumn<CompanyParameterSettingDto>[] {
  return [
    {
      header: 'Clave',
      render: (p) => (
        <span className="font-mono font-bold text-xs" style={{ color: tokens.textPrimary }}>
          {p.parameterKey}
        </span>
      ),
    },
    {
      header: 'Parámetro',
      render: (p) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {p.parameterName}
        </span>
      ),
    },
    {
      header: 'Valor Configurado',
      render: (p) => (
        <span className="font-mono font-semibold" style={{ color: tokens.accentPrimary }}>
          {p.parameterValue}
        </span>
      ),
    },
    {
      header: 'Categoría',
      render: (p) => (
        <span
          className="px-2 py-0.5 rounded text-xs border"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textPrimary,
          }}
        >
          {p.category}
        </span>
      ),
    },
    {
      header: 'Tipo',
      render: (p) => <span className="text-xs" style={{ color: tokens.textMuted }}>{p.dataType}</span>,
    },
    {
      header: 'Editable',
      render: (p) =>
        p.isEditable ? (
          <span className="font-semibold text-xs" style={{ color: tokens.semanticOkText }}>Sí</span>
        ) : (
          <span className="font-semibold text-xs" style={{ color: tokens.semanticWarnText }}>Bloqueado</span>
        ),
    },
    {
      header: 'Descripción',
      render: (p) => (
        <span className="text-xs max-w-xs truncate block" style={{ color: tokens.textMuted }}>
          {p.description}
        </span>
      ),
    },
  ];
}

export function getBaseParametersColumns(tokens: any): VortexDataTableColumn<OperatingBaseParameterDto>[] {
  return [
    {
      header: 'Base',
      render: (bp) => (
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>
          {bp.baseName}
        </span>
      ),
    },
    {
      header: 'Clave',
      render: (bp) => (
        <span className="font-mono font-bold text-xs" style={{ color: tokens.textPrimary }}>
          {bp.parameterKey}
        </span>
      ),
    },
    {
      header: 'Nombre Parámetro',
      render: (bp) => bp.parameterName,
    },
    {
      header: 'Valor',
      render: (bp) => (
        <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
          {bp.parameterValue}
        </span>
      ),
    },
    {
      header: 'Descripción',
      render: (bp) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {bp.description}
        </span>
      ),
    },
  ];
}

export function getJobPositionsColumns(tokens: any): VortexDataTableColumn<CorporateJobPositionDto>[] {
  return [
    {
      header: 'Código',
      render: (pos) => (
        <span className="font-mono font-bold text-xs" style={{ color: tokens.textPrimary }}>
          {pos.code}
        </span>
      ),
    },
    {
      header: 'Título del Puesto',
      render: (pos) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {pos.title}
        </span>
      ),
    },
    {
      header: 'Departamento',
      render: (pos) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {pos.departmentName}
        </span>
      ),
    },
    {
      header: 'Categoría',
      align: 'center',
      render: (pos) => (
        <span
          className="px-2 py-0.5 rounded text-xs border"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textPrimary,
          }}
        >
          {pos.workerCategory}
        </span>
      ),
    },
    {
      header: 'Riesgo IMSS',
      align: 'center',
      render: (pos) => <span className="text-xs font-mono">{pos.riskLevel}</span>,
    },
    {
      header: 'Rango Salarial',
      align: 'right',
      render: (pos) => (
        <span className="font-mono text-xs font-semibold">
          ${pos.minSalaryMxn.toLocaleString()} - ${pos.maxSalaryMxn.toLocaleString()} MXN
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (pos) => (
        <VortexStatusBadge status={pos.status === 'ACTIVO' ? 'OK' : 'CRIT'} labelOverride={pos.status} />
      ),
    },
  ];
}

export function getChecklistItemsColumns(tokens: any): VortexDataTableColumn<PersonnelChecklistItemDto>[] {
  return [
    {
      header: 'Código',
      render: (it) => (
        <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
          {it.itemCode}
        </span>
      ),
    },
    {
      header: 'Descripción Requisito',
      render: (it) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {it.itemDescription}
        </span>
      ),
    },
    {
      header: 'Tipo Documental',
      render: (it) => it.documentType,
    },
    {
      header: 'Obligatorio',
      align: 'center',
      render: (it) => (it.isMandatory ? 'Sí' : 'Opcional'),
    },
    {
      header: 'Requiere Adjunto',
      align: 'center',
      render: (it) => (it.requiresFileAttachment ? 'Sí' : 'No'),
    },
    {
      header: 'Valida Vigencia',
      align: 'center',
      render: (it) => (it.expiryValidationRequired ? 'Sí' : 'No'),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (it) => (
        <VortexStatusBadge status={it.status === 'ACTIVO' ? 'OK' : 'CRIT'} labelOverride={it.status} />
      ),
    },
  ];
}
