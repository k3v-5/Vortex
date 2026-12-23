import React, { useState } from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useItAssetsData } from './useItAssetsData';
import { useItAssetsOperations } from './useItAssetsOperations';
import {
  useComputerColumns,
  useAssignmentColumns,
  useInvoiceColumns,
  useVaultColumns,
} from './ItAssetsColumns';
import { ItAssetsSummaryCards } from './ItAssetsSummaryCards';
import { ItAssetsTabs } from './ItAssetsTabs';
import { ItAssetsModals } from './ItAssetsModals';
import { ItAssetsTabId, ItAssetsManagementViewProps } from './types';
import {
  Laptop,
  Monitor,
  FileCheck,
  Truck,
  Receipt,
  Key,
  PlusCircle,
  RefreshCw,
  Building,
} from 'lucide-react';

export const ItAssetsManagementView: React.FC<ItAssetsManagementViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const [activeTab, setActiveTab] = useState<ItAssetsTabId>('equipos_computo');

  const {
    selectedCompanyId,
    handleCompanyChange,
    isPlatformOwner,
    companyOptions,
    loading,
    setLoading,
    error,
    kpis,
    computers,
    computerTypes,
    accessories,
    assignments,
    vehicleTech,
    invoices,
    vaultFiles,
    loadData,
  } = useItAssetsData(companyId);

  const operations = useItAssetsOperations({
    selectedCompanyId,
    computers,
    computerTypes,
    accessories,
    setLoading,
    loadData,
  });

  const computerColumns = useComputerColumns();
  const assignmentColumns = useAssignmentColumns((asg) => {
    operations.setSelectedAssignmentToReturn(asg);
    operations.setShowReturnModal(true);
  });
  const invoiceColumns = useInvoiceColumns();
  const vaultColumns = useVaultColumns();

  return (
    <PermissionGuard screenKey="Fleet.ItAssetsManagementManagement">
      <VortexBlockShell
        code="MST-11"
        title={t('Gestión Integral de Activos de TI y Cómputo')}
        subtitle={t('Activos de TI · Inventario de Cómputo, Laptops, Periféricos, Responsivas Criptográficas y Telemetría')}
        businessRulesKey="Master.ItAssets"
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
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa #${selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              icon={RefreshCw}
              loading={loading} disabled={loading}
            >
              
              {t('Actualizar')}
            </VortexButton>

            {activeTab === 'equipos_computo' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={() => operations.setShowComputerModal(true)}
              >
                Nuevo Equipo
              </VortexButton>
            )}
            {activeTab === 'perifericos_accesorios' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={() => operations.setShowAccessoryModal(true)}
              >
                Nuevo Accesorio
              </VortexButton>
            )}
            {activeTab === 'responsivas_asignaciones' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={() => operations.setShowAssignModal(true)}
              >
                Asignar Equipo
              </VortexButton>
            )}
            {activeTab === 'accesorios_vehiculares' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={() => operations.setShowVehicleTechModal(true)}
              >
                Instalar Telemetría
              </VortexButton>
            )}
            {activeTab === 'facturacion_activos' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={() => operations.setShowInvoiceModal(true)}
              >
                
                {t('Registrar Factura')}
              </VortexButton>
            )}
            {activeTab === 'boveda_tokens' && (
              <div className="flex items-center gap-2">
                <VortexButton
                  variant="primary"
                  size="sm"
                  icon={PlusCircle}
                  onClick={() => operations.setShowVaultModal(true)}
                >
                  Subir Archivo
                </VortexButton>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  icon={Key}
                  onClick={() => operations.setShowTokenModal(true)}
                >
                  Generar Token
                </VortexButton>
              </div>
            )}
          </div>
        }
      >
        <div className="space-y-6">
          <ItAssetsSummaryCards kpis={kpis} />

          <VortexTabs
            tabs={[
              { id: 'equipos_computo', label: 'Equipos de Cómputo', icon: Laptop },
              { id: 'perifericos_accesorios', label: 'Periféricos & Monitores', icon: Monitor },
              { id: 'responsivas_asignaciones', label: 'Responsivas & Asignaciones', icon: FileCheck },
              { id: 'accesorios_vehiculares', label: 'Telemetría & Sensores en Flota', icon: Truck },
              { id: 'facturacion_activos', label: 'Facturas & Pólizas de Activos', icon: Receipt },
              { id: 'boveda_tokens', label: 'Bóveda Digital & Tokens HMAC', icon: Key },
            ]}
            activeTab={activeTab}
            onChange={(tabId: string) => setActiveTab(tabId as ItAssetsTabId)}
          />

          {loading && (
            <div className="flex justify-center p-12">
              <VortexSpinner size="lg" />
            </div>
          )}

          {(error || operations.actionError) && !loading && (
            <VortexErrorState
              title={t('Error en Activos de TI')}
              message={error || operations.actionError || ''}
              onRetry={error ? loadData : undefined}
            />
          )}

          {operations.actionSuccess && (
            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
              <span>{operations.actionSuccess}</span>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => operations.setActionSuccess(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          {!loading && (
            <ItAssetsTabs
              activeTab={activeTab}
              computerSearch={operations.computerSearch}
              setComputerSearch={operations.setComputerSearch}
              filteredComputers={operations.filteredComputers}
              computerColumns={computerColumns}
              onOpenComputerModal={() => operations.setShowComputerModal(true)}
              accessoryTypeFilter={operations.accessoryTypeFilter}
              setAccessoryTypeFilter={operations.setAccessoryTypeFilter}
              filteredAccessories={operations.filteredAccessories}
              onOpenAccessoryModal={() => operations.setShowAccessoryModal(true)}
              assignments={assignments}
              assignmentColumns={assignmentColumns}
              onOpenAssignModal={() => operations.setShowAssignModal(true)}
              vehicleTech={vehicleTech}
              onOpenVehicleTechModal={() => operations.setShowVehicleTechModal(true)}
              invoices={invoices}
              invoiceColumns={invoiceColumns}
              onOpenInvoiceModal={() => operations.setShowInvoiceModal(true)}
              vaultFiles={vaultFiles}
              vaultColumns={vaultColumns}
              onOpenVaultModal={() => operations.setShowVaultModal(true)}
              onOpenTokenModal={() => operations.setShowTokenModal(true)}
              tokenValidateKey={operations.tokenValidateKey}
              setTokenValidateKey={operations.setTokenValidateKey}
              tokenValidationStatus={operations.tokenValidationStatus}
              securityTokenResult={operations.securityTokenResult}
              handleValidateSecurityToken={operations.handleValidateSecurityToken}
            />
          )}

          <ItAssetsModals
            showComputerModal={operations.showComputerModal}
            setShowComputerModal={operations.setShowComputerModal}
            computerForm={operations.computerForm}
            setComputerForm={operations.setComputerForm}
            handleCreateComputer={operations.handleCreateComputer}
            computerTypes={computerTypes}
            showAccessoryModal={operations.showAccessoryModal}
            setShowAccessoryModal={operations.setShowAccessoryModal}
            accessoryForm={operations.accessoryForm}
            setAccessoryForm={operations.setAccessoryForm}
            handleCreateAccessory={operations.handleCreateAccessory}
            showAssignModal={operations.showAssignModal}
            setShowAssignModal={operations.setShowAssignModal}
            assignForm={operations.assignForm}
            setAssignForm={operations.setAssignForm}
            handleAssignComputer={operations.handleAssignComputer}
            computers={computers}
            showReturnModal={operations.showReturnModal}
            setShowReturnModal={operations.setShowReturnModal}
            selectedAssignmentToReturn={operations.selectedAssignmentToReturn}
            returnForm={operations.returnForm}
            setReturnForm={operations.setReturnForm}
            handleReturnComputer={operations.handleReturnComputer}
            showTokenModal={operations.showTokenModal}
            setShowTokenModal={operations.setShowTokenModal}
            tokenWorkerId={operations.tokenWorkerId}
            setTokenWorkerId={operations.setTokenWorkerId}
            tokenPurpose={operations.tokenPurpose}
            setTokenPurpose={operations.setTokenPurpose}
            handleGenerateSecurityToken={operations.handleGenerateSecurityToken}
            showVehicleTechModal={operations.showVehicleTechModal}
            setShowVehicleTechModal={operations.setShowVehicleTechModal}
            vehicleTechForm={operations.vehicleTechForm}
            setVehicleTechForm={operations.setVehicleTechForm}
            handleInstallVehicleTech={operations.handleInstallVehicleTech}
            showInvoiceModal={operations.showInvoiceModal}
            setShowInvoiceModal={operations.setShowInvoiceModal}
            invoiceForm={operations.invoiceForm}
            setInvoiceForm={operations.setInvoiceForm}
            handleCreateInvoice={operations.handleCreateInvoice}
            showVaultModal={operations.showVaultModal}
            setShowVaultModal={operations.setShowVaultModal}
            vaultForm={operations.vaultForm}
            setVaultForm={operations.setVaultForm}
            handleRegisterVaultFile={operations.handleRegisterVaultFile}
            loading={loading}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default ItAssetsManagementView;
