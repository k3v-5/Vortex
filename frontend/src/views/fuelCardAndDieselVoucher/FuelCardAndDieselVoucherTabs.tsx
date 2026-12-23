import React, { useMemo } from 'react';
import {
  Fuel,
  CreditCard,
  Truck,
  FileCheck,
  ShieldCheck,
  Plus,
  Search,
} from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTabs,
  VortexDataTable,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import type { FuelCardAndDieselVoucherState } from './useFuelCardAndDieselVoucherState';
import type { FuelCardAndDieselVoucherOperations } from './useFuelCardAndDieselVoucherOperations';
import { getVoucherColumns } from './fuelCardAndDieselVoucherColumns';
import {
  getReconciliationColumns,
  getManeuverColumns,
  getAuditColumns,
} from './fuelCardAndDieselVoucherSecondaryColumns';

interface FuelCardAndDieselVoucherTabsProps {
  state: FuelCardAndDieselVoucherState;
  ops: FuelCardAndDieselVoucherOperations;
}

export const FuelCardAndDieselVoucherTabs: React.FC<FuelCardAndDieselVoucherTabsProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  const voucherColumns = useMemo(() => getVoucherColumns(state, ops), [state, ops]);
  const reconciliationColumns = useMemo(() => getReconciliationColumns(), []);
  const maneuverColumns = useMemo(() => getManeuverColumns(ops), [ops]);
  const auditColumns = useMemo(() => getAuditColumns(), []);

  const filteredVouchers = useMemo(() => {
    return state.vouchers.filter((v) => {
      const matchesSearch =
        !state.searchTerm ||
        v.folio.toLowerCase().includes(state.searchTerm.toLowerCase()) ||
        v.operatorName.toLowerCase().includes(state.searchTerm.toLowerCase()) ||
        v.tractorUnitCode.toLowerCase().includes(state.searchTerm.toLowerCase());
      const matchesStatus = !state.statusFilter || v.status === state.statusFilter;
      return matchesSearch && matchesStatus;
    });
  }, [state.vouchers, state.searchTerm, state.statusFilter]);

  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={state.activeTab}
        onChangeTab={(id) => {
          state.setActiveTab(id as any);
          const mapping: Record<string, string> = {
            vouchers: 'brw-reporte-vales-diesel',
            cards: 'brw-alta-tarjetas',
            reconciliations: 'brw-diesel-concilia-vale-cargas',
            maneuvers: 'brw-reporte-vales-diesel',
            audit: 'brw-reporte-vales-diesel',
          };
          state.setActiveBrowserKey(mapping[id] || 'brw-reporte-vales-diesel');
        }}
        tabs={[
          { id: 'vouchers', label: 'Vales de Diésel', badge: state.vouchers.length, icon: Fuel },
          { id: 'cards', label: 'Tarjetas Electrónicas', badge: state.cards.length, icon: CreditCard },
          { id: 'reconciliations', label: 'Conciliación de Cargas', badge: state.reconciliations.length, icon: FileCheck },
          { id: 'maneuvers', label: 'Vales de Maniobra', badge: state.maneuvers.length, icon: Truck },
          { id: 'audit', label: 'Bitácora de Auditoría', badge: state.auditLogs.length, icon: ShieldCheck },
        ]}
      />

      {state.activeTab === 'vouchers' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="w-full sm:w-72">
                <VortexInput
                  placeholder={t('Buscar por folio, chofer o unidad...')}
                  value={state.searchTerm}
                  onChange={(val) => state.setSearchTerm(val)}
                  leadingIcon={Search}
                />
              </div>
              <div className="w-56">
                <VortexSelect
                  aria-label={t('Filtrar por estatus de vale')}
                  value={state.statusFilter}
                  onChange={(val) => state.setStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estatus' },
                    { value: 'SOLICITADO', label: 'SOLICITADO' },
                    { value: 'AUTORIZADO', label: 'AUTORIZADO' },
                    { value: 'DESPACHADO', label: 'DESPACHADO' },
                    { value: 'CONCILIADO', label: 'CONCILIADO' },
                    { value: 'CANCELADO', label: 'CANCELADO' },
                  ]}
                />
              </div>
            </div>
            <VortexButton
              variant="primary"
              onClick={() => state.setShowCreateVoucherModal(true)}
              icon={Plus}
            >
              Nuevo Vale de Diésel
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredVouchers}
            columns={voucherColumns}
            keyExtractor={(v) => String(v.id)}
            emptyText="No se encontraron vales de combustible con los criterios seleccionados."
          />
        </div>
      )}

      {state.activeTab === 'cards' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div className="text-sm text-[var(--vtx-textMuted)]">
              Padrón corporativo de monederos Edenred, Efectivale, SiVale y Lowes asignados a flota.
            </div>
            <VortexButton
              variant="primary"
              onClick={() => state.setShowCreateCardModal(true)}
              icon={Plus}
            >
              Alta de Tarjeta
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {state.cards.map((c) => (
              <div
                key={c.id}
                className="p-5 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl shadow-sm space-y-3"
              >
                <div className="flex items-center justify-between">
                  <span className="px-2.5 py-0.5 text-xs font-semibold rounded-md bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
                    {c.cardProvider}
                  </span>
                  <VortexStatusBadge status={c.cardStatus} />
                </div>
                <div>
                  <div className="text-base font-bold text-[var(--vtx-textPrimary)] font-mono tracking-wider">
                    {c.cardNumber}
                  </div>
                  <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{c.cardAlias || 'Sin alias corporativo'}</div>
                </div>
                <div className="pt-2 border-t border-[var(--vtx-borderDefault)] text-xs space-y-1">
                  <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                    <span>{t('Operador:')}</span>
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">{c.assignedOperatorName || 'No Asignado'}</span>
                  </div>
                  <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                    <span>{t('Unidad:')}</span>
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">{c.assignedUnitCode || 'N/A'}</span>
                  </div>
                  <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                    <span>Límite Crédito:</span>
                    <span className="font-semibold text-[var(--vtx-semanticOkText)]">${c.creditLimit.toLocaleString('es-MX')}</span>
                  </div>
                </div>
                <div className="pt-2">
                  <VortexButton
                    variant="secondary"
                    size="sm"
                    className="w-full"
                    onClick={() => {
                      state.setSelectedCardForAssign(c);
                      state.setAssignData({
                        assignedOperatorId: c.assignedOperatorId,
                        assignedOperatorName: c.assignedOperatorName || '',
                        assignedUnitCode: c.assignedUnitCode || '',
                        dedicatedAccountName: c.dedicatedAccountName || 'Flota Primaria',
                      });
                      state.setShowAssignCardModal(true);
                    }}
                  >
                    Asignar Chofer / Unidad
                  </VortexButton>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {state.activeTab === 'reconciliations' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div className="text-sm text-[var(--vtx-textMuted)]">
              Validación volumétrica y fiscal de vales emitidos contra CFDIs y facturas de combustible.
            </div>
            <VortexButton
              variant="primary"
              onClick={() => state.setShowCreateReconciliationModal(true)}
              icon={Plus}
            >
              Nueva Conciliación CFDI
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.reconciliations}
            columns={reconciliationColumns}
            keyExtractor={(r) => String(r.id)}
            emptyText="No hay conciliaciones registradas."
          />
        </div>
      )}

      {state.activeTab === 'maneuvers' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div className="text-sm text-[var(--vtx-textMuted)]">
              Control y pago de maniobras de carga, descarga, enlonado y patio para cuadrillas.
            </div>
            <VortexButton
              variant="primary"
              onClick={() => state.setShowCreateManeuverModal(true)}
              icon={Plus}
            >
              Nuevo Vale de Maniobra
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.maneuvers}
            columns={maneuverColumns}
            keyExtractor={(m) => String(m.id)}
            emptyText="No hay vales de maniobra registrados."
          />
        </div>
      )}

      {state.activeTab === 'audit' && (
        <div className="space-y-4">
          <div className="text-sm text-[var(--vtx-textMuted)]">
            Historial de emisiones, autorizaciones y despachos de vales.
          </div>

          <VortexDataTable
            data={state.auditLogs}
            columns={auditColumns}
            keyExtractor={(a) => String(a.id)}
            emptyText="No hay eventos de auditoría registrados."
          />
        </div>
      )}

      <div className="pt-6 border-t border-[var(--vtx-borderDefault)]">
        <div className="flex items-center justify-between mb-3">
          <div className="flex items-center gap-2">
            <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider">
              Explorador Corporativo de Combustible
            </span>
            <span className="text-xs px-2 py-0.5 bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] rounded">
              Clave: {state.activeBrowserKey}
            </span>
          </div>
        </div>
        <DynamicBrowserGrid
          browserKey={state.activeBrowserKey}
          companyId={state.selectedCompanyId}
        />
      </div>
    </div>
  );
};
