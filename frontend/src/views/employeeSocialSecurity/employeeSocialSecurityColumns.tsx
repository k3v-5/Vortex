import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  EmployeeSocialSecurityProfileDto,
  SocialSecurityMovementDto,
  ImssMedicalDisabilityDto,
} from './employeeSocialSecurityTypes';

export * from './employeeSocialSecurityRetentionColumns';

export function getProfileColumns(): VortexDataTableColumn<EmployeeSocialSecurityProfileDto>[] {
  return [
    {
      id: 'employee',
      header: 'Colaborador',
      render: (p) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{p.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {p.employeeNumber} &bull; {p.jobPosition}
          </div>
        </div>
      ),
    },
    {
      id: 'nss',
      header: 'NSS (11 Dig)',
      render: (p) => <span className="font-mono font-medium text-[var(--vtx-textSecondary)]">{p.nss}</span>,
    },
    {
      id: 'curp',
      header: 'CURP / RFC',
      render: (p) => (
        <div className="font-mono text-xs text-[var(--vtx-textSecondary)]">
          <div>{p.curp}</div>
          <div className="text-[var(--vtx-textMuted)]">{p.rfc}</div>
        </div>
      ),
    },
    {
      id: 'employerRegistrationNumber',
      header: 'Reg. Patronal',
      render: (p) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{p.employerRegistrationNumber}</span>,
    },
    {
      id: 'dailySalary',
      header: 'Salario Diario',
      align: 'right',
      render: (p) => <span className="font-medium text-[var(--vtx-textPrimary)]">${p.dailySalary.toFixed(2)}</span>,
    },
    {
      id: 'integrationFactor',
      header: 'Factor',
      align: 'right',
      render: (p) => <span className="font-mono text-[var(--vtx-semanticCryoText)] font-semibold">{p.integrationFactor.toFixed(4)}</span>,
    },
    {
      id: 'baseContributionSalarySbc',
      header: 'SBC Diario',
      align: 'right',
      render: (p) => <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">${p.baseContributionSalarySbc.toFixed(2)}</span>,
    },
    {
      id: 'medicalClinicUmf',
      header: 'UMF',
      align: 'center',
      render: (p) => <span className="text-xs text-[var(--vtx-textSecondary)]">{p.medicalClinicUmf}</span>,
    },
    {
      id: 'credits',
      header: 'Créditos',
      align: 'center',
      render: (p) => (
        <div className="flex items-center justify-center gap-1">
          {p.hasInfonavitCredit && (
            <span className="inline-block px-1.5 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
              INFONAVIT
            </span>
          )}
          {p.hasFonacotCredit && (
            <span className="inline-block px-1.5 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
              FONACOT
            </span>
          )}
          {!p.hasInfonavitCredit && !p.hasFonacotCredit && (
            <span className="text-[var(--vtx-textMuted)] text-xs">Sin crédito</span>
          )}
        </div>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: () => <VortexStatusBadge status="ACTIVE" labelOverride="Activo" />,
    },
  ];
}

export function getMovementColumns(handleTransmitIdse: (id: number) => void): VortexDataTableColumn<SocialSecurityMovementDto>[] {
  return [
    {
      id: 'movementFolio',
      header: 'Folio',
      render: (m) => <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{m.movementFolio}</span>,
    },
    {
      id: 'employee',
      header: 'Colaborador',
      render: (m) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{m.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">NSS: {m.nss}</div>
        </div>
      ),
    },
    {
      id: 'movementType',
      header: 'Tipo Movimiento',
      render: (m) => (
        <span className="font-medium text-[var(--vtx-textSecondary)]">
          {m.movementType === 1 || m.movementType === 'AltaReingreso'
            ? '08 - Alta / Reingreso'
            : m.movementType === 2 || m.movementType === 'BajaDefinitiva'
            ? '02 - Baja Definitiva'
            : '07 - Modificación SBC'}
        </span>
      ),
    },
    {
      id: 'movementDateUtc',
      header: 'Fecha Efectiva',
      render: (m) => <span className="text-[var(--vtx-textSecondary)]">{m.movementDateUtc.substring(0, 10)}</span>,
    },
    {
      id: 'previousBaseContributionSalarySbc',
      header: 'SBC Anterior',
      align: 'right',
      render: (m) => <span className="font-mono text-[var(--vtx-textMuted)]">${m.previousBaseContributionSalarySbc.toFixed(2)}</span>,
    },
    {
      id: 'newBaseContributionSalarySbc',
      header: 'Nuevo SBC',
      align: 'right',
      render: (m) => <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">${m.newBaseContributionSalarySbc.toFixed(2)}</span>,
    },
    {
      id: 'idseBatchLotFolio',
      header: 'Lote IDSE',
      render: (m) => (
        <div className="font-mono text-xs text-[var(--vtx-textSecondary)]">
          {m.idseBatchLotFolio ? (
            <div>
              <div className="font-semibold text-[var(--vtx-textPrimary)]">{m.idseBatchLotFolio}</div>
              <div className="text-[10px] text-[var(--vtx-textMuted)] truncate max-w-[120px]">
                {m.idseAcknowledgmentReceiptHash}
              </div>
            </div>
          ) : (
            <span className="text-[var(--vtx-textMuted)] italic">Sin lote asignado</span>
          )}
        </div>
      ),
    },
    {
      id: 'transmissionStatus',
      header: 'Estatus',
      align: 'center',
      render: (m) =>
        m.transmissionStatus === 3 || m.transmissionStatus === 'AceptadoImss' ? (
          <VortexStatusBadge status="ACTIVE" labelOverride="Aceptado IMSS" />
        ) : (
          <VortexStatusBadge status="PENDING" labelOverride="Pendiente IDSE" />
        ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (m) =>
        (m.transmissionStatus === 1 || m.transmissionStatus === 'PendienteEnvio') ? (
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => handleTransmitIdse(m.id)}
          >
            Transmitir IDSE
          </VortexButton>
        ) : null,
    },
  ];
}

export function getDisabilityColumns(): VortexDataTableColumn<ImssMedicalDisabilityDto>[] {
  return [
    {
      id: 'certificateFolio',
      header: 'Folio Certificado',
      render: (d) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{d.certificateFolio}</span>,
    },
    {
      id: 'employee',
      header: 'Colaborador',
      render: (d) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{d.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">NSS: {d.nss}</div>
        </div>
      ),
    },
    {
      id: 'disabilityBranch',
      header: 'Rama Incapacidad',
      render: (d) =>
        d.disabilityBranch === 1 || d.disabilityBranch === 'RiesgoDeTrabajoRT' ? (
          <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
            Riesgo Trabajo (RT)
          </span>
        ) : d.disabilityBranch === 2 || d.disabilityBranch === 'EnfermedadGeneralEG' ? (
          <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">
            Enfermedad General (EG)
          </span>
        ) : (
          <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
            Maternidad / Trayecto
          </span>
        ),
    },
    {
      id: 'authorizedDaysCount',
      header: 'Días Aut.',
      align: 'center',
      render: (d) => <span className="font-bold text-[var(--vtx-textPrimary)]">{d.authorizedDaysCount} d</span>,
    },
    {
      id: 'period',
      header: 'Periodo (Inicio • Fin)',
      render: (d) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">
          {d.startDateUtc.substring(0, 10)} al {d.endDateUtc.substring(0, 10)}
        </span>
      ),
    },
    {
      id: 'subsidizedPercentageByImss',
      header: '% Subsidio IMSS',
      align: 'right',
      render: (d) => <span className="font-bold text-[var(--vtx-textPrimary)]">{d.subsidizedPercentageByImss}%</span>,
    },
    {
      id: 'companySubsidizesFirstThreeDays',
      header: 'Absorción Patrón',
      align: 'right',
      render: (d) => (
        <span className="text-xs">
          {d.companySubsidizesFirstThreeDays ? (
            <span className="font-semibold text-[var(--vtx-semanticOkText)]">100% Absorbe Patrón</span>
          ) : (
            <span className="text-[var(--vtx-textMuted)]">Sin subsidio patronal</span>
          )}
        </span>
      ),
    },
    {
      id: 'doctor',
      header: 'Médico & UMF',
      render: (d) => (
        <div className="text-xs text-[var(--vtx-textSecondary)]">
          <div>{d.attendingDoctorName}</div>
          <div className="text-[var(--vtx-textMuted)]">{d.medicalClinicUmf}</div>
        </div>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (d) => <VortexStatusBadge status="ACTIVE" labelOverride={d.status || 'Activo'} />,
    },
  ];
}
