import React, { useMemo } from 'react';
import { Plus, RefreshCw, CheckCircle2, X } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState,
  useVortexTheme,
  useVortexI18n,
} from '../components/vortex';
import {
  useThirdPartyCarrierState,
  useThirdPartyCarrierOperations,
  createCarrierColumns,
  createEquipmentColumns,
  createTripColumns,
  createSettlementColumns,
  createInvoiceColumns,
  ThirdPartyCarrierSummaryCards,
  ThirdPartyCarrierTabs,
  ThirdPartyCarrierModals,
} from './thirdPartyCarrier';

export interface ThirdPartyCarrierViewProps {
  companyId?: number;
}

export const ThirdPartyCarrierView: React.FC<ThirdPartyCarrierViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  const state = useThirdPartyCarrierState();
  const operations = useThirdPartyCarrierOperations(state, companyId);

  const carrierColumns = useMemo(
    () => createCarrierColumns(tokens, t, operations.openBankModal, operations.openEquipModal),
    [tokens, t, operations.openBankModal, operations.openEquipModal]
  );

  const equipmentColumns = useMemo(
    () => createEquipmentColumns(tokens, t),
    [tokens, t]
  );

  const tripColumns = useMemo(
    () => createTripColumns(tokens, t, operations.handleCompleteDelivery),
    [tokens, t, operations.handleCompleteDelivery]
  );

  const settlementColumns = useMemo(
    () => createSettlementColumns(tokens, t, operations.handleAuthorizeSettlement, operations.handleDisburseSettlement),
    [tokens, t, operations.handleAuthorizeSettlement, operations.handleDisburseSettlement]
  );

  const invoiceColumns = useMemo(
    () => createInvoiceColumns(tokens, t),
    [tokens, t]
  );

  return (
    <div className="space-y-6">
      <VortexBlockShell
        blockId="blk-thirdpartycarrier"
        code="TRF-04"
        title={t('thirdPartyCarrier.title', 'Transportistas Tercerizados y Gestión de Fletes Subcontratados')}
        subtitle={t('thirdPartyCarrier.subtitle', 'Padrón de Permisionarios, Pólizas de Seguro, Asignación de Viajes y Liquidaciones LIVA')}
        businessRulesKey="Traffic.ThirdPartyCarrier"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3 flex-wrap">
            <VortexButton
              variant="secondary"
              icon={RefreshCw}
              onClick={operations.loadAll}
              loading={state.loading} disabled={state.loading}
              size="sm"
            >
              {t('common.sync', 'Sincronizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowCarrierModal(true)}
              size="sm"
            >
              {t('thirdPartyCarrier.newCarrier', '+ Nuevo Transportista')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {state.error && (
            <VortexErrorState
              title={t('thirdPartyCarrier.errorTitle', 'Error en Transportistas Tercerizados')}
              message={state.error}
              onRetry={operations.loadAll}
            />
          )}

          {state.successMsg && (
            <div
              className="p-4 rounded-[6px] border flex items-center justify-between text-xs"
              style={{
                backgroundColor: tokens.semanticOkBg,
                borderColor: tokens.semanticOkBorder,
                color: tokens.semanticOkText,
              }}
            >
              <div className="flex items-center gap-2">
                <CheckCircle2 className="w-4 h-4" />
                <span>{state.successMsg}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => state.setSuccessMsg(null)}>
                <X className="w-4 h-4" />
              </VortexButton>
            </div>
          )}

          <ThirdPartyCarrierSummaryCards summary={state.summary} />

          <ThirdPartyCarrierTabs
            state={state}
            operations={operations}
            carrierColumns={carrierColumns}
            equipmentColumns={equipmentColumns}
            tripColumns={tripColumns}
            settlementColumns={settlementColumns}
            invoiceColumns={invoiceColumns}
          />

          <ThirdPartyCarrierModals state={state} operations={operations} />
        </div>
      </VortexBlockShell>
    </div>
  );
};

export default ThirdPartyCarrierView;
