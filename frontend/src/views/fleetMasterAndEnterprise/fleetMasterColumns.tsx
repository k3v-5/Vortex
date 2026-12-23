import { Eye, ShieldCheck } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import { UnitSummary, InsuranceAlert } from '../../types/modular-engine';

export interface UnitsColumnsCallbacks {
  onViewDetails: (id: number) => void;
  onValidateReadiness: (id: number) => void;
}

export function getUnitsColumns(callbacks: UnitsColumnsCallbacks): VortexDataTableColumn<UnitSummary>[] {
  return [
    {
      key: 'economicNumber',
      header: 'No. Económico',
      render: (unit) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          {unit.economicNumber}
        </span>
      ),
    },
    {
      key: 'plates',
      header: 'Placas / Serie VIN',
      render: (unit) => (
        <div>
          <span className="font-mono text-[11px] px-1.5 py-0.5 rounded border inline-block bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)] text-[var(--vtx-textPrimary)]">
            {unit.plate}
          </span>
          <span className="block text-[10px] font-mono mt-0.5 text-[var(--vtx-textMuted)]">
            {unit.vin}
          </span>
        </div>
      ),
    },
    {
      key: 'brand',
      header: 'Marca y Modelo',
      render: (unit) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {unit.brand} <span className="text-[var(--vtx-textMuted)]">({unit.modelYear})</span>
        </span>
      ),
    },
    {
      key: 'unitType',
      header: 'Tipo de Unidad',
      render: (unit) => (
        <span className="text-[10px] font-medium px-2 py-0.5 rounded inline-block bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
          {unit.unitType}
        </span>
      ),
    },
    {
      key: 'civilInsurance',
      header: 'Seguro Resp. Civil',
      render: (unit) => (
        <div className="text-xs">
          <span className="font-medium text-[var(--vtx-textPrimary)]">{unit.civilInsuranceCompany || 'No Registrado'}</span>
          <span className="block text-[11px] font-mono text-[var(--vtx-textMuted)]">
            {unit.civilPolicyNumber || 'Sin Póliza'}
          </span>
        </div>
      ),
    },
    {
      key: 'daysUntilCivil',
      header: 'Vigencia Póliza',
      render: (unit) => {
        const isExp = unit.daysUntilCivilInsuranceExpiry <= 0;
        const isCrit = unit.daysUntilCivilInsuranceExpiry <= 15;
        const isWarn = unit.daysUntilCivilInsuranceExpiry <= 30;

        return (
          <span className="text-xs font-semibold">
            {isExp ? (
              <span className="text-[var(--vtx-semanticCritText)] font-bold">Vencida</span>
            ) : isCrit ? (
              <span className="text-[var(--vtx-semanticWarnText)] font-bold">{unit.daysUntilCivilInsuranceExpiry} días</span>
            ) : isWarn ? (
              <span className="text-[var(--vtx-semanticWarnText)]">{unit.daysUntilCivilInsuranceExpiry} días</span>
            ) : (
              <span className="text-[var(--vtx-semanticOkText)] font-normal">{unit.daysUntilCivilInsuranceExpiry} días</span>
            )}
          </span>
        );
      },
    },
    {
      key: 'odometer',
      header: 'Odómetro',
      align: 'right',
      render: (unit) => (
        <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
          {unit.currentOdometerKm.toLocaleString('es-MX')} km
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (unit) => (
        <VortexStatusBadge
          status={
            unit.status === 'DISPONIBLE'
              ? 'ACTIVE'
              : unit.status === 'EN_RUTA'
              ? 'IN_TRANSIT'
              : unit.status === 'TALLER'
              ? 'WARNING'
              : 'REJECTED'
          }
          labelOverride={
            unit.status === 'DISPONIBLE'
              ? 'Disponible'
              : unit.status === 'EN_RUTA'
              ? 'En Ruta'
              : unit.status === 'TALLER'
              ? 'Mantenimiento'
              : 'Baja'
          }
          size="sm"
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (unit) => (
        <div className="flex items-center justify-end gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => callbacks.onViewDetails(unit.id)}
            icon={Eye}
            aria-label={`Ver expediente de ${unit.economicNumber}`}
          >
            Expediente
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => callbacks.onValidateReadiness(unit.id)}
            icon={ShieldCheck}
            aria-label={`Validar despacho de ${unit.economicNumber}`}
          >
            Aptitud
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getInsuranceColumns(): VortexDataTableColumn<InsuranceAlert>[] {
  return [
    {
      key: 'economicNumber',
      header: 'No. Económico',
      render: (alert) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          {alert.economicNumber}
        </span>
      ),
    },
    {
      key: 'plate',
      header: 'Placas',
      render: (alert) => (
        <span className="font-mono text-xs text-[var(--vtx-textMuted)]">
          {alert.plate}
        </span>
      ),
    },
    {
      key: 'insuranceType',
      header: 'Ramo / Tipo Póliza',
      render: (alert) => (
        <span className="font-medium text-[var(--vtx-textSecondary)]">
          {alert.insuranceType}
        </span>
      ),
    },
    {
      key: 'policyOrPermitNumber',
      header: 'No. Póliza / Permiso',
      render: (alert) => (
        <span className="font-mono text-xs text-[var(--vtx-textMuted)]">
          {alert.policyOrPermitNumber}
        </span>
      ),
    },
    {
      key: 'expiryDate',
      header: 'Fecha de Vencimiento',
      render: (alert) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {alert.expiryDate ? new Date(alert.expiryDate).toLocaleDateString('es-MX') : 'N/A'}
        </span>
      ),
    },
    {
      key: 'daysUntilExpiry',
      header: 'Días Restantes',
      render: (alert) => (
        <span className="font-semibold">
          {alert.daysUntilExpiry < 0 ? (
            <span className="text-[var(--vtx-semanticCritText)]">
              Vencida hace {Math.abs(alert.daysUntilExpiry)} días
            </span>
          ) : (
            <span className={alert.daysUntilExpiry <= 15 ? 'text-[var(--vtx-semanticWarnText)]' : 'text-[var(--vtx-textPrimary)]'}>
              {alert.daysUntilExpiry} días
            </span>
          )}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Semáforo Legal',
      align: 'center',
      render: (alert) => (
        <VortexStatusBadge
          status={
            alert.severity === 'CRITICO_VENCIDO'
              ? 'CRITICAL'
              : alert.severity === 'ALERTA_15_DIAS'
              ? 'WARNING'
              : alert.severity === 'PRECAUCION_30_DIAS'
              ? 'INFO'
              : 'COMPLETED'
          }
          labelOverride={
            alert.severity === 'CRITICO_VENCIDO'
              ? 'Vencida'
              : alert.severity === 'ALERTA_15_DIAS'
              ? 'Crítica ≤ 15D'
              : alert.severity === 'PRECAUCION_30_DIAS'
              ? 'Alerta ≤ 30D'
              : 'Vigente'
          }
          size="sm"
        />
      ),
    },
  ];
}
