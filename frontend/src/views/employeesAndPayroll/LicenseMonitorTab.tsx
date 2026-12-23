import React from 'react';
import {
  VortexKpiCard,
  VortexSelect,
  VortexDataTable,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import { LicenseExpiryAlert } from '../../types/modular-engine';

interface LicenseMonitorTabProps {
  alerts: LicenseExpiryAlert[];
  loading: boolean;
  threshold: number;
  setThreshold: (val: number) => void;
  columns: VortexDataTableColumn<LicenseExpiryAlert>[];
  tokens: any;
}

export const LicenseMonitorTab: React.FC<LicenseMonitorTabProps> = ({
  alerts,
  loading,
  threshold,
  setThreshold,
  columns,
  tokens,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      {/* 4 KPI Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <VortexKpiCard
          code="LIC-01"
          title={t('Licencias Vencidas')}
          value={alerts.filter((a) => a.severity === 'CRITICO_VENCIDO').length}
          unit="operadores"
          deltaStatus="crit"
        />

        <VortexKpiCard
          code="LIC-02"
          title="Riesgo Crítico (< 30 Días)"
          value={alerts.filter((a) => a.severity === 'ALERTA_30_DIAS').length}
          unit="operadores"
          deltaStatus="warn"
        />

        <VortexKpiCard
          code="LIC-03"
          title={t('En Aviso (< 60 Días)')}
          value={alerts.filter((a) => a.severity === 'PRECAUCION_60_DIAS').length}
          unit="operadores"
          deltaStatus="cryo"
        />

        <VortexKpiCard
          code="LIC-04"
          title={t('En Cumplimiento (> 60 Días)')}
          value={alerts.filter((a) => a.severity === 'VIGENTE').length}
          unit="operadores"
          deltaStatus="ok"
        />
      </div>

      {/* Threshold Filter */}
      <div
        className="p-4 rounded-[6px] border flex items-center justify-between gap-4"
        style={{
          backgroundColor: tokens.bgElevated,
          borderColor: tokens.borderDefault,
        }}
      >
        <div className="flex items-center gap-3">
          <span
            className="text-xs font-semibold"
            style={{ color: tokens.textSecondary }}
          >
            Filtrar por Ventana de Vencimiento:
          </span>
          <div className="min-w-[280px]">
            <VortexSelect
              value={String(threshold)}
              onChange={(val) => setThreshold(Number(val))}
              options={[
                { value: '30', label: 'Vencidas o en 30 días (Riesgo Alto)' },
                { value: '60', label: 'En 60 días (Auditoría Estándar)' },
                { value: '90', label: 'En 90 días (Preventivo)' },
              ]}
            />
          </div>
        </div>

        <span className="text-xs font-mono" style={{ color: tokens.textMuted }}>
          Motor de Cumplimiento de Flota · Estándar Federal SICT
        </span>
      </div>

      {/* License Alerts Table */}
      <div
        className="rounded-[6px] border shadow-sm overflow-hidden"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        {loading ? (
          <div className="py-12 text-center">
            <VortexSpinner label="Auditando vigencia SICT de la flota..." size="md" />
          </div>
        ) : alerts.length === 0 ? (
          <div className="py-12">
            <VortexEmptyState
              title="Todos los operadores en cumplimiento"
              description="Ninguna licencia de operador presenta riesgo dentro del umbral seleccionado."
            />
          </div>
        ) : (
          <VortexDataTable columns={columns} data={alerts} rowKey="employeeId" />
        )}
      </div>
    </div>
  );
};
