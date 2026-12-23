import React, { useState, useEffect } from 'react';
import {
  Building,
  Utensils,
  QrCode,
  Building2,
  Receipt,
  AlertTriangle,
  CheckCircle2,
  Plus,
  RefreshCw,
  Search,
  ShieldAlert,
  X
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTabs, useVortexI18n } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  DiningTabType,
  EmployeeDiningViewProps
} from './employeeDiningTypes';
import { formatCurrency } from './employeeDiningColumns';
import { useEmployeeDiningData } from './useEmployeeDiningData';
import { useEmployeeDiningOperations } from './useEmployeeDiningOperations';
import { EmployeeDiningSummaryCards } from './EmployeeDiningSummaryCards';
import { EmployeeDiningTabs } from './EmployeeDiningTabs';
import { EmployeeDiningModals } from './EmployeeDiningModals';

export const EmployeeDiningView: React.FC<EmployeeDiningViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(() => companyId || getActiveCompanyId() || 1);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions =
    availableCompanies.length > 0
      ? availableCompanies.map((c) => ({
          value: String(c.id),
          label: `${c.id} - ${c.name}`,
        }))
      : [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (companyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  const [activeTab, setActiveTab] = useState<DiningTabType>('consumptions');
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [serviceTypeFilter, setServiceTypeFilter] = useState<string>('');

  const {
    loading,
    notification,
    setNotification,
    dashboard,
    facilities,
    vouchers,
    consumptions,
    fraudAlerts,
    settlements,
    loadData
  } = useEmployeeDiningData(selectedCompanyId);

  const operations = useEmployeeDiningOperations({
    selectedCompanyId,
    onSuccess: loadData,
    setNotification
  });

  const filteredConsumptions = consumptions.filter(c => {
    const matchesSearch = !searchTerm ||
      c.employeeFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
      c.employeeNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
      c.consumptionFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
      c.diningFacilityName.toLowerCase().includes(searchTerm.toLowerCase());
    const matchesService = !serviceTypeFilter || c.serviceType.toLowerCase() === serviceTypeFilter.toLowerCase();
    return matchesSearch && matchesService;
  });

  const tabsConfig = [
    { id: 'consumptions', label: 'Bitácora de Consumos', icon: Utensils, badge: consumptions.length },
    { id: 'vouchers', label: 'Vales & Cupones QR/RFID', icon: QrCode, badge: vouchers.length },
    { id: 'facilities', label: 'Comedores & Turnos', icon: Building2, badge: facilities.length },
    { id: 'settlements', label: 'Conciliación Catering', icon: Receipt, badge: settlements.length },
    { id: 'fraud', label: 'Auditoría Anti-Fraude', icon: ShieldAlert, badge: fraudAlerts.length }
  ];

  return (
    <PermissionGuard screenKey="Payroll.EmployeeDiningManagement">
      <VortexBlockShell
        blockId="blk-employeedining"
        code="PAY-01"
        title={t('Comedores Industriales y Vales Digitales')}
        subtitle="Previsión Social y Nómina · Subsidio de Alimentos (LSS Art. 27), Vales QR/RFID y Conciliación con Concesionarios"
        businessRulesKey="Payroll.EmployeeDining"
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
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={loadData}
              loading={loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {notification && (
            <div className={`p-4 rounded-xl flex items-center justify-between border ${
              notification.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}>
              <div className="flex items-center gap-3">
                {notification.type === 'success' ? (
                  <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)] shrink-0" />
                ) : (
                  <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)] shrink-0" />
                )}
                <span className="text-sm font-medium">{notification.message}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                icon={X}
                onClick={() => setNotification(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <EmployeeDiningSummaryCards
            dashboard={dashboard}
            facilitiesCount={facilities.length}
            vouchers={vouchers}
            consumptionsCount={consumptions.length}
            fraudAlertsCount={fraudAlerts.length}
            formatCurrency={formatCurrency}
          />

          <div className="mb-6">
            <VortexTabs
              tabs={tabsConfig}
              activeTab={activeTab}
              onChangeTab={(id) => setActiveTab(id as DiningTabType)}
            />
          </div>

          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3 mb-6 bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div className="flex items-center gap-2 w-full sm:w-auto">
              <div className="w-full sm:w-64">
                <VortexInput
                  placeholder={t('Buscar colaborador, folio o patio...')}
                  value={searchTerm}
                  onChange={setSearchTerm}
                  leadingIcon={Search}
                />
              </div>

              <div className="w-48">
                <VortexSelect
                  value={serviceTypeFilter}
                  onChange={setServiceTypeFilter}
                  options={[
                    { value: '', label: 'Todos los Turnos' },
                    { value: 'Desayuno', label: 'Desayuno' },
                    { value: 'Comida', label: 'Comida' },
                    { value: 'Cena', label: 'Cena' },
                    { value: 'BoxLunchRuta', label: 'Box Lunch Ruta' }
                  ]}
                />
              </div>
            </div>

            <div className="flex flex-wrap items-center gap-2 self-end sm:self-auto">
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => operations.setShowIssueModal(true)}
              >
                Emitir Vale Digital
              </VortexButton>

              <VortexButton
                variant="cryo"
                icon={QrCode}
                onClick={() => operations.setShowRedeemModal(true)}
              >
                Canjear Vale (QR)
              </VortexButton>

              <VortexButton
                variant="secondary"
                icon={Building2}
                onClick={() => operations.setShowFacilityModal(true)}
              >
                Nuevo Comedor
              </VortexButton>

              <VortexButton
                variant="secondary"
                icon={Receipt}
                onClick={() => operations.setShowSettlementModal(true)}
              >
                Conciliar Mes
              </VortexButton>
            </div>
          </div>

          <EmployeeDiningTabs
            activeTab={activeTab}
            filteredConsumptions={filteredConsumptions}
            vouchers={vouchers}
            facilities={facilities}
            settlements={settlements}
            fraudAlerts={fraudAlerts}
            onOpenApproveModal={operations.openApproveModal}
            setRedeemForm={operations.setRedeemForm}
            setShowRedeemModal={operations.setShowRedeemModal}
          />

          <EmployeeDiningModals
            showIssueModal={operations.showIssueModal}
            setShowIssueModal={operations.setShowIssueModal}
            showRedeemModal={operations.showRedeemModal}
            setShowRedeemModal={operations.setShowRedeemModal}
            showFacilityModal={operations.showFacilityModal}
            setShowFacilityModal={operations.setShowFacilityModal}
            showSettlementModal={operations.showSettlementModal}
            setShowSettlementModal={operations.setShowSettlementModal}
            showApproveModal={operations.showApproveModal}
            setShowApproveModal={operations.setShowApproveModal}
            selectedSettlement={operations.selectedSettlement}
            facilities={facilities}
            issueForm={operations.issueForm}
            setIssueForm={operations.setIssueForm}
            redeemForm={operations.redeemForm}
            setRedeemForm={operations.setRedeemForm}
            facilityForm={operations.facilityForm}
            setFacilityForm={operations.setFacilityForm}
            settlementForm={operations.settlementForm}
            setSettlementForm={operations.setSettlementForm}
            approveForm={operations.approveForm}
            setApproveForm={operations.setApproveForm}
            handleIssueVoucher={operations.handleIssueVoucher}
            handleRedeemVoucher={operations.handleRedeemVoucher}
            handleCreateFacility={operations.handleCreateFacility}
            handleGenerateSettlement={operations.handleGenerateSettlement}
            handleApproveSettlement={operations.handleApproveSettlement}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
