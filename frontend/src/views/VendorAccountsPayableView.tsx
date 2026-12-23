import React, { useMemo } from 'react';
import { Receipt, Plus, RotateCcw } from 'lucide-react';
import { useVortexTheme, VortexButton, VortexErrorState, useVortexI18n } from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import {
  useVendorAccountsPayableState,
  useVendorAccountsPayableOperations,
  createInvoiceColumns,
  VendorAccountsPayableSummaryCards,
  VendorAccountsPayableTabs,
  VendorAccountsPayableModals,
} from './vendorAccountsPayable';

interface VendorAccountsPayableViewProps {
  companyId?: number;
}

export const VendorAccountsPayableView: React.FC<VendorAccountsPayableViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useVendorAccountsPayableState();
  const operations = useVendorAccountsPayableOperations(state, companyId);

  const columns = useMemo(
    () =>
      createInvoiceColumns(tokens, (inv) => {
        state.setSelectedInvoice(inv);
        state.setIsDetailOpen(true);
      }),
    [tokens, state]
  );

  return (
    <div className="p-6 space-y-6" style={{ background: tokens.bgSurface, minHeight: '100vh' }}>
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
            <Receipt className="w-7 h-7" style={{ color: tokens.accentPrimary }} />
            Cuentas por Pagar (CXP) y Conciliación de Proveedores
          </h1>
          <p className="text-sm mt-1" style={{ color: tokens.textMuted }}>
            Validación fiscal SAT, 3-way match de órdenes de compra, asignación a viajes, aplicación de pagos y neteo cliente-proveedor
          </p>
        </div>
        <div className="flex gap-2">
          <VortexButton
            variant="secondary"
            size="md"
            onClick={operations.loadData}
          >
            <RotateCcw className="w-4 h-4 mr-2" />
            
            {t('Actualizar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="md"
            onClick={() => state.setIsNewInvoiceOpen(true)}
          >
            <Plus className="w-4 h-4 mr-2" />
            Nueva Factura CXP
          </VortexButton>
        </div>
      </div>

      {(state.error || state.actionError) && (
        <VortexErrorState
          title={t('Error en Cuentas por Pagar (CXP)')}
          message={state.error || state.actionError || ''}
          onRetry={() => {
            state.setError(null);
            state.setActionError(null);
            operations.loadData();
          }}
        />
      )}

      <VendorAccountsPayableSummaryCards
        agingSummary={state.agingSummary}
        tokens={tokens}
      />

      <VendorAccountsPayableTabs
        state={state}
        tokens={tokens}
        columns={columns}
        companyId={companyId}
      />

      <VendorAccountsPayableModals
        state={state}
        operations={operations}
        tokens={tokens}
      />
    </div>
  );
};

export default VendorAccountsPayableView;
