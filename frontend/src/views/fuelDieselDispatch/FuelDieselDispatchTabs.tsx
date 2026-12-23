import React, { useMemo } from 'react';
import {
  Fuel,
  Truck,
  MapPin,
  FileText,
  Activity,
  Search,
  Filter,
  Plus,
  ShieldCheck,
  CreditCard,
} from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTabs,
  VortexDataTable,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import type {
  FuelDispatchVoucherDto,
  FuelLoadingEventDto,
  FuelPriceAgreementDto,
  FuelInvoiceConciliationMatchDto,
} from '../../types/modular-engine';
import type { FuelDieselDispatchState, FuelDieselDispatchTab } from './useFuelDieselDispatchState';
import {
  getVoucherColumns,
  getLoadingColumns,
  getAgreementColumns,
  getConciliationColumns,
} from './fuelDieselDispatchColumns';

interface FuelDieselDispatchTabsProps {
  state: FuelDieselDispatchState;
  onAuthorizeVoucher: (v: FuelDispatchVoucherDto) => void;
  onCancelVoucher: (id: number) => void;
  onConciliateLoading: (l: FuelLoadingEventDto) => void;
  onPassToCxp: (id: number) => void;
}

export const FuelDieselDispatchTabs: React.FC<FuelDieselDispatchTabsProps> = ({
  state,
  onAuthorizeVoucher,
  onCancelVoucher,
  onConciliateLoading,
  onPassToCxp,
}) => {
  const { t: vt } = useVortexI18n();
  const voucherColumns = useMemo(
    () => getVoucherColumns(onAuthorizeVoucher, onCancelVoucher),
    [onAuthorizeVoucher, onCancelVoucher]
  );

  const loadingColumns = useMemo(
    () => getLoadingColumns(onConciliateLoading),
    [onConciliateLoading]
  );

  const agreementColumns = useMemo(() => getAgreementColumns(), []);

  const conciliationColumns = useMemo(
    () => getConciliationColumns(onPassToCxp),
    [onPassToCxp]
  );

  const filteredVouchers = useMemo(() => {
    return state.vouchers.filter((v) => {
      const matchesSearch =
        v.folio.toLowerCase().includes(state.searchFilter.toLowerCase()) ||
        v.vehicleCode.toLowerCase().includes(state.searchFilter.toLowerCase()) ||
        v.driverFullName.toLowerCase().includes(state.searchFilter.toLowerCase()) ||
        v.gasStationName.toLowerCase().includes(state.searchFilter.toLowerCase()) ||
        v.tripFolio.toLowerCase().includes(state.searchFilter.toLowerCase());

      const matchesStatus =
        state.statusFilter === 'TODOS' || v.status === state.statusFilter;
      return matchesSearch && matchesStatus;
    });
  }, [state.vouchers, state.searchFilter, state.statusFilter]);

  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={state.activeTab}
        onChange={(tabId) => state.setActiveTab(tabId as FuelDieselDispatchTab)}
        tabs={[
          { id: 'vouchers', label: `Vales de Combustible (${state.vouchers.length})`, icon: Fuel },
          { id: 'loadings', label: `Cargas en Ruta & Bitácoras (${state.loadings.length})`, icon: Truck },
          { id: 'stations', label: `Estaciones & Convenios (${state.stations.length})`, icon: MapPin },
          { id: 'conciliation', label: `Conciliación SAT vs CXP (${state.conciliations.length})`, icon: FileText },
          { id: 'telemetryEcm', label: `Odómetro vs Telemetría ECM (${state.telemetries.length})`, icon: Activity },
        ]}
      />

      {state.activeTab === 'vouchers' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div className="flex items-center gap-2 w-full sm:w-auto">
              <div className="w-full sm:w-80">
                <VortexInput
                  leadingIcon={Search}
                  placeholder={vt('Buscar vale por folio, unidad, operador o estación...')}
                  value={state.searchFilter}
                  onChange={(val) => state.setSearchFilter(val)}
                />
              </div>
            </div>

            <div className="flex items-center gap-2 w-full sm:w-auto justify-end">
              <Filter className="w-4 h-4 text-[var(--vtx-textSecondary)]" />
              <VortexSelect
                value={state.statusFilter}
                onChange={(val) => state.setStatusFilter(val)}
                options={[
                  { value: 'TODOS', label: 'Todos los Estatus' },
                  { value: 'EMITIDO', label: 'EMITIDO' },
                  { value: 'AUTORIZADO', label: 'AUTORIZADO' },
                  { value: 'SURTIDO', label: 'SURTIDO' },
                  { value: 'CANCELADO', label: 'CANCELADO' },
                ]}
              />
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => state.setIsNewVoucherModalOpen(true)}
              >
                
                {vt('Emitir Vale')}
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            data={filteredVouchers}
            columns={voucherColumns}
            keyExtractor={(v: FuelDispatchVoucherDto) => String(v.id)}
            emptyMessage="No se encontraron vales de combustible"
          />
        </div>
      )}

      {state.activeTab === 'loadings' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Registro de Cargas en Ruta & Bitácoras
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)]">
                Historial de despachos físicos, tickets de bomba, tarjetas de combustible y cálculo de rendimiento por carga
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setIsNewLoadingModalOpen(true)}
            >
              Registrar Carga en Ruta
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.loadings}
            columns={loadingColumns}
            keyExtractor={(l: FuelLoadingEventDto) => String(l.id)}
            emptyMessage="No hay cargas registradas"
          />
        </div>
      )}

      {state.activeTab === 'stations' && (
        <div className="space-y-6">
          <div className="flex items-center justify-between bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Red de Estaciones de Servicio & Gasolineras Autorizadas
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)]">
                Catálogo de proveedores certificados por CRE, geolocalización en autopistas y políticas de crédito
              </p>
            </div>
            <div className="flex gap-2">
              <VortexButton
                variant="secondary"
                icon={Plus}
                onClick={() => state.setIsNewAgreementModalOpen(true)}
              >
                Nuevo Convenio de Precio
              </VortexButton>
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => state.setIsNewStationModalOpen(true)}
              >
                Registrar Estación
              </VortexButton>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {state.stations.map((s) => (
              <div
                key={s.id}
                className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-4 space-y-3 shadow-sm hover:border-[var(--vtx-accentPrimary)] transition-colors"
              >
                <div className="flex items-start justify-between">
                  <div>
                    <span className="text-xs font-mono font-bold text-[var(--vtx-accentPrimary)]">
                      {s.stationCode}
                    </span>
                    <h4 className="font-semibold text-base text-[var(--vtx-textPrimary)] mt-0.5">
                      {s.stationName}
                    </h4>
                  </div>
                  <VortexStatusBadge
                    status={s.isActive ? 'SUCCESS' : 'ERROR'}
                    labelOverride={s.isActive ? 'ACTIVA' : 'INACTIVA'}
                  />
                </div>

                <div className="text-xs space-y-1 text-[var(--vtx-textSecondary)]">
                  <p className="flex items-center gap-1.5">
                    <MapPin className="w-3.5 h-3.5 text-[var(--vtx-accentPrimary)] flex-shrink-0" />
                    <span>{s.highwayLocation}, {s.state}</span>
                  </p>
                  <p className="flex items-center gap-1.5">
                    <ShieldCheck className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)] flex-shrink-0" />
                    <span>CRE: {s.crePermitNumber}</span>
                  </p>
                  <p className="flex items-center gap-1.5 font-mono">
                    <CreditCard className="w-3.5 h-3.5 flex-shrink-0" />
                    <span>{vt('RFC:')} {s.supplierRfc} ({s.supplierCommercialName})</span>
                  </p>
                </div>

                <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex flex-wrap gap-2 text-[11px]">
                  {s.hasDirectCreditAgreement && (
                    <span className="bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] px-2 py-0.5 rounded font-medium">
                      Crédito Directo
                    </span>
                  )}
                  {s.acceptsElectronicCard && (
                    <span className="bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-2 py-0.5 rounded font-medium">
                      Tarjeta Electrónica
                    </span>
                  )}
                  {s.acceptsVoucherPaper && (
                    <span className="bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] px-2 py-0.5 rounded font-medium">
                      Vale Físico
                    </span>
                  )}
                </div>
              </div>
            ))}
          </div>

          <div className="mt-6 space-y-3">
            <h4 className="text-sm font-semibold uppercase tracking-wider text-[var(--vtx-textSecondary)]">
              Convenios Mayoristas & Tarifas Negociadas
            </h4>
            <VortexDataTable
              data={state.agreements}
              columns={agreementColumns}
              keyExtractor={(a: FuelPriceAgreementDto) => String(a.id)}
              emptyMessage="No hay convenios mayoristas registrados"
            />
          </div>
        </div>
      )}

      {state.activeTab === 'conciliation' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Mesa de Conciliación de Facturas SAT vs Despacho Físico
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)]">
                Cruce de comprobantes CFDI 4.0 contra registros de bomba, validación de tolerancias de precio y pase contable a CXP
              </p>
            </div>
          </div>

          <VortexDataTable
            data={state.conciliations}
            columns={conciliationColumns}
            keyExtractor={(c: FuelInvoiceConciliationMatchDto) => String(c.id)}
            emptyMessage="No hay conciliaciones registradas"
          />
        </div>
      )}

      {state.activeTab === 'telemetryEcm' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Auditoría Cruzada: Odómetro / Bomba vs Telemetría ECM
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)]">
                Detección automática de anomalías en consumo de combustible, sustracciones no autorizadas y calibración de flota
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setIsNewEcmModalOpen(true)}
            >
              Registrar Lectura ECM
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {state.telemetries.map((t) => (
              <div
                key={t.id}
                className={`bg-[var(--vtx-bgSurface)] border rounded-lg p-5 space-y-3 shadow-sm ${
                  t.deviationSeverity === 'ALERTA_CRITICA'
                    ? 'border-[var(--vtx-semanticCritBorder)] bg-[var(--vtx-semanticCritBg)]'
                    : 'border-[var(--vtx-borderDefault)]'
                }`}
              >
                <div className="flex items-start justify-between">
                  <div>
                    <span className="text-xs font-mono font-bold text-[var(--vtx-accentPrimary)]">
                      {t.vehicleCode} - {t.tripFolio}
                    </span>
                    <h4 className="font-semibold text-base text-[var(--vtx-textPrimary)]">
                      {t.driverFullName}
                    </h4>
                  </div>
                  <VortexStatusBadge
                    status={
                      t.deviationSeverity === 'NORMAL'
                        ? 'SUCCESS'
                        : t.deviationSeverity === 'ALERTA_CRITICA'
                        ? 'ERROR'
                        : 'WARNING'
                    }
                    labelOverride={t.deviationSeverity}
                  />
                </div>

                <div className="grid grid-cols-2 gap-3 bg-[var(--vtx-bgCanvas)] p-3 rounded border border-[var(--vtx-borderDefault)] text-xs">
                  <div>
                    <span className="text-[var(--vtx-textSecondary)] block">Litros Despachados (Bomba)</span>
                    <span className="font-semibold text-sm">{t.actualPumpLoadedLiters.toFixed(1)} L</span>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textSecondary)] block">Litros Computadora (ECM)</span>
                    <span className="font-semibold text-sm">{t.ecmFuelConsumedLiters.toFixed(1)} L</span>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textSecondary)] block">{vt('Variación Neta')}</span>
                    <span className={`font-bold ${t.varianceLiters > 50 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textPrimary)]'}`}>
                      {t.varianceLiters.toFixed(1)} L ({t.variancePercentage.toFixed(1)}%)
                    </span>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textSecondary)] block">Rendimiento ECM / Calc</span>
                    <span className="font-mono font-semibold">
                      {t.ecmEfficiencyKmL.toFixed(2)} vs {t.calculatedEfficiencyKmL.toFixed(2)} km/L
                    </span>
                  </div>
                </div>

                {t.diagnosticNotes && (
                  <p className="text-xs text-[var(--vtx-textSecondary)] italic">
                    "{t.diagnosticNotes}"
                  </p>
                )}
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
};
