import React, { useState, useEffect } from 'react';
import {
  Calendar,
  Clock,
  CheckCircle,
  DollarSign,
  Layers,
  Briefcase,
  AlertCircle,
  Building,
  RefreshCw,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexTabs, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useAuth } from '../../contexts/AuthContext';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { EmployeeVacationViewProps, EmployeeVacationTabId, VacationLeaveRequestDto } from './types';
import { EmployeeVacationSummaryCards } from './EmployeeVacationSummaryCards';
import { useEmployeeVacationData } from './useEmployeeVacationData';
import { useEmployeeVacationOperations } from './useEmployeeVacationOperations';
import { EmployeeVacationTabsContent } from './EmployeeVacationTabsContent';
import { EmployeeVacationModals } from './EmployeeVacationModals';

export const EmployeeVacationView: React.FC<EmployeeVacationViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || user?.activeCompanyId || 1
  );

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    availableCompanies?.find((c) => c.id === selectedCompanyId)?.name ||
    'Vortex Transportes';

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId, selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<EmployeeVacationTabId>('requests');

  const {
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    kpis,
    requests,
    balances,
    settlements,
    incidents,
    incidentTypes,
    holidays,
    searchTerm,
    setSearchTerm,
    loadData,
  } = useEmployeeVacationData(selectedCompanyId);

  const operations = useEmployeeVacationOperations({
    selectedCompanyId,
    user,
    loadData,
    setError,
    setSuccessMessage,
  });

  const onApproveRequest = (r: VacationLeaveRequestDto) => {
    operations.setSelectedRequest(r);
    operations.setShowApproveModal(true);
  };

  const onRejectRequest = (r: VacationLeaveRequestDto) => {
    operations.setSelectedRequest(r);
    operations.setShowRejectModal(true);
  };

  return (
    <PermissionGuard screenKey="Master.EmployeevacationrequestBrowser">
      <VortexBlockShell
        blockId="blk-employeevacation"
        code="PAY-17"
        title="Vacaciones Dignas, Incidencias y Calendario Festivo"
        subtitle="Nómina y Relaciones Laborales · Saldos LFT Art. 76, Prima Vacacional, Incidencias y Festivos Oficiales"
        businessRulesKey="Payroll.EmployeeVacation"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {activeCompanyName}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              icon={RefreshCw}
              loading={loading || operations.loading}
              onClick={loadData}
              title={t('Refrescar datos')}
            />
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <div className="p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg text-sm text-[var(--vtx-semanticCritText)] flex items-center justify-between">
              <div className="flex items-center gap-2">
                <AlertCircle className="w-5 h-5 flex-shrink-0" />
                <span>{error}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => setError(null)}>
                &times;
              </VortexButton>
            </div>
          )}

          {successMessage && (
            <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg text-sm text-[var(--vtx-semanticOkText)] flex items-center justify-between">
              <div className="flex items-center gap-2">
                <CheckCircle className="w-5 h-5 flex-shrink-0" />
                <span>{successMessage}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => setSuccessMessage(null)}>
                &times;
              </VortexButton>
            </div>
          )}

          <EmployeeVacationSummaryCards kpis={kpis} />

          <div className="border-b border-[var(--vtx-borderDefault)] pb-2">
            <VortexTabs
              activeTab={activeTab}
              onChangeTab={(id) => setActiveTab(id as EmployeeVacationTabId)}
              tabs={[
                { id: 'requests', label: 'Autorización de Solicitudes', icon: Clock, badge: requests.length },
                { id: 'balances', label: 'Saldos de Vacaciones Dignas', icon: Layers, badge: balances.length },
                { id: 'settlements', label: 'Compensación de Días No Tomados', icon: DollarSign, badge: settlements.length },
                { id: 'incidents', label: 'Incidencias & Ausencias', icon: Briefcase, badge: incidents.length },
                { id: 'holidays', label: 'Calendario Festivos LFT', icon: Calendar, badge: holidays.length },
              ]}
            />
          </div>

          <EmployeeVacationTabsContent
            activeTab={activeTab}
            requests={requests}
            balances={balances}
            settlements={settlements}
            incidents={incidents}
            holidays={holidays}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            loadData={loadData}
            setShowRequestModal={operations.setShowRequestModal}
            setShowBalanceModal={operations.setShowBalanceModal}
            setShowSettlementModal={operations.setShowSettlementModal}
            setShowIncidentModal={operations.setShowIncidentModal}
            setShowHolidayModal={operations.setShowHolidayModal}
            onApproveRequest={onApproveRequest}
            onRejectRequest={onRejectRequest}
          />

          <EmployeeVacationModals
            showRequestModal={operations.showRequestModal}
            setShowRequestModal={operations.setShowRequestModal}
            requestForm={operations.requestForm}
            setRequestForm={operations.setRequestForm}
            handleCreateRequest={operations.handleCreateRequest}
            showApproveModal={operations.showApproveModal}
            setShowApproveModal={operations.setShowApproveModal}
            selectedRequest={operations.selectedRequest}
            approveRole={operations.approveRole}
            setApproveRole={operations.setApproveRole}
            handleApprove={operations.handleApprove}
            showRejectModal={operations.showRejectModal}
            setShowRejectModal={operations.setShowRejectModal}
            rejectReason={operations.rejectReason}
            setRejectReason={operations.setRejectReason}
            handleReject={operations.handleReject}
            showSettlementModal={operations.showSettlementModal}
            setShowSettlementModal={operations.setShowSettlementModal}
            settlementForm={operations.settlementForm}
            setSettlementForm={operations.setSettlementForm}
            handleCreateSettlement={operations.handleCreateSettlement}
            showIncidentModal={operations.showIncidentModal}
            setShowIncidentModal={operations.setShowIncidentModal}
            incidentForm={operations.incidentForm}
            setIncidentForm={operations.setIncidentForm}
            incidentTypes={incidentTypes}
            handleCreateIncident={operations.handleCreateIncident}
            showHolidayModal={operations.showHolidayModal}
            setShowHolidayModal={operations.setShowHolidayModal}
            holidayForm={operations.holidayForm}
            setHolidayForm={operations.setHolidayForm}
            handleCreateHoliday={operations.handleCreateHoliday}
            showBalanceModal={operations.showBalanceModal}
            setShowBalanceModal={operations.setShowBalanceModal}
            balanceForm={operations.balanceForm}
            setBalanceForm={operations.setBalanceForm}
            handleCalculateBalance={operations.handleCalculateBalance}
            loading={operations.loading}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
