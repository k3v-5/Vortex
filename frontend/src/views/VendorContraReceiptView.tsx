import React, { useEffect } from 'react';
import { RefreshCw, CheckCircle2 } from 'lucide-react';
import { useAuth } from '../contexts/AuthContext';
import { getActiveCompanyId, setActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  useVendorContraReceiptState,
  useVendorContraReceiptOperations,
  VendorContraReceiptSummaryCards,
  VendorContraReceiptTabs,
  VendorContraReceiptModals,
} from './vendorContraReceipt';

export interface VendorContraReceiptViewProps {
  companyId?: number;
}

export const VendorContraReceiptView: React.FC<VendorContraReceiptViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const activeCompany = companyId || getActiveCompanyId();
  const userFullName = user?.fullName || user?.username || '';

  const state = useVendorContraReceiptState();
  const operations = useVendorContraReceiptOperations(activeCompany, state, userFullName);

  useEffect(() => {
    setActiveCompanyId(activeCompany);
    operations.loadData();
  }, [activeCompany, state.statusFilter, state.diotYear, state.diotMonth]);

  return (
    <VortexBlockShell
      blockId="blk-vendorcontrareceipt"
      code="PUR-05"
      title={t('Contra-Recibos, Bóveda Fiscal CFDI 4.0 y DIOT SAT')}
      subtitle={t('Gestión Comercial y Proveedores · Control de Cuentas por Pagar, Validación EFOS Art. 69-B, Auditoría Fiscal y Generador Batch TXT SAT (Anexo 8)')}
      businessRulesKey="Commercial.VendorContraReceipt"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            onClick={operations.loadData}
            disabled={state.loading}
            variant="secondary"
          >
            <RefreshCw className={`w-4 h-4 mr-1.5 ${state.loading ? 'animate-spin' : ''}`} />
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {(state.error || state.actionError) && (
          <VortexErrorState
            title={t('Error en Contra-Recibos y DIOT')}
            message={state.error || state.actionError || ''}
            onRetry={state.error ? operations.loadData : undefined}
          />
        )}
        {state.actionSuccess && (
          <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-4 h-4 shrink-0" />
              <span>{state.actionSuccess}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setActionSuccess(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}
        <VendorContraReceiptSummaryCards dashboard={state.dashboard} />
        <VendorContraReceiptTabs state={state} operations={operations} />
        <VendorContraReceiptModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};
