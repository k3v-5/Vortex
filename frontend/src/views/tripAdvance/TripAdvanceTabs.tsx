import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexTabs,
  VortexDataTable,
  VortexButton,
  VortexSelect,
  VortexTextarea,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import { TripAdvanceState } from './useTripAdvanceState';
import {
  getRequestsColumns,
  getDisbursementsColumns,
  getVouchersColumns,
  getPresetsColumns,
} from './tripAdvanceColumns';

interface TripAdvanceTabsProps {
  state: TripAdvanceState;
  onAuthorize: (req: any) => void;
  onDisburse: (req: any) => void;
  onAddExpense: (req: any) => void;
  onLiquidate: (req: any) => void;
  onReviewVoucher: (voucher: any) => void;
  onExecuteLiquidation: (advance: any) => void;
}

export const TripAdvanceTabs: React.FC<TripAdvanceTabsProps> = ({
  state,
  onAuthorize,
  onDisburse,
  onAddExpense,
  onLiquidate,
  onReviewVoucher,
  onExecuteLiquidation,
}) => {
  const { t } = useVortexI18n();
  const tabs = [
    { id: 'requests', label: 'Solicitudes y Autorizaciones' },
    { id: 'disbursements', label: 'Dispersiones Bancarias' },
    { id: 'vouchers', label: 'Comprobación de Gastos' },
    { id: 'presets', label: 'Tarifario de Rutas' },
    { id: 'liquidation', label: 'Liquidación de Saldos' },
  ];

  const requestsColumns = getRequestsColumns({
    onAuthorize,
    onDisburse,
    onAddExpense,
    onLiquidate,
    onReviewVoucher,
  });

  const disbursementsColumns = getDisbursementsColumns();
  const vouchersColumns = getVouchersColumns(onReviewVoucher);
  const presetsColumns = getPresetsColumns();

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabs}
        activeTab={state.activeTab}
        onChange={(tabId) => state.setActiveTab(tabId as any)}
      />

      {state.activeTab === 'requests' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Solicitudes y Flujo de Autorización de Anticipos</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Gestión de viáticos para operadores con validación multi-nivel de montos</p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setShowCreateRequestModal(true)}
              icon={Plus}
            >
              Nueva Solicitud
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.requests}
            columns={requestsColumns}
            emptyMessage="No hay solicitudes de anticipo registradas."
          />
        </div>
      )}

      {state.activeTab === 'disbursements' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Historial de Dispersiones Bancarias y Monederos Electrónicos</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Integración layout bancario Edenred / SiVale / Efectivale / Transferencias SPEI con confirmación de tracking</p>
            </div>
          </div>

          <VortexDataTable
            data={state.requests.filter((r) => r.totalDisbursedAmount > 0)}
            columns={disbursementsColumns}
            emptyMessage="No hay dispersiones aplicadas registradas."
          />
        </div>
      )}

      {state.activeTab === 'vouchers' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Bitácora de Comprobantes Fiscales y Gastos en Ruta</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Validación SAT de facturas CFDI 4.0, deducción LISR Art. 28 Fracción V y facilidades administrativas</p>
            </div>
            {state.selectedAdvance && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => {
                  state.setVoucherForm((prev) => ({
                    ...prev,
                    tripAdvanceRequestId: state.selectedAdvance!.id,
                    currency: state.selectedAdvance!.currency,
                  }));
                  state.setShowCreateVoucherModal(true);
                }}
                icon={Plus}
              >
                Registrar Gasto ({state.selectedAdvance.advanceFolio})
              </VortexButton>
            )}
          </div>

          <VortexDataTable
            data={state.vouchers}
            columns={vouchersColumns}
            emptyMessage="No se han registrado comprobantes de gastos."
          />
        </div>
      )}

      {state.activeTab === 'presets' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Tarifario y Rutas Preestablecidas de Viáticos</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Catálogo de montos sugeridos por origen, destino y configuración vehicular</p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setShowCreatePresetModal(true)}
              icon={Plus}
            >
              Nueva Tarifa Sugerida
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.presets}
            columns={presetsColumns}
            emptyMessage="No hay tarifas preestablecidas registradas."
          />
        </div>
      )}

      {state.activeTab === 'liquidation' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-6">
          <div>
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Módulo de Liquidación y Conciliación de Saldos</h2>
            <p className="text-xs text-[var(--vtx-textMuted)]">Cierre contable entre importes dispersados y facturas/notas auditadas</p>
          </div>

          {!state.selectedAdvance ? (
            <div className="p-8 text-center bg-[var(--vtx-bgElevated)] border border-dashed border-[var(--vtx-borderDefault)] rounded-lg">
              <p className="text-sm text-[var(--vtx-textSecondary)]">
                Seleccione un anticipo desde la pestaña de <strong>Solicitudes</strong> haciendo clic en "Liquidar" para ver o emitir su dictamen de cierre.
              </p>
            </div>
          ) : (
            <div className="space-y-6">
              <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] flex justify-between items-center">
                <div>
                  <h3 className="font-bold text-[var(--vtx-textPrimary)]">
                    Anticipo: {state.selectedAdvance.advanceFolio} · Orden {state.selectedAdvance.assignmentOrderFolio}
                  </h3>
                  <p className="text-xs text-[var(--vtx-textMuted)]">
                    
                    {t('Operador:')} {state.selectedAdvance.operatorName} · Unidad {state.selectedAdvance.unitEconomicNumber}
                  </p>
                </div>
                <VortexStatusBadge status={state.selectedAdvance.status === 'COMPROBADO_CUADRADO' ? 'active' : 'warning'}>
                  {state.selectedAdvance.status}
                </VortexStatusBadge>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg">
                  <div className="text-xs text-[var(--vtx-semanticOkText)] font-semibold uppercase">Total Dispersado</div>
                  <div className="text-xl font-bold text-[var(--vtx-semanticOkText)] mt-1">
                    ${state.selectedAdvance.totalDisbursedAmount.toFixed(2)} {state.selectedAdvance.currency}
                  </div>
                </div>
                <div className="p-4 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg">
                  <div className="text-xs text-[var(--vtx-semanticCryoText)] font-semibold uppercase">Total Comprobado Válido</div>
                  <div className="text-xl font-bold text-[var(--vtx-semanticCryoText)] mt-1">
                    ${state.selectedAdvance.totalVouchedAmount.toFixed(2)} {state.selectedAdvance.currency}
                  </div>
                </div>
                <div className="p-4 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-lg">
                  <div className="text-xs text-[var(--vtx-semanticWarnText)] font-semibold uppercase">Saldo Neto a Resolver</div>
                  <div className="text-xl font-bold text-[var(--vtx-semanticWarnText)] mt-1">
                    ${state.selectedAdvance.balanceDifferenceAmount.toFixed(2)} {state.selectedAdvance.currency}
                  </div>
                </div>
              </div>

              {state.liquidationBalance ? (
                <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg space-y-2">
                  <div className="font-bold text-[var(--vtx-semanticOkText)]">Balance Conciliado Previamente</div>
                  <div className="text-xs text-[var(--vtx-semanticOkText)]">
                    Resolución: {state.liquidationBalance.balanceResolutionType} · Acción: {state.liquidationBalance.settlementAction}
                  </div>
                  <div className="text-xs text-[var(--vtx-semanticOkText)]">
                    Auditado por: {state.liquidationBalance.settledBy} ({state.liquidationBalance.settledAtUtc})
                  </div>
                </div>
              ) : (
                <div className="p-4 border border-[var(--vtx-borderDefault)] rounded-lg space-y-4">
                  <h4 className="font-semibold text-[var(--vtx-textPrimary)] text-sm">Dictamen Final de Liquidación</h4>
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    <div>
                      <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Acción de Conciliación</label>
                      <VortexSelect
                        value={state.settlementAction}
                        onChange={(val) => state.setSettlementAction(val)}
                        options={[
                          { value: 'DESCUENTO_NOMINA', label: 'Descuento Vía Nómina (Operador adeuda a la empresa)' },
                          { value: 'REEMBOLSO_TRANSFERENCIA', label: 'Reembolso por Transferencia SPEI (Empresa adeuda al operador)' },
                          { value: 'DEVOLUCION_EFECTIVO', label: 'Devolución de Efectivo en Caja General' },
                          { value: 'SALDADO_EXACTO', label: 'Saldado Exacto (Sin diferencias)' },
                        ]}
                      />
                    </div>
                    <div>
                      <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Notas del Auditor</label>
                      <VortexTextarea
                        value={state.settlementNotes}
                        onChange={(val) => state.setSettlementNotes(val)}
                        rows={2}
                        placeholder="Observaciones de auditoría contable..."
                      />
                    </div>
                  </div>
                  <div className="flex justify-end">
                    <VortexButton
                      variant="primary"
                      onClick={() => onExecuteLiquidation(state.selectedAdvance)}
                    >
                      Generar Balance y Liquidar Anticipo
                    </VortexButton>
                  </div>
                </div>
              )}
            </div>
          )}
        </div>
      )}
    </div>
  );
};
