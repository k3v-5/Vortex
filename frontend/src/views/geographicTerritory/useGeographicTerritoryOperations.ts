import { useState, useEffect } from 'react';
import { api } from '../../api/client';
import {
  CountryDto,
  StateProvinceDto,
  MunicipalityDto,
  PostalCodeLookupResultDto,
  GeographicCoordinatesDto,
  LogisticsCorridorDto,
  SoilTerrainTypeDto,
  GeographicAddressDto,
  GeographicKpisDto,
} from './types';
import { useGeographicTerritoryForms } from './useGeographicTerritoryForms';

export const useGeographicTerritoryOperations = (
  forms: ReturnType<typeof useGeographicTerritoryForms>
) => {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<GeographicKpisDto | null>(null);

  const [countries, setCountries] = useState<CountryDto[]>([]);
  const [states, setStates] = useState<StateProvinceDto[]>([]);
  const [selectedCountryCode, setSelectedCountryCode] = useState<string>('MEX');

  const [municipalities, setMunicipalities] = useState<MunicipalityDto[]>([]);
  const [postalSearch, setPostalSearch] = useState<string>('64000');
  const [lookupResult, setLookupResult] = useState<PostalCodeLookupResultDto | null>(null);
  const [lookupLoading, setLookupLoading] = useState<boolean>(false);

  const [coordinates, setCoordinates] = useState<GeographicCoordinatesDto[]>([]);
  const [corridors, setCorridors] = useState<LogisticsCorridorDto[]>([]);
  const [soilTypes, setSoilTypes] = useState<SoilTerrainTypeDto[]>([]);
  const [addresses, setAddresses] = useState<GeographicAddressDto[]>([]);

  const loadData = async () => {
    setLoading(true);
    setError(null);
    try {
      const [
        kpisRes,
        countriesRes,
        statesRes,
        munisRes,
        coordsRes,
        corridorsRes,
        soilsRes,
        addressesRes,
      ] = await Promise.all([
        api.geoTerritory.getKpis(),
        api.geoTerritory.getCountries(),
        api.geoTerritory.getStates(),
        api.geoTerritory.getMunicipalities(),
        api.geoTerritory.getCoordinates(),
        api.geoTerritory.getCorridors(),
        api.geoTerritory.getSoilTypes(),
        api.geoTerritory.getAddresses(),
      ]);

      setKpis(kpisRes);
      setCountries(countriesRes);
      setStates(statesRes);
      setMunicipalities(munisRes);
      setCoordinates(coordsRes);
      setCorridors(corridorsRes);
      setSoilTypes(soilsRes);
      setAddresses(addressesRes);
    } catch (err: any) {
      setError(err?.message || 'Error al sincronizar datos territoriales y cartográficos.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleLookupPostal = async () => {
    if (!postalSearch.trim()) return;
    setLookupLoading(true);
    try {
      const res = await api.geoTerritory.lookupPostalCode(postalSearch.trim());
      setLookupResult(res);
    } catch (err: any) {
      setError(err?.message || 'No se encontró el código postal consultado en el catálogo SEPOMEX.');
    } finally {
      setLookupLoading(false);
    }
  };

  const handleCreateCountry = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.geoTerritory.createCountry(forms.countryForm);
      forms.setShowCountryModal(false);
      forms.resetCountryForm();
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar el país.');
    }
  };

  const handleCreateState = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.geoTerritory.createState(forms.stateForm);
      forms.setShowStateModal(false);
      forms.resetStateForm(selectedCountryCode);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar el estado.');
    }
  };

  const handleCreateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.geoTerritory.createSettlement(forms.settlementForm);
      forms.setShowSettlementModal(false);
      forms.resetSettlementForm();
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar el asentamiento.');
    }
  };

  const handleRegisterCoordinates = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.geoTerritory.registerCoordinates(forms.coordinatesForm);
      forms.setShowCoordinatesModal(false);
      forms.resetCoordinatesForm();
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar las coordenadas.');
    }
  };

  const handleCreateCorridor = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.geoTerritory.createCorridor(forms.corridorForm);
      forms.setShowCorridorModal(false);
      forms.resetCorridorForm();
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar el corredor logístico.');
    }
  };

  const handleSwitchCorridor = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedCorridorToSwitch) return;
    try {
      await api.geoTerritory.switchCorridor(forms.selectedCorridorToSwitch.id, {
        corridorId: forms.selectedCorridorToSwitch.id,
        reason: forms.switchReason,
        supervisorAuthorizationNotes: forms.switchSupervisorNotes,
      });
      forms.setShowSwitchModal(false);
      forms.resetSwitchForm();
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al autorizar el cambio de corredor logístico.');
    }
  };

  const handleCreateSoil = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.geoTerritory.createSoilType(forms.soilForm);
      forms.setShowSoilModal(false);
      forms.resetSoilForm();
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar el tipo de suelo.');
    }
  };

  const handleCreateAddress = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.geoTerritory.createAddress(forms.addressForm);
      forms.setShowAddressModal(false);
      forms.resetAddressForm();
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar la dirección georreferenciada.');
    }
  };

  return {
    loading,
    error,
    setError,
    kpis,
    countries,
    states,
    selectedCountryCode,
    setSelectedCountryCode,
    municipalities,
    postalSearch,
    setPostalSearch,
    lookupResult,
    lookupLoading,
    coordinates,
    corridors,
    soilTypes,
    addresses,
    loadData,
    handleLookupPostal,
    handleCreateCountry,
    handleCreateState,
    handleCreateSettlement,
    handleRegisterCoordinates,
    handleCreateCorridor,
    handleSwitchCorridor,
    handleCreateSoil,
    handleCreateAddress,
  };
};
