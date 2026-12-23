import React from 'react';
import { RefreshCw } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import {
  useFuelManagementState,
  useFuelManagementOperations,
  FuelManagementSummaryCards,
  FuelManagementTabs,
  FuelManagementTankModals,
  FuelManagementRefillAndDispenserModals,
  FuelManagementVoucherAndReconcileModals,
} from './fuelManagement';

export interface FuelManagementViewProps {
  companyId?: number;
}

export const FuelManagementView: React.FC<FuelManagementViewProps> = ({ companyId: initialCompanyId }) => {
  const { t } = useVortexI18n();
  const activeCompanyId = initialCompanyId ?? getActiveCompanyId();
  const state = useFuelManagementState();
  const operations = useFuelManagementOperations(state, activeCompanyId);

  return (
    <PermissionGuard screenKey="Fuel.FuelstoragetankBrowser">
      <VortexBlockShell
        blockId="blk-fuelmanagement"
        code="FLT-13"
        title={t('Gestión de Combustible Avanzada y Autoconsumo')}
        subtitle={t('Gestión de Energía y Combustible · Tanques de Almacenamiento en Patio, Telemetría Veeder-Root, Dispensadores IoT y Conciliación SAT')}
        businessRulesKey="Fuel.FuelManagement"
        showBusinessRules={true}
        headerExtra={
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={operations.loadData}
            loading={state.loading} disabled={state.loading}
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
        }
      >
        <div className="p-4 space-y-6">
          {(state.error || state.actionError) && (
            <VortexErrorState
              title={t('Error en Gestión de Combustible')}
              message={state.error || state.actionError || ''}
              onRetry={operations.loadData}
            />
          )}

          {state.loading && !state.summary ? (
            <div className="flex justify-center p-8">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <>
              <FuelManagementSummaryCards summary={state.summary} />

              <FuelManagementTabs
                activeTab={state.activeTab}
                onTabChange={state.setActiveTab}
                searchTerm={state.searchTerm}
                onSearchChange={state.setSearchTerm}
                tanks={state.tanks}
                refills={state.refills}
                transactions={state.transactions}
                vouchers={state.vouchers}
                reconciliations={state.reconciliations}
                onOpenTankModal={() => state.setShowTankModal(true)}
                onOpenTelemetryModal={(tank) => {
                  state.setSelectedTank(tank);
                  state.setTelemetryForm({
                    currentVolumeLiters: tank.currentVolumeLiters,
                    currentTemperatureCelsius: tank.currentTemperatureCelsius,
                    waterHeightMm: tank.waterHeightMm,
                  });
                  state.setShowTelemetryModal(true);
                }}
                onOpenRefillModal={() => state.setShowRefillModal(true)}
                onOpenDispenseModal={() => state.setShowDispenseModal(true)}
                onOpenVoucherModal={() => state.setShowVoucherModal(true)}
                onOpenConfirmVoucherModal={(v) => {
                  state.setSelectedVoucher(v);
                  state.setConfirmVoucherForm({
                    confirmedLiters: v.authorizedLiters,
                    confirmedUnitPrice: 24.10,
                    confirmedTotalAmount: v.authorizedLiters * 24.10,
                    confirmedInvoiceFolio: '',
                    confirmedInvoiceUuid: '',
                  });
                  state.setShowConfirmVoucherModal(true);
                }}
                onOpenReconciliationModal={() => state.setShowReconciliationModal(true)}
              />

              <FuelManagementTankModals
                showTankModal={state.showTankModal}
                onCloseTankModal={() => state.setShowTankModal(false)}
                tankForm={state.tankForm}
                onTankFormChange={state.setTankForm}
                onCreateTank={operations.handleCreateTank}
                showTelemetryModal={state.showTelemetryModal}
                onCloseTelemetryModal={() => {
                  state.setShowTelemetryModal(false);
                  state.setSelectedTank(null);
                }}
                selectedTank={state.selectedTank}
                telemetryForm={state.telemetryForm}
                onTelemetryFormChange={state.setTelemetryForm}
                onUpdateTelemetry={operations.handleUpdateTelemetry}
              />

              <FuelManagementRefillAndDispenserModals
                showRefillModal={state.showRefillModal}
                onCloseRefillModal={() => state.setShowRefillModal(false)}
                refillForm={state.refillForm}
                onRefillFormChange={state.setRefillForm}
                onCreateRefill={operations.handleCreateRefill}
                tanks={state.tanks}
                showDispenseModal={state.showDispenseModal}
                onCloseDispenseModal={() => state.setShowDispenseModal(false)}
                dispenseForm={state.dispenseForm}
                onDispenseFormChange={state.setDispenseForm}
                onDispense={operations.handleDispense}
              />

              <FuelManagementVoucherAndReconcileModals
                showVoucherModal={state.showVoucherModal}
                onCloseVoucherModal={() => state.setShowVoucherModal(false)}
                voucherForm={state.voucherForm}
                onVoucherFormChange={state.setVoucherForm}
                onCreateVoucher={operations.handleCreateVoucher}
                showConfirmVoucherModal={state.showConfirmVoucherModal}
                onCloseConfirmVoucherModal={() => {
                  state.setShowConfirmVoucherModal(false);
                  state.setSelectedVoucher(null);
                }}
                selectedVoucher={state.selectedVoucher}
                confirmVoucherForm={state.confirmVoucherForm}
                onConfirmVoucherFormChange={state.setConfirmVoucherForm}
                onConfirmVoucher={operations.handleConfirmVoucher}
                showReconciliationModal={state.showReconciliationModal}
                onCloseReconciliationModal={() => state.setShowReconciliationModal(false)}
                reconciliationForm={state.reconciliationForm}
                onReconciliationFormChange={state.setReconciliationForm}
                onRunReconciliation={operations.handleRunReconciliation}
              />
            </>
          )}
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
export default FuelManagementView;
