import React, { useState, useEffect, useMemo } from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  Calendar,
  PlusCircle,
  RefreshCw,
  CheckCircle2,
  AlertTriangle,
  Building,
} from 'lucide-react';
import type {
  ImssIdseAndUserSecurityViewProps,
  ImssIdseTab,
} from './imssIdseAndUserSecurityTypes';
import { useImssIdseAndUserSecurityData } from './useImssIdseAndUserSecurityData';
import { useImssIdseAndUserSecurityOperations } from './useImssIdseAndUserSecurityOperations';
import { ImssIdseAndUserSecuritySummaryCards } from './ImssIdseAndUserSecuritySummaryCards';
import { ImssIdseAndUserSecurityTabs } from './ImssIdseAndUserSecurityTabs';
import { ImssIdseAndUserSecurityModals } from './ImssIdseAndUserSecurityModals';

export const ImssIdseAndUserSecurityView: React.FC<ImssIdseAndUserSecurityViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<ImssIdseTab>('altas');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companySelectOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: 'Vortex ERP' }];
    }
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name || 'Empresa'}`,
    }));
  }, [availableCompanies, selectedCompanyId]);

  const activeCompanyName = useMemo(() => {
    const found = companySelectOptions.find((c) => c.value === String(selectedCompanyId));
    return found ? found.label : 'Vortex ERP';
  }, [companySelectOptions, selectedCompanyId]);

  const handleCompanyChange = (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const {
    loading,
    kpis,
    movements,
    batches,
    usersList,
    userSearch,
    setUserSearch,
    userRoleFilter,
    setUserRoleFilter,
    reportSchedules,
    operationalKpis,
    collectionCutoff,
    reportLogs,
    notification,
    showToast,
    loadAllData,
  } = useImssIdseAndUserSecurityData(selectedCompanyId, activeTab);

  const {
    selectedMovementIds,
    setSelectedMovementIds,
    showNewMovementModal,
    setShowNewMovementModal,
    movementForm,
    setMovementForm,
    selectedBatch,
    setSelectedBatch,
    showBatchDetailModal,
    setShowBatchDetailModal,
    showUserModal,
    setShowUserModal,
    userForm,
    setUserForm,
    showScheduleModal,
    setShowScheduleModal,
    scheduleForm,
    setScheduleForm,
    handleRegisterMovement,
    handleGenerateBatch,
    handleSaveUser,
    handleToggleUser,
    handleCreateSchedule,
    handleDownloadBatch,
  } = useImssIdseAndUserSecurityOperations(selectedCompanyId, loadAllData, showToast);

  const currentMovementType = activeTab === 'altas' ? '08' : activeTab === 'bajas' ? '02' : '07';

  return (
    <PermissionGuard screenKey="Payroll.ImssafiliatorymovementBrowser">
      <VortexBlockShell
        blockId="blk-imssidseandusersecurity"
        code="PAY-03"
        title="Operaciones Afiliatorias IMSS y Seguridad de Usuarios"
        subtitle={t('Gestión de Movimientos IMSS IDSE, Lotes DISPMAG, Usuarios y Reportes Operativos')}
        businessRulesKey="Payroll.ImssIdse"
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
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
              </div>
            )}

            <VortexButton variant="secondary" size="sm" onClick={loadAllData} loading={loading} disabled={loading} icon={RefreshCw}>
              
              {t('Actualizar')}
            </VortexButton>
            {(activeTab === 'altas' || activeTab === 'bajas' || activeTab === 'modificaciones') && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => {
                  setMovementForm((prev) => ({ ...prev, movementType: currentMovementType }));
                  setShowNewMovementModal(true);
                }}
                icon={PlusCircle}
              >
                Nuevo Movimiento ({currentMovementType})
              </VortexButton>
            )}
            {activeTab === 'usuarios' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => {
                  setUserForm({
                    id: null,
                    companyId: selectedCompanyId,
                    username: '',
                    email: '',
                    fullName: '',
                    profileRole: 'EJECUTIVO',
                    password: '',
                    departmentName: '',
                    linkedWorkerId: '',
                    requiresTwoFactor: false,
                    isActive: true,
                  });
                  setShowUserModal(true);
                }}
                icon={PlusCircle}
              >
                Nuevo Usuario
              </VortexButton>
            )}
            {activeTab === 'reportes' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowScheduleModal(true)}
                icon={Calendar}
              >
                Programar Reporte
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {notification && (
            <div
              className={`fixed top-4 right-4 z-50 p-4 rounded-lg border shadow-lg flex items-center space-x-2 text-sm font-medium transition-all ${
                notification.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
              }`}
            >
              {notification.type === 'success' ? <CheckCircle2 className="w-5 h-5" /> : <AlertTriangle className="w-5 h-5" />}
              <span>{notification.message}</span>
            </div>
          )}

          <ImssIdseAndUserSecuritySummaryCards kpis={kpis} />

          <ImssIdseAndUserSecurityTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            loading={loading}
            kpis={kpis}
            movements={movements}
            selectedMovementIds={selectedMovementIds}
            setSelectedMovementIds={setSelectedMovementIds}
            batches={batches}
            usersList={usersList}
            userSearch={userSearch}
            setUserSearch={setUserSearch}
            userRoleFilter={userRoleFilter}
            setUserRoleFilter={setUserRoleFilter}
            reportSchedules={reportSchedules}
            operationalKpis={operationalKpis}
            collectionCutoff={collectionCutoff}
            reportLogs={reportLogs}
            currentMovementType={currentMovementType}
            onNewMovementClick={() => {
              setMovementForm((prev) => ({ ...prev, movementType: currentMovementType }));
              setShowNewMovementModal(true);
            }}
            onGenerateBatch={handleGenerateBatch}
            onViewBatch={(b) => {
              setSelectedBatch(b);
              setShowBatchDetailModal(true);
            }}
            onDownloadBatch={handleDownloadBatch}
            onEditUser={(u) => {
              setUserForm({
                id: u.id,
                companyId: u.companyId,
                username: u.username,
                email: u.email,
                fullName: u.fullName,
                profileRole: u.profileRole,
                password: '',
                departmentName: u.departmentName,
                linkedWorkerId: u.linkedWorkerId || '',
                requiresTwoFactor: u.requiresTwoFactor,
                isActive: u.isActive,
              });
              setShowUserModal(true);
            }}
            onToggleUser={handleToggleUser}
            loadAllData={loadAllData}
          />
        </div>

        <ImssIdseAndUserSecurityModals
          showNewMovementModal={showNewMovementModal}
          setShowNewMovementModal={setShowNewMovementModal}
          movementForm={movementForm}
          setMovementForm={setMovementForm}
          onRegisterMovement={handleRegisterMovement}
          showBatchDetailModal={showBatchDetailModal}
          setShowBatchDetailModal={setShowBatchDetailModal}
          selectedBatch={selectedBatch}
          onDownloadBatch={handleDownloadBatch}
          showUserModal={showUserModal}
          setShowUserModal={setShowUserModal}
          userForm={userForm}
          setUserForm={setUserForm}
          onSaveUser={handleSaveUser}
          showScheduleModal={showScheduleModal}
          setShowScheduleModal={setShowScheduleModal}
          scheduleForm={scheduleForm}
          setScheduleForm={setScheduleForm}
          onCreateSchedule={handleCreateSchedule}
        />
      </VortexBlockShell>
    </PermissionGuard>
  );
};
