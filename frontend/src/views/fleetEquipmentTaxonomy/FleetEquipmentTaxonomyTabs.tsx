import React from 'react';
import {
  Factory,
  Tag,
  Truck,
  Layers,
  Hash,
  Scale,
  PlusCircle,
  Search,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexInput,
  VortexDataTable,
  VortexSpinner,
 useVortexI18n, } from '../../components/vortex';
import {
  FleetEquipmentTaxonomyState,
  TaxonomyTab,
} from './useFleetEquipmentTaxonomyState';
import {
  manufacturersColumns,
  brandsColumns,
  modelsColumns,
  familiesColumns,
  seriesColumns,
  serialsColumns,
  cargoTypesColumns,
  fuelTargetsColumns,
} from './fleetEquipmentTaxonomyColumns';

export interface FleetEquipmentTaxonomyTabsProps {
  state: FleetEquipmentTaxonomyState;
}

export const FleetEquipmentTaxonomyTabs: React.FC<FleetEquipmentTaxonomyTabsProps> = ({ state }) => {
  const { t } = useVortexI18n();
  const filteredM = state.manufacturers.filter(
    (x) =>
      x.name.toLowerCase().includes(state.mFilter.toLowerCase()) ||
      x.code.toLowerCase().includes(state.mFilter.toLowerCase()) ||
      x.taxId.toLowerCase().includes(state.mFilter.toLowerCase())
  );

  const filteredB = state.brands.filter(
    (x) =>
      x.name.toLowerCase().includes(state.bFilter.toLowerCase()) ||
      x.code.toLowerCase().includes(state.bFilter.toLowerCase()) ||
      x.manufacturerName.toLowerCase().includes(state.bFilter.toLowerCase())
  );

  const filteredMod = state.models.filter(
    (x) =>
      x.commercialName.toLowerCase().includes(state.modFilter.toLowerCase()) ||
      x.modelCode.toLowerCase().includes(state.modFilter.toLowerCase()) ||
      x.brandName.toLowerCase().includes(state.modFilter.toLowerCase())
  );

  const filteredF = state.families.filter(
    (x) =>
      x.name.toLowerCase().includes(state.fFilter.toLowerCase()) ||
      x.code.toLowerCase().includes(state.fFilter.toLowerCase()) ||
      x.classificationGroup.toLowerCase().includes(state.fFilter.toLowerCase())
  );

  const filteredS = state.series.filter(
    (x) =>
      x.seriesCode.toLowerCase().includes(state.sFilter.toLowerCase()) ||
      x.modelCommercialName.toLowerCase().includes(state.sFilter.toLowerCase()) ||
      x.chassisPrefix.toLowerCase().includes(state.sFilter.toLowerCase())
  );

  const filteredC = state.cargoTypes.filter(
    (x) =>
      x.name.toLowerCase().includes(state.cFilter.toLowerCase()) ||
      x.code.toLowerCase().includes(state.cFilter.toLowerCase())
  );

  return (
    <>
      <VortexTabs
        tabs={[
          { id: 'fabricantes', label: 'Fabricantes OEM', icon: Factory },
          { id: 'marcas', label: 'Marcas y Segmentos', icon: Tag },
          { id: 'modelos', label: 'Modelos Vehiculares', icon: Truck },
          { id: 'familias', label: 'Familias de Refacciones', icon: Layers },
          { id: 'series_chasis', label: 'Series y Números de Chasis', icon: Hash },
          { id: 'cargas_rendimiento', label: 'Cargas y Rendimiento NOM-012', icon: Scale },
        ]}
        activeTab={state.activeTab}
        onChange={(tabId: string) => state.setActiveTab(tabId as TaxonomyTab)}
      />

      {state.loading ? (
        <div className="flex justify-center p-12">
          <VortexSpinner size="lg" />
        </div>
      ) : (
        <>
          {state.activeTab === 'fabricantes' && (
            <VortexBlockShell
              businessRulesKey="fleet"
              title={t('Catálogo Maestro de Fabricantes OEM de Flota y Componentes')}
              subtitle={t('Ensambladores certificados de tractocamiones, remolques y fabricantes de tren motriz Tier 1')}
              headerExtra={
                <div className="flex gap-2">
                  <div className="w-72">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Buscar fabricante, código o RFC...')}
                      value={state.mFilter}
                      onChange={(val) => state.setMFilter(val)}
                    />
                  </div>
                  <VortexButton
                    variant="primary"
                    size="sm"
                    onClick={() => state.setShowMModal(true)}
                    icon={PlusCircle}
                  >
                    Nuevo Fabricante
                  </VortexButton>
                </div>
              }
            >
              <VortexDataTable
                data={filteredM}
                columns={manufacturersColumns}
                emptyMessage="No se encontraron fabricantes OEM que coincidan con los criterios de búsqueda."
              />
            </VortexBlockShell>
          )}

          {state.activeTab === 'marcas' && (
            <VortexBlockShell
              title={t('Marcas de Equipo y Repuestos Homologados')}
              subtitle="Segmentos de mercado, tractocamiones clase 8, cajas secas, refrigeradas y telemetría"
              headerExtra={
                <div className="flex gap-2">
                  <div className="w-72">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Buscar marca o fabricante...')}
                      value={state.bFilter}
                      onChange={(val) => state.setBFilter(val)}
                    />
                  </div>
                  <VortexButton
                    variant="primary"
                    size="sm"
                    onClick={() => state.setShowBModal(true)}
                    icon={PlusCircle}
                  >
                    Nueva Marca
                  </VortexButton>
                </div>
              }
            >
              <VortexDataTable
                data={filteredB}
                columns={brandsColumns}
                emptyMessage="No se encontraron marcas de equipo que coincidan con la búsqueda."
              />
            </VortexBlockShell>
          )}

          {state.activeTab === 'modelos' && (
            <VortexBlockShell
              title={t('Modelos Especializados Vehiculares y Semirremolques')}
              subtitle={t('Especificaciones técnicas de planta, motorizaciones, configuración de ejes y peso bruto vehicular')}
              headerExtra={
                <div className="flex gap-2">
                  <div className="w-72">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Buscar modelo o motor...')}
                      value={state.modFilter}
                      onChange={(val) => state.setModFilter(val)}
                    />
                  </div>
                  <VortexButton
                    variant="primary"
                    size="sm"
                    onClick={() => state.setShowModModal(true)}
                    icon={PlusCircle}
                  >
                    Nuevo Modelo
                  </VortexButton>
                </div>
              }
            >
              <VortexDataTable
                data={filteredMod}
                columns={modelsColumns}
                emptyMessage="No se encontraron modelos vehiculares o semirremolques que coincidan con la búsqueda."
              />
            </VortexBlockShell>
          )}

          {state.activeTab === 'familias' && (
            <VortexBlockShell
              title={t('Familias de Refacciones, Partes e Insumos de Taller')}
              subtitle={t('Estructura contable, centros de costos y requerimientos de trazabilidad por lote/serie')}
              headerExtra={
                <div className="flex gap-2">
                  <div className="w-72">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Buscar familia o grupo...')}
                      value={state.fFilter}
                      onChange={(val) => state.setFFilter(val)}
                    />
                  </div>
                  <VortexButton
                    variant="primary"
                    size="sm"
                    onClick={() => state.setShowFModal(true)}
                    icon={PlusCircle}
                  >
                    Nueva Familia
                  </VortexButton>
                </div>
              }
            >
              <VortexDataTable
                data={filteredF}
                columns={familiesColumns}
                emptyMessage="No se encontraron familias de producto o refacciones."
              />
            </VortexBlockShell>
          )}

          {state.activeTab === 'series_chasis' && (
            <div className="space-y-6">
              <VortexBlockShell
                title="Series de Producción y Configuraciones de Planta"
                subtitle="Prefijos WMI de chasis, configuraciones de tren motriz, tabulador de precios y garantía base"
                headerExtra={
                  <div className="flex gap-2">
                    <div className="w-72">
                      <VortexInput
                        leadingIcon={Search}
                        placeholder={t('Buscar serie o modelo...')}
                        value={state.sFilter}
                        onChange={(val) => state.setSFilter(val)}
                      />
                    </div>
                    <VortexButton
                      variant="primary"
                      size="sm"
                      onClick={() => state.setShowSModal(true)}
                      icon={PlusCircle}
                    >
                      Nueva Serie
                    </VortexButton>
                  </div>
                }
              >
                <VortexDataTable
                  data={filteredS}
                  columns={seriesColumns}
                  emptyMessage="No se encontraron series de producción de chasis."
                />
              </VortexBlockShell>

              <VortexBlockShell
                title="Trazabilidad Individual de Números de Serie"
                subtitle="Rastreo de chasises, motores y componentes mayores instalados en flota activa"
                headerExtra={
                  <VortexButton
                    variant="cryo"
                    size="sm"
                    onClick={() => state.setShowSnModal(true)}
                    icon={PlusCircle}
                  >
                    Registrar Número de Serie
                  </VortexButton>
                }
              >
                <VortexDataTable
                  data={state.serialNumbers}
                  columns={serialsColumns}
                  emptyMessage="No se tienen registros individuales de números de serie."
                />
              </VortexBlockShell>
            </div>
          )}

          {state.activeTab === 'cargas_rendimiento' && (
            <div className="space-y-6">
              <VortexBlockShell
                title={t('Clasificación de Tipos de Carga para Despacho de Flete')}
                subtitle="Requerimientos de temperatura, seguros, certificaciones HAZMAT y claves fiscales SAT"
                headerExtra={
                  <div className="flex gap-2">
                    <div className="w-72">
                      <VortexInput
                        leadingIcon={Search}
                        placeholder={t('Buscar tipo de carga...')}
                        value={state.cFilter}
                        onChange={(val) => state.setCFilter(val)}
                      />
                    </div>
                    <VortexButton
                      variant="primary"
                      size="sm"
                      onClick={() => state.setShowCargoModal(true)}
                      icon={PlusCircle}
                    >
                      Nuevo Tipo de Carga
                    </VortexButton>
                  </div>
                }
              >
                <VortexDataTable
                  data={filteredC}
                  columns={cargoTypesColumns}
                  emptyMessage="No se tienen clasificaciones de carga registradas."
                />
              </VortexBlockShell>

              <VortexBlockShell
                title={t('Configuraciones Físico-Mecánicas de Unidades Activas (NOM-012-SCT-2-2017)')}
                subtitle="Pesos y dimensiones máximas autorizadas, número de ejes, llantas y configuraciones diferenciadas"
              >
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                  {state.vehicleConfigs.map((vc) => (
                    <div
                      key={vc.id}
                      className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-4 space-y-3"
                    >
                      <div className="flex justify-between items-start">
                        <div>
                          <div className="text-lg font-bold font-mono text-[var(--vtx-semanticCryoText)]">{vc.code}</div>
                          <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{vc.description}</div>
                        </div>
                        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
                          {vc.maxGrossWeightTon} Ton
                        </span>
                      </div>
                      <div className="text-xs text-[var(--vtx-textMuted)] bg-[var(--vtx-bgCanvas)] p-2.5 rounded border border-[var(--vtx-borderDefault)]">
                        {vc.sctNom012Classification}
                      </div>
                      <div className="grid grid-cols-2 gap-2 text-xs pt-1 border-t border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]">
                        <div>
                          <span className="text-[var(--vtx-textMuted)]">Total Ejes:</span>{' '}
                          <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{vc.totalAxles}</span>
                        </div>
                        <div>
                          <span className="text-[var(--vtx-textMuted)]">Total Neumáticos:</span>{' '}
                          <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{vc.totalTires}</span>
                        </div>
                        <div className="col-span-2">
                          <span className="text-[var(--vtx-textMuted)]">Permiso Especial:</span>{' '}
                          <span className={vc.requiresSctSpecialPermit ? 'text-[var(--vtx-semanticWarnText)] font-semibold' : 'text-[var(--vtx-textMuted)]'}>
                            {vc.requiresSctSpecialPermit ? 'Requerido (Full NOM-012)' : 'No Requerido'}
                          </span>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              </VortexBlockShell>

              <VortexBlockShell
                title={t('Metas de Rendimiento y Tabulador Tarifario por Año/Modelo')}
                subtitle={t('Línea base de consumo diésel (km/litro), metas cargado/vacío y cobro por kilómetro')}
                headerExtra={
                  <VortexButton
                    variant="cryo"
                    size="sm"
                    onClick={() => state.setShowFuelModal(true)}
                    icon={PlusCircle}
                  >
                    Nueva Meta Rendimiento
                  </VortexButton>
                }
              >
                <VortexDataTable
                  data={state.fuelTargets}
                  columns={fuelTargetsColumns}
                  emptyMessage="No hay parámetros de rendimiento por año/modelo."
                />
              </VortexBlockShell>
            </div>
          )}
        </>
      )}
    </>
  );
};
