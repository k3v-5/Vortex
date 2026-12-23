import React from 'react';

import {
  VortexTabs,
  VortexDataTable,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TravelExpensesState } from './useTravelExpensesState';
import {
  TravelExpensesColumnHandlers,
  getAdvancesColumns,
  getDisbursementsColumns,
  getVouchersColumns,
  DisbursementRow,
  VoucherRow,
} from './travelExpensesColumns';
import {
  TravelExpenseAdvanceDto,
  TravelExpenseStatus,
  VerificationStatus,
} from '../../types/modular-engine';

interface TravelExpensesTabsProps {
  state: TravelExpensesState;
  handlers: TravelExpensesColumnHandlers;
  onReviewOperational: (voucherId: number, approved: boolean) => Promise<void>;
  onReviewAccounting: (voucherId: number, approved: boolean, isDeductible: boolean) => Promise<void>;
  onReloadData: () => Promise<void>;
}

export const TravelExpensesTabs: React.FC<TravelExpensesTabsProps> = ({
  state,
  handlers,
  onReviewOperational,
  onReviewAccounting,
  onReloadData,
}) => {
  const { t } = useVortexI18n();
  const tabs = [
    { id: 'advances', label: 'Solicitudes & Anticipos en Ruta' },
    { id: 'disbursements', label: 'Dispersión Bancaria & Tesorería' },
    { id: 'vouchers', label: 'Comprobación de Gastos & CFDI' },
    { id: 'audit', label: 'Mesa de Revisión & Auditoría Contable' },
    { id: 'policies', label: 'Tabulador de Gastos & Liquidación' },
  ];

  const advancesColumns = getAdvancesColumns(handlers);
  const disbursementsColumns = getDisbursementsColumns();
  const vouchersColumns = getVouchersColumns();

  const disbursementsData: DisbursementRow[] = state.advances.flatMap((a) =>
    a.disbursements.map((d) => ({
      ...d,
      advanceFolio: a.folio,
      employeeName: a.employeeFullName,
    }))
  );

  const vouchersData: VoucherRow[] = state.advances.flatMap((a) =>
    a.expenseVouchers.map((v) => ({
      ...v,
      advanceFolio: a.folio,
    }))
  );

  const auditVouchers = state.advances.flatMap((a) =>
    a.expenseVouchers.map((v) => ({
      ...v,
      advanceFolio: a.folio,
      operator: a.employeeFullName,
    }))
  );

  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-xl shadow-sm border border-[var(--vtx-borderDefault)] overflow-hidden">
      <VortexTabs
        activeTab={state.activeTab}
        onChange={(tabId) => state.setActiveTab(tabId as any)}
        tabs={tabs}
      />

      {state.activeTab === 'advances' && (
        <div className="p-6 space-y-4">
          <div className="flex flex-col sm:flex-row gap-4 justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="w-full sm:w-72">
                <VortexInput
                  placeholder={t('Filtrar por operador o tractor...')}
                  value={state.filterEmployee}
                  onChange={(val) => state.setFilterEmployee(val)}
                  onKeyDown={(e) => e.key === 'Enter' && onReloadData()}
                />
              </div>
              <div className="w-56">
                <VortexSelect
                  value={state.filterStatus}
                  onChange={(val) => state.setFilterStatus(val)}
                  options={[
                    { value: 'ALL', label: 'Todos los estatus' },
                    { value: String(TravelExpenseStatus.Solicitado), label: 'Solicitados' },
                    { value: String(TravelExpenseStatus.Autorizado), label: 'Autorizados' },
                    { value: String(TravelExpenseStatus.Dispersado), label: 'Dispersados' },
                    { value: String(TravelExpenseStatus.EnComprobacion), label: 'En Comprobación' },
                    { value: String(TravelExpenseStatus.Liquidado), label: 'Liquidados' },
                  ]}
                />
              </div>
            </div>

            <div className="text-xs text-[var(--vtx-textMuted)]">
              
              {t('Mostrando')} {state.advances.length} anticipos registrados
            </div>
          </div>

          <VortexDataTable<TravelExpenseAdvanceDto>
            data={state.advances}
            columns={advancesColumns}
            emptyMessage="No se encontraron anticipos de viáticos registrados con los filtros seleccionados."
          />
        </div>
      )}

      {state.activeTab === 'disbursements' && (
        <div className="p-6 space-y-4">
          <div className="bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] p-4 rounded-lg flex items-center justify-between">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-semanticCryoText)]">Módulo de Dispersión Electrónica y Tesorería</h3>
              <p className="text-xs text-[var(--vtx-semanticCryoText)] mt-0.5">
                Generación de dispersiones bancarias SPEI y tarjetas corporativas de viáticos.
              </p>
            </div>
            <span className="px-3 py-1 bg-[var(--vtx-accentPrimary)] text-[var(--vtx-accentPrimaryFg)] text-xs font-semibold rounded-lg shadow-sm">
              Banca Electrónica Conectada
            </span>
          </div>

          <VortexDataTable<DisbursementRow>
            data={disbursementsData}
            columns={disbursementsColumns}
            emptyMessage="No hay dispersiones registradas hasta el momento."
          />
        </div>
      )}

      {state.activeTab === 'vouchers' && (
        <div className="p-6 space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Catálogo de Comprobantes Presentados por Operadores</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Desglose de facturas electrónicas CFDI 4.0 con validación fiscal de UUID SAT, IVA 16% y gastos sin comprobante.
              </p>
            </div>
          </div>

          <VortexDataTable<VoucherRow>
            data={vouchersData}
            columns={vouchersColumns}
            emptyMessage="No hay comprobantes de gastos registrados en los anticipos seleccionados."
          />
        </div>
      )}

      {state.activeTab === 'audit' && (
        <div className="p-6 space-y-4">
          <div className="bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] p-4 rounded-lg">
            <h3 className="text-sm font-bold text-[var(--vtx-semanticCritText)]">Mesa de Auditoría en Dos Etapas</h3>
            <p className="text-xs text-[var(--vtx-semanticCritText)] mt-1">
              Etapa 1: Visto Bueno Operativo (Jefatura de Tráfico - correspondencia con ruta y asignación).<br />
              Etapa 2: Auditoría Contable y Fiscal (Cuentas por Pagar - validación de CFDI 4.0, EFOS Art. 69-B y deducibilidad Art. 28 LISR).
            </p>
          </div>

          <div className="space-y-3">
            {auditVouchers.length === 0 ? (
              <div className="text-center py-8 text-xs text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] rounded-lg border border-dashed border-[var(--vtx-borderDefault)]">
                No hay comprobantes pendientes de auditoría operativa o contable.
              </div>
            ) : (
              auditVouchers.map((voucher) => (
                <div
                  key={voucher.id}
                  className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-4 shadow-sm flex flex-col md:flex-row md:items-center justify-between gap-4"
                >
                  <div className="space-y-1">
                    <div className="flex items-center gap-2">
                      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{voucher.advanceFolio}</span>
                      <span className="text-[var(--vtx-textSecondary)]">•</span>
                      <span className="font-semibold text-[var(--vtx-textPrimary)]">{voucher.expenseConceptName}</span>
                      <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">{voucher.category}</span>
                    </div>
                    <div className="text-xs text-[var(--vtx-textSecondary)] flex items-center gap-4">
                      <span>{t('Operador:')} <b>{voucher.operator}</b></span>
                      <span>{t('Proveedor:')} <b>{voucher.vendorName} ({voucher.vendorRfc})</b></span>
                      <span>UUID: <b className="font-mono">{voucher.fiscalUuid || 'Sin CFDI'}</b></span>
                    </div>
                  </div>

                  <div className="flex items-center gap-4">
                    <div className="text-right">
                      <div className="text-lg font-bold text-[var(--vtx-textPrimary)]">
                        ${voucher.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                      </div>
                      <div className="text-xs text-[var(--vtx-textMuted)]">
                        Subtotal: ${voucher.subtotalAmount.toFixed(2)} | IVA: ${voucher.taxAmount.toFixed(2)}
                      </div>
                    </div>

                    <div className="flex flex-col gap-1.5 border-l border-[var(--vtx-borderDefault)] pl-4">
                      <div className="flex items-center gap-2">
                        <span className="text-xs text-[var(--vtx-textMuted)] w-24">V°B° Operativo:</span>
                        {voucher.operationalVerificationStatus === VerificationStatus.Aprobado ? (
                          <span className="text-xs font-semibold text-[var(--vtx-semanticOkText)]">✓ Aprobado ({voucher.operationalVerifiedBy})</span>
                        ) : (
                          <div className="flex gap-1">
                            <VortexButton
                              variant="success"
                              size="xs"
                              onClick={() => onReviewOperational(voucher.id, true)}
                            >
                              
                              {t('Aprobar')}
                            </VortexButton>
                            <VortexButton
                              variant="danger"
                              size="xs"
                              onClick={() => onReviewOperational(voucher.id, false)}
                            >
                              
                              {t('Rechazar')}
                            </VortexButton>
                          </div>
                        )}
                      </div>

                      <div className="flex items-center gap-2">
                        <span className="text-xs text-[var(--vtx-textMuted)] w-24">V°B° Contable:</span>
                        {voucher.accountingVerificationStatus === VerificationStatus.Aprobado ? (
                          <span className="text-xs font-semibold text-[var(--vtx-semanticCritText)]">✓ Validado SAT ({voucher.accountingVerifiedBy})</span>
                        ) : (
                          <div className="flex gap-1">
                            <VortexButton
                              variant="primary"
                              size="xs"
                              onClick={() => onReviewAccounting(voucher.id, true, true)}
                            >
                              
                              {t('Deducible')}
                            </VortexButton>
                            <VortexButton
                              variant="secondary"
                              size="xs"
                              onClick={() => onReviewAccounting(voucher.id, true, false)}
                            >
                              No Deducible
                            </VortexButton>
                          </div>
                        )}
                      </div>
                    </div>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      )}

      {state.activeTab === 'policies' && (
        <div className="p-6 space-y-6">
          <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm space-y-4">
            <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm">Parámetros Presupuestales y Topes de Viáticos</h4>
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 text-xs">
              <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)] block mb-1">Tope Diario Per-Diem Alimentos</span>
                <span className="text-base font-bold text-[var(--vtx-textPrimary)]">
                  ${state.dashboardSummary?.dailyPerDiemCap?.toLocaleString('es-MX', { minimumFractionDigits: 2 }) ?? '800.00'} MXN
                </span>
              </div>
              <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)] block mb-1">Tolerancia Máxima No Deducible</span>
                <span className="text-base font-bold text-[var(--vtx-textPrimary)]">
                  {((state.dashboardSummary?.maxNonDeductiblePercentage ?? 0.15) * 100).toFixed(0)}%
                </span>
              </div>
              <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)] block mb-1">Régimen Activo</span>
                <span className="text-base font-bold text-[var(--vtx-semanticCryoText)]">
                  {state.dashboardSummary?.activePolicyName || 'Estándar Nacional'}
                </span>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
