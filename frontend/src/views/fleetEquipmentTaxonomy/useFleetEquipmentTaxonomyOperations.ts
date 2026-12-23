import React, { useCallback } from 'react';
import { api } from '../../api/client';
import {
  FleetEquipmentTaxonomyState,
  createDefaultManufacturerForm,
  createDefaultBrandForm,
  createDefaultModelForm,
  createDefaultFamilyForm,
  createDefaultSeriesForm,
  createDefaultSerialForm,
  createDefaultCargoForm,
  createDefaultFuelForm,
} from './useFleetEquipmentTaxonomyState';

export function useFleetEquipmentTaxonomyOperations(
  state: FleetEquipmentTaxonomyState,
  selectedCompanyId: number
) {
  const loadData = useCallback(async () => {
    try {
      state.setLoading(true);
      state.setError(null);
      const [k, m, b, mod, f, s, sn, ct, vc, ft] = await Promise.all([
        api.fleetTaxonomy.getKpis(selectedCompanyId),
        api.fleetTaxonomy.getManufacturers(selectedCompanyId),
        api.fleetTaxonomy.getBrands(selectedCompanyId),
        api.fleetTaxonomy.getVehicleModels(selectedCompanyId),
        api.fleetTaxonomy.getProductFamilies(selectedCompanyId),
        api.fleetTaxonomy.getEquipmentSeries(selectedCompanyId),
        api.fleetTaxonomy.getSerialNumbers(selectedCompanyId),
        api.fleetTaxonomy.getCargoTypes(selectedCompanyId),
        api.fleetTaxonomy.getVehicleConfigs(selectedCompanyId),
        api.fleetTaxonomy.getFuelTargets(selectedCompanyId),
      ]);

      state.setKpis(k);
      state.setManufacturers(m);
      state.setBrands(b);
      state.setModels(mod);
      state.setFamilies(f);
      state.setSeries(s);
      state.setSerialNumbers(sn);
      state.setCargoTypes(ct);
      state.setVehicleConfigs(vc);
      state.setFuelTargets(ft);
    } catch (err: unknown) {
      state.setError(
        err instanceof Error ? err.message : 'No se pudo cargar la información de taxonomía de flota.'
      );
    } finally {
      state.setLoading(false);
    }
  }, [selectedCompanyId, state]);

  const handleCreateManufacturer = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTaxonomy.createManufacturer(
        { ...state.mForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      state.setShowMModal(false);
      state.setMForm(createDefaultManufacturerForm(selectedCompanyId));
      state.setSuccessMessage('Fabricante OEM registrado exitosamente.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al registrar el fabricante OEM.');
    }
  };

  const handleCreateBrand = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTaxonomy.createBrand(
        { ...state.bForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      state.setShowBModal(false);
      state.setBForm(createDefaultBrandForm(selectedCompanyId, state.manufacturers[0]?.id || 1));
      state.setSuccessMessage('Marca registrada exitosamente.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al registrar la marca.');
    }
  };

  const handleCreateVehicleModel = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTaxonomy.createVehicleModel(
        { ...state.modForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      state.setShowModModal(false);
      state.setModForm(createDefaultModelForm(selectedCompanyId, state.brands[0]?.id || 1));
      state.setSuccessMessage('Modelo vehicular registrado exitosamente.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al registrar el modelo vehicular.');
    }
  };

  const handleCreateProductFamily = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTaxonomy.createProductFamily(
        { ...state.fForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      state.setShowFModal(false);
      state.setFForm(createDefaultFamilyForm(selectedCompanyId));
      state.setSuccessMessage('Familia de producto registrada exitosamente.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al registrar la familia de producto.');
    }
  };

  const handleCreateSeries = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTaxonomy.createEquipmentSeries(
        { ...state.sForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      state.setShowSModal(false);
      state.setSForm(createDefaultSeriesForm(selectedCompanyId, state.models[0]?.id || 1));
      state.setSuccessMessage('Serie de producción registrada exitosamente.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al registrar la serie de producción.');
    }
  };

  const handleRegisterSerialNumber = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTaxonomy.registerSerialNumber(
        { ...state.snForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      state.setShowSnModal(false);
      state.setSnForm(
        createDefaultSerialForm(
          selectedCompanyId,
          state.series[0]?.id || 1,
          state.families[0]?.id || 1
        )
      );
      state.setSuccessMessage('Número de serie registrado exitosamente.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al registrar el número de serie.');
    }
  };

  const handleCreateCargoType = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTaxonomy.createCargoType(
        { ...state.cargoForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      state.setShowCargoModal(false);
      state.setCargoForm(createDefaultCargoForm(selectedCompanyId));
      state.setSuccessMessage('Tipo de carga registrado exitosamente.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al registrar el tipo de carga.');
    }
  };

  const handleCreateFuelTarget = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTaxonomy.createFuelTarget(
        { ...state.fuelForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      state.setShowFuelModal(false);
      state.setFuelForm(createDefaultFuelForm(selectedCompanyId, state.models[0]?.id || 1));
      state.setSuccessMessage('Meta de rendimiento registrada exitosamente.');
      await loadData();
    } catch (err: unknown) {
      state.setError(err instanceof Error ? err.message : 'Error al registrar la meta de combustible.');
    }
  };

  return {
    loadData,
    handleCreateManufacturer,
    handleCreateBrand,
    handleCreateVehicleModel,
    handleCreateProductFamily,
    handleCreateSeries,
    handleRegisterSerialNumber,
    handleCreateCargoType,
    handleCreateFuelTarget,
  };
}

export type FleetEquipmentTaxonomyOperations = ReturnType<typeof useFleetEquipmentTaxonomyOperations>;
