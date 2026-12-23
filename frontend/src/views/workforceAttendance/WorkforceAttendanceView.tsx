import React, { useState } from 'react';
import {
  Clock,
  Home,
  Calendar,
  Fingerprint,
  DollarSign,
  AlertTriangle,
  RefreshCw
} from 'lucide-react';
import { getActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexKpiCard,
  VortexTabs,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { WorkforceAttendanceViewProps } from './types';
import { useWorkforceAttendanceForms } from './useWorkforceAttendanceForms';
import { useWorkforceAttendanceOperations } from './useWorkforceAttendanceOperations';
import {
  getOvertimeColumns,
  getHomeOfficeColumns,
  getTimeOffColumns,
  punchesColumns,
  deductionsColumns,
  groupRulesColumns,
  wagesColumns,
  separationsColumns,
  incidentsColumns
} from './workforceAttendanceColumns';
import { OvertimeTab } from './OvertimeTab';
import { HomeOfficeTab } from './HomeOfficeTab';
import { TimeOffTab } from './TimeOffTab';
import { BiometricPunchTab } from './BiometricPunchTab';
import { DeductionsTab } from './DeductionsTab';
import { WagesAndIncidentsTab } from './WagesAndIncidentsTab';
import { WorkforceAttendanceModals } from './WorkforceAttendanceModals';

export const WorkforceAttendanceView: React.FC<WorkforceAttendanceViewProps> = ({
  companyId = getActiveCompanyId()
}) => {
  const { t: vt } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [activeTab, setActiveTab] = useState<string>('horas_extras');

  const reporterName = user?.fullName || user?.username || 'OperadorNomina';

  const forms = useWorkforceAttendanceForms(reporterName);
  const operations = useWorkforceAttendanceOperations(companyId, reporterName, forms);

  const overtimeCols = getOvertimeColumns(operations.handleAuthorizeOvertime);
  const homeOfficeCols = getHomeOfficeColumns(operations.handleAuthorizeHomeOffice);
  const timeOffCols = getTimeOffColumns(operations.handleAuthorizeTimeOff);

  const tabs = [
    { id: 'horas_extras', label: 'Horas Extras y Jornadas', icon: Clock },
    { id: 'home_office', label: 'Teletrabajo y Home Office', icon: Home },
    { id: 'time_off', label: 'Permisos y Time OFF', icon: Calendar },
    { id: 'reloj_checadas', label: 'Reloj Checador Biométrico', icon: Fingerprint },
    { id: 'deducciones_nomina', label: 'Deducciones Colectivas', icon: DollarSign },
    { id: 'salarios_bajas', label: 'Salarios y Motivos de Baja', icon: AlertTriangle }
  ];

  const handleCompanyChange = async (val: string) => {
    const id = parseInt(val, 10);
    if (!isNaN(id) && switchCompany) {
      await switchCompany(id);
    }
  };

  return (
    <PermissionGuard screenKey="Payroll.WorkforceAttendanceManagement">
      <div className="space-y-6">
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 pb-4 border-b border-[var(--vtx-borderDefault)]">
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-[var(--vtx-textPrimary)]">
              Control de Asistencia, Jornadas y Deducciones
            </h1>
            <p className="text-sm text-[var(--vtx-textSecondary)] mt-1">
              Gestión de turnos extraordinarios, teletrabajo, permisos laborales, reloj biométrico y tabuladores salariales
            </p>
          </div>
          <div className="flex items-center gap-2">
            {availableCompanies && availableCompanies.length > 1 && (
              <div className="w-56">
                <VortexSelect
                  label=""
                  value={companyId.toString()}
                  options={availableCompanies.map((c) => ({
                    value: c.id.toString(),
                    label: c.name || `Empresa ${c.id}`
                  }))}
                  onChange={handleCompanyChange}
                />
              </div>
            )}
            <VortexButton variant="secondary" onClick={operations.loadData}>
              <RefreshCw className="w-4 h-4 mr-2" />  {vt('Actualizar')}
            </VortexButton>
          </div>
        </div>

        {(operations.error || operations.actionError) && (
          <VortexErrorState
            title={vt('Error en Control de Asistencia')}
            message={operations.error || operations.actionError || ''}
            onRetry={operations.loadData}
          />
        )}

        <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
          <VortexKpiCard
            code="KPI-WFA-01"
            title={vt('Horas Extras Pendientes')}
            value={operations.kpis?.totalPendingOvertimeRequests ?? 0}
            delta="En revisión"
            deltaStatus="warn"
          />
          <VortexKpiCard
            code="KPI-WFA-02"
            title={vt('Horas Solicitadas')}
            value={`${operations.kpis?.totalPendingOvertimeHours.toFixed(1) ?? '0.0'} hrs`}
            delta="Acumulado semanal"
            deltaStatus="ok"
          />
          <VortexKpiCard
            code="KPI-WFA-03"
            title={vt('Home Office Hoy')}
            value={operations.kpis?.activeHomeOfficeWorkersToday ?? 0}
            delta="Activos en teletrabajo"
            deltaStatus="cryo"
          />
          <VortexKpiCard
            code="KPI-WFA-04"
            title="Time OFF Vigente"
            value={operations.kpis?.workersOnTimeOffToday ?? 0}
            delta="Permisos activos"
            deltaStatus="ok"
          />
          <VortexKpiCard
            code="KPI-WFA-05"
            title={vt('Checadas Hoy')}
            value={operations.kpis?.totalBiometricPunchesToday ?? 0}
            delta="Registros reloj"
            deltaStatus="ok"
          />
          <VortexKpiCard
            code="KPI-WFA-06"
            title="Salario Mínimo (SMG)"
            value={`$${operations.kpis?.currentGeneralMinimumWageMxn.toFixed(2) ?? '248.93'}`}
            delta="Vigente 2026"
            deltaStatus="cryo"
          />
        </div>

        <VortexTabs tabs={tabs} activeTab={activeTab} onChange={(t) => setActiveTab(t)} />

        {activeTab === 'horas_extras' && (
          <OvertimeTab
            loading={operations.loading}
            overtimeList={operations.overtimeList}
            columns={overtimeCols}
            onOpenModal={() => forms.setShowOvertimeModal(true)}
          />
        )}

        {activeTab === 'home_office' && (
          <HomeOfficeTab
            loading={operations.loading}
            homeOfficeList={operations.homeOfficeList}
            columns={homeOfficeCols}
            onOpenModal={() => forms.setShowHomeOfficeModal(true)}
          />
        )}

        {activeTab === 'time_off' && (
          <TimeOffTab
            loading={operations.loading}
            timeOffList={operations.timeOffList}
            columns={timeOffCols}
            onOpenModal={() => forms.setShowTimeOffModal(true)}
          />
        )}

        {activeTab === 'reloj_checadas' && (
          <BiometricPunchTab
            loading={operations.loading}
            punchesList={operations.punchesList}
            columns={punchesColumns}
            onOpenModal={() => forms.setShowPunchModal(true)}
          />
        )}

        {activeTab === 'deducciones_nomina' && (
          <DeductionsTab
            deductionsList={operations.deductionsList}
            groupRulesList={operations.groupRulesList}
            deductionsColumns={deductionsColumns}
            groupRulesColumns={groupRulesColumns}
            onOpenModal={() => forms.setShowDeductionModal(true)}
          />
        )}

        {activeTab === 'salarios_bajas' && (
          <WagesAndIncidentsTab
            wagesList={operations.wagesList}
            separationsList={operations.separationsList}
            incidentsList={operations.incidentsList}
            wagesColumns={wagesColumns}
            separationsColumns={separationsColumns}
            incidentsColumns={incidentsColumns}
            onOpenModal={() => forms.setShowIncidentModal(true)}
          />
        )}

        <WorkforceAttendanceModals
          showOvertimeModal={forms.showOvertimeModal}
          onCloseOvertime={() => forms.setShowOvertimeModal(false)}
          overtimeForm={forms.overtimeForm}
          setOvertimeForm={forms.setOvertimeForm}
          onSubmitOvertime={operations.handleCreateOvertime}
          showHomeOfficeModal={forms.showHomeOfficeModal}
          onCloseHomeOffice={() => forms.setShowHomeOfficeModal(false)}
          homeOfficeForm={forms.homeOfficeForm}
          setHomeOfficeForm={forms.setHomeOfficeForm}
          onSubmitHomeOffice={operations.handleCreateHomeOffice}
          showTimeOffModal={forms.showTimeOffModal}
          onCloseTimeOff={() => forms.setShowTimeOffModal(false)}
          timeOffForm={forms.timeOffForm}
          setTimeOffForm={forms.setTimeOffForm}
          onSubmitTimeOff={operations.handleCreateTimeOff}
          showPunchModal={forms.showPunchModal}
          onClosePunch={() => forms.setShowPunchModal(false)}
          punchForm={forms.punchForm}
          setPunchForm={forms.setPunchForm}
          onSubmitPunch={operations.handleRecordPunch}
          showDeductionModal={forms.showDeductionModal}
          onCloseDeduction={() => forms.setShowDeductionModal(false)}
          deductionForm={forms.deductionForm}
          setDeductionForm={forms.setDeductionForm}
          onSubmitDeduction={operations.handleCreateDeduction}
          showIncidentModal={forms.showIncidentModal}
          onCloseIncident={() => forms.setShowIncidentModal(false)}
          incidentForm={forms.incidentForm}
          setIncidentForm={forms.setIncidentForm}
          onSubmitIncident={operations.handleCreateIncident}
        />
      </div>
    </PermissionGuard>
  );
};

export default WorkforceAttendanceView;
