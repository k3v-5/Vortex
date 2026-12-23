import React, { useMemo } from 'react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  Fuel,
  FileText,
  AlertTriangle,
  UploadCloud,
  Send,
  MapPin,
  Plus,
  RefreshCw,
  Hash,
} from 'lucide-react';
import type { FuelAndDieselState, FuelAndDieselTab } from './useFuelAndDieselState';
import type { FuelAndDieselOperations } from './useFuelAndDieselOperations';
import {
  getVouchersColumns,
  getChargesColumns,
  getReconciliationColumns,
  getLayoutsColumns,
  getDispersionColumns,
  getProviderName,
} from './fuelAndDieselColumns';

interface FuelAndDieselTabsProps {
  state: FuelAndDieselState;
  ops: FuelAndDieselOperations;
}

export const FuelAndDieselTabs: React.FC<FuelAndDieselTabsProps> = ({ state, ops }) => {
  const { t: vt } = useVortexI18n();
  const vouchersColumns = useMemo(() => getVouchersColumns(state), [state]);
  const chargesColumns = useMemo(() => getChargesColumns(), []);
  const reconciliationColumns = useMemo(() => getReconciliationColumns(), []);
  const layoutsColumns = useMemo(() => getLayoutsColumns(), []);
  const dispersionColumns = useMemo(() => getDispersionColumns(state), [state]);

  return (
    <>
      <VortexTabs
        tabs={[
          { id: 'vouchers', label: 'Vales Electrónicos de Diésel', icon: Fuel, badge: `${state.vouchers.length}` },
          { id: 'charges', label: 'Cargas y Consumos en Ruta', icon: FileText, badge: `${state.charges.length}` },
          { id: 'reconciliation', label: 'Conciliación Vales vs Cargas', icon: AlertTriangle, badge: `${state.reconciliations.length}` },
          { id: 'layouts', label: 'Lotes Layout de Proveedores', icon: UploadCloud, badge: `${state.layoutBatches.length}` },
          { id: 'dispersion', label: 'Dispersión a Liquidación', icon: Send },
          { id: 'stations', label: 'Estaciones en Convenio', icon: MapPin, badge: `${state.stations.length}` },
        ]}
        activeTab={state.activeTab}
        onChange={(t) => state.setActiveTab(t as FuelAndDieselTab)}
      />

      <div className="mt-4">
        {state.activeTab === 'vouchers' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <div className="flex flex-col md:flex-row justify-between items-center gap-3 pb-4 border-b border-[var(--vtx-borderDefault)]">
              <div className="flex flex-wrap items-center gap-3 w-full md:w-auto">
                <div className="w-full md:w-80">
                  <VortexInput
                    placeholder={vt('Buscar por folio, unidad, chofer o estación...')}
                    value={state.searchTerm}
                    onChange={(val) => state.setSearchTerm(val)}
                  />
                </div>
                <div className="w-48">
                  <VortexSelect
                    value={state.voucherStatusFilter}
                    onChange={(val) => state.setVoucherStatusFilter(val)}
                    options={[
                      { value: 'ALL', label: 'Todos los Estatus' },
                      { value: '1', label: 'Borrador' },
                      { value: '2', label: 'Emitido (Por Autorizar)' },
                      { value: '3', label: 'Autorizado' },
                      { value: '4', label: 'Surtido en Estación' },
                      { value: '5', label: 'Conciliado' },
                      { value: '6', label: 'Cancelado' },
                    ]}
                  />
                </div>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={ops.loadData}
                  icon={RefreshCw}
                >
                  
                  {vt('Actualizar')}
                </VortexButton>
              </div>

              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => state.setShowCreateVoucherModal(true)}
                icon={Plus}
              >
                Nuevo Vale Electrónico
              </VortexButton>
            </div>

            <div className="mt-4">
              <VortexDataTable
                columns={vouchersColumns}
                data={state.filteredVouchers}
                emptyText="No se encontraron vales de combustible con los filtros aplicados."
              />
            </div>
          </div>
        )}

        {state.activeTab === 'charges' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <div className="flex flex-col md:flex-row justify-between items-center gap-3 pb-4 border-b border-[var(--vtx-borderDefault)]">
              <div className="flex flex-wrap items-center gap-3 w-full md:w-auto">
                <div className="w-full md:w-80">
                  <VortexInput
                    placeholder={vt('Buscar por ticket, folio, unidad...')}
                    value={state.searchTerm}
                    onChange={(val) => state.setSearchTerm(val)}
                  />
                </div>
                <div className="w-48">
                  <VortexSelect
                    value={state.chargeStatusFilter}
                    onChange={(val) => state.setChargeStatusFilter(val)}
                    options={[
                      { value: 'ALL', label: 'Todos los Estatus' },
                      { value: '1', label: 'Pendiente Conciliación' },
                      { value: '2', label: 'Conciliado Parcial' },
                      { value: '3', label: 'Conciliado Total' },
                      { value: '4', label: 'Dispersado a Liquidación' },
                      { value: '5', label: 'Observado / Rechazado' },
                    ]}
                  />
                </div>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={ops.loadData}
                  icon={RefreshCw}
                >
                  
                  {vt('Actualizar')}
                </VortexButton>
              </div>

              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => state.setShowRegisterChargeModal(true)}
                icon={Plus}
              >
                Registrar Carga Manual
              </VortexButton>
            </div>

            <div className="mt-4">
              <VortexDataTable
                columns={chargesColumns}
                data={state.filteredCharges}
                emptyText="No se encontraron cargas de combustible registradas."
              />
            </div>
          </div>
        )}

        {state.activeTab === 'reconciliation' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <div className="flex justify-between items-center pb-4 border-b border-[var(--vtx-borderDefault)]">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Mesa de Auditoría y Conciliación de Vales vs Cargas</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Comparativa de litros autorizados vs litros despachados en ticket con control de varianzas.</p>
              </div>

              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => state.setShowReconcileModal(true)}
                icon={Plus}
              >
                Nueva Conciliación Vale vs Carga
              </VortexButton>
            </div>

            <div className="mt-4">
              <VortexDataTable
                columns={reconciliationColumns}
                data={state.reconciliations}
                emptyText="No se registran eventos de conciliación."
              />
            </div>
          </div>
        )}

        {state.activeTab === 'layouts' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <div className="flex justify-between items-center pb-4 border-b border-[var(--vtx-borderDefault)]">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Lotes de Importación Masiva de Layouts Electrónicos</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Carga y conciliación automática con layout de proveedores autorizados (Edenred, Efectivale, Pemex).</p>
              </div>

              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => state.setShowImportLayoutModal(true)}
                icon={UploadCloud}
              >
                Importar Layout Masivo
              </VortexButton>
            </div>

            <div className="mt-4">
              <VortexDataTable
                columns={layoutsColumns}
                data={state.layoutBatches}
                emptyText="No hay lotes de layout importados."
              />
            </div>
          </div>
        )}

        {state.activeTab === 'dispersion' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <div className="flex justify-between items-center pb-4 border-b border-[var(--vtx-borderDefault)]">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Dispersión de Consumos de Diésel a Liquidaciones de Operador</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Seleccione las cargas conciliadas para trasladarlas al folio de liquidación de viaje activo.</p>
              </div>

              <div className="flex items-center gap-3">
                <span className="text-xs font-bold text-[var(--vtx-textSecondary)]">
                  {state.selectedChargesForDispersion.length} cargas seleccionadas
                </span>
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => state.setShowDisperseModal(true)}
                  disabled={state.selectedChargesForDispersion.length === 0}
                  icon={Send}
                >
                  Dispersar a Liquidación
                </VortexButton>
              </div>
            </div>

            <div className="mt-4">
              <VortexDataTable
                columns={dispersionColumns}
                data={state.charges}
                emptyText="No hay consumos disponibles para dispersión."
              />
            </div>
          </div>
        )}

        {state.activeTab === 'stations' && (
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
            <div className="flex justify-between items-center pb-4 border-b border-[var(--vtx-borderDefault)]">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Red de Estaciones de Servicio y Gasolineras en Convenio</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Catálogo georreferenciado de estaciones, precios pactados de diésel/urea y descuentos corporativos por litro.</p>
              </div>

              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => state.setShowStationModal(true)}
                icon={Plus}
              >
                Nueva Estación Convenio
              </VortexButton>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mt-4">
              {state.stations.map((st) => (
                <div
                  key={st.id}
                  className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-4 shadow-sm hover:border-[var(--vtx-semanticWarnBorder)] transition flex flex-col justify-between"
                >
                  <div>
                    <div className="flex items-start justify-between">
                      <div>
                        <div className="text-xs font-mono text-[var(--vtx-textMuted)]">{st.stationCode}</div>
                        <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm mt-0.5">{st.name}</h4>
                        <div className="text-xs text-[var(--vtx-textSecondary)]">{st.corporateName}</div>
                      </div>
                      <span
                        className={`px-2 py-0.5 text-[10px] font-bold rounded ${
                          st.isActive ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                        }`}
                      >
                        {st.isActive ? 'ACTIVO' : 'INACTIVO'}
                      </span>
                    </div>

                    <div className="mt-3 space-y-1 text-xs text-[var(--vtx-textSecondary)]">
                      <div className="flex items-center gap-1.5">
                        <MapPin className="w-3.5 h-3.5 text-[var(--vtx-textMuted)] flex-shrink-0" />
                        <span className="truncate">{st.address}, {st.city}, {st.state}</span>
                      </div>
                      <div className="flex items-center gap-1.5">
                        <Hash className="w-3.5 h-3.5 text-[var(--vtx-textMuted)] flex-shrink-0" />
                        <span>{vt('RFC:')} {st.taxIdRfc}</span>
                      </div>
                      {st.contactPhone && (
                        <div className="text-[var(--vtx-textMuted)]">Tel: {st.contactPhone}</div>
                      )}
                    </div>

                    <div className="mt-3 pt-3 border-t border-[var(--vtx-borderDefault)] grid grid-cols-3 gap-2 text-center">
                      <div className="bg-[var(--vtx-semanticWarnBg)] p-1.5 rounded">
                        <div className="text-[10px] text-[var(--vtx-semanticWarnText)] font-semibold">P. Diésel</div>
                        <div className="text-xs font-bold text-[var(--vtx-semanticWarnText)]">${st.agreedDieselPrice.toFixed(2)}</div>
                      </div>
                      <div className="bg-[var(--vtx-semanticCryoBg)] p-1.5 rounded">
                        <div className="text-[10px] text-[var(--vtx-semanticCryoText)] font-semibold">P. Urea</div>
                        <div className="text-xs font-bold text-[var(--vtx-semanticCryoText)]">${st.agreedUreaPrice.toFixed(2)}</div>
                      </div>
                      <div className="bg-[var(--vtx-semanticOkBg)] p-1.5 rounded">
                        <div className="text-[10px] text-[var(--vtx-semanticOkText)] font-semibold">Desc/Litro</div>
                        <div className="text-xs font-bold text-[var(--vtx-semanticOkText)]">${st.corporateDiscountPerLiter.toFixed(2)}</div>
                      </div>
                    </div>
                  </div>

                  <div className="mt-3 pt-2 text-[10px] text-[var(--vtx-textMuted)] flex items-center justify-between">
                    <span>Horario: {st.operatingHours || '24 hrs'}</span>
                    <span>{getProviderName(st.providerType)}</span>
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}
      </div>
    </>
  );
};
