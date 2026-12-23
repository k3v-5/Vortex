import { Truck, ShieldCheck, Calendar, Eye } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  EmployeeSummary,
  LicenseExpiryAlert,
  EmployeeIncidentData,
} from '../../types/modular-engine';

interface ColumnTokens {
  tokens: any;
  onCheckEligibility: (id: number) => void;
  onOpenIncidentModal: (id: number, name: string) => void;
  onViewDetails: (id: number) => void;
}

export function getEmployeeColumns({
  tokens,
  onCheckEligibility,
  onOpenIncidentModal,
  onViewDetails,
}: ColumnTokens): VortexDataTableColumn<EmployeeSummary>[] {
  return [
    {
      key: 'employeeNumber',
      header: 'No. Empleado',
      className: 'font-mono font-semibold',
    },
    {
      key: 'fullName',
      header: 'Nombre Completo',
      render: (emp) => (
        <div>
          <div className="font-semibold">{emp.fullName}</div>
          {emp.isDriver && (
            <span
              className="inline-flex items-center gap-1 text-[10px] font-mono font-bold px-2 py-0.5 rounded-[4px] mt-0.5"
              style={{
                backgroundColor: tokens.semanticCryoBg,
                color: tokens.semanticCryoText,
                border: `1px solid ${tokens.semanticCryoBorder}`,
              }}
            >
              <Truck className="w-3 h-3" /> Operador de Flete
            </span>
          )}
        </div>
      ),
    },
    {
      key: 'jobTitle',
      header: 'Puesto y Depto.',
      render: (emp) => (
        <div>
          <div>{emp.jobTitle}</div>
          <div className="text-[11px]" style={{ color: tokens.textMuted }}>
            {emp.department}
          </div>
        </div>
      ),
    },
    {
      key: 'rfc',
      header: 'RFC y CURP',
      render: (emp) => (
        <div className="font-mono text-[11px]">
          <div>{emp.rfc}</div>
          <div style={{ color: tokens.textMuted }}>{emp.curp}</div>
        </div>
      ),
    },
    {
      key: 'licenseNumber',
      header: 'Licencia SICT',
      render: (emp) =>
        emp.isDriver && emp.licenseNumber ? (
          <div>
            <span className="font-mono text-xs font-semibold">{emp.licenseNumber}</span>
            <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
              {emp.licenseType || 'Federal'}
            </span>
          </div>
        ) : (
          <span className="text-xs italic" style={{ color: tokens.textMuted }}>
            N/D
          </span>
        ),
    },
    {
      key: 'validity',
      header: 'Vigencia',
      render: (emp) => {
        if (!emp.isDriver || !emp.licenseExpiryDate) {
          return <span className="text-xs" style={{ color: tokens.textMuted }}>—</span>;
        }
        const isExpired = emp.daysUntilExpiry < 0;
        const isCritical = emp.daysUntilExpiry >= 0 && emp.daysUntilExpiry <= 30;
        const isWarning = emp.daysUntilExpiry > 30 && emp.daysUntilExpiry <= 60;
        return (
          <div>
            <div className="text-xs font-mono">
              {new Date(emp.licenseExpiryDate).toLocaleDateString()}
            </div>
            <span
              className="inline-block px-1.5 py-0.5 rounded text-[10px] font-bold mt-0.5"
              style={{
                backgroundColor: isExpired
                  ? tokens.semanticCritBg
                  : isCritical
                  ? tokens.semanticWarnBg
                  : isWarning
                  ? tokens.semanticCryoBg
                  : tokens.semanticOkBg,
                color: isExpired
                  ? tokens.semanticCritText
                  : isCritical
                  ? tokens.semanticWarnText
                  : isWarning
                  ? tokens.semanticCryoText
                  : tokens.semanticOkText,
                border: `1px solid ${
                  isExpired
                    ? tokens.semanticCritBorder
                    : isCritical
                    ? tokens.semanticWarnBorder
                    : isWarning
                    ? tokens.semanticCryoBorder
                    : tokens.semanticOkBorder
                }`,
              }}
            >
              {isExpired ? 'VENCIDA' : `${emp.daysUntilExpiry}d restantes`}
            </span>
          </div>
        );
      },
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (emp) => (
        <VortexStatusBadge
          status={emp.status === 'ACTIVO' ? 'ACTIVE' : 'REJECTED'}
          labelOverride={emp.status === 'ACTIVO' ? 'Activo' : 'Inactivo'}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (emp) => (
        <div className="flex items-center justify-end gap-1.5">
          {emp.isDriver && (
            <VortexButton
              variant="ghost"
              size="sm"
              icon={ShieldCheck}
              onClick={() => onCheckEligibility(emp.id)}
              title="Validar Elegibilidad de Despacho"
            >
              Validar
            </VortexButton>
          )}
          <VortexButton
            variant="ghost"
            size="sm"
            icon={Calendar}
            onClick={() => onOpenIncidentModal(emp.id, emp.fullName)}
            title="Registrar Incidencia o Deducción Operativa"
          >
            Incidencia
          </VortexButton>
          <VortexButton
            variant="ghost"
            size="sm"
            icon={Eye}
            onClick={() => onViewDetails(emp.id)}
            title="Ver Expediente Integral del Empleado"
          >
            Expediente
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getLicenseAlertColumns(
  tokens: any,
  onCheckEligibility: (id: number) => void
): VortexDataTableColumn<LicenseExpiryAlert>[] {
  return [
    {
      key: 'fullName',
      header: 'Operador',
      render: (alert) => (
        <div>
          <div className="font-semibold">{alert.fullName}</div>
          <div className="text-[11px] font-mono" style={{ color: tokens.textMuted }}>
            ID: {alert.employeeNumber}
          </div>
        </div>
      ),
    },
    {
      key: 'licenseNumber',
      header: 'No. Licencia',
      className: 'font-mono font-semibold',
      render: (alert) => alert.licenseNumber || '—',
    },
    {
      key: 'licenseType',
      header: 'Categoría',
      className: 'font-mono',
      render: (alert) => alert.licenseType || 'Federal',
    },
    {
      key: 'licenseExpiryDate',
      header: 'Vencimiento Licencia',
      className: 'font-mono',
      render: (alert) =>
        alert.licenseExpiryDate
          ? new Date(alert.licenseExpiryDate).toLocaleDateString()
          : 'Sin registro',
    },
    {
      key: 'medicalCertificateExpiry',
      header: 'Examen Médico SICT',
      className: 'font-mono',
      render: (alert) =>
        alert.medicalCertificateExpiry
          ? new Date(alert.medicalCertificateExpiry).toLocaleDateString()
          : 'Sin registro',
    },
    {
      key: 'daysUntilExpiry',
      header: 'Días Restantes',
      align: 'center',
      className: 'font-bold font-mono',
      render: (alert) => (
        <span
          className="px-2 py-0.5 rounded text-[11px]"
          style={{
            backgroundColor:
              alert.daysUntilExpiry < 0
                ? tokens.semanticCritBg
                : alert.daysUntilExpiry <= 30
                ? tokens.semanticWarnBg
                : tokens.semanticCryoBg,
            color:
              alert.daysUntilExpiry < 0
                ? tokens.semanticCritText
                : alert.daysUntilExpiry <= 30
                ? tokens.semanticWarnText
                : tokens.semanticCryoText,
          }}
        >
          {alert.daysUntilExpiry < 0
            ? `${alert.daysUntilExpiry}d`
            : `+${alert.daysUntilExpiry}d`}
        </span>
      ),
    },
    {
      key: 'severity',
      header: 'Nivel de Riesgo',
      align: 'center',
      render: (alert) => (
        <VortexStatusBadge
          status={
            alert.severity === 'CRITICO_VENCIDO'
              ? 'REJECTED'
              : alert.severity === 'ALERTA_30_DIAS'
              ? 'ALERT'
              : 'PENDING'
          }
          labelOverride={alert.severity}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Validación Despacho',
      align: 'right',
      render: (alert) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onCheckEligibility(alert.employeeId)}
        >
          Validar Despacho
        </VortexButton>
      ),
    },
  ];
}

export function getIncidentColumns(tokens: any): VortexDataTableColumn<EmployeeIncidentData>[] {
  return [
    {
      key: 'incidentType',
      header: 'Tipo',
      className: 'font-semibold font-mono',
    },
    {
      key: 'dates',
      header: 'Rango de Fechas',
      className: 'font-mono',
      render: (inc) => (
        <>
          {new Date(inc.startDate).toLocaleDateString()} al{' '}
          {new Date(inc.endDate).toLocaleDateString()}
        </>
      ),
    },
    {
      key: 'daysCount',
      header: 'Días',
      align: 'center',
      className: 'font-mono',
    },
    {
      key: 'deductionOrBonusAmount',
      header: 'Ajuste (+/-)',
      className: 'font-mono',
      render: (inc) =>
        inc.deductionOrBonusAmount > 0 ? (
          <span style={{ color: tokens.semanticCritText }}>
            -${inc.deductionOrBonusAmount}
          </span>
        ) : (
          <span style={{ color: tokens.semanticOkText }}>+$0</span>
        ),
    },
    {
      key: 'comments',
      header: 'Comentarios',
      className: 'text-[11px]',
      render: (inc) => <span style={{ color: tokens.textSecondary }}>{inc.comments}</span>,
    },
  ];
}
