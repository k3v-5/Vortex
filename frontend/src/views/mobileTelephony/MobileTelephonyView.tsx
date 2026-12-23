import React from 'react';
import {
  Building,
  RefreshCw,
  X,
  CheckCircle2,
  AlertCircle,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type { MobileTelephonyViewProps } from './types';
import { useMobileTelephonyData } from './useMobileTelephonyData';
import { useMobileTelephonyOperations } from './useMobileTelephonyOperations';
import { useMobileTelephonyColumns } from './mobileTelephonyColumns';
import { MobileTelephonySummaryCards } from './MobileTelephonySummaryCards';
import { MobileTelephonyTabs } from './MobileTelephonyTabs';
import { MobileTelephonyModals } from './MobileTelephonyModals';

export const MobileTelephonyView: React.FC<MobileTelephonyViewProps> = ({ companyId: propCompanyId }) => {
  const { t } = useVortexI18n();
  const data = useMobileTelephonyData(propCompanyId);
  const operations = useMobileTelephonyOperations({
    companyId: data.companyId,
    devices: data.devices,
    chips: data.chips,
    loadData: data.loadData,
    setError: data.setError,
    setSuccessMessage: data.setSuccessMessage,
  });
  const columns = useMobileTelephonyColumns({
    setSelectedAssignment: operations.setSelectedAssignment,
    setShowReturnModal: operations.setShowReturnModal,
    setShowLossDamageModal: operations.setShowLossDamageModal,
  });

  return (
    <PermissionGuard screenKey="Executive.MobileTelephonyManagement">
      <VortexBlockShell
        blockId="blk-mobiletelephony"
        code="MST-13"
        title="Telefonía Móvil, Equipos y Tarjetas SIM"
        subtitle={t('Inteligencia Operativa y Telecomunicaciones · Dispositivos Rugerizados, Enrolamiento MDM, Planes 5G, Asignaciones y Resguardos LFT')}
        businessRulesKey="Executive.MobileTelephony"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {data.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(data.companyId)}
                  onChange={(val) => data.handleCompanyChange(Number(val))}
                  options={data.companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {data.companyOptions.find((c) => c.value === String(data.companyId))?.label || 'Vortex Transportes'}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => data.loadData()}
              icon={RefreshCw}
              loading={data.loading} disabled={data.loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.error && (
            <div className="p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticCritText)] text-sm">
              <div className="flex items-center gap-2">
                <AlertCircle className="w-5 h-5 flex-shrink-0" />
                <span>{data.error}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => data.setError(null)} icon={X} />
            </div>
          )}

          {data.successMessage && (
            <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
              <div className="flex items-center gap-2">
                <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
                <span>{data.successMessage}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => data.setSuccessMessage(null)} icon={X} />
            </div>
          )}

          <MobileTelephonySummaryCards
            summary={data.summary}
            devices={data.devices}
            chips={data.chips}
          />

          <MobileTelephonyTabs
            activeTab={data.activeTab}
            setActiveTab={data.setActiveTab}
            devices={data.devices}
            chips={data.chips}
            assignments={data.assignments}
            plans={data.plans}
            accounts={data.accounts}
            accessories={data.accessories}
            deviceSearch={data.deviceSearch}
            setDeviceSearch={data.setDeviceSearch}
            deviceStatusFilter={data.deviceStatusFilter}
            setDeviceStatusFilter={data.setDeviceStatusFilter}
            deviceTypeFilter={data.deviceTypeFilter}
            setDeviceTypeFilter={data.setDeviceTypeFilter}
            filteredDevices={data.filteredDevices}
            deviceColumns={columns.deviceColumns}
            setShowCreateDeviceModal={operations.setShowCreateDeviceModal}
            chipSearch={data.chipSearch}
            setChipSearch={data.setChipSearch}
            chipCarrierFilter={data.chipCarrierFilter}
            setChipCarrierFilter={data.setChipCarrierFilter}
            chipStatusFilter={data.chipStatusFilter}
            setChipStatusFilter={data.setChipStatusFilter}
            filteredChips={data.filteredChips}
            chipColumns={columns.chipColumns}
            setShowCreateChipModal={operations.setShowCreateChipModal}
            assignmentSearch={data.assignmentSearch}
            setAssignmentSearch={data.setAssignmentSearch}
            assignmentStatusFilter={data.assignmentStatusFilter}
            setAssignmentStatusFilter={data.setAssignmentStatusFilter}
            filteredAssignments={data.filteredAssignments}
            assignmentColumns={columns.assignmentColumns}
            setShowCreateAssignmentModal={operations.setShowCreateAssignmentModal}
            setShowCreatePlanModal={operations.setShowCreatePlanModal}
            setShowCreateAccountModal={operations.setShowCreateAccountModal}
            accessoryColumns={columns.accessoryColumns}
            setShowCreateAccessoryModal={operations.setShowCreateAccessoryModal}
          />
        </div>

        <MobileTelephonyModals
          showCreateDeviceModal={operations.showCreateDeviceModal}
          setShowCreateDeviceModal={operations.setShowCreateDeviceModal}
          deviceForm={operations.deviceForm}
          setDeviceForm={operations.setDeviceForm}
          handleCreateDevice={operations.handleCreateDevice}
          showCreateChipModal={operations.showCreateChipModal}
          setShowCreateChipModal={operations.setShowCreateChipModal}
          chipForm={operations.chipForm}
          setChipForm={operations.setChipForm}
          handleCreateChip={operations.handleCreateChip}
          showCreateAssignmentModal={operations.showCreateAssignmentModal}
          setShowCreateAssignmentModal={operations.setShowCreateAssignmentModal}
          assignmentForm={operations.assignmentForm}
          setAssignmentForm={operations.setAssignmentForm}
          handleCreateAssignment={operations.handleCreateAssignment}
          devices={data.devices}
          chips={data.chips}
          showReturnModal={operations.showReturnModal}
          setShowReturnModal={operations.setShowReturnModal}
          returnForm={operations.returnForm}
          setReturnForm={operations.setReturnForm}
          handleProcessReturn={operations.handleProcessReturn}
          selectedAssignment={operations.selectedAssignment}
          showLossDamageModal={operations.showLossDamageModal}
          setShowLossDamageModal={operations.setShowLossDamageModal}
          lossDamageForm={operations.lossDamageForm}
          setLossDamageForm={operations.setLossDamageForm}
          handleReportLossDamage={operations.handleReportLossDamage}
          simulatedDeduction={operations.simulatedDeduction}
          showCreatePlanModal={operations.showCreatePlanModal}
          setShowCreatePlanModal={operations.setShowCreatePlanModal}
          planForm={operations.planForm}
          setPlanForm={operations.setPlanForm}
          handleCreatePlan={operations.handleCreatePlan}
          showCreateAccountModal={operations.showCreateAccountModal}
          setShowCreateAccountModal={operations.setShowCreateAccountModal}
          accountForm={operations.accountForm}
          setAccountForm={operations.setAccountForm}
          handleCreateAccount={operations.handleCreateAccount}
          showCreateAccessoryModal={operations.showCreateAccessoryModal}
          setShowCreateAccessoryModal={operations.setShowCreateAccessoryModal}
          accessoryForm={operations.accessoryForm}
          setAccessoryForm={operations.setAccessoryForm}
          handleCreateAccessory={operations.handleCreateAccessory}
        />
      </VortexBlockShell>
    </PermissionGuard>
  );
};
