import React, { useState, useMemo } from 'react';
import {
  Smartphone,
  CreditCard,
  Plus,
  RefreshCw,
  Building,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexButton,
  VortexSpinner,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type { TelecomTabKey } from './types';
import { createAssignmentColumns, simColumns, accessoryColumns, appAccessColumns, businessLineColumns } from './telecomColumns';
import { TelecomSummaryCards } from './TelecomSummaryCards';
import { useTelecomData } from './useTelecomData';
import { useTelecomOperations } from './useTelecomOperations';
import { TelecomDeviceAndSimModals } from './TelecomDeviceAndSimModals';
import { TelecomAssignmentModals } from './TelecomAssignmentModals';
import { TelecomTabsContent } from './TelecomTabsContent';

export interface TelecomMobileDeviceManagementViewProps {
  companyId?: number;
}

export const TelecomMobileDeviceManagementView: React.FC<TelecomMobileDeviceManagementViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [activeTab, setActiveTab] = useState<TelecomTabKey>('assignments');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
    }
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`,
    }));
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  const {
    loading,
    error,
    summary,
    devices,
    sims,
    plans,
    accounts,
    accessories,
    appAccesses,
    businessLines,
    assignmentSearch,
    setAssignmentSearch,
    assignmentStatusFilter,
    setAssignmentStatusFilter,
    deviceSearch,
    setDeviceSearch,
    deviceStatusFilter,
    setDeviceStatusFilter,
    simSearch,
    setSimSearch,
    browserSelection,
    setBrowserSelection,
    filteredAssignments,
    filteredDevices,
    filteredSims,
    loadData,
  } = useTelecomData(selectedCompanyId);

  const {
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    showAssignModal,
    setShowAssignModal,
    showReturnModal,
    setShowReturnModal,
    showDeviceModal,
    setShowDeviceModal,
    showSimModal,
    setShowSimModal,
    showPlanModal,
    setShowPlanModal,
    showAccountModal,
    setShowAccountModal,
    showAppAccessModal,
    setShowAppAccessModal,
    selectedAssignment,
    setSelectedAssignment,
    assignForm,
    setAssignForm,
    returnForm,
    setReturnForm,
    deviceForm,
    setDeviceForm,
    simForm,
    setSimForm,
    planForm,
    setPlanForm,
    accountForm,
    setAccountForm,
    appAccessForm,
    setAppAccessForm,
    handleAssignTerminal,
    handleReturnTerminal,
    handleSaveDevice,
    handleSaveSim,
    handleSavePlan,
    handleSaveAccount,
    handleSaveAppAccess,
  } = useTelecomOperations(loadData);

  const assignmentColumns = useMemo(
    () =>
      createAssignmentColumns((asg) => {
        setSelectedAssignment(asg);
        setReturnForm({
          assignmentId: asg.id,
          returnConditionNotes: '',
          deviceInGoodCondition: false,
        });
        setShowReturnModal(true);
      }),
    [setSelectedAssignment, setReturnForm, setShowReturnModal]
  );

  const tabs = [
    { id: 'assignments', label: 'Asignaciones a Operadores' },
    { id: 'devices', label: 'Inventario de Equipos (IMEI)' },
    { id: 'sims', label: 'Tarjetas SIM / Chips' },
    { id: 'plans', label: 'Planes & Cuentas' },
    { id: 'accessories', label: 'Accesorios' },
    { id: 'app-access', label: 'Credenciales App Móvil' },
    { id: 'business-lines', label: 'Líneas de Negocio' },
    { id: 'browsers', label: 'Reportes & Browsers' },
  ];

  return (
    <PermissionGuard screenKey="Master.TelecomaccountManagement">
      <VortexBlockShell
        blockId="blk-telecommobiledevicemanagement"
        code="MST-22"
        title="Telefonía Móvil, Equipos Corporativos y Tarjetas SIM"
        subtitle={t('Gestión de TI y Telecomunicaciones · Flota Celular, Dispositivos MDM, Asignaciones a Operadores y Planes Corporativos')}
        businessRulesKey="Master.TelecomMobileDeviceManagement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2">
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
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`}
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
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => {
                const availableDev = devices.find((d) => d.status === 'InStock' || d.status === 'AVAILABLE');
                const availableSim = sims.find((s) => s.status === 'Available' || s.status === 'AVAILABLE' || s.status === 'ACTIVE');
                setAssignForm((prev) => ({
                  ...prev,
                  mobileDeviceId: availableDev ? availableDev.id : devices[0]?.id || 0,
                  simCardId: availableSim ? availableSim.id : sims[0]?.id || 0,
                }));
                setShowAssignModal(true);
              }}
            >
              Asignar Terminal
            </VortexButton>
            <VortexButton
              variant="secondary"
              icon={Smartphone}
              onClick={() => {
                setDeviceForm({
                  id: null,
                  imei: '',
                  serialNumber: '',
                  brand: '',
                  model: '',
                  operatingSystem: '',
                  storageCapacity: '',
                  ramMemory: '',
                  hasRuggedCase: false,
                  purchaseCost: 0,
                  purchaseDate: new Date().toISOString().split('T')[0],
                  vendorName: '',
                  notes: '',
                });
                setShowDeviceModal(true);
              }}
            >
              Nuevo Equipo
            </VortexButton>
            <VortexButton
              variant="secondary"
              icon={CreditCard}
              onClick={() => {
                setSimForm({
                  id: null,
                  telecomAccountId: accounts[0]?.id || 0,
                  telecomDataPlanId: plans[0]?.id || 0,
                  phoneNumber: '',
                  iccidSimNumber: '',
                  shortVpnExtension: '',
                  billingCutDay: 0,
                  carrierProvider: '',
                  contractStartDate: new Date().toISOString().split('T')[0],
                  contractEndDate: '',
                  remarks: '',
                });
                setShowSimModal(true);
              }}
            >
              Nuevo Chip SIM
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {actionError && (
            <VortexErrorState
              title={t('Error en Gestión de Telecomunicaciones')}
              message={actionError}
              onRetry={() => setActionError(null)}
              onDismiss={() => setActionError(null)}
            />
          )}

          {actionSuccess && (
            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
              <span>{actionSuccess}</span>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => setActionSuccess(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <TelecomSummaryCards summary={summary} />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={(id) => setActiveTab(id as TelecomTabKey)}
          />

          {loading ? (
            <div className="flex justify-center p-12">
              <VortexSpinner size="lg" />
            </div>
          ) : error ? (
            <VortexErrorState
              title={t('Error al Cargar Telecomunicaciones')}
              message={error}
              onRetry={loadData}
            />
          ) : (
            <TelecomTabsContent
              activeTab={activeTab}
              filteredAssignments={filteredAssignments}
              assignmentColumns={assignmentColumns}
              assignmentSearch={assignmentSearch}
              setAssignmentSearch={setAssignmentSearch}
              assignmentStatusFilter={assignmentStatusFilter}
              setAssignmentStatusFilter={setAssignmentStatusFilter}
              filteredDevices={filteredDevices}
              deviceSearch={deviceSearch}
              setDeviceSearch={setDeviceSearch}
              deviceStatusFilter={deviceStatusFilter}
              setDeviceStatusFilter={setDeviceStatusFilter}
              filteredSims={filteredSims}
              simColumns={simColumns}
              simSearch={simSearch}
              setSimSearch={setSimSearch}
              plans={plans}
              accounts={accounts}
              setAccountForm={setAccountForm}
              setShowAccountModal={setShowAccountModal}
              setPlanForm={setPlanForm}
              setShowPlanModal={setShowPlanModal}
              accessories={accessories}
              accessoryColumns={accessoryColumns}
              appAccesses={appAccesses}
              appAccessColumns={appAccessColumns}
              setAppAccessForm={setAppAccessForm}
              setShowAppAccessModal={setShowAppAccessModal}
              businessLines={businessLines}
              businessLineColumns={businessLineColumns}
              browserSelection={browserSelection}
              setBrowserSelection={setBrowserSelection}
            />
          )}

          <TelecomDeviceAndSimModals
            showDeviceModal={showDeviceModal}
            setShowDeviceModal={setShowDeviceModal}
            deviceForm={deviceForm}
            setDeviceForm={setDeviceForm}
            handleSaveDevice={handleSaveDevice}
            showSimModal={showSimModal}
            setShowSimModal={setShowSimModal}
            simForm={simForm}
            setSimForm={setSimForm}
            handleSaveSim={handleSaveSim}
            showPlanModal={showPlanModal}
            setShowPlanModal={setShowPlanModal}
            planForm={planForm}
            setPlanForm={setPlanForm}
            handleSavePlan={handleSavePlan}
            showAccountModal={showAccountModal}
            setShowAccountModal={setShowAccountModal}
            accountForm={accountForm}
            setAccountForm={setAccountForm}
            handleSaveAccount={handleSaveAccount}
          />

          <TelecomAssignmentModals
            showAssignModal={showAssignModal}
            setShowAssignModal={setShowAssignModal}
            assignForm={assignForm}
            setAssignForm={setAssignForm}
            handleAssignTerminal={handleAssignTerminal}
            devices={devices}
            sims={sims}
            showReturnModal={showReturnModal}
            setShowReturnModal={setShowReturnModal}
            returnForm={returnForm}
            setReturnForm={setReturnForm}
            handleReturnTerminal={handleReturnTerminal}
            selectedAssignment={selectedAssignment}
            showAppAccessModal={showAppAccessModal}
            setShowAppAccessModal={setShowAppAccessModal}
            appAccessForm={appAccessForm}
            setAppAccessForm={setAppAccessForm}
            handleSaveAppAccess={handleSaveAppAccess}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default TelecomMobileDeviceManagementView;
