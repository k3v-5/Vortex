import React, { useState, useMemo } from 'react';
import {
  VortexButton,
  VortexKpiCard,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  GeographicTerritoryTab,
  GeographicTerritoryViewProps,
  LogisticsCorridorDto,
} from './types';
import { useGeographicTerritoryForms } from './useGeographicTerritoryForms';
import { useGeographicTerritoryOperations } from './useGeographicTerritoryOperations';
import {
  getStateColumns,
  getMunicipalityColumns,
  getCoordinateColumns,
  getCorridorColumns,
  getSoilTypeColumns,
  getAddressColumns,
} from './geographicTerritoryColumns';
import { CountriesAndStatesTab } from './CountriesAndStatesTab';
import { MunicipalitiesAndPostalCodesTab } from './MunicipalitiesAndPostalCodesTab';
import { GeocodingAndGpsTab } from './GeocodingAndGpsTab';
import { CorridorsAndRoutesTab } from './CorridorsAndRoutesTab';
import { SoilAndTerrainTab } from './SoilAndTerrainTab';
import { AddressesAndYardsTab } from './AddressesAndYardsTab';
import { GeographicTerritoryModals } from './GeographicTerritoryModals';
import {
  Globe,
  MapPin,
  Navigation,
  Route,
  Compass,
  RefreshCw,
  AlertTriangle,
  Layers,
  Building,
} from 'lucide-react';

export const GeographicTerritoryView: React.FC<GeographicTerritoryViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<GeographicTerritoryTab>('paises_estados');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const dynamicCompanyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` },
    ];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = async (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
    if (switchCompany) {
      await switchCompany(id);
    }
    await ops.loadData();
  };

  const forms = useGeographicTerritoryForms();
  const ops = useGeographicTerritoryOperations(forms);

  const stateColumns = useMemo(() => getStateColumns(), []);
  const municipalityColumns = useMemo(() => getMunicipalityColumns(), []);
  const coordinateColumns = useMemo(() => getCoordinateColumns(), []);
  const corridorColumns = useMemo(
    () =>
      getCorridorColumns((cor: LogisticsCorridorDto) => {
        forms.setSelectedCorridorToSwitch(cor);
        forms.setShowSwitchModal(true);
      }),
    [forms]
  );
  const soilTypeColumns = useMemo(() => getSoilTypeColumns(), []);
  const addressColumns = useMemo(() => getAddressColumns(), []);

  const filteredStates = useMemo(
    () => ops.states.filter((s) => s.countryCode === ops.selectedCountryCode),
    [ops.states, ops.selectedCountryCode]
  );

  return (
    <PermissionGuard screenKey="Master.CountryrecordManagement">
      <VortexBlockShell
        blockId="blk-geographicterritory"
        code="MST-08"
        title={t('Catálogos Geográficos, Territoriales SAT y Geocodificación')}
        subtitle={t('Gobernanza Maestra y Territorio · Homologación de Países (ISO 3166-1), Estados y Municipios SAT/INEGI, Códigos Postales SEPOMEX, Corredores Logísticos y Georreferenciación GPS')}
        businessRulesKey="Master.GeographicTerritory"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {dynamicCompanyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
                    `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={ops.loadData}
              loading={ops.loading} disabled={ops.loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {ops.error && (
            <div className="p-4 rounded-lg bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] flex items-center justify-between text-[var(--vtx-semanticCritText)]">
              <div className="flex items-center gap-2">
                <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
                <span>{ops.error}</span>
              </div>
              <VortexButton variant="ghost" size="sm" onClick={() => ops.setError(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-6 gap-4">
            <VortexKpiCard
              code="KPI-GEO-01"
              title="Países Homologados"
              value={ops.kpis?.totalCountries ?? 0}
              delta="ISO 3166-1 SAT"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-GEO-02"
              title={t('Entidades Federativas')}
              value={ops.kpis?.totalStates ?? 0}
              delta="Estados SAT"
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="KPI-GEO-03"
              title={t('Municipios / Demarcaciones')}
              value={ops.kpis?.totalMunicipalities ?? 0}
              delta="Municipios INEGI"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-GEO-04"
              title={t('Códigos Postales SEPOMEX')}
              value={ops.kpis?.totalPostalCodes ?? 0}
              delta="Códigos Postales SAT"
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="KPI-GEO-05"
              title={t('Corredores Logísticos')}
              value={ops.kpis?.totalActiveCorridors ?? 0}
              delta="Red Carretera SCT"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-GEO-06"
              title={t('Direcciones Geocodificadas')}
              value={ops.kpis?.totalGeocodedAddresses ?? 0}
              delta="Precisión Geodésica GPS"
              deltaStatus="ok"
            />
          </div>

          <VortexTabs
            activeTab={activeTab}
            onChange={(tab) => setActiveTab(tab as GeographicTerritoryTab)}
            tabs={[
              { id: 'paises_estados', label: 'Países y Estados SAT', icon: Globe },
              { id: 'municipios_cp', label: 'Municipios y CPs SEPOMEX', icon: MapPin },
              { id: 'geocodificacion_gps', label: 'Geocodificación & GPS', icon: Compass },
              { id: 'corredores_rutas', label: 'Corredores Logísticos & Red SCT', icon: Route },
              { id: 'suelos_pavimento', label: 'Tipos de Suelo y Terreno', icon: Layers },
              { id: 'direcciones_patios', label: 'Direcciones Georreferenciadas & Patios', icon: Navigation },
            ]}
          />

          {ops.loading ? (
            <div className="py-20 flex flex-col items-center justify-center gap-3">
              <VortexSpinner size="lg" />
              <p className="text-sm text-[var(--vtx-textSecondary)]">
                Cargando catálogos territoriales y cartografía...
              </p>
            </div>
          ) : (
            <>
              {activeTab === 'paises_estados' && (
                <CountriesAndStatesTab
                  countries={ops.countries}
                  selectedCountryCode={ops.selectedCountryCode}
                  onSelectCountryCode={ops.setSelectedCountryCode}
                  filteredStates={filteredStates}
                  stateColumns={stateColumns}
                  onOpenCountryModal={() => forms.setShowCountryModal(true)}
                  onOpenStateModal={() => forms.setShowStateModal(true)}
                />
              )}

              {activeTab === 'municipios_cp' && (
                <MunicipalitiesAndPostalCodesTab
                  postalSearch={ops.postalSearch}
                  setPostalSearch={ops.setPostalSearch}
                  onLookupPostal={ops.handleLookupPostal}
                  lookupLoading={ops.lookupLoading}
                  lookupResult={ops.lookupResult}
                  municipalities={ops.municipalities}
                  municipalityColumns={municipalityColumns}
                  onOpenSettlementModal={() => forms.setShowSettlementModal(true)}
                />
              )}

              {activeTab === 'geocodificacion_gps' && (
                <GeocodingAndGpsTab
                  coordinates={ops.coordinates}
                  coordinateColumns={coordinateColumns}
                  onOpenCoordinatesModal={() => forms.setShowCoordinatesModal(true)}
                />
              )}

              {activeTab === 'corredores_rutas' && (
                <CorridorsAndRoutesTab
                  corridors={ops.corridors}
                  corridorColumns={corridorColumns}
                  onOpenCorridorModal={() => forms.setShowCorridorModal(true)}
                />
              )}

              {activeTab === 'suelos_pavimento' && (
                <SoilAndTerrainTab
                  soilTypes={ops.soilTypes}
                  soilTypeColumns={soilTypeColumns}
                  onOpenSoilModal={() => forms.setShowSoilModal(true)}
                />
              )}

              {activeTab === 'direcciones_patios' && (
                <AddressesAndYardsTab
                  addresses={ops.addresses}
                  addressColumns={addressColumns}
                  onOpenAddressModal={() => forms.setShowAddressModal(true)}
                />
              )}
            </>
          )}

          <GeographicTerritoryModals forms={forms} ops={ops} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
