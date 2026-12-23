import { useState, useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { getActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexKpiCard,
  VortexStatusBadge,
  VortexTabs,
  VortexErrorState,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import type { WorkforceMasterViewProps } from './types';
import { useWorkforceMasterForms } from './useWorkforceMasterForms';
import { useWorkforceMasterOperations } from './useWorkforceMasterOperations';
import { getEmployeeColumns } from './workforceMasterColumns';
import { EmployeesTab } from './EmployeesTab';
import { StaffRequisitionsTab } from './StaffRequisitionsTab';
import { ImssConfrontaTab } from './ImssConfrontaTab';
import { WorkforceBrowsersTab } from './WorkforceBrowsersTab';
import { WorkforceMasterModals } from './WorkforceMasterModals';

export const WorkforceMasterView = ({ companyId = getActiveCompanyId() }: WorkforceMasterViewProps) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId);
  const [activeTab, setActiveTab] = useState<string>('employees');

  useEffect(() => {
    if (companyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  const forms = useWorkforceMasterForms(selectedCompanyId);

  const ops = useWorkforceMasterOperations({
    selectedCompanyId,
    userName: user?.fullName || user?.username || '',
    newEmployeeForm: forms.newEmployeeForm,
    setIsNewEmployeeModalOpen: forms.setIsNewEmployeeModalOpen,
    terminateForm: forms.terminateForm,
    setIsTerminateModalOpen: forms.setIsTerminateModalOpen,
    newRequisitionForm: forms.newRequisitionForm,
    setIsNewRequisitionModalOpen: forms.setIsNewRequisitionModalOpen,
    candidateForm: forms.candidateForm,
    setIsCandidateModalOpen: forms.setIsCandidateModalOpen,
    hireForm: forms.hireForm,
    setIsHireModalOpen: forms.setIsHireModalOpen,
    licenseForm: forms.licenseForm,
    setIsLicenseModalOpen: forms.setIsLicenseModalOpen,
    bankForm: forms.bankForm,
    setIsBankModalOpen: forms.setIsBankModalOpen,
    setIsDetailModalOpen: forms.setIsDetailModalOpen,
  });

  const handleCompanyChange = async (val: string | number) => {
    const nextId = Number(val) || 1;
    setSelectedCompanyId(nextId);
    if (switchCompany) {
      await switchCompany(nextId);
    }
  };

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: c.id,
    label: `${c.id} - ${c.name}`,
  }));

  const employeeColumns = getEmployeeColumns({
    handleOpenEmployeeDetail: ops.handleOpenEmployeeDetail,
    handleOpenTerminate: (emp) => {
      forms.setTerminateForm({
        companyId: selectedCompanyId,
        employeeId: emp.id,
        reason: '',
        terminationDate: new Date().toISOString().split('T')[0],
        authorizedBy: user?.fullName || user?.username || '',
      });
      forms.setIsTerminateModalOpen(true);
    },
  });

  return (
    <PermissionGuard screenKey="Payroll.WorkforceMasterManagement">
      <div className="space-y-6 p-6">
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 border-b border-[var(--vtx-borderStrong)] pb-5">
          <div>
            <div className="flex items-center gap-3">
              <h1 className="text-2xl font-bold tracking-tight text-[var(--vtx-textPrimary)]">
                Vortex Workforce Management
              </h1>
              <VortexStatusBadge status="OK" labelOverride="ACTIVO" />
              <VortexStatusBadge status="CRYO_LOCK" labelOverride="LFT & SICT" />
            </div>
            <p className="text-sm text-[var(--vtx-textMuted)] mt-1">
              Expediente Maestro de Trabajadores y Personal Operativo / Administrativo
            </p>
          </div>

          <div className="flex items-center gap-3">
            {companyOptions.length > 0 && (
              <div className="w-72">
                <VortexSelect
                  value={selectedCompanyId}
                  onChange={handleCompanyChange}
                  options={companyOptions}
                  size="sm"
                />
              </div>
            )}

            <VortexButton
              variant="ghost"
              size="sm"
              onClick={() => {
                ops.fetchKpis();
                ops.fetchEmployees();
                ops.fetchRequisitions();
                ops.fetchConfronta();
              }}
            >
              <RefreshCw className={`w-4 h-4 mr-1 ${ops.isLoadingKpis ? 'animate-spin' : ''}`} />  {t('Actualizar')}
            </VortexButton>
          </div>
        </div>

        {ops.errorMessage && (
          <VortexErrorState
            title={t('Error de Gestión de Personal')}
            message={ops.errorMessage}
            onRetry={ops.fetchKpis}
          />
        )}

        <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
          <VortexKpiCard
            code="ACTV"
            title={t('Colaboradores Activos')}
            value={ops.kpis?.totalActiveEmployees ?? 0}
            delta="Plantilla Vigente"
            deltaStatus="ok"
            skeleton={ops.isLoadingKpis}
          />
          <VortexKpiCard
            code="FORN"
            title="Operadores Foráneos"
            value={ops.kpis?.totalLongHaulOperators ?? 0}
            delta="Rutas Nacionales"
            deltaStatus="ok"
            skeleton={ops.isLoadingKpis}
          />
          <VortexKpiCard
            code="SICT"
            title={t('Licencias SICT en Riesgo')}
            value={ops.kpis?.expiringDriverLicensesCount ?? 0}
            delta="Vencimiento < 30 días"
            deltaStatus={ops.kpis && ops.kpis.expiringDriverLicensesCount > 0 ? 'warn' : 'ok'}
            skeleton={ops.isLoadingKpis}
          />
          <VortexKpiCard
            code="MSAL"
            title={t('Masa Salarial Estimada')}
            value={`$${((ops.kpis?.totalMonthlyPayrollEstimate ?? 0) / 1000).toFixed(0)}k`}
            delta="Costo Mensual Directo"
            deltaStatus="cryo"
            skeleton={ops.isLoadingKpis}
          />
        </div>

        <VortexTabs
          tabs={[
            { id: 'employees', label: 'Expediente Maestro de Trabajadores' },
            { id: 'requisitions', label: 'Requisiciones y Contratación' },
            { id: 'confronta', label: 'Auditoría IMSS & Confronta SUA' },
            { id: 'browsers', label: 'Browsers y Reportes Dinámicos' },
          ]}
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId)}
        />

        {activeTab === 'employees' && (
          <EmployeesTab
            searchTerm={ops.searchTerm}
            setSearchTerm={ops.setSearchTerm}
            workerTypeFilter={ops.workerTypeFilter}
            setWorkerTypeFilter={ops.setWorkerTypeFilter}
            statusFilter={ops.statusFilter}
            setStatusFilter={ops.setStatusFilter}
            isLoadingEmployees={ops.isLoadingEmployees}
            employees={ops.employees}
            employeeColumns={employeeColumns}
            onOpenNewEmployeeModal={() => forms.setIsNewEmployeeModalOpen(true)}
          />
        )}

        {activeTab === 'requisitions' && (
          <StaffRequisitionsTab
            requisitions={ops.requisitions}
            isLoadingRequisitions={ops.isLoadingRequisitions}
            onOpenNewRequisition={() => forms.setIsNewRequisitionModalOpen(true)}
            handleApproveRequisition={ops.handleApproveRequisition}
            onOpenCandidateModal={(req) => {
              forms.setCandidateForm({
                companyId: selectedCompanyId,
                staffRequisitionId: req.id,
                candidateName: '',
                candidateRfc: '',
                candidatePhone: '',
                candidateEmail: '',
                yearsOfExperience: 3,
                evaluationNotes: '',
              });
              forms.setIsCandidateModalOpen(true);
            }}
            onOpenHireModal={(req, candId) => {
              forms.setHireForm({
                companyId: selectedCompanyId,
                staffRequisitionId: req.id,
                candidateId: candId,
                employeeNumber: '',
                hireDate: new Date().toISOString().split('T')[0],
                dailyWage: req.salaryRangeMin / 30,
                hiredByUser: user?.fullName || user?.username || '',
              });
              forms.setIsHireModalOpen(true);
            }}
          />
        )}

        {activeTab === 'confronta' && (
          <ImssConfrontaTab
            confrontaItems={ops.confrontaItems}
            isLoadingConfronta={ops.isLoadingConfronta}
            onRefreshConfronta={ops.fetchConfronta}
          />
        )}

        {activeTab === 'browsers' && (
          <WorkforceBrowsersTab
            activeBrowserKey={forms.activeBrowserKey}
            setActiveBrowserKey={forms.setActiveBrowserKey}
            selectedCompanyId={selectedCompanyId}
          />
        )}

        <WorkforceMasterModals
          isNewEmployeeModalOpen={forms.isNewEmployeeModalOpen}
          setIsNewEmployeeModalOpen={forms.setIsNewEmployeeModalOpen}
          newEmployeeForm={forms.newEmployeeForm}
          setNewEmployeeForm={forms.setNewEmployeeForm}
          handleCreateEmployee={ops.handleCreateEmployee}
          isDetailModalOpen={forms.isDetailModalOpen}
          setIsDetailModalOpen={forms.setIsDetailModalOpen}
          selectedEmployee={ops.selectedEmployee}
          kardexMovements={ops.kardexMovements}
          onOpenLicenseModal={() => {
            if (ops.selectedEmployee) {
              forms.setLicenseForm({
                companyId: selectedCompanyId,
                employeeId: ops.selectedEmployee.id,
                licenseNumber: '',
                licenseType: 'FEDERAL_B',
                issueDate: '2024-01-01',
                expirationDate: '2026-01-01',
                issuingAuthority: 'SICT_MEXICO',
                endorsementHazMat: false,
                endorsementDoubleArticulated: false,
                medicalCertificateNumber: '',
                medicalCertificateExpirationDate: '2025-06-01',
              });
              forms.setIsLicenseModalOpen(true);
            }
          }}
          onOpenBankModal={() => {
            if (ops.selectedEmployee) {
              forms.setBankForm({
                companyId: selectedCompanyId,
                employeeId: ops.selectedEmployee.id,
                bankId: 0,
                bankName: '',
                accountNumber: '',
                clabeNumber: '',
                debitCardNumber: '',
                accountingAccountCode: '',
                isPrimaryPayrollAccount: false,
              });
              forms.setIsBankModalOpen(true);
            }
          }}
          isTerminateModalOpen={forms.isTerminateModalOpen}
          setIsTerminateModalOpen={forms.setIsTerminateModalOpen}
          terminateForm={forms.terminateForm}
          setTerminateForm={forms.setTerminateForm}
          handleTerminateEmployee={ops.handleTerminateEmployee}
          isNewRequisitionModalOpen={forms.isNewRequisitionModalOpen}
          setIsNewRequisitionModalOpen={forms.setIsNewRequisitionModalOpen}
          newRequisitionForm={forms.newRequisitionForm}
          setNewRequisitionForm={forms.setNewRequisitionForm}
          handleCreateRequisition={ops.handleCreateRequisition}
          isCandidateModalOpen={forms.isCandidateModalOpen}
          setIsCandidateModalOpen={forms.setIsCandidateModalOpen}
          candidateForm={forms.candidateForm}
          setCandidateForm={forms.setCandidateForm}
          handleRegisterCandidate={ops.handleRegisterCandidate}
          isHireModalOpen={forms.isHireModalOpen}
          setIsHireModalOpen={forms.setIsHireModalOpen}
          hireForm={forms.hireForm}
          setHireForm={forms.setHireForm}
          handleHireCandidate={ops.handleHireCandidate}
          isLicenseModalOpen={forms.isLicenseModalOpen}
          setIsLicenseModalOpen={forms.setIsLicenseModalOpen}
          licenseForm={forms.licenseForm}
          setLicenseForm={forms.setLicenseForm}
          handleRegisterLicense={ops.handleRegisterLicense}
          isBankModalOpen={forms.isBankModalOpen}
          setIsBankModalOpen={forms.setIsBankModalOpen}
          bankForm={forms.bankForm}
          setBankForm={forms.setBankForm}
          handleRegisterBankAccount={ops.handleRegisterBankAccount}
          isSubmitting={ops.isSubmitting}
        />
      </div>
    </PermissionGuard>
  );
};
export default WorkforceMasterView;
