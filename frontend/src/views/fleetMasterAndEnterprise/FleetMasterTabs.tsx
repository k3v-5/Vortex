import React from 'react';
import {
  Search,
  PlusCircle,
  Eye,
  Sparkles,
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import { FleetMasterState, FleetMasterTab } from './useFleetMasterState';
import { FleetMasterOperations } from './useFleetMasterOperations';
import { FleetMasterSummaryCards } from './FleetMasterSummaryCards';
import { getUnitsColumns, getInsuranceColumns } from './fleetMasterColumns';

export interface FleetMasterTabsProps {
  state: FleetMasterState;
  operations: FleetMasterOperations;
}

export const FleetMasterTabs: React.FC<FleetMasterTabsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const filteredUnits = state.units.filter((u) => {
    const matchesSearch =
      u.economicNumber.toLowerCase().includes(state.unitSearch.toLowerCase()) ||
      u.plate.toLowerCase().includes(state.unitSearch.toLowerCase()) ||
      u.brand.toLowerCase().includes(state.unitSearch.toLowerCase());
    const matchesStatus = state.unitStatusFilter === 'TODOS' || u.status === state.unitStatusFilter;
    return matchesSearch && matchesStatus;
  });

  const filteredAlerts = state.insuranceAlerts.filter((a) => {
    if (state.alertSeverityFilter === 'TODAS') return true;
    return a.severity === state.alertSeverityFilter;
  });

  const unitsColumns = getUnitsColumns({
    onViewDetails: operations.handleViewUnitDetails,
    onValidateReadiness: operations.handleValidateReadiness,
  });

  const insuranceColumns = getInsuranceColumns();

  const tabs = [
    { id: 'units', label: `1. Unidades de Flota (${state.units.length})` },
    { id: 'insurance', label: `2. Pólizas de Seguro y Normativa SCT (${state.insuranceAlerts.length})` },
    ...(operations.canViewCompanies
      ? [{ id: 'companies', label: `3. Empresas y Razones Sociales (${state.companies.length})` }]
      : []),
  ];

  return (
    <>
      <VortexTabs
        tabs={tabs}
        activeTab={state.activeTab}
        onChange={(id) => state.setActiveTab(id as FleetMasterTab)}
      />

      {state.activeTab === 'units' && (
        <div className="space-y-6">
          <FleetMasterSummaryCards units={state.units} />

          <div className="p-4 rounded-xl border flex flex-col md:flex-row items-center justify-between gap-4 bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
            <div className="flex flex-wrap items-center gap-3 w-full md:w-auto">
              <VortexInput
                size="sm"
                leadingIcon={Search}
                placeholder={t('Buscar por económico, placas, marca...')}
                value={state.unitSearch}
                onChange={(val) => state.setUnitSearch(val)}
                className="w-full md:w-64"
              />
              <VortexSelect
                size="sm"
                value={state.unitStatusFilter}
                onChange={(val) => state.setUnitStatusFilter(val)}
                options={[
                  { value: 'TODOS', label: 'Todos los Estatus' },
                  { value: 'DISPONIBLE', label: 'Disponible' },
                  { value: 'EN_RUTA', label: 'En Ruta' },
                  { value: 'TALLER', label: 'En Taller / Mantenimiento' },
                  { value: 'BAJA', label: 'Baja Patrimonial' },
                ]}
              />
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setShowCreateUnitModal(true)}
              icon={PlusCircle}
            >
              Nueva Unidad
            </VortexButton>
          </div>

          <div className="rounded-xl border overflow-hidden shadow-sm bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
            <VortexDataTable
              data={filteredUnits}
              rowKey={(unit) => unit.id}
              emptyMessage="No se encontraron unidades de flota que coincidan con la búsqueda."
              columns={unitsColumns}
            />
          </div>
        </div>
      )}

      {state.activeTab === 'insurance' && (
        <div className="space-y-6">
          <div className="p-4 rounded-xl border flex flex-col sm:flex-row items-center justify-between gap-4 bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
            <div className="text-xs">
              <span className="font-bold block text-[var(--vtx-textPrimary)]">
                Semáforo de Vigencias de Pólizas e Inspecciones Federales
              </span>
              <span className="text-[var(--vtx-textMuted)]">
                Pólizas civiles, carga, ecológicas y dictámenes de verificación físico-mecánica SCT Físico-Mecánica.
              </span>
            </div>
            <VortexSelect
              size="sm"
              value={state.alertSeverityFilter}
              onChange={(val) => state.setAlertSeverityFilter(val)}
              options={[
                { value: 'TODAS', label: 'Todas las Alertas' },
                { value: 'CRITICO_VENCIDO', label: 'Vencidas' },
                { value: 'ALERTA_15_DIAS', label: 'Críticas (≤ 15 días)' },
                { value: 'PRECAUCION_30_DIAS', label: 'Precaución (≤ 30 días)' },
                { value: 'VIGENTE', label: 'Vigentes' },
              ]}
            />
          </div>

          <div className="rounded-xl border overflow-hidden shadow-sm bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
            <VortexDataTable
              data={filteredAlerts}
              rowKey={(alert, idx) => `${alert.unitId}-${alert.insuranceType}-${idx}`}
              emptyMessage="No hay alertas de seguros en el filtro seleccionado."
              columns={insuranceColumns}
            />
          </div>
        </div>
      )}

      {operations.canViewCompanies && state.activeTab === 'companies' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center p-4 rounded-xl border shadow-sm bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Estructura Corporativa y Perfil Fiscal
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Series de facturación independientes, certificados CSD y permisos federales SCT por razón social.
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setShowCreateCompanyModal(true)}
              icon={PlusCircle}
            >
              Nueva Empresa
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {state.companies.map((comp) => (
              <div
                key={comp.id}
                className="rounded-xl border shadow-sm p-6 space-y-4 hover:opacity-95 transition bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]"
              >
                <div className="flex items-start justify-between">
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="text-xs font-bold px-2 py-0.5 rounded border bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)] text-[var(--vtx-textSecondary)]">
                        {comp.companyCode}
                      </span>
                      {(comp.isDemo || comp.environmentType === 'Demo' || comp.environmentType === 'Sandbox') && (
                        <VortexStatusBadge
                          status="PENDING"
                          labelOverride={comp.isDemo || comp.environmentType === 'Demo' ? 'DEMO' : 'SANDBOX'}
                          size="sm"
                        />
                      )}
                    </div>
                    <h3 className="text-base font-bold mt-2 text-[var(--vtx-textPrimary)]">
                      {comp.businessName}
                    </h3>
                    <p className="text-xs font-mono text-[var(--vtx-textMuted)]">
                      
                      {t('RFC:')} {comp.rfc}
                    </p>
                  </div>
                  <VortexStatusBadge
                    status={comp.isActive ? 'ACTIVE' : 'REJECTED'}
                    labelOverride={comp.isActive ? 'Activa' : 'Inactiva'}
                    size="sm"
                  />
                </div>

                <div className="grid grid-cols-2 gap-3 pt-3 border-t text-xs border-[var(--vtx-borderDefault)]">
                  <div>
                    <span className="block text-[11px] text-[var(--vtx-textMuted)]">
                      Régimen Fiscal SAT:
                    </span>
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">
                      {comp.taxRegime}  {t('General')}
                    </span>
                  </div>
                  <div>
                    <span className="block text-[11px] text-[var(--vtx-textMuted)]">
                      Certificado CSD SAT:
                    </span>
                    <span
                      className={`font-semibold ${
                        comp.hasCsdInstalled && comp.daysUntilCertificateExpiry > 30
                          ? 'text-[var(--vtx-semanticOkText)]'
                          : 'text-[var(--vtx-semanticWarnText)]'
                      }`}
                    >
                      {comp.hasCsdInstalled
                        ? `Instalado (${comp.daysUntilCertificateExpiry} días)`
                        : 'No Instalado'}
                    </span>
                  </div>
                </div>

                <div className="pt-4 border-t flex items-center justify-end gap-2 border-[var(--vtx-borderDefault)]">
                  <VortexButton
                    variant="secondary"
                    size="xs"
                    onClick={() => operations.handleViewCompanyDetails(comp.id)}
                    icon={Eye}
                  >
                    
                    {t('Expediente')}
                  </VortexButton>
                  <VortexButton
                    variant="cryo"
                    size="xs"
                    onClick={() => operations.handleValidateCompliance(comp.id)}
                    icon={Sparkles}
                  >
                    Cumplimiento SAT
                  </VortexButton>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}
    </>
  );
};
