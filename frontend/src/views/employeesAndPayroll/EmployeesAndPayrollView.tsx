import React from 'react';
import { Users, AlertTriangle, DollarSign, Plus, RefreshCw, CheckCircle, Building } from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { EmployeesAndPayrollViewProps } from './employeesAndPayrollTypes';
import { useEmployeesAndPayrollData } from './useEmployeesAndPayrollData';
import { useEmployeesAndPayrollOperations } from './useEmployeesAndPayrollOperations';
import {
  getEmployeeColumns,
  getLicenseAlertColumns,
} from './employeesAndPayrollColumns';
import { EmployeesTab } from './EmployeesTab';
import { LicenseMonitorTab } from './LicenseMonitorTab';
import { PayrollSimulatorTab } from './PayrollSimulatorTab';
import { EmployeeDossierModal } from './EmployeeDossierModal';
import { EmployeeCreateModal } from './EmployeeCreateModal';
import {
  EmployeeIncidentModal,
  DriverEligibilityModal,
} from './EmployeeIncidentAndEligibilityModals';

export const EmployeesAndPayrollView: React.FC<EmployeesAndPayrollViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { availableCompanies } = useAuth();
  const { tokens } = useVortexTheme();
  const data = useEmployeesAndPayrollData(companyId);
  const operations = useEmployeesAndPayrollOperations(data);

  const dynamicCompanyOptions = availableCompanies.map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    dynamicCompanyOptions.find((c) => c.value === String(data.selectedCompanyId))
      ?.label || 'Vortex Transportes';

  const employeeColumns = getEmployeeColumns({
    tokens,
    onCheckEligibility: operations.handleCheckEligibility,
    onOpenIncidentModal: operations.handleOpenIncidentModal,
    onViewDetails: operations.handleViewDetails,
  });

  const licenseAlertColumns = getLicenseAlertColumns(
    tokens,
    operations.handleCheckEligibility
  );

  const tabsConfig = [
    {
      id: 'employees',
      label: 'Plantilla y Operadores',
      badge: data.employees.length,
      icon: Users,
    },
    {
      id: 'licenses',
      label: 'Vigencia de Licencias SICT',
      badge: data.licenseAlerts.length,
      icon: AlertTriangle,
    },
    {
      id: 'payroll',
      label: 'Simulador de Liquidación por KM',
      icon: DollarSign,
    },
  ];

  return (
    <PermissionGuard screenKey="Payroll.EmployeeBrowser">
      <div className="space-y-6">
        <VortexBlockShell
          blockId="blk-payroll-workforce"
          code="PAY-03"
          title={t('Capital Humano, Operadores y Nómina')}
          subtitle={t('Gobernanza Laboral · Plantilla Activa, Vigencia de Licencias SICT/Aptitud Médica y Liquidación de Destajo por Kilómetro')}
          businessRulesKey="Payroll.EmployeeManagement"
          showBusinessRules={true}
          headerExtra={
            <div className="flex items-center gap-3">
              {data.isPlatformOwner ? (
                <div className="w-80">
                  <VortexSelect
                    size="sm"
                    value={String(data.selectedCompanyId)}
                    onChange={(val) => data.handleCompanyChange(Number(val))}
                    options={dynamicCompanyOptions}
                  />
                </div>
              ) : (
                <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                  <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
                </div>
              )}

              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => data.setShowCreateModal(true)}
              >
                Nuevo Colaborador
              </VortexButton>

              <VortexButton
                variant="secondary"
                size="sm"
                icon={RefreshCw}
                onClick={() => {
                  data.loadEmployees();
                  if (data.activeTab === 'licenses') data.loadLicenseAlerts();
                }}
                loading={data.loadingEmployees || data.loadingAlerts} disabled={data.loadingEmployees || data.loadingAlerts}
              >
                
                {t('Actualizar')}
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-6">
            {/* Notifications */}
            {data.errorMsg && (
              <VortexErrorState
                title="Operation Error"
                message={data.errorMsg}
                onRetry={data.loadEmployees}
              />
            )}

            {data.successMsg && (
              <div
                className="p-3.5 rounded-[6px] border flex items-center justify-between gap-3 text-xs font-medium"
                style={{
                  backgroundColor: tokens.semanticOkBg,
                  borderColor: tokens.semanticOkBorder,
                  color: tokens.semanticOkText,
                }}
              >
                <div className="flex items-center gap-2">
                  <CheckCircle className="w-4 h-4 shrink-0" />
                  <span>{data.successMsg}</span>
                </div>
                <VortexButton
                  variant="ghost"
                  size="xs"
                  onClick={() => data.setSuccessMsg(null)}
                >
                  Dismiss
                </VortexButton>
              </div>
            )}

            {/* Unified Tabs */}
            <VortexTabs
              tabs={tabsConfig}
              activeTab={data.activeTab}
              onChangeTab={(id) => data.setActiveTab(id as any)}
            />

            {/* Tab 1: Employees and Drivers */}
            {data.activeTab === 'employees' && (
              <EmployeesTab
                searchTerm={data.searchTerm}
                setSearchTerm={data.setSearchTerm}
                statusFilter={data.statusFilter}
                setStatusFilter={data.setStatusFilter}
                onlyDriversFilter={data.onlyDriversFilter}
                setOnlyDriversFilter={data.setOnlyDriversFilter}
                onApplyFilters={data.loadEmployees}
                loading={data.loadingEmployees}
                employees={data.employees}
                columns={employeeColumns}
                tokens={tokens}
              />
            )}

            {/* Tab 2: SICT License Expiry Monitor */}
            {data.activeTab === 'licenses' && (
              <LicenseMonitorTab
                alerts={data.licenseAlerts}
                loading={data.loadingAlerts}
                threshold={data.licenseThreshold}
                setThreshold={data.setLicenseThreshold}
                columns={licenseAlertColumns}
                tokens={tokens}
              />
            )}

            {/* Tab 3: Trip Mileage Settlement Simulator */}
            {data.activeTab === 'payroll' && (
              <PayrollSimulatorTab
                employees={data.employees}
                defaultEmployeeId={data.calcEmployeeId}
                calcResult={data.calcResult}
                calculating={data.calculating}
                onCalculate={operations.handleCalculatePayroll}
                tokens={tokens}
              />
            )}
          </div>
        </VortexBlockShell>

        {/* Modal 1: Full Employee Dossier */}
        <EmployeeDossierModal
          isOpen={data.showDetailModal}
          onClose={() => data.setShowDetailModal(false)}
          employee={data.selectedEmployee}
          tokens={tokens}
          onOpenIncidentModal={operations.handleOpenIncidentModal}
        />

        {/* Modal 2: Create Employee */}
        <EmployeeCreateModal
          isOpen={data.showCreateModal}
          onClose={() => data.setShowCreateModal(false)}
          onSubmit={operations.handleCreateEmployee}
          tokens={tokens}
        />

        {/* Modal 3: Incident / Absence Registration */}
        <EmployeeIncidentModal
          isOpen={data.showIncidentModal}
          onClose={() => data.setShowIncidentModal(false)}
          employeeName={data.incidentTargetEmployeeName}
          onSubmit={operations.handleSaveIncident}
          tokens={tokens}
        />

        {/* Modal 4: Dispatch Eligibility Check */}
        <DriverEligibilityModal
          isOpen={data.showEligibilityModal}
          onClose={() => data.setShowEligibilityModal(false)}
          result={data.eligibilityResult}
          tokens={tokens}
        />
      </div>
    </PermissionGuard>
  );
};
