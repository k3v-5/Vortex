import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSpinner,
  VortexInput,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { PlusCircle, RefreshCw, Search } from 'lucide-react';
import type { IsoQualityAndComplianceViewProps } from './types';
import { useIsoQualityData } from './useIsoQualityData';
import { useIsoQualityOperations } from './useIsoQualityOperations';
import { useIsoQualityColumns } from './IsoQualityColumns';
import { IsoQualitySummaryCards } from './IsoQualitySummaryCards';
import { IsoQualityTabs } from './IsoQualityTabs';
import { IsoQualityModals } from './IsoQualityModals';

export const IsoQualityAndComplianceView: React.FC<IsoQualityAndComplianceViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const {
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    isPlatformOwner,
    activeTab,
    setActiveTab,
    loading,
    searchQuery,
    setSearchQuery,
    kpis,
    archiveLocations,
    uncontrolledCopies,
    permissions,
    deliveryEstimates,
    volumetricParams,
    deliveryLocations,
    loadData,
    error,
    setError,
  } = useIsoQualityData(companyId);

  const ops = useIsoQualityOperations(selectedCompanyId, loadData);
  const cols = useIsoQualityColumns();

  const getActionLabel = () => {
    switch (activeTab) {
      case 'boveda':
        return 'Nueva Bóveda';
      case 'permisos':
        return 'Otorgar Permiso';
      case 'sla':
        return 'Estimar SLA';
      case 'volumetrico':
        return 'Nuevo Tanque';
      case 'geocercas':
        return 'Nueva Localidad';
      default:
        return 'Nuevo Registro';
    }
  };

  const handleActionClick = () => {
    switch (activeTab) {
      case 'boveda':
        ops.setShowNewVaultModal(true);
        break;
      case 'permisos':
        ops.setShowGrantPermModal(true);
        break;
      case 'sla':
        ops.setShowEstimateModal(true);
        break;
      case 'volumetrico':
        ops.setShowVolumetricModal(true);
        break;
      case 'geocercas':
        ops.setShowLocationModal(true);
        break;
    }
  };

  return (
    <PermissionGuard screenKey="Executive.IsodocumentheaderManagement">
      <VortexBlockShell
        code="MST-09"
        title={t('Gestión de Calidad ISO & Aseguramiento Normativo')}
        subtitle={t('Control de Documentos, Custodia en Bóvedas, SLAs y Verificación Volumétrica')}
        headerExtra={
          <div className="flex items-center gap-2">
            {isPlatformOwner && companyOptions.length > 1 && (
              <div className="w-56">
                <VortexSelect
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            )}
            <div className="w-48">
              <VortexInput
                leadingIcon={Search}
                value={searchQuery}
                onChange={(val) => setSearchQuery(val)}
                placeholder="Buscar..."
              />
            </div>
            <VortexButton
              variant="secondary"
              onClick={loadData}
              icon={RefreshCw}
              loading={loading} disabled={loading}
              className="text-xs"
            >
              
              {t('Actualizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={handleActionClick}
              icon={PlusCircle}
              className="text-xs"
            >
              {getActionLabel()}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {(error || ops.actionError) && (
            <VortexErrorState
              title={t('Error en Gestión de Calidad ISO')}
              message={error || ops.actionError || ''}
              onRetry={() => {
                setError(null);
                ops.setActionError(null);
                loadData();
              }}
            />
          )}

          <IsoQualitySummaryCards kpis={kpis} />

          {loading ? (
            <div className="flex items-center justify-center p-12">
              <VortexSpinner />
            </div>
          ) : (
            <IsoQualityTabs
              activeTab={activeTab}
              setActiveTab={setActiveTab}
              searchQuery={searchQuery}
              archiveLocations={archiveLocations}
              uncontrolledCopies={uncontrolledCopies}
              permissions={permissions}
              deliveryEstimates={deliveryEstimates}
              volumetricParams={volumetricParams}
              deliveryLocations={deliveryLocations}
              archiveLocationColumns={cols.archiveLocationColumns}
              uncontrolledCopyColumns={cols.uncontrolledCopyColumns}
              permissionColumns={cols.permissionColumns}
              deliveryEstimateColumns={cols.deliveryEstimateColumns}
              volumetricParamColumns={cols.volumetricParamColumns}
              deliveryLocationColumns={cols.deliveryLocationColumns}
              onOpenNewVault={() => ops.setShowNewVaultModal(true)}
              onOpenGrantPerm={() => ops.setShowGrantPermModal(true)}
              onOpenEstimate={() => ops.setShowEstimateModal(true)}
              onOpenVolumetric={() => ops.setShowVolumetricModal(true)}
              onOpenLocation={() => ops.setShowLocationModal(true)}
            />
          )}

          <IsoQualityModals
            showNewVaultModal={ops.showNewVaultModal}
            setShowNewVaultModal={ops.setShowNewVaultModal}
            vaultForm={ops.vaultForm}
            setVaultForm={ops.setVaultForm}
            handleCreateVault={ops.handleCreateVault}
            showIssueCopyModal={ops.showIssueCopyModal}
            setShowIssueCopyModal={ops.setShowIssueCopyModal}
            copyForm={ops.copyForm}
            setCopyForm={ops.setCopyForm}
            handleIssueCopy={ops.handleIssueCopy}
            showGrantPermModal={ops.showGrantPermModal}
            setShowGrantPermModal={ops.setShowGrantPermModal}
            permForm={ops.permForm}
            setPermForm={ops.setPermForm}
            handleGrantPermission={ops.handleGrantPermission}
            showEstimateModal={ops.showEstimateModal}
            setShowEstimateModal={ops.setShowEstimateModal}
            estimateForm={ops.estimateForm}
            setEstimateForm={ops.setEstimateForm}
            handleEstimateDelivery={ops.handleEstimateDelivery}
            showVolumetricModal={ops.showVolumetricModal}
            setShowVolumetricModal={ops.setShowVolumetricModal}
            volumetricForm={ops.volumetricForm}
            setVolumetricForm={ops.setVolumetricForm}
            handleCreateVolumetricParam={ops.handleCreateVolumetricParam}
            showLocationModal={ops.showLocationModal}
            setShowLocationModal={ops.setShowLocationModal}
            locationForm={ops.locationForm}
            setLocationForm={ops.setLocationForm}
            handleCreateLocation={ops.handleCreateLocation}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
