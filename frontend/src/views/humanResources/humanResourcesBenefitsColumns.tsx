import {
  VortexButton,
  VortexStatusBadge
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  EmployeeMedicalDisabilityResponseDto,
  AnnualBonusResponseDto,
  ProfitSharingDistributionResponseDto
} from './humanResourcesTypes';

export function getDisabilityColumns(
  handleValidateDisability: (disabilityId: number, action: 'VALIDAR' | 'RECHAZAR') => void
): VortexDataTableColumn<EmployeeMedicalDisabilityResponseDto>[] {
  return [
    {
      key: 'folio',
      header: 'Folio Certificado IMSS',
      render: (d: EmployeeMedicalDisabilityResponseDto) => <span className="font-semibold text-[var(--vtx-textPrimary)] font-mono">{d.imssCertificateFolio}</span>,
    },
    {
      key: 'employee',
      header: 'Colaborador / NSS',
      render: (d: EmployeeMedicalDisabilityResponseDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{d.employeeFullName}</div>
          <div className="text-xs font-mono text-[var(--vtx-textMuted)]">NSS: {d.nssNumber}</div>
        </div>
      ),
    },
    {
      key: 'type',
      header: 'Rama Incapacidad',
      render: (d: EmployeeMedicalDisabilityResponseDto) => (
        <VortexStatusBadge
          status={d.disabilityType === 'RiesgoTrabajo' ? 'INACTIVO' : d.disabilityType === 'Maternidad' ? 'INFO' : 'WARN'}
          labelOverride={d.disabilityType}
        />
      ),
    },
    {
      key: 'validity',
      header: 'Vigencia Certificado',
      render: (d: EmployeeMedicalDisabilityResponseDto) => (
        <span className="text-[var(--vtx-textSecondary)] text-xs">
          {new Date(d.startDateUtc).toLocaleDateString()} al {new Date(d.endDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      key: 'days',
      header: 'Días Autorizados',
      align: 'center',
      render: (d: EmployeeMedicalDisabilityResponseDto) => <span className="font-bold text-[var(--vtx-textPrimary)]">{d.daysAuthorized} días</span>,
    },
    {
      key: 'subsidy',
      header: '% Subsidio',
      align: 'center',
      render: (d: EmployeeMedicalDisabilityResponseDto) => <span className="font-semibold text-[var(--vtx-semanticOkText)]">{d.subsidizedPercentage}%</span>,
    },
    {
      key: 'diagnostic',
      header: 'Diagnóstico Médico',
      render: (d: EmployeeMedicalDisabilityResponseDto) => (
        <span className="text-[var(--vtx-textSecondary)] text-xs max-w-xs truncate block" title={d.medicalDiagnostic}>
          {d.medicalDiagnostic}
        </span>
      ),
    },
    {
      key: 'clinic',
      header: 'Unidad Médica',
      render: (d: EmployeeMedicalDisabilityResponseDto) => <span className="text-[var(--vtx-textSecondary)] text-xs">{d.clinicOrHospital}</span>,
    },
    {
      key: 'status',
      header: 'Estatus IDSE',
      align: 'center',
      render: (d: EmployeeMedicalDisabilityResponseDto) => (
        <VortexStatusBadge
          status={d.status === 'ValidadaIMSS' ? 'ACTIVO' : d.status === 'Rechazada' ? 'INACTIVO' : 'WARN'}
          labelOverride={d.status}
        />
      ),
    },
    {
      key: 'validation',
      header: 'Validación',
      align: 'center',
      render: (d: EmployeeMedicalDisabilityResponseDto) => (
        d.status === 'Registrada' ? (
          <VortexButton
            size="sm"
            variant="primary"
            onClick={() => handleValidateDisability(d.id, 'VALIDAR')}
          >
            Cotejar IMSS
          </VortexButton>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">Verificada</span>
        )
      ),
    },
  ];
}

export function getBonusColumns(
  handleDisburseBonus: (bonusId: number) => void
): VortexDataTableColumn<AnnualBonusResponseDto>[] {
  return [
    {
      key: 'employee',
      header: 'Empleado',
      render: (b: AnnualBonusResponseDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{b.employeeFullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{b.employeeNumber}</div>
        </div>
      ),
    },
    {
      key: 'daysWorked',
      header: 'Días Trabajados',
      align: 'center',
      render: (b: AnnualBonusResponseDto) => <span className="font-medium">{b.daysWorkedInYear} / 365</span>,
    },
    {
      key: 'salary',
      header: 'Salario Base',
      align: 'right',
      render: (b: AnnualBonusResponseDto) => <span>${b.dailyBaseSalary?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'entitledDays',
      header: 'Días Prestación',
      align: 'center',
      render: (b: AnnualBonusResponseDto) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{b.entitledBonusDays} días</span>,
    },
    {
      key: 'gross',
      header: 'Monto Bruto',
      align: 'right',
      render: (b: AnnualBonusResponseDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">${b.grossBonusAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'exempt',
      header: 'Exento (30 UMAs)',
      align: 'right',
      render: (b: AnnualBonusResponseDto) => <span className="text-[var(--vtx-textSecondary)]">${b.exemptBonusAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'taxable',
      header: 'Gravado',
      align: 'right',
      render: (b: AnnualBonusResponseDto) => <span className="text-[var(--vtx-textSecondary)]">${b.taxableBonusAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'isr',
      header: 'Retención ISR',
      align: 'right',
      render: (b: AnnualBonusResponseDto) => <span className="text-[var(--vtx-semanticCritText)] font-medium">-${b.isrWithholdingAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'net',
      header: 'Neto a Pagar',
      align: 'right',
      render: (b: AnnualBonusResponseDto) => <span className="font-bold text-[var(--vtx-semanticOkText)]">${b.netBonusAmountToPay?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (b: AnnualBonusResponseDto) => (
        <VortexStatusBadge
          status={b.status === 'DISPERSADO' ? 'ACTIVO' : 'WARN'}
          labelOverride={b.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Dispersión',
      align: 'center',
      render: (b: AnnualBonusResponseDto) => (
        b.status === 'CALCULADO' ? (
          <VortexButton
            size="sm"
            variant="success"
            onClick={() => handleDisburseBonus(b.id)}
          >
            Dispersar SPEI
          </VortexButton>
        ) : (
          <span className="text-xs font-mono text-[var(--vtx-textMuted)]">{b.bankDisbursementReference}</span>
        )
      ),
    },
  ];
}

export function getPtuColumns(
  handleDisbursePtu: (ptuId: number) => void
): VortexDataTableColumn<ProfitSharingDistributionResponseDto>[] {
  return [
    {
      key: 'employee',
      header: 'Empleado',
      render: (p: ProfitSharingDistributionResponseDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{p.employeeFullName}</span>,
    },
    {
      key: 'daysWorked',
      header: 'Días Devengados',
      align: 'center',
      render: (p: ProfitSharingDistributionResponseDto) => <span className="font-medium">{p.daysWorkedInYear} días</span>,
    },
    {
      key: 'annualWages',
      header: 'Salario Anual',
      align: 'right',
      render: (p: ProfitSharingDistributionResponseDto) => <span>${p.annualWagesEarned?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'amountDays',
      header: 'Factor Días (50%)',
      align: 'right',
      render: (p: ProfitSharingDistributionResponseDto) => <span className="text-[var(--vtx-textSecondary)]">${p.amountByDaysWorked?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'amountWages',
      header: 'Factor Salario (50%)',
      align: 'right',
      render: (p: ProfitSharingDistributionResponseDto) => <span className="text-[var(--vtx-textSecondary)]">${p.amountByWagesEarned?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'gross',
      header: 'Bruto PTU',
      align: 'right',
      render: (p: ProfitSharingDistributionResponseDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">${p.totalPtuGrossAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'exempt',
      header: 'Exento (15 UMAs)',
      align: 'right',
      render: (p: ProfitSharingDistributionResponseDto) => <span className="text-[var(--vtx-textSecondary)]">${p.exemptPtuAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'isr',
      header: 'Retención ISR',
      align: 'right',
      render: (p: ProfitSharingDistributionResponseDto) => <span className="text-[var(--vtx-semanticCritText)] font-medium">-${p.isrWithholdingAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'net',
      header: 'Neto PTU',
      align: 'right',
      render: (p: ProfitSharingDistributionResponseDto) => <span className="font-bold text-[var(--vtx-semanticWarnText)]">${p.netPtuAmountToPay?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (p: ProfitSharingDistributionResponseDto) => (
        <VortexStatusBadge
          status={p.status === 'DISPERSADO' ? 'ACTIVO' : 'WARN'}
          labelOverride={p.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Dispersión',
      align: 'center',
      render: (p: ProfitSharingDistributionResponseDto) => (
        p.status === 'CALCULADO' ? (
          <VortexButton
            size="sm"
            variant="primary"
            onClick={() => handleDisbursePtu(p.id)}
          >
            Dispersar PTU
          </VortexButton>
        ) : (
          <span className="text-xs font-mono text-[var(--vtx-textMuted)]">{p.bankDisbursementReference}</span>
        )
      ),
    },
  ];
}
