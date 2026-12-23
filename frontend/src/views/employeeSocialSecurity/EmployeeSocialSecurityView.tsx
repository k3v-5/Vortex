import React, { useState, useEffect, useMemo } from 'react';
import { RefreshCw, Building, CheckCircle, AlertTriangle } from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  EmployeeSocialSecurityTab,
  RetentionSubTab,
  EmployeeSocialSecurityViewProps,
} from './employeeSocialSecurityTypes';
import { useEmployeeSocialSecurityData } from './useEmployeeSocialSecurityData';
import { useEmployeeSocialSecurityOperations } from './useEmployeeSocialSecurityOperations';
import {
  getProfileColumns,
  getMovementColumns,
  getDisabilityColumns,
  getInfonavitColumns,
  getFonacotColumns,
  getTaxReportColumns,
} from './employeeSocialSecurityColumns';
import { EmployeeSocialSecuritySummaryCards } from './EmployeeSocialSecuritySummaryCards';
import { EmployeeSocialSecurityTabs } from './EmployeeSocialSecurityTabs';
import { EmployeeSocialSecurityProfileAndMovementModals } from './EmployeeSocialSecurityProfileAndMovementModals';
import { EmployeeSocialSecurityRetentionAndTaxModals } from './EmployeeSocialSecurityRetentionAndTaxModals';

export const EmployeeSocialSecurityView: React.FC<EmployeeSocialSecurityViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(() => companyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<EmployeeSocialSecurityTab>('profiles');
  const [retentionSubTab, setRetentionSubTab] = useState<RetentionSubTab>('infonavit');
  const [searchFilter, setSearchFilter] = useState<string>('');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (companyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  const data = useEmployeeSocialSecurityData(selectedCompanyId);

  const showNotification = (type: 'success' | 'error', text: string) => {
    data.setStatusMessage({ type, text });
    setTimeout(() => data.setStatusMessage(null), 5000);
  };

  const operations = useEmployeeSocialSecurityOperations({
    selectedCompanyId,
    userId: user?.id,
    loadData: data.fetchData,
    setLoading: data.setLoading,
    showNotification,
  });

  const profileColumns = useMemo(() => getProfileColumns(), []);
  const movementColumns = useMemo(() => getMovementColumns(operations.handleTransmitIdse), [operations.handleTransmitIdse]);
  const disabilityColumns = useMemo(() => getDisabilityColumns(), []);
  const infonavitColumns = useMemo(() => getInfonavitColumns(), []);
  const fonacotColumns = useMemo(() => getFonacotColumns(), []);
  const taxReportColumns = useMemo(() => getTaxReportColumns(), []);

  const filteredProfiles = useMemo(() => {
    const term = searchFilter.trim().toLowerCase();
    if (!term) return data.profiles;
    return data.profiles.filter(
      (p) =>
        p.employeeName.toLowerCase().includes(term) ||
        p.nss.includes(term) ||
        p.curp.toLowerCase().includes(term)
    );
  }, [data.profiles, searchFilter]);

  const currentCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    availableCompanies?.find((c) => c.id === selectedCompanyId)?.name ||
    'Vortex Transportes';

  return (
    <PermissionGuard screenKey="Payroll.SocialsecuritymovementManagement">
      <VortexBlockShell
        blockId="blk-employeesocialsecurity"
        code="PAY-06"
        title="Seguridad Social IMSS, SUA y Retenciones"
        subtitle="Nómina y Seguridad Social · Afiliaciones IDSE, Incapacidades Médicas, Retenciones INFONAVIT/FONACOT y SIPARE"
        businessRulesKey="Payroll.EmployeeSocialSecurity"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner && companyOptions.length > 1 ? (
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
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{currentCompanyName}</span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              onClick={data.fetchData}
              disabled={data.loading}
              loading={data.loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.statusMessage && (
            <div
              className={`p-4 rounded-lg flex items-center gap-3 border ${
                data.statusMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
              }`}
            >
              {data.statusMessage.type === 'success' ? (
                <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)] shrink-0" />
              ) : (
                <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)] shrink-0" />
              )}
              <span className="text-sm font-medium">{data.statusMessage.text}</span>
            </div>
          )}

          <EmployeeSocialSecuritySummaryCards metrics={data.metrics} />

          <EmployeeSocialSecurityTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            retentionSubTab={retentionSubTab}
            setRetentionSubTab={setRetentionSubTab}
            searchFilter={searchFilter}
            setSearchFilter={setSearchFilter}
            filteredProfiles={filteredProfiles}
            movements={data.movements}
            disabilities={data.disabilities}
            infonavitRetentions={data.infonavitRetentions}
            fonacotCredits={data.fonacotCredits}
            taxReports={data.taxReports}
            profileColumns={profileColumns}
            movementColumns={movementColumns}
            disabilityColumns={disabilityColumns}
            infonavitColumns={infonavitColumns}
            fonacotColumns={fonacotColumns}
            taxReportColumns={taxReportColumns}
            setShowProfileModal={operations.setShowProfileModal}
            setShowMovementModal={operations.setShowMovementModal}
            setShowDisabilityModal={operations.setShowDisabilityModal}
            setShowInfonavitModal={operations.setShowInfonavitModal}
            setShowFonacotModal={operations.setShowFonacotModal}
            setShowTaxReportModal={operations.setShowTaxReportModal}
          />

          <EmployeeSocialSecurityProfileAndMovementModals
            showProfileModal={operations.showProfileModal}
            setShowProfileModal={operations.setShowProfileModal}
            profileForm={operations.profileForm}
            setProfileForm={operations.setProfileForm}
            handleCreateProfile={operations.handleCreateProfile}
            showMovementModal={operations.showMovementModal}
            setShowMovementModal={operations.setShowMovementModal}
            movementForm={operations.movementForm}
            setMovementForm={operations.setMovementForm}
            handleRegisterMovement={operations.handleRegisterMovement}
            showDisabilityModal={operations.showDisabilityModal}
            setShowDisabilityModal={operations.setShowDisabilityModal}
            disabilityForm={operations.disabilityForm}
            setDisabilityForm={operations.setDisabilityForm}
            handleRegisterDisability={operations.handleRegisterDisability}
            loading={data.loading}
          />

          <EmployeeSocialSecurityRetentionAndTaxModals
            showInfonavitModal={operations.showInfonavitModal}
            setShowInfonavitModal={operations.setShowInfonavitModal}
            infonavitForm={operations.infonavitForm}
            setInfonavitForm={operations.setInfonavitForm}
            handleRegisterInfonavit={operations.handleRegisterInfonavit}
            showFonacotModal={operations.showFonacotModal}
            setShowFonacotModal={operations.setShowFonacotModal}
            fonacotForm={operations.fonacotForm}
            setFonacotForm={operations.setFonacotForm}
            handleRegisterFonacot={operations.handleRegisterFonacot}
            showTaxReportModal={operations.showTaxReportModal}
            setShowTaxReportModal={operations.setShowTaxReportModal}
            taxReportForm={operations.taxReportForm}
            setTaxReportForm={operations.setTaxReportForm}
            handleGenerateTaxReport={operations.handleGenerateTaxReport}
            loading={data.loading}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default EmployeeSocialSecurityView;
