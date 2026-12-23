import React, { useState, useMemo } from 'react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  CalendarCheck,
  AlertTriangle,
  Stethoscope,
  Gift,
  Plus,
  RefreshCw,
  Building,
  DollarSign,
  CheckCircle2
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import type { HumanResourcesViewProps, HumanResourcesTab } from './humanResourcesTypes';
import { useHumanResourcesData } from './useHumanResourcesData';
import { useHumanResourcesOperations } from './useHumanResourcesOperations';
import { getVacationColumns, getRequestColumns, getIncidentColumns } from './humanResourcesColumns';
import { getDisabilityColumns, getBonusColumns, getPtuColumns } from './humanResourcesBenefitsColumns';
import { HumanResourcesSummaryCards } from './HumanResourcesSummaryCards';
import { HumanResourcesTabs } from './HumanResourcesTabs';
import { HumanResourcesVacationModals } from './HumanResourcesVacationModals';
import { HumanResourcesBenefitsModals } from './HumanResourcesBenefitsModals';

export const HumanResourcesView: React.FC<HumanResourcesViewProps> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<HumanResourcesTab>('vacations');

  const companySelectOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: 'Vortex ERP' }];
    }
    return availableCompanies.map(c => ({
      value: String(c.id),
      label: `${c.id} - ${c.name || 'Empresa'}`
    }));
  }, [availableCompanies, selectedCompanyId]);

  const activeCompanyName = useMemo(() => {
    const found = companySelectOptions.find(c => c.value === String(selectedCompanyId));
    return found ? found.label : 'Vortex ERP';
  }, [companySelectOptions, selectedCompanyId]);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const handleCompanyChange = (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
  };

  const {
    loading,
    summary,
    vacationBalances,
    vacationRequests,
    incidents,
    disabilities,
    bonuses,
    ptus,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    fiscalYear,
    setFiscalYear,
    error,
    loadData
  } = useHumanResourcesData(selectedCompanyId);

  const operations = useHumanResourcesOperations(
    selectedCompanyId,
    loadData,
    user?.fullName || user?.username || 'Usuario RH'
  );

  const vacationColumns = useMemo(() => getVacationColumns(), []);
  const requestColumns = useMemo(() => getRequestColumns(operations.handleApproveRequest), [operations.handleApproveRequest]);
  const incidentColumns = useMemo(() => getIncidentColumns(operations.handleAuthorizeIncident), [operations.handleAuthorizeIncident]);
  const disabilityColumns = useMemo(() => getDisabilityColumns(operations.handleValidateDisability), [operations.handleValidateDisability]);
  const bonusColumns = useMemo(() => getBonusColumns(operations.handleDisburseBonus), [operations.handleDisburseBonus]);
  const ptuColumns = useMemo(() => getPtuColumns(operations.handleDisbursePtu), [operations.handleDisbursePtu]);

  return (
    <PermissionGuard screenKey="Master.HumanResourcesManagement">
      <VortexBlockShell
        blockId="blk-humanresources"
        code="PAY-02"
        title="Recursos Humanos y Relaciones Laborales"
        subtitle={t('Gobernanza Maestra y Capital Humano · Vacaciones Dignas LFT, Control de Incidencias, Incapacidades IMSS, Aguinaldos y PTU')}
        businessRulesKey="Master.HumanResources"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companySelectOptions}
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
              size="sm"
              onClick={loadData}
              loading={loading} disabled={loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>

            {activeTab === 'vacations' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setShowVacationModal(true)}
                icon={Plus}
              >
                Nuevo Saldo Vacacional
              </VortexButton>
            )}

            {activeTab === 'requests' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setShowRequestModal(true)}
                icon={CalendarCheck}
              >
                Solicitar Vacaciones
              </VortexButton>
            )}

            {activeTab === 'incidents' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setShowIncidentModal(true)}
                icon={AlertTriangle}
              >
                
                {t('Reportar Incidencia')}
              </VortexButton>
            )}

            {activeTab === 'disabilities' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setShowDisabilityModal(true)}
                icon={Stethoscope}
              >
                Registrar Certificado IMSS
              </VortexButton>
            )}

            {activeTab === 'benefits' && (
              <div className="flex gap-2">
                <VortexButton
                  variant="success"
                  size="sm"
                  onClick={() => operations.setShowBonusModal(true)}
                  icon={Gift}
                >
                  Calcular Aguinaldo
                </VortexButton>
                <VortexButton
                  variant="cryo"
                  size="sm"
                  onClick={() => operations.setShowPtuModal(true)}
                  icon={DollarSign}
                >
                  Calcular PTU
                </VortexButton>
              </div>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {(error || operations.actionError) && (
            <VortexErrorState
              title={t('Error en Recursos Humanos')}
              message={error || operations.actionError || ''}
              onRetry={error ? loadData : undefined}
            />
          )}
          {operations.actionSuccess && (
            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
              <div className="flex items-center gap-2">
                <CheckCircle2 className="w-4 h-4 shrink-0" />
                <span>{operations.actionSuccess}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => operations.setActionSuccess(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}
          <HumanResourcesSummaryCards summary={summary} />

          <HumanResourcesTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            statusFilter={statusFilter}
            setStatusFilter={setStatusFilter}
            fiscalYear={fiscalYear}
            setFiscalYear={setFiscalYear}
            vacationBalances={vacationBalances}
            vacationRequests={vacationRequests}
            incidents={incidents}
            disabilities={disabilities}
            bonuses={bonuses}
            ptus={ptus}
            vacationColumns={vacationColumns}
            requestColumns={requestColumns}
            incidentColumns={incidentColumns}
            disabilityColumns={disabilityColumns}
            bonusColumns={bonusColumns}
            ptuColumns={ptuColumns}
          />

          <HumanResourcesVacationModals
            showVacationModal={operations.showVacationModal}
            setShowVacationModal={operations.setShowVacationModal}
            vacationForm={operations.vacationForm}
            setVacationForm={operations.setVacationForm}
            handleSaveVacationBalance={operations.handleSaveVacationBalance}
            showRequestModal={operations.showRequestModal}
            setShowRequestModal={operations.setShowRequestModal}
            requestForm={operations.requestForm}
            setRequestForm={operations.setRequestForm}
            handleSubmitVacationRequest={operations.handleSubmitVacationRequest}
            vacationBalances={vacationBalances}
            showIncidentModal={operations.showIncidentModal}
            setShowIncidentModal={operations.setShowIncidentModal}
            incidentForm={operations.incidentForm}
            setIncidentForm={operations.setIncidentForm}
            handleRegisterIncident={operations.handleRegisterIncident}
          />

          <HumanResourcesBenefitsModals
            showDisabilityModal={operations.showDisabilityModal}
            setShowDisabilityModal={operations.setShowDisabilityModal}
            disabilityForm={operations.disabilityForm}
            setDisabilityForm={operations.setDisabilityForm}
            handleRegisterDisability={operations.handleRegisterDisability}
            showBonusModal={operations.showBonusModal}
            setShowBonusModal={operations.setShowBonusModal}
            bonusForm={operations.bonusForm}
            setBonusForm={operations.setBonusForm}
            handleCalculateBonus={operations.handleCalculateBonus}
            showPtuModal={operations.showPtuModal}
            setShowPtuModal={operations.setShowPtuModal}
            ptuForm={operations.ptuForm}
            setPtuForm={operations.setPtuForm}
            handleCalculatePtu={operations.handleCalculatePtu}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
